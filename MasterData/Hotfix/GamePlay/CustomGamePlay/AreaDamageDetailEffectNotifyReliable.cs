using System.Collections.Generic;
using CSnap.Core;
using CSnap.Math;

namespace CustomGamePlay;

public class AreaDamageDetailEffectNotifyReliable : BaseReliableMsg
{
	public int ConfigID;

	public uint OwnerEntityId;

	public float3 WorldPosition;

	public AreaDamageDetailSpawnHitEffectParam SpawnHitEffect;

	public List<AreaDamageDetailHitEffectParam> HitEffects = new List<AreaDamageDetailHitEffectParam>();

	public override void OnReset()
	{
		SpawnHitEffect = default;
		HitEffects.Clear();
	}
}
