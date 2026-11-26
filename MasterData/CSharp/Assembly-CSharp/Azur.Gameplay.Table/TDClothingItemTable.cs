using System.Collections.Generic;
using Azur.Gameplay.PlayerModule;
using Lens.Gameplay.Managers;

namespace Azur.Gameplay.Table;

public class TDClothingItemTable : TDBaseTable<TDClothingItemTable, TDClothingItem, int>
{
	private static Dictionary<int, List<TDClothingItem>> clothingItemDict = new Dictionary<int, List<TDClothingItem>>();

	protected override string tableName => "clothing_item";

	protected override string fingerprint => "dd94e58afa7f053cc4d17a018fb05fda";

	public static List<TDClothingItem> GetClothItemsByType(int type)
	{
		if (clothingItemDict.TryGetValue(type, out var value))
		{
			return value;
		}
		value = new List<TDClothingItem>();
		clothingItemDict.Add(type, value);
		foreach (KeyValuePair<int, TDClothingItem> item in TDBaseTable<TDClothingItemTable, TDClothingItem, int>.GetInstance())
		{
			if (item.Value.typeId == type)
			{
				value.Add(item.Value);
			}
		}
		return clothingItemDict.get_Item(type);
	}

	private static bool IsMale()
	{
		return LuaShitManager.L_PlayerStore.DoFunc<int>("getSex") == 1;
	}

	public static string getName(int id)
	{
		TDClothingItem data = TDBaseTable<TDClothingItemTable, TDClothingItem, int>.GetData(id);
		if (data.id == 0)
		{
			return string.Empty;
		}
		return (IsMale() ? data.nameM.value : data.nameF.value) ?? string.Empty;
	}

	public static string getNameOfGender(int id, bool isMale)
	{
		TDClothingItem data = TDBaseTable<TDClothingItemTable, TDClothingItem, int>.GetData(id);
		if (data.id == 0)
		{
			return string.Empty;
		}
		return (isMale ? data.nameM.value : data.nameF.value) ?? string.Empty;
	}

	public static string getIcon(int id)
	{
		TDClothingItem data = TDBaseTable<TDClothingItemTable, TDClothingItem, int>.GetData(id);
		if (data.id == 0)
		{
			return string.Empty;
		}
		string[] array = (IsMale() ? data.iconM : data.iconF);
		return ((array != null && array.Length != 0) ? array[0] : string.Empty) ?? string.Empty;
	}

	public static string getIconOfGender(int id, bool isMale)
	{
		TDClothingItem data = TDBaseTable<TDClothingItemTable, TDClothingItem, int>.GetData(id);
		if (data.id == 0)
		{
			return string.Empty;
		}
		string[] array = (isMale ? data.iconM : data.iconF);
		return ((array != null && array.Length != 0) ? array[0] : string.Empty) ?? string.Empty;
	}

	public static int getQuality(int id)
	{
		TDClothingItem data = TDBaseTable<TDClothingItemTable, TDClothingItem, int>.GetData(id);
		if (data.id != 0)
		{
			return data.rarity;
		}
		return 0;
	}

	public static string getDesc(int id)
	{
		TDClothingItem data = TDBaseTable<TDClothingItemTable, TDClothingItem, int>.GetData(id);
		if (data.id == 0)
		{
			return string.Empty;
		}
		return (IsMale() ? data.funcDescM.value : data.funcDescF.value) ?? string.Empty;
	}

	public static string getDescOfGender(int id, bool isMale)
	{
		TDClothingItem data = TDBaseTable<TDClothingItemTable, TDClothingItem, int>.GetData(id);
		if (data.id == 0)
		{
			return string.Empty;
		}
		return (isMale ? data.funcDescM.value : data.funcDescF.value) ?? string.Empty;
	}

	public static List<int> GetRecommendColorIds(int clothingId, EPlayerModType modType, int sex = 1)
	{
		List<int> result = new List<int>();
		TDClothingItem data = TDBaseTable<TDClothingItemTable, TDClothingItem, int>.GetData(clothingId);
		if (data.id == 0)
		{
			return result;
		}
		switch (modType)
		{
		case EPlayerModType.Hair:
			if (sex != 1)
			{
				return data.femaleHairRecommendColorIds;
			}
			return data.maleHairRecommendColorIds;
		case EPlayerModType.Eye:
			if (sex != 1)
			{
				return data.femaleEyeRecommendColorIds;
			}
			return data.maleEyeRecommendColorIds;
		case EPlayerModType.Cloth:
			if (sex != 1)
			{
				return data.femaleColor;
			}
			return data.maleColor;
		default:
			return result;
		}
	}

	public static string GetMatParamAssetByClothIdAndSex(int clothId, int sex = 1)
	{
		TDClothingItem data = TDBaseTable<TDClothingItemTable, TDClothingItem, int>.GetData(clothId);
		if (data != null && data.matParamAsset != null && data.matParamAsset.Count > sex - 1 && sex - 1 >= 0)
		{
			return data.matParamAsset.get_Item(sex - 1);
		}
		if (sex != 1)
		{
			return "06_cloth_p1_00";
		}
		return "15_cloth_p1_00";
	}

	protected override TDClothingItem OnGenData(TDClothingItem data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(66)
		{
			{ "id", 0 },
			{ "typeId", 1 },
			{ "TypeDesc", 2 },
			{ "order", 3 },
			{ "point", 4 },
			{ "hideHead", 5 },
			{ "rarity", 6 },
			{ "voice", 7 },
			{ "pointPosOffSetM", 8 },
			{ "pointrotationOffSetM", 9 },
			{ "pointScaleM", 10 },
			{ "resPathM", 11 },
			{ "weaponAvatarM", 12 },
			{ "timelineWeaponM", 13 },
			{ "clothingAvatarM", 14 },
			{ "clothingHairM", 15 },
			{ "nameM", 16 },
			{ "clothingAstM", 17 },
			{ "funcDescM", 18 },
			{ "DescM", 19 },
			{ "iconM", 20 },
			{ "previewM", 21 },
			{ "maleColor", 22 },
			{ "nestCoopTeamM", 23 },
			{ "nestCoopTeamActionM", 24 },
			{ "pointPosOffSetF", 25 },
			{ "pointrotationOffSetF", 26 },
			{ "pointScaleF", 27 },
			{ "resPathF", 28 },
			{ "stocks", 29 },
			{ "weaponAvatarF", 30 },
			{ "timelineWeaponF", 31 },
			{ "clothingAvatarF", 32 },
			{ "clothingHairF", 33 },
			{ "nameF", 34 },
			{ "clothingAstF", 35 },
			{ "funcDescF", 36 },
			{ "DescF", 37 },
			{ "iconF", 38 },
			{ "previewF", 39 },
			{ "femaleColor", 40 },
			{ "nestCoopTeamF", 41 },
			{ "nestCoopTeamActionF", 42 },
			{ "teamPic", 43 },
			{ "way", 44 },
			{ "clothingGetBg", 45 },
			{ "wayDesc", 46 },
			{ "occupy", 47 },
			{ "maleHairRecommendColorIds", 48 },
			{ "maleEyeRecommendColorIds", 49 },
			{ "femaleHairRecommendColorIds", 50 },
			{ "femaleEyeRecommendColorIds", 51 },
			{ "stockingRecommendIds", 52 },
			{ "eyeMatIds", 53 },
			{ "matParamAsset", 54 },
			{ "comboPicPos1", 55 },
			{ "comboPicPos2", 56 },
			{ "comboPicPos3", 57 },
			{ "comboPicPos4", 58 },
			{ "unitPositionGet", 59 },
			{ "unitRotationGet", 60 },
			{ "unitScale", 61 },
			{ "blend_weight_boy", 62 },
			{ "local_inertia_boy", 63 },
			{ "blend_weight_girl", 64 },
			{ "local_inertia_girl", 65 }
		};
	}
}
