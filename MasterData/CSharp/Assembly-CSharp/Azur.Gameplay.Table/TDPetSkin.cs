using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDPetSkin
{
	public int rowOffset;

	public int id => TDBaseTable<TDPetSkinTable, TDPetSkin, int>.GetInstance().GetInt(rowOffset, 0);

	public int kiboId => TDBaseTable<TDPetSkinTable, TDPetSkin, int>.GetInstance().GetInt(rowOffset, 1);

	public bool isNormal => TDBaseTable<TDPetSkinTable, TDPetSkin, int>.GetInstance().GetBool(rowOffset, 2);

	public string unitSuffix => TDBaseTable<TDPetSkinTable, TDPetSkin, int>.GetInstance().GetVString(rowOffset, 3).value;

	public VString unitSuffixVStr => TDBaseTable<TDPetSkinTable, TDPetSkin, int>.GetInstance().GetVString(rowOffset, 3);

	public string animatorSuffix => TDBaseTable<TDPetSkinTable, TDPetSkin, int>.GetInstance().GetVString(rowOffset, 4).value;

	public VString animatorSuffixVStr => TDBaseTable<TDPetSkinTable, TDPetSkin, int>.GetInstance().GetVString(rowOffset, 4);

	public LangString name => Singleton<TableMgr>.Instance.GetLangStr("pet_skin", TDBaseTable<TDPetSkinTable, TDPetSkin, int>.GetInstance().GetVString(rowOffset, 5));

	public LangString desc => Singleton<TableMgr>.Instance.GetLangStr("pet_skin", TDBaseTable<TDPetSkinTable, TDPetSkin, int>.GetInstance().GetVString(rowOffset, 6));

	public string[] icon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDPetSkinTable, TDPetSkin, int>.GetInstance().GetVString(rowOffset, 7));

	public LangString itemDesc => Singleton<TableMgr>.Instance.GetLangStr("pet_skin", TDBaseTable<TDPetSkinTable, TDPetSkin, int>.GetInstance().GetVString(rowOffset, 8));

	public int rarity => TDBaseTable<TDPetSkinTable, TDPetSkin, int>.GetInstance().GetInt(rowOffset, 9);

	public List<LangString> tag => Singleton<TableMgr>.Instance.GetListLangStr("pet_skin", TDBaseTable<TDPetSkinTable, TDPetSkin, int>.GetInstance().GetVString(rowOffset, 10));

	public string[] skinTabPic => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDPetSkinTable, TDPetSkin, int>.GetInstance().GetVString(rowOffset, 11));

	public string[] skinGetBg => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDPetSkinTable, TDPetSkin, int>.GetInstance().GetVString(rowOffset, 12));

	public int skinBuyWay => TDBaseTable<TDPetSkinTable, TDPetSkin, int>.GetInstance().GetInt(rowOffset, 13);

	public List<float> unitPositionGet => Singleton<TableMgr>.Instance.GetListFloat(TDBaseTable<TDPetSkinTable, TDPetSkin, int>.GetInstance().GetVString(rowOffset, 14));

	public List<float> unitRotationGet => Singleton<TableMgr>.Instance.GetListFloat(TDBaseTable<TDPetSkinTable, TDPetSkin, int>.GetInstance().GetVString(rowOffset, 15));

	public int unitScale => TDBaseTable<TDPetSkinTable, TDPetSkin, int>.GetInstance().GetInt(rowOffset, 16);

	public int GetSkinBuyWay()
	{
		return ReviewModeTableHelper.GetInt(37, "skinBuyWay", skinBuyWay);
	}

	public static bool operator ==(TDPetSkin left, TDPetSkin right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDPetSkin left, TDPetSkin right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDPetSkin? left, TDPetSkin? right)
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

	public static bool operator !=(TDPetSkin? left, TDPetSkin? right)
	{
		return !(left == right);
	}
}
