using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDDungeonCrisiscrusade
{
	public int rowOffset;

	public int id => TDBaseTable<TDDungeonCrisiscrusadeTable, TDDungeonCrisiscrusade, int>.GetInstance().GetInt(rowOffset, 0);

	public LangString name => Singleton<TableMgr>.Instance.GetLangStr("dungeon_crisiscrusade", TDBaseTable<TDDungeonCrisiscrusadeTable, TDDungeonCrisiscrusade, int>.GetInstance().GetVString(rowOffset, 1));

	public int difftype => TDBaseTable<TDDungeonCrisiscrusadeTable, TDDungeonCrisiscrusade, int>.GetInstance().GetInt(rowOffset, 2);

	public int difficulty => TDBaseTable<TDDungeonCrisiscrusadeTable, TDDungeonCrisiscrusade, int>.GetInstance().GetInt(rowOffset, 3);

	public LangString recommendedlevel => Singleton<TableMgr>.Instance.GetLangStr("dungeon_crisiscrusade", TDBaseTable<TDDungeonCrisiscrusadeTable, TDDungeonCrisiscrusade, int>.GetInstance().GetVString(rowOffset, 4));

	public List<int> recommendedelement => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDDungeonCrisiscrusadeTable, TDDungeonCrisiscrusade, int>.GetInstance().GetVString(rowOffset, 5));

	public string[] recruitPic => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDDungeonCrisiscrusadeTable, TDDungeonCrisiscrusade, int>.GetInstance().GetVString(rowOffset, 6));

	public string[] recruitBg => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDDungeonCrisiscrusadeTable, TDDungeonCrisiscrusade, int>.GetInstance().GetVString(rowOffset, 7));

	public string[] bossPic => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDDungeonCrisiscrusadeTable, TDDungeonCrisiscrusade, int>.GetInstance().GetVString(rowOffset, 8));

	public List<float> bossPicPos => Singleton<TableMgr>.Instance.GetListFloat(TDBaseTable<TDDungeonCrisiscrusadeTable, TDDungeonCrisiscrusade, int>.GetInstance().GetVString(rowOffset, 9));

	public string mainReward => TDBaseTable<TDDungeonCrisiscrusadeTable, TDDungeonCrisiscrusade, int>.GetInstance().GetVString(rowOffset, 10).value;

	public VString mainRewardVStr => TDBaseTable<TDDungeonCrisiscrusadeTable, TDDungeonCrisiscrusade, int>.GetInstance().GetVString(rowOffset, 10);

	public int sortId => TDBaseTable<TDDungeonCrisiscrusadeTable, TDDungeonCrisiscrusade, int>.GetInstance().GetInt(rowOffset, 11);

	public LangString entrustNpc => Singleton<TableMgr>.Instance.GetLangStr("dungeon_crisiscrusade", TDBaseTable<TDDungeonCrisiscrusadeTable, TDDungeonCrisiscrusade, int>.GetInstance().GetVString(rowOffset, 12));

	public LangString introduce => Singleton<TableMgr>.Instance.GetLangStr("dungeon_crisiscrusade", TDBaseTable<TDDungeonCrisiscrusadeTable, TDDungeonCrisiscrusade, int>.GetInstance().GetVString(rowOffset, 13));

	public int dungeonId => TDBaseTable<TDDungeonCrisiscrusadeTable, TDDungeonCrisiscrusade, int>.GetInstance().GetInt(rowOffset, 14);

	public string rewardShow => TDBaseTable<TDDungeonCrisiscrusadeTable, TDDungeonCrisiscrusade, int>.GetInstance().GetVString(rowOffset, 15).value;

	public VString rewardShowVStr => TDBaseTable<TDDungeonCrisiscrusadeTable, TDDungeonCrisiscrusade, int>.GetInstance().GetVString(rowOffset, 15);

	public List<int> challengeReward => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDDungeonCrisiscrusadeTable, TDDungeonCrisiscrusade, int>.GetInstance().GetVString(rowOffset, 16));

	public string starRewardShow1 => TDBaseTable<TDDungeonCrisiscrusadeTable, TDDungeonCrisiscrusade, int>.GetInstance().GetVString(rowOffset, 17).value;

	public VString starRewardShow1VStr => TDBaseTable<TDDungeonCrisiscrusadeTable, TDDungeonCrisiscrusade, int>.GetInstance().GetVString(rowOffset, 17);

	public string starRewardShow2 => TDBaseTable<TDDungeonCrisiscrusadeTable, TDDungeonCrisiscrusade, int>.GetInstance().GetVString(rowOffset, 18).value;

	public VString starRewardShow2VStr => TDBaseTable<TDDungeonCrisiscrusadeTable, TDDungeonCrisiscrusade, int>.GetInstance().GetVString(rowOffset, 18);

	public string starRewardShow3 => TDBaseTable<TDDungeonCrisiscrusadeTable, TDDungeonCrisiscrusade, int>.GetInstance().GetVString(rowOffset, 19).value;

	public VString starRewardShow3VStr => TDBaseTable<TDDungeonCrisiscrusadeTable, TDDungeonCrisiscrusade, int>.GetInstance().GetVString(rowOffset, 19);

	public string taskShow => TDBaseTable<TDDungeonCrisiscrusadeTable, TDDungeonCrisiscrusade, int>.GetInstance().GetVString(rowOffset, 20).value;

	public VString taskShowVStr => TDBaseTable<TDDungeonCrisiscrusadeTable, TDDungeonCrisiscrusade, int>.GetInstance().GetVString(rowOffset, 20);

	public string taskUnlock => TDBaseTable<TDDungeonCrisiscrusadeTable, TDDungeonCrisiscrusade, int>.GetInstance().GetVString(rowOffset, 21).value;

	public VString taskUnlockVStr => TDBaseTable<TDDungeonCrisiscrusadeTable, TDDungeonCrisiscrusade, int>.GetInstance().GetVString(rowOffset, 21);

	public List<int> tag => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDDungeonCrisiscrusadeTable, TDDungeonCrisiscrusade, int>.GetInstance().GetVString(rowOffset, 22));

	public int level => TDBaseTable<TDDungeonCrisiscrusadeTable, TDDungeonCrisiscrusade, int>.GetInstance().GetInt(rowOffset, 23);

	public LangString dungeonTarget => Singleton<TableMgr>.Instance.GetLangStr("dungeon_crisiscrusade", TDBaseTable<TDDungeonCrisiscrusadeTable, TDDungeonCrisiscrusade, int>.GetInstance().GetVString(rowOffset, 24));

	public List<int> stamina => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDDungeonCrisiscrusadeTable, TDDungeonCrisiscrusade, int>.GetInstance().GetVString(rowOffset, 25));

	public int contributionvalue => TDBaseTable<TDDungeonCrisiscrusadeTable, TDDungeonCrisiscrusade, int>.GetInstance().GetInt(rowOffset, 26);

	public List<List<int>> percompletetime => Singleton<TableMgr>.Instance.GetListListInt(TDBaseTable<TDDungeonCrisiscrusadeTable, TDDungeonCrisiscrusade, int>.GetInstance().GetVString(rowOffset, 27));

	public static bool operator ==(TDDungeonCrisiscrusade left, TDDungeonCrisiscrusade right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDDungeonCrisiscrusade left, TDDungeonCrisiscrusade right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDDungeonCrisiscrusade? left, TDDungeonCrisiscrusade? right)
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

	public static bool operator !=(TDDungeonCrisiscrusade? left, TDDungeonCrisiscrusade? right)
	{
		return !(left == right);
	}
}
