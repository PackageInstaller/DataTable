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

	public override bool _0024GIC()
	{
		if (!base._0024GIC())
		{
			return false;
		}
		m_compInnerPowerCommon = m_owner._0024IAC();
		m_weaponConfig = ConfigDataLoader.Instance.GetConfigDataCharacterWeaponInfo(m_dc._0024BNC());
		int num = m_dc._0024BNC();
		int num2 = m_dc._0024cNC();
		int num3 = m_dc._0024CNC();
		SoulItemInfo[] array = m_dc._0024DNC();
		m_compWeaponPropertiesProvider = new ActorCompWeaponPropertiesProvider(m_owner, num, num2, num3, array);
		_0024CJ = m_owner._0024Qcd();
		return true;
	}

	public override bool _0024hIC()
	{
		if (!base._0024hIC())
		{
			return false;
		}
		m_owner._0024Ocd()._0024zJC(m_compWeaponPropertiesProvider);
		m_owner._0024lAC()._0024zJC(m_compWeaponPropertiesProvider);
		m_owner._0024pcd()._0024gjC(this);
		return true;
	}

	public void _0024AjC(int _1)
	{
		m_compWeaponPropertiesProvider._0024vV(_1);
		_0024Ev();
	}

	public void _0024bjC()
	{
		int num = m_dc._0024CNC();
		m_compWeaponPropertiesProvider._0024VV(num);
		_0024Ev();
	}

	public void _0024BjC()
	{
		SoulItemInfo[] array = m_dc._0024DNC();
		m_compWeaponPropertiesProvider._0024wV(array);
		_0024Ev();
	}

	public void _0024uDC(SoulItemInfo _1)
	{
		SoulItemInfo[] array = m_dc._0024DNC();
		m_compWeaponPropertiesProvider._0024WV(array);
		_0024Ev();
	}

	public void _0024UDC()
	{
		m_compWeaponPropertiesProvider._0024XV(m_dc._0024DNC());
		_0024Ev();
	}

	public int _0024vDC()
	{
		return m_dc._0024cNC();
	}

	public void _0024cjC()
	{
		m_compWeaponPropertiesProvider._0024xV(m_dc._0024DNC());
		_0024Ev();
	}

	public SoulItemInfo _0024CjC(long _1)
	{
		return m_dc._0024dNC(_1);
	}

	public int _0024djC()
	{
		return _0024Gv();
	}

	public void _0024FjC(Action _1)
	{
		_0024cJ = (Action)Delegate.Combine(_0024cJ, _1);
	}

	private void _0024Ev()
	{
		if (_0024cJ != null)
		{
			_0024cJ();
		}
	}

	public SoulItemInfo[] _0024VDC()
	{
		return m_dc._0024DNC();
	}

	public int _0024wDC()
	{
		return m_dc._0024CNC();
	}

	public ConfigDataWeaponGradeInfo _0024WDC()
	{
		int num = m_dc._0024CNC();
		if (m_weaponConfig.GradeInfos.Count <= num)
		{
			DebugUtility._0024Pdb("武器品阶越界id:" + m_weaponConfig.ID + " grade:" + num);
			return null;
		}
		return m_weaponConfig.GradeInfos.get_Item(num);
	}

	public ConfigDataWeaponGradeInfo _0024xDC(int _1)
	{
		if (m_weaponConfig.GradeInfos.Count <= _1)
		{
			DebugUtility._0024Pdb("武器品阶越界id:" + m_weaponConfig.ID + " grade:" + _1);
			return null;
		}
		return m_weaponConfig.GradeInfos.get_Item(_1);
	}

	public bool _0024XDC()
	{
		return m_dc._0024bNC() != null;
	}

	public bool _0024DjC(SoulItemInfo _1, int _1, out int _1)
	{
		if (!_0024ejC(_1, _1, out _1))
		{
			return false;
		}
		ConfigDataSoulStoneInfo configDataSoulStoneInfo = ConfigDataLoader.Instance.GetConfigDataSoulStoneInfo(_1.m_itemId);
		if (configDataSoulStoneInfo.SoulType != SoulStoneType.SoulStoneType_None)
		{
			int num = m_dc._0024GNC();
			for (int i = 0; i < num; i++)
			{
				if (i != _1)
				{
					SoulItemInfo soulItemInfo = _0024fv(i);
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

	public bool _0024ejC(SoulItemInfo _1, int _1, out int _1)
	{
		if (!_0024Fv(_1))
		{
			_1 = 3707;
			return false;
		}
		ConfigDataSoulStoneInfo configDataSoulStoneInfo = ConfigDataLoader.Instance.GetConfigDataSoulStoneInfo(_1.m_itemId);
		CareerType item = _0024CJ._0024ibC();
		if (!configDataSoulStoneInfo.Careers.Contains(item))
		{
			_1 = 3222;
			return false;
		}
		_1 = 0;
		return true;
	}

	public SoulItemInfo _0024fv(int _1)
	{
		int num = m_dc._0024GNC();
		if (_1 >= num || _1 < 0)
		{
			DebugUtility._0024Pdb("查询的槽位索引越界 Index：{0}", _1);
			return null;
		}
		return m_dc._0024gNC(_1);
	}

	public bool _0024Fv(int _1)
	{
		ConfigDataCharacterWeaponInfo configDataCharacterWeaponInfo = ConfigDataLoader.Instance.GetConfigDataCharacterWeaponInfo(m_dc._0024BNC());
		if (configDataCharacterWeaponInfo == null)
		{
			return false;
		}
		RepeatedField<int> openSlotEnhanceLevels = configDataCharacterWeaponInfo.OpenSlotEnhanceLevels;
		if (openSlotEnhanceLevels.Count <= _1)
		{
			return false;
		}
		int num = m_dc._0024cNC();
		return openSlotEnhanceLevels.get_Item(_1) <= num;
	}

	public void _0024EjC(SoulItemInfo _1, int _1)
	{
		m_dc._0024ENC(_1, _1);
	}

	public void _0024fjC(long _1)
	{
		m_dc._0024fNC(_1);
	}

	public BufSrcType _0024oIC()
	{
		return BufSrcType.Weapon;
	}

	public IEnumerable<int> _0024OIC()
	{
		List<int> list = _0024gv();
		ConfigDataWeaponGradeInfo configDataWeaponGradeInfo = _0024WDC();
		if (configDataWeaponGradeInfo == null)
		{
			return list;
		}
		if (list == null)
		{
			list = new List<int>();
		}
		WeaponOutSideEnhanceInstanceInfo weaponOutSideEnhanceInstanceInfo = m_dc._0024bNC();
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

	private List<int> _0024gv()
	{
		int  = 0;
		int num = _0024hv(m_dc._0024DNC(), ref );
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

	private int _0024Gv()
	{
		int num = 0;
		int  = 0;
		int num2 = _0024hv(m_dc._0024DNC(), ref );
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

	public static int _0024hv(IEnumerable<SoulItemInfo> _1, ref int _1)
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

	public override void _0024pIC()
	{
		base._0024pIC();
		m_compWeaponPropertiesProvider._0024pIC();
	}
}
