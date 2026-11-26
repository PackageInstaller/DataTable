using System.Collections.Generic;
using System.Text;
using Lens.Framework.Utility;
using Lens.Gameplay.Modules.Azur;

namespace Lens.Gameplay.Modules.BigWorld;

internal sealed class BagNewRedDotSeenSet
{
	private readonly string m_storagePrefix;

	private readonly HashSet<int> m_seen = new HashSet<int>();

	private bool m_loaded;

	private uint m_loadedPlayerId;

	public BagNewRedDotSeenSet(string storagePrefix)
	{
		m_storagePrefix = storagePrefix;
	}

	public static bool TryParseGuid(string nodeName, out int guid)
	{
		guid = 0;
		if (string.IsNullOrEmpty(nodeName))
		{
			return false;
		}
		int num = nodeName.LastIndexOf('_');
		if (num < 0 || num >= nodeName.Length - 1)
		{
			return false;
		}
		return int.TryParse(nodeName.Substring(num + 1), out guid);
	}

	public bool IsSeen(int guid, string legacyKey)
	{
		EnsureLoaded();
		if (m_seen.Contains(guid))
		{
			return true;
		}
		if (string.IsNullOrEmpty(legacyKey) || !PlayerPrefsUtility.HasKey(legacyKey))
		{
			return false;
		}
		m_seen.Add(guid);
		return true;
	}

	public bool TryMark(int guid)
	{
		EnsureLoaded();
		return m_seen.Add(guid);
	}

	public void Save()
	{
		if (!m_loaded)
		{
			return;
		}
		StringBuilder stringBuilder = new StringBuilder(m_seen.Count * 8);
		bool flag = true;
		foreach (int item in m_seen)
		{
			if (!flag)
			{
				stringBuilder.Append(',');
			}
			flag = false;
			stringBuilder.Append(item);
		}
		PlayerPrefsUtility.SetString(StorageKey(m_loadedPlayerId), stringBuilder.ToString());
	}

	private void EnsureLoaded()
	{
		uint num = ((AzurWorld.playerMgr != null) ? AzurWorld.playerMgr.myPlayerId : 0u);
		if (m_loaded && m_loadedPlayerId == num)
		{
			return;
		}
		m_seen.Clear();
		m_loaded = true;
		m_loadedPlayerId = num;
		string key = StorageKey(num);
		if (!PlayerPrefsUtility.HasKey(key))
		{
			return;
		}
		string text = PlayerPrefsUtility.GetString(key);
		if (string.IsNullOrEmpty(text))
		{
			return;
		}
		string[] array = text.Split(',');
		for (int i = 0; i < array.Length; i++)
		{
			if (int.TryParse(array[i], out var result))
			{
				m_seen.Add(result);
			}
		}
	}

	private string StorageKey(uint playerId)
	{
		return m_storagePrefix + playerId;
	}
}
