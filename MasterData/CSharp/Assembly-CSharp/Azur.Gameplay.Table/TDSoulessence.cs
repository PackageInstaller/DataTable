using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDSoulessence
{
	public int rowOffset;

	public int id => TDBaseTable<TDSoulessenceTable, TDSoulessence, int>.GetInstance().GetInt(rowOffset, 0);

	public LangString name => Singleton<TableMgr>.Instance.GetLangStr("soulessence", TDBaseTable<TDSoulessenceTable, TDSoulessence, int>.GetInstance().GetVString(rowOffset, 1));

	public int rarity => TDBaseTable<TDSoulessenceTable, TDSoulessence, int>.GetInstance().GetInt(rowOffset, 2);

	public int validProfession => TDBaseTable<TDSoulessenceTable, TDSoulessence, int>.GetInstance().GetInt(rowOffset, 3);

	public int gradeItem => TDBaseTable<TDSoulessenceTable, TDSoulessence, int>.GetInstance().GetInt(rowOffset, 4);

	public int attribute => TDBaseTable<TDSoulessenceTable, TDSoulessence, int>.GetInstance().GetInt(rowOffset, 5);

	public int reishiExp => TDBaseTable<TDSoulessenceTable, TDSoulessence, int>.GetInstance().GetInt(rowOffset, 6);

	public string[] icon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDSoulessenceTable, TDSoulessence, int>.GetInstance().GetVString(rowOffset, 7));

	public string[] textureBg => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDSoulessenceTable, TDSoulessence, int>.GetInstance().GetVString(rowOffset, 8));

	public string[] textureFace => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDSoulessenceTable, TDSoulessence, int>.GetInstance().GetVString(rowOffset, 9));

	public string[] resourcePath => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDSoulessenceTable, TDSoulessence, int>.GetInstance().GetVString(rowOffset, 10));

	public string[] cgPath => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDSoulessenceTable, TDSoulessence, int>.GetInstance().GetVString(rowOffset, 11));

	public string[] uiPath => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDSoulessenceTable, TDSoulessence, int>.GetInstance().GetVString(rowOffset, 12));

	public LangString desc => Singleton<TableMgr>.Instance.GetLangStr("soulessence", TDBaseTable<TDSoulessenceTable, TDSoulessence, int>.GetInstance().GetVString(rowOffset, 13));

	public string[] video => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDSoulessenceTable, TDSoulessence, int>.GetInstance().GetVString(rowOffset, 14));

	public string videoSound => TDBaseTable<TDSoulessenceTable, TDSoulessence, int>.GetInstance().GetVString(rowOffset, 15).value;

	public VString videoSoundVStr => TDBaseTable<TDSoulessenceTable, TDSoulessence, int>.GetInstance().GetVString(rowOffset, 15);

	public string animationSound => TDBaseTable<TDSoulessenceTable, TDSoulessence, int>.GetInstance().GetVString(rowOffset, 16).value;

	public VString animationSoundVStr => TDBaseTable<TDSoulessenceTable, TDSoulessence, int>.GetInstance().GetVString(rowOffset, 16);

	public string animationBgm => TDBaseTable<TDSoulessenceTable, TDSoulessence, int>.GetInstance().GetVString(rowOffset, 17).value;

	public VString animationBgmVStr => TDBaseTable<TDSoulessenceTable, TDSoulessence, int>.GetInstance().GetVString(rowOffset, 17);

	public int task => TDBaseTable<TDSoulessenceTable, TDSoulessence, int>.GetInstance().GetInt(rowOffset, 18);

	public int story => TDBaseTable<TDSoulessenceTable, TDSoulessence, int>.GetInstance().GetInt(rowOffset, 19);

	public string storyLock => TDBaseTable<TDSoulessenceTable, TDSoulessence, int>.GetInstance().GetVString(rowOffset, 20).value;

	public VString storyLockVStr => TDBaseTable<TDSoulessenceTable, TDSoulessence, int>.GetInstance().GetVString(rowOffset, 20);

	public int isValid => TDBaseTable<TDSoulessenceTable, TDSoulessence, int>.GetInstance().GetInt(rowOffset, 21);

	public int handbooksoulessence => TDBaseTable<TDSoulessenceTable, TDSoulessence, int>.GetInstance().GetInt(rowOffset, 22);

	public string decomposed => TDBaseTable<TDSoulessenceTable, TDSoulessence, int>.GetInstance().GetVString(rowOffset, 23).value;

	public VString decomposedVStr => TDBaseTable<TDSoulessenceTable, TDSoulessence, int>.GetInstance().GetVString(rowOffset, 23);

	public List<int> way => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDSoulessenceTable, TDSoulessence, int>.GetInstance().GetVString(rowOffset, 24));

	public List<LangString> wayDesc => Singleton<TableMgr>.Instance.GetListLangStr("soulessence", TDBaseTable<TDSoulessenceTable, TDSoulessence, int>.GetInstance().GetVString(rowOffset, 25));

	public string[] soulessenceSelectPic => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDSoulessenceTable, TDSoulessence, int>.GetInstance().GetVString(rowOffset, 26));

	public string offsetZoom => TDBaseTable<TDSoulessenceTable, TDSoulessence, int>.GetInstance().GetVString(rowOffset, 27).value;

	public VString offsetZoomVStr => TDBaseTable<TDSoulessenceTable, TDSoulessence, int>.GetInstance().GetVString(rowOffset, 27);

	public int libraryseries => TDBaseTable<TDSoulessenceTable, TDSoulessence, int>.GetInstance().GetInt(rowOffset, 28);

	public List<int> GetWayList()
	{
		return ReviewModeTableHelper.GetIntList(9, "way", way);
	}

	public List<LangString> GetWayDescList()
	{
		return ReviewModeTableHelper.GetLangList(9, "wayDesc", wayDesc);
	}

	public static bool operator ==(TDSoulessence left, TDSoulessence right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDSoulessence left, TDSoulessence right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDSoulessence? left, TDSoulessence? right)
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

	public static bool operator !=(TDSoulessence? left, TDSoulessence? right)
	{
		return !(left == right);
	}
}
