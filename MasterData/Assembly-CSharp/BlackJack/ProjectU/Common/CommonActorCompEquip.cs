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

	public override bool _0024dnC()
	{
		if (!base._0024dnC())
		{
			return false;
		}
		int num = m_owner._0024SGd()._0024MIC();
		List<CharacterEquipInstanceInfo> list = _0024Zj._0024HRC();
		_0024zj = new ActorCompEquipPropertiesProvider(m_owner, num, list);
		_0024BJ = m_owner._0024SGd();
		return true;
	}

	public override bool _0024DnC()
	{
		if (!base._0024DnC())
		{
			return false;
		}
		m_owner._0024rGd()._0024CNC(this);
		m_owner._0024QGd()._0024VoC(_0024zj);
		m_owner._0024hfC()._0024VoC(_0024zj);
		return true;
	}

	public IEnumerable<CharacterEquipInstanceInfo> _0024PnC()
	{
		return _0024Zj._0024HRC();
	}

	public void _0024qnC(CharacterEquipType _1)
	{
		_0024Zj._0024ERC(_1);
		int num = _0024Zj._0024fRC(_1);
		_0024zj._0024RV(_1, num);
		if (_0024aJ != null)
		{
			_0024aJ();
		}
	}

	public void _0024QnC(CharacterEquipType _1, InstanceBagItem _1)
	{
		_0024Zj._0024IRC(_1, _1);
	}

	public void _0024rnC(CharacterEquipType _1)
	{
		_0024Zj._0024jRC(_1);
	}

	public bool _0024RnC(InstanceBagItem _1, out int _1)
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
		CareerType item = _0024BJ._0024eFC();
		if (!configDataEnchantmentScrollInfo.Careers.Contains(item))
		{
			_1 = 3222;
			return false;
		}
		_1 = 0;
		return true;
	}

	public void _0024snC(CharacterEquipType _1, int _1)
	{
		if (_0024AJ != null)
		{
			_0024AJ(_1, _1);
		}
	}

	public void _0024tnC(CharacterEquipType _1)
	{
		if (_0024bJ != null)
		{
			_0024bJ(_1);
		}
	}

	public bool _0024SnC(CharacterEquipType _1, InstanceBagItem _1)
	{
		return _0024Zj._0024JRC(_1, _1);
	}

	public int _0024TnC()
	{
		int num = 0;
		foreach (ConfigDataCharacterEquipSuitInfo item in _0024zj._0024sV())
		{
			num += item.BattlePower;
		}
		foreach (CharacterEquipInstanceInfo item2 in _0024Zj._0024HRC())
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

	public Dictionary<CharacterEquipType, InstanceBagItem> _0024unC()
	{
		return _0024Zj._0024iRC();
	}

	public InstanceBagItem _0024UnC(CharacterEquipType _1)
	{
		return _0024Zj._0024gRC(_1);
	}

	public void _0024vnC(CharacterEquipType _1, InstanceBagItem _1)
	{
		_0024Zj._0024GRC(_1, _1);
	}

	public void _0024VnC(Action _1)
	{
		_0024aJ = (Action)Delegate.Combine(_0024aJ, _1);
	}

	public void _0024wnC(Action<CharacterEquipType, int> _1)
	{
		_0024AJ = (Action<CharacterEquipType, int>)Delegate.Combine(_0024AJ, _1);
	}

	public void _0024WnC(Action<CharacterEquipType> _1)
	{
		_0024bJ = (Action<CharacterEquipType>)Delegate.Combine(_0024bJ, _1);
	}

	public BufSrcType _0024KnC()
	{
		return BufSrcType.Equip;
	}

	public IEnumerable<int> _0024lnC()
	{
		List<int> list = new List<int>();
		list.AddRange(_0024zj._0024tV());
		foreach (CharacterEquipInstanceInfo item in _0024Zj._0024HRC())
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
		List<int> list2 = _0024Dv();
		if (list2.Count > 0)
		{
			list.AddRange(list2);
		}
		return list;
	}

	public int _0024pnC(CharacterEquipType _1)
	{
		return _0024Zj._0024fRC(_1);
	}

	private List<int> _0024Dv()
	{
		List<int> list = new List<int>();
		List<int> list2 = new List<int>();
		foreach (KeyValuePair<CharacterEquipType, InstanceBagItem> item in _0024Zj._0024iRC())
		{
			if (item.Value != null)
			{
				list2.Add(item.Value.m_itemId);
			}
		}
		List<int> list3 = new List<int>();
		foreach (KeyValuePair<CharacterEquipType, InstanceBagItem> item2 in _0024Zj._0024iRC())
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

	public override void _0024LnC()
	{
		base._0024LnC();
		_0024zj._0024LnC();
	}
}
