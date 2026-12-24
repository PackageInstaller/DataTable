namespace GCloudSDKEditor.XCodeEditor
{
	public class PBXDictionary : Dictionary<string, object>
	{
		public void Append(PBXDictionary dictionary)
		{
			foreach (KeyValuePair<string, object> item in dictionary)
			{
				Add(item.Key, item.Value);
			}
		}

		public void Append<T>(PBXDictionary<T> dictionary) where T : PBXObject
		{
			foreach (KeyValuePair<string, T> item in dictionary)
			{
				Add(item.Key, item.Value);
			}
		}

		public void Append(PBXSortedDictionary dictionary)
		{
			foreach (KeyValuePair<string, object> item in dictionary)
			{
				Add(item.Key, item.Value);
			}
		}

		public void Append<T>(PBXSortedDictionary<T> dictionary) where T : PBXObject
		{
			foreach (KeyValuePair<string, T> item in dictionary)
			{
				Add(item.Key, item.Value);
			}
		}

		public static implicit operator bool(PBXDictionary x)
		{
			if (x != null)
			{
				return x.Count == 0;
			}
			return false;
		}

		public string ToCSV()
		{
			string text = string.Empty;
			using Enumerator enumerator = GetEnumerator();
			while (enumerator.MoveNext())
			{
				KeyValuePair<string, object> current = enumerator.Current;
				text += "<";
				text += current.Key;
				text += ", ";
				text += current.Value;
				text += ">, ";
			}
			return text;
		}

		public override string ToString()
		{
			return "{" + ToCSV() + "}";
		}
	}
}
