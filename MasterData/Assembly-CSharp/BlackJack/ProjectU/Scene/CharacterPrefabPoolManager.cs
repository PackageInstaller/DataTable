using System;
using System.Collections.Generic;
using System.Text;
using BlackJack.BJFramework.Runtime.Resource;
using BlackJack.ProjectU.Common;
using UnityEngine;

namespace BlackJack.ProjectU.Scene;

public class CharacterPrefabPoolManager : MonoSingleton<CharacterPrefabPoolManager>
{
	private readonly Dictionary<string, PrefabPoolItem> m_characterPoolDictionary = new Dictionary<string, PrefabPoolItem>();

	private readonly List<string> m_characterPoolNameQueue = new List<string>();

	private readonly Dictionary<string, int> m_poolBundleCountDic = new Dictionary<string, int>();

	private readonly List<string> m_tempPoolList = new List<string>(20);

	private int m_souShenCharacterMaxSize = 12;

	private int m_souShenCharacterMinSize = 8;

	private int m_normalCharacterMaxSize = 15;

	private int m_normalCharacterMinSize = 15;

	private int m_characterSpineMaxSize = 4;

	private int m_characterSpineMinSize = 4;

	private readonly GameObject[] m_characterPoolParent = new GameObject[4];

	protected override void Init()
	{
		base.Init();
		EventOnQualityChange();
	}

	protected override void UnInit()
	{
		base.UnInit();
		CleanAllPool();
	}

	public Transform Spawn(string p1, Transform p2, Transform p3, CharResType p4)
	{
		int count = m_characterPoolDictionary.Count;
		Transform transform = GetOrAddCharacterPoolItem(p1, p2, p4).Spawn(p3);
		transform.localScale = p2.localScale;
		if (count != m_characterPoolDictionary.Count)
		{
			TryDeleteCharacterPool();
		}
		return transform;
	}

	public void DeSpawn(Transform p1)
	{
		if (!(p1 == null))
		{
			PrefabPoolItem characterPoolItem = GetCharacterPoolItem(p1);
			if (characterPoolItem != null)
			{
				characterPoolItem.Despawn(p1);
			}
			else
			{
				UnityEngine.Object.Destroy(p1.gameObject);
			}
		}
	}

	public void CleanAllPool()
	{
		foreach (string item in m_characterPoolNameQueue)
		{
			if (m_characterPoolDictionary.TryGetValue(item, out var value))
			{
				value.Release();
				UnityEngine.Object.Destroy(value.gameObject);
			}
		}
		m_characterPoolNameQueue.Clear();
		m_characterPoolDictionary.Clear();
		m_poolBundleCountDic.Clear();
	}

	public void CleanUnusedPool(CharResType p1 = CharResType.Max, bool p2 = false)
	{
		if (TryCleanUnusedPool(p1, null))
		{
			ResourceManager.Instance.CleanUnusedAssetsCache();
			if (p2)
			{
				ResourceManager.Instance.UnloadUnusedAssets();
			}
			else
			{
				ResourceManager.Instance.UnloadUnusedResourceAll();
			}
		}
	}

	public bool ReleasePoolByName(string p1, bool p2 = false)
	{
		if (string.IsNullOrEmpty(p1))
		{
			return false;
		}
		if (!m_characterPoolDictionary.TryGetValue(p1, out var value) || value == null)
		{
			return false;
		}
		string resPath = value.m_resPath;
		string bundleName = value.m_bundleName;
		DecreaseBundleRefCount(bundleName);
		bool flag = GetBundleRefCount(bundleName) <= 0;
		value.Release();
		UnityEngine.Object.Destroy(value.gameObject);
		m_characterPoolDictionary.Remove(p1);
		m_characterPoolNameQueue.Remove(p1);
		if (!p2)
		{
			if (flag && !string.IsNullOrEmpty(resPath))
			{
				ResourceManager.Instance.UnloadBundleByAsset(resPath, p2: true);
			}
			ResourceManager.Instance.CleanUnusedAssetsCache();
			ResourceManager.Instance.UnloadUnusedAssets();
		}
		return true;
	}

	private PrefabPoolItem GetCharacterPoolItem(Transform p1)
	{
		if (p1 == null)
		{
			return null;
		}
		m_characterPoolDictionary.TryGetValue(p1.name, out var value);
		return value;
	}

	private PrefabPoolItem GetOrAddCharacterPoolItem(string p1, Transform p2, CharResType p3)
	{
		if (p2 == null)
		{
			return null;
		}
		string text = p2.name;
		if (!m_characterPoolDictionary.TryGetValue(text, out var value))
		{
			GameObject gameObject = new GameObject(text);
			gameObject.SetParent(GetPoolParent(p3));
			m_characterPoolNameQueue.Add(text);
			value = gameObject.AddComponent<PrefabPoolItem>();
			value.Init(p1, gameObject.transform, p2, p3);
			m_characterPoolDictionary.set_Item(text, value);
		}
		else
		{
			DecreaseBundleRefCount(value.m_bundleName);
			value.UpdatePool(p1, p2);
		}
		IncreaseBundleRefCount(value.m_bundleName);
		if (m_characterPoolNameQueue.Count > 1)
		{
			m_characterPoolNameQueue.Remove(text);
			m_characterPoolNameQueue.Add(text);
		}
		return value;
	}

	private void IncreaseBundleRefCount(string p1)
	{
		if (!string.IsNullOrEmpty(p1))
		{
			int value = 0;
			if (m_poolBundleCountDic.TryGetValue(p1, out value))
			{
				m_poolBundleCountDic.set_Item(p1, value + 1);
			}
			else
			{
				m_poolBundleCountDic.set_Item(p1, 1);
			}
		}
	}

	private void DecreaseBundleRefCount(string p1)
	{
		if (string.IsNullOrEmpty(p1))
		{
			return;
		}
		int value = 0;
		if (m_poolBundleCountDic.TryGetValue(p1, out value))
		{
			if (value > 1)
			{
				m_poolBundleCountDic.set_Item(p1, value - 1);
			}
			else
			{
				m_poolBundleCountDic.Remove(p1);
			}
		}
	}

	private int GetBundleRefCount(string p1)
	{
		if (string.IsNullOrEmpty(p1))
		{
			return 0;
		}
		int value = 0;
		if (m_poolBundleCountDic.TryGetValue(p1, out value))
		{
			return value;
		}
		return 0;
	}

	private void TryDeleteCharacterPool()
	{
		List<string> list = new List<string>();
		if (GetPoolCount(CharResType.NormalCharacter) > m_normalCharacterMaxSize)
		{
			StartDeleteCharacterPool(CharResType.NormalCharacter, m_normalCharacterMinSize, list);
		}
		if (GetPoolCount(CharResType.Spine) > m_characterSpineMaxSize)
		{
			StartDeleteCharacterPool(CharResType.Spine, m_characterSpineMinSize, list);
		}
		if (GetPoolCount(CharResType.SouShenCharacter) > m_souShenCharacterMaxSize)
		{
			StartDeleteCharacterPool(CharResType.SouShenCharacter, m_souShenCharacterMinSize, list);
		}
		if (list.Count <= 0)
		{
			return;
		}
		foreach (string item in list)
		{
			ResourceManager.Instance.UnloadBundleByAsset(item, p2: true);
		}
		list.Clear();
		ResourceManager.Instance.CleanUnusedAssetsCache();
		ResourceManager.Instance.UnloadUnusedResourceAll();
	}

	private bool StartDeleteCharacterPool(CharResType p1, int p2, List<string> p3)
	{
		bool result = false;
		int num = 0;
		int num2 = m_characterPoolDictionary.Count;
		int num3 = GetPoolCount(p1);
		while (num < num2 && num3 > p2)
		{
			string key = m_characterPoolNameQueue.get_Item(num);
			PrefabPoolItem prefabPoolItem = m_characterPoolDictionary.get_Item(key);
			if (prefabPoolItem != null && prefabPoolItem.CharResType == p1 && prefabPoolItem.IsUnusedPoolItem())
			{
				DecreaseBundleRefCount(prefabPoolItem.m_bundleName);
				if (p3 != null && GetBundleRefCount(prefabPoolItem.m_bundleName) <= 0)
				{
					p3.Add(prefabPoolItem.m_resPath);
				}
				prefabPoolItem.Release();
				UnityEngine.Object.Destroy(prefabPoolItem.gameObject);
				m_characterPoolDictionary.Remove(key);
				m_characterPoolNameQueue.RemoveAt(num);
				result = true;
				num2--;
				num3--;
			}
			else
			{
				num++;
			}
		}
		return result;
	}

	private GameObject GetPoolParent(CharResType p1)
	{
		GameObject gameObject;
		if (p1 == CharResType.Max || p1 == CharResType.None)
		{
			gameObject = base.gameObject;
		}
		else
		{
			gameObject = m_characterPoolParent[(uint)p1];
			if (gameObject == null)
			{
				gameObject = new GameObject(Enum.GetName(p1.GetType(), p1));
				gameObject.SetParent(base.gameObject);
				m_characterPoolParent[(uint)p1] = gameObject;
			}
		}
		return gameObject;
	}

	private int GetPoolCount(CharResType p1)
	{
		int num = 0;
		if (p1 == CharResType.Max)
		{
			for (int i = 0; i < 4; i++)
			{
				num += GetPoolCount((CharResType)i);
			}
		}
		else
		{
			foreach (KeyValuePair<string, PrefabPoolItem> item in m_characterPoolDictionary)
			{
				if (item.Value.CharResType == p1)
				{
					num++;
				}
			}
		}
		return num;
	}

	private bool TryCleanUnusedPool(CharResType p1, List<string> p2)
	{
		bool flag = false;
		if (p1 == CharResType.Max)
		{
			for (int i = 1; i < 4; i++)
			{
				flag |= TryCleanUnusedPool((CharResType)i, p2);
			}
			return flag;
		}
		List<string> tempPoolList = m_tempPoolList;
		foreach (string item in m_characterPoolNameQueue)
		{
			if (m_characterPoolDictionary.TryGetValue(item, out var value) && value.CharResType == p1 && value.IsUnusedPoolItem())
			{
				tempPoolList.Add(item);
			}
		}
		foreach (string item2 in tempPoolList)
		{
			if (m_characterPoolDictionary.TryGetValue(item2, out var value2))
			{
				DecreaseBundleRefCount(value2.m_bundleName);
				if (p2 != null && GetBundleRefCount(value2.m_bundleName) == 0)
				{
					p2.Add(value2.m_resPath);
				}
				value2.Release();
				UnityEngine.Object.Destroy(value2.gameObject);
				m_characterPoolDictionary.Remove(item2);
				m_characterPoolNameQueue.Remove(item2);
			}
		}
		flag = tempPoolList.Count > 0;
		tempPoolList.Clear();
		return flag;
	}

	private void EventOnQualityChange()
	{
		bool flag = DeviceInfoRatingHelper._0024sob();
		m_normalCharacterMaxSize = 15;
		m_normalCharacterMinSize = 10;
		m_characterSpineMaxSize = 15;
		m_characterSpineMinSize = 10;
		m_souShenCharacterMaxSize = 24;
		m_souShenCharacterMinSize = 12;
		if (flag)
		{
			m_normalCharacterMaxSize = 10;
			m_normalCharacterMinSize = 5;
			m_characterSpineMaxSize = 5;
			m_characterSpineMinSize = 2;
			m_souShenCharacterMaxSize = 16;
			m_souShenCharacterMinSize = 8;
		}
	}

	public string GetCharacterInfoString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine($"TotalCount: {m_characterPoolNameQueue.Count}, NormalCharacter: {GetPoolCount(CharResType.NormalCharacter)}, Spine: {GetPoolCount(CharResType.Spine)}, SouShen: {GetPoolCount(CharResType.SouShenCharacter)}");
		int num = 1;
		foreach (KeyValuePair<string, PrefabPoolItem> item in m_characterPoolDictionary)
		{
			stringBuilder.AppendLine(num + "、" + item.Value);
			num++;
		}
		return stringBuilder.ToString();
	}
}
