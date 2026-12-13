using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class EnchantmentFiltrateInfo
{
	private Dictionary<Type, List<int>> m_filtrateTypeDic = new Dictionary<Type, List<int>>();

	private static readonly List<Type> m_keyList = new List<Type>
	{
		typeof(CharacterEquipType),
		typeof(CareerType),
		typeof(Rarity),
		typeof(TrinketType),
		typeof(OwnStateEnchantmentFiltrateType),
		typeof(SuitStateEnchantmentFiltrateType)
	};

	public EnchantmentFiltrateInfo()
	{
		foreach (Type key in m_keyList)
		{
			m_filtrateTypeDic.set_Item(key, new List<int>());
		}
	}

	public void Copy(EnchantmentFiltrateInfo _1)
	{
		foreach (Type key in m_filtrateTypeDic.Keys)
		{
			m_filtrateTypeDic.get_Item(key).Clear();
			if (_1.ContainsType(key))
			{
				_1.GetValue(key).ForEach((int item) =>
				{
					m_filtrateTypeDic.get_Item(key).Add(item);
				});
			}
		}
	}

	public bool ContainsType(Type _1)
	{
		return m_filtrateTypeDic.ContainsKey(_1);
	}

	public bool ContainsValue(Type _1, int _1)
	{
		if (!ContainsType(_1))
		{
			return false;
		}
		return m_filtrateTypeDic.get_Item(_1).Contains(_1);
	}

	public bool HasValue()
	{
		foreach (Type key in m_filtrateTypeDic.Keys)
		{
			if (m_filtrateTypeDic.get_Item(key).Count > 0)
			{
				return true;
			}
		}
		return false;
	}

	public List<int> GetValue(Type _1)
	{
		List<int> value = null;
		if (m_filtrateTypeDic.TryGetValue(_1, out value))
		{
			return value;
		}
		return null;
	}

	public void AddValue(Type _1, int _1)
	{
		if (ContainsType(_1) && !m_filtrateTypeDic.get_Item(_1).Contains(_1))
		{
			m_filtrateTypeDic.get_Item(_1).Add(_1);
		}
	}

	public void RemoveValue(Type _1, int _1)
	{
		if (ContainsType(_1) && m_filtrateTypeDic.get_Item(_1).Contains(_1))
		{
			m_filtrateTypeDic.get_Item(_1).Remove(_1);
		}
	}

	public void RemoveValue(Type _1)
	{
		if (ContainsType(_1))
		{
			m_filtrateTypeDic.get_Item(_1).Clear();
		}
	}

	public void ClearValue()
	{
		foreach (Type key in m_filtrateTypeDic.Keys)
		{
			m_filtrateTypeDic.get_Item(key).Clear();
		}
	}

	public virtual bool Filtrate(ConfigDataEnchantmentScrollInfo _1)
	{
		bool flag = true;
		foreach (KeyValuePair<Type, List<int>> item in m_filtrateTypeDic)
		{
			if (!IsFiltrateTypeUnlock(item.Key) || item.Value.Count <= 0)
			{
				continue;
			}
			flag = false;
			foreach (int item2 in item.Value)
			{
				if (IsFiltrateTypeEnumUnlock(item.Key, item2))
				{
					flag |= Filtrate(item.Key, item2, _1);
				}
			}
			if (!flag)
			{
				return false;
			}
		}
		return true;
	}

	public virtual bool IsFiltrateTypeSingleChoose(Type _1)
	{
		if (_1 == typeof(OwnStateEnchantmentFiltrateType))
		{
			return true;
		}
		if (_1 == typeof(SuitStateEnchantmentFiltrateType))
		{
			return true;
		}
		return false;
	}

	public static bool IsFiltrateTypeEnumUnlock(Type _1, int _1)
	{
		if (!Enum.IsDefined(_1, _1))
		{
			return false;
		}
		if (_1 == typeof(CareerType) || _1 == typeof(ActorSign))
		{
			return true;
		}
		if (_1 == typeof(Rarity))
		{
			return true;
		}
		if (_1 == typeof(CharacterEquipType))
		{
			return true;
		}
		if (_1 == typeof(TrinketType))
		{
			return true;
		}
		if (_1 == typeof(OwnStateEnchantmentFiltrateType))
		{
			return true;
		}
		if (_1 == typeof(SuitStateEnchantmentFiltrateType))
		{
			return true;
		}
		return false;
	}

	public static bool IsFiltrateTypeUnlock(Type _1)
	{
		if (_1 == typeof(CareerType) || _1 == typeof(ActorSign))
		{
			return true;
		}
		if (_1 == typeof(Rarity))
		{
			return true;
		}
		if (_1 == typeof(CharacterEquipType))
		{
			return true;
		}
		if (_1 == typeof(TrinketType))
		{
			return true;
		}
		if (_1 == typeof(OwnStateEnchantmentFiltrateType))
		{
			return true;
		}
		if (_1 == typeof(SuitStateEnchantmentFiltrateType))
		{
			return true;
		}
		return false;
	}

	public static List<Type> GetKeys()
	{
		return m_keyList;
	}

	protected virtual bool Filtrate(Type _1, int _1, ConfigDataEnchantmentScrollInfo _1)
	{
		if (_1 == typeof(CareerType))
		{
			if (_1.Careers == null || _1.Careers.Count == 0)
			{
				return true;
			}
			foreach (CareerType career in _1.Careers)
			{
				if (career == (CareerType)_1)
				{
					return true;
				}
			}
			return false;
		}
		if (_1 == typeof(Rarity))
		{
			return _1.Rarity == (Rarity)_1;
		}
		if (_1 == typeof(CharacterEquipType))
		{
			return _1.Equip == (CharacterEquipType)_1;
		}
		if (_1 == typeof(TrinketType))
		{
			foreach (TrinketType item in _1.TrinketType)
			{
				if (item == (TrinketType)_1)
				{
					return true;
				}
			}
			return false;
		}
		if (_1 == typeof(OwnStateEnchantmentFiltrateType))
		{
			if (AtlasUtils.IsAtlasItemOpen(_1.ID))
			{
				return _1 == 1;
			}
			return _1 == 2;
		}
		if (_1 == typeof(SuitStateEnchantmentFiltrateType))
		{
			if (ConfigDataLoader.Instance.JewelrySuitInfoGet(_1.ID) != null)
			{
				return _1 == 1;
			}
			return _1 == 2;
		}
		return false;
	}
}
