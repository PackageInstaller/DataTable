using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using Google.Protobuf.Collections;

namespace BlackJack.ProjectU.Common;

public class CommonActorCompWeapon : CommonActorCompBase, ICommonActorCompWeapon, ICommonActorComp, ICommonActorWeapon, IBufProvider
{
	protected ActorCompWeaponPropertiesProvider m_compWeaponPropertiesProvider;

	protected ICommonActorWeaponDataContainer m_dc;

	protected ConfigDataCharacterWeaponInfo m_weaponConfig;

	protected ICommonActorCompInnerPower m_compInnerPowerCommon;

	private Action _0024CJ;

	private ICommonActorCompBasic _0024dJ;

	public CommonActorCompWeapon(ICommonActorCompOwner p1, ICommonActorWeaponDataContainer p2)
		: base(p1)
	{
		m_dc = p2;
	}

	public override bool _0024BoC()
	{
		if (!base._0024BoC())
		{
			return false;
		}
		m_compInnerPowerCommon = m_owner._0024agC();
		m_weaponConfig = ConfigDataLoader.Instance.GetConfigDataCharacterWeaponInfo(m_dc._0024xSC());
		int p = m_dc._0024xSC();
		int p2 = m_dc._0024XSC();
		int p3 = m_dc._0024ySC();
		SoulItemInfo[] p4 = m_dc._0024zSC();
		m_compWeaponPropertiesProvider = new ActorCompWeaponPropertiesProvider(m_owner, p, p2, p3, p4);
		_0024dJ = m_owner._0024UHd();
		return true;
	}

	public override bool _0024coC()
	{
		if (!base._0024coC())
		{
			return false;
		}
		m_owner._0024SHd()._0024upC(m_compWeaponPropertiesProvider);
		m_owner._0024CgC()._0024upC(m_compWeaponPropertiesProvider);
		m_owner._0024tHd()._0024bOC(this);
		return true;
	}

	public void _0024VoC(int p1)
	{
		m_compWeaponPropertiesProvider._0024wV(p1);
		_0024Fv();
	}

	public void _0024woC()
	{
		int p = m_dc._0024ySC();
		m_compWeaponPropertiesProvider._0024WV(p);
		_0024Fv();
	}

	public void _0024WoC()
	{
		SoulItemInfo[] p = m_dc._0024zSC();
		m_compWeaponPropertiesProvider._0024xV(p);
		_0024Fv();
	}

	public void _0024LjC(SoulItemInfo p1)
	{
		SoulItemInfo[] p2 = m_dc._0024zSC();
		m_compWeaponPropertiesProvider._0024XV(p2);
		_0024Fv();
	}

	public void _0024mjC()
	{
		m_compWeaponPropertiesProvider._0024YV(m_dc._0024zSC());
		_0024Fv();
	}

	public int _0024MjC()
	{
		return m_dc._0024XSC();
	}

	public void _0024xoC()
	{
		m_compWeaponPropertiesProvider._0024yV(m_dc._0024zSC());
		_0024Fv();
	}

	public SoulItemInfo _0024XoC(long p1)
	{
		return m_dc._0024YSC(p1);
	}

	public int _0024yoC()
	{
		return _0024Hv();
	}

	public void _0024AOC(Action p1)
	{
		_0024CJ = (Action)Delegate.Combine(_0024CJ, p1);
	}

	private void _0024Fv()
	{
		if (_0024CJ != null)
		{
			_0024CJ();
		}
	}

	public SoulItemInfo[] _0024njC()
	{
		return m_dc._0024zSC();
	}

	public int _0024NjC()
	{
		return m_dc._0024ySC();
	}

	public ConfigDataWeaponGradeInfo _0024ojC()
	{
		int num = m_dc._0024ySC();
		if (m_weaponConfig.GradeInfos.Count <= num)
		{
			DebugUtility._0024WDb("武器品阶越界id:" + m_weaponConfig.ID + " grade:" + num);
			return null;
		}
		return m_weaponConfig.GradeInfos.get_Item(num);
	}

	public ConfigDataWeaponGradeInfo _0024OjC(int p1)
	{
		if (m_weaponConfig.GradeInfos.Count <= p1)
		{
			DebugUtility._0024WDb("武器品阶越界id:" + m_weaponConfig.ID + " grade:" + p1);
			return null;
		}
		return m_weaponConfig.GradeInfos.get_Item(p1);
	}

	public bool _0024pjC()
	{
		return m_dc._0024WSC() != null;
	}

	public bool _0024YoC(SoulItemInfo p1, int p2, out int p3)
	{
		if (!_0024zoC(p1, p2, out p3))
		{
			return false;
		}
		ConfigDataSoulStoneInfo configDataSoulStoneInfo = ConfigDataLoader.Instance.GetConfigDataSoulStoneInfo(p1.m_itemId);
		if (configDataSoulStoneInfo.SoulType != SoulStoneType.SoulStoneType_None)
		{
			int num = m_dc._0024ctC();
			for (int i = 0; i < num; i++)
			{
				if (i != p2)
				{
					SoulItemInfo soulItemInfo = _0024gv(i);
					if (soulItemInfo != null && soulItemInfo.Config.SoulType == configDataSoulStoneInfo.SoulType)
					{
						p3 = 3704;
						return false;
					}
				}
			}
		}
		p3 = 0;
		return true;
	}

	public bool _0024zoC(SoulItemInfo p1, int p2, out int p3)
	{
		if (!_0024Gv(p2))
		{
			p3 = 3707;
			return false;
		}
		ConfigDataSoulStoneInfo configDataSoulStoneInfo = ConfigDataLoader.Instance.GetConfigDataSoulStoneInfo(p1.m_itemId);
		CareerType item = _0024dJ._0024ZgC();
		if (!configDataSoulStoneInfo.Careers.Contains(item))
		{
			p3 = 3222;
			return false;
		}
		p3 = 0;
		return true;
	}

	public SoulItemInfo _0024gv(int p1)
	{
		int num = m_dc._0024ctC();
		if (p1 >= num || p1 < 0)
		{
			DebugUtility._0024WDb("查询的槽位索引越界 Index：{0}", p1);
			return null;
		}
		return m_dc._0024BtC(p1);
	}

	public bool _0024Gv(int p1)
	{
		ConfigDataCharacterWeaponInfo configDataCharacterWeaponInfo = ConfigDataLoader.Instance.GetConfigDataCharacterWeaponInfo(m_dc._0024xSC());
		if (configDataCharacterWeaponInfo == null)
		{
			return false;
		}
		RepeatedField<int> openSlotEnhanceLevels = configDataCharacterWeaponInfo.OpenSlotEnhanceLevels;
		if (openSlotEnhanceLevels.Count <= p1)
		{
			return false;
		}
		int num = m_dc._0024XSC();
		return openSlotEnhanceLevels.get_Item(p1) <= num;
	}

	public void _0024ZoC(SoulItemInfo p1, int p2)
	{
		m_dc._0024atC(p2, p1);
	}

	public void _0024aOC(long p1)
	{
		m_dc._0024AtC(p1);
	}

	public BufSrcType _0024joC()
	{
		return BufSrcType.Weapon;
	}

	public IEnumerable<int> _0024JoC()
	{
		List<int> list = _0024hv();
		ConfigDataWeaponGradeInfo configDataWeaponGradeInfo = _0024ojC();
		if (configDataWeaponGradeInfo == null)
		{
			return list;
		}
		if (list == null)
		{
			list = new List<int>();
		}
		WeaponOutSideEnhanceInstanceInfo weaponOutSideEnhanceInstanceInfo = m_dc._0024WSC();
		if (weaponOutSideEnhanceInstanceInfo != null)
		{
			if (weaponOutSideEnhanceInstanceInfo.BufIds.Count > 0)
			{
				list.AddRange(weaponOutSideEnhanceInstanceInfo.BufIds);
			}
		}
		else
		{
			if (configDataWeaponGradeInfo.ActorBuffId1 != 0)
			{
				list.Add(configDataWeaponGradeInfo.ActorBuffId1);
			}
			if (configDataWeaponGradeInfo.ActorBuffId2 != 0)
			{
				list.Add(configDataWeaponGradeInfo.ActorBuffId2);
			}
			if (configDataWeaponGradeInfo.ActorBuffId3 != 0)
			{
				list.Add(configDataWeaponGradeInfo.ActorBuffId3);
			}
		}
		return list;
	}

	private List<int> _0024hv()
	{
		int p = 0;
		int p2 = _0024iv(m_dc._0024zSC(), ref p);
		ConfigDataSoulSuitInfo configDataSoulSuitInfo = ConfigDataLoader.Instance.GetConfigDataSoulSuitInfo(p2);
		if (configDataSoulSuitInfo == null)
		{
			return null;
		}
		List<int> list = new List<int>();
		if (p >= 2)
		{
			list.AddRange(configDataSoulSuitInfo.TwoBuffIds);
		}
		if (p >= 3)
		{
			list.AddRange(configDataSoulSuitInfo.ThreeBuffIds);
		}
		return list;
	}

	private int _0024Hv()
	{
		int num = 0;
		int p = 0;
		int p2 = _0024iv(m_dc._0024zSC(), ref p);
		ConfigDataSoulSuitInfo configDataSoulSuitInfo = ConfigDataLoader.Instance.GetConfigDataSoulSuitInfo(p2);
		if (configDataSoulSuitInfo == null)
		{
			return 0;
		}
		if (p >= 2)
		{
			num += configDataSoulSuitInfo.TwoBattlePower;
		}
		if (p >= 3)
		{
			num += configDataSoulSuitInfo.ThreeBattlePower;
		}
		return num;
	}

	public static int _0024iv(IEnumerable<SoulItemInfo> p1, ref int p2)
	{
		if (p1 == null)
		{
			return 0;
		}
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		foreach (SoulItemInfo item in p1)
		{
			if (item != null)
			{
				int suitGroupId = item.Config.SuitGroupId;
				if (dictionary.ContainsKey(item.Config.SuitGroupId))
				{
					dictionary.get_Item(suitGroupId)++;
				}
				else
				{
					dictionary.set_Item(suitGroupId, 1);
				}
			}
		}
		p2 = 0;
		int num = 0;
		foreach (KeyValuePair<int, int> item2 in dictionary)
		{
			if (item2.Value >= 2)
			{
				p2 = item2.Value;
				num = item2.Key;
				break;
			}
		}
		foreach (KeyValuePair<int, ConfigDataSoulSuitInfo> item3 in ConfigDataLoader.Instance.GetAllConfigDataSoulSuitInfo())
		{
			if (item3.Value.Group == num)
			{
				return item3.Key;
			}
		}
		return 0;
	}

	public override void _0024koC()
	{
		base._0024koC();
		m_compWeaponPropertiesProvider._0024koC();
	}
}
