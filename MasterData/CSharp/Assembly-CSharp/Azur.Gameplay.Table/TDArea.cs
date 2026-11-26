using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDArea
{
	public int rowOffset;

	public IReadOnlyList<IReadOnlyList<int>> UnlockConditionList => Singleton<TableMgr>.Instance.GetListListInt(unlockConditionVStr);

	public IReadOnlyList<float> CoordinateList => coordinate;

	public IReadOnlyList<float> JumpCoordinateList => jumpCoordinate;

	public int areaId => TDBaseTable<TDAreaTable, TDArea, int>.GetInstance().GetInt(rowOffset, 0);

	public int sortID => TDBaseTable<TDAreaTable, TDArea, int>.GetInstance().GetInt(rowOffset, 1);

	public LangString areaName => Singleton<TableMgr>.Instance.GetLangStr("area", TDBaseTable<TDAreaTable, TDArea, int>.GetInstance().GetVString(rowOffset, 2));

	public string[] icon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDAreaTable, TDArea, int>.GetInstance().GetVString(rowOffset, 3));

	public string[] iconKiboDuelArea => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDAreaTable, TDArea, int>.GetInstance().GetVString(rowOffset, 4));

	public string[] areaKiboDuelBg => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDAreaTable, TDArea, int>.GetInstance().GetVString(rowOffset, 5));

	public string unlockCondition => TDBaseTable<TDAreaTable, TDArea, int>.GetInstance().GetVString(rowOffset, 6).value;

	public VString unlockConditionVStr => TDBaseTable<TDAreaTable, TDArea, int>.GetInstance().GetVString(rowOffset, 6);

	public List<float> coordinate => Singleton<TableMgr>.Instance.GetListFloat(TDBaseTable<TDAreaTable, TDArea, int>.GetInstance().GetVString(rowOffset, 7));

	public int mapExpand => TDBaseTable<TDAreaTable, TDArea, int>.GetInstance().GetInt(rowOffset, 8);

	public List<float> jumpCoordinate => Singleton<TableMgr>.Instance.GetListFloat(TDBaseTable<TDAreaTable, TDArea, int>.GetInstance().GetVString(rowOffset, 9));

	public int worldAreaId => TDBaseTable<TDAreaTable, TDArea, int>.GetInstance().GetInt(rowOffset, 10);

	public int sceneId => TDBaseTable<TDAreaTable, TDArea, int>.GetInstance().GetInt(rowOffset, 11);

	public LangString domainDesc => Singleton<TableMgr>.Instance.GetLangStr("area", TDBaseTable<TDAreaTable, TDArea, int>.GetInstance().GetVString(rowOffset, 12));

	public bool isShowName => TDBaseTable<TDAreaTable, TDArea, int>.GetInstance().GetBool(rowOffset, 13);

	public int exploreMap => TDBaseTable<TDAreaTable, TDArea, int>.GetInstance().GetInt(rowOffset, 14);

	public string[] manyKiboTag => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDAreaTable, TDArea, int>.GetInstance().GetVString(rowOffset, 15));

	public string manyKiboNameOutLine => TDBaseTable<TDAreaTable, TDArea, int>.GetInstance().GetVString(rowOffset, 16).value;

	public VString manyKiboNameOutLineVStr => TDBaseTable<TDAreaTable, TDArea, int>.GetInstance().GetVString(rowOffset, 16);

	public string[] manyKiboCellBg => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDAreaTable, TDArea, int>.GetInstance().GetVString(rowOffset, 17));

	public string[] manyKiboInfoBg => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDAreaTable, TDArea, int>.GetInstance().GetVString(rowOffset, 18));

	public int kiboArea => TDBaseTable<TDAreaTable, TDArea, int>.GetInstance().GetInt(rowOffset, 19);

	public static bool operator ==(TDArea left, TDArea right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDArea left, TDArea right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDArea? left, TDArea? right)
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

	public static bool operator !=(TDArea? left, TDArea? right)
	{
		return !(left == right);
	}
}
