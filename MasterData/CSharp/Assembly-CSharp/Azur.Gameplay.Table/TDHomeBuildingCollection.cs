using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDHomeBuildingCollection
{
	public int rowOffset;

	public int id => TDBaseTable<TDHomeBuildingCollectionTable, TDHomeBuildingCollection, int>.GetInstance().GetInt(rowOffset, 0);

	public int level => TDBaseTable<TDHomeBuildingCollectionTable, TDHomeBuildingCollection, int>.GetInstance().GetInt(rowOffset, 1);

	public int groupId => TDBaseTable<TDHomeBuildingCollectionTable, TDHomeBuildingCollection, int>.GetInstance().GetInt(rowOffset, 2);

	public int petCapacity => TDBaseTable<TDHomeBuildingCollectionTable, TDHomeBuildingCollection, int>.GetInstance().GetInt(rowOffset, 3);

	public int frameTexture => TDBaseTable<TDHomeBuildingCollectionTable, TDHomeBuildingCollection, int>.GetInstance().GetInt(rowOffset, 4);

	public List<int> buffParamsId => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDHomeBuildingCollectionTable, TDHomeBuildingCollection, int>.GetInstance().GetVString(rowOffset, 5));

	public string[] pixelIcon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDHomeBuildingCollectionTable, TDHomeBuildingCollection, int>.GetInstance().GetVString(rowOffset, 6));

	public string[] miniIcon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDHomeBuildingCollectionTable, TDHomeBuildingCollection, int>.GetInstance().GetVString(rowOffset, 7));

	public string[] icon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDHomeBuildingCollectionTable, TDHomeBuildingCollection, int>.GetInstance().GetVString(rowOffset, 8));

	public LangString name => Singleton<TableMgr>.Instance.GetLangStr("home_building_collection", TDBaseTable<TDHomeBuildingCollectionTable, TDHomeBuildingCollection, int>.GetInstance().GetVString(rowOffset, 9));

	public List<LangString> upgradeDesc => Singleton<TableMgr>.Instance.GetListLangStr("home_building_collection", TDBaseTable<TDHomeBuildingCollectionTable, TDHomeBuildingCollection, int>.GetInstance().GetVString(rowOffset, 10));

	public string upgradeCondition => TDBaseTable<TDHomeBuildingCollectionTable, TDHomeBuildingCollection, int>.GetInstance().GetVString(rowOffset, 11).value;

	public VString upgradeConditionVStr => TDBaseTable<TDHomeBuildingCollectionTable, TDHomeBuildingCollection, int>.GetInstance().GetVString(rowOffset, 11);

	public Dictionary<int, int> technologyExp => Singleton<TableMgr>.Instance.GetIntIntDict(TDBaseTable<TDHomeBuildingCollectionTable, TDHomeBuildingCollection, int>.GetInstance().GetVString(rowOffset, 12));

	public string material => TDBaseTable<TDHomeBuildingCollectionTable, TDHomeBuildingCollection, int>.GetInstance().GetVString(rowOffset, 13).value;

	public VString materialVStr => TDBaseTable<TDHomeBuildingCollectionTable, TDHomeBuildingCollection, int>.GetInstance().GetVString(rowOffset, 13);

	public int type => TDBaseTable<TDHomeBuildingCollectionTable, TDHomeBuildingCollection, int>.GetInstance().GetInt(rowOffset, 14);

	public float cameraDistance => TDBaseTable<TDHomeBuildingCollectionTable, TDHomeBuildingCollection, int>.GetInstance().GetFloat(rowOffset, 15);

	public float cameraVerticalAngle => TDBaseTable<TDHomeBuildingCollectionTable, TDHomeBuildingCollection, int>.GetInstance().GetFloat(rowOffset, 16);

	public float cameraHorizontalAngle => TDBaseTable<TDHomeBuildingCollectionTable, TDHomeBuildingCollection, int>.GetInstance().GetFloat(rowOffset, 17);

	public List<float> objectOffset => Singleton<TableMgr>.Instance.GetListFloat(TDBaseTable<TDHomeBuildingCollectionTable, TDHomeBuildingCollection, int>.GetInstance().GetVString(rowOffset, 18));

	public List<string> decoration => Singleton<TableMgr>.Instance.GetListStr(TDBaseTable<TDHomeBuildingCollectionTable, TDHomeBuildingCollection, int>.GetInstance().GetVString(rowOffset, 19));

	public static bool operator ==(TDHomeBuildingCollection left, TDHomeBuildingCollection right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDHomeBuildingCollection left, TDHomeBuildingCollection right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDHomeBuildingCollection? left, TDHomeBuildingCollection? right)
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

	public static bool operator !=(TDHomeBuildingCollection? left, TDHomeBuildingCollection? right)
	{
		return !(left == right);
	}
}
