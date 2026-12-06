using System.Collections.Generic;
using UnityEngine;

public class KitData
{
	public int KitId;

	public string Name;

	public int KitStars;

	public List<CellData> BlockCells;

	public Vector2Int RectSize;

	public string KitDesc;

	public bool IsFitAll;

	public ArmyType FitArmyType;

	public ArmySoldier FitArmySoldier;

	public ArmySpecify FitArmySpecify;

	public int FitCardId;

	public int LimitCount;

	public bool IsSkill;

	public string IconPath;

	public KitType Type;

	public bool IsLock;

	public Vector2 CenterMove;

	public int SellCount;

	public KitData InitRoleModel(int kitId)
	{
		KitId = kitId;
		IReadOnlyDictionary<string, string> readOnlyDictionary = LogicCache.DicKitConfig.get_Item(kitId);
		Name = readOnlyDictionary.get_Item("name");
		KitStars = int.Parse(readOnlyDictionary.get_Item("level"));
		int num = int.Parse(readOnlyDictionary.get_Item("size").Split(',')[0]);
		int num2 = int.Parse(readOnlyDictionary.get_Item("size").Split(',')[1]);
		RectSize = new Vector2Int(num, num2);
		BlockCells = new List<CellData>();
		for (int i = 0; i < num2; i++)
		{
			for (int j = 0; j < num; j++)
			{
				CellData item = new CellData(position: new Vector2Int(j, i), kitSize: RectSize);
				BlockCells.Add(item);
			}
		}
		float x = ((!((float)num / 2f - (float)(num / 2) > 0f)) ? 55.5f : 0f);
		float y = ((!((float)num2 / 2f - (float)(num2 / 2) > 0f)) ? 55.5f : 0f);
		CenterMove = new Vector2(x, y);
		KitDesc = readOnlyDictionary.get_Item("desc");
		IsFitAll = readOnlyDictionary.get_Item("fit_all") == "1";
		if (string.IsNullOrEmpty(readOnlyDictionary.get_Item("fit_army_type")))
		{
			FitArmyType = ArmyType.Undefined;
		}
		else
		{
			FitArmyType = (ArmyType)int.Parse(readOnlyDictionary.get_Item("fit_army_type"));
		}
		if (string.IsNullOrEmpty(readOnlyDictionary.get_Item("fit_army_soldier")))
		{
			FitArmySoldier = ArmySoldier.Undefined;
		}
		else
		{
			FitArmySoldier = (ArmySoldier)int.Parse(readOnlyDictionary.get_Item("fit_army_soldier"));
		}
		if (string.IsNullOrEmpty(readOnlyDictionary.get_Item("fit_army_specify")))
		{
			FitArmySpecify = ArmySpecify.Undefined;
		}
		else
		{
			FitArmySpecify = (ArmySpecify)int.Parse(readOnlyDictionary.get_Item("fit_army_specify"));
		}
		if (string.IsNullOrEmpty(readOnlyDictionary.get_Item("fit_card")))
		{
			FitCardId = -1;
		}
		else
		{
			FitCardId = int.Parse(readOnlyDictionary.get_Item("fit_card"));
		}
		LimitCount = int.Parse(readOnlyDictionary.get_Item("limit_count"));
		IsSkill = readOnlyDictionary.get_Item("is_skill") == "1";
		IconPath = "Textures/CardKit/" + readOnlyDictionary.get_Item("icon_path") + ".png";
		Type = (KitType)int.Parse(readOnlyDictionary.get_Item("type"));
		SellCount = int.Parse(LogicCache.DicKitSellConfig.get_Item(KitStars).get_Item("sell_count"));
		return this;
	}

	public bool CheckCardCanUse(CardBaseModel cardModel)
	{
		if (IsFitAll)
		{
			return true;
		}
		if (cardModel.ArmyTypes.Contains(FitArmyType))
		{
			return true;
		}
		if (cardModel.ArmySoldier == FitArmySoldier)
		{
			if (FitArmySpecify == ArmySpecify.Undefined)
			{
				return true;
			}
			if (cardModel.ArmySpecify == FitArmySpecify)
			{
				return true;
			}
			return false;
		}
		if (FitArmySoldier == ArmySoldier.Undefined && cardModel.ArmySpecify == FitArmySpecify)
		{
			return true;
		}
		if (cardModel.CardId == FitCardId)
		{
			return true;
		}
		return false;
	}
}
