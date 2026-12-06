using System;
using System.Collections.Generic;
using UnityEngine;

public class StringConcatCache
{
	private static Dictionary<SpecialArmy, string> _specialArmyImgNameCache = new Dictionary<SpecialArmy, string>();

	private static Dictionary<ArmySoldier, string> _armySoldierImgNameCache = new Dictionary<ArmySoldier, string>();

	private static Dictionary<ArmySpecify, string> _armySpecifyImgNameCache = new Dictionary<ArmySpecify, string>();

	private static Dictionary<int, string> _eliteImgNameCache = new Dictionary<int, string>();

	private static Dictionary<int, string> _bitEliteImgNameCache = new Dictionary<int, string>();

	private static Dictionary<int, string> _groupEliteImgNameCache = new Dictionary<int, string>();

	private static Dictionary<int, Dictionary<int, string>> _cardSkinCache = new Dictionary<int, Dictionary<int, string>>();

	public static string GetSpecialArmyImgName(SpecialArmy specialArmy)
	{
		if (_specialArmyImgNameCache.Count == 0)
		{
			foreach (SpecialArmy value in Enum.GetValues(typeof(SpecialArmy)))
			{
				_specialArmyImgNameCache.Add(value, "special_army_type_" + (int)value);
			}
		}
		return _specialArmyImgNameCache.get_Item(specialArmy);
	}

	public static string GetArmySoldierImgName(ArmySoldier armySoldier)
	{
		if (_armySoldierImgNameCache.Count == 0)
		{
			foreach (ArmySoldier value in Enum.GetValues(typeof(ArmySoldier)))
			{
				_armySoldierImgNameCache.Add(value, "soldier_type_" + (int)value);
			}
		}
		return _armySoldierImgNameCache.get_Item(armySoldier);
	}

	public static string GetBattleArmySpecifyImgName(ArmySpecify armySoldier)
	{
		if (_armySpecifyImgNameCache.Count == 0)
		{
			foreach (ArmySpecify value in Enum.GetValues(typeof(ArmySpecify)))
			{
				_armySpecifyImgNameCache.Add(value, "battle_specify_type_" + (int)value);
			}
		}
		return _armySpecifyImgNameCache.get_Item(armySoldier);
	}

	public static string GetEliteImgName(int elite)
	{
		if (_eliteImgNameCache.Count == 0)
		{
			for (int i = 0; i <= 3; i++)
			{
				_eliteImgNameCache.Add(i, "bd-js-qh" + i);
			}
		}
		try
		{
			return _eliteImgNameCache.get_Item(elite);
		}
		catch
		{
			Debug.LogError("error elite ? " + elite);
			return _eliteImgNameCache.get_Item(0);
		}
	}

	public static string GetBigEliteImgName(int elite)
	{
		if (_bitEliteImgNameCache.Count == 0)
		{
			for (int i = 0; i <= 3; i++)
			{
				_bitEliteImgNameCache.Add(i, "ui-rwzl-qh" + i);
			}
		}
		try
		{
			return _bitEliteImgNameCache.get_Item(elite);
		}
		catch
		{
			Debug.LogError("error elite ? " + elite);
			return _bitEliteImgNameCache.get_Item(0);
		}
	}

	public static string GetGroupEliteImgName(int elite)
	{
		if (_groupEliteImgNameCache.Count == 0)
		{
			for (int i = 0; i <= 3; i++)
			{
				_groupEliteImgNameCache.Add(i, "ui-zy-cj-sx-icon-" + i);
			}
		}
		try
		{
			return _groupEliteImgNameCache.get_Item(elite);
		}
		catch
		{
			Debug.LogError("error elite ? " + elite);
			return _groupEliteImgNameCache.get_Item(0);
		}
	}

	public static string GetCardSkinPath(int cardId, int skinId)
	{
		if (!_cardSkinCache.ContainsKey(cardId))
		{
			Dictionary<int, string> dictionary = new Dictionary<int, string>();
			string text = RawImageLoader.Card + "/" + cardId + "/rwzjm-lh-" + cardId + "_" + skinId + ".png";
			dictionary.Add(skinId, text);
			_cardSkinCache.Add(cardId, dictionary);
			return text;
		}
		Dictionary<int, string> dictionary2 = _cardSkinCache.get_Item(cardId);
		if (!dictionary2.ContainsKey(skinId))
		{
			string text2 = RawImageLoader.Card + "/" + cardId + "/rwzjm-lh-" + cardId + "_" + skinId + ".png";
			dictionary2.Add(skinId, text2);
			return text2;
		}
		return dictionary2.get_Item(skinId);
	}
}
