namespace GCloudSDKEditor.XCodeEditor
{
	public class XCMod
	{
		private Hashtable _datastore = new Hashtable();

		private ArrayList _libs;

		public string name { get; private set; }

		public string path { get; private set; }

		public string group
		{
			get
			{
				if (_datastore != null && _datastore.Contains("group"))
				{
					return (string)_datastore["group"];
				}
				return string.Empty;
			}
		}

		public ArrayList patches => GetArrayConfig("patches");

		public ArrayList libs
		{
			get
			{
				if (_libs == null)
				{
					ArrayList arrayConfig = GetArrayConfig("libs");
					_libs = new ArrayList(arrayConfig.Count);
					foreach (string item in arrayConfig)
					{
						UnityEngine.Debug.Log("Adding to Libs: " + item);
						_libs.Add(new XCModFile(item));
					}
				}
				return _libs;
			}
		}

		public ArrayList frameworks => GetArrayConfig("frameworks");

		public ArrayList headerpaths => GetArrayConfig("headerpaths");

		public ArrayList files => GetArrayConfig("files");

		public ArrayList folders => GetArrayConfig("folders");

		public ArrayList excludes => GetArrayConfig("excludes");

		public Hashtable build_settigs => GetTableConfig("build_settings");

		public ArrayList embed_binaries => GetArrayConfig("embed_binaries");

		public Hashtable info_plist => GetTableConfig("Info.plist");

		public Hashtable system_capabilities => GetTableConfig("system_capabilities");

		internal ArrayList GetArrayConfig(string key)
		{
			if (!string.IsNullOrEmpty(key) && _datastore.ContainsKey(key))
			{
				return (ArrayList)_datastore[key];
			}
			return new ArrayList();
		}

		internal Hashtable GetTableConfig(string key)
		{
			if (!string.IsNullOrEmpty(key) && _datastore.ContainsKey(key))
			{
				return (Hashtable)_datastore[key];
			}
			return new Hashtable();
		}

		public XCMod(string filename)
		{
			FileInfo fileInfo = new FileInfo(filename);
			if (!fileInfo.Exists)
			{
				UnityEngine.Debug.LogWarning("File does not exist.");
			}
			name = Path.GetFileNameWithoutExtension(filename);
			path = Path.GetDirectoryName(filename);
			StreamReader streamReader = fileInfo.OpenText();
			string text = streamReader.ReadToEnd();
			streamReader.Close();
			UnityEngine.Debug.Log(text);
			_datastore = (Hashtable)MiniJSON.jsonDecode(text);
			if (_datastore == null || _datastore.Count == 0)
			{
				UnityEngine.Debug.Log(text);
				throw new UnityException("Parse error in file " + Path.GetFileName(filename) + "! Check for typos such as unbalanced quotation marks, etc.");
			}
		}
	}
}
