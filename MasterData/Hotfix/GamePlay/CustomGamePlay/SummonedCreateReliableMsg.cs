using CSnap.Core;
using CSnap.Math;

namespace CustomGamePlay;

public class SummonedCreateReliableMsg : BaseReliableMsg
{
	public float3 SpawnPos;

	public float3 SpawnEuler;

	public float3 SpawnDir;

	public uint CasterEntityId;

	public uint SummonerEntityId;

	public int InstanceId;

	public bool BindBullet;

	public override void OnReset()
	{
		SpawnPos = float3.zero;
		SpawnEuler = float3.zero;
		SpawnDir = float3.zero;
		CasterEntityId = 0u;
		SummonerEntityId = 0u;
		InstanceId = -1;
		BindBullet = false;
	}
}
