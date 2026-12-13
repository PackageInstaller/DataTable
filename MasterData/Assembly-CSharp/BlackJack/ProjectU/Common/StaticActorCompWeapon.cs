using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using BlackJack.ConfigData;
using Google.Protobuf.Collections;
using ProjectU.LogicComp.DataStruct;

namespace BlackJack.ProjectU.Common;

public class StaticActorCompWeapon : StaticActorCompBase, IStaticActorCompWeapon, ICommonActorComp, IStaticActorWeapon
{
	private readonly IStaticActorWeaponDataContainer _0024CXA;

	private ConfigDataCharacterBaseInfo _0024dXA;

	private ConfigDataCharacterInfo _0024DXA;

	private ICommonActorCompWeapon _0024eXA;

	private ICommonActorCompBasic _0024EXA;

	private ICommonActorCompInnerPower _0024fXA;

	private IStaticActorCompSkill _0024FXA;

	private ICommonActorCompSkill _0024gXA;

	[CompilerGenerated]
	private Action<int> _0024GXA;

	public event Action<int> EventOnWeaponEnhance
	{
		[CompilerGenerated]
		add
		{
			Action<int> action = _0024GXA;
			Action<int> action2;
			do
			{
				action2 = action;
				Action<int> value2 = (Action<int>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024GXA, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<int> action = _0024GXA;
			Action<int> action2;
			do
			{
				action2 = action;
				Action<int> value2 = (Action<int>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024GXA, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public StaticActorCompWeapon(IStaticActorCompOwner _1, IStaticActorWeaponDataContainer _1)
		: base(_1)
	{
		_0024CXA = _1;
	}

	public override bool _0024GIC()
	{
		if (!base._0024GIC())
		{
			return false;
		}
		_0024eXA = m_owner._0024qcd();
		_0024EXA = m_owner._0024Qcd();
		_0024fXA = m_owner._0024IAC();
		_0024FXA = m_owner._0024Ojd();
		_0024gXA = m_owner._0024Rcd();
		return true;
	}

	public override bool _0024hIC()
	{
		if (!base._0024hIC())
		{
			return false;
		}
		_0024dXA = m_owner._0024Qcd()._0024CIC();
		int num = m_owner._0024Qcd()._0024QeC();
		_0024DXA = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(num);
		return true;
	}

	private bool _0024Jrb(out int _1)
	{
		RepeatedField<int> openSlotEnhanceLevels = _0024CXA._0024OId().Config.OpenSlotEnhanceLevels;
		int item = _0024eXA._0024vDC();
		_1 = openSlotEnhanceLevels.IndexOf(item);
		return openSlotEnhanceLevels.Contains(item);
	}

	private bool _0024krb(int _1)
	{
		if (_0024CXA._0024OId().Config == null)
		{
			return false;
		}
		RepeatedField<int> openSlotEnhanceLevels = _0024CXA._0024OId().Config.OpenSlotEnhanceLevels;
		if (openSlotEnhanceLevels.Count <= _1)
		{
			return false;
		}
		int num = _0024eXA._0024vDC();
		return openSlotEnhanceLevels.get_Item(_1) <= num;
	}

	public int _0024Krb()
	{
		return _0024CXA._0024CNC();
	}

	public bool _0024yHd(int _1, out int _1)
	{
		if (_0024eXA._0024vDC() >= ConfigDataWeaponEnhanceInfo.WeaponEnhanceMaxLv)
		{
			_1 = 3701;
			return false;
		}
		if (_0024fXA._0024zfC() < _1)
		{
			_1 = 3710;
			return false;
		}
		_1 = 0;
		return true;
	}

	public bool _0024YHd(int _1, ref int _1, out int _1)
	{
		int num = _0024eXA._0024vDC();
		RepeatedField<int> openSlotEnhanceLevels = _0024dXA.Weapon.OpenSlotEnhanceLevels;
		for (int i = 0; i < openSlotEnhanceLevels.Count; i++)
		{
			if (openSlotEnhanceLevels.get_Item(i) > num && openSlotEnhanceLevels.get_Item(i) <= _1)
			{
				_1 = i;
			}
		}
		_0024CXA._0024qId(_1);
		_0024eXA._0024AjC(_1);
		GameEventDefault gameEventDefault = new GameEventDefault(GameEventIdDefine.CharacterWeaponLevelUp, _0024EXA._0024QeC(), _1);
		m_env._0024Cjd(gameEventDefault);
		_0024mrb(_1);
		_1 = 0;
		return true;
	}

	public bool _0024zHd(WeaponOutSideEnhanceInfo _1)
	{
		if (_1 == null && _0024CXA._0024pId() == null)
		{
			return false;
		}
		_0024CXA._0024PId(_1);
		return true;
	}

	public WeaponOutSideEnhanceInfo _0024ZHd()
	{
		return _0024CXA._0024pId();
	}

	public List<ItemInfo> _0024gid(int _1)
	{
		ConfigDataWeaponEnhanceInfo configDataWeaponEnhanceInfo = ConfigDataLoader.Instance.GetConfigDataWeaponEnhanceInfo(_1);
		if (configDataWeaponEnhanceInfo == null)
		{
			_0024Urb("武器强化等级错误 level：" + _1);
			return null;
		}
		int num = _0024EXA._0024QeC();
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(num);
		return configDataWeaponEnhanceInfo.ActorSign2NeedItems.get_Item(configDataCharacterInfo.ActorSign);
	}

	public void _0024Gid(ConfigDataShenlinjindanInfo _1)
	{
		if (_0024eXA._0024vDC() < _1.WeaponEnhanceLevel)
		{
			int _2 = -1;
			if (_0024YHd(_1.WeaponEnhanceLevel, ref _2, out var _))
			{
				_0024Trb("UseShenlinjindan, WeaponEnhance success, level={0} shenlinjindanLevel={1}", _0024eXA._0024vDC(), _1.WeaponEnhanceLevel);
			}
			else
			{
				_0024Urb("UseShenlinjindan, WeaponEnhance failed, level={0} shenlinjindanLevel={1}", _0024eXA._0024vDC(), _1.WeaponEnhanceLevel);
			}
		}
	}

	public int _0024Fid(long _1)
	{
		return _0024CXA._0024FNC(_1);
	}

	public bool _0024aid(out int _1)
	{
		int num = _0024EXA._0024fbC();
		ConfigDataWeaponGradeInfo configDataWeaponGradeInfo = _0024eXA._0024WDC();
		if (num < configDataWeaponGradeInfo.NeedCharLevel)
		{
			_1 = 3212;
			return false;
		}
		if (configDataWeaponGradeInfo.Next == 0)
		{
			_1 = 3702;
			return false;
		}
		if (ConfigDataLoader.Instance.GetConfigDataWeaponGradeInfo(configDataWeaponGradeInfo.Next) == null)
		{
			_1 = 3702;
			return false;
		}
		_1 = 0;
		return true;
	}

	public void _0024Aid()
	{
		int num = _0024CXA._0024CNC();
		_0024CXA._0024rId(num + 1);
		ConfigDataWeaponGradeInfo configDataWeaponGradeInfo = _0024eXA._0024WDC();
		if (_0024gXA._0024CkC(configDataWeaponGradeInfo.BeReplaceIsActive, configDataWeaponGradeInfo.BeReplaceSkillId))
		{
			_0024FXA._0024mHd(configDataWeaponGradeInfo.BeReplaceIsActive, configDataWeaponGradeInfo.BeReplaceSkillId, out var );
			if (_0024FXA._0024kHd(configDataWeaponGradeInfo.ReplaceIsActive, configDataWeaponGradeInfo.ReplaceSkillId, out ))
			{
				_0024FXA._0024KHd(configDataWeaponGradeInfo.ReplaceIsActive, configDataWeaponGradeInfo.ReplaceSkillId, out );
			}
		}
		_0024eXA._0024bjC();
		m_env._0024Cjd(new GameEventDefault(GameEventIdDefine.CharacterWeaponGradeUp, _0024EXA._0024QeC()));
	}

	public bool _0024bid(SoulItemInfo _1, int _1, out int _1)
	{
		if (!_0024Bid(_1, _1, out _1))
		{
			return false;
		}
		ConfigDataSoulStoneInfo configDataSoulStoneInfo = ConfigDataLoader.Instance.GetConfigDataSoulStoneInfo(_1.m_itemId);
		if (configDataSoulStoneInfo.SoulType != SoulStoneType.SoulStoneType_None)
		{
			int num = _0024CXA._0024GNC();
			for (int i = 0; i < num; i++)
			{
				if (i != _1)
				{
					SoulItemInfo soulItemInfo = _0024Lrb(i);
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

	public bool _0024Bid(SoulItemInfo _1, int _1, out int _1)
	{
		if (!_0024krb(_1))
		{
			_1 = 3707;
			return false;
		}
		ConfigDataSoulStoneInfo configDataSoulStoneInfo = ConfigDataLoader.Instance.GetConfigDataSoulStoneInfo(_1.m_itemId);
		CareerType item = _0024EXA._0024ibC();
		if (!configDataSoulStoneInfo.Careers.Contains(item))
		{
			_1 = 3222;
			return false;
		}
		_1 = 0;
		return true;
	}

	public bool _0024cid(SoulItemInfo _1, int _1, out int _1)
	{
		_0024CXA._0024ENC(_1, _1);
		_0024eXA._0024BjC();
		_1 = 0;
		return true;
	}

	public bool _0024Cid(long _1, out int _1)
	{
		bool flag = false;
		SoulItemInfo[] array = _0024CXA._0024DNC();
		foreach (SoulItemInfo soulItemInfo in array)
		{
			if (soulItemInfo != null && soulItemInfo.InstanceId == _1)
			{
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			_1 = 3705;
			return false;
		}
		_1 = 0;
		return true;
	}

	public bool _0024did(long _1, out int _1)
	{
		_0024CXA._0024fNC(_1);
		m_owner._0024qcd()._0024cjC();
		_1 = 0;
		return true;
	}

	public KeyValuePair<WeaponSlotStatus, SoulItemInfo>[] _0024Did()
	{
		int num = _0024CXA._0024GNC();
		KeyValuePair<WeaponSlotStatus, SoulItemInfo>[] array = new KeyValuePair<WeaponSlotStatus, SoulItemInfo>[num];
		for (int i = 0; i < num; i++)
		{
			array[i] = _0024lrb(i);
		}
		return array;
	}

	public KeyValuePair<WeaponSlotStatus, SoulItemInfo> _0024lrb(int _1)
	{
		WeaponSlotStatus key = _0024Eid(_1);
		SoulItemInfo value = _0024CXA._0024gNC(_1);
		return new KeyValuePair<WeaponSlotStatus, SoulItemInfo>(key, value);
	}

	public WeaponSlotStatus _0024Eid(int _1)
	{
		int num = _0024CXA._0024GNC();
		if (_1 >= num || _1 < 0)
		{
			_0024Urb("查询的槽位索引越界 Index：" + _1);
			return WeaponSlotStatus.CantUnlock;
		}
		if (_0024krb(_1))
		{
			long num2 = _0024CXA._0024QId(_1);
			if (num2 <= 0 || num2 == long.MaxValue)
			{
				return WeaponSlotStatus.Unlocked;
			}
			return WeaponSlotStatus.Inlayed;
		}
		return WeaponSlotStatus.CantUnlock;
	}

	public SoulItemInfo _0024Lrb(int _1)
	{
		int num = _0024CXA._0024GNC();
		if (_1 >= num || _1 < 0)
		{
			_0024Urb("查询的槽位索引越界 Index：" + _1);
			return null;
		}
		return _0024CXA._0024gNC(_1);
	}

	public WeaponInfo _0024fid()
	{
		return _0024CXA._0024OId();
	}

	public long _0024eid(int _1)
	{
		return _0024CXA._0024QId(_1);
	}

	private void _0024mrb(int _1)
	{
		if (_0024GXA != null)
		{
			_0024GXA(_1);
		}
	}
}
