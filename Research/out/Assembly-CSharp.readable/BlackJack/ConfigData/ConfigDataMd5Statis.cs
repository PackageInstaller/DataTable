using System.Collections.Generic;
using BlackJack.ProjectU;

namespace BlackJack.ConfigData;

public sealed class ConfigDataMd5Statis : Singleton<ConfigDataMd5Statis>
{
	public const string mClientMD5ListPath = "Assets/GameProject/RuntimeAssets/ConfigData_ABS/Md5FileList.txt";

	private IDictionary<string, string> m_fileName2Md5s = new Dictionary<string, string>();

	public void Init(string p1)
	{
		string[] array = p1.Split('\r', '\n');
		foreach (string text in array)
		{
			if (!string.IsNullOrEmpty(text))
			{
				string[] array2 = text.Split(':');
				string key = array2[0].Trim();
				string value = array2[1].Trim();
				if (m_fileName2Md5s.ContainsKey(key))
				{
					m_fileName2Md5s.set_Item(key, value);
				}
				else
				{
					m_fileName2Md5s.Add(key, value);
				}
			}
		}
	}

	public IEnumerable<KeyValuePair<string, string>> GetFileName2Md5s()
	{
		return m_fileName2Md5s;
	}

	public bool TryGetFileMd5(string p1, out string p2)
	{
		return m_fileName2Md5s.TryGetValue(p1, out p2);
	}
}
