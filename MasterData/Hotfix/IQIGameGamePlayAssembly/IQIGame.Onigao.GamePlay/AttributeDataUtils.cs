using System.Collections.Generic;
using CfgTable;
using IQIGame.Onigao.Framework;

namespace IQIGame.Onigao.GamePlay;

public static class AttributeDataUtils
{
	public static float GetEquipChangeAttributeByUpStar(ItemEquipmentData equipItem, int attrCid, int upStarLv)
	{
		if (!TryGetEquipAttribute(equipItem, attrCid, out var attrValue))
		{
			return 0f;
		}
		int level = equipItem.level;
		CfgEquipStar cfg = TableCenter.equipStar.GetCfg(equipItem.cid, upStarLv);
		int indexCfgStarAttrTypes = GetIndexCfgStarAttrTypes(cfg, attrCid);
		float num = ((indexCfgStarAttrTypes < cfg.DeltaAttrValues.Count) ? cfg.DeltaAttrValues.get_Item(indexCfgStarAttrTypes) : 0f);
		return (float)cfg.AttValues.get_Item(indexCfgStarAttrTypes) + (float)level * num - attrValue;
	}

	public static bool TryGetEquipAttribute(ItemEquipmentData equipItem, int attrCid, out float attrValue)
	{
		CfgEquipStar cfgStar = equipItem.cfgStar;
		int indexCfgStarAttrTypes = GetIndexCfgStarAttrTypes(cfgStar, attrCid);
		if (indexCfgStarAttrTypes == -1)
		{
			attrValue = 0f;
			return false;
		}
		float num = ((indexCfgStarAttrTypes < cfgStar.DeltaAttrValues.Count) ? cfgStar.DeltaAttrValues.get_Item(indexCfgStarAttrTypes) : 0f);
		attrValue = (float)cfgStar.AttValues.get_Item(indexCfgStarAttrTypes) + (float)equipItem.level * num;
		return true;
	}

	private static int GetIndexCfgStarAttrTypes(CfgEquipStar cfgEquipStar, int attrCid)
	{
		int result = -1;
		int i = 0;
		for (int count = cfgEquipStar.AttTypes.Count; i < count; i++)
		{
			if (cfgEquipStar.AttTypes.get_Item(i) == attrCid)
			{
				result = i;
				break;
			}
		}
		return result;
	}

	public static float GetEquipChangeAttributeByCompare(ItemEquipmentData equipItem, int attrCid, ItemEquipmentData oldEquipItem)
	{
		if (equipItem == null || oldEquipItem == null || equipItem == oldEquipItem)
		{
			return 0f;
		}
		if (!TryGetEquipAttribute(equipItem, attrCid, out var attrValue))
		{
			return 0f;
		}
		if (!TryGetEquipAttribute(oldEquipItem, attrCid, out var attrValue2))
		{
			return 0f;
		}
		return attrValue - attrValue2;
	}

	public static IReadOnlyDictionary<int, float> GetEquipAllAttributeDic(ItemEquipmentData equipItem, List<int> ownEquipSkins)
	{
		Dictionary<int, float> dictionary = new Dictionary<int, float>(8);
		CfgEquipStar cfgStar = equipItem.cfgStar;
		int count = cfgStar.AttTypes.Count;
		for (int i = 0; i < count; i++)
		{
			int key = cfgStar.AttTypes.get_Item(i);
			float num = ((i < cfgStar.DeltaAttrValues.Count) ? cfgStar.DeltaAttrValues.get_Item(i) : 0f);
			dictionary.TryGetValue(key, out var value);
			dictionary.set_Item(key, value + (float)cfgStar.AttValues.get_Item(i) + num * (float)equipItem.level);
		}
		CalcEquipOwnSkinAttributes(equipItem, ownEquipSkins, dictionary);
		return dictionary;
	}

	private static void CalcEquipOwnSkinAttributes(ItemEquipmentData equipItem, List<int> ownEquipSkins, Dictionary<int, float> dic)
	{
		if (ownEquipSkins == null || ownEquipSkins.Count == 0)
		{
			return;
		}
		int cid = equipItem.cid;
		int num = TableCenter.equipSkin.CountList(cid);
		for (int i = 0; i < num; i++)
		{
			CfgEquipSkin cfg = TableCenter.equipSkin.GetCfg(cid, i);
			if (cfg == null)
			{
				LogGame.LogError($"装备皮肤不存在! 装备Cid = {cid} , SkinIndex = {i}");
			}
			else if (ownEquipSkins.Contains(cfg.Id))
			{
				CalcEquipSkinAttribute(cfg, dic);
			}
		}
	}

	private static void CalcEquipSkinAttribute(CfgEquipSkin cfgEquipSkin, Dictionary<int, float> dic)
	{
		int i = 0;
		for (int count = cfgEquipSkin.AttTypes.Count; i < count; i++)
		{
			int key = cfgEquipSkin.AttTypes.get_Item(i);
			dic.TryGetValue(key, out var value);
			dic.set_Item(key, value + (float)cfgEquipSkin.AttValues.get_Item(i));
		}
	}

	public static float GetEquipStarAttributeGrowth(ItemEquipmentData equipItem, int attrCid)
	{
		CfgEquipStar cfgStar = equipItem.cfgStar;
		int indexCfgStarAttrTypes = GetIndexCfgStarAttrTypes(cfgStar, attrCid);
		if (indexCfgStarAttrTypes >= cfgStar.DeltaAttrValues.Count)
		{
			return 0f;
		}
		return cfgStar.DeltaAttrValues.get_Item(indexCfgStarAttrTypes);
	}

	public static float GetEquipStarAttributeGrowth(int equipCid, int starLv, int attrCid)
	{
		CfgEquipStar cfg = TableCenter.equipStar.GetCfg(equipCid, starLv);
		int indexCfgStarAttrTypes = GetIndexCfgStarAttrTypes(cfg, attrCid);
		if (indexCfgStarAttrTypes >= cfg.DeltaAttrValues.Count)
		{
			return 0f;
		}
		return cfg.DeltaAttrValues.get_Item(indexCfgStarAttrTypes);
	}

	public static int GetGrowTypeByAttrType(int attributeType)
	{
		return ((EAttributeType)attributeType) switch
		{
			EAttributeType.Atk => 25, 
			EAttributeType.Def => 26, 
			EAttributeType.MaxHp => 24, 
			_ => 0, 
		};
	}
}
