using System.Collections.Generic;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDHomeBuildingHomecollection
{
	public int rowOffset;

	public int id => TDBaseTable<TDHomeBuildingHomecollectionTable, TDHomeBuildingHomecollection, int>.GetInstance().GetInt(rowOffset, 0);

	public int groupId => TDBaseTable<TDHomeBuildingHomecollectionTable, TDHomeBuildingHomecollection, int>.GetInstance().GetInt(rowOffset, 1);

	public int petCapacity => TDBaseTable<TDHomeBuildingHomecollectionTable, TDHomeBuildingHomecollection, int>.GetInstance().GetInt(rowOffset, 2);

	public List<int> petSize => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDHomeBuildingHomecollectionTable, TDHomeBuildingHomecollection, int>.GetInstance().GetVString(rowOffset, 3));

	public bool isNeedPet => TDBaseTable<TDHomeBuildingHomecollectionTable, TDHomeBuildingHomecollection, int>.GetInstance().GetBool(rowOffset, 4);

	public int frameTexture => TDBaseTable<TDHomeBuildingHomecollectionTable, TDHomeBuildingHomecollection, int>.GetInstance().GetInt(rowOffset, 5);

	public string[] pixelIcon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDHomeBuildingHomecollectionTable, TDHomeBuildingHomecollection, int>.GetInstance().GetVString(rowOffset, 6));

	public List<int> time => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDHomeBuildingHomecollectionTable, TDHomeBuildingHomecollection, int>.GetInstance().GetVString(rowOffset, 7));

	public int revenuetime => TDBaseTable<TDHomeBuildingHomecollectionTable, TDHomeBuildingHomecollection, int>.GetInstance().GetInt(rowOffset, 8);

	public string[] miniIcon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDHomeBuildingHomecollectionTable, TDHomeBuildingHomecollection, int>.GetInstance().GetVString(rowOffset, 9));

	public string[] icon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDHomeBuildingHomecollectionTable, TDHomeBuildingHomecollection, int>.GetInstance().GetVString(rowOffset, 10));

	public LangString name => Singleton<TableMgr>.Instance.GetLangStr("home_building_homecollection", TDBaseTable<TDHomeBuildingHomecollectionTable, TDHomeBuildingHomecollection, int>.GetInstance().GetVString(rowOffset, 11));

	public int laborType => TDBaseTable<TDHomeBuildingHomecollectionTable, TDHomeBuildingHomecollection, int>.GetInstance().GetInt(rowOffset, 12);

	public List<int> planID => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDHomeBuildingHomecollectionTable, TDHomeBuildingHomecollection, int>.GetInstance().GetVString(rowOffset, 13));

	public List<float> productsTimeMutiple => Singleton<TableMgr>.Instance.GetListFloat(TDBaseTable<TDHomeBuildingHomecollectionTable, TDHomeBuildingHomecollection, int>.GetInstance().GetVString(rowOffset, 14));

	public int type => TDBaseTable<TDHomeBuildingHomecollectionTable, TDHomeBuildingHomecollection, int>.GetInstance().GetInt(rowOffset, 15);

	public List<float> petPosition => Singleton<TableMgr>.Instance.GetListFloat(TDBaseTable<TDHomeBuildingHomecollectionTable, TDHomeBuildingHomecollection, int>.GetInstance().GetVString(rowOffset, 16));

	public List<float> petRotation => Singleton<TableMgr>.Instance.GetListFloat(TDBaseTable<TDHomeBuildingHomecollectionTable, TDHomeBuildingHomecollection, int>.GetInstance().GetVString(rowOffset, 17));

	public float cameraDistance => TDBaseTable<TDHomeBuildingHomecollectionTable, TDHomeBuildingHomecollection, int>.GetInstance().GetFloat(rowOffset, 18);

	public float cameraVerticalAngle => TDBaseTable<TDHomeBuildingHomecollectionTable, TDHomeBuildingHomecollection, int>.GetInstance().GetFloat(rowOffset, 19);

	public float cameraHorizontalAngle => TDBaseTable<TDHomeBuildingHomecollectionTable, TDHomeBuildingHomecollection, int>.GetInstance().GetFloat(rowOffset, 20);

	public List<float> objectOffset => Singleton<TableMgr>.Instance.GetListFloat(TDBaseTable<TDHomeBuildingHomecollectionTable, TDHomeBuildingHomecollection, int>.GetInstance().GetVString(rowOffset, 21));

	public int storageMax => TDBaseTable<TDHomeBuildingHomecollectionTable, TDHomeBuildingHomecollection, int>.GetInstance().GetInt(rowOffset, 22);

	public List<string> decoration => Singleton<TableMgr>.Instance.GetListStr(TDBaseTable<TDHomeBuildingHomecollectionTable, TDHomeBuildingHomecollection, int>.GetInstance().GetVString(rowOffset, 23));

	public int collectionlimit => TDBaseTable<TDHomeBuildingHomecollectionTable, TDHomeBuildingHomecollection, int>.GetInstance().GetInt(rowOffset, 24);

	public int collectionlatticelimit => TDBaseTable<TDHomeBuildingHomecollectionTable, TDHomeBuildingHomecollection, int>.GetInstance().GetInt(rowOffset, 25);

	public List<int> collectiontype => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDHomeBuildingHomecollectionTable, TDHomeBuildingHomecollection, int>.GetInstance().GetVString(rowOffset, 26));

	public static bool operator ==(TDHomeBuildingHomecollection left, TDHomeBuildingHomecollection right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDHomeBuildingHomecollection left, TDHomeBuildingHomecollection right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDHomeBuildingHomecollection? left, TDHomeBuildingHomecollection? right)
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

	public static bool operator !=(TDHomeBuildingHomecollection? left, TDHomeBuildingHomecollection? right)
	{
		return !(left == right);
	}
}
