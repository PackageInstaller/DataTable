using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDHeroClothing
{
	public int rowOffset;

	public int clothingid => TDBaseTable<TDHeroClothingTable, TDHeroClothing, int>.GetInstance().GetInt(rowOffset, 0);

	public int hero => TDBaseTable<TDHeroClothingTable, TDHeroClothing, int>.GetInstance().GetInt(rowOffset, 1);

	public int order => TDBaseTable<TDHeroClothingTable, TDHeroClothing, int>.GetInstance().GetInt(rowOffset, 2);

	public int battleInfo => TDBaseTable<TDHeroClothingTable, TDHeroClothing, int>.GetInstance().GetInt(rowOffset, 3);

	public int rank => TDBaseTable<TDHeroClothingTable, TDHeroClothing, int>.GetInstance().GetInt(rowOffset, 4);

	public int isUnlock => TDBaseTable<TDHeroClothingTable, TDHeroClothing, int>.GetInstance().GetInt(rowOffset, 5);

	public LangString name => Singleton<TableMgr>.Instance.GetLangStr("hero_clothing", TDBaseTable<TDHeroClothingTable, TDHeroClothing, int>.GetInstance().GetVString(rowOffset, 6));

	public LangString funcDesc => Singleton<TableMgr>.Instance.GetLangStr("hero_clothing", TDBaseTable<TDHeroClothingTable, TDHeroClothing, int>.GetInstance().GetVString(rowOffset, 7));

	public LangString desc => Singleton<TableMgr>.Instance.GetLangStr("hero_clothing", TDBaseTable<TDHeroClothingTable, TDHeroClothing, int>.GetInstance().GetVString(rowOffset, 8));

	public string[] icon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDHeroClothingTable, TDHeroClothing, int>.GetInstance().GetVString(rowOffset, 9));

	public string voice => TDBaseTable<TDHeroClothingTable, TDHeroClothing, int>.GetInstance().GetVString(rowOffset, 10).value;

	public VString voiceVStr => TDBaseTable<TDHeroClothingTable, TDHeroClothing, int>.GetInstance().GetVString(rowOffset, 10);

	public int rarity => TDBaseTable<TDHeroClothingTable, TDHeroClothing, int>.GetInstance().GetInt(rowOffset, 11);

	public List<int> way => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDHeroClothingTable, TDHeroClothing, int>.GetInstance().GetVString(rowOffset, 12));

	public List<LangString> wayDesc => Singleton<TableMgr>.Instance.GetListLangStr("hero_clothing", TDBaseTable<TDHeroClothingTable, TDHeroClothing, int>.GetInstance().GetVString(rowOffset, 13));

	public string[] preview => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDHeroClothingTable, TDHeroClothing, int>.GetInstance().GetVString(rowOffset, 14));

	public string[] illustration => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDHeroClothingTable, TDHeroClothing, int>.GetInstance().GetVString(rowOffset, 15));

	public string[] illustrationSpine => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDHeroClothingTable, TDHeroClothing, int>.GetInstance().GetVString(rowOffset, 16));

	public string recommendST => TDBaseTable<TDHeroClothingTable, TDHeroClothing, int>.GetInstance().GetVString(rowOffset, 17).value;

	public VString recommendSTVStr => TDBaseTable<TDHeroClothingTable, TDHeroClothing, int>.GetInstance().GetVString(rowOffset, 17);

	public string recommendET => TDBaseTable<TDHeroClothingTable, TDHeroClothing, int>.GetInstance().GetVString(rowOffset, 18).value;

	public VString recommendETVStr => TDBaseTable<TDHeroClothingTable, TDHeroClothing, int>.GetInstance().GetVString(rowOffset, 18);

	public int unitId => TDBaseTable<TDHeroClothingTable, TDHeroClothing, int>.GetInstance().GetInt(rowOffset, 19);

	public string[] avatarTexture => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDHeroClothingTable, TDHeroClothing, int>.GetInstance().GetVString(rowOffset, 20));

	public int weaponDefault => TDBaseTable<TDHeroClothingTable, TDHeroClothing, int>.GetInstance().GetInt(rowOffset, 21);

	public List<string> weaponSlots => Singleton<TableMgr>.Instance.GetListStr(TDBaseTable<TDHeroClothingTable, TDHeroClothing, int>.GetInstance().GetVString(rowOffset, 22));

	public string[] uiperform => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDHeroClothingTable, TDHeroClothing, int>.GetInstance().GetVString(rowOffset, 23));

	public string[] uibackground => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDHeroClothingTable, TDHeroClothing, int>.GetInstance().GetVString(rowOffset, 24));

	public string uibackgroundColor => TDBaseTable<TDHeroClothingTable, TDHeroClothing, int>.GetInstance().GetVString(rowOffset, 25).value;

	public VString uibackgroundColorVStr => TDBaseTable<TDHeroClothingTable, TDHeroClothing, int>.GetInstance().GetVString(rowOffset, 25);

	public string[] uibackgroundGift => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDHeroClothingTable, TDHeroClothing, int>.GetInstance().GetVString(rowOffset, 26));

	public List<float> levelUpParam => Singleton<TableMgr>.Instance.GetListFloat(TDBaseTable<TDHeroClothingTable, TDHeroClothing, int>.GetInstance().GetVString(rowOffset, 27));

	public List<float> starlinkParam => Singleton<TableMgr>.Instance.GetListFloat(TDBaseTable<TDHeroClothingTable, TDHeroClothing, int>.GetInstance().GetVString(rowOffset, 28));

	public List<float> unitPositionGet => Singleton<TableMgr>.Instance.GetListFloat(TDBaseTable<TDHeroClothingTable, TDHeroClothing, int>.GetInstance().GetVString(rowOffset, 29));

	public List<float> unitRotationGet => Singleton<TableMgr>.Instance.GetListFloat(TDBaseTable<TDHeroClothingTable, TDHeroClothing, int>.GetInstance().GetVString(rowOffset, 30));

	public int unitScale => TDBaseTable<TDHeroClothingTable, TDHeroClothing, int>.GetInstance().GetInt(rowOffset, 31);

	public LangString shopGradeDesc => Singleton<TableMgr>.Instance.GetLangStr("hero_clothing", TDBaseTable<TDHeroClothingTable, TDHeroClothing, int>.GetInstance().GetVString(rowOffset, 32));

	public List<LangString> shopGradeTitle => Singleton<TableMgr>.Instance.GetListLangStr("hero_clothing", TDBaseTable<TDHeroClothingTable, TDHeroClothing, int>.GetInstance().GetVString(rowOffset, 33));

	public List<List<string>> shopGradeIcon => Singleton<TableMgr>.Instance.GetListListStr(TDBaseTable<TDHeroClothingTable, TDHeroClothing, int>.GetInstance().GetVString(rowOffset, 34));

	public string[] shopGradeScenebgPic => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDHeroClothingTable, TDHeroClothing, int>.GetInstance().GetVString(rowOffset, 35));

	public List<LangString> shopGradeotherDesc => Singleton<TableMgr>.Instance.GetListLangStr("hero_clothing", TDBaseTable<TDHeroClothingTable, TDHeroClothing, int>.GetInstance().GetVString(rowOffset, 36));

	public string[] clothingGetBg => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDHeroClothingTable, TDHeroClothing, int>.GetInstance().GetVString(rowOffset, 37));

	public string[] videoCover => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDHeroClothingTable, TDHeroClothing, int>.GetInstance().GetVString(rowOffset, 38));

	public string[] clothingVideo => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDHeroClothingTable, TDHeroClothing, int>.GetInstance().GetVString(rowOffset, 39));

	public string[] gachaVideo => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDHeroClothingTable, TDHeroClothing, int>.GetInstance().GetVString(rowOffset, 40));

	public int gachaVideolength => TDBaseTable<TDHeroClothingTable, TDHeroClothing, int>.GetInstance().GetInt(rowOffset, 41);

	public string[] gachaSpine => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDHeroClothingTable, TDHeroClothing, int>.GetInstance().GetVString(rowOffset, 42));

	public LangString gachatext => Singleton<TableMgr>.Instance.GetLangStr("hero_clothing", TDBaseTable<TDHeroClothingTable, TDHeroClothing, int>.GetInstance().GetVString(rowOffset, 43));

	public string gachavoiceevent => TDBaseTable<TDHeroClothingTable, TDHeroClothing, int>.GetInstance().GetVString(rowOffset, 44).value;

	public VString gachavoiceeventVStr => TDBaseTable<TDHeroClothingTable, TDHeroClothing, int>.GetInstance().GetVString(rowOffset, 44);

	public List<string> resourceoffset => Singleton<TableMgr>.Instance.GetListStr(TDBaseTable<TDHeroClothingTable, TDHeroClothing, int>.GetInstance().GetVString(rowOffset, 45));

	public string comboPicPos1 => TDBaseTable<TDHeroClothingTable, TDHeroClothing, int>.GetInstance().GetVString(rowOffset, 46).value;

	public VString comboPicPos1VStr => TDBaseTable<TDHeroClothingTable, TDHeroClothing, int>.GetInstance().GetVString(rowOffset, 46);

	public string comboPicPos2 => TDBaseTable<TDHeroClothingTable, TDHeroClothing, int>.GetInstance().GetVString(rowOffset, 47).value;

	public VString comboPicPos2VStr => TDBaseTable<TDHeroClothingTable, TDHeroClothing, int>.GetInstance().GetVString(rowOffset, 47);

	public string camPre => TDBaseTable<TDHeroClothingTable, TDHeroClothing, int>.GetInstance().GetVString(rowOffset, 48).value;

	public VString camPreVStr => TDBaseTable<TDHeroClothingTable, TDHeroClothing, int>.GetInstance().GetVString(rowOffset, 48);

	public List<int> gamepad_light_id => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDHeroClothingTable, TDHeroClothing, int>.GetInstance().GetVString(rowOffset, 49));

	public List<float> blend_weight => Singleton<TableMgr>.Instance.GetListFloat(TDBaseTable<TDHeroClothingTable, TDHeroClothing, int>.GetInstance().GetVString(rowOffset, 50));

	public List<float> local_inertia => Singleton<TableMgr>.Instance.GetListFloat(TDBaseTable<TDHeroClothingTable, TDHeroClothing, int>.GetInstance().GetVString(rowOffset, 51));

	public List<int> GetWayList()
	{
		return ReviewModeTableHelper.GetIntList(39, "way", way);
	}

	public List<LangString> GetWayDescList()
	{
		return ReviewModeTableHelper.GetLangList(39, "wayDesc", wayDesc);
	}

	public static bool operator ==(TDHeroClothing left, TDHeroClothing right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDHeroClothing left, TDHeroClothing right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDHeroClothing? left, TDHeroClothing? right)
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

	public static bool operator !=(TDHeroClothing? left, TDHeroClothing? right)
	{
		return !(left == right);
	}
}
