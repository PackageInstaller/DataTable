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

	private Action _0024cJ;

	private ICommonActorCompBasic _0024CJ;

	public CommonActorCompWeapon(ICommonActorCompOwner _1, ICommonActorWeaponDataContainer _1)
		: base(_1)
	{
		m_dc = _1;
	}

	public override bool _0024dnC()
	{
		if (!base._0024dnC())
		{
			return false;
		}
		m_compInnerPowerCommon = m_owner._0024EfC();
		m_weaponConfig = ConfigDataLoader.Instance.GetConfigDataCharacterWeaponInfo(m_dc._0024YRC());
		int num = m_dc._0024YRC();
		int num2 = m_dc._0024zRC();
		int num3 = m_dc._0024ZRC();
		SoulItemInfo[] array = m_dc._0024AsC();
		m_compWeaponPropertiesProvider = new ActorCompWeaponPropertiesProvider(m_owner, num, num2, num3, array);
		_0024CJ = m_owner._0024SGd();
		return true;
	}

	public override bool _0024DnC()
	{
		if (!base._0024DnC())
		{
			return false;
		}
		m_owner._0024QGd()._0024VoC(m_compWeaponPropertiesProvider);
		m_owner._0024hfC()._0024VoC(m_compWeaponPropertiesProvider);
		m_owner._0024rGd()._0024CNC(this);
		return true;
	}

	public void _0024xnC(int _1)
	{
		m_compWeaponPropertiesProvider._0024UV(_1);
		_0024ev();
	}

	public void _0024XnC()
	{
		int num = m_dc._0024ZRC();
		m_compWeaponPropertiesProvider._0024vV(num);
		_0024ev();
	}

	public void _0024ynC()
	{
		SoulItemInfo[] array = m_dc._0024AsC();
		m_compWeaponPropertiesProvider._0024VV(array);
		_0024ev();
	}

	public void _0024PiC(SoulItemInfo _1)
	{
		SoulItemInfo[] array = m_dc._0024AsC();
		m_compWeaponPropertiesProvider._0024wV(array);
		_0024ev();
	}

	public void _0024qiC()
	{
		m_compWeaponPropertiesProvider._0024xV(m_dc._0024AsC());
		_0024ev();
	}

	public int _0024QiC()
	{
		return m_dc._0024zRC();
	}

	public void _0024YnC()
	{
		m_compWeaponPropertiesProvider._0024WV(m_dc._0024AsC());
		_0024ev();
	}

	public SoulItemInfo _0024znC(long _1)
	{
		return m_dc._0024asC(_1);
	}

	public int _0024ZnC()
	{
		return _0024gv();
	}

	public void _0024cNC(Action _1)
	{
		_0024cJ = (Action)Delegate.Combine(_0024cJ, _1);
	}

	private void _0024ev()
	{
		if (_0024cJ != null)
		{
			_0024cJ();
		}
	}

	public SoulItemInfo[] _0024riC()
	{
		return m_dc._0024AsC();
	}

	public int _0024RiC()
	{
		return m_dc._0024ZRC();
	}

	public ConfigDataWeaponGradeInfo _0024siC()
	{
		int num = m_dc._0024ZRC();
		if (m_weaponConfig.GradeInfos.Count <= num)
		{
			DebugUtility._0024rdb("武器品阶越界id:" + m_weaponConfig.ID + " grade:" + num);
			return null;
		}
		return m_weaponConfig.GradeInfos.get_Item(num);
	}

	public ConfigDataWeaponGradeInfo _0024SiC(int _1)
	{
		if (m_weaponConfig.GradeInfos.Count <= _1)
		{
			DebugUtility._0024rdb("武器品阶越界id:" + m_weaponConfig.ID + " grade:" + _1);
			return null;
		}
		return m_weaponConfig.GradeInfos.get_Item(_1);
	}

	public bool _0024tiC()
	{
		return m_dc._0024yRC() != null;
	}

	public bool _0024aNC(SoulItemInfo _1, int _1, out int _1)
	{
		if (!_0024ANC(_1, _1, out _1))
		{
			return false;
		}
		ConfigDataSoulStoneInfo configDataSoulStoneInfo = ConfigDataLoader.Instance.GetConfigDataSoulStoneInfo(_1.m_itemId);
		if (configDataSoulStoneInfo.SoulType != SoulStoneType.SoulStoneType_None)
		{
			int num = m_dc._0024DsC();
			for (int i = 0; i < num; i++)
			{
				if (i != _1)
				{
					SoulItemInfo soulItemInfo = _0024Ev(i);
					if (soulItemInfo != null && soulItemInfo.Config.SoulType == configDataSoulStoneInfo.SoulType)
					{
						_1 = 3704;
						return false;
					}
				}
			}
		}
		_1 = 0;
		return true;
	}

	public bool _0024ANC(SoulItemInfo _1, int _1, out int _1)
	{
		if (!_0024fv(_1))
		{
			_1 = 3707;
			return false;
		}
		ConfigDataSoulStoneInfo configDataSoulStoneInfo = ConfigDataLoader.Instance.GetConfigDataSoulStoneInfo(_1.m_itemId);
		CareerType item = _0024CJ._0024eFC();
		if (!configDataSoulStoneInfo.Careers.Contains(item))
		{
			_1 = 3222;
			return false;
		}
		_1 = 0;
		return true;
	}

	public SoulItemInfo _0024Ev(int _1)
	{
		int num = m_dc._0024DsC();
		if (_1 >= num || _1 < 0)
		{
			DebugUtility._0024rdb("查询的槽位索引越界 Index：{0}", _1);
			return null;
		}
		return m_dc._0024dsC(_1);
	}

	public bool _0024fv(int _1)
	{
		ConfigDataCharacterWeaponInfo configDataCharacterWeaponInfo = ConfigDataLoader.Instance.GetConfigDataCharacterWeaponInfo(m_dc._0024YRC());
		if (configDataCharacterWeaponInfo == null)
		{
			return false;
		}
		RepeatedField<int> openSlotEnhanceLevels = configDataCharacterWeaponInfo.OpenSlotEnhanceLevels;
		if (openSlotEnhanceLevels.Count <= _1)
		{
			return false;
		}
		int num = m_dc._0024zRC();
		return openSlotEnhanceLevels.get_Item(_1) <= num;
	}

	public void _0024bNC(SoulItemInfo _1, int _1)
	{
		m_dc._0024BsC(_1, _1);
	}

	public void _0024BNC(long _1)
	{
		m_dc._0024csC(_1);
	}

	public BufSrcType _0024KnC()
	{
		return BufSrcType.Weapon;
	}

	public IEnumerable<int> _0024lnC()
	{
		List<int> list = _0024Fv();
		ConfigDataWeaponGradeInfo configDataWeaponGradeInfo = _0024siC();
		if (configDataWeaponGradeInfo == null)
		{
			return list;
		}
		if (list == null)
		{
			list = new List<int>();
		}
		WeaponOutSideEnhanceInstanceInfo weaponOutSideEnhanceInstanceInfo = m_dc._0024yRC();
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

	private List<int> _0024Fv()
	{
		int  = 0;
		int num = _0024Gv(m_dc._0024AsC(), ref );
		ConfigDataSoulSuitInfo configDataSoulSuitInfo = ConfigDataLoader.Instance.GetConfigDataSoulSuitInfo(num);
		if (configDataSoulSuitInfo == null)
		{
			return null;
		}
		List<int> list = new List<int>();
		if ( >= 2)
		{
			list.AddRange(configDataSoulSuitInfo.TwoBuffIds);
		}
		if ( >= 3)
		{
			list.AddRange(configDataSoulSuitInfo.ThreeBuffIds);
		}
		return list;
	}

	private int _0024gv()
	{
		int num = 0;
		int  = 0;
		int num2 = _0024Gv(m_dc._0024AsC(), ref );
		ConfigDataSoulSuitInfo configDataSoulSuitInfo = ConfigDataLoader.Instance.GetConfigDataSoulSuitInfo(num2);
		if (configDataSoulSuitInfo == null)
		{
			return 0;
		}
		if ( >= 2)
		{
			num += configDataSoulSuitInfo.TwoBattlePower;
		}
		if ( >= 3)
		{
			num += configDataSoulSuitInfo.ThreeBattlePower;
		}
		return num;
	}

	public static int _0024Gv(IEnumerable<SoulItemInfo> _1, ref int _1)
	{
		if (_1 == null)
		{
			return 0;
		}
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		foreach (SoulItemInfo item in _1)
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
		_1 = 0;
		int num = 0;
		foreach (KeyValuePair<int, int> item2 in dictionary)
		{
			if (item2.Value >= 2)
			{
				_1 = item2.Value;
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

	public override void _0024LnC()
	{
		base._0024LnC();
		m_compWeaponPropertiesProvider._0024LnC();
	}
}
