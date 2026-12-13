using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class CommonActorCompEquip : CommonActorCompBase, ICommonActorCompEquip, ICommonActorComp, ICommonActorEquip, IBufProvider
{
	private ActorCompEquipPropertiesProvider _0024zj;

	private ICommonActorEquipDataContainer _0024Zj;

	private Action _0024aJ;

	private Action<CharacterEquipType, int> _0024AJ;

	private Action<CharacterEquipType> _0024bJ;

	private ICommonActorCompBasic _0024BJ;

	public CommonActorCompEquip(ICommonActorCompOwner _1, ICommonActorEquipDataContainer _1)
		: base(_1)
	{
		_0024Zj = _1;
	}

	public override bool _0024GIC()
	{
		if (!base._0024GIC())
		{
			return false;
		}
		int num = m_owner._0024Qcd()._0024QeC();
		List<CharacterEquipInstanceInfo> list = _0024Zj._0024KnC();
		_0024zj = new ActorCompEquipPropertiesProvider(m_owner, num, list);
		_0024BJ = m_owner._0024Qcd();
		return true;
	}

	public override bool _0024hIC()
	{
		if (!base._0024hIC())
		{
			return false;
		}
		m_owner._0024pcd()._0024gjC(this);
		m_owner._0024Ocd()._0024zJC(_0024zj);
		m_owner._0024lAC()._0024zJC(_0024zj);
		return true;
	}

	public IEnumerable<CharacterEquipInstanceInfo> _0024tIC()
	{
		return _0024Zj._0024KnC();
	}

	public void _0024TIC(CharacterEquipType _1)
	{
		_0024Zj._0024HnC(_1);
		int num = _0024Zj._0024inC(_1);
		_0024zj._0024sV(_1, num);
		if (_0024aJ != null)
		{
			_0024aJ();
		}
	}

	public void _0024uIC(CharacterEquipType _1, InstanceBagItem _1)
	{
		_0024Zj._0024LnC(_1, _1);
	}

	public void _0024UIC(CharacterEquipType _1)
	{
		_0024Zj._0024mnC(_1);
	}

	public bool _0024vIC(InstanceBagItem _1, out int _1)
	{
		if (_1 == null)
		{
			_1 = 3101;
			return false;
		}
		ConfigDataEnchantmentScrollInfo configDataEnchantmentScrollInfo = ConfigDataLoader.Instance.GetConfigDataEnchantmentScrollInfo(_1.m_itemId);
		if (configDataEnchantmentScrollInfo == null)
		{
			_1 = 3101;
			return false;
		}
		CareerType item = _0024BJ._0024ibC();
		if (!configDataEnchantmentScrollInfo.Careers.Contains(item))
		{
			_1 = 3222;
			return false;
		}
		_1 = 0;
		return true;
	}

	public void _0024VIC(CharacterEquipType _1, int _1)
	{
		if (_0024AJ != null)
		{
			_0024AJ(_1, _1);
		}
	}

	public void _0024WIC(CharacterEquipType _1)
	{
		if (_0024bJ != null)
		{
			_0024bJ(_1);
		}
	}

	public bool _0024wIC(CharacterEquipType _1, InstanceBagItem _1)
	{
		return _0024Zj._0024MnC(_1, _1);
	}

	public int _0024xIC()
	{
		int num = 0;
		foreach (ConfigDataCharacterEquipSuitInfo item in _0024zj._0024SV())
		{
			num += item.BattlePower;
		}
		foreach (CharacterEquipInstanceInfo item2 in _0024Zj._0024KnC())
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

	public Dictionary<CharacterEquipType, InstanceBagItem> _0024XIC()
	{
		return _0024Zj._0024lnC();
	}

	public InstanceBagItem _0024yIC(CharacterEquipType _1)
	{
		return _0024Zj._0024jnC(_1);
	}

	public void _0024YIC(CharacterEquipType _1, InstanceBagItem _1)
	{
		_0024Zj._0024JnC(_1, _1);
	}

	public void _0024zIC(Action _1)
	{
		_0024aJ = (Action)Delegate.Combine(_0024aJ, _1);
	}

	public void _0024ZIC(Action<CharacterEquipType, int> _1)
	{
		_0024AJ = (Action<CharacterEquipType, int>)Delegate.Combine(_0024AJ, _1);
	}

	public void _0024ajC(Action<CharacterEquipType> _1)
	{
		_0024bJ = (Action<CharacterEquipType>)Delegate.Combine(_0024bJ, _1);
	}

	public BufSrcType _0024oIC()
	{
		return BufSrcType.Equip;
	}

	public IEnumerable<int> _0024OIC()
	{
		List<int> list = new List<int>();
		list.AddRange(_0024zj._0024TV());
		foreach (CharacterEquipInstanceInfo item in _0024Zj._0024KnC())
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
		List<int> list2 = _0024ev();
		if (list2.Count > 0)
		{
			list.AddRange(list2);
		}
		return list;
	}

	public int _0024SIC(CharacterEquipType _1)
	{
		return _0024Zj._0024inC(_1);
	}

	private List<int> _0024ev()
	{
		List<int> list = new List<int>();
		List<int> list2 = new List<int>();
		foreach (KeyValuePair<CharacterEquipType, InstanceBagItem> item in _0024Zj._0024lnC())
		{
			if (item.Value != null)
			{
				list2.Add(item.Value.m_itemId);
			}
		}
		List<int> list3 = new List<int>();
		foreach (KeyValuePair<CharacterEquipType, InstanceBagItem> item2 in _0024Zj._0024lnC())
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
			bool  = false;
			if (configDataJewelrySuitInfo.CheckSuitActive(list2, out ))
			{
				if ()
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

	public override void _0024pIC()
	{
		base._0024pIC();
		_0024zj._0024pIC();
	}
}
