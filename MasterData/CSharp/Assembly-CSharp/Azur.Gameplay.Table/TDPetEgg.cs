using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDPetEgg
{
	public int rowOffset;

	public int id => TDBaseTable<TDPetEggTable, TDPetEgg, int>.GetInstance().GetInt(rowOffset, 0);

	public LangString name => Singleton<TableMgr>.Instance.GetLangStr("pet_egg", TDBaseTable<TDPetEggTable, TDPetEgg, int>.GetInstance().GetVString(rowOffset, 1));

	public int rare => TDBaseTable<TDPetEggTable, TDPetEgg, int>.GetInstance().GetInt(rowOffset, 2);

	public List<List<int>> affixweight => Singleton<TableMgr>.Instance.GetListListInt(TDBaseTable<TDPetEggTable, TDPetEgg, int>.GetInstance().GetVString(rowOffset, 3));

	public List<List<int>> affixquantityweight => Singleton<TableMgr>.Instance.GetListListInt(TDBaseTable<TDPetEggTable, TDPetEgg, int>.GetInstance().GetVString(rowOffset, 4));

	public int petBuilderRuleId => TDBaseTable<TDPetEggTable, TDPetEgg, int>.GetInstance().GetInt(rowOffset, 5);

	public string[] eggse => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDPetEggTable, TDPetEgg, int>.GetInstance().GetVString(rowOffset, 6));

	public int probList => TDBaseTable<TDPetEggTable, TDPetEgg, int>.GetInstance().GetInt(rowOffset, 7);

	public LangString desc => Singleton<TableMgr>.Instance.GetLangStr("pet_egg", TDBaseTable<TDPetEggTable, TDPetEgg, int>.GetInstance().GetVString(rowOffset, 8));

	public LangString specialDesc => Singleton<TableMgr>.Instance.GetLangStr("pet_egg", TDBaseTable<TDPetEggTable, TDPetEgg, int>.GetInstance().GetVString(rowOffset, 9));

	public int element => TDBaseTable<TDPetEggTable, TDPetEgg, int>.GetInstance().GetInt(rowOffset, 10);

	public string[] eggImg => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDPetEggTable, TDPetEgg, int>.GetInstance().GetVString(rowOffset, 11));

	public string[] petEggSpinePrefab => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDPetEggTable, TDPetEgg, int>.GetInstance().GetVString(rowOffset, 12));

	public int unitId => TDBaseTable<TDPetEggTable, TDPetEgg, int>.GetInstance().GetInt(rowOffset, 13);

	public int worldItemId => TDBaseTable<TDPetEggTable, TDPetEgg, int>.GetInstance().GetInt(rowOffset, 14);

	public int incubateGroup => TDBaseTable<TDPetEggTable, TDPetEgg, int>.GetInstance().GetInt(rowOffset, 15);

	public int eggScale => TDBaseTable<TDPetEggTable, TDPetEgg, int>.GetInstance().GetInt(rowOffset, 16);

	public string exchange => TDBaseTable<TDPetEggTable, TDPetEgg, int>.GetInstance().GetVString(rowOffset, 17).value;

	public VString exchangeVStr => TDBaseTable<TDPetEggTable, TDPetEgg, int>.GetInstance().GetVString(rowOffset, 17);

	public Dictionary<int, int> petProb => Singleton<TableMgr>.Instance.GetIntIntDict(TDBaseTable<TDPetEggTable, TDPetEgg, int>.GetInstance().GetVString(rowOffset, 18));

	public string[] incubatePerform => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDPetEggTable, TDPetEgg, int>.GetInstance().GetVString(rowOffset, 19));

	public int product => TDBaseTable<TDPetEggTable, TDPetEgg, int>.GetInstance().GetInt(rowOffset, 20);

	public int rarity => TDBaseTable<TDPetEggTable, TDPetEgg, int>.GetInstance().GetInt(rowOffset, 21);

	public List<LangString> tag => Singleton<TableMgr>.Instance.GetListLangStr("pet_egg", TDBaseTable<TDPetEggTable, TDPetEgg, int>.GetInstance().GetVString(rowOffset, 22));

	public int maxNum => TDBaseTable<TDPetEggTable, TDPetEgg, int>.GetInstance().GetInt(rowOffset, 23);

	public int stackNum => TDBaseTable<TDPetEggTable, TDPetEgg, int>.GetInstance().GetInt(rowOffset, 24);

	public int existType => TDBaseTable<TDPetEggTable, TDPetEgg, int>.GetInstance().GetInt(rowOffset, 25);

	public int existNum => TDBaseTable<TDPetEggTable, TDPetEgg, int>.GetInstance().GetInt(rowOffset, 26);

	public int useType => TDBaseTable<TDPetEggTable, TDPetEgg, int>.GetInstance().GetInt(rowOffset, 27);

	public int bagType => TDBaseTable<TDPetEggTable, TDPetEgg, int>.GetInstance().GetInt(rowOffset, 28);

	public int eggTime => TDBaseTable<TDPetEggTable, TDPetEgg, int>.GetInstance().GetInt(rowOffset, 29);

	public List<int> technologyExp => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDPetEggTable, TDPetEgg, int>.GetInstance().GetVString(rowOffset, 30));

	public int satietyScore => TDBaseTable<TDPetEggTable, TDPetEgg, int>.GetInstance().GetInt(rowOffset, 31);

	public static bool operator ==(TDPetEgg left, TDPetEgg right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDPetEgg left, TDPetEgg right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDPetEgg? left, TDPetEgg? right)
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

	public static bool operator !=(TDPetEgg? left, TDPetEgg? right)
	{
		return !(left == right);
	}
}
