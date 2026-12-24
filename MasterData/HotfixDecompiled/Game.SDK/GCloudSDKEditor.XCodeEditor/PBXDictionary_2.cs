namespace GCloudSDKEditor.XCodeEditor
{
	public class PBXDictionary<T> : Dictionary<string, T> where T : PBXObject
	{
		public PBXDictionary()
		{
		}

		public PBXDictionary(PBXDictionary genericDictionary)
		{
			foreach (KeyValuePair<string, object> item in genericDictionary)
			{
				if (((string)((PBXDictionary)item.Value)["isa"]).CompareTo(typeof(T).Name) == 0)
				{
					T value = (T)Activator.CreateInstance(typeof(T), item.Key, (PBXDictionary)item.Value);
					Add(item.Key, value);
				}
			}
		}

		public PBXDictionary(PBXSortedDictionary genericDictionary)
		{
			foreach (KeyValuePair<string, object> item in genericDictionary)
			{
				if (((string)((PBXDictionary)item.Value)["isa"]).CompareTo(typeof(T).Name) == 0)
				{
					T value = (T)Activator.CreateInstance(typeof(T), item.Key, (PBXDictionary)item.Value);
					Add(item.Key, value);
				}
			}
		}

		public void Add(T newObject)
		{
			Add(newObject.guid, newObject);
		}

		public void Append(PBXDictionary<T> dictionary)
		{
			foreach (KeyValuePair<string, T> item in dictionary)
			{
				Add(item.Key, item.Value);
			}
		}
	}
}
