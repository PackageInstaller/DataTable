using System.Collections.Generic;
using Azur.Gameplay.Core.Table;
using Azur.Gameplay.PlayerModule;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDHeroInterim
{
	public struct AccessorySetData
	{
		public int configId;

		public int level;

		public int grade;

		public int quality;

		public bool IsValid()
		{
			return configId > 0;
		}
	}

	public struct SpiritronData
	{
		public int configId;

		public int level;

		public int star;

		public int SkillGrade
		{
			get
			{
				if (star <= 0)
				{
					return 0;
				}
				return star - 1;
			}
		}

		public bool IsValid()
		{
			return configId > 0;
		}
	}

	public const int HeroTypeMain = 1;

	public int rowOffset;

	public int id => TDBaseTable<TDHeroInterimTable, TDHeroInterim, int>.GetInstance().GetInt(rowOffset, 0);

	public int level => TDBaseTable<TDHeroInterimTable, TDHeroInterim, int>.GetInstance().GetInt(rowOffset, 1);

	public int rank => TDBaseTable<TDHeroInterimTable, TDHeroInterim, int>.GetInstance().GetInt(rowOffset, 2);

	public int talentrune => TDBaseTable<TDHeroInterimTable, TDHeroInterim, int>.GetInstance().GetInt(rowOffset, 3);

	public List<int> skilllevel => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDHeroInterimTable, TDHeroInterim, int>.GetInstance().GetVString(rowOffset, 4));

	public int heroType => TDBaseTable<TDHeroInterimTable, TDHeroInterim, int>.GetInstance().GetInt(rowOffset, 5);

	public int heroId => TDBaseTable<TDHeroInterimTable, TDHeroInterim, int>.GetInstance().GetInt(rowOffset, 6);

	public LangString name => Singleton<TableMgr>.Instance.GetLangStr("hero_interim", TDBaseTable<TDHeroInterimTable, TDHeroInterim, int>.GetInstance().GetVString(rowOffset, 7));

	public int starLevel => TDBaseTable<TDHeroInterimTable, TDHeroInterim, int>.GetInstance().GetInt(rowOffset, 8);

	public int gradeLevel => TDBaseTable<TDHeroInterimTable, TDHeroInterim, int>.GetInstance().GetInt(rowOffset, 9);

	public List<int> soulessence => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDHeroInterimTable, TDHeroInterim, int>.GetInstance().GetVString(rowOffset, 10));

	public List<List<int>> accessorySet => Singleton<TableMgr>.Instance.GetListListInt(TDBaseTable<TDHeroInterimTable, TDHeroInterim, int>.GetInstance().GetVString(rowOffset, 11));

	public bool IsMainRoleType()
	{
		return heroType == 1;
	}

	public int GetHeroId()
	{
		if (!IsMainRoleType())
		{
			return heroId;
		}
		return MyPlayerHelper.GetPlayerDefaultId(AzurWorld.playerMgr.myPlayerData.baseInfoData.sex);
	}

	public List<AccessorySetData> GetAccessorySet()
	{
		List<List<int>> list = accessorySet;
		List<AccessorySetData> list2 = new List<AccessorySetData>();
		if (list == null)
		{
			return list2;
		}
		foreach (List<int> item in list)
		{
			if (item != null && item.Count != 0)
			{
				list2.Add(new AccessorySetData
				{
					configId = item.get_Item(0),
					level = ((item.Count > 1) ? item.get_Item(1) : 0),
					grade = ((item.Count > 2) ? item.get_Item(2) : 0),
					quality = ((item.Count > 3) ? item.get_Item(3) : 0)
				});
			}
		}
		return list2;
	}

	public List<int> GetAccessoryConfigIds()
	{
		List<AccessorySetData> list = GetAccessorySet();
		List<int> list2 = new List<int>(list.Count);
		foreach (AccessorySetData item in list)
		{
			if (item.configId > 0)
			{
				list2.Add(item.configId);
			}
		}
		return list2;
	}

	public SpiritronData GetSpiritron()
	{
		List<int> list = soulessence;
		if (list == null || list.Count == 0)
		{
			return default;
		}
		return new SpiritronData
		{
			configId = list.get_Item(0),
			star = ((list.Count <= 1) ? 1 : list.get_Item(1)),
			level = ((list.Count <= 2) ? 1 : list.get_Item(2))
		};
	}

	public static bool operator ==(TDHeroInterim left, TDHeroInterim right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDHeroInterim left, TDHeroInterim right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDHeroInterim? left, TDHeroInterim? right)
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

	public static bool operator !=(TDHeroInterim? left, TDHeroInterim? right)
	{
		return !(left == right);
	}
}
