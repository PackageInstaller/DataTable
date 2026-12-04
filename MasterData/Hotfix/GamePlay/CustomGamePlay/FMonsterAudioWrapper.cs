using System;
using CSnap.Math;
using cfg.AI;

namespace CustomGamePlay;

public struct FMonsterAudioWrapper : IComparable<FMonsterAudioWrapper>
{
	public LevelType entityLevelType;

	public EMonsterAudioType audioType;

	public string audioName;

	public bool bIsWorldPositionAudio;

	public float3 WorldPosition;

	public bool bCulling;

	public uint entityId;

	public float createTime;

	public const float Age = 0.5f;

	public bool IsExpired(float time)
	{
		return createTime + 0.5f < time;
	}

	public FMonsterAudioWrapper(FMonsterPendingAudioWrapper pendingAudioWrapper, bool inCulling, uint inEntityId, float inCreateTime, string audioName)
	{
		entityLevelType = pendingAudioWrapper.entityLevelType;
		audioType = pendingAudioWrapper.audioType;
		audioType = pendingAudioWrapper.audioType;
		bIsWorldPositionAudio = pendingAudioWrapper.bIsWorldPositionAudio;
		WorldPosition = pendingAudioWrapper.WorldPosition;
		bCulling = inCulling;
		entityId = inEntityId;
		createTime = inCreateTime;
		this.audioName = audioName;
	}

	public int CompareTo(FMonsterAudioWrapper other)
	{
		int num = RemapMonsterType2Priority(entityLevelType).CompareTo(RemapMonsterType2Priority(other.entityLevelType));
		if (num != 0)
		{
			return audioType.CompareTo(other.audioType);
		}
		return num;
	}

	private int RemapMonsterType2Priority(LevelType levelType)
	{
		return levelType switch
		{
			LevelType.Boss => 3, 
			LevelType.Elite => 2, 
			LevelType.Normal => 1, 
			_ => 1, 
		};
	}
}
