using System;
using System.Collections.Generic;

namespace IQIGame.Onigao.GamePlay;

[Serializable]
public sealed class HomeLandLocalSaveData
{
	public int lastUpdateTime;

	public Dictionary<int, HomeLandEntityData> entityDatas = new Dictionary<int, HomeLandEntityData>();

	public Dictionary<int, HomeLandNpcData> npcDatas = new Dictionary<int, HomeLandNpcData>();

	public Dictionary<int, HomeLandFloorTileData> floorTileDatas = new Dictionary<int, HomeLandFloorTileData>();
}
