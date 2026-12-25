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
	private Action<int, int, int> _0024QZA;

	public event Action<int, int, int> EventOnStarCrystalReplace
	{
		[CompilerGenerated]
		add
		{
			Action<int, int, int> action = _0024QZA;
			Action<int, int, int> action2;
			do
			{
				action2 = action;
				Action<int, int, int> value2 = (Action<int, int, int>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024QZA, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<int, int, int> action = _0024QZA;
			Action<int, int, int> action2;
			do
			{
				action2 = action;
				Action<int, int, int> value2 = (Action<int, int, int>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024QZA, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public StaticActorCompStarCrystal(IStaticActorCompOwner p1, IStaticActorStarCrystalDataContainer p2)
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
		m_actorCompBasic = m_owner._0024UHd();
		m_actorCompDivineWeapon = m_owner._0024vOd();
		_0024TRb();
		return true;
	}

	public override bool _0024coC()
	{
		if (!base._0024coC())
		{
			return false;
		}
		return true;
	}

	public bool _0024vnd(int p1, out int p2)
	{
		p2 = 0;
		int num = m_owner._0024UHd()._0024IJC();
		if (ConfigDataLoader.Instance.GetConfigDataCharacterInfo(num) == null)
		{
			p2 = 3200;
			return false;
		}
		List<int> starCrystalSlotIdListByCharId = ConfigDataLoader.Instance.GetStarCrystalSlotIdListByCharId(num);
		if (starCrystalSlotIdListByCharId == null || starCrystalSlotIdListByCharId.Count == 0)
		{
			_0024fsb("CanStarCrystalReplace has not config. slotId：{0}, charId:{1}", p1, num);
			p2 = 10400;
			return false;
		}
		if (!starCrystalSlotIdListByCharId.Contains(p1))
		{
			_0024fsb("CanStarCrystalReplace wrong param . slotId：{0}, charId:{1}", p1, num);
			p2 = -33;
			return false;
		}
		if (m_dc._0024nod(p1) == 0)
		{
			_0024fsb("CanStarCrystalReplace slot has not randomResult . slotId：{0}, charId:{1}", p1, num);
			p2 = int.MinValue;
			return false;
		}
		if (m_actorCompDivineWeapon._0024dMd().TryGetValue(p1, out var value))
		{
			if (!value)
			{
				_0024fsb("CanStarCrystalReplace slot is lock(1) . slotId：{0}, charId:{1}", p1, num);
				p2 = 10402;
				return false;
			}
			return true;
		}
		_0024fsb("CanStarCrystalReplace slot is lock(2) . slotId：{0}, charId:{1}", p1, num);
		p2 = 10402;
		return false;
	}

	public bool _0024Vnd(int p1, out int p2, out int p3)
	{
		p2 = m_dc._0024nod(p1);
		return _0024ANd(p1, p2, out p3);
	}

	public bool _0024Wnd(int p1, out int p2)
	{
		p2 = 0;
		int num = m_owner._0024UHd()._0024IJC();
		if (ConfigDataLoader.Instance.GetConfigDataCharacterInfo(num) == null)
		{
			p2 = 3200;
			return false;
		}
		List<int> starCrystalSlotIdListByCharId = ConfigDataLoader.Instance.GetStarCrystalSlotIdListByCharId(num);
		if (starCrystalSlotIdListByCharId == null || starCrystalSlotIdListByCharId.Count == 0)
		{
			_0024fsb("StarCrystalDrop has not config. slotId：{0}, charId:{1}", p1, num);
			p2 = 10400;
			return false;
		}
		if (!starCrystalSlotIdListByCharId.Contains(p1))
		{
			_0024fsb("StarCrystalDrop wrong param . slotId：{0}, charId:{1}", p1, num);
			p2 = -33;
			return false;
		}
		if (m_dc._0024nod(p1) == 0)
		{
			_0024fsb("StarCrystalDrop slot has not randomResult . slotId：{0}, charId:{1}", p1, num);
			p2 = int.MinValue;
			return false;
		}
		if (m_actorCompDivineWeapon._0024dMd().TryGetValue(p1, out var value))
		{
			if (!value)
			{
				_0024fsb("StarCrystalDrop slot is lock(1) . slotId：{0}, charId:{1}", p1, num);
				p2 = 10402;
				return false;
			}
			return true;
		}
		_0024fsb("StarCrystalDrop slot is lock(2) . slotId：{0}, charId:{1}", p1, num);
		p2 = 10402;
		return false;
	}

	public bool _0024xnd(int p1, out int p2, out int p3)
	{
		p3 = 0;
		p2 = m_dc._0024nod(p1);
		m_dc._0024Mod(p1, 0, out p3);
		return true;
	}

	public bool _0024wnd(int p1, int p2, out int p3)
	{
		p3 = 0;
		int num = m_owner._0024UHd()._0024IJC();
		if (ConfigDataLoader.Instance.GetConfigDataCharacterInfo(num) == null)
		{
			p3 = 3200;
			return false;
		}
		List<int> starCrystalSlotIdListByCharId = ConfigDataLoader.Instance.GetStarCrystalSlotIdListByCharId(num);
		if (starCrystalSlotIdListByCharId == null || starCrystalSlotIdListByCharId.Count == 0)
		{
			_0024fsb("StarCrystalCondense has not config. slotId：{0}, charId:{1}", p1, num);
			p3 = 10400;
			return false;
		}
		if (!starCrystalSlotIdListByCharId.Contains(p1))
		{
			_0024fsb("CanStarCrystalCondense wrong param . slotId：{0}, charId:{1}", p1, num);
			p3 = -33;
			return false;
		}
		if (m_dc._0024nod(p1) != 0)
		{
			_0024fsb("CanStarCrystalCondense slot has randomResult , should drop. slotId：{0}, charId:{1}", p1, num);
			p3 = 10401;
			return false;
		}
		if (m_actorCompDivineWeapon._0024dMd().TryGetValue(p1, out var value))
		{
			if (!value)
			{
				_0024fsb("StarCrystalCondense slot is lock(1) . slotId：{0}, charId:{1}", p1, num);
				p3 = 10402;
				return false;
			}
			return true;
		}
		_0024fsb("StarCrystalCondense slot is lock(2) . slotId：{0}, charId:{1}", p1, num);
		p3 = 10402;
		return false;
	}

	public CharacterStarCrystalInfo _0024Xnd()
	{
		return m_dc._0024Pod();
	}

	public bool _0024ynd(int p1, int p2, out int p3)
	{
		m_dc._0024Mod(p1, p2, out p3);
		return true;
	}

	public int _0024Ynd(int p1)
	{
		return m_dc._0024nod(p1);
	}

	public bool _0024BNd(int p1, CharacterStarCrystalCondenseLog p2, out int p3)
	{
		m_dc._0024Nod(p1, p2, out p3);
		return true;
	}

	public CharacterStarCrystalCondenseLog _0024cNd(int p1)
	{
		return m_dc._0024ood(p1);
	}

	public bool _0024ANd(int p1, int p2, out int p3)
	{
		p3 = 0;
		ICommonActorCompStarCrystal commonActorCompStarCrystal = m_owner._0024JgC();
		int p4 = m_owner._0024UHd()._0024IJC();
		m_dc._0024Lod(p1, p2, out p3);
		m_dc._0024Mod(p1, 0, out p3);
		commonActorCompStarCrystal._0024DPC(p1, p2);
		_0024uRb(p4, p1, p2);
		return true;
	}

	public bool _0024znd(int p1, int p2, out int p3)
	{
		m_dc._0024Ood(p1, p2, out p3);
		return true;
	}

	public int _0024Znd(int p1)
	{
		return m_dc._0024pod(p1);
	}

	public Dictionary<PropertiesId, int> _0024aNd()
	{
		Dictionary<PropertiesId, int> dictionary = new Dictionary<PropertiesId, int>(EqualityComparer.m_propertiesIdComparer);
		foreach (KeyValuePair<int, int> item in m_dc._0024uSC())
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

	public void _0024bNd(int p1)
	{
		GameEventDefault p2 = new GameEventDefault(GameEventIdDefine.StarCrystalCondense, p1);
		m_env._0024HOd(p2);
	}

	protected void _0024TRb()
	{
		ICommonActorCompStarCrystal commonActorCompStarCrystal = m_owner._0024JgC();
		Dictionary<int, int> dictionary = commonActorCompStarCrystal._0024cPC();
		if (dictionary != null && dictionary.Count != 0)
		{
			return;
		}
		foreach (int item in ConfigDataLoader.Instance.GetStarCrystalSlotIdListByCharId(m_actorCompBasic._0024IJC()))
		{
			commonActorCompStarCrystal._0024DPC(item, 0);
			int p = 0;
			m_dc._0024Lod(item, 0, out p);
			m_dc._0024Mod(item, 0, out p);
			m_dc._0024Nod(item, new CharacterStarCrystalCondenseLog(), out p);
		}
		foreach (StarCrystalSlotType item2 in ConfigDataLoader.Instance.GetStarCrystalSlotTypeListByCharId(m_actorCompBasic._0024IJC()))
		{
			int p2 = 0;
			m_dc._0024Ood((int)item2, 0, out p2);
		}
	}

	private void _0024uRb(int p1, int p2, int p3)
	{
		if (_0024QZA != null)
		{
			_0024QZA(p1, p2, p3);
		}
	}
}
