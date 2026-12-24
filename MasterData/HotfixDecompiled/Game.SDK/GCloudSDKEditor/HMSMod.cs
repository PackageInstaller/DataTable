namespace GCloudSDKEditor
{
	public class HMSMod
	{
		private Hashtable _datastore = new Hashtable();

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

		public ArrayList DependencyPackages => GetArrayConfig("DependencyPackages");

		public ArrayList overrides => GetArrayConfig("overrides");

		public ArrayList RuntimePackages => GetArrayConfig("RuntimePackages");

		public string importCode
		{
			get
			{
				if (_datastore != null && _datastore.Contains("entryAbilityImportAdditions"))
				{
					return (string)_datastore["entryAbilityImportAdditions"];
				}
				return string.Empty;
			}
		}

		public string staticCode
		{
			get
			{
				if (_datastore != null && _datastore.Contains("entryAbilityStaticInitializationAdditions"))
				{
					return (string)_datastore["entryAbilityStaticInitializationAdditions"];
				}
				return string.Empty;
			}
		}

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

		public string getValue(string key)
		{
			if (!string.IsNullOrEmpty(key) && _datastore.ContainsKey(key))
			{
				return (string)_datastore[key];
			}
			return string.Empty;
		}

		public HMSMod(string filename)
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
