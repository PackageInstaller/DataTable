using FluxEnum;
using UnityEngine;

namespace Flux;

[FEvent("Battle/CreateCreature", typeof(FCreatureTrack))]
public class FCreatureEvent : FContextEvent
{
	public ECreatureType CreatureType;

	public ETransformType CreatureBindType;

	public string FirePointName = string.Empty;

	public ECreatureSpawnProjectionType CreatureSpawnProjectionType;

	public Vector3 Location = Vector3.zero;

	public Vector3 Rotation = Vector3.zero;

	public Vector3 Scale = Vector3.one;

	public int BulletTypeId;

	public float AngleOffset;

	public float OverridePitch;

	public int AOEId;

	public int MonsterInstanceId;

	public int PatrolSplineIndex = -1;

	public bool DerivedCombat;

	public int PointDistributionId;

	public int SummonedInstanceId;

	protected override void OnUpdateEvent(float timeSinceTrigger)
	{
		base.OnUpdateEvent(timeSinceTrigger);
	}

	protected override void OnFinish()
	{
		base.OnFinish();
	}

	private void OnDrawGizmos()
	{
		Gizmos.color = Color.green;
		Gizmos.DrawWireSphere(Owner.position + Location, 0.1f);
	}
}
