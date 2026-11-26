using System.Collections.Generic;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;
using Lens.Gameplay.Modules.BigWorld.Config.Base;
using UnityEngine;

namespace Azur.Gameplay.Table;

public struct TDKiboDuelMap
{
	public int rowOffset;

	public int id => TDBaseTable<TDKiboDuelMapTable, TDKiboDuelMap, int>.GetInstance().GetInt(rowOffset, 0);

	public int art => TDBaseTable<TDKiboDuelMapTable, TDKiboDuelMap, int>.GetInstance().GetInt(rowOffset, 1);

	public int prefabID => TDBaseTable<TDKiboDuelMapTable, TDKiboDuelMap, int>.GetInstance().GetInt(rowOffset, 2);

	public int mapMode => TDBaseTable<TDKiboDuelMapTable, TDKiboDuelMap, int>.GetInstance().GetInt(rowOffset, 3);

	public int worldAreaId => TDBaseTable<TDKiboDuelMapTable, TDKiboDuelMap, int>.GetInstance().GetInt(rowOffset, 4);

	public LangString name => Singleton<TableMgr>.Instance.GetLangStr("kibo_duel_map", TDBaseTable<TDKiboDuelMapTable, TDKiboDuelMap, int>.GetInstance().GetVString(rowOffset, 5));

	public string[] mapPic => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDKiboDuelMapTable, TDKiboDuelMap, int>.GetInstance().GetVString(rowOffset, 6));

	public List<float> npcPos => Singleton<TableMgr>.Instance.GetListFloat(TDBaseTable<TDKiboDuelMapTable, TDKiboDuelMap, int>.GetInstance().GetVString(rowOffset, 7));

	public int worldBorthPos => TDBaseTable<TDKiboDuelMapTable, TDKiboDuelMap, int>.GetInstance().GetInt(rowOffset, 8);

	public int worldBorthPos2 => TDBaseTable<TDKiboDuelMapTable, TDKiboDuelMap, int>.GetInstance().GetInt(rowOffset, 9);

	public List<int> summonPos1 => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDKiboDuelMapTable, TDKiboDuelMap, int>.GetInstance().GetVString(rowOffset, 10));

	public List<int> summonPos2 => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDKiboDuelMapTable, TDKiboDuelMap, int>.GetInstance().GetVString(rowOffset, 11));

	public List<int> nestBorthPos1 => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDKiboDuelMapTable, TDKiboDuelMap, int>.GetInstance().GetVString(rowOffset, 12));

	public List<int> nestBorthPos2 => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDKiboDuelMapTable, TDKiboDuelMap, int>.GetInstance().GetVString(rowOffset, 13));

	public List<int> nestBorthPos3 => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDKiboDuelMapTable, TDKiboDuelMap, int>.GetInstance().GetVString(rowOffset, 14));

	public List<int> worldBossBorthPos => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDKiboDuelMapTable, TDKiboDuelMap, int>.GetInstance().GetVString(rowOffset, 15));

	public List<List<int>> kiboTower => Singleton<TableMgr>.Instance.GetListListInt(TDBaseTable<TDKiboDuelMapTable, TDKiboDuelMap, int>.GetInstance().GetVString(rowOffset, 16));

	public int neutralArea => TDBaseTable<TDKiboDuelMapTable, TDKiboDuelMap, int>.GetInstance().GetInt(rowOffset, 17);

	public List<string> duelArea => Singleton<TableMgr>.Instance.GetListStr(TDBaseTable<TDKiboDuelMapTable, TDKiboDuelMap, int>.GetInstance().GetVString(rowOffset, 18));

	public int collisionID => TDBaseTable<TDKiboDuelMapTable, TDKiboDuelMap, int>.GetInstance().GetInt(rowOffset, 19);

	public List<List<int>> duelPosGroup => Singleton<TableMgr>.Instance.GetListListInt(TDBaseTable<TDKiboDuelMapTable, TDKiboDuelMap, int>.GetInstance().GetVString(rowOffset, 20));

	public List<float> movePointBlue => Singleton<TableMgr>.Instance.GetListFloat(TDBaseTable<TDKiboDuelMapTable, TDKiboDuelMap, int>.GetInstance().GetVString(rowOffset, 21));

	public List<float> movePointRed => Singleton<TableMgr>.Instance.GetListFloat(TDBaseTable<TDKiboDuelMapTable, TDKiboDuelMap, int>.GetInstance().GetVString(rowOffset, 22));

	public int movePointWidth => TDBaseTable<TDKiboDuelMapTable, TDKiboDuelMap, int>.GetInstance().GetInt(rowOffset, 23);

	public int duelStartStoryID => TDBaseTable<TDKiboDuelMapTable, TDKiboDuelMap, int>.GetInstance().GetInt(rowOffset, 24);

	public int kiboEnterStoryID => TDBaseTable<TDKiboDuelMapTable, TDKiboDuelMap, int>.GetInstance().GetInt(rowOffset, 25);

	public int duelEndStoryID => TDBaseTable<TDKiboDuelMapTable, TDKiboDuelMap, int>.GetInstance().GetInt(rowOffset, 26);

	public float cameraOrbitalLowRadius => TDBaseTable<TDKiboDuelMapTable, TDKiboDuelMap, int>.GetInstance().GetFloat(rowOffset, 27);

	public float cameraOrbitalHighRadius => TDBaseTable<TDKiboDuelMapTable, TDKiboDuelMap, int>.GetInstance().GetFloat(rowOffset, 28);

	public float cameraLowLookAtOffset => TDBaseTable<TDKiboDuelMapTable, TDKiboDuelMap, int>.GetInstance().GetFloat(rowOffset, 29);

	public float cameraHighLookAtOffset => TDBaseTable<TDKiboDuelMapTable, TDKiboDuelMap, int>.GetInstance().GetFloat(rowOffset, 30);

	public float cameraOriginHeight => TDBaseTable<TDKiboDuelMapTable, TDKiboDuelMap, int>.GetInstance().GetFloat(rowOffset, 31);

	public float cameraOriginRotate => TDBaseTable<TDKiboDuelMapTable, TDKiboDuelMap, int>.GetInstance().GetFloat(rowOffset, 32);

	public float cameraOriginScale => TDBaseTable<TDKiboDuelMapTable, TDKiboDuelMap, int>.GetInstance().GetFloat(rowOffset, 33);

	public float cameraBestHeight => TDBaseTable<TDKiboDuelMapTable, TDKiboDuelMap, int>.GetInstance().GetFloat(rowOffset, 34);

	public float cameraBestRotate => TDBaseTable<TDKiboDuelMapTable, TDKiboDuelMap, int>.GetInstance().GetFloat(rowOffset, 35);

	public float cameraBestScale => TDBaseTable<TDKiboDuelMapTable, TDKiboDuelMap, int>.GetInstance().GetFloat(rowOffset, 36);

	public float cameraMaxHeight => TDBaseTable<TDKiboDuelMapTable, TDKiboDuelMap, int>.GetInstance().GetFloat(rowOffset, 37);

	public float cameraMinHeight => TDBaseTable<TDKiboDuelMapTable, TDKiboDuelMap, int>.GetInstance().GetFloat(rowOffset, 38);

	public float cameraMaxHeightAngle => TDBaseTable<TDKiboDuelMapTable, TDKiboDuelMap, int>.GetInstance().GetFloat(rowOffset, 39);

	public float cameraMinHeightAngle => TDBaseTable<TDKiboDuelMapTable, TDKiboDuelMap, int>.GetInstance().GetFloat(rowOffset, 40);

	public float cameraAngleY => TDBaseTable<TDKiboDuelMapTable, TDKiboDuelMap, int>.GetInstance().GetFloat(rowOffset, 41);

	public float cameraAnglePlane => TDBaseTable<TDKiboDuelMapTable, TDKiboDuelMap, int>.GetInstance().GetFloat(rowOffset, 42);

	public float cameraScaleSpeed => TDBaseTable<TDKiboDuelMapTable, TDKiboDuelMap, int>.GetInstance().GetFloat(rowOffset, 43);

	public float cameraFov => TDBaseTable<TDKiboDuelMapTable, TDKiboDuelMap, int>.GetInstance().GetFloat(rowOffset, 44);

	public float cameraProtectDisX => TDBaseTable<TDKiboDuelMapTable, TDKiboDuelMap, int>.GetInstance().GetFloat(rowOffset, 45);

	public float cameraProtectDisZ => TDBaseTable<TDKiboDuelMapTable, TDKiboDuelMap, int>.GetInstance().GetFloat(rowOffset, 46);

	public List<float> cameraMovement => Singleton<TableMgr>.Instance.GetListFloat(TDBaseTable<TDKiboDuelMapTable, TDKiboDuelMap, int>.GetInstance().GetVString(rowOffset, 47));

	public Vector3 GetNpcPos()
	{
		return npcPos.ToVec3();
	}

	public Vector3 GetPointBlue()
	{
		return movePointBlue.ToVec3();
	}

	public Vector3 GetPointRed()
	{
		return movePointRed.ToVec3();
	}

	public List<List<int>> GetTowerParamList()
	{
		return kiboTower;
	}

	public Vector3 GetDuelScale()
	{
		return duelArea.ToVec3();
	}

	public List<List<int>> GetPosGroupParam()
	{
		return duelPosGroup;
	}

	public static bool operator ==(TDKiboDuelMap left, TDKiboDuelMap right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDKiboDuelMap left, TDKiboDuelMap right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDKiboDuelMap? left, TDKiboDuelMap? right)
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

	public static bool operator !=(TDKiboDuelMap? left, TDKiboDuelMap? right)
	{
		return !(left == right);
	}
}
