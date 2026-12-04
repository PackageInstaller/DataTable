using CSnap.Core;
using CSnap.Math;
using Entitas;
using cfg.AI;

namespace CustomGamePlay;

public struct FMonsterPendingAudioWrapper
{
	public LevelType entityLevelType;

	public EMonsterAudioType audioType;

	public string audioName;

	public bool bIsWorldPositionAudio;

	public float3 WorldPosition;

	public FMonsterPendingAudioWrapper(Entity entity, EMonsterAudioType inAudioType, string inAudioName)
	{
		entityLevelType = LevelType.Normal;
		WorldPosition = default;
		MonsterInfoComponent component = entity.GetComponent<MonsterInfoComponent, Game>();
		if (component != null)
		{
			entityLevelType = component.InstanceInfo.LevelType;
		}
		audioType = inAudioType;
		audioName = inAudioName;
		bIsWorldPositionAudio = false;
	}

	public FMonsterPendingAudioWrapper(Entity entity, EMonsterAudioType inAudioType, string inAudioName, float3 inWorldPosition)
	{
		entityLevelType = LevelType.Normal;
		MonsterInfoComponent component = entity.GetComponent<MonsterInfoComponent, Game>();
		if (component != null)
		{
			entityLevelType = component.InstanceInfo.LevelType;
		}
		audioType = inAudioType;
		audioName = inAudioName;
		bIsWorldPositionAudio = true;
		WorldPosition = inWorldPosition;
	}
}
