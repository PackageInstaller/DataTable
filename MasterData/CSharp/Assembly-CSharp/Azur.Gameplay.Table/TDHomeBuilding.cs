using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDHomeBuilding
{
	public int rowOffset;

	public int id => TDBaseTable<TDHomeBuildingTable, TDHomeBuilding, int>.GetInstance().GetInt(rowOffset, 0);

	public int groupId => TDBaseTable<TDHomeBuildingTable, TDHomeBuilding, int>.GetInstance().GetInt(rowOffset, 1);

	public int objId => TDBaseTable<TDHomeBuildingTable, TDHomeBuilding, int>.GetInstance().GetInt(rowOffset, 2);

	public int upgradeObjId => TDBaseTable<TDHomeBuildingTable, TDHomeBuilding, int>.GetInstance().GetInt(rowOffset, 3);

	public int level => TDBaseTable<TDHomeBuildingTable, TDHomeBuilding, int>.GetInstance().GetInt(rowOffset, 4);

	public LangString name => Singleton<TableMgr>.Instance.GetLangStr("home_building", TDBaseTable<TDHomeBuildingTable, TDHomeBuilding, int>.GetInstance().GetVString(rowOffset, 5));

	public int frameTexture => TDBaseTable<TDHomeBuildingTable, TDHomeBuilding, int>.GetInstance().GetInt(rowOffset, 6);

	public string[] buildingPixelIcon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDHomeBuildingTable, TDHomeBuilding, int>.GetInstance().GetVString(rowOffset, 7));

	public LangString desc => Singleton<TableMgr>.Instance.GetLangStr("home_building", TDBaseTable<TDHomeBuildingTable, TDHomeBuilding, int>.GetInstance().GetVString(rowOffset, 8));

	public LangString desc_2 => Singleton<TableMgr>.Instance.GetLangStr("home_building", TDBaseTable<TDHomeBuildingTable, TDHomeBuilding, int>.GetInstance().GetVString(rowOffset, 9));

	public List<LangString> upgradeDesc => Singleton<TableMgr>.Instance.GetListLangStr("home_building", TDBaseTable<TDHomeBuildingTable, TDHomeBuilding, int>.GetInstance().GetVString(rowOffset, 10));

	public string upgradeCondition => TDBaseTable<TDHomeBuildingTable, TDHomeBuilding, int>.GetInstance().GetVString(rowOffset, 11).value;

	public VString upgradeConditionVStr => TDBaseTable<TDHomeBuildingTable, TDHomeBuilding, int>.GetInstance().GetVString(rowOffset, 11);

	public string material => TDBaseTable<TDHomeBuildingTable, TDHomeBuilding, int>.GetInstance().GetVString(rowOffset, 12).value;

	public VString materialVStr => TDBaseTable<TDHomeBuildingTable, TDHomeBuilding, int>.GetInstance().GetVString(rowOffset, 12);

	public int time => TDBaseTable<TDHomeBuildingTable, TDHomeBuilding, int>.GetInstance().GetInt(rowOffset, 13);

	public Dictionary<int, int> technologyExp => Singleton<TableMgr>.Instance.GetIntIntDict(TDBaseTable<TDHomeBuildingTable, TDHomeBuilding, int>.GetInstance().GetVString(rowOffset, 14));

	public int nextLevel => TDBaseTable<TDHomeBuildingTable, TDHomeBuilding, int>.GetInstance().GetInt(rowOffset, 15);

	public int stackNum => TDBaseTable<TDHomeBuildingTable, TDHomeBuilding, int>.GetInstance().GetInt(rowOffset, 16);

	public int slotNumber => TDBaseTable<TDHomeBuildingTable, TDHomeBuilding, int>.GetInstance().GetInt(rowOffset, 17);

	public int trough => TDBaseTable<TDHomeBuildingTable, TDHomeBuilding, int>.GetInstance().GetInt(rowOffset, 18);

	public bool isShowName => TDBaseTable<TDHomeBuildingTable, TDHomeBuilding, int>.GetInstance().GetBool(rowOffset, 19);

	public int dormCharacterNum => TDBaseTable<TDHomeBuildingTable, TDHomeBuilding, int>.GetInstance().GetInt(rowOffset, 20);

	public string[] dormPixelIconSmall => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDHomeBuildingTable, TDHomeBuilding, int>.GetInstance().GetVString(rowOffset, 21));

	public string[] dormPixelIconBig => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDHomeBuildingTable, TDHomeBuilding, int>.GetInstance().GetVString(rowOffset, 22));

	public int exp => TDBaseTable<TDHomeBuildingTable, TDHomeBuilding, int>.GetInstance().GetInt(rowOffset, 23);

	public int prosperity => TDBaseTable<TDHomeBuildingTable, TDHomeBuilding, int>.GetInstance().GetInt(rowOffset, 24);

	public string path => TDBaseTable<TDHomeBuildingTable, TDHomeBuilding, int>.GetInstance().GetVString(rowOffset, 25).value;

	public VString pathVStr => TDBaseTable<TDHomeBuildingTable, TDHomeBuilding, int>.GetInstance().GetVString(rowOffset, 25);

	public Dictionary<string, string> param => Singleton<TableMgr>.Instance.GetStrStrDict(TDBaseTable<TDHomeBuildingTable, TDHomeBuilding, int>.GetInstance().GetVString(rowOffset, 26));

	public int ouput => TDBaseTable<TDHomeBuildingTable, TDHomeBuilding, int>.GetInstance().GetInt(rowOffset, 27);

	public List<List<int>> elementalCurrencyLimitIncrease => Singleton<TableMgr>.Instance.GetListListInt(TDBaseTable<TDHomeBuildingTable, TDHomeBuilding, int>.GetInstance().GetVString(rowOffset, 28));

	public bool isPopout => TDBaseTable<TDHomeBuildingTable, TDHomeBuilding, int>.GetInstance().GetBool(rowOffset, 29);

	public List<int> popoutSize => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDHomeBuildingTable, TDHomeBuilding, int>.GetInstance().GetVString(rowOffset, 30));

	public List<float> dormAvatarPos => Singleton<TableMgr>.Instance.GetListFloat(TDBaseTable<TDHomeBuildingTable, TDHomeBuilding, int>.GetInstance().GetVString(rowOffset, 31));

	public string openingSE => TDBaseTable<TDHomeBuildingTable, TDHomeBuilding, int>.GetInstance().GetVString(rowOffset, 32).value;

	public VString openingSEVStr => TDBaseTable<TDHomeBuildingTable, TDHomeBuilding, int>.GetInstance().GetVString(rowOffset, 32);

	public List<List<int>> GetMaterialInfoList()
	{
		return Singleton<TableMgr>.Instance.GetListListInt(materialVStr);
	}

	public string GetBuildIcon()
	{
		TDHomeObject data = TDBaseTable<TDHomeObjectTable, TDHomeObject, int>.GetData(objId);
		if (data.objIcon == null || data.objIcon.Length == 0)
		{
			return "UI/Atlas/Item/tex_icon_item_bait01.png";
		}
		if (!string.IsNullOrEmpty(data.objIcon[0]))
		{
			return data.objIcon[0];
		}
		return "UI/Atlas/Item/tex_icon_item_bait01.png";
	}

	public static bool operator ==(TDHomeBuilding left, TDHomeBuilding right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDHomeBuilding left, TDHomeBuilding right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDHomeBuilding? left, TDHomeBuilding? right)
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

	public static bool operator !=(TDHomeBuilding? left, TDHomeBuilding? right)
	{
		return !(left == right);
	}
}
