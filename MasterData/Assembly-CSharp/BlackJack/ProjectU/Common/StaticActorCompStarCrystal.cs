using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class StaticActorCompStarCrystal : StaticActorCompBase, IStaticActorCompStarCrystal, ICommonActorComp, IStaticActorStarCrystal
{
	protected IStaticActorStarCrystalDataContainer m_dc;

	protected ICommonActorCompBasic m_actorCompBasic;

	protected IStaticActorCompDivineWeapon m_actorCompDivineWeapon;

	[CompilerGenerated]
	private Action<int, int, int> _0024tzA;

	public event Action<int, int, int> EventOnStarCrystalReplace
	{
		[CompilerGenerated]
		add
		{
			Action<int, int, int> action = _0024tzA;
			Action<int, int, int> action2;
			do
			{
				action2 = action;
				Action<int, int, int> value2 = (Action<int, int, int>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024tzA, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<int, int, int> action = _0024tzA;
			Action<int, int, int> action2;
			do
			{
				action2 = action;
				Action<int, int, int> value2 = (Action<int, int, int>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024tzA, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public StaticActorCompStarCrystal(IStaticActorCompOwner _1, IStaticActorStarCrystalDataContainer _1)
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
		m_actorCompBasic = m_owner._0024SGd();
		m_actorCompDivineWeapon = m_owner._0024tNd();
		_0024mrb();
		return true;
	}

	public override bool _0024DnC()
	{
		if (!base._0024DnC())
		{
			return false;
		}
		return true;
	}

	public bool _0024tmd(int _1, out int _1)
	{
		_1 = 0;
		int num = m_owner._0024SGd()._0024MIC();
		if (ConfigDataLoader.Instance.GetConfigDataCharacterInfo(num) == null)
		{
			_1 = 3200;
			return false;
		}
		List<int> starCrystalSlotIdListByCharId = ConfigDataLoader.Instance.GetStarCrystalSlotIdListByCharId(num);
		if (starCrystalSlotIdListByCharId == null || starCrystalSlotIdListByCharId.Count == 0)
		{
			_0024Xrb("CanStarCrystalReplace has not config. slotId：{0}, charId:{1}", _1, num);
			_1 = 10400;
			return false;
		}
		if (!starCrystalSlotIdListByCharId.Contains(_1))
		{
			_0024Xrb("CanStarCrystalReplace wrong param . slotId：{0}, charId:{1}", _1, num);
			_1 = -33;
			return false;
		}
		if (m_dc._0024lnd(_1) == 0)
		{
			_0024Xrb("CanStarCrystalReplace slot has not randomResult . slotId：{0}, charId:{1}", _1, num);
			_1 = int.MinValue;
			return false;
		}
		if (m_actorCompDivineWeapon._0024bLd().TryGetValue(_1, out var value))
		{
			if (!value)
			{
				_0024Xrb("CanStarCrystalReplace slot is lock(1) . slotId：{0}, charId:{1}", _1, num);
				_1 = 10402;
				return false;
			}
			return true;
		}
		_0024Xrb("CanStarCrystalReplace slot is lock(2) . slotId：{0}, charId:{1}", _1, num);
		_1 = 10402;
		return false;
	}

	public bool _0024Tmd(int _1, out int _1, out int _1)
	{
		_1 = m_dc._0024lnd(_1);
		return _0024Ymd(_1, _1, out _1);
	}

	public bool _0024Umd(int _1, out int _1)
	{
		_1 = 0;
		int num = m_owner._0024SGd()._0024MIC();
		if (ConfigDataLoader.Instance.GetConfigDataCharacterInfo(num) == null)
		{
			_1 = 3200;
			return false;
		}
		List<int> starCrystalSlotIdListByCharId = ConfigDataLoader.Instance.GetStarCrystalSlotIdListByCharId(num);
		if (starCrystalSlotIdListByCharId == null || starCrystalSlotIdListByCharId.Count == 0)
		{
			_0024Xrb("StarCrystalDrop has not config. slotId：{0}, charId:{1}", _1, num);
			_1 = 10400;
			return false;
		}
		if (!starCrystalSlotIdListByCharId.Contains(_1))
		{
			_0024Xrb("StarCrystalDrop wrong param . slotId：{0}, charId:{1}", _1, num);
			_1 = -33;
			return false;
		}
		if (m_dc._0024lnd(_1) == 0)
		{
			_0024Xrb("StarCrystalDrop slot has not randomResult . slotId：{0}, charId:{1}", _1, num);
			_1 = int.MinValue;
			return false;
		}
		if (m_actorCompDivineWeapon._0024bLd().TryGetValue(_1, out var value))
		{
			if (!value)
			{
				_0024Xrb("StarCrystalDrop slot is lock(1) . slotId：{0}, charId:{1}", _1, num);
				_1 = 10402;
				return false;
			}
			return true;
		}
		_0024Xrb("StarCrystalDrop slot is lock(2) . slotId：{0}, charId:{1}", _1, num);
		_1 = 10402;
		return false;
	}

	public bool _0024vmd(int _1, out int _1, out int _1)
	{
		_1 = 0;
		_1 = m_dc._0024lnd(_1);
		m_dc._0024Knd(_1, 0, out _1);
		return true;
	}

	public bool _0024umd(int _1, int _1, out int _1)
	{
		_1 = 0;
		int num = m_owner._0024SGd()._0024MIC();
		if (ConfigDataLoader.Instance.GetConfigDataCharacterInfo(num) == null)
		{
			_1 = 3200;
			return false;
		}
		List<int> starCrystalSlotIdListByCharId = ConfigDataLoader.Instance.GetStarCrystalSlotIdListByCharId(num);
		if (starCrystalSlotIdListByCharId == null || starCrystalSlotIdListByCharId.Count == 0)
		{
			_0024Xrb("StarCrystalCondense has not config. slotId：{0}, charId:{1}", _1, num);
			_1 = 10400;
			return false;
		}
		if (!starCrystalSlotIdListByCharId.Contains(_1))
		{
			_0024Xrb("CanStarCrystalCondense wrong param . slotId：{0}, charId:{1}", _1, num);
			_1 = -33;
			return false;
		}
		if (m_dc._0024lnd(_1) != 0)
		{
			_0024Xrb("CanStarCrystalCondense slot has randomResult , should drop. slotId：{0}, charId:{1}", _1, num);
			_1 = 10401;
			return false;
		}
		if (m_actorCompDivineWeapon._0024bLd().TryGetValue(_1, out var value))
		{
			if (!value)
			{
				_0024Xrb("StarCrystalCondense slot is lock(1) . slotId：{0}, charId:{1}", _1, num);
				_1 = 10402;
				return false;
			}
			return true;
		}
		_0024Xrb("StarCrystalCondense slot is lock(2) . slotId：{0}, charId:{1}", _1, num);
		_1 = 10402;
		return false;
	}

	public CharacterStarCrystalInfo _0024Vmd()
	{
		return m_dc._0024Nnd();
	}

	public bool _0024wmd(int _1, int _1, out int _1)
	{
		m_dc._0024Knd(_1, _1, out _1);
		return true;
	}

	public int _0024Wmd(int _1)
	{
		return m_dc._0024lnd(_1);
	}

	public bool _0024Zmd(int _1, CharacterStarCrystalCondenseLog _1, out int _1)
	{
		m_dc._0024Lnd(_1, _1, out _1);
		return true;
	}

	public CharacterStarCrystalCondenseLog _0024aMd(int _1)
	{
		return m_dc._0024mnd(_1);
	}

	public bool _0024Ymd(int _1, int _1, out int _1)
	{
		_1 = 0;
		ICommonActorCompStarCrystal commonActorCompStarCrystal = m_owner._0024ofC();
		int num = m_owner._0024SGd()._0024MIC();
		m_dc._0024Jnd(_1, _1, out _1);
		m_dc._0024Knd(_1, 0, out _1);
		commonActorCompStarCrystal._0024fOC(_1, _1);
		_0024Mrb(num, _1, _1);
		return true;
	}

	public bool _0024xmd(int _1, int _1, out int _1)
	{
		m_dc._0024Mnd(_1, _1, out _1);
		return true;
	}

	public int _0024Xmd(int _1)
	{
		return m_dc._0024nnd(_1);
	}

	public Dictionary<PropertiesId, int> _0024ymd()
	{
		Dictionary<PropertiesId, int> dictionary = new Dictionary<PropertiesId, int>(EqualityComparer.m_propertiesIdComparer);
		foreach (KeyValuePair<int, int> item in m_dc._0024VRC())
		{
			_ = item.Key;
			int value = item.Value;
			if (value <= 0)
			{
				continue;
			}
			ConfigDataStarCrystalInfo configDataStarCrystalInfo = ConfigDataLoader.Instance.GetConfigDataStarCrystalInfo(value);
			if (configDataStarCrystalInfo == null)
			{
				continue;
			}
			foreach (CommonPropertyInfo properties in configDataStarCrystalInfo.PropertiesList)
			{
				if (!dictionary.ContainsKey(properties.Id))
				{
					dictionary.set_Item(properties.Id, properties.Value);
				}
				else
				{
					dictionary.get_Item(properties.Id) += properties.Value;
				}
			}
		}
		return dictionary;
	}

	public void _0024zmd(int _1)
	{
		GameEventDefault gameEventDefault = new GameEventDefault(GameEventIdDefine.StarCrystalCondense, _1);
		m_env._0024FNd(gameEventDefault);
	}

	protected void _0024mrb()
	{
		ICommonActorCompStarCrystal commonActorCompStarCrystal = m_owner._0024ofC();
		Dictionary<int, int> dictionary = commonActorCompStarCrystal._0024DOC();
		if (dictionary != null && dictionary.Count != 0)
		{
			return;
		}
		foreach (int item in ConfigDataLoader.Instance.GetStarCrystalSlotIdListByCharId(m_actorCompBasic._0024MIC()))
		{
			commonActorCompStarCrystal._0024fOC(item, 0);
			int  = 0;
			m_dc._0024Jnd(item, 0, out );
			m_dc._0024Knd(item, 0, out );
			m_dc._0024Lnd(item, new CharacterStarCrystalCondenseLog(), out );
		}
		foreach (StarCrystalSlotType item2 in ConfigDataLoader.Instance.GetStarCrystalSlotTypeListByCharId(m_actorCompBasic._0024MIC()))
		{
			int _2 = 0;
			m_dc._0024Mnd((int)item2, 0, out _2);
		}
	}

	private void _0024Mrb(int _1, int _1, int _1)
	{
		if (_0024tzA != null)
		{
			_0024tzA(_1, _1, _1);
		}
	}
}
