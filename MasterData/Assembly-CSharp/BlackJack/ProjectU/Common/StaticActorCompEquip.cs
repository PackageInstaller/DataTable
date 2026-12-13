using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class StaticActorCompEquip : StaticActorCompBase, IStaticActorCompEquip, ICommonActorComp, IStaticActorEquip
{
	private ConfigDataCharacterBaseInfo _0024lzA;

	private ICommonActorCompEquip _0024LzA;

	private ICommonActorCompBasic _0024mzA;

	private IStaticActorEquipDataContainer _0024MzA;

	public StaticActorCompEquip(IStaticActorCompOwner _1, IStaticActorEquipDataContainer _1)
		: base(_1)
	{
		_0024MzA = _1;
	}

	public override bool _0024dnC()
	{
		if (!base._0024dnC())
		{
			return false;
		}
		_0024LzA = m_owner._0024RGd();
		_0024mzA = m_owner._0024SGd();
		return true;
	}

	public override bool _0024DnC()
	{
		if (!base._0024DnC())
		{
			return false;
		}
		_0024lzA = _0024mzA._0024zMC();
		return true;
	}

	public bool _0024BLd(CharacterEquipType _1, out int _1)
	{
		int num = _0024LzA._0024pnC(_1);
		if (_0024lzA.GetEquipEnhanceInfo(_1, num) == null)
		{
			_1 = 3101;
			return false;
		}
		if (_0024GLd(_1))
		{
			_1 = 3500;
			return false;
		}
		if (_0024Brb(_1))
		{
			_1 = 3212;
			return false;
		}
		_1 = 0;
		return true;
	}

	public bool _0024cLd(CharacterEquipType _1, out int _1)
	{
		_0024LzA._0024qnC(_1);
		int num = _0024mzA._0024MIC();
		int num2 = _0024LzA._0024pnC(_1);
		GameEventDefault gameEventDefault = new GameEventDefault(GameEventIdDefine.CharacterEquipEnhance, num, (int)_1, num2);
		m_env._0024FNd(gameEventDefault);
		_1 = 0;
		return true;
	}

	public bool _0024CLd(InstanceBagItem _1, out int _1)
	{
		return _0024LzA._0024RnC(_1, out _1);
	}

	public void _0024dLd(InstanceBagItem _1)
	{
		if (_1 == null)
		{
			_0024Xrb("charId {0} equip enchantment scroll info is null" + _0024mzA._0024MIC());
			return;
		}
		ConfigDataEnchantmentScrollInfo configDataEnchantmentScrollInfo = ConfigDataLoader.Instance.GetConfigDataEnchantmentScrollInfo(_1.m_itemId);
		_0024MzA._0024IRC(configDataEnchantmentScrollInfo.Equip, _1);
		_0024LzA._0024snC(configDataEnchantmentScrollInfo.Equip, _1.m_itemId);
		ConfigDataEnchantmentScrollInfo configDataEnchantmentScrollInfo2 = ConfigDataLoader.Instance.GetConfigDataEnchantmentScrollInfo(_1.m_itemId);
		int num = _0024mzA._0024MIC();
		GameEventDefault gameEventDefault = new GameEventDefault(GameEventIdDefine.CharacterEquipEnchantment, num, (int)configDataEnchantmentScrollInfo2.Equip, _1.m_itemId);
		m_env._0024FNd(gameEventDefault);
	}

	public CharacterEquipInfo _0024DLd(CharacterEquipType _1)
	{
		return _0024MzA._0024and(_1);
	}

	public IEnumerable<CharacterEquipInfo> _0024eLd()
	{
		return _0024MzA._0024bnd();
	}

	public InstanceBagItem _0024ELd(CharacterEquipType _1)
	{
		Dictionary<CharacterEquipType, InstanceBagItem> dictionary = _0024LzA._0024unC();
		if (!dictionary.ContainsKey(_1))
		{
			return null;
		}
		return dictionary.get_Item(_1);
	}

	public Dictionary<CharacterEquipType, InstanceBagItem> _0024fLd()
	{
		return _0024LzA._0024unC();
	}

	public ConfigDataCharacterEquipEnhanceInfo _0024FLd(CharacterEquipType _1)
	{
		int num = _0024mzA._0024MIC();
		int num2 = _0024LzA._0024pnC(_1);
		ConfigDataCharacterEquipEnhanceInfo equipEnhanceInfo = _0024lzA.GetEquipEnhanceInfo(_1, num2);
		if (equipEnhanceInfo == null)
		{
			_0024xrb("charId:{0} 找不到武器:{1} 的强化：{2}信息", num, _1, num2);
		}
		return equipEnhanceInfo;
	}

	public ConfigDataCharacterEquipEnhanceInfo _0024gLd(int _1, CharacterEquipType _1)
	{
		int num = _0024mzA._0024MIC();
		ConfigDataCharacterEquipEnhanceInfo equipEnhanceInfo = _0024lzA.GetEquipEnhanceInfo(_1, _1);
		if (equipEnhanceInfo == null)
		{
			_0024xrb("charId:{0} 找不到武器:{1} 的强化：{2}信息", num, _1, _1);
		}
		return equipEnhanceInfo;
	}

	public bool _0024Brb(CharacterEquipType _1)
	{
		ConfigDataCharacterEquipEnhanceInfo configDataCharacterEquipEnhanceInfo = _0024FLd(_1);
		return m_owner._0024SGd()._0024bFC() < configDataCharacterEquipEnhanceInfo.CharacterLevelLimit;
	}

	public bool _0024GLd(CharacterEquipType _1)
	{
		int num = _0024LzA._0024pnC(_1);
		if (_0024lzA.GetEquipEnhanceInfo(_1, num + 1) == null)
		{
			return true;
		}
		int num2 = _0024hLd(_1);
		return num >= num2;
	}

	public int _0024hLd(CharacterEquipType _1)
	{
		return _0024lzA.EquipType2Infos.get_Item(_1).RarityInfos.Select((ConfigDataCharacterEquipRarityInfo configDataCharacterEquipRarityInfo) => configDataCharacterEquipRarityInfo.MaxSection).Max();
	}

	public int _0024HLd(CharacterEquipType _1, int _1)
	{
		int num = _0024hLd(_1);
		if (_0024lzA.EquipType2Infos.get_Item(_1).GetEquipEnhanceInfo(num).CharacterLevelLimit <= _0024mzA._0024bFC())
		{
			return num;
		}
		List<ConfigDataCharacterEquipRarityInfo> rarityInfos = _0024lzA.EquipType2Infos.get_Item(_1).RarityInfos;
		rarityInfos.Sort((ConfigDataCharacterEquipRarityInfo configDataCharacterEquipRarityInfo, ConfigDataCharacterEquipRarityInfo configDataCharacterEquipRarityInfo2) => configDataCharacterEquipRarityInfo.MaxSection.CompareTo(configDataCharacterEquipRarityInfo2.MaxSection));
		int result = 0;
		foreach (ConfigDataCharacterEquipRarityInfo item in rarityInfos)
		{
			IOrderedEnumerable<int> orderedEnumerable = item.Section2EnhanceInfo.Keys.OrderBy((int result2) => result2);
			Dictionary<int, ConfigDataCharacterEquipEnhanceInfo> section2EnhanceInfo = item.Section2EnhanceInfo;
			foreach (int item2 in orderedEnumerable)
			{
				if (section2EnhanceInfo.get_Item(item2).CharacterLevelLimit >= _1)
				{
					result = item2;
				}
			}
		}
		return result;
	}

	public bool _0024iLd(CharacterEquipType _1, out int _1)
	{
		CharacterEquipInfo characterEquipInfo = _0024MzA._0024and(_1);
		if (characterEquipInfo == null)
		{
			_1 = 3506;
			return false;
		}
		if (characterEquipInfo.ScrollInstanceId == 0L)
		{
			_1 = 3507;
			return false;
		}
		_1 = 0;
		return true;
	}

	public void _0024ILd(CharacterEquipType _1)
	{
		InstanceBagItem instanceBagItem = _0024MzA._0024And(_1);
		_0024MzA._0024jRC(_1);
		_0024LzA._0024tnC(_1);
		int num = _0024mzA._0024MIC();
		GameEventDefault gameEventDefault = new GameEventDefault(GameEventIdDefine.CharacterTakeDownJewelry, num, (int)_1, instanceBagItem?.m_itemId ?? 0);
		m_env._0024FNd(gameEventDefault);
	}

	public bool _0024jLd(int _1, out bool _1)
	{
		_1 = false;
		ConfigDataJewelrySuitInfo configDataJewelrySuitInfo = ConfigDataLoader.Instance.JewelrySuitInfoGet(_1);
		if (configDataJewelrySuitInfo == null)
		{
			return false;
		}
		List<int> list = new List<int>();
		foreach (KeyValuePair<CharacterEquipType, InstanceBagItem> item in _0024LzA._0024unC())
		{
			if (item.Value != null)
			{
				list.Add(item.Value.m_itemId);
			}
		}
		bool _2 = false;
		_1 = configDataJewelrySuitInfo.CheckSuitActive(list, out _2);
		return true;
	}

	public bool _0024JLd(int _1, out bool _1, out ConfigDataJewelrySuitInfo _1, out List<int> _1, out bool _1)
	{
		_1 = false;
		_1 = null;
		_1 = null;
		_1 = false;
		_1 = ConfigDataLoader.Instance.JewelrySuitInfoGet(_1);
		if (_1 == null)
		{
			return false;
		}
		List<int> list = new List<int>();
		foreach (KeyValuePair<CharacterEquipType, InstanceBagItem> item in _0024LzA._0024unC())
		{
			if (item.Value != null)
			{
				list.Add(item.Value.m_itemId);
			}
		}
		_1 = _1.CheckSuitActive(list, out _1);
		_1 = _1.GetJewelryOfSuit(list);
		return true;
	}

	public void _0024kLd(ConfigDataShenlinjindanInfo _1)
	{
		foreach (CharacterEquipType value in Enum.GetValues(typeof(CharacterEquipType)))
		{
			while (_0024DLd(value).Section < _1.EquipEnhanceLevel && !_0024GLd(value))
			{
				if (_0024cLd(value, out var _2))
				{
					_0024Wrb("UseShenlinjindan, EquipEnhance success, equipType={0} level={1}", value, _0024DLd(value).Section);
					continue;
				}
				_0024Xrb("UseShenlinjindan, EquipEnhance failed, equipType={0} errCode={1}", value, _2);
				break;
			}
		}
	}
}
