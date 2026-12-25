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
	private readonly IStaticActorWeaponDataContainer _0024rZA;

	private ConfigDataCharacterBaseInfo _0024RZA;

	private ConfigDataCharacterInfo _0024sZA;

	private ICommonActorCompWeapon _0024SZA;

	private ICommonActorCompBasic _0024tZA;

	private ICommonActorCompInnerPower _0024TZA;

	private IStaticActorCompSkill _0024uZA;

	private ICommonActorCompSkill _0024UZA;

	[CompilerGenerated]
	private Action<int> _0024vZA;

	public event Action<int> EventOnWeaponEnhance
	{
		[CompilerGenerated]
		add
		{
			Action<int> action = _0024vZA;
			Action<int> action2;
			do
			{
				action2 = action;
				Action<int> value2 = (Action<int>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024vZA, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<int> action = _0024vZA;
			Action<int> action2;
			do
			{
				action2 = action;
				Action<int> value2 = (Action<int>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024vZA, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public StaticActorCompWeapon(IStaticActorCompOwner p1, IStaticActorWeaponDataContainer p2)
		: base(p1)
	{
		_0024rZA = p2;
	}

	public override bool _0024BoC()
	{
		if (!base._0024BoC())
		{
			return false;
		}
		_0024SZA = m_owner._0024uHd();
		_0024tZA = m_owner._0024UHd();
		_0024TZA = m_owner._0024agC();
		_0024uZA = m_owner._0024TOd();
		_0024UZA = m_owner._0024VHd();
		return true;
	}

	public override bool _0024coC()
	{
		if (!base._0024coC())
		{
			return false;
		}
		_0024RZA = m_owner._0024UHd()._0024XNC();
		int p = m_owner._0024UHd()._0024IJC();
		_0024sZA = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(p);
		return true;
	}

	private bool _0024URb(out int p1)
	{
		RepeatedField<int> openSlotEnhanceLevels = _0024rZA._0024Tod().Config.OpenSlotEnhanceLevels;
		int item = _0024SZA._0024MjC();
		p1 = openSlotEnhanceLevels.IndexOf(item);
		return openSlotEnhanceLevels.Contains(item);
	}

	private bool _0024vRb(int p1)
	{
		if (_0024rZA._0024Tod().Config == null)
		{
			return false;
		}
		RepeatedField<int> openSlotEnhanceLevels = _0024rZA._0024Tod().Config.OpenSlotEnhanceLevels;
		if (openSlotEnhanceLevels.Count <= p1)
		{
			return false;
		}
		int num = _0024SZA._0024MjC();
		return openSlotEnhanceLevels.get_Item(p1) <= num;
	}

	public int _0024lNd()
	{
		return _0024rZA._0024ySC();
	}

	public bool _0024CNd(int p1, out int p2)
	{
		if (_0024SZA._0024MjC() >= ConfigDataWeaponEnhanceInfo.WeaponEnhanceMaxLv)
		{
			p2 = 3701;
			return false;
		}
		if (_0024TZA._0024tKC() < p1)
		{
			p2 = 3710;
			return false;
		}
		p2 = 0;
		return true;
	}

	public bool _0024dNd(int p1, ref int p2, out int p3)
	{
		int num = _0024SZA._0024MjC();
		RepeatedField<int> openSlotEnhanceLevels = _0024RZA.Weapon.OpenSlotEnhanceLevels;
		for (int i = 0; i < openSlotEnhanceLevels.Count; i++)
		{
			if (openSlotEnhanceLevels.get_Item(i) > num && openSlotEnhanceLevels.get_Item(i) <= p1)
			{
				p2 = i;
			}
		}
		_0024rZA._0024vod(p1);
		_0024SZA._0024VoC(p1);
		GameEventDefault p4 = new GameEventDefault(GameEventIdDefine.CharacterWeaponLevelUp, _0024tZA._0024IJC(), p1);
		m_env._0024HOd(p4);
		_0024WRb(p1);
		p3 = 0;
		return true;
	}

	public bool _0024DNd(WeaponOutSideEnhanceInfo p1)
	{
		if (p1 == null && _0024rZA._0024uod() == null)
		{
			return false;
		}
		_0024rZA._0024Uod(p1);
		return true;
	}

	public WeaponOutSideEnhanceInfo _0024eNd()
	{
		return _0024rZA._0024uod();
	}

	public List<ItemInfo> _0024KNd(int p1)
	{
		ConfigDataWeaponEnhanceInfo configDataWeaponEnhanceInfo = ConfigDataLoader.Instance.GetConfigDataWeaponEnhanceInfo(p1);
		if (configDataWeaponEnhanceInfo == null)
		{
			_0024fsb("武器强化等级错误 level：" + p1);
			return null;
		}
		int p2 = _0024tZA._0024IJC();
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(p2);
		return configDataWeaponEnhanceInfo.ActorSign2NeedItems.get_Item(configDataCharacterInfo.ActorSign);
	}

	public void _0024LNd(ConfigDataShenlinjindanInfo p1)
	{
		if (_0024SZA._0024MjC() < p1.WeaponEnhanceLevel)
		{
			int p2 = -1;
			if (_0024dNd(p1.WeaponEnhanceLevel, ref p2, out var _))
			{
				_0024esb("UseShenlinjindan, WeaponEnhance success, level={0} shenlinjindanLevel={1}", _0024SZA._0024MjC(), p1.WeaponEnhanceLevel);
			}
			else
			{
				_0024fsb("UseShenlinjindan, WeaponEnhance failed, level={0} shenlinjindanLevel={1}", _0024SZA._0024MjC(), p1.WeaponEnhanceLevel);
			}
		}
	}

	public int _0024kNd(long p1)
	{
		return _0024rZA._0024btC(p1);
	}

	public bool _0024ENd(out int p1)
	{
		int num = _0024tZA._0024WgC();
		ConfigDataWeaponGradeInfo configDataWeaponGradeInfo = _0024SZA._0024ojC();
		if (num < configDataWeaponGradeInfo.NeedCharLevel)
		{
			p1 = 3212;
			return false;
		}
		if (configDataWeaponGradeInfo.Next == 0)
		{
			p1 = 3702;
			return false;
		}
		if (ConfigDataLoader.Instance.GetConfigDataWeaponGradeInfo(configDataWeaponGradeInfo.Next) == null)
		{
			p1 = 3702;
			return false;
		}
		p1 = 0;
		return true;
	}

	public void _0024fNd()
	{
		int num = _0024rZA._0024ySC();
		_0024rZA._0024wod(num + 1);
		ConfigDataWeaponGradeInfo configDataWeaponGradeInfo = _0024SZA._0024ojC();
		if (_0024UZA._0024XpC(configDataWeaponGradeInfo.BeReplaceIsActive, configDataWeaponGradeInfo.BeReplaceSkillId))
		{
			_0024uZA._0024Qnd(configDataWeaponGradeInfo.BeReplaceIsActive, configDataWeaponGradeInfo.BeReplaceSkillId, out var p);
			if (_0024uZA._0024Ond(configDataWeaponGradeInfo.ReplaceIsActive, configDataWeaponGradeInfo.ReplaceSkillId, out p))
			{
				_0024uZA._0024pnd(configDataWeaponGradeInfo.ReplaceIsActive, configDataWeaponGradeInfo.ReplaceSkillId, out p);
			}
		}
		_0024SZA._0024woC();
		m_env._0024HOd(new GameEventDefault(GameEventIdDefine.CharacterWeaponGradeUp, _0024tZA._0024IJC()));
	}

	public bool _0024FNd(SoulItemInfo p1, int p2, out int p3)
	{
		if (!_0024gNd(p1, p2, out p3))
		{
			return false;
		}
		ConfigDataSoulStoneInfo configDataSoulStoneInfo = ConfigDataLoader.Instance.GetConfigDataSoulStoneInfo(p1.m_itemId);
		if (configDataSoulStoneInfo.SoulType != SoulStoneType.SoulStoneType_None)
		{
			int num = _0024rZA._0024ctC();
			for (int i = 0; i < num; i++)
			{
				if (i != p2)
				{
					SoulItemInfo soulItemInfo = _0024wRb(i);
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

	public bool _0024gNd(SoulItemInfo p1, int p2, out int p3)
	{
		if (!_0024vRb(p2))
		{
			p3 = 3707;
			return false;
		}
		ConfigDataSoulStoneInfo configDataSoulStoneInfo = ConfigDataLoader.Instance.GetConfigDataSoulStoneInfo(p1.m_itemId);
		CareerType item = _0024tZA._0024ZgC();
		if (!configDataSoulStoneInfo.Careers.Contains(item))
		{
			p3 = 3222;
			return false;
		}
		p3 = 0;
		return true;
	}

	public bool _0024GNd(SoulItemInfo p1, int p2, out int p3)
	{
		_0024rZA._0024atC(p2, p1);
		_0024SZA._0024WoC();
		p3 = 0;
		return true;
	}

	public bool _0024hNd(long p1, out int p2)
	{
		bool flag = false;
		SoulItemInfo[] array = _0024rZA._0024zSC();
		foreach (SoulItemInfo soulItemInfo in array)
		{
			if (soulItemInfo != null && soulItemInfo.InstanceId == p1)
			{
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			p2 = 3705;
			return false;
		}
		p2 = 0;
		return true;
	}

	public bool _0024HNd(long p1, out int p2)
	{
		_0024rZA._0024AtC(p1);
		m_owner._0024uHd()._0024xoC();
		p2 = 0;
		return true;
	}

	public KeyValuePair<WeaponSlotStatus, SoulItemInfo>[] _0024iNd()
	{
		int num = _0024rZA._0024ctC();
		KeyValuePair<WeaponSlotStatus, SoulItemInfo>[] array = new KeyValuePair<WeaponSlotStatus, SoulItemInfo>[num];
		for (int i = 0; i < num; i++)
		{
			array[i] = _0024VRb(i);
		}
		return array;
	}

	public KeyValuePair<WeaponSlotStatus, SoulItemInfo> _0024VRb(int p1)
	{
		WeaponSlotStatus key = _0024jNd(p1);
		SoulItemInfo value = _0024rZA._0024BtC(p1);
		return new KeyValuePair<WeaponSlotStatus, SoulItemInfo>(key, value);
	}

	public WeaponSlotStatus _0024jNd(int p1)
	{
		int num = _0024rZA._0024ctC();
		if (p1 >= num || p1 < 0)
		{
			_0024fsb("查询的槽位索引越界 Index：" + p1);
			return WeaponSlotStatus.CantUnlock;
		}
		if (_0024vRb(p1))
		{
			long num2 = _0024rZA._0024Vod(p1);
			if (num2 <= 0 || num2 == long.MaxValue)
			{
				return WeaponSlotStatus.Unlocked;
			}
			return WeaponSlotStatus.Inlayed;
		}
		return WeaponSlotStatus.CantUnlock;
	}

	public SoulItemInfo _0024wRb(int p1)
	{
		int num = _0024rZA._0024ctC();
		if (p1 >= num || p1 < 0)
		{
			_0024fsb("查询的槽位索引越界 Index：" + p1);
			return null;
		}
		return _0024rZA._0024BtC(p1);
	}

	public WeaponInfo _0024JNd()
	{
		return _0024rZA._0024Tod();
	}

	public long _0024INd(int p1)
	{
		return _0024rZA._0024Vod(p1);
	}

	private void _0024WRb(int p1)
	{
		if (_0024vZA != null)
		{
			_0024vZA(p1);
		}
	}
}
