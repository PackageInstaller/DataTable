using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class StaticActorCompEquip : StaticActorCompBase, IStaticActorCompEquip, ICommonActorComp, IStaticActorEquip
{
	private ConfigDataCharacterBaseInfo _0024uxA;

	private ICommonActorCompEquip _0024UxA;

	private ICommonActorCompBasic _0024vxA;

	private IStaticActorEquipDataContainer _0024VxA;

	public StaticActorCompEquip(IStaticActorCompOwner _1, IStaticActorEquipDataContainer _1)
		: base(_1)
	{
		_0024VxA = _1;
	}

	public override bool _0024GIC()
	{
		if (!base._0024GIC())
		{
			return false;
		}
		_0024UxA = m_owner._0024Pcd();
		_0024vxA = m_owner._0024Qcd();
		return true;
	}

	public override bool _0024hIC()
	{
		if (!base._0024hIC())
		{
			return false;
		}
		_0024uxA = _0024vxA._0024CIC();
		return true;
	}

	public bool _0024zGd(CharacterEquipType _1, out int _1)
	{
		int num = _0024UxA._0024SIC(_1);
		if (_0024uxA.GetEquipEnhanceInfo(_1, num) == null)
		{
			_1 = 3101;
			return false;
		}
		if (_0024ehd(_1))
		{
			_1 = 3500;
			return false;
		}
		if (_0024yQb(_1))
		{
			_1 = 3212;
			return false;
		}
		_1 = 0;
		return true;
	}

	public bool _0024ZGd(CharacterEquipType _1, out int _1)
	{
		_0024UxA._0024TIC(_1);
		int num = _0024vxA._0024QeC();
		int num2 = _0024UxA._0024SIC(_1);
		GameEventDefault gameEventDefault = new GameEventDefault(GameEventIdDefine.CharacterEquipEnhance, num, (int)_1, num2);
		m_env._0024Cjd(gameEventDefault);
		_1 = 0;
		return true;
	}

	public bool _0024ahd(InstanceBagItem _1, out int _1)
	{
		return _0024UxA._0024vIC(_1, out _1);
	}

	public void _0024Ahd(InstanceBagItem _1)
	{
		if (_1 == null)
		{
			_0024Urb("charId {0} equip enchantment scroll info is null" + _0024vxA._0024QeC());
			return;
		}
		ConfigDataEnchantmentScrollInfo configDataEnchantmentScrollInfo = ConfigDataLoader.Instance.GetConfigDataEnchantmentScrollInfo(_1.m_itemId);
		_0024VxA._0024LnC(configDataEnchantmentScrollInfo.Equip, _1);
		_0024UxA._0024VIC(configDataEnchantmentScrollInfo.Equip, _1.m_itemId);
		ConfigDataEnchantmentScrollInfo configDataEnchantmentScrollInfo2 = ConfigDataLoader.Instance.GetConfigDataEnchantmentScrollInfo(_1.m_itemId);
		int num = _0024vxA._0024QeC();
		GameEventDefault gameEventDefault = new GameEventDefault(GameEventIdDefine.CharacterEquipEnchantment, num, (int)configDataEnchantmentScrollInfo2.Equip, _1.m_itemId);
		m_env._0024Cjd(gameEventDefault);
	}

	public CharacterEquipInfo _0024bhd(CharacterEquipType _1)
	{
		return _0024VxA._0024xid(_1);
	}

	public IEnumerable<CharacterEquipInfo> _0024Bhd()
	{
		return _0024VxA._0024yid();
	}

	public InstanceBagItem _0024chd(CharacterEquipType _1)
	{
		Dictionary<CharacterEquipType, InstanceBagItem> dictionary = _0024UxA._0024XIC();
		if (!dictionary.ContainsKey(_1))
		{
			return null;
		}
		return dictionary.get_Item(_1);
	}

	public Dictionary<CharacterEquipType, InstanceBagItem> _0024Chd()
	{
		return _0024UxA._0024XIC();
	}

	public ConfigDataCharacterEquipEnhanceInfo _0024dhd(CharacterEquipType _1)
	{
		int num = _0024vxA._0024QeC();
		int num2 = _0024UxA._0024SIC(_1);
		ConfigDataCharacterEquipEnhanceInfo equipEnhanceInfo = _0024uxA.GetEquipEnhanceInfo(_1, num2);
		if (equipEnhanceInfo == null)
		{
			_0024urb("charId:{0} 找不到武器:{1} 的强化：{2}信息", num, _1, num2);
		}
		return equipEnhanceInfo;
	}

	public ConfigDataCharacterEquipEnhanceInfo _0024Dhd(int _1, CharacterEquipType _1)
	{
		int num = _0024vxA._0024QeC();
		ConfigDataCharacterEquipEnhanceInfo equipEnhanceInfo = _0024uxA.GetEquipEnhanceInfo(_1, _1);
		if (equipEnhanceInfo == null)
		{
			_0024urb("charId:{0} 找不到武器:{1} 的强化：{2}信息", num, _1, _1);
		}
		return equipEnhanceInfo;
	}

	public bool _0024yQb(CharacterEquipType _1)
	{
		ConfigDataCharacterEquipEnhanceInfo configDataCharacterEquipEnhanceInfo = _0024dhd(_1);
		return m_owner._0024Qcd()._0024fbC() < configDataCharacterEquipEnhanceInfo.CharacterLevelLimit;
	}

	public bool _0024ehd(CharacterEquipType _1)
	{
		int num = _0024UxA._0024SIC(_1);
		if (_0024uxA.GetEquipEnhanceInfo(_1, num + 1) == null)
		{
			return true;
		}
		int num2 = _0024Ehd(_1);
		return num >= num2;
	}

	public int _0024Ehd(CharacterEquipType _1)
	{
		return _0024uxA.EquipType2Infos.get_Item(_1).RarityInfos.Select((ConfigDataCharacterEquipRarityInfo configDataCharacterEquipRarityInfo) => configDataCharacterEquipRarityInfo.MaxSection).Max();
	}

	public int _0024fhd(CharacterEquipType _1, int _1)
	{
		int num = _0024Ehd(_1);
		if (_0024uxA.EquipType2Infos.get_Item(_1).GetEquipEnhanceInfo(num).CharacterLevelLimit <= _0024vxA._0024fbC())
		{
			return num;
		}
		List<ConfigDataCharacterEquipRarityInfo> rarityInfos = _0024uxA.EquipType2Infos.get_Item(_1).RarityInfos;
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

	public bool _0024Fhd(CharacterEquipType _1, out int _1)
	{
		CharacterEquipInfo characterEquipInfo = _0024VxA._0024xid(_1);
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

	public void _0024ghd(CharacterEquipType _1)
	{
		InstanceBagItem instanceBagItem = _0024VxA._0024Xid(_1);
		_0024VxA._0024mnC(_1);
		_0024UxA._0024WIC(_1);
		int num = _0024vxA._0024QeC();
		GameEventDefault gameEventDefault = new GameEventDefault(GameEventIdDefine.CharacterTakeDownJewelry, num, (int)_1, instanceBagItem?.m_itemId ?? 0);
		m_env._0024Cjd(gameEventDefault);
	}

	public bool _0024Ghd(int _1, out bool _1)
	{
		_1 = false;
		ConfigDataJewelrySuitInfo configDataJewelrySuitInfo = ConfigDataLoader.Instance.JewelrySuitInfoGet(_1);
		if (configDataJewelrySuitInfo == null)
		{
			return false;
		}
		List<int> list = new List<int>();
		foreach (KeyValuePair<CharacterEquipType, InstanceBagItem> item in _0024UxA._0024XIC())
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

	public bool _0024hhd(int _1, out bool _1, out ConfigDataJewelrySuitInfo _1, out List<int> _1, out bool _1)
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
		foreach (KeyValuePair<CharacterEquipType, InstanceBagItem> item in _0024UxA._0024XIC())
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

	public void _0024Hhd(ConfigDataShenlinjindanInfo _1)
	{
		foreach (CharacterEquipType value in Enum.GetValues(typeof(CharacterEquipType)))
		{
			while (_0024bhd(value).Section < _1.EquipEnhanceLevel && !_0024ehd(value))
			{
				if (_0024ZGd(value, out var _2))
				{
					_0024Trb("UseShenlinjindan, EquipEnhance success, equipType={0} level={1}", value, _0024bhd(value).Section);
					continue;
				}
				_0024Urb("UseShenlinjindan, EquipEnhance failed, equipType={0} errCode={1}", value, _2);
				break;
			}
		}
	}
}
