using System.Collections.Generic;
using CSnap.Core;
using CSnap.Math;
using Entitas;

namespace CustomGamePlay;

public class BattlePlayerSyncInfo : PlayerSyncInfo, IResetable
{
	public int MainRoleIndex;

	public int NameplateId;

	public List<RoleInfo> RoleInfos = new List<RoleInfo>();

	public float3 StandaloneSpawnPos = float3.zero;

	public float3 StandaloneSpawnRot = float3.zero;

	public uint StoreAddRefreshCount;

	public bool ShowVipIcon;

	public int AFKCheck;

	public void Reset()
	{
		MainRoleIndex = 0;
		NameplateId = 0;
		StoreAddRefreshCount = 0u;
		ShowVipIcon = false;
		StandaloneSpawnPos = float3.zero;
		StandaloneSpawnRot = float3.zero;
		CommonObjectPool.Instance().RecycleContainerAllToPool(RoleInfos);
		RoleInfos.Clear();
		AFKCheck = 0;
	}
}
