using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDDungeonMaterial
{
	public int rowOffset;

	public int id => TDBaseTable<TDDungeonMaterialTable, TDDungeonMaterial, int>.GetInstance().GetInt(rowOffset, 0);

	public LangString name => Singleton<TableMgr>.Instance.GetLangStr("dungeon_material", TDBaseTable<TDDungeonMaterialTable, TDDungeonMaterial, int>.GetInstance().GetVString(rowOffset, 1));

	public int type => TDBaseTable<TDDungeonMaterialTable, TDDungeonMaterial, int>.GetInstance().GetInt(rowOffset, 2);

	public int diff => TDBaseTable<TDDungeonMaterialTable, TDDungeonMaterial, int>.GetInstance().GetInt(rowOffset, 3);

	public int dungeonId => TDBaseTable<TDDungeonMaterialTable, TDDungeonMaterial, int>.GetInstance().GetInt(rowOffset, 4);

	public List<List<int>> showCondition => Singleton<TableMgr>.Instance.GetListListInt(TDBaseTable<TDDungeonMaterialTable, TDDungeonMaterial, int>.GetInstance().GetVString(rowOffset, 5));

	public List<List<int>> unlock => Singleton<TableMgr>.Instance.GetListListInt(TDBaseTable<TDDungeonMaterialTable, TDDungeonMaterial, int>.GetInstance().GetVString(rowOffset, 6));

	public int stamina => TDBaseTable<TDDungeonMaterialTable, TDDungeonMaterial, int>.GetInstance().GetInt(rowOffset, 7);

	public List<int> challengeReward => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDDungeonMaterialTable, TDDungeonMaterial, int>.GetInstance().GetVString(rowOffset, 8));

	public string rewardShow => TDBaseTable<TDDungeonMaterialTable, TDDungeonMaterial, int>.GetInstance().GetVString(rowOffset, 9).value;

	public VString rewardShowVStr => TDBaseTable<TDDungeonMaterialTable, TDDungeonMaterial, int>.GetInstance().GetVString(rowOffset, 9);

	public string starRewardShow1 => TDBaseTable<TDDungeonMaterialTable, TDDungeonMaterial, int>.GetInstance().GetVString(rowOffset, 10).value;

	public VString starRewardShow1VStr => TDBaseTable<TDDungeonMaterialTable, TDDungeonMaterial, int>.GetInstance().GetVString(rowOffset, 10);

	public string starRewardShow2 => TDBaseTable<TDDungeonMaterialTable, TDDungeonMaterial, int>.GetInstance().GetVString(rowOffset, 11).value;

	public VString starRewardShow2VStr => TDBaseTable<TDDungeonMaterialTable, TDDungeonMaterial, int>.GetInstance().GetVString(rowOffset, 11);

	public string starRewardShow3 => TDBaseTable<TDDungeonMaterialTable, TDDungeonMaterial, int>.GetInstance().GetVString(rowOffset, 12).value;

	public VString starRewardShow3VStr => TDBaseTable<TDDungeonMaterialTable, TDDungeonMaterial, int>.GetInstance().GetVString(rowOffset, 12);

	public int level => TDBaseTable<TDDungeonMaterialTable, TDDungeonMaterial, int>.GetInstance().GetInt(rowOffset, 13);

	public string[] pic => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDDungeonMaterialTable, TDDungeonMaterial, int>.GetInstance().GetVString(rowOffset, 14));

	public int iconPath => TDBaseTable<TDDungeonMaterialTable, TDDungeonMaterial, int>.GetInstance().GetInt(rowOffset, 15);

	public string[] icon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDDungeonMaterialTable, TDDungeonMaterial, int>.GetInstance().GetVString(rowOffset, 16));

	public string[] bossIcon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDDungeonMaterialTable, TDDungeonMaterial, int>.GetInstance().GetVString(rowOffset, 17));

	public string diffColor => TDBaseTable<TDDungeonMaterialTable, TDDungeonMaterial, int>.GetInstance().GetVString(rowOffset, 18).value;

	public VString diffColorVStr => TDBaseTable<TDDungeonMaterialTable, TDDungeonMaterial, int>.GetInstance().GetVString(rowOffset, 18);

	public string artName => TDBaseTable<TDDungeonMaterialTable, TDDungeonMaterial, int>.GetInstance().GetVString(rowOffset, 19).value;

	public VString artNameVStr => TDBaseTable<TDDungeonMaterialTable, TDDungeonMaterial, int>.GetInstance().GetVString(rowOffset, 19);

	public string nameColor => TDBaseTable<TDDungeonMaterialTable, TDDungeonMaterial, int>.GetInstance().GetVString(rowOffset, 20).value;

	public VString nameColorVStr => TDBaseTable<TDDungeonMaterialTable, TDDungeonMaterial, int>.GetInstance().GetVString(rowOffset, 20);

	public string[] multBack => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDDungeonMaterialTable, TDDungeonMaterial, int>.GetInstance().GetVString(rowOffset, 21));

	public string[] multPic => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDDungeonMaterialTable, TDDungeonMaterial, int>.GetInstance().GetVString(rowOffset, 22));

	public string[] recruitPic => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDDungeonMaterialTable, TDDungeonMaterial, int>.GetInstance().GetVString(rowOffset, 23));

	public static bool operator ==(TDDungeonMaterial left, TDDungeonMaterial right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDDungeonMaterial left, TDDungeonMaterial right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDDungeonMaterial? left, TDDungeonMaterial? right)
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

	public static bool operator !=(TDDungeonMaterial? left, TDDungeonMaterial? right)
	{
		return !(left == right);
	}
}
