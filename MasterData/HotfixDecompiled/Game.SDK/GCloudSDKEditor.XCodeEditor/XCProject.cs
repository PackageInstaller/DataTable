namespace GCloudSDKEditor.XCodeEditor
{
	public class XCProject : IDisposable
	{
		private PBXDictionary _datastore;

		public PBXDictionary _objects;

		private PBXGroup _rootGroup;

		private string _rootObjectKey;

		private FileInfo projectFileInfo;

		private bool modified;

		private PBXSortedDictionary<PBXBuildFile> _buildFiles;

		private PBXSortedDictionary<PBXGroup> _groups;

		private PBXSortedDictionary<PBXFileReference> _fileReferences;

		private PBXDictionary<PBXNativeTarget> _nativeTargets;

		private PBXDictionary<PBXFrameworksBuildPhase> _frameworkBuildPhases;

		private PBXDictionary<PBXResourcesBuildPhase> _resourcesBuildPhases;

		private PBXDictionary<PBXTargetDependency> _targetDependencys;

		private PBXDictionary<PBXHeadersBuildPhase> _headersBuildPhases;

		private PBXDictionary<PBXShellScriptBuildPhase> _shellScriptBuildPhases;

		private PBXDictionary<PBXSourcesBuildPhase> _sourcesBuildPhases;

		private PBXDictionary<PBXCopyFilesBuildPhase> _copyBuildPhases;

		private PBXDictionary<PBXVariantGroup> _variantGroups;

		private PBXDictionary<XCBuildConfiguration> _buildConfigurations;

		private PBXSortedDictionary<XCConfigurationList> _configurationLists;

		private PBXProject _project;

		public string projectRootPath { get; private set; }

		public string filePath { get; private set; }

		public PBXProject project => _project;

		public PBXGroup rootGroup => _rootGroup;

		public PBXSortedDictionary<PBXBuildFile> buildFiles
		{
			get
			{
				if (_buildFiles == null)
				{
					_buildFiles = new PBXSortedDictionary<PBXBuildFile>(_objects);
				}
				return _buildFiles;
			}
		}

		public PBXSortedDictionary<PBXGroup> groups
		{
			get
			{
				if (_groups == null)
				{
					_groups = new PBXSortedDictionary<PBXGroup>(_objects);
				}
				return _groups;
			}
		}

		public PBXSortedDictionary<PBXFileReference> fileReferences
		{
			get
			{
				if (_fileReferences == null)
				{
					_fileReferences = new PBXSortedDictionary<PBXFileReference>(_objects);
				}
				return _fileReferences;
			}
		}

		public PBXDictionary<PBXVariantGroup> variantGroups
		{
			get
			{
				if (_variantGroups == null)
				{
					_variantGroups = new PBXDictionary<PBXVariantGroup>(_objects);
				}
				return _variantGroups;
			}
		}

		public PBXDictionary<PBXNativeTarget> nativeTargets
		{
			get
			{
				if (_nativeTargets == null)
				{
					_nativeTargets = new PBXDictionary<PBXNativeTarget>(_objects);
				}
				return _nativeTargets;
			}
		}

		public PBXDictionary<XCBuildConfiguration> buildConfigurations
		{
			get
			{
				if (_buildConfigurations == null)
				{
					_buildConfigurations = new PBXDictionary<XCBuildConfiguration>(_objects);
				}
				return _buildConfigurations;
			}
		}

		public PBXSortedDictionary<XCConfigurationList> configurationLists
		{
			get
			{
				if (_configurationLists == null)
				{
					_configurationLists = new PBXSortedDictionary<XCConfigurationList>(_objects);
				}
				return _configurationLists;
			}
		}

		public PBXDictionary<PBXFrameworksBuildPhase> frameworkBuildPhases
		{
			get
			{
				if (_frameworkBuildPhases == null)
				{
					_frameworkBuildPhases = new PBXDictionary<PBXFrameworksBuildPhase>(_objects);
				}
				return _frameworkBuildPhases;
			}
		}

		public PBXDictionary<PBXResourcesBuildPhase> resourcesBuildPhases
		{
			get
			{
				if (_resourcesBuildPhases == null)
				{
					_resourcesBuildPhases = new PBXDictionary<PBXResourcesBuildPhase>(_objects);
				}
				return _resourcesBuildPhases;
			}
		}

		public PBXDictionary<PBXTargetDependency> targetDependencys
		{
			get
			{
				if (_targetDependencys == null)
				{
					_targetDependencys = new PBXDictionary<PBXTargetDependency>(_objects);
				}
				return _targetDependencys;
			}
		}

		public PBXDictionary<PBXHeadersBuildPhase> headersBuildPhases
		{
			get
			{
				if (_headersBuildPhases == null)
				{
					_headersBuildPhases = new PBXDictionary<PBXHeadersBuildPhase>(_objects);
				}
				return _headersBuildPhases;
			}
		}

		public PBXDictionary<PBXShellScriptBuildPhase> shellScriptBuildPhases
		{
			get
			{
				if (_shellScriptBuildPhases == null)
				{
					_shellScriptBuildPhases = new PBXDictionary<PBXShellScriptBuildPhase>(_objects);
				}
				return _shellScriptBuildPhases;
			}
		}

		public PBXDictionary<PBXSourcesBuildPhase> sourcesBuildPhases
		{
			get
			{
				if (_sourcesBuildPhases == null)
				{
					_sourcesBuildPhases = new PBXDictionary<PBXSourcesBuildPhase>(_objects);
				}
				return _sourcesBuildPhases;
			}
		}

		public PBXDictionary<PBXCopyFilesBuildPhase> copyBuildPhases
		{
			get
			{
				if (_copyBuildPhases == null)
				{
					_copyBuildPhases = new PBXDictionary<PBXCopyFilesBuildPhase>(_objects);
				}
				return _copyBuildPhases;
			}
		}

		public Dictionary<string, object> objects => null;

		public XCProject()
		{
		}

		public XCProject(string filePath)
			: this()
		{
			if (!Directory.Exists(filePath))
			{
				UnityEngine.Debug.LogWarning("XCode project path does not exist: " + filePath);
				return;
			}
			if (filePath.EndsWith(".xcodeproj"))
			{
				UnityEngine.Debug.Log("Opening project " + filePath);
				projectRootPath = Path.GetDirectoryName(filePath);
				this.filePath = filePath;
			}
			else
			{
				UnityEngine.Debug.Log("Looking for xcodeproj files in " + filePath);
				string[] directories = Directory.GetDirectories(filePath, "*.xcodeproj");
				if (directories.Length == 0)
				{
					UnityEngine.Debug.LogWarning("Error: missing xcodeproj file");
					return;
				}
				projectRootPath = filePath;
				if (!Path.IsPathRooted(projectRootPath))
				{
					projectRootPath = Application.dataPath.Replace("Assets", "") + projectRootPath;
					UnityEngine.Debug.Log("projectRootPath adjusted to " + projectRootPath);
				}
				this.filePath = directories[0];
			}
			projectFileInfo = new FileInfo(Path.Combine(this.filePath, "project.pbxproj"));
			StreamReader streamReader = projectFileInfo.OpenText();
			string data = streamReader.ReadToEnd();
			streamReader.Close();
			PBXParser pBXParser = new PBXParser();
			_datastore = pBXParser.Decode(data);
			if (_datastore == null)
			{
				throw new Exception("Project file not found at file path " + filePath);
			}
			if (!_datastore.ContainsKey("objects"))
			{
				UnityEngine.Debug.Log("Errore " + _datastore.Count);
				return;
			}
			_objects = (PBXDictionary)_datastore["objects"];
			modified = false;
			_rootObjectKey = (string)_datastore["rootObject"];
			if (!string.IsNullOrEmpty(_rootObjectKey))
			{
				_project = new PBXProject(_rootObjectKey, (PBXDictionary)_objects[_rootObjectKey]);
				_rootGroup = new PBXGroup(_rootObjectKey, (PBXDictionary)_objects[_project.mainGroupID]);
			}
			else
			{
				UnityEngine.Debug.LogWarning("error: project has no root object");
				_project = null;
				_rootGroup = null;
			}
		}

		public bool overwriteBuildSetting(string settingName, string newValue, string buildConfigName = "all")
		{
			UnityEngine.Debug.Log("overwriteBuildSetting " + settingName + " " + newValue + " " + buildConfigName);
			foreach (KeyValuePair<string, XCBuildConfiguration> buildConfiguration in buildConfigurations)
			{
				if ((string)buildConfiguration.Value.data["name"] == buildConfigName || buildConfigName == "all")
				{
					buildConfiguration.Value.overwriteBuildSetting(settingName, newValue);
					modified = true;
				}
			}
			return modified;
		}

		public bool overwriteBuildSetting(string settingName, ArrayList arrayListValue, string buildConfigName = "all")
		{
			UnityEngine.Debug.Log("overwriteBuildSetting " + settingName + " " + arrayListValue?.ToString() + " " + buildConfigName);
			foreach (KeyValuePair<string, XCBuildConfiguration> buildConfiguration in buildConfigurations)
			{
				if ((string)buildConfiguration.Value.data["name"] == buildConfigName || buildConfigName == "all")
				{
					buildConfiguration.Value.overwriteBuildSetting(settingName, arrayListValue);
					modified = true;
				}
			}
			return modified;
		}

		public bool AddHeaderSearchPaths(string path)
		{
			return AddHeaderSearchPaths(new PBXList(path));
		}

		public bool AddHeaderSearchPaths(PBXList paths)
		{
			UnityEngine.Debug.Log("AddHeaderSearchPaths " + paths);
			foreach (KeyValuePair<string, XCBuildConfiguration> buildConfiguration in buildConfigurations)
			{
				buildConfiguration.Value.AddHeaderSearchPaths(paths);
			}
			modified = true;
			return modified;
		}

		public bool AddLibrarySearchPaths(string path)
		{
			return AddLibrarySearchPaths(new PBXList(path));
		}

		public bool AddLibrarySearchPaths(PBXList paths)
		{
			UnityEngine.Debug.Log("AddLibrarySearchPaths " + paths);
			foreach (KeyValuePair<string, XCBuildConfiguration> buildConfiguration in buildConfigurations)
			{
				buildConfiguration.Value.AddLibrarySearchPaths(paths);
			}
			modified = true;
			return modified;
		}

		public bool AddFrameworkSearchPaths(string path)
		{
			return AddFrameworkSearchPaths(new PBXList(path));
		}

		public bool AddFrameworkSearchPaths(PBXList paths)
		{
			foreach (KeyValuePair<string, XCBuildConfiguration> buildConfiguration in buildConfigurations)
			{
				buildConfiguration.Value.AddFrameworkSearchPaths(paths);
			}
			modified = true;
			return modified;
		}

		public void DeleteResourcesForTarget(string targetName, ArrayList resList = null)
		{
			ArrayList arrayList = (ArrayList)GetNativeTarget(targetName).data["buildPhases"];
			foreach (KeyValuePair<string, PBXResourcesBuildPhase> resourcesBuildPhase in resourcesBuildPhases)
			{
				if (!arrayList.Contains(resourcesBuildPhase.Key))
				{
					continue;
				}
				UnityEngine.Debug.Log("Delete Resources for Target");
				if (resList == null)
				{
					resourcesBuildPhase.Value.RemoveAllBuildFile();
					continue;
				}
				foreach (string res in resList)
				{
					foreach (string namedBuildFile in GetNamedBuildFiles(res))
					{
						resourcesBuildPhase.Value.RemoveBuildFile(namedBuildFile);
					}
				}
			}
		}

		public object GetObject(string guid)
		{
			return _objects[guid];
		}

		public PBXDictionary AddFile(string filePath, PBXGroup parent = null, string tree = "SOURCE_ROOT", bool createBuildFiles = true, bool weak = false)
		{
			PBXDictionary pBXDictionary = new PBXDictionary();
			if (filePath == null)
			{
				UnityEngine.Debug.LogError("AddFile called with null filePath");
				return pBXDictionary;
			}
			string text = string.Empty;
			if (Path.IsPathRooted(filePath))
			{
				UnityEngine.Debug.Log("Path is Rooted");
				text = filePath;
			}
			else if (tree.CompareTo("SDKROOT") != 0)
			{
				text = Path.Combine(Application.dataPath, filePath);
			}
			text = text.Replace("\\", "/");
			if (!File.Exists(text) && !Directory.Exists(text) && tree.CompareTo("SDKROOT") != 0)
			{
				UnityEngine.Debug.Log("Missing file: " + filePath);
				return pBXDictionary;
			}
			if (tree.CompareTo("SOURCE_ROOT") == 0)
			{
				UnityEngine.Debug.Log("Source Root File");
				Uri uri = new Uri(text);
				Uri uri2 = new Uri(projectRootPath + "/.");
				if (projectRootPath.EndsWith("/"))
				{
					uri2 = new Uri(projectRootPath);
				}
				filePath = uri2.MakeRelativeUri(uri).ToString();
			}
			else if (tree.CompareTo("GROUP") == 0)
			{
				UnityEngine.Debug.Log("Group File");
				filePath = Path.GetFileName(filePath);
			}
			filePath = filePath.Replace("\\", "/");
			if (parent == null)
			{
				parent = _rootGroup;
			}
			PBXFileReference pBXFileReference = GetFile(Path.GetFileName(filePath));
			if (pBXFileReference != null)
			{
				UnityEngine.Debug.Log("File already exists: " + filePath);
				if (!filePath.EndsWith("CoreLocation.framework") && !filePath.EndsWith(".bundle") && !filePath.EndsWith("libresolv.tbd"))
				{
					return null;
				}
				UnityEngine.Debug.Log("AddFile special " + pBXFileReference);
				pBXFileReference.GuessFileType();
			}
			else
			{
				pBXFileReference = new PBXFileReference(filePath, (TreeEnum)Enum.Parse(typeof(TreeEnum), tree));
			}
			parent.AddChild(pBXFileReference);
			fileReferences.Add(pBXFileReference);
			pBXDictionary.Add(pBXFileReference.guid, pBXFileReference);
			if (!string.IsNullOrEmpty(pBXFileReference.buildPhase) & createBuildFiles)
			{
				switch (pBXFileReference.buildPhase)
				{
				case "PBXFrameworksBuildPhase":
					UnityEngine.Debug.Log("Adding Frameworks Build File");
					foreach (KeyValuePair<string, PBXFrameworksBuildPhase> frameworkBuildPhase in frameworkBuildPhases)
					{
						BuildAddFile(pBXFileReference, frameworkBuildPhase, weak);
					}
					if (!string.IsNullOrEmpty(text) && tree.CompareTo("SOURCE_ROOT") == 0)
					{
						string text2 = Path.Combine("$(SRCROOT)", Path.GetDirectoryName(filePath));
						text2 = text2.Replace("\\", "/");
						if (File.Exists(text))
						{
							AddLibrarySearchPaths(new PBXList(text2));
						}
						else
						{
							AddFrameworkSearchPaths(new PBXList(text2));
						}
					}
					break;
				case "PBXResourcesBuildPhase":
					foreach (KeyValuePair<string, PBXResourcesBuildPhase> resourcesBuildPhase in resourcesBuildPhases)
					{
						UnityEngine.Debug.Log("Adding Resources Build File");
						BuildAddFile(pBXFileReference, resourcesBuildPhase, weak);
					}
					break;
				case "PBXShellScriptBuildPhase":
					foreach (KeyValuePair<string, PBXShellScriptBuildPhase> shellScriptBuildPhase in shellScriptBuildPhases)
					{
						UnityEngine.Debug.Log("Adding Script Build File");
						BuildAddFile(pBXFileReference, shellScriptBuildPhase, weak);
					}
					break;
				case "PBXSourcesBuildPhase":
					foreach (KeyValuePair<string, PBXSourcesBuildPhase> sourcesBuildPhase in sourcesBuildPhases)
					{
						UnityEngine.Debug.Log("Adding Source Build File");
						BuildAddFile(pBXFileReference, sourcesBuildPhase, weak);
					}
					break;
				case "PBXCopyFilesBuildPhase":
					foreach (KeyValuePair<string, PBXCopyFilesBuildPhase> copyBuildPhase in copyBuildPhases)
					{
						UnityEngine.Debug.Log("Adding Copy Files Build Phase");
						BuildAddFile(pBXFileReference, copyBuildPhase, weak);
					}
					break;
				case null:
					UnityEngine.Debug.LogWarning("File Not Supported: " + filePath);
					break;
				default:
					UnityEngine.Debug.LogWarning("File Not Supported.");
					return null;
				}
			}
			return pBXDictionary;
		}

		public bool AddFileToTarget(string filePath, string targetName, string tree = "SOURCE_ROOT", bool weak = false, PBXGroup parent = null)
		{
			AddFile(filePath, parent, tree, createBuildFiles: false, weak);
			PBXFileReference file = GetFile(Path.GetFileName(filePath));
			PBXNativeTarget nativeTarget = GetNativeTarget(targetName);
			if (file == null || nativeTarget == null || !nativeTarget.data.ContainsKey("buildPhases"))
			{
				UnityEngine.Debug.LogError("AddFileToTarget failed: " + filePath + " -> " + targetName);
				return false;
			}
			ArrayList arrayList = (ArrayList)nativeTarget.data["buildPhases"];
			PBXSourcesBuildPhase pBXSourcesBuildPhase = null;
			foreach (KeyValuePair<string, PBXSourcesBuildPhase> sourcesBuildPhase in sourcesBuildPhases)
			{
				if (arrayList.Contains(sourcesBuildPhase.Key))
				{
					pBXSourcesBuildPhase = sourcesBuildPhase.Value;
					break;
				}
			}
			if (pBXSourcesBuildPhase == null)
			{
				UnityEngine.Debug.LogError("AddFileToTarget source phase not found: " + targetName);
				return false;
			}
			PBXBuildFile pBXBuildFile = null;
			foreach (KeyValuePair<string, PBXBuildFile> buildFile in buildFiles)
			{
				if ((string)buildFile.Value.data["fileRef"] == file.guid && pBXSourcesBuildPhase.HasBuildFile(buildFile.Key))
				{
					pBXBuildFile = buildFile.Value;
					break;
				}
			}
			if (pBXBuildFile == null)
			{
				pBXBuildFile = new PBXBuildFile(file, weak);
				buildFiles.Add(pBXBuildFile);
			}
			foreach (KeyValuePair<string, PBXSourcesBuildPhase> sourcesBuildPhase2 in sourcesBuildPhases)
			{
				foreach (KeyValuePair<string, PBXBuildFile> buildFile2 in buildFiles)
				{
					if ((string)buildFile2.Value.data["fileRef"] == file.guid)
					{
						sourcesBuildPhase2.Value.RemoveBuildFile(buildFile2.Key);
					}
				}
			}
			pBXSourcesBuildPhase.AddBuildFile(pBXBuildFile);
			UnityEngine.Debug.Log("AddFileToTarget: " + filePath + " -> " + targetName);
			return true;
		}

		public PBXNativeTarget GetNativeTarget(string name)
		{
			PBXNativeTarget result = null;
			foreach (KeyValuePair<string, PBXNativeTarget> nativeTarget in nativeTargets)
			{
				if ((string)nativeTarget.Value.data["name"] == name)
				{
					result = nativeTarget.Value;
					break;
				}
			}
			return result;
		}

		public ArrayList GetNamedBuildFiles(string name)
		{
			ArrayList arrayList = new ArrayList();
			foreach (KeyValuePair<string, PBXBuildFile> buildFile in buildFiles)
			{
				string key = (string)buildFile.Value.data["fileRef"];
				if (fileReferences.ContainsKey(key) && fileReferences[key].name == name)
				{
					arrayList.Add(buildFile.Key);
				}
			}
			return arrayList;
		}

		public int GetBuildActionMask()
		{
			int result = 0;
			using (Dictionary<string, PBXCopyFilesBuildPhase>.Enumerator enumerator = copyBuildPhases.GetEnumerator())
			{
				if (enumerator.MoveNext())
				{
					result = (int)enumerator.Current.Value.data["buildActionMask"];
				}
			}
			return result;
		}

		public PBXCopyFilesBuildPhase AddEmbedFrameworkBuildPhase()
		{
			PBXCopyFilesBuildPhase result = null;
			PBXNativeTarget nativeTarget = GetNativeTarget("Unity-iPhone");
			if (nativeTarget == null)
			{
				UnityEngine.Debug.Log("Not found Correct NativeTarget.");
				return result;
			}
			foreach (KeyValuePair<string, PBXCopyFilesBuildPhase> copyBuildPhase in copyBuildPhases)
			{
				object value = null;
				if (copyBuildPhase.Value.data.TryGetValue("name", out value) && (string)value == "Embed Frameworks")
				{
					return copyBuildPhase.Value;
				}
			}
			result = new PBXCopyFilesBuildPhase(GetBuildActionMask());
			((ArrayList)nativeTarget.data["buildPhases"]).Add(result.guid);
			copyBuildPhases.Add(result);
			return result;
		}

		public void AddEmbedFramework(string fileName)
		{
			UnityEngine.Debug.Log("Add Embed Framework: " + fileName);
			PBXFileReference file = GetFile(Path.GetFileName(fileName));
			if (file == null)
			{
				UnityEngine.Debug.Log("Embed Framework must added already: " + fileName);
				return;
			}
			PBXCopyFilesBuildPhase pBXCopyFilesBuildPhase = AddEmbedFrameworkBuildPhase();
			if (pBXCopyFilesBuildPhase == null)
			{
				UnityEngine.Debug.Log("AddEmbedFrameworkBuildPhase Failed.");
				return;
			}
			PBXBuildFile pBXBuildFile = new PBXBuildFile(file);
			pBXBuildFile.AddCodeSignOnCopy();
			buildFiles.Add(pBXBuildFile);
			pBXCopyFilesBuildPhase.AddBuildFile(pBXBuildFile);
		}

		private void BuildAddFile(PBXFileReference fileReference, KeyValuePair<string, PBXFrameworksBuildPhase> currentObject, bool weak)
		{
			PBXBuildFile pBXBuildFile = new PBXBuildFile(fileReference, weak);
			buildFiles.Add(pBXBuildFile);
			currentObject.Value.AddBuildFile(pBXBuildFile);
		}

		private void BuildAddFile(PBXFileReference fileReference, KeyValuePair<string, PBXResourcesBuildPhase> currentObject, bool weak)
		{
			PBXBuildFile pBXBuildFile = new PBXBuildFile(fileReference, weak);
			foreach (KeyValuePair<string, PBXBuildFile> buildFile in buildFiles)
			{
				if ((string)buildFile.Value.data["fileRef"] == fileReference.guid)
				{
					pBXBuildFile = buildFile.Value;
					break;
				}
			}
			buildFiles.Add(pBXBuildFile);
			bool flag = new List<string> { "Resource.bundle" }.Contains(fileReference.name);
			ArrayList arrayList = (ArrayList)GetNativeTarget("Unity-iPhone").data["buildPhases"];
			if (!flag && arrayList.Contains(currentObject.Key))
			{
				currentObject.Value.AddBuildFile(pBXBuildFile);
				UnityEngine.Debug.Log("BuildAddFile:only add to Unity-iPhone.");
			}
			ArrayList arrayList2 = (ArrayList)GetNativeTarget("UnityFramework").data["buildPhases"];
			if (!flag && arrayList2.Contains(currentObject.Key))
			{
				currentObject.Value.RemoveBuildFile(pBXBuildFile.guid);
				UnityEngine.Debug.Log("BuildAddFile:remove from UnityFramework.");
			}
		}

		private void BuildAddFile(PBXFileReference fileReference, KeyValuePair<string, PBXShellScriptBuildPhase> currentObject, bool weak)
		{
			PBXBuildFile pBXBuildFile = new PBXBuildFile(fileReference, weak);
			buildFiles.Add(pBXBuildFile);
			currentObject.Value.AddBuildFile(pBXBuildFile);
		}

		private void BuildAddFile(PBXFileReference fileReference, KeyValuePair<string, PBXSourcesBuildPhase> currentObject, bool weak)
		{
			PBXBuildFile pBXBuildFile = new PBXBuildFile(fileReference, weak);
			buildFiles.Add(pBXBuildFile);
			currentObject.Value.AddBuildFile(pBXBuildFile);
		}

		private void BuildAddFile(PBXFileReference fileReference, KeyValuePair<string, PBXCopyFilesBuildPhase> currentObject, bool weak)
		{
			PBXBuildFile pBXBuildFile = new PBXBuildFile(fileReference, weak);
			buildFiles.Add(pBXBuildFile);
			currentObject.Value.AddBuildFile(pBXBuildFile);
		}

		public bool AddFolder(string folderPath, PBXGroup parent = null, string[] exclude = null, bool recursive = true, bool createBuildFile = true)
		{
			UnityEngine.Debug.Log("Folder PATH: " + folderPath);
			if (folderPath.Contains("C11"))
			{
				folderPath = folderPath.Replace("C11", "C98");
			}
			if (!Directory.Exists(folderPath))
			{
				UnityEngine.Debug.Log("Directory doesn't exist?:" + folderPath);
				return false;
			}
			if (folderPath.EndsWith(".lproj"))
			{
				UnityEngine.Debug.Log("Ended with .lproj");
				return AddLocFolder(folderPath, parent, exclude, createBuildFile);
			}
			DirectoryInfo directoryInfo = new DirectoryInfo(folderPath);
			if (exclude == null)
			{
				UnityEngine.Debug.Log("Exclude was null");
				exclude = new string[0];
			}
			if (parent == null)
			{
				UnityEngine.Debug.Log("Parent was null");
				parent = rootGroup;
			}
			PBXGroup parent2 = GetGroup(directoryInfo.Name, null, parent);
			UnityEngine.Debug.Log("New Group created");
			string[] directories = Directory.GetDirectories(folderPath);
			foreach (string text in directories)
			{
				UnityEngine.Debug.Log("DIR: " + text);
				if (text.EndsWith(".bundle"))
				{
					UnityEngine.Debug.LogWarning("This is a special folder: " + text);
					AddFile(text, parent2, "SOURCE_ROOT", createBuildFile);
				}
				else if (text.EndsWith(".framework") || text.EndsWith(".a") || text.EndsWith(".h") || text.EndsWith(".m") || text.EndsWith(".mm") || text.EndsWith(".bundle"))
				{
					AddFile(text, parent2);
				}
				else if (recursive)
				{
					UnityEngine.Debug.Log("recursive");
					AddFolder(text, parent2, exclude, recursive, createBuildFile);
				}
			}
			string pattern = string.Format("{0}", string.Join("|", exclude));
			directories = Directory.GetFiles(folderPath);
			foreach (string input in directories)
			{
				if (!Regex.IsMatch(input, pattern))
				{
					UnityEngine.Debug.Log("Adding Files for Folder");
					AddFile(input, parent2, "SOURCE_ROOT", createBuildFile);
				}
			}
			modified = true;
			return modified;
		}

		public bool AddLocFolder(string folderPath, PBXGroup parent = null, string[] exclude = null, bool createBuildFile = true)
		{
			DirectoryInfo directoryInfo = new DirectoryInfo(folderPath);
			if (exclude == null)
			{
				exclude = new string[0];
			}
			if (parent == null)
			{
				parent = rootGroup;
			}
			Uri uri = new Uri(projectFileInfo.DirectoryName);
			Uri uri2 = new Uri(folderPath);
			string path = uri.MakeRelativeUri(uri2).ToString();
			PBXGroup pBXGroup = GetGroup(directoryInfo.Name, path, parent);
			string name = directoryInfo.Name;
			string region = name.Substring(0, name.Length - ".lproj".Length);
			project.AddRegion(region);
			string pattern = string.Format("{0}", string.Join("|", exclude));
			string[] files = Directory.GetFiles(folderPath);
			foreach (string text in files)
			{
				if (!Regex.IsMatch(text, pattern))
				{
					PBXVariantGroup pBXVariantGroup = new PBXVariantGroup(Path.GetFileName(text), null, "GROUP");
					variantGroups.Add(pBXVariantGroup);
					pBXGroup.AddChild(pBXVariantGroup);
					AddFile(text, pBXVariantGroup, "GROUP", createBuildFile);
				}
			}
			modified = true;
			return modified;
		}

		public PBXFileReference GetFile(string name)
		{
			if (string.IsNullOrEmpty(name))
			{
				return null;
			}
			foreach (KeyValuePair<string, PBXFileReference> fileReference in fileReferences)
			{
				if (!string.IsNullOrEmpty(fileReference.Value.name) && fileReference.Value.name.CompareTo(name) == 0)
				{
					return fileReference.Value;
				}
			}
			return null;
		}

		public PBXGroup GetGroup(string name, string path = null, PBXGroup parent = null)
		{
			if (string.IsNullOrEmpty(name))
			{
				return null;
			}
			if (parent == null)
			{
				parent = rootGroup;
			}
			foreach (KeyValuePair<string, PBXGroup> group in groups)
			{
				if (string.IsNullOrEmpty(group.Value.name))
				{
					if (group.Value.path.CompareTo(name) == 0 && parent.HasChild(group.Key))
					{
						return group.Value;
					}
				}
				else if (group.Value.name.CompareTo(name) == 0 && parent.HasChild(group.Key))
				{
					return group.Value;
				}
			}
			PBXGroup pBXGroup = new PBXGroup(name, path);
			groups.Add(pBXGroup);
			parent.AddChild(pBXGroup);
			modified = true;
			return pBXGroup;
		}

		public void ApplyMod(string pbxmod)
		{
			XCMod xCMod = new XCMod(pbxmod);
			foreach (object lib in xCMod.libs)
			{
				UnityEngine.Debug.Log("Library: " + lib);
			}
			ApplyMod(xCMod);
		}

		public void ApplyMod(XCMod mod)
		{
			PBXGroup parent = GetGroup(mod.group);
			UnityEngine.Debug.Log("Adding libraries...");
			PBXGroup parent2 = GetGroup("Frameworks");
			foreach (XCModFile lib in mod.libs)
			{
				string text = Path.Combine("usr/lib", lib.filePath);
				text = text.Replace("\\", "/");
				UnityEngine.Debug.Log("Adding library " + text);
				AddFile(text, parent2, "SDKROOT", createBuildFiles: true, lib.isWeak);
			}
			UnityEngine.Debug.Log("Adding frameworks...");
			foreach (string framework in mod.frameworks)
			{
				string[] array = framework.Split(':');
				bool weak = array.Length > 1;
				string text2 = Path.Combine("System/Library/Frameworks", array[0]);
				text2 = text2.Replace("\\", "/");
				AddFile(text2, parent2, "SDKROOT", createBuildFiles: true, weak);
			}
			UnityEngine.Debug.Log("Adding files...");
			foreach (string file2 in mod.files)
			{
				string[] array2 = file2.Split(':');
				string text4 = "";
				if (array2.Length > 1)
				{
					text4 = Path.Combine(mod.path, array2[0]);
					text4 = text4.Replace("\\", "/");
					if (text4.Contains("C11"))
					{
						text4 = text4.Replace("C11", "C98");
					}
					AddFile(text4, parent);
					PBXFileReference file = GetFile(Path.GetFileName(text4));
					string flag = array2[1];
					foreach (KeyValuePair<string, PBXBuildFile> buildFile in buildFiles)
					{
						if (string.Equals(buildFile.Value.fileRef, file.guid))
						{
							buildFile.Value.AddCompilerFlag(flag);
						}
					}
				}
				else
				{
					text4 = Path.Combine(mod.path, file2);
					text4 = text4.Replace("\\", "/");
					if (!File.Exists(text4) && !Directory.Exists(text4))
					{
						string text5 = text4;
						text4 = Path.Combine(Application.dataPath, file2);
						UnityEngine.Debug.Log("change file path from " + text5 + " to dataPath2:" + text4);
					}
					if (text4.Contains("C11"))
					{
						text4 = text4.Replace("C11", "C98");
					}
					AddFile(text4, parent);
				}
			}
			UnityEngine.Debug.Log("Adding embed binaries...");
			if (mod.embed_binaries != null)
			{
				overwriteBuildSetting("LD_RUNPATH_SEARCH_PATHS", "$(inherited) @executable_path/Frameworks", "Release");
				overwriteBuildSetting("LD_RUNPATH_SEARCH_PATHS", "$(inherited) @executable_path/Frameworks", "Debug");
				overwriteBuildSetting("LD_RUNPATH_SEARCH_PATHS", "$(inherited) @executable_path/Frameworks", "ReleaseForProfiling");
				overwriteBuildSetting("LD_RUNPATH_SEARCH_PATHS", "$(inherited) @executable_path/Frameworks", "ReleaseForRunning");
				foreach (string embed_binary in mod.embed_binaries)
				{
					string fileName = Path.Combine(mod.path, embed_binary);
					AddEmbedFramework(fileName);
				}
			}
			UnityEngine.Debug.Log("Adding folders...");
			foreach (string folder in mod.folders)
			{
				string text6 = Path.Combine(mod.path, folder);
				UnityEngine.Debug.Log("Adding folder " + text6);
				if (!Directory.Exists(text6))
				{
					string text7 = text6;
					text6 = Path.Combine(Application.dataPath, folder);
					UnityEngine.Debug.Log("change dir path from " + text7 + " to dataPath2:" + text6);
				}
				text6 = text6.Replace("\\", "/");
				AddFolder(text6, parent, (string[])mod.excludes.ToArray(typeof(string)));
			}
			UnityEngine.Debug.Log("Adding headerpaths...");
			foreach (string headerpath in mod.headerpaths)
			{
				if (headerpath.Contains("$(inherited)"))
				{
					UnityEngine.Debug.Log("not prepending a path to " + headerpath);
					AddHeaderSearchPaths(headerpath);
				}
				else
				{
					string text9 = Path.Combine(mod.path, headerpath);
					text9 = text9.Replace("\\", "/");
					AddHeaderSearchPaths(text9);
				}
			}
			UnityEngine.Debug.Log("Adding build setting...");
			Hashtable build_settigs = mod.build_settigs;
			if (build_settigs != null)
			{
				foreach (DictionaryEntry item in build_settigs)
				{
					if (item.Value is ArrayList)
					{
						ArrayList arrayListValue = item.Value as ArrayList;
						overwriteBuildSetting(item.Key.ToString(), arrayListValue);
					}
					else if (item.Value is string)
					{
						if (item.Value.ToString() == "TRUE" || item.Value.ToString() == "FALSE")
						{
							overwriteBuildSetting(item.Key.ToString(), Convert.ToBoolean(item.Value) ? "YES" : "NO");
						}
						else
						{
							overwriteBuildSetting(item.Key.ToString(), item.Value.ToString());
						}
					}
				}
			}
			UnityEngine.Debug.Log("Adding system capability...");
			Hashtable system_capabilities = mod.system_capabilities;
			if (system_capabilities != null)
			{
				foreach (DictionaryEntry item2 in system_capabilities)
				{
					AddSystemCapabilities(item2.Key.ToString(), Convert.ToBoolean(item2.Value));
				}
			}
			UnityEngine.Debug.Log("Adding info_plist...");
			if (mod.info_plist != null)
			{
				new XCPlist(Path.Combine(projectRootPath, "Info.plist")).Process(mod.info_plist);
			}
			Consolidate();
		}

		public void transformJSONToPlist(DictionaryEntry entry)
		{
			if (!(entry.Value is string) && !(entry.Value is ArrayList) && !(entry.Value is Hashtable))
			{
				UnityEngine.Debug.Log("Ttransform JSON To Plist value is unexpected!");
			}
		}

		public void Consolidate()
		{
			PBXDictionary pBXDictionary = new PBXDictionary();
			pBXDictionary.Append(buildFiles);
			pBXDictionary.Append(copyBuildPhases);
			pBXDictionary.Append(fileReferences);
			pBXDictionary.Append(frameworkBuildPhases);
			pBXDictionary.Append(groups);
			pBXDictionary.Append(nativeTargets);
			pBXDictionary.Add(project.guid, project.data);
			pBXDictionary.Append(resourcesBuildPhases);
			pBXDictionary.Append(targetDependencys);
			pBXDictionary.Append(headersBuildPhases);
			pBXDictionary.Append(shellScriptBuildPhases);
			pBXDictionary.Append(sourcesBuildPhases);
			pBXDictionary.Append(variantGroups);
			pBXDictionary.Append(buildConfigurations);
			pBXDictionary.Append(configurationLists);
			_objects = pBXDictionary;
			pBXDictionary = null;
		}

		public void Backup()
		{
			string text = Path.Combine(filePath, "project.backup.pbxproj");
			text = text.Replace("\\", "/");
			if (File.Exists(text))
			{
				File.Delete(text);
			}
			File.Copy(Path.Combine(filePath, "project.pbxproj"), text);
		}

		private void DeleteExisting(string path)
		{
			if (File.Exists(path))
			{
				File.Delete(path);
			}
		}

		private void CreateNewProject(PBXDictionary result, string path)
		{
			UnityEngine.Debug.Log("CreateNewProject PATH: " + path);
			PBXParser pBXParser = new PBXParser();
			StreamWriter streamWriter = File.CreateText(path);
			streamWriter.Write(pBXParser.Encode(result, readable: true));
			streamWriter.Close();
		}

		public void AddSystemCapabilities(string capabilities, bool isEnabled)
		{
			string value = ((!isEnabled) ? "0" : "1");
			UnityEngine.Debug.Log("in AddSystemCapabilities");
			PBXDictionary pBXDictionary = (PBXDictionary)((PBXDictionary)_project.data["attributes"])["TargetAttributes"];
			PBXList pBXList = (PBXList)_project.data["targets"];
			PBXDictionary pBXDictionary2 = null;
			UnityEngine.Debug.Log("_TargetAttributes:" + pBXDictionary);
			pBXDictionary2 = ((!pBXDictionary.ContainsKey((string)pBXList[0])) ? new PBXDictionary() : ((PBXDictionary)pBXDictionary[(string)pBXList[0]]));
			UnityEngine.Debug.Log("targetDict:" + pBXDictionary2);
			PBXDictionary pBXDictionary3 = null;
			if (pBXDictionary2 != null && pBXDictionary2.ContainsKey("SystemCapabilities"))
			{
				UnityEngine.Debug.Log("xxxxxxxxxxxxxxxxxxx");
				pBXDictionary3 = (PBXDictionary)pBXDictionary2["SystemCapabilities"];
			}
			else
			{
				pBXDictionary3 = new PBXDictionary();
			}
			UnityEngine.Debug.Log("before SystemCapabilities:" + pBXDictionary3);
			if (pBXDictionary3 != null && pBXDictionary3.ContainsKey(capabilities))
			{
				pBXDictionary3.Remove(capabilities);
			}
			UnityEngine.Debug.Log("after SystemCapabilities:" + pBXDictionary3);
			PBXDictionary pBXDictionary4 = new PBXDictionary();
			pBXDictionary4.Add("enabled", value);
			pBXDictionary3.Add(capabilities, pBXDictionary4);
			UnityEngine.Debug.Log("after SystemCapabilities:" + pBXDictionary3);
			if (!pBXDictionary2.ContainsKey("SystemCapabilities"))
			{
				pBXDictionary2.Add("SystemCapabilities", pBXDictionary3);
			}
			if (!pBXDictionary.ContainsKey((string)pBXList[0]))
			{
				pBXDictionary.Add((string)pBXList[0], pBXDictionary2);
			}
			UnityEngine.Debug.Log("after attributes:" + pBXDictionary);
			UnityEngine.Debug.Log("AddSystemCapabilities done");
		}

		public void Save()
		{
			PBXDictionary pBXDictionary = new PBXDictionary();
			pBXDictionary.Add("archiveVersion", 1);
			pBXDictionary.Add("classes", new PBXDictionary());
			pBXDictionary.Add("objectVersion", 46);
			Consolidate();
			pBXDictionary.Add("objects", _objects);
			pBXDictionary.Add("rootObject", _rootObjectKey);
			string path = Path.Combine(filePath, "project.pbxproj");
			DeleteExisting(path);
			CreateNewProject(pBXDictionary, path);
		}

		public void Dispose()
		{
		}
	}
}
