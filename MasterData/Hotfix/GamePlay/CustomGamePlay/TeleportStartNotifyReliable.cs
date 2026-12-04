using CSnap.Core;
using CSnap.Math;

namespace CustomGamePlay;

public class TeleportStartNotifyReliable : BaseReliableMsg
{
	public float3 Position;

	public float3 Rotation;

	public uint RoleEntityId;

	public int IsNoUIType;

	public override void OnReset()
	{
		Position = float3.zero;
		Rotation = float3.zero;
		RoleEntityId = 0u;
		IsNoUIType = 0;
	}
}
