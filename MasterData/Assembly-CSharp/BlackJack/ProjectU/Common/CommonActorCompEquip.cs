using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class CommonActorCompEquip : CommonActorCompBase, ICommonActorCompEquip, ICommonActorComp, ICommonActorEquip, IBufProvider
{
	private ActorCompEquipPropertiesProvider _0024Zj;

	private ICommonActorEquipDataContainer _0024aJ;

	private Action _0024AJ;

	private Action<CharacterEquipType, int> _0024bJ;

	private Action<CharacterEquipType> _0024BJ;

	private ICommonActorCompBasic _0024cJ;

	public CommonActorCompEquip(ICommonActorCompOwner p1, ICommonActorEquipDataContainer p2)
		: base(p1)
	{
		_0024aJ = p2;
	}

	public override bool _0024BoC()
	{
		if (!base._0024BoC())
		{
			return false;
		}
		int p = m_owner._0024UHd()._0024IJC();
		List<CharacterEquipInstanceInfo> p2 = _0024aJ._0024gSC();
		_0024Zj = new ActorCompEquipPropertiesProvider(m_owner, p, p2);
		_0024cJ = m_owner._0024UHd();
		return true;
	}

	public override bool _0024coC()
	{
		if (!base._0024coC())
		{
			return false;
		}
		m_owner._0024tHd()._0024bOC(this);
		m_owner._0024SHd()._0024upC(_0024Zj);
		m_owner._0024CgC()._0024upC(_0024Zj);
		return true;
	}

	public IEnumerable<CharacterEquipInstanceInfo> _0024ooC()
	{
		return _0024aJ._0024gSC();
	}

	public void _0024OoC(CharacterEquipType p1)
	{
		_0024aJ._0024dSC(p1);
		int p2 = _0024aJ._0024DSC(p1);
		_0024Zj._0024tV(p1, p2);
		if (_0024AJ != null)
		{
			_0024AJ();
		}
	}

	public void _0024poC(CharacterEquipType p1, InstanceBagItem p2)
	{
		_0024aJ._0024hSC(p1, p2);
	}

	public void _0024PoC(CharacterEquipType p1)
	{
		_0024aJ._0024HSC(p1);
	}

	public bool _0024qoC(InstanceBagItem p1, out int p2)
	{
		if (p1 == null)
		{
			p2 = 3101;
			return false;
		}
		ConfigDataEnchantmentScrollInfo configDataEnchantmentScrollInfo = ConfigDataLoader.Instance.GetConfigDataEnchantmentScrollInfo(p1.m_itemId);
		if (configDataEnchantmentScrollInfo == null)
		{
			p2 = 3101;
			return false;
		}
		CareerType item = _0024cJ._0024ZgC();
		if (!configDataEnchantmentScrollInfo.Careers.Contains(item))
		{
			p2 = 3222;
			return false;
		}
		p2 = 0;
		return true;
	}

	public void _0024QoC(CharacterEquipType p1, int p2)
	{
		if (_0024bJ != null)
		{
			_0024bJ(p1, p2);
		}
	}

	public void _0024RoC(CharacterEquipType p1)
	{
		if (_0024BJ != null)
		{
			_0024BJ(p1);
		}
	}

	public bool _0024roC(CharacterEquipType p1, InstanceBagItem p2)
	{
		return _0024aJ._0024iSC(p1, p2);
	}

	public int _0024soC()
	{
		int num = 0;
		foreach (ConfigDataCharacterEquipSuitInfo item in _0024Zj._0024TV())
		{
			num += item.BattlePower;
		}
		foreach (CharacterEquipInstanceInfo item2 in _0024aJ._0024gSC())
		{
			if (item2 != null && item2.m_scrollInfo != null)
			{
				ConfigDataEnchantmentScrollInfo configDataEnchantmentScrollInfo = ConfigDataLoader.Instance.GetConfigDataEnchantmentScrollInfo(item2.m_scrollInfo.m_itemId);
				if (configDataEnchantmentScrollInfo != null)
				{
					num += configDataEnchantmentScrollInfo.BattlePower;
				}
			}
		}
		return num;
	}

	public Dictionary<CharacterEquipType, InstanceBagItem> _0024SoC()
	{
		return _0024aJ._0024GSC();
	}

	public InstanceBagItem _0024toC(CharacterEquipType p1)
	{
		return _0024aJ._0024ESC(p1);
	}

	public void _0024ToC(CharacterEquipType p1, InstanceBagItem p2)
	{
		_0024aJ._0024fSC(p1, p2);
	}

	public void _0024uoC(Action p1)
	{
		_0024AJ = (Action)Delegate.Combine(_0024AJ, p1);
	}

	public void _0024UoC(Action<CharacterEquipType, int> p1)
	{
		_0024bJ = (Action<CharacterEquipType, int>)Delegate.Combine(_0024bJ, p1);
	}

	public void _0024voC(Action<CharacterEquipType> p1)
	{
		_0024BJ = (Action<CharacterEquipType>)Delegate.Combine(_0024BJ, p1);
	}

	public BufSrcType _0024joC()
	{
		return BufSrcType.Equip;
	}

	public IEnumerable<int> _0024JoC()
	{
		List<int> list = new List<int>();
		list.AddRange(_0024Zj._0024UV());
		foreach (CharacterEquipInstanceInfo item in _0024aJ._0024gSC())
		{
			if (item.m_scrollInfo != null)
			{
				ConfigDataEnchantmentScrollInfo configDataEnchantmentScrollInfo = ConfigDataLoader.Instance.GetConfigDataEnchantmentScrollInfo(item.m_scrollInfo.m_itemId);
				if (configDataEnchantmentScrollInfo != null)
				{
					list.Add(configDataEnchantmentScrollInfo.ActorBuffId);
				}
			}
		}
		List<int> list2 = _0024fv();
		if (list2.Count > 0)
		{
			list.AddRange(list2);
		}
		return list;
	}

	public int _0024NoC(CharacterEquipType p1)
	{
		return _0024aJ._0024DSC(p1);
	}

	private List<int> _0024fv()
	{
		List<int> list = new List<int>();
		List<int> list2 = new List<int>();
		foreach (KeyValuePair<CharacterEquipType, InstanceBagItem> item in _0024aJ._0024GSC())
		{
			if (item.Value != null)
			{
				list2.Add(item.Value.m_itemId);
			}
		}
		List<int> list3 = new List<int>();
		foreach (KeyValuePair<CharacterEquipType, InstanceBagItem> item2 in _0024aJ._0024GSC())
		{
			InstanceBagItem value = item2.Value;
			if (value == null)
			{
				continue;
			}
			ConfigDataJewelrySuitInfo configDataJewelrySuitInfo = ConfigDataLoader.Instance.JewelrySuitInfoGet(value.m_itemId);
			if (configDataJewelrySuitInfo == null || list3.Contains(configDataJewelrySuitInfo.ID))
			{
				continue;
			}
			bool p = false;
			if (configDataJewelrySuitInfo.CheckSuitActive(list2, out p))
			{
				if (p)
				{
					list.AddRange(configDataJewelrySuitInfo.EffectBuffId2);
				}
				else
				{
					list.AddRange(configDataJewelrySuitInfo.EffectBuffId1);
				}
			}
			list3.Add(configDataJewelrySuitInfo.ID);
		}
		return list;
	}

	public override void _0024koC()
	{
		base._0024koC();
		_0024Zj._0024koC();
	}
}
