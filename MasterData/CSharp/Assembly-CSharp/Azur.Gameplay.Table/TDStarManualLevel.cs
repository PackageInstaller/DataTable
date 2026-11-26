using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDStarManualLevel
{
	public int rowOffset;

	public int id => TDBaseTable<TDStarManualLevelTable, TDStarManualLevel, int>.GetInstance().GetInt(rowOffset, 0);

	public int starManualId => TDBaseTable<TDStarManualLevelTable, TDStarManualLevel, int>.GetInstance().GetInt(rowOffset, 1);

	public int uiType => TDBaseTable<TDStarManualLevelTable, TDStarManualLevel, int>.GetInstance().GetInt(rowOffset, 2);

	public int position => TDBaseTable<TDStarManualLevelTable, TDStarManualLevel, int>.GetInstance().GetInt(rowOffset, 3);

	public int show => TDBaseTable<TDStarManualLevelTable, TDStarManualLevel, int>.GetInstance().GetInt(rowOffset, 4);

	public int order => TDBaseTable<TDStarManualLevelTable, TDStarManualLevel, int>.GetInstance().GetInt(rowOffset, 5);

	public LangString name => Singleton<TableMgr>.Instance.GetLangStr("star_manual_level", TDBaseTable<TDStarManualLevelTable, TDStarManualLevel, int>.GetInstance().GetVString(rowOffset, 6));

	public LangString desc => Singleton<TableMgr>.Instance.GetLangStr("star_manual_level", TDBaseTable<TDStarManualLevelTable, TDStarManualLevel, int>.GetInstance().GetVString(rowOffset, 7));

	public int cost => TDBaseTable<TDStarManualLevelTable, TDStarManualLevel, int>.GetInstance().GetInt(rowOffset, 8);

	public List<int> doubleTime => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDStarManualLevelTable, TDStarManualLevel, int>.GetInstance().GetVString(rowOffset, 9));

	public LangString doubleDesc => Singleton<TableMgr>.Instance.GetLangStr("star_manual_level", TDBaseTable<TDStarManualLevelTable, TDStarManualLevel, int>.GetInstance().GetVString(rowOffset, 10));

	public List<int> open => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDStarManualLevelTable, TDStarManualLevel, int>.GetInstance().GetVString(rowOffset, 11));

	public LangString openDesc => Singleton<TableMgr>.Instance.GetLangStr("star_manual_level", TDBaseTable<TDStarManualLevelTable, TDStarManualLevel, int>.GetInstance().GetVString(rowOffset, 12));

	public string unlockCondition => TDBaseTable<TDStarManualLevelTable, TDStarManualLevel, int>.GetInstance().GetVString(rowOffset, 13).value;

	public VString unlockConditionVStr => TDBaseTable<TDStarManualLevelTable, TDStarManualLevel, int>.GetInstance().GetVString(rowOffset, 13);

	public LangString unlockConditionText => Singleton<TableMgr>.Instance.GetLangStr("star_manual_level", TDBaseTable<TDStarManualLevelTable, TDStarManualLevel, int>.GetInstance().GetVString(rowOffset, 14));

	public int system => TDBaseTable<TDStarManualLevelTable, TDStarManualLevel, int>.GetInstance().GetInt(rowOffset, 15);

	public string point => TDBaseTable<TDStarManualLevelTable, TDStarManualLevel, int>.GetInstance().GetVString(rowOffset, 16).value;

	public VString pointVStr => TDBaseTable<TDStarManualLevelTable, TDStarManualLevel, int>.GetInstance().GetVString(rowOffset, 16);

	public string[] pic => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDStarManualLevelTable, TDStarManualLevel, int>.GetInstance().GetVString(rowOffset, 17));

	public string[] picBoss => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDStarManualLevelTable, TDStarManualLevel, int>.GetInstance().GetVString(rowOffset, 18));

	public string item => TDBaseTable<TDStarManualLevelTable, TDStarManualLevel, int>.GetInstance().GetVString(rowOffset, 19).value;

	public VString itemVStr => TDBaseTable<TDStarManualLevelTable, TDStarManualLevel, int>.GetInstance().GetVString(rowOffset, 19);

	public int monsterId => TDBaseTable<TDStarManualLevelTable, TDStarManualLevel, int>.GetInstance().GetInt(rowOffset, 20);

	public static bool operator ==(TDStarManualLevel left, TDStarManualLevel right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDStarManualLevel left, TDStarManualLevel right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDStarManualLevel? left, TDStarManualLevel? right)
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

	public static bool operator !=(TDStarManualLevel? left, TDStarManualLevel? right)
	{
		return !(left == right);
	}
}
