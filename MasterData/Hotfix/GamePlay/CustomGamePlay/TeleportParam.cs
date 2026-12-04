using CSnap.Math;

namespace CustomGamePlay;

public struct TeleportParam
{
	public uint TeleportRoleEntityID;

	public float3 TeleportPos;

	public float3 TeleportRot;

	public TeleportParam()
	{
		TeleportRot = default;
		TeleportPos = float3.zero;
		TeleportPos = float3.zero;
		TeleportRoleEntityID = 0u;
	}
}
