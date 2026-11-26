using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDKiboDuelMapTable : TDBaseTable<TDKiboDuelMapTable, TDKiboDuelMap, int>
{
	protected override string tableName => "kibo_duel_map";

	protected override string fingerprint => "b40ede2de96b7ccada4c000652e829fd";

	protected override void ClearExtend()
	{
	}

	protected override TDKiboDuelMap OnGenData(TDKiboDuelMap data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(48)
		{
			{ "id", 0 },
			{ "art", 1 },
			{ "prefabID", 2 },
			{ "mapMode", 3 },
			{ "worldAreaId", 4 },
			{ "name", 5 },
			{ "mapPic", 6 },
			{ "npcPos", 7 },
			{ "worldBorthPos", 8 },
			{ "worldBorthPos2", 9 },
			{ "SummonPos1", 10 },
			{ "SummonPos2", 11 },
			{ "nestBorthPos1", 12 },
			{ "nestBorthPos2", 13 },
			{ "nestBorthPos3", 14 },
			{ "worldBossBorthPos", 15 },
			{ "kiboTower", 16 },
			{ "neutralArea", 17 },
			{ "duelArea", 18 },
			{ "collisionID", 19 },
			{ "duelPosGroup", 20 },
			{ "MovePointBlue", 21 },
			{ "MovePointRed", 22 },
			{ "MovePointWidth", 23 },
			{ "DuelStartStoryID", 24 },
			{ "KiboEnterStoryID", 25 },
			{ "DuelEndStoryID", 26 },
			{ "cameraOrbitalLowRadius", 27 },
			{ "cameraOrbitalHighRadius", 28 },
			{ "CameraLowLookAtOffset", 29 },
			{ "CameraHighLookAtOffset", 30 },
			{ "cameraOriginHeight", 31 },
			{ "cameraOriginRotate", 32 },
			{ "cameraOriginScale", 33 },
			{ "cameraBestHeight", 34 },
			{ "cameraBestRotate", 35 },
			{ "cameraBestScale", 36 },
			{ "cameraMaxHeight", 37 },
			{ "cameraMinHeight", 38 },
			{ "cameraMaxHeightAngle", 39 },
			{ "cameraMinHeightAngle", 40 },
			{ "cameraAngleY", 41 },
			{ "cameraAnglePlane", 42 },
			{ "cameraScaleSpeed", 43 },
			{ "cameraFov", 44 },
			{ "cameraProtectDisX", 45 },
			{ "cameraProtectDisZ", 46 },
			{ "cameraMovement", 47 }
		};
	}
}
