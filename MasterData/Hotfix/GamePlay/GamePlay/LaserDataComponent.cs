using System.Collections.Generic;
using CSnap.Core;
using CSnap.Math;
using CustomGamePlay;

namespace GamePlay;

[Game]
[DontSerialize]
public class LaserDataComponent : BaseComponent
{
	public int LaserId;

	public float3 StartPosition;

	public float3 EndPosition;

	public float3 LogicPosition;

	public quaternion LogicRotation;

	public float3 Width;

	public uint CasterId;

	public uint OwnerId;

	public float TickTime;

	public int AlreadyTicked;

	public int LifeTimeType;

	public float LifeTime;

	public float ExistTime;

	public bool bIsNeedRemove;

	public uint NetOwnerID;

	public List<LaserCheckBehaviorBase> LaserCheckList = new List<LaserCheckBehaviorBase>();

	public List<LaserTickBehaviorBase> LaserTickList = new List<LaserTickBehaviorBase>();

	public List<ImpactInfo> ImpactHelpList = new List<ImpactInfo>();

	public override void OnReset()
	{
		StartPosition = float3.zero;
		EndPosition = float3.zero;
		LogicPosition = float3.zero;
		Width = float3.zero;
		TickTime = 0f;
		LifeTimeType = 0;
		LifeTime = 0f;
		LaserId = 0;
		ExistTime = 0f;
		AlreadyTicked = 0;
		NetOwnerID = 0u;
		bIsNeedRemove = false;
		for (int i = 0; i < LaserCheckList.Count; i++)
		{
			LaserBehaviorLibrary.RecycleLaserBehavior(LaserCheckList[i]);
		}
		for (int j = 0; j < LaserTickList.Count; j++)
		{
			LaserBehaviorLibrary.RecycleLaserBehavior(LaserTickList[j]);
		}
		LaserCheckList.Clear();
		LaserTickList.Clear();
		ImpactHelpList.Clear();
	}
}
