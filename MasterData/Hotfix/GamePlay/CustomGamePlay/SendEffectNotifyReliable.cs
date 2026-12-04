using CSnap.Core;
using CSnap.Math;

namespace CustomGamePlay;

public class SendEffectNotifyReliable : BaseReliableMsg
{
	public int EffectIndex;

	public int EffectType;

	public float3 WorldPosition;

	public uint SpawnerEntityId;

	public uint ReceiverEntityId;

	public float3 Scale = new float3(1f, 1f, 1f);

	public override void OnReset()
	{
		EffectIndex = 0;
		EffectType = 0;
		WorldPosition = float3.zero;
		SpawnerEntityId = 0u;
		ReceiverEntityId = 0u;
		Scale = new float3(1f, 1f, 1f);
	}
}
