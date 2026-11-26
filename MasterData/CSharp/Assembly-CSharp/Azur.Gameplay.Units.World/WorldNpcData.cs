using System.Collections.Generic;
using System.Linq;
using Azur.Gameplay.Table;
using Gameplay.World.DensityLevelMarker.Runtime;
using Lens.Framework;
using ProximaWebSocketSharp;
using UnityEngine;

namespace Azur.Gameplay.Units.World;

public class WorldNpcData : IClass
{
	private int WorldmapTemplateId;

	public int WorldMapId { get; private set; }

	public bool IsSTPRelated { get; private set; }

	public bool AlwaysShow { get; private set; }

	public Vector3 WorldMapPos { get; private set; }

	public Quaternion WorldMapRot { get; private set; }

	public int RandomBornPathId { get; private set; }

	public DensityLevelMarkerData.EDensityLevel ConfigDensityLevel { get; private set; }

	public bool CancelForceOnGround { get; private set; }

	public int AOISId { get; private set; }

	public bool IsBrief { get; private set; }

	public WorldNpc Unit { get; private set; }

	public Vector3 SpawnPosition { get; private set; }

	public Quaternion SpawnRotation { get; private set; }

	public DensityLevelMarkerData.EDensityLevel FinalDensityLevel { get; private set; }

	public bool HasCreateUnit => Unit != null;

	public bool HasCreatedAOIItem => AOISId != -1;

	public bool IsRandomBornPathIdValid => RandomBornPathId != -1;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void Init(int worldMapId, TDWorldmap tableData, DensityLevelMarkerData.EDensityLevel densityLevel)
	{
		OnReset();
		WorldMapId = worldMapId;
		if (tableData != null)
		{
			IReadOnlyList<int> getCommonTagList = tableData.GetCommonTagList;
			IsSTPRelated = getCommonTagList.Contains(9999);
			AlwaysShow = tableData.AlwaysShow;
			WorldMapPos = tableData.Position;
			WorldMapRot = tableData.Rotation;
			string expandParam = tableData.GetExpandParam("randomBornPos");
			if (!expandParam.IsNullOrEmpty() && int.TryParse(expandParam, out var result))
			{
				RandomBornPathId = result;
			}
			CancelForceOnGround = tableData.GetExpandParam("cancelForceOnGround") == "1";
		}
		ConfigDensityLevel = densityLevel;
	}

	public void OnReset()
	{
		WorldMapId = -1;
		IsBrief = true;
		AlwaysShow = false;
		IsSTPRelated = false;
		AOISId = -1;
		Unit = null;
		ConfigDensityLevel = DensityLevelMarkerData.EDensityLevel.Invalid;
		FinalDensityLevel = DensityLevelMarkerData.EDensityLevel.Invalid;
		SpawnPosition = Vector3.negativeInfinity;
		WorldMapPos = Vector3.negativeInfinity;
		WorldMapRot = Quaternion.identity;
		SpawnRotation = Quaternion.identity;
		RandomBornPathId = -1;
		CancelForceOnGround = false;
	}

	public void SetAOISId(int aoisId)
	{
		AOISId = aoisId;
	}

	public void SetIsBrief(bool isBrief)
	{
		IsBrief = isBrief;
	}

	public void SetUnit(WorldNpc unit)
	{
		Unit = unit;
	}

	public void SetSpawnRotation(Quaternion rotation)
	{
		SpawnRotation = rotation;
	}

	public void SetSpawnPosition(Vector3 newPos)
	{
		SpawnPosition = newPos;
	}

	public void SetFinalDensityLevel(DensityLevelMarkerData.EDensityLevel densityLevel)
	{
		FinalDensityLevel = densityLevel;
	}

	internal void SetDynamicNpcId(int worldmapTemplateId, int worldId)
	{
		WorldmapTemplateId = worldmapTemplateId;
		if (worldmapTemplateId > 0)
		{
			TDWorldmap data = TDWorldmapTable.GetData(worldmapTemplateId, worldId);
			if (data != null)
			{
				CancelForceOnGround = data.GetExpandParam("cancelForceOnGround") == "1";
			}
		}
	}
}
