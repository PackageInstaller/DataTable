using System;
using System.Collections.Generic;

public class CardBonusManager
{
	private static CardBonusManager _inst;

	private Dictionary<int, Dictionary<AttributeType, int>> _bonusDicForEliteUp = new Dictionary<int, Dictionary<AttributeType, int>>();

	private Dictionary<int, Dictionary<AttributeType, int>> _bonusDicForFit = new Dictionary<int, Dictionary<AttributeType, int>>();

	private Dictionary<int, Dictionary<AttributeType, float>> _kitAtteibuteDicForId = new Dictionary<int, Dictionary<AttributeType, float>>();

	private Dictionary<int, Dictionary<AttributeType, float>> _kitDicAttribute = new Dictionary<int, Dictionary<AttributeType, float>>();

	public static CardBonusManager Inst => _inst ?? (_inst = new CardBonusManager());

	public Dictionary<int, Dictionary<AttributeType, int>> BonusDicForPotential { get; protected set; } = new Dictionary<int, Dictionary<AttributeType, int>>();

	public void CheckCardBonusValueDic(int cardId)
	{
		if (!_bonusDicForEliteUp.ContainsKey(cardId))
		{
			_bonusDicForEliteUp.Add(cardId, new Dictionary<AttributeType, int>());
			_bonusDicForFit.Add(cardId, new Dictionary<AttributeType, int>());
			BonusDicForPotential.Add(cardId, new Dictionary<AttributeType, int>());
		}
		if (!_kitDicAttribute.ContainsKey(cardId))
		{
			_kitDicAttribute.Add(cardId, new Dictionary<AttributeType, float>());
		}
	}

	public void GetKitAttribute()
	{
		IReadOnlyDictionary<int, IReadOnlyDictionary<string, string>> dicKitConfig = LogicCache.DicKitConfig;
		foreach (KeyValuePair<int, IReadOnlyDictionary<string, string>> item in dicKitConfig)
		{
			IReadOnlyDictionary<string, string> value = item.Value;
			int key = int.Parse(value.get_Item("id"));
			string text = value.get_Item("attribute_param");
			if (_kitAtteibuteDicForId.ContainsKey(key))
			{
				continue;
			}
			_kitAtteibuteDicForId.Add(key, new Dictionary<AttributeType, float>());
			if (!string.IsNullOrEmpty(text))
			{
				string[] array = text.Split(';');
				for (int i = 0; i < array.Length; i++)
				{
					string[] array2 = array[i].Split(',');
					AttributeType key2 = (AttributeType)int.Parse(array2[0]);
					float value2 = float.Parse(array2[1]);
					_kitAtteibuteDicForId.get_Item(key).Add(key2, value2);
				}
			}
		}
	}

	public bool IsCardHadBonus(int cardId)
	{
		if (_bonusDicForEliteUp.get_Item(cardId).Count > 0)
		{
			return true;
		}
		if (_bonusDicForFit.get_Item(cardId).Count > 0)
		{
			return true;
		}
		if (BonusDicForPotential.get_Item(cardId).Count > 0)
		{
			return true;
		}
		if (_kitDicAttribute.get_Item(cardId).Count > 0)
		{
			return true;
		}
		return false;
	}

	public int ConvertAttributeType(CardEliteStaticInfo eliteStaticInfo, AttributeType type)
	{
		return type switch
		{
			AttributeType.Hp => eliteStaticInfo.BaseHp, 
			AttributeType.Armor => eliteStaticInfo.BaseArmor, 
			AttributeType.MotorValue => eliteStaticInfo.BaseMotorValue, 
			AttributeType.Causal => eliteStaticInfo.BaseCausalAmend, 
			AttributeType.Destroy => eliteStaticInfo.BaseDestroy, 
			AttributeType.SecondDestroy => eliteStaticInfo.SecondBaseDestroy, 
			AttributeType.WeaponForce => eliteStaticInfo.BaseWeaponForce, 
			AttributeType.SecondWeaponForce => eliteStaticInfo.SecondBaseWeaponForce, 
			AttributeType.Defense => eliteStaticInfo.BaseDefense, 
			AttributeType.FireCtrl => eliteStaticInfo.BaseFireCtrl, 
			AttributeType.SecondFireCtrl => eliteStaticInfo.SecondBaseFireCtrl, 
			_ => 0, 
		};
	}

	public int GetAttributeBounsInfo(int cardId, CardEliteStaticInfo eliteStaticInfo, AttributeType type, int extraAddPercent = 0)
	{
		int attributeNumFromDic = GetAttributeNumFromDic(cardId, type, _bonusDicForEliteUp);
		double num = (double)(GetAttributeNumFromDic(cardId, type, BonusDicForPotential) + extraAddPercent) * 0.01;
		int num2 = ConvertAttributeType(eliteStaticInfo, type);
		return attributeNumFromDic + (int)Math.Round(num * (double)num2);
	}

	public int GetFitBonusPrecentage(int cardId, AttributeType type)
	{
		return GetAttributeNumFromDic(cardId, type, _bonusDicForFit);
	}

	public float GetKitPrecentage(int cardId, AttributeType type)
	{
		return GetAttributeNumFromDic(cardId, type, _kitDicAttribute);
	}

	public void SetCardKitBonus(int cardId, Dictionary<string, int> kitPos)
	{
		ClearAddKitAttribute(cardId, _kitDicAttribute);
		if (kitPos.Count == 0)
		{
			return;
		}
		foreach (KeyValuePair<string, int> kitPo in kitPos)
		{
			Dictionary<AttributeType, float> dictionary = _kitAtteibuteDicForId.get_Item(kitPo.Value);
			if (dictionary.Count == 0)
			{
				continue;
			}
			foreach (KeyValuePair<AttributeType, float> item in dictionary)
			{
				AddKitAttributeToDic(cardId, item.Key, item.Value, _kitDicAttribute);
			}
		}
	}

	public void SetEliteUpBonus(int cardId, int eliteLv)
	{
		ClearAddAttribute(cardId, _bonusDicForEliteUp);
		for (int i = 1; i <= eliteLv; i++)
		{
			IReadOnlyDictionary<string, string> readOnlyDictionary = LogicCache.DicCardEliteConfig.get_Item(cardId).get_Item(i);
			if (!(readOnlyDictionary.get_Item("extra_attribute") == string.Empty))
			{
				string[] array = readOnlyDictionary.get_Item("extra_attribute").Split(';');
				for (int j = 0; j < array.Length; j++)
				{
					string[] array2 = array[j].Split(',');
					AttributeType attr = (AttributeType)int.Parse(array2[0]);
					int bonus = int.Parse(array2[1]);
					AddAttributeToDic(cardId, attr, bonus, _bonusDicForEliteUp);
				}
			}
		}
	}

	public void SetFitBonus(int cardId, FitInfo fitInfo, ArmySoldier ArmySoldier)
	{
		ClearAddAttribute(cardId, _bonusDicForFit);
		string key = ArmySoldier.ToString().ToLower();
		Dictionary<AttributeType, int> dictionary = new Dictionary<AttributeType, int>();
		if (!LogicCache.DicCardFitLevelConfig.get_Item(1).ContainsKey(key))
		{
			return;
		}
		for (int i = 1; i <= fitInfo.Level; i++)
		{
			string empty = string.Empty;
			empty = LogicCache.DicCardFitLevelConfig.get_Item(i).get_Item(key);
			if (empty == string.Empty)
			{
				break;
			}
			string[] array = empty.Split(';');
			AttributeType key2 = (AttributeType)int.Parse(array[0]);
			if (_bonusDicForFit.get_Item(cardId).ContainsKey(key2))
			{
				_bonusDicForFit.get_Item(cardId).get_Item(key2) += int.Parse(array[1]);
			}
			else
			{
				_bonusDicForFit.get_Item(cardId).Add(key2, int.Parse(array[1]));
			}
		}
	}

	public string GetSyncValueBonusDesc(int cardId, float syncValue)
	{
		if (!LogicCache.DicCardSyncConfig.ContainsKey(cardId.ToString()))
		{
			return string.Empty;
		}
		List<IReadOnlyDictionary<string, string>> list = LogicCache.DicCardSyncConfig.get_Item(cardId.ToString());
		for (int num = list.Count - 1; num >= 0; num--)
		{
			IReadOnlyDictionary<string, string> readOnlyDictionary = list.get_Item(num);
			if (!(syncValue < float.Parse(readOnlyDictionary.get_Item("syncValue"))))
			{
				return readOnlyDictionary.get_Item("attribute_desc");
			}
		}
		return string.Empty;
	}

	public void SetPotenBonus(int cardId, int potenLevel)
	{
		ClearAddAttribute(cardId, BonusDicForPotential);
		string key = cardId.ToString();
		if (!LogicCache.DicCardPotenConfig.ContainsKey(key))
		{
			return;
		}
		List<IReadOnlyDictionary<string, string>> list = LogicCache.DicCardPotenConfig.get_Item(key);
		for (int i = 0; i < list.Count; i++)
		{
			IReadOnlyDictionary<string, string> readOnlyDictionary = list.get_Item(i);
			int num = int.Parse(readOnlyDictionary.get_Item("id"));
			if (num <= potenLevel && !string.IsNullOrEmpty(readOnlyDictionary.get_Item("attributeBonusType")))
			{
				string[] array = readOnlyDictionary.get_Item("attributeBonusType").Split(';');
				for (int j = 0; j < array.Length; j++)
				{
					string[] array2 = array[j].Split(',');
					AttributeType attr = (AttributeType)int.Parse(array2[0]);
					int bonus = int.Parse(array2[1]);
					AddAttributeToDic(cardId, attr, bonus, BonusDicForPotential);
				}
			}
		}
	}

	private void AddAttributeToDic(int cardId, AttributeType attr, int bonus, Dictionary<int, Dictionary<AttributeType, int>> dic)
	{
		if (dic.get_Item(cardId).ContainsKey(attr))
		{
			dic.get_Item(cardId).get_Item(attr) += bonus;
		}
		else
		{
			dic.get_Item(cardId).Add(attr, bonus);
		}
	}

	private void AddKitAttributeToDic(int cardId, AttributeType attr, float bonus, Dictionary<int, Dictionary<AttributeType, float>> dic)
	{
		if (dic.get_Item(cardId).ContainsKey(attr))
		{
			dic.get_Item(cardId).get_Item(attr) += bonus;
		}
		else
		{
			dic.get_Item(cardId).Add(attr, bonus);
		}
	}

	private void ClearAddAttribute(int cardId, Dictionary<int, Dictionary<AttributeType, int>> dic)
	{
		Dictionary<AttributeType, int> dictionary = dic.get_Item(cardId);
		if (dictionary.Count != 0)
		{
			dictionary.Clear();
		}
	}

	private void ClearAddKitAttribute(int cardId, Dictionary<int, Dictionary<AttributeType, float>> dic)
	{
		Dictionary<AttributeType, float> dictionary = dic.get_Item(cardId);
		if (dictionary.Count != 0)
		{
			dictionary.Clear();
		}
	}

	private int GetAttributeNumFromDic(int cardId, AttributeType type, Dictionary<int, Dictionary<AttributeType, int>> dic)
	{
		if (dic.get_Item(cardId).ContainsKey(type))
		{
			return dic.get_Item(cardId).get_Item(type);
		}
		return 0;
	}

	private float GetAttributeNumFromDic(int cardId, AttributeType type, Dictionary<int, Dictionary<AttributeType, float>> dic)
	{
		if (dic.get_Item(cardId).ContainsKey(type))
		{
			return dic.get_Item(cardId).get_Item(type);
		}
		return 0f;
	}
}
