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
	private Action<int, int, int> _0024cXA;

	public event Action<int, int, int> EventOnStarCrystalReplace
	{
		[CompilerGenerated]
		add
		{
			Action<int, int, int> action = _0024cXA;
			Action<int, int, int> action2;
			do
			{
				action2 = action;
				Action<int, int, int> value2 = (Action<int, int, int>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024cXA, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<int, int, int> action = _0024cXA;
			Action<int, int, int> action2;
			do
			{
				action2 = action;
				Action<int, int, int> value2 = (Action<int, int, int>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024cXA, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public StaticActorCompStarCrystal(IStaticActorCompOwner _1, IStaticActorStarCrystalDataContainer _1)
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
		m_actorCompBasic = m_owner._0024Qcd();
		m_actorCompDivineWeapon = m_owner._0024qjd();
		_0024Irb();
		return true;
	}

	public override bool _0024hIC()
	{
		if (!base._0024hIC())
		{
			return false;
		}
		return true;
	}

	public bool _0024QHd(int _1, out int _1)
	{
		_1 = 0;
		int num = m_owner._0024Qcd()._0024QeC();
		if (ConfigDataLoader.Instance.GetConfigDataCharacterInfo(num) == null)
		{
			_1 = 3200;
			return false;
		}
		List<int> starCrystalSlotIdListByCharId = ConfigDataLoader.Instance.GetStarCrystalSlotIdListByCharId(num);
		if (starCrystalSlotIdListByCharId == null || starCrystalSlotIdListByCharId.Count == 0)
		{
			_0024Urb("CanStarCrystalReplace has not config. slotId：{0}, charId:{1}", _1, num);
			_1 = 10400;
			return false;
		}
		if (!starCrystalSlotIdListByCharId.Contains(_1))
		{
			_0024Urb("CanStarCrystalReplace wrong param . slotId：{0}, charId:{1}", _1, num);
			_1 = -33;
			return false;
		}
		if (m_dc._0024iId(_1) == 0)
		{
			_0024Urb("CanStarCrystalReplace slot has not randomResult . slotId：{0}, charId:{1}", _1, num);
			_1 = int.MinValue;
			return false;
		}
		if (m_actorCompDivineWeapon._0024YGd().TryGetValue(_1, out var value))
		{
			if (!value)
			{
				_0024Urb("CanStarCrystalReplace slot is lock(1) . slotId：{0}, charId:{1}", _1, num);
				_1 = 10402;
				return false;
			}
			return true;
		}
		_0024Urb("CanStarCrystalReplace slot is lock(2) . slotId：{0}, charId:{1}", _1, num);
		_1 = 10402;
		return false;
	}

	public bool _0024rHd(int _1, out int _1, out int _1)
	{
		_1 = m_dc._0024iId(_1);
		return _0024wHd(_1, _1, out _1);
	}

	public bool _0024sHd(int _1, out int _1)
	{
		_1 = 0;
		int num = m_owner._0024Qcd()._0024QeC();
		if (ConfigDataLoader.Instance.GetConfigDataCharacterInfo(num) == null)
		{
			_1 = 3200;
			return false;
		}
		List<int> starCrystalSlotIdListByCharId = ConfigDataLoader.Instance.GetStarCrystalSlotIdListByCharId(num);
		if (starCrystalSlotIdListByCharId == null || starCrystalSlotIdListByCharId.Count == 0)
		{
			_0024Urb("StarCrystalDrop has not config. slotId：{0}, charId:{1}", _1, num);
			_1 = 10400;
			return false;
		}
		if (!starCrystalSlotIdListByCharId.Contains(_1))
		{
			_0024Urb("StarCrystalDrop wrong param . slotId：{0}, charId:{1}", _1, num);
			_1 = -33;
			return false;
		}
		if (m_dc._0024iId(_1) == 0)
		{
			_0024Urb("StarCrystalDrop slot has not randomResult . slotId：{0}, charId:{1}", _1, num);
			_1 = int.MinValue;
			return false;
		}
		if (m_actorCompDivineWeapon._0024YGd().TryGetValue(_1, out var value))
		{
			if (!value)
			{
				_0024Urb("StarCrystalDrop slot is lock(1) . slotId：{0}, charId:{1}", _1, num);
				_1 = 10402;
				return false;
			}
			return true;
		}
		_0024Urb("StarCrystalDrop slot is lock(2) . slotId：{0}, charId:{1}", _1, num);
		_1 = 10402;
		return false;
	}

	public bool _0024SHd(int _1, out int _1, out int _1)
	{
		_1 = 0;
		_1 = m_dc._0024iId(_1);
		m_dc._0024HId(_1, 0, out _1);
		return true;
	}

	public bool _0024RHd(int _1, int _1, out int _1)
	{
		_1 = 0;
		int num = m_owner._0024Qcd()._0024QeC();
		if (ConfigDataLoader.Instance.GetConfigDataCharacterInfo(num) == null)
		{
			_1 = 3200;
			return false;
		}
		List<int> starCrystalSlotIdListByCharId = ConfigDataLoader.Instance.GetStarCrystalSlotIdListByCharId(num);
		if (starCrystalSlotIdListByCharId == null || starCrystalSlotIdListByCharId.Count == 0)
		{
			_0024Urb("StarCrystalCondense has not config. slotId：{0}, charId:{1}", _1, num);
			_1 = 10400;
			return false;
		}
		if (!starCrystalSlotIdListByCharId.Contains(_1))
		{
			_0024Urb("CanStarCrystalCondense wrong param . slotId：{0}, charId:{1}", _1, num);
			_1 = -33;
			return false;
		}
		if (m_dc._0024iId(_1) != 0)
		{
			_0024Urb("CanStarCrystalCondense slot has randomResult , should drop. slotId：{0}, charId:{1}", _1, num);
			_1 = 10401;
			return false;
		}
		if (m_actorCompDivineWeapon._0024YGd().TryGetValue(_1, out var value))
		{
			if (!value)
			{
				_0024Urb("StarCrystalCondense slot is lock(1) . slotId：{0}, charId:{1}", _1, num);
				_1 = 10402;
				return false;
			}
			return true;
		}
		_0024Urb("StarCrystalCondense slot is lock(2) . slotId：{0}, charId:{1}", _1, num);
		_1 = 10402;
		return false;
	}

	public CharacterStarCrystalInfo _0024tHd()
	{
		return m_dc._0024KId();
	}

	public bool _0024THd(int _1, int _1, out int _1)
	{
		m_dc._0024HId(_1, _1, out _1);
		return true;
	}

	public int _0024uHd(int _1)
	{
		return m_dc._0024iId(_1);
	}

	public bool _0024xHd(int _1, CharacterStarCrystalCondenseLog _1, out int _1)
	{
		m_dc._0024IId(_1, _1, out _1);
		return true;
	}

	public CharacterStarCrystalCondenseLog _0024XHd(int _1)
	{
		return m_dc._0024jId(_1);
	}

	public bool _0024wHd(int _1, int _1, out int _1)
	{
		_1 = 0;
		ICommonActorCompStarCrystal commonActorCompStarCrystal = m_owner._0024sAC();
		int num = m_owner._0024Qcd()._0024QeC();
		m_dc._0024GId(_1, _1, out _1);
		m_dc._0024HId(_1, 0, out _1);
		commonActorCompStarCrystal._0024IkC(_1, _1);
		_0024jrb(num, _1, _1);
		return true;
	}

	public bool _0024UHd(int _1, int _1, out int _1)
	{
		m_dc._0024JId(_1, _1, out _1);
		return true;
	}

	public int _0024vHd(int _1)
	{
		return m_dc._0024kId(_1);
	}

	public Dictionary<PropertiesId, int> _0024VHd()
	{
		Dictionary<PropertiesId, int> dictionary = new Dictionary<PropertiesId, int>(EqualityComparer.m_propertiesIdComparer);
		foreach (KeyValuePair<int, int> item in m_dc._0024YnC())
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

	public void _0024WHd(int _1)
	{
		GameEventDefault gameEventDefault = new GameEventDefault(GameEventIdDefine.StarCrystalCondense, _1);
		m_env._0024Cjd(gameEventDefault);
	}

	protected void _0024Irb()
	{
		ICommonActorCompStarCrystal commonActorCompStarCrystal = m_owner._0024sAC();
		Dictionary<int, int> dictionary = commonActorCompStarCrystal._0024hkC();
		if (dictionary != null && dictionary.Count != 0)
		{
			return;
		}
		foreach (int item in ConfigDataLoader.Instance.GetStarCrystalSlotIdListByCharId(m_actorCompBasic._0024QeC()))
		{
			commonActorCompStarCrystal._0024IkC(item, 0);
			int  = 0;
			m_dc._0024GId(item, 0, out );
			m_dc._0024HId(item, 0, out );
			m_dc._0024IId(item, new CharacterStarCrystalCondenseLog(), out );
		}
		foreach (StarCrystalSlotType item2 in ConfigDataLoader.Instance.GetStarCrystalSlotTypeListByCharId(m_actorCompBasic._0024QeC()))
		{
			int _2 = 0;
			m_dc._0024JId((int)item2, 0, out _2);
		}
	}

	private void _0024jrb(int _1, int _1, int _1)
	{
		if (_0024cXA != null)
		{
			_0024cXA(_1, _1, _1);
		}
	}
}
