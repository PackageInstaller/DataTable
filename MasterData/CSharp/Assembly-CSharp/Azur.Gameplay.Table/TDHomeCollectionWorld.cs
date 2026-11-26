using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDHomeCollectionWorld
{
	public int rowOffset;

	public int id => TDBaseTable<TDHomeCollectionWorldTable, TDHomeCollectionWorld, int>.GetInstance().GetInt(rowOffset, 0);

	public int domainId => TDBaseTable<TDHomeCollectionWorldTable, TDHomeCollectionWorld, int>.GetInstance().GetInt(rowOffset, 1);

	public int type => TDBaseTable<TDHomeCollectionWorldTable, TDHomeCollectionWorld, int>.GetInstance().GetInt(rowOffset, 2);

	public LangString name => Singleton<TableMgr>.Instance.GetLangStr("home_collection_world", TDBaseTable<TDHomeCollectionWorldTable, TDHomeCollectionWorld, int>.GetInstance().GetVString(rowOffset, 3));

	public int worldMapObjectUnfixed => TDBaseTable<TDHomeCollectionWorldTable, TDHomeCollectionWorld, int>.GetInstance().GetInt(rowOffset, 4);

	public List<List<int>> worldMapObjectFixed => Singleton<TableMgr>.Instance.GetListListInt(TDBaseTable<TDHomeCollectionWorldTable, TDHomeCollectionWorld, int>.GetInstance().GetVString(rowOffset, 5));

	public int groupId => TDBaseTable<TDHomeCollectionWorldTable, TDHomeCollectionWorld, int>.GetInstance().GetInt(rowOffset, 6);

	public int sort => TDBaseTable<TDHomeCollectionWorldTable, TDHomeCollectionWorld, int>.GetInstance().GetInt(rowOffset, 7);

	public string[] pixelIcon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDHomeCollectionWorldTable, TDHomeCollectionWorld, int>.GetInstance().GetVString(rowOffset, 8));

	public string[] idleIcon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDHomeCollectionWorldTable, TDHomeCollectionWorld, int>.GetInstance().GetVString(rowOffset, 9));

	public string[] workingIcon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDHomeCollectionWorldTable, TDHomeCollectionWorld, int>.GetInstance().GetVString(rowOffset, 10));

	public float cameraDistance => TDBaseTable<TDHomeCollectionWorldTable, TDHomeCollectionWorld, int>.GetInstance().GetFloat(rowOffset, 11);

	public float cameraVerticalAngle => TDBaseTable<TDHomeCollectionWorldTable, TDHomeCollectionWorld, int>.GetInstance().GetFloat(rowOffset, 12);

	public float cameraHorizontalAngle => TDBaseTable<TDHomeCollectionWorldTable, TDHomeCollectionWorld, int>.GetInstance().GetFloat(rowOffset, 13);

	public List<float> objectOffset => Singleton<TableMgr>.Instance.GetListFloat(TDBaseTable<TDHomeCollectionWorldTable, TDHomeCollectionWorld, int>.GetInstance().GetVString(rowOffset, 14));

	public int collectionType => TDBaseTable<TDHomeCollectionWorldTable, TDHomeCollectionWorld, int>.GetInstance().GetInt(rowOffset, 15);

	public LangString localName => Singleton<TableMgr>.Instance.GetLangStr("home_collection_world", TDBaseTable<TDHomeCollectionWorldTable, TDHomeCollectionWorld, int>.GetInstance().GetVString(rowOffset, 16));

	public string[] controlbenchShow => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDHomeCollectionWorldTable, TDHomeCollectionWorld, int>.GetInstance().GetVString(rowOffset, 17));

	public string buildSound => TDBaseTable<TDHomeCollectionWorldTable, TDHomeCollectionWorld, int>.GetInstance().GetVString(rowOffset, 18).value;

	public VString buildSoundVStr => TDBaseTable<TDHomeCollectionWorldTable, TDHomeCollectionWorld, int>.GetInstance().GetVString(rowOffset, 18);

	public string[] elementalaltarEffect => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDHomeCollectionWorldTable, TDHomeCollectionWorld, int>.GetInstance().GetVString(rowOffset, 19));

	public List<int> effectPos => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDHomeCollectionWorldTable, TDHomeCollectionWorld, int>.GetInstance().GetVString(rowOffset, 20));

	public List<int> worldMapId => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDHomeCollectionWorldTable, TDHomeCollectionWorld, int>.GetInstance().GetVString(rowOffset, 21));

	public string customBuildingCover => TDBaseTable<TDHomeCollectionWorldTable, TDHomeCollectionWorld, int>.GetInstance().GetVString(rowOffset, 22).value;

	public VString customBuildingCoverVStr => TDBaseTable<TDHomeCollectionWorldTable, TDHomeCollectionWorld, int>.GetInstance().GetVString(rowOffset, 22);

	public int areaID => TDBaseTable<TDHomeCollectionWorldTable, TDHomeCollectionWorld, int>.GetInstance().GetInt(rowOffset, 23);

	public static bool operator ==(TDHomeCollectionWorld left, TDHomeCollectionWorld right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDHomeCollectionWorld left, TDHomeCollectionWorld right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDHomeCollectionWorld? left, TDHomeCollectionWorld? right)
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

	public static bool operator !=(TDHomeCollectionWorld? left, TDHomeCollectionWorld? right)
	{
		return !(left == right);
	}
}
