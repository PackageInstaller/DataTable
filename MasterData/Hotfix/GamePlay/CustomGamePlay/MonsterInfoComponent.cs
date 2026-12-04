using System.Collections.Generic;
using CSnap.Core;
using cfg.AI;
using cfg.common;

namespace CustomGamePlay;

[Game]
[DontSerialize]
public class MonsterInfoComponent : BaseComponent
{
	public MonsterInstance InstanceInfo;

	public MonsterProperty BaseProperty;

	public MonsterType TypeInfo;

	public MonsterSpawnInfo SpawnInfo;

	public HitEffectConfig HitConfig;

	public BodyPartConfig BodyPartConfig;

	public MonsterSoundEffectConfig SoundConfig;

	public string SpawnEventName;

	public bool HasInitialized;

	public int HealthThresholdIndex;

	public int SpecialAttrId;

	public List<int> SpecialPassiveSkill = new List<int>();

	public bool IsCollapse;

	public uint TickedAtFrame_BoundaryCheck;

	public uint TickedAtFrame_AISense;

	public EAiLodLevel CurAILodLevel;

	public bool isWillTriggerTick;

	public override void OnReset()
	{
		TickedAtFrame_BoundaryCheck = 0u;
		TickedAtFrame_AISense = 0u;
		isWillTriggerTick = false;
		HealthThresholdIndex = 0;
		InstanceInfo = null;
		BaseProperty = null;
		TypeInfo = null;
		HitConfig = null;
		SpawnInfo = default;
		SpawnEventName = string.Empty;
		HasInitialized = false;
		SpecialAttrId = 0;
		SpecialPassiveSkill.Clear();
		IsCollapse = false;
	}
}
