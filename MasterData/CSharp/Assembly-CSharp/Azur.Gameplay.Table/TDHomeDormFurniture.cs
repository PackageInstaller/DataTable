using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDHomeDormFurniture
{
	public int rowOffset;

	public int id => TDBaseTable<TDHomeDormFurnitureTable, TDHomeDormFurniture, int>.GetInstance().GetInt(rowOffset, 0);

	public LangString name => Singleton<TableMgr>.Instance.GetLangStr("home_dorm_furniture", TDBaseTable<TDHomeDormFurnitureTable, TDHomeDormFurniture, int>.GetInstance().GetVString(rowOffset, 1));

	public int heroId => TDBaseTable<TDHomeDormFurnitureTable, TDHomeDormFurniture, int>.GetInstance().GetInt(rowOffset, 2);

	public bool isLookatOpen => TDBaseTable<TDHomeDormFurnitureTable, TDHomeDormFurniture, int>.GetInstance().GetBool(rowOffset, 3);

	public bool isFurniture => TDBaseTable<TDHomeDormFurnitureTable, TDHomeDormFurniture, int>.GetInstance().GetBool(rowOffset, 4);

	public string[] shopIcon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDHomeDormFurnitureTable, TDHomeDormFurniture, int>.GetInstance().GetVString(rowOffset, 5));

	public string[] shopPic => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDHomeDormFurnitureTable, TDHomeDormFurniture, int>.GetInstance().GetVString(rowOffset, 6));

	public int objId => TDBaseTable<TDHomeDormFurnitureTable, TDHomeDormFurniture, int>.GetInstance().GetInt(rowOffset, 7);

	public string interactIdleAnimateName => TDBaseTable<TDHomeDormFurnitureTable, TDHomeDormFurniture, int>.GetInstance().GetVString(rowOffset, 8).value;

	public VString interactIdleAnimateNameVStr => TDBaseTable<TDHomeDormFurnitureTable, TDHomeDormFurniture, int>.GetInstance().GetVString(rowOffset, 8);

	public string furnitureMontageName => TDBaseTable<TDHomeDormFurnitureTable, TDHomeDormFurniture, int>.GetInstance().GetVString(rowOffset, 9).value;

	public VString furnitureMontageNameVStr => TDBaseTable<TDHomeDormFurnitureTable, TDHomeDormFurniture, int>.GetInstance().GetVString(rowOffset, 9);

	public List<float> interactPos => Singleton<TableMgr>.Instance.GetListFloat(TDBaseTable<TDHomeDormFurnitureTable, TDHomeDormFurniture, int>.GetInstance().GetVString(rowOffset, 10));

	public List<float> pos => Singleton<TableMgr>.Instance.GetListFloat(TDBaseTable<TDHomeDormFurnitureTable, TDHomeDormFurniture, int>.GetInstance().GetVString(rowOffset, 11));

	public List<int> cameraId => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDHomeDormFurnitureTable, TDHomeDormFurniture, int>.GetInstance().GetVString(rowOffset, 12));

	public int interactWeight => TDBaseTable<TDHomeDormFurnitureTable, TDHomeDormFurniture, int>.GetInstance().GetInt(rowOffset, 13);

	public int value => TDBaseTable<TDHomeDormFurnitureTable, TDHomeDormFurniture, int>.GetInstance().GetInt(rowOffset, 14);

	public int type => TDBaseTable<TDHomeDormFurnitureTable, TDHomeDormFurniture, int>.GetInstance().GetInt(rowOffset, 15);

	public int defaultFragId => TDBaseTable<TDHomeDormFurnitureTable, TDHomeDormFurniture, int>.GetInstance().GetInt(rowOffset, 16);

	public int worldFragId => TDBaseTable<TDHomeDormFurnitureTable, TDHomeDormFurniture, int>.GetInstance().GetInt(rowOffset, 17);

	public int editorId => TDBaseTable<TDHomeDormFurnitureTable, TDHomeDormFurniture, int>.GetInstance().GetInt(rowOffset, 18);

	public List<int> interactPoint => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDHomeDormFurnitureTable, TDHomeDormFurniture, int>.GetInstance().GetVString(rowOffset, 19));

	public int sceneId => TDBaseTable<TDHomeDormFurnitureTable, TDHomeDormFurniture, int>.GetInstance().GetInt(rowOffset, 20);

	public List<int> GetFurnitureCameraConfigIdList()
	{
		return cameraId;
	}

	public string GetFurnitureObjResourcePath()
	{
		TDHomeObject data = TDBaseTable<TDHomeObjectTable, TDHomeObject, int>.GetData(objId);
		if (data == null)
		{
			return null;
		}
		return data.GetObjResource();
	}

	public static bool operator ==(TDHomeDormFurniture left, TDHomeDormFurniture right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDHomeDormFurniture left, TDHomeDormFurniture right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDHomeDormFurniture? left, TDHomeDormFurniture? right)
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

	public static bool operator !=(TDHomeDormFurniture? left, TDHomeDormFurniture? right)
	{
		return !(left == right);
	}
}
