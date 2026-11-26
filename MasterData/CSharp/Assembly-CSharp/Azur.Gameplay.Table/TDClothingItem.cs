using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDClothingItem
{
	public int rowOffset;

	public int id => TDBaseTable<TDClothingItemTable, TDClothingItem, int>.GetInstance().GetInt(rowOffset, 0);

	public int typeId => TDBaseTable<TDClothingItemTable, TDClothingItem, int>.GetInstance().GetInt(rowOffset, 1);

	public LangString typeDesc => Singleton<TableMgr>.Instance.GetLangStr("clothing_item", TDBaseTable<TDClothingItemTable, TDClothingItem, int>.GetInstance().GetVString(rowOffset, 2));

	public int order => TDBaseTable<TDClothingItemTable, TDClothingItem, int>.GetInstance().GetInt(rowOffset, 3);

	public string point => TDBaseTable<TDClothingItemTable, TDClothingItem, int>.GetInstance().GetVString(rowOffset, 4).value;

	public VString pointVStr => TDBaseTable<TDClothingItemTable, TDClothingItem, int>.GetInstance().GetVString(rowOffset, 4);

	public bool hideHead => TDBaseTable<TDClothingItemTable, TDClothingItem, int>.GetInstance().GetBool(rowOffset, 5);

	public int rarity => TDBaseTable<TDClothingItemTable, TDClothingItem, int>.GetInstance().GetInt(rowOffset, 6);

	public string voice => TDBaseTable<TDClothingItemTable, TDClothingItem, int>.GetInstance().GetVString(rowOffset, 7).value;

	public VString voiceVStr => TDBaseTable<TDClothingItemTable, TDClothingItem, int>.GetInstance().GetVString(rowOffset, 7);

	public string pointPosOffSetM => TDBaseTable<TDClothingItemTable, TDClothingItem, int>.GetInstance().GetVString(rowOffset, 8).value;

	public VString pointPosOffSetMVStr => TDBaseTable<TDClothingItemTable, TDClothingItem, int>.GetInstance().GetVString(rowOffset, 8);

	public string pointrotationOffSetM => TDBaseTable<TDClothingItemTable, TDClothingItem, int>.GetInstance().GetVString(rowOffset, 9).value;

	public VString pointrotationOffSetMVStr => TDBaseTable<TDClothingItemTable, TDClothingItem, int>.GetInstance().GetVString(rowOffset, 9);

	public string pointScaleM => TDBaseTable<TDClothingItemTable, TDClothingItem, int>.GetInstance().GetVString(rowOffset, 10).value;

	public VString pointScaleMVStr => TDBaseTable<TDClothingItemTable, TDClothingItem, int>.GetInstance().GetVString(rowOffset, 10);

	public string resPathM => TDBaseTable<TDClothingItemTable, TDClothingItem, int>.GetInstance().GetVString(rowOffset, 11).value;

	public VString resPathMVStr => TDBaseTable<TDClothingItemTable, TDClothingItem, int>.GetInstance().GetVString(rowOffset, 11);

	public List<List<string>> weaponAvatarM => Singleton<TableMgr>.Instance.GetListListStr(TDBaseTable<TDClothingItemTable, TDClothingItem, int>.GetInstance().GetVString(rowOffset, 12));

	public string timelineWeaponM => TDBaseTable<TDClothingItemTable, TDClothingItem, int>.GetInstance().GetVString(rowOffset, 13).value;

	public VString timelineWeaponMVStr => TDBaseTable<TDClothingItemTable, TDClothingItem, int>.GetInstance().GetVString(rowOffset, 13);

	public string clothingAvatarM => TDBaseTable<TDClothingItemTable, TDClothingItem, int>.GetInstance().GetVString(rowOffset, 14).value;

	public VString clothingAvatarMVStr => TDBaseTable<TDClothingItemTable, TDClothingItem, int>.GetInstance().GetVString(rowOffset, 14);

	public string clothingHairM => TDBaseTable<TDClothingItemTable, TDClothingItem, int>.GetInstance().GetVString(rowOffset, 15).value;

	public VString clothingHairMVStr => TDBaseTable<TDClothingItemTable, TDClothingItem, int>.GetInstance().GetVString(rowOffset, 15);

	public LangString nameM => Singleton<TableMgr>.Instance.GetLangStr("clothing_item", TDBaseTable<TDClothingItemTable, TDClothingItem, int>.GetInstance().GetVString(rowOffset, 16));

	public Dictionary<string, string> clothingAstM => Singleton<TableMgr>.Instance.GetStrStrDict(TDBaseTable<TDClothingItemTable, TDClothingItem, int>.GetInstance().GetVString(rowOffset, 17));

	public LangString funcDescM => Singleton<TableMgr>.Instance.GetLangStr("clothing_item", TDBaseTable<TDClothingItemTable, TDClothingItem, int>.GetInstance().GetVString(rowOffset, 18));

	public LangString descM => Singleton<TableMgr>.Instance.GetLangStr("clothing_item", TDBaseTable<TDClothingItemTable, TDClothingItem, int>.GetInstance().GetVString(rowOffset, 19));

	public string[] iconM => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDClothingItemTable, TDClothingItem, int>.GetInstance().GetVString(rowOffset, 20));

	public string[] previewM => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDClothingItemTable, TDClothingItem, int>.GetInstance().GetVString(rowOffset, 21));

	public List<int> maleColor => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDClothingItemTable, TDClothingItem, int>.GetInstance().GetVString(rowOffset, 22));

	public string nestCoopTeamM => TDBaseTable<TDClothingItemTable, TDClothingItem, int>.GetInstance().GetVString(rowOffset, 23).value;

	public VString nestCoopTeamMVStr => TDBaseTable<TDClothingItemTable, TDClothingItem, int>.GetInstance().GetVString(rowOffset, 23);

	public string nestCoopTeamActionM => TDBaseTable<TDClothingItemTable, TDClothingItem, int>.GetInstance().GetVString(rowOffset, 24).value;

	public VString nestCoopTeamActionMVStr => TDBaseTable<TDClothingItemTable, TDClothingItem, int>.GetInstance().GetVString(rowOffset, 24);

	public string pointPosOffSetF => TDBaseTable<TDClothingItemTable, TDClothingItem, int>.GetInstance().GetVString(rowOffset, 25).value;

	public VString pointPosOffSetFVStr => TDBaseTable<TDClothingItemTable, TDClothingItem, int>.GetInstance().GetVString(rowOffset, 25);

	public string pointrotationOffSetF => TDBaseTable<TDClothingItemTable, TDClothingItem, int>.GetInstance().GetVString(rowOffset, 26).value;

	public VString pointrotationOffSetFVStr => TDBaseTable<TDClothingItemTable, TDClothingItem, int>.GetInstance().GetVString(rowOffset, 26);

	public string pointScaleF => TDBaseTable<TDClothingItemTable, TDClothingItem, int>.GetInstance().GetVString(rowOffset, 27).value;

	public VString pointScaleFVStr => TDBaseTable<TDClothingItemTable, TDClothingItem, int>.GetInstance().GetVString(rowOffset, 27);

	public string resPathF => TDBaseTable<TDClothingItemTable, TDClothingItem, int>.GetInstance().GetVString(rowOffset, 28).value;

	public VString resPathFVStr => TDBaseTable<TDClothingItemTable, TDClothingItem, int>.GetInstance().GetVString(rowOffset, 28);

	public bool stocks => TDBaseTable<TDClothingItemTable, TDClothingItem, int>.GetInstance().GetBool(rowOffset, 29);

	public List<List<string>> weaponAvatarF => Singleton<TableMgr>.Instance.GetListListStr(TDBaseTable<TDClothingItemTable, TDClothingItem, int>.GetInstance().GetVString(rowOffset, 30));

	public string timelineWeaponF => TDBaseTable<TDClothingItemTable, TDClothingItem, int>.GetInstance().GetVString(rowOffset, 31).value;

	public VString timelineWeaponFVStr => TDBaseTable<TDClothingItemTable, TDClothingItem, int>.GetInstance().GetVString(rowOffset, 31);

	public string clothingAvatarF => TDBaseTable<TDClothingItemTable, TDClothingItem, int>.GetInstance().GetVString(rowOffset, 32).value;

	public VString clothingAvatarFVStr => TDBaseTable<TDClothingItemTable, TDClothingItem, int>.GetInstance().GetVString(rowOffset, 32);

	public string clothingHairF => TDBaseTable<TDClothingItemTable, TDClothingItem, int>.GetInstance().GetVString(rowOffset, 33).value;

	public VString clothingHairFVStr => TDBaseTable<TDClothingItemTable, TDClothingItem, int>.GetInstance().GetVString(rowOffset, 33);

	public LangString nameF => Singleton<TableMgr>.Instance.GetLangStr("clothing_item", TDBaseTable<TDClothingItemTable, TDClothingItem, int>.GetInstance().GetVString(rowOffset, 34));

	public Dictionary<string, string> clothingAstF => Singleton<TableMgr>.Instance.GetStrStrDict(TDBaseTable<TDClothingItemTable, TDClothingItem, int>.GetInstance().GetVString(rowOffset, 35));

	public LangString funcDescF => Singleton<TableMgr>.Instance.GetLangStr("clothing_item", TDBaseTable<TDClothingItemTable, TDClothingItem, int>.GetInstance().GetVString(rowOffset, 36));

	public LangString descF => Singleton<TableMgr>.Instance.GetLangStr("clothing_item", TDBaseTable<TDClothingItemTable, TDClothingItem, int>.GetInstance().GetVString(rowOffset, 37));

	public string[] iconF => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDClothingItemTable, TDClothingItem, int>.GetInstance().GetVString(rowOffset, 38));

	public string[] previewF => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDClothingItemTable, TDClothingItem, int>.GetInstance().GetVString(rowOffset, 39));

	public List<int> femaleColor => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDClothingItemTable, TDClothingItem, int>.GetInstance().GetVString(rowOffset, 40));

	public string nestCoopTeamF => TDBaseTable<TDClothingItemTable, TDClothingItem, int>.GetInstance().GetVString(rowOffset, 41).value;

	public VString nestCoopTeamFVStr => TDBaseTable<TDClothingItemTable, TDClothingItem, int>.GetInstance().GetVString(rowOffset, 41);

	public string nestCoopTeamActionF => TDBaseTable<TDClothingItemTable, TDClothingItem, int>.GetInstance().GetVString(rowOffset, 42).value;

	public VString nestCoopTeamActionFVStr => TDBaseTable<TDClothingItemTable, TDClothingItem, int>.GetInstance().GetVString(rowOffset, 42);

	public List<List<string>> teamPic => Singleton<TableMgr>.Instance.GetListListStr(TDBaseTable<TDClothingItemTable, TDClothingItem, int>.GetInstance().GetVString(rowOffset, 43));

	public List<int> way => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDClothingItemTable, TDClothingItem, int>.GetInstance().GetVString(rowOffset, 44));

	public string[] clothingGetBg => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDClothingItemTable, TDClothingItem, int>.GetInstance().GetVString(rowOffset, 45));

	public List<LangString> wayDesc => Singleton<TableMgr>.Instance.GetListLangStr("clothing_item", TDBaseTable<TDClothingItemTable, TDClothingItem, int>.GetInstance().GetVString(rowOffset, 46));

	public List<int> occupy => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDClothingItemTable, TDClothingItem, int>.GetInstance().GetVString(rowOffset, 47));

	public List<int> maleHairRecommendColorIds => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDClothingItemTable, TDClothingItem, int>.GetInstance().GetVString(rowOffset, 48));

	public List<int> maleEyeRecommendColorIds => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDClothingItemTable, TDClothingItem, int>.GetInstance().GetVString(rowOffset, 49));

	public List<int> femaleHairRecommendColorIds => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDClothingItemTable, TDClothingItem, int>.GetInstance().GetVString(rowOffset, 50));

	public List<int> femaleEyeRecommendColorIds => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDClothingItemTable, TDClothingItem, int>.GetInstance().GetVString(rowOffset, 51));

	public List<int> stockingRecommendIds => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDClothingItemTable, TDClothingItem, int>.GetInstance().GetVString(rowOffset, 52));

	public List<List<int>> eyeMatIds => Singleton<TableMgr>.Instance.GetListListInt(TDBaseTable<TDClothingItemTable, TDClothingItem, int>.GetInstance().GetVString(rowOffset, 53));

	public List<string> matParamAsset => Singleton<TableMgr>.Instance.GetListStr(TDBaseTable<TDClothingItemTable, TDClothingItem, int>.GetInstance().GetVString(rowOffset, 54));

	public string comboPicPos1 => TDBaseTable<TDClothingItemTable, TDClothingItem, int>.GetInstance().GetVString(rowOffset, 55).value;

	public VString comboPicPos1VStr => TDBaseTable<TDClothingItemTable, TDClothingItem, int>.GetInstance().GetVString(rowOffset, 55);

	public string comboPicPos2 => TDBaseTable<TDClothingItemTable, TDClothingItem, int>.GetInstance().GetVString(rowOffset, 56).value;

	public VString comboPicPos2VStr => TDBaseTable<TDClothingItemTable, TDClothingItem, int>.GetInstance().GetVString(rowOffset, 56);

	public string comboPicPos3 => TDBaseTable<TDClothingItemTable, TDClothingItem, int>.GetInstance().GetVString(rowOffset, 57).value;

	public VString comboPicPos3VStr => TDBaseTable<TDClothingItemTable, TDClothingItem, int>.GetInstance().GetVString(rowOffset, 57);

	public string comboPicPos4 => TDBaseTable<TDClothingItemTable, TDClothingItem, int>.GetInstance().GetVString(rowOffset, 58).value;

	public VString comboPicPos4VStr => TDBaseTable<TDClothingItemTable, TDClothingItem, int>.GetInstance().GetVString(rowOffset, 58);

	public List<float> unitPositionGet => Singleton<TableMgr>.Instance.GetListFloat(TDBaseTable<TDClothingItemTable, TDClothingItem, int>.GetInstance().GetVString(rowOffset, 59));

	public List<float> unitRotationGet => Singleton<TableMgr>.Instance.GetListFloat(TDBaseTable<TDClothingItemTable, TDClothingItem, int>.GetInstance().GetVString(rowOffset, 60));

	public int unitScale => TDBaseTable<TDClothingItemTable, TDClothingItem, int>.GetInstance().GetInt(rowOffset, 61);

	public List<float> blend_weight_boy => Singleton<TableMgr>.Instance.GetListFloat(TDBaseTable<TDClothingItemTable, TDClothingItem, int>.GetInstance().GetVString(rowOffset, 62));

	public List<float> local_inertia_boy => Singleton<TableMgr>.Instance.GetListFloat(TDBaseTable<TDClothingItemTable, TDClothingItem, int>.GetInstance().GetVString(rowOffset, 63));

	public List<float> blend_weight_girl => Singleton<TableMgr>.Instance.GetListFloat(TDBaseTable<TDClothingItemTable, TDClothingItem, int>.GetInstance().GetVString(rowOffset, 64));

	public List<float> local_inertia_girl => Singleton<TableMgr>.Instance.GetListFloat(TDBaseTable<TDClothingItemTable, TDClothingItem, int>.GetInstance().GetVString(rowOffset, 65));

	public List<int> GetWayList()
	{
		return ReviewModeTableHelper.GetIntList(34, "way", way);
	}

	public List<LangString> GetWayDescList()
	{
		return ReviewModeTableHelper.GetLangList(34, "wayDesc", wayDesc);
	}

	public static bool operator ==(TDClothingItem left, TDClothingItem right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDClothingItem left, TDClothingItem right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDClothingItem? left, TDClothingItem? right)
	{
		if (left.HasValue ^ right.HasValue)
		{
			if (!left.HasValue)
			{
				return right.Value.rowOffset == 0;
			}
			return left.Value.rowOffset == 0;
		}
		return left.GetValueOrDefault() == right.GetValueOrDefault();
	}

	public static bool operator !=(TDClothingItem? left, TDClothingItem? right)
	{
		return !(left == right);
	}
}
