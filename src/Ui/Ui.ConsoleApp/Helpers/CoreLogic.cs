namespace devdeer.tools.tocpm.Helpers
{
    using System.Text;
    using System.Text.RegularExpressions;
    using System.Xml;

    using Models;

    /// <summary>
    /// Provides core logic methods.
    /// </summary>
    public static class CoreLogic
    {
        #region methods

        /// <summary>
        /// Tries to detect all csproj/fsproj files under a certain path.
        /// </summary>
        /// <param name="path">The root path from which to start the search.</param>
        /// <param name="endings">The file endings to search for.</param>
        /// <returns>The list of file information found.</returns>
        public static FileInfo[] CollectProjectFiles(string path, string[] endings)
        {
            var dirInfo = new DirectoryInfo(path);
            var result = endings.SelectMany(ending => dirInfo.GetFiles($"*.{ending}"))
                .ToList();
            foreach (var subDir in dirInfo.GetDirectories())
            {
                result.AddRange(CollectProjectFiles(subDir.FullName, endings));
            }
            return result.ToArray();
        }

        /// <summary>
        /// Retrieves a formatted version of the given <paramref name="xml"/>.
        /// </summary>
        /// <param name="xml">The XML text to be formatted.</param>
        /// <param name="writerSettings">The settings for the writer.</param>
        /// <param name="readerSettings">The settings for the reader.</param>
        /// <returns>The formatted XML.</returns>
        public static string FormatXml(
            this string xml,
            XmlWriterSettings writerSettings,
            XmlReaderSettings? readerSettings = null)
        {
            using (var textReader = new StringReader(xml))
            {
                using (var xmlReader = XmlReader.Create(textReader, readerSettings))
                {
                    using (var textWriter = new StringWriter())
                    {
                        using (var xmlWriter = XmlWriter.Create(textWriter, writerSettings))
                        {
                            xmlWriter.WriteNode(xmlReader, true);
                        }
                        return textWriter.ToString();
                    }
                }
            }
        }

        /// <summary>
        /// Retrieves the XML content for the prop-file.
        /// </summary>
        /// <param name="packages">The package names with associated versions.</param>
        /// <returns>The XML of the package prop file.</returns>
        public static string GetPackagePropContent(Dictionary<string, PackageInformation> packages)
        {
            var sb = new StringBuilder();
            foreach (var package in packages)
            {
                sb.AppendLine(package.Value.Xml.Replace("PackageReference", "PackageVersion"));
            }
            var test = Constants.ProjectXmlTemplate.Replace("%PACKAGES%", sb.ToString())
                .FormatXml(
                    new XmlWriterSettings
                    {
                        Indent = true,
                        NewLineOnAttributes = false,
                        IndentChars = new string(' ', 4),
                        ConformanceLevel = ConformanceLevel.Auto
                    },
                    new XmlReaderSettings
                    {
                        ConformanceLevel = ConformanceLevel.Auto,
                        IgnoreWhitespace = true
                    });
            return test;
        }

        /// <summary>
        /// Detects all package references in the given <paramref name="files" />.
        /// </summary>
        /// <remarks>
        /// <para>
        /// This method assumes that a .NET project file with package references is provided.
        /// </para>
        /// <para>
        /// If multiple packages of the same id are found the one with the highest version is used.
        /// </para>
        /// </remarks>
        /// <param name="files">The project files to check.</param>
        /// <returns>The list of unique packages.</returns>
        public static Dictionary<string, PackageInformation> GetPackages(FileInfo[] files)
        {
            var result = new Dictionary<string, PackageInformation>();
            foreach (var file in files)
            {
                using (var stream = File.OpenRead(file.FullName))
                {
                    using (var reader = new XmlTextReader(stream))
                    {
                        while (reader.Read())
                        {
                            if (reader.NodeType == XmlNodeType.Element && reader is
                                    { Name: "PackageReference", HasAttributes: true })
                            {
                                var version = reader.GetAttribute("Version");
                                if (string.IsNullOrEmpty(version))
                                {
                                    // This is odd because every package reference must have a version normally.
                                    continue;
                                }
                                var info = new PackageInformation
                                {
                                    Name = reader.GetAttribute("Include") ?? throw new InvalidOperationException(
                                        $"Invalid csproj/fsproj version reference on {file}: Include is missing."),
                                    Version = version,
                                    Xml = reader.ReadOuterXml()
                                };
                                if (!result.TryAdd(info.Name, info))
                                {
                                    // replace the package in the results if the version is newer
                                    var currentVersion = result[info.Name].Version;
                                    if (info.Version.IsGreaterThan(currentVersion))
                                    {
                                        result[info.Name] = info;
                                    }
                                }
                            }
                        }
                    }
                }
            }
            return result;
        }

        /// <summary>
        /// Removes all versions from <PackageReference /> elements in the given <paramref name="files" />.
        /// </summary>
        /// <param name="files">The list of files in which to remove versions.</param>
        /// <param name="backup">Indicates if every file should be backed up before operation.</param>
        public static void RemoveVersions(FileInfo[] files, bool backup = true)
        {
            var regex = new Regex(Constants.PackageReferencesToRemoveRegex);
            foreach (var file in files)
            {
                if (backup)
                {
                    if (string.IsNullOrEmpty(file.DirectoryName))
                    {
                        throw new InvalidOperationException(
                            $"Invalid file information for {file} -> directory name is missing.");
                    }
                    file.CopyTo(
                        Path.Combine(file.DirectoryName, file.Name.Replace(file.Extension, $"{file.Extension}.bak")));
                }
                var fileContent = File.ReadAllText(file.FullName);
                var newContent = regex.Replace(fileContent, m => m.Value.Replace(m.Groups[2].Value, ""));
                File.WriteAllText(file.FullName, newContent);
            }
        }

        #endregion
    }
}
