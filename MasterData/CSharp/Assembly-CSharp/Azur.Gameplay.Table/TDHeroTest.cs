using System.Collections.Generic;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDHeroTest
{
	public int rowOffset;

	public int id => TDBaseTable<TDHeroTestTable, TDHeroTest, int>.GetInstance().GetInt(rowOffset, 0);

	public LangString name => Singleton<TableMgr>.Instance.GetLangStr("hero_test", TDBaseTable<TDHeroTestTable, TDHeroTest, int>.GetInstance().GetVString(rowOffset, 1));

	public int rarity => TDBaseTable<TDHeroTestTable, TDHeroTest, int>.GetInstance().GetInt(rowOffset, 2);

	public int groups => TDBaseTable<TDHeroTestTable, TDHeroTest, int>.GetInstance().GetInt(rowOffset, 3);

	public int cost => TDBaseTable<TDHeroTestTable, TDHeroTest, int>.GetInstance().GetInt(rowOffset, 4);

	public int position => TDBaseTable<TDHeroTestTable, TDHeroTest, int>.GetInstance().GetInt(rowOffset, 5);

	public int unitId => TDBaseTable<TDHeroTestTable, TDHeroTest, int>.GetInstance().GetInt(rowOffset, 6);

	public int attackSkill => TDBaseTable<TDHeroTestTable, TDHeroTest, int>.GetInstance().GetInt(rowOffset, 7);

	public int levelUpType => TDBaseTable<TDHeroTestTable, TDHeroTest, int>.GetInstance().GetInt(rowOffset, 8);

	public Dictionary<int, int> skillList => Singleton<TableMgr>.Instance.GetIntIntDict(TDBaseTable<TDHeroTestTable, TDHeroTest, int>.GetInstance().GetVString(rowOffset, 9));

	public List<int> passiveSkillList => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDHeroTestTable, TDHeroTest, int>.GetInstance().GetVString(rowOffset, 10));

	public List<int> backupSkillList => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDHeroTestTable, TDHeroTest, int>.GetInstance().GetVString(rowOffset, 11));

	public string[] skillBytesPath => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDHeroTestTable, TDHeroTest, int>.GetInstance().GetVString(rowOffset, 12));

	public int weaponType => TDBaseTable<TDHeroTestTable, TDHeroTest, int>.GetInstance().GetInt(rowOffset, 13);

	public int weaponDefault => TDBaseTable<TDHeroTestTable, TDHeroTest, int>.GetInstance().GetInt(rowOffset, 14);

	public List<int> skillSystem => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDHeroTestTable, TDHeroTest, int>.GetInstance().GetVString(rowOffset, 15));

	public LangString dec => Singleton<TableMgr>.Instance.GetLangStr("hero_test", TDBaseTable<TDHeroTestTable, TDHeroTest, int>.GetInstance().GetVString(rowOffset, 16));

	public int propertyId => TDBaseTable<TDHeroTestTable, TDHeroTest, int>.GetInstance().GetInt(rowOffset, 17);

	public static bool operator ==(TDHeroTest left, TDHeroTest right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDHeroTest left, TDHeroTest right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDHeroTest? left, TDHeroTest? right)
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

	public static bool operator !=(TDHeroTest? left, TDHeroTest? right)
	{
		return !(left == right);
	}
}
