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
	private readonly IStaticActorWeaponDataContainer _0024TzA;

	private ConfigDataCharacterBaseInfo _0024uzA;

	private ConfigDataCharacterInfo _0024UzA;

	private ICommonActorCompWeapon _0024vzA;

	private ICommonActorCompBasic _0024VzA;

	private ICommonActorCompInnerPower _0024wzA;

	private IStaticActorCompSkill _0024WzA;

	private ICommonActorCompSkill _0024xzA;

	[CompilerGenerated]
	private Action<int> _0024XzA;

	public event Action<int> EventOnWeaponEnhance
	{
		[CompilerGenerated]
		add
		{
			Action<int> action = _0024XzA;
			Action<int> action2;
			do
			{
				action2 = action;
				Action<int> value2 = (Action<int>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024XzA, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<int> action = _0024XzA;
			Action<int> action2;
			do
			{
				action2 = action;
				Action<int> value2 = (Action<int>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024XzA, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public StaticActorCompWeapon(IStaticActorCompOwner _1, IStaticActorWeaponDataContainer _1)
		: base(_1)
	{
		_0024TzA = _1;
	}

	public override bool _0024dnC()
	{
		if (!base._0024dnC())
		{
			return false;
		}
		_0024vzA = m_owner._0024sGd();
		_0024VzA = m_owner._0024SGd();
		_0024wzA = m_owner._0024EfC();
		_0024WzA = m_owner._0024RNd();
		_0024xzA = m_owner._0024TGd();
		return true;
	}

	public override bool _0024DnC()
	{
		if (!base._0024DnC())
		{
			return false;
		}
		_0024uzA = m_owner._0024SGd()._0024zMC();
		int num = m_owner._0024SGd()._0024MIC();
		_0024UzA = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(num);
		return true;
	}

	private bool _0024nrb(out int _1)
	{
		RepeatedField<int> openSlotEnhanceLevels = _0024TzA._0024Rnd().Config.OpenSlotEnhanceLevels;
		int item = _0024vzA._0024QiC();
		_1 = openSlotEnhanceLevels.IndexOf(item);
		return openSlotEnhanceLevels.Contains(item);
	}

	private bool _0024Nrb(int _1)
	{
		if (_0024TzA._0024Rnd().Config == null)
		{
			return false;
		}
		RepeatedField<int> openSlotEnhanceLevels = _0024TzA._0024Rnd().Config.OpenSlotEnhanceLevels;
		if (openSlotEnhanceLevels.Count <= _1)
		{
			return false;
		}
		int num = _0024vzA._0024QiC();
		return openSlotEnhanceLevels.get_Item(_1) <= num;
	}

	public int _0024jMd()
	{
		return _0024TzA._0024ZRC();
	}

	public bool _0024AMd(int _1, out int _1)
	{
		if (_0024vzA._0024QiC() >= ConfigDataWeaponEnhanceInfo.WeaponEnhanceMaxLv)
		{
			_1 = 3701;
			return false;
		}
		if (_0024wzA._0024VJC() < _1)
		{
			_1 = 3710;
			return false;
		}
		_1 = 0;
		return true;
	}

	public bool _0024bMd(int _1, ref int _1, out int _1)
	{
		int num = _0024vzA._0024QiC();
		RepeatedField<int> openSlotEnhanceLevels = _0024uzA.Weapon.OpenSlotEnhanceLevels;
		for (int i = 0; i < openSlotEnhanceLevels.Count; i++)
		{
			if (openSlotEnhanceLevels.get_Item(i) > num && openSlotEnhanceLevels.get_Item(i) <= _1)
			{
				_1 = i;
			}
		}
		_0024TzA._0024tnd(_1);
		_0024vzA._0024xnC(_1);
		GameEventDefault gameEventDefault = new GameEventDefault(GameEventIdDefine.CharacterWeaponLevelUp, _0024VzA._0024MIC(), _1);
		m_env._0024FNd(gameEventDefault);
		_0024prb(_1);
		_1 = 0;
		return true;
	}

	public bool _0024BMd(WeaponOutSideEnhanceInfo _1)
	{
		if (_1 == null && _0024TzA._0024snd() == null)
		{
			return false;
		}
		_0024TzA._0024Snd(_1);
		return true;
	}

	public WeaponOutSideEnhanceInfo _0024cMd()
	{
		return _0024TzA._0024snd();
	}

	public List<ItemInfo> _0024IMd(int _1)
	{
		ConfigDataWeaponEnhanceInfo configDataWeaponEnhanceInfo = ConfigDataLoader.Instance.GetConfigDataWeaponEnhanceInfo(_1);
		if (configDataWeaponEnhanceInfo == null)
		{
			_0024Xrb("武器强化等级错误 level：" + _1);
			return null;
		}
		int num = _0024VzA._0024MIC();
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(num);
		return configDataWeaponEnhanceInfo.ActorSign2NeedItems.get_Item(configDataCharacterInfo.ActorSign);
	}

	public void _0024JMd(ConfigDataShenlinjindanInfo _1)
	{
		if (_0024vzA._0024QiC() < _1.WeaponEnhanceLevel)
		{
			int _2 = -1;
			if (_0024bMd(_1.WeaponEnhanceLevel, ref _2, out var _))
			{
				_0024Wrb("UseShenlinjindan, WeaponEnhance success, level={0} shenlinjindanLevel={1}", _0024vzA._0024QiC(), _1.WeaponEnhanceLevel);
			}
			else
			{
				_0024Xrb("UseShenlinjindan, WeaponEnhance failed, level={0} shenlinjindanLevel={1}", _0024vzA._0024QiC(), _1.WeaponEnhanceLevel);
			}
		}
	}

	public int _0024iMd(long _1)
	{
		return _0024TzA._0024CsC(_1);
	}

	public bool _0024CMd(out int _1)
	{
		int num = _0024VzA._0024bFC();
		ConfigDataWeaponGradeInfo configDataWeaponGradeInfo = _0024vzA._0024siC();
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

	public void _0024dMd()
	{
		int num = _0024TzA._0024ZRC();
		_0024TzA._0024und(num + 1);
		ConfigDataWeaponGradeInfo configDataWeaponGradeInfo = _0024vzA._0024siC();
		if (_0024xzA._0024zoC(configDataWeaponGradeInfo.BeReplaceIsActive, configDataWeaponGradeInfo.BeReplaceSkillId))
		{
			_0024WzA._0024Omd(configDataWeaponGradeInfo.BeReplaceIsActive, configDataWeaponGradeInfo.BeReplaceSkillId, out var );
			if (_0024WzA._0024Mmd(configDataWeaponGradeInfo.ReplaceIsActive, configDataWeaponGradeInfo.ReplaceSkillId, out ))
			{
				_0024WzA._0024nmd(configDataWeaponGradeInfo.ReplaceIsActive, configDataWeaponGradeInfo.ReplaceSkillId, out );
			}
		}
		_0024vzA._0024XnC();
		m_env._0024FNd(new GameEventDefault(GameEventIdDefine.CharacterWeaponGradeUp, _0024VzA._0024MIC()));
	}

	public bool _0024DMd(SoulItemInfo _1, int _1, out int _1)
	{
		if (!_0024eMd(_1, _1, out _1))
		{
			return false;
		}
		ConfigDataSoulStoneInfo configDataSoulStoneInfo = ConfigDataLoader.Instance.GetConfigDataSoulStoneInfo(_1.m_itemId);
		if (configDataSoulStoneInfo.SoulType != SoulStoneType.SoulStoneType_None)
		{
			int num = _0024TzA._0024DsC();
			for (int i = 0; i < num; i++)
			{
				if (i != _1)
				{
					SoulItemInfo soulItemInfo = _0024Orb(i);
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

	public bool _0024eMd(SoulItemInfo _1, int _1, out int _1)
	{
		if (!_0024Nrb(_1))
		{
			_1 = 3707;
			return false;
		}
		ConfigDataSoulStoneInfo configDataSoulStoneInfo = ConfigDataLoader.Instance.GetConfigDataSoulStoneInfo(_1.m_itemId);
		CareerType item = _0024VzA._0024eFC();
		if (!configDataSoulStoneInfo.Careers.Contains(item))
		{
			_1 = 3222;
			return false;
		}
		_1 = 0;
		return true;
	}

	public bool _0024EMd(SoulItemInfo _1, int _1, out int _1)
	{
		_0024TzA._0024BsC(_1, _1);
		_0024vzA._0024ynC();
		_1 = 0;
		return true;
	}

	public bool _0024fMd(long _1, out int _1)
	{
		bool flag = false;
		SoulItemInfo[] array = _0024TzA._0024AsC();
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

	public bool _0024FMd(long _1, out int _1)
	{
		_0024TzA._0024csC(_1);
		m_owner._0024sGd()._0024YnC();
		_1 = 0;
		return true;
	}

	public KeyValuePair<WeaponSlotStatus, SoulItemInfo>[] _0024gMd()
	{
		int num = _0024TzA._0024DsC();
		KeyValuePair<WeaponSlotStatus, SoulItemInfo>[] array = new KeyValuePair<WeaponSlotStatus, SoulItemInfo>[num];
		for (int i = 0; i < num; i++)
		{
			array[i] = _0024orb(i);
		}
		return array;
	}

	public KeyValuePair<WeaponSlotStatus, SoulItemInfo> _0024orb(int _1)
	{
		WeaponSlotStatus key = _0024hMd(_1);
		SoulItemInfo value = _0024TzA._0024dsC(_1);
		return new KeyValuePair<WeaponSlotStatus, SoulItemInfo>(key, value);
	}

	public WeaponSlotStatus _0024hMd(int _1)
	{
		int num = _0024TzA._0024DsC();
		if (_1 >= num || _1 < 0)
		{
			_0024Xrb("查询的槽位索引越界 Index：" + _1);
			return WeaponSlotStatus.CantUnlock;
		}
		if (_0024Nrb(_1))
		{
			long num2 = _0024TzA._0024Tnd(_1);
			if (num2 <= 0 || num2 == long.MaxValue)
			{
				return WeaponSlotStatus.Unlocked;
			}
			return WeaponSlotStatus.Inlayed;
		}
		return WeaponSlotStatus.CantUnlock;
	}

	public SoulItemInfo _0024Orb(int _1)
	{
		int num = _0024TzA._0024DsC();
		if (_1 >= num || _1 < 0)
		{
			_0024Xrb("查询的槽位索引越界 Index：" + _1);
			return null;
		}
		return _0024TzA._0024dsC(_1);
	}

	public WeaponInfo _0024HMd()
	{
		return _0024TzA._0024Rnd();
	}

	public long _0024GMd(int _1)
	{
		return _0024TzA._0024Tnd(_1);
	}

	private void _0024prb(int _1)
	{
		if (_0024XzA != null)
		{
			_0024XzA(_1);
		}
	}
}
