using CSnap.Core;
using cfg.AI;
using cfg.common;

namespace CustomGamePlay;

[Game]
[DontSerialize]
public class SummonedInfoComponent : BaseComponent
{
	public SummonedInstance InstanceInfo;

	public MonsterProperty BaseProperty;

	public MonsterType TypeInfo;

	public HitEffectConfig HitConfig;

	public BodyPartConfig BodyPartConfig;

	public SummonedSpawnInfo SpawnInfo;

	[DontSerialize]
	public bool HasInitialized;

	public override void OnReset()
	{
		InstanceInfo = null;
		BaseProperty = null;
		TypeInfo = null;
		HitConfig = null;
		SpawnInfo = default;
		HasInitialized = false;
	}
}
