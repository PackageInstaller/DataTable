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

	public void Copy(EnchantmentFiltrateInfo p1)
	{
		foreach (Type key in m_filtrateTypeDic.Keys)
		{
			m_filtrateTypeDic.get_Item(key).Clear();
			if (p1.ContainsType(key))
			{
				p1.GetValue(key).ForEach((int item) =>
				{
					m_filtrateTypeDic.get_Item(key).Add(item);
				});
			}
		}
	}

	public bool ContainsType(Type p1)
	{
		return m_filtrateTypeDic.ContainsKey(p1);
	}

	public bool ContainsValue(Type p1, int p2)
	{
		if (!ContainsType(p1))
		{
			return false;
		}
		return m_filtrateTypeDic.get_Item(p1).Contains(p2);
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

	public List<int> GetValue(Type p1)
	{
		List<int> value = null;
		if (m_filtrateTypeDic.TryGetValue(p1, out value))
		{
			return value;
		}
		return null;
	}

	public void AddValue(Type p1, int p2)
	{
		if (ContainsType(p1) && !m_filtrateTypeDic.get_Item(p1).Contains(p2))
		{
			m_filtrateTypeDic.get_Item(p1).Add(p2);
		}
	}

	public void RemoveValue(Type p1, int p2)
	{
		if (ContainsType(p1) && m_filtrateTypeDic.get_Item(p1).Contains(p2))
		{
			m_filtrateTypeDic.get_Item(p1).Remove(p2);
		}
	}

	public void RemoveValue(Type p1)
	{
		if (ContainsType(p1))
		{
			m_filtrateTypeDic.get_Item(p1).Clear();
		}
	}

	public void ClearValue()
	{
		foreach (Type key in m_filtrateTypeDic.Keys)
		{
			m_filtrateTypeDic.get_Item(key).Clear();
		}
	}

	public virtual bool Filtrate(ConfigDataEnchantmentScrollInfo p1)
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
					flag |= Filtrate(item.Key, item2, p1);
				}
			}
			if (!flag)
			{
				return false;
			}
		}
		return true;
	}

	public virtual bool IsFiltrateTypeSingleChoose(Type p1)
	{
		if (p1 == typeof(OwnStateEnchantmentFiltrateType))
		{
			return true;
		}
		if (p1 == typeof(SuitStateEnchantmentFiltrateType))
		{
			return true;
		}
		return false;
	}

	public static bool IsFiltrateTypeEnumUnlock(Type p1, int p2)
	{
		if (!Enum.IsDefined(p1, p2))
		{
			return false;
		}
		if (p1 == typeof(CareerType) || p1 == typeof(ActorSign))
		{
			return true;
		}
		if (p1 == typeof(Rarity))
		{
			return true;
		}
		if (p1 == typeof(CharacterEquipType))
		{
			return true;
		}
		if (p1 == typeof(TrinketType))
		{
			return true;
		}
		if (p1 == typeof(OwnStateEnchantmentFiltrateType))
		{
			return true;
		}
		if (p1 == typeof(SuitStateEnchantmentFiltrateType))
		{
			return true;
		}
		return false;
	}

	public static bool IsFiltrateTypeUnlock(Type p1)
	{
		if (p1 == typeof(CareerType) || p1 == typeof(ActorSign))
		{
			return true;
		}
		if (p1 == typeof(Rarity))
		{
			return true;
		}
		if (p1 == typeof(CharacterEquipType))
		{
			return true;
		}
		if (p1 == typeof(TrinketType))
		{
			return true;
		}
		if (p1 == typeof(OwnStateEnchantmentFiltrateType))
		{
			return true;
		}
		if (p1 == typeof(SuitStateEnchantmentFiltrateType))
		{
			return true;
		}
		return false;
	}

	public static List<Type> GetKeys()
	{
		return m_keyList;
	}

	protected virtual bool Filtrate(Type p1, int p2, ConfigDataEnchantmentScrollInfo p3)
	{
		if (p1 == typeof(CareerType))
		{
			if (p3.Careers == null || p3.Careers.Count == 0)
			{
				return true;
			}
			foreach (CareerType career in p3.Careers)
			{
				if (career == (CareerType)p2)
				{
					return true;
				}
			}
			return false;
		}
		if (p1 == typeof(Rarity))
		{
			return p3.Rarity == (Rarity)p2;
		}
		if (p1 == typeof(CharacterEquipType))
		{
			return p3.Equip == (CharacterEquipType)p2;
		}
		if (p1 == typeof(TrinketType))
		{
			foreach (TrinketType item in p3.TrinketType)
			{
				if (item == (TrinketType)p2)
				{
					return true;
				}
			}
			return false;
		}
		if (p1 == typeof(OwnStateEnchantmentFiltrateType))
		{
			if (AtlasUtils.IsAtlasItemOpen(p3.ID))
			{
				return p2 == 1;
			}
			return p2 == 2;
		}
		if (p1 == typeof(SuitStateEnchantmentFiltrateType))
		{
			if (ConfigDataLoader.Instance.JewelrySuitInfoGet(p3.ID) != null)
			{
				return p2 == 1;
			}
			return p2 == 2;
		}
		return false;
	}
}
