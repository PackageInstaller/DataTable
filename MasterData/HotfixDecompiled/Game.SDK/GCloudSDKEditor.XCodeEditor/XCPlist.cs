namespace GCloudSDKEditor.XCodeEditor
{
	public class XCPlist
	{
		private string plistPath;

		private bool plistModified;

		public XCPlist(string plistPath)
		{
			this.plistPath = plistPath;
		}

		public void Process(Hashtable plist)
		{
			Dictionary<string, object> dictionary = (Dictionary<string, object>)Plist.readPlist(plistPath);
			foreach (DictionaryEntry item in plist)
			{
				AddPlistItems((string)item.Key, item.Value, dictionary);
			}
			if (plistModified)
			{
				Plist.writeXml(dictionary, plistPath);
			}
		}

		public void AddPlistItems(string key, object value, Dictionary<string, object> dict)
		{
			UnityEngine.Debug.Log("AddPlistItems: key=" + key);
			if (dict.ContainsKey(key))
			{
				object obj = dict[key];
				UnityEngine.Debug.Log("old_value typeof=" + obj.GetType());
				UnityEngine.Debug.Log("value typeof=" + value.GetType());
				if (obj.GetType() == typeof(Dictionary<string, object>) && value.GetType() == typeof(Hashtable))
				{
					UnityEngine.Debug.Log("merge dict" + value?.ToString() + obj);
					Dictionary<string, object> dictionary = (Dictionary<string, object>)obj;
					Hashtable hashtable = (Hashtable)value;
					foreach (KeyValuePair<string, object> item in dictionary)
					{
						hashtable[item.Key] = item.Value;
					}
					dict[key] = hashtable;
				}
				else if (obj.GetType() == typeof(List<object>) && typeof(ArrayList).IsInstanceOfType(value))
				{
					UnityEngine.Debug.Log("merge array" + value?.ToString() + obj);
					ArrayList arrayList = value as ArrayList;
					foreach (object item2 in (List<object>)obj)
					{
						arrayList.Add(item2);
					}
					dict[key] = arrayList;
				}
				else
				{
					UnityEngine.Debug.Log("replace value" + value?.ToString() + obj);
					dict[key] = value;
				}
			}
			else
			{
				dict[key] = value;
			}
			plistModified = true;
		}
	}
}
