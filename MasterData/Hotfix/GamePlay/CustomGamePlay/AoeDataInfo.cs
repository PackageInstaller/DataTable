using System.Collections.Generic;
using CSnap.Math;
using Entitas;

namespace CustomGamePlay;

public class AoeDataInfo : IResetable
{
	public uint CasterId;

	public uint OwnerId;

	public uint ReferId;

	public int OwnerTeamId;

	public float TimePassed;

	public float Duration;

	public int TickTimes;

	public float3 ForwardVector;

	public float3 Position;

	public float3 LastFramePosition;

	public quaternion Rotation;

	public bool bIsNeedForceRemove;

	public float TimeDelayDestroy;

	public bool bIsNewCreate;

	public List<uint> EntityInRange = new List<uint>();

	public List<uint> EntityExitRange = new List<uint>();

	public List<uint> EntityEnterRange = new List<uint>();

	public List<uint> EntityInFrameGetDamage = new List<uint>();

	public Dictionary<string, object> dynParam = new Dictionary<string, object>();

	public float PassiveUpdateTimeHandle;

	public void Reset()
	{
		CasterId = 0u;
		OwnerId = 0u;
		OwnerTeamId = 0;
		TimePassed = 0f;
		Duration = 0f;
		TickTimes = 0;
		ForwardVector = new float3(0f, 0f, 0f);
		Position = new float3(0f, 0f, 0f);
		LastFramePosition = new float3(0f, 0f, 0f);
		bIsNeedForceRemove = false;
		TimeDelayDestroy = 0f;
		bIsNewCreate = false;
		EntityInRange.Clear();
		EntityExitRange.Clear();
		EntityEnterRange.Clear();
		EntityInFrameGetDamage.Clear();
		dynParam.Clear();
		PassiveUpdateTimeHandle = 0f;
	}
}
