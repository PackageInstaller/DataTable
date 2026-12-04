using CSnap.Math;

namespace CustomGamePlay;

public struct ServerNotifyClientCreateEffect
{
	public int EffectIndex;

	public uint TargetEntityId;

	public int SocketNameIndex;

	public float3 Scale;
}
