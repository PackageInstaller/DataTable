using System;
using CSnap.Math;

namespace CustomGamePlay;

[Serializable]
public class AirBoxSingleConfig : ISingleSceneExportConfig
{
	public string name;

	public bool isFixed;

	public int groupID;

	public int subIndex;

	public int TeamId;

	public bool ShowEffect = true;

	public float3 position;

	public float3 euler;

	public float3 scale;

	public float3 dirCenterPos;

	public float2 TillingScale;

	public float2 TillingOffset;

	public AirBoxBlockType PlayerBlockType = AirBoxBlockType.OnlyEnter;

	public AirBoxBlockType MonsterBlockType = AirBoxBlockType.OnlyEnter;

	public AirBoxBlockType FirendTeamBlockType = AirBoxBlockType.OnlyEnter;

	public AirBoxBlockType EnemyTeamBlockType = AirBoxBlockType.BothBlock;
}
