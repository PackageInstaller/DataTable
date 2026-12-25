using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class StaticActorCompEquip : StaticActorCompBase, IStaticActorCompEquip, ICommonActorComp, IStaticActorEquip
{
	private ConfigDataCharacterBaseInfo _0024IZA;

	private ICommonActorCompEquip _0024jZA;

	private ICommonActorCompBasic _0024JZA;

	private IStaticActorEquipDataContainer _0024kZA;

	public StaticActorCompEquip(IStaticActorCompOwner p1, IStaticActorEquipDataContainer p2)
		: base(p1)
	{
		_0024kZA = p2;
	}

	public override bool _0024BoC()
	{
		if (!base._0024BoC())
		{
			return false;
		}
		_0024jZA = m_owner._0024THd();
		_0024JZA = m_owner._0024UHd();
		return true;
	}

	public override bool _0024coC()
	{
		if (!base._0024coC())
		{
			return false;
		}
		_0024IZA = _0024JZA._0024XNC();
		return true;
	}

	public bool _0024DMd(CharacterEquipType p1, out int p2)
	{
		int p3 = _0024jZA._0024NoC(p1);
		if (_0024IZA.GetEquipEnhanceInfo(p1, p3) == null)
		{
			p2 = 3101;
			return false;
		}
		if (_0024IMd(p1))
		{
			p2 = 3500;
			return false;
		}
		if (_0024jRb(p1))
		{
			p2 = 3212;
			return false;
		}
		p2 = 0;
		return true;
	}

	public bool _0024eMd(CharacterEquipType p1, out int p2)
	{
		_0024jZA._0024OoC(p1);
		int p3 = _0024JZA._0024IJC();
		int p4 = _0024jZA._0024NoC(p1);
		GameEventDefault p5 = new GameEventDefault(GameEventIdDefine.CharacterEquipEnhance, p3, (int)p1, p4);
		m_env._0024HOd(p5);
		p2 = 0;
		return true;
	}

	public bool _0024EMd(InstanceBagItem p1, out int p2)
	{
		return _0024jZA._0024qoC(p1, out p2);
	}

	public void _0024fMd(InstanceBagItem p1)
	{
		if (p1 == null)
		{
			_0024fsb("charId {0} equip enchantment scroll info is null" + _0024JZA._0024IJC());
			return;
		}
		ConfigDataEnchantmentScrollInfo configDataEnchantmentScrollInfo = ConfigDataLoader.Instance.GetConfigDataEnchantmentScrollInfo(p1.m_itemId);
		_0024kZA._0024hSC(configDataEnchantmentScrollInfo.Equip, p1);
		_0024jZA._0024QoC(configDataEnchantmentScrollInfo.Equip, p1.m_itemId);
		ConfigDataEnchantmentScrollInfo configDataEnchantmentScrollInfo2 = ConfigDataLoader.Instance.GetConfigDataEnchantmentScrollInfo(p1.m_itemId);
		int p2 = _0024JZA._0024IJC();
		GameEventDefault p3 = new GameEventDefault(GameEventIdDefine.CharacterEquipEnchantment, p2, (int)configDataEnchantmentScrollInfo2.Equip, p1.m_itemId);
		m_env._0024HOd(p3);
	}

	public CharacterEquipInfo _0024FMd(CharacterEquipType p1)
	{
		return _0024kZA._0024cod(p1);
	}

	public IEnumerable<CharacterEquipInfo> _0024gMd()
	{
		return _0024kZA._0024dod();
	}

	public InstanceBagItem _0024GMd(CharacterEquipType p1)
	{
		Dictionary<CharacterEquipType, InstanceBagItem> dictionary = _0024jZA._0024SoC();
		if (!dictionary.ContainsKey(p1))
		{
			return null;
		}
		return dictionary.get_Item(p1);
	}

	public Dictionary<CharacterEquipType, InstanceBagItem> _0024hMd()
	{
		return _0024jZA._0024SoC();
	}

	public ConfigDataCharacterEquipEnhanceInfo _0024HMd(CharacterEquipType p1)
	{
		int num = _0024JZA._0024IJC();
		int num2 = _0024jZA._0024NoC(p1);
		ConfigDataCharacterEquipEnhanceInfo equipEnhanceInfo = _0024IZA.GetEquipEnhanceInfo(p1, num2);
		if (equipEnhanceInfo == null)
		{
			_0024Esb("charId:{0} 找不到武器:{1} 的强化：{2}信息", num, p1, num2);
		}
		return equipEnhanceInfo;
	}

	public ConfigDataCharacterEquipEnhanceInfo _0024iMd(int p1, CharacterEquipType p2)
	{
		int num = _0024JZA._0024IJC();
		ConfigDataCharacterEquipEnhanceInfo equipEnhanceInfo = _0024IZA.GetEquipEnhanceInfo(p2, p1);
		if (equipEnhanceInfo == null)
		{
			_0024Esb("charId:{0} 找不到武器:{1} 的强化：{2}信息", num, p2, p1);
		}
		return equipEnhanceInfo;
	}

	public bool _0024jRb(CharacterEquipType p1)
	{
		ConfigDataCharacterEquipEnhanceInfo configDataCharacterEquipEnhanceInfo = _0024HMd(p1);
		return m_owner._0024UHd()._0024WgC() < configDataCharacterEquipEnhanceInfo.CharacterLevelLimit;
	}

	public bool _0024IMd(CharacterEquipType p1)
	{
		int num = _0024jZA._0024NoC(p1);
		if (_0024IZA.GetEquipEnhanceInfo(p1, num + 1) == null)
		{
			return true;
		}
		int num2 = _0024jMd(p1);
		return num >= num2;
	}

	public int _0024jMd(CharacterEquipType p1)
	{
		return _0024IZA.EquipType2Infos.get_Item(p1).RarityInfos.Select((ConfigDataCharacterEquipRarityInfo configDataCharacterEquipRarityInfo) => configDataCharacterEquipRarityInfo.MaxSection).Max();
	}

	public int _0024JMd(CharacterEquipType p1, int p2)
	{
		int num = _0024jMd(p1);
		if (_0024IZA.EquipType2Infos.get_Item(p1).GetEquipEnhanceInfo(num).CharacterLevelLimit <= _0024JZA._0024WgC())
		{
			return num;
		}
		List<ConfigDataCharacterEquipRarityInfo> rarityInfos = _0024IZA.EquipType2Infos.get_Item(p1).RarityInfos;
		rarityInfos.Sort((ConfigDataCharacterEquipRarityInfo configDataCharacterEquipRarityInfo, ConfigDataCharacterEquipRarityInfo configDataCharacterEquipRarityInfo2) => configDataCharacterEquipRarityInfo.MaxSection.CompareTo(configDataCharacterEquipRarityInfo2.MaxSection));
		int result = 0;
		foreach (ConfigDataCharacterEquipRarityInfo item in rarityInfos)
		{
			IOrderedEnumerable<int> orderedEnumerable = item.Section2EnhanceInfo.Keys.OrderBy((int result2) => result2);
			Dictionary<int, ConfigDataCharacterEquipEnhanceInfo> section2EnhanceInfo = item.Section2EnhanceInfo;
			foreach (int item2 in orderedEnumerable)
			{
				if (section2EnhanceInfo.get_Item(item2).CharacterLevelLimit >= p2)
				{
					result = item2;
				}
			}
		}
		return result;
	}

	public bool _0024kMd(CharacterEquipType p1, out int p2)
	{
		CharacterEquipInfo characterEquipInfo = _0024kZA._0024cod(p1);
		if (characterEquipInfo == null)
		{
			p2 = 3506;
			return false;
		}
		if (characterEquipInfo.ScrollInstanceId == 0L)
		{
			p2 = 3507;
			return false;
		}
		p2 = 0;
		return true;
	}

	public void _0024KMd(CharacterEquipType p1)
	{
		InstanceBagItem instanceBagItem = _0024kZA._0024Cod(p1);
		_0024kZA._0024HSC(p1);
		_0024jZA._0024RoC(p1);
		int p2 = _0024JZA._0024IJC();
		GameEventDefault p3 = new GameEventDefault(GameEventIdDefine.CharacterTakeDownJewelry, p2, (int)p1, instanceBagItem?.m_itemId ?? 0);
		m_env._0024HOd(p3);
	}

	public bool _0024lMd(int p1, out bool p2)
	{
		p2 = false;
		ConfigDataJewelrySuitInfo configDataJewelrySuitInfo = ConfigDataLoader.Instance.JewelrySuitInfoGet(p1);
		if (configDataJewelrySuitInfo == null)
		{
			return false;
		}
		List<int> list = new List<int>();
		foreach (KeyValuePair<CharacterEquipType, InstanceBagItem> item in _0024jZA._0024SoC())
		{
			if (item.Value != null)
			{
				list.Add(item.Value.m_itemId);
			}
		}
		bool p3 = false;
		p2 = configDataJewelrySuitInfo.CheckSuitActive(list, out p3);
		return true;
	}

	public bool _0024LMd(int p1, out bool p2, out ConfigDataJewelrySuitInfo p3, out List<int> p4, out bool p5)
	{
		p2 = false;
		p3 = null;
		p4 = null;
		p5 = false;
		p3 = ConfigDataLoader.Instance.JewelrySuitInfoGet(p1);
		if (p3 == null)
		{
			return false;
		}
		List<int> list = new List<int>();
		foreach (KeyValuePair<CharacterEquipType, InstanceBagItem> item in _0024jZA._0024SoC())
		{
			if (item.Value != null)
			{
				list.Add(item.Value.m_itemId);
			}
		}
		p2 = p3.CheckSuitActive(list, out p5);
		p4 = p3.GetJewelryOfSuit(list);
		return true;
	}

	public void _0024mMd(ConfigDataShenlinjindanInfo p1)
	{
		foreach (CharacterEquipType value in Enum.GetValues(typeof(CharacterEquipType)))
		{
			while (_0024FMd(value).Section < p1.EquipEnhanceLevel && !_0024IMd(value))
			{
				if (_0024eMd(value, out var p2))
				{
					_0024esb("UseShenlinjindan, EquipEnhance success, equipType={0} level={1}", value, _0024FMd(value).Section);
					continue;
				}
				_0024fsb("UseShenlinjindan, EquipEnhance failed, equipType={0} errCode={1}", value, p2);
				break;
			}
		}
	}
}
