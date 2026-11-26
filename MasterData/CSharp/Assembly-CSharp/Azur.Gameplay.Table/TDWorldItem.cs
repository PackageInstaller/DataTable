using System.Collections.Generic;
using Azur.Core.Collection;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Azur.Gameplay.Log;
using Lens.Framework.Core;
using UnityEngine;

namespace Azur.Gameplay.Table;

public struct TDWorldItem
{
	private Dictionary<int, string> m_BrgHashIdToAssetPathCache;

	public int rowOffset;

	public int id => TDBaseTable<TDWorldItemTable, TDWorldItem, int>.GetInstance().GetInt(rowOffset, 0);

	public string[] resPath => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDWorldItemTable, TDWorldItem, int>.GetInstance().GetVString(rowOffset, 1));

	public Dictionary<int, int> skillList => Singleton<TableMgr>.Instance.GetIntIntDict(TDBaseTable<TDWorldItemTable, TDWorldItem, int>.GetInstance().GetVString(rowOffset, 2));

	public List<List<string>> skillBytesPath => Singleton<TableMgr>.Instance.GetListListStr(TDBaseTable<TDWorldItemTable, TDWorldItem, int>.GetInstance().GetVString(rowOffset, 3));

	public int templateId => TDBaseTable<TDWorldItemTable, TDWorldItem, int>.GetInstance().GetInt(rowOffset, 4);

	public int overwriteId => TDBaseTable<TDWorldItemTable, TDWorldItem, int>.GetInstance().GetInt(rowOffset, 5);

	public float rewardHeight => TDBaseTable<TDWorldItemTable, TDWorldItem, int>.GetInstance().GetFloat(rowOffset, 6);

	public List<int> splitTypeList => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDWorldItemTable, TDWorldItem, int>.GetInstance().GetVString(rowOffset, 7));

	public List<string> transToHash => Singleton<TableMgr>.Instance.GetListStr(TDBaseTable<TDWorldItemTable, TDWorldItem, int>.GetInstance().GetVString(rowOffset, 8));

	public List<int> lodIndex => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDWorldItemTable, TDWorldItem, int>.GetInstance().GetVString(rowOffset, 9));

	public List<int> splitType => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDWorldItemTable, TDWorldItem, int>.GetInstance().GetVString(rowOffset, 10));

	public List<List<string>> resMeshPathList => Singleton<TableMgr>.Instance.GetListListStr(TDBaseTable<TDWorldItemTable, TDWorldItem, int>.GetInstance().GetVString(rowOffset, 11));

	public List<List<string>> resEffectPathList => Singleton<TableMgr>.Instance.GetListListStr(TDBaseTable<TDWorldItemTable, TDWorldItem, int>.GetInstance().GetVString(rowOffset, 12));

	public List<List<string>> resPrefabPathList => Singleton<TableMgr>.Instance.GetListListStr(TDBaseTable<TDWorldItemTable, TDWorldItem, int>.GetInstance().GetVString(rowOffset, 13));

	public List<int> resBrgMeshAssetHashList => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDWorldItemTable, TDWorldItem, int>.GetInstance().GetVString(rowOffset, 14));

	public List<List<string>> resBrgMeshPathList => Singleton<TableMgr>.Instance.GetListListStr(TDBaseTable<TDWorldItemTable, TDWorldItem, int>.GetInstance().GetVString(rowOffset, 15));

	public List<int> resBrgMatAssetHashList => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDWorldItemTable, TDWorldItem, int>.GetInstance().GetVString(rowOffset, 16));

	public List<List<string>> resBrgMatPathList => Singleton<TableMgr>.Instance.GetListListStr(TDBaseTable<TDWorldItemTable, TDWorldItem, int>.GetInstance().GetVString(rowOffset, 17));

	public List<List<string>> meshPath => Singleton<TableMgr>.Instance.GetListListStr(TDBaseTable<TDWorldItemTable, TDWorldItem, int>.GetInstance().GetVString(rowOffset, 18));

	public List<List<string>> effectPath => Singleton<TableMgr>.Instance.GetListListStr(TDBaseTable<TDWorldItemTable, TDWorldItem, int>.GetInstance().GetVString(rowOffset, 19));

	public string aabb => TDBaseTable<TDWorldItemTable, TDWorldItem, int>.GetInstance().GetVString(rowOffset, 20).value;

	public VString aabbVStr => TDBaseTable<TDWorldItemTable, TDWorldItem, int>.GetInstance().GetVString(rowOffset, 20);

	public string streamixPrefabHash => TDBaseTable<TDWorldItemTable, TDWorldItem, int>.GetInstance().GetVString(rowOffset, 21).value;

	public VString streamixPrefabHashVStr => TDBaseTable<TDWorldItemTable, TDWorldItem, int>.GetInstance().GetVString(rowOffset, 21);

	public int useVirtualState => TDBaseTable<TDWorldItemTable, TDWorldItem, int>.GetInstance().GetInt(rowOffset, 22);

	public bool GetShouldUseVirtualState()
	{
		return useVirtualState == 1;
	}

	public string GetResourcePath()
	{
		if (resPath.Length == 0)
		{
			MJLog.LogError("WorldItem表 | resPath为空, 需要策划检查表格, WorldItemId: {0}", id, ELogModule.WorldItem);
			return string.Empty;
		}
		return resPath[0];
	}

	public string GetFieldResourcePath()
	{
		return resPath[1];
	}

	public Dictionary<int, int> GetSkillList()
	{
		return skillList;
	}

	public Dictionary<string, string> GetAssetPathDict()
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		List<string> transToHashList = GetTransToHashList();
		int num = 0;
		foreach (List<string> resEffectPath in resEffectPathList)
		{
			dictionary.Add(transToHashList.get_Item(num++), resEffectPath.get_Item(0));
		}
		foreach (List<string> resPrefabPath in resPrefabPathList)
		{
			dictionary.Add(transToHashList.get_Item(num++), resPrefabPath.get_Item(0));
		}
		foreach (List<string> resMeshPath in resMeshPathList)
		{
			dictionary.Add(transToHashList.get_Item(num++), resMeshPath.get_Item(0));
		}
		return dictionary;
	}

	public List<int> GetBrgMatDataHashList()
	{
		return resBrgMatAssetHashList;
	}

	public List<int> GetBrgMeshDataHashList()
	{
		return resBrgMeshAssetHashList;
	}

	public List<List<string>> GetBrgMatDataPathList()
	{
		return resBrgMatPathList;
	}

	public List<List<string>> GetBrgMeshDataPathList()
	{
		return resBrgMeshPathList;
	}

	public List<string> GetTransToHashList()
	{
		return transToHash;
	}

	public List<int> GetLodIndexList()
	{
		return lodIndex;
	}

	public List<int> GetSplitTypeList()
	{
		return splitType;
	}

	private Vector3 GetAABBParseData(int dataIndex)
	{
		SpanSplitEnumerator spanSplitEnumerator = aabbVStr.value.SplitSpan('|');
		while (spanSplitEnumerator.MoveNext())
		{
			if (dataIndex-- == 0)
			{
				return spanSplitEnumerator.Current.SpanParseVector3('#');
			}
		}
		return Vector3.zero;
	}

	public bool IsHasAABBData()
	{
		if (aabbVStr.value != null)
		{
			return !aabbVStr.value.Equals("");
		}
		return false;
	}

	public Vector3 GetWorldItemAABBCenter()
	{
		if (!IsHasAABBData())
		{
			return Vector3.zero;
		}
		return (GetAABBParseData(0) + GetAABBParseData(1)) * 0.5f;
	}

	public Vector3 GetWorldItemAABBSize()
	{
		if (!IsHasAABBData())
		{
			return Vector3.zero;
		}
		return GetAABBParseData(1) - GetAABBParseData(0);
	}

	public Vector3 GetAABBMax()
	{
		if (!IsHasAABBData())
		{
			return Vector3.zero;
		}
		return GetAABBParseData(1);
	}

	public Vector3 GetAABBMin()
	{
		if (!IsHasAABBData())
		{
			return Vector3.zero;
		}
		return GetAABBParseData(0);
	}

	public static bool operator ==(TDWorldItem left, TDWorldItem right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDWorldItem left, TDWorldItem right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDWorldItem? left, TDWorldItem? right)
	{
		if (left.HasValue ^ right.HasValue)
		{
			if (!left.HasValue)
			{
				return right.Value.rowOffset == 0;
			}
			return left.Value.rowOffset == 0;
		}
		return left.GetValueOrDefault() == right.GetValueOrDefault();
	}

	public static bool operator !=(TDWorldItem? left, TDWorldItem? right)
	{
		return !(left == right);
	}
}
