using System;
using System.Collections.Generic;
using Luban;
using Luban.Serialization;

namespace cfg.common;

public sealed class ObstacleItem : BeanBase
{
	public readonly int Id;

	public readonly int EffectIndex;

	public readonly List<int> EffectOffset;

	public readonly List<int> HealthStageList;

	public readonly List<int> HealthStageEffectIdList;

	public readonly List<int> Size;

	public readonly int ColliderType;

	public readonly int Health;

	public readonly int IgnoreDamage;

	public readonly int IgnoreAoe;

	public readonly int OcclusionType;

	public readonly int FollowType;

	public readonly List<int> SpawnOffset;

	public readonly int BIsNeedCreateOnGround;

	public readonly int BIsNotVertical;

	public readonly int SpawneffectIndex;

	public readonly int EffectDelay;

	public readonly int AoeHitEffect;

	public readonly int DespawneffectIndex;

	public readonly int Time;

	public readonly int LimitCount;

	public readonly string SoundEffectFadein;

	public readonly string SoundEffectFadeout;

	public readonly string SoundEffectExist;

	public readonly string SoundEffectExistOff;

	public readonly string SoundEffectHit;

	public readonly int Icon;

	public readonly string MeshPath;

	public readonly int ShowInfoPanel;

	public const int __ID__ = -515519099;

	public ObstacleItem(ByteBuf _buf)
	{
		Id = _buf.ReadInt();
		EffectIndex = _buf.ReadInt();
		int num = Math.Min(_buf.ReadSize(), _buf.Size);
		EffectOffset = new List<int>(num);
		for (int i = 0; i < num; i++)
		{
			int item = _buf.ReadInt();
			EffectOffset.Add(item);
		}
		int num2 = Math.Min(_buf.ReadSize(), _buf.Size);
		HealthStageList = new List<int>(num2);
		for (int j = 0; j < num2; j++)
		{
			int item2 = _buf.ReadInt();
			HealthStageList.Add(item2);
		}
		int num3 = Math.Min(_buf.ReadSize(), _buf.Size);
		HealthStageEffectIdList = new List<int>(num3);
		for (int k = 0; k < num3; k++)
		{
			int item3 = _buf.ReadInt();
			HealthStageEffectIdList.Add(item3);
		}
		int num4 = Math.Min(_buf.ReadSize(), _buf.Size);
		Size = new List<int>(num4);
		for (int l = 0; l < num4; l++)
		{
			int item4 = _buf.ReadInt();
			Size.Add(item4);
		}
		ColliderType = _buf.ReadInt();
		Health = _buf.ReadInt();
		IgnoreDamage = _buf.ReadInt();
		IgnoreAoe = _buf.ReadInt();
		OcclusionType = _buf.ReadInt();
		FollowType = _buf.ReadInt();
		int num5 = Math.Min(_buf.ReadSize(), _buf.Size);
		SpawnOffset = new List<int>(num5);
		for (int m = 0; m < num5; m++)
		{
			int item5 = _buf.ReadInt();
			SpawnOffset.Add(item5);
		}
		BIsNeedCreateOnGround = _buf.ReadInt();
		BIsNotVertical = _buf.ReadInt();
		SpawneffectIndex = _buf.ReadInt();
		EffectDelay = _buf.ReadInt();
		AoeHitEffect = _buf.ReadInt();
		DespawneffectIndex = _buf.ReadInt();
		Time = _buf.ReadInt();
		LimitCount = _buf.ReadInt();
		SoundEffectFadein = _buf.ReadString();
		SoundEffectFadeout = _buf.ReadString();
		SoundEffectExist = _buf.ReadString();
		SoundEffectExistOff = _buf.ReadString();
		SoundEffectHit = _buf.ReadString();
		Icon = _buf.ReadInt();
		MeshPath = _buf.ReadString();
		ShowInfoPanel = _buf.ReadInt();
	}

	public static ObstacleItem DeserializeObstacleItem(ByteBuf _buf)
	{
		return new ObstacleItem(_buf);
	}

	public override int GetTypeId()
	{
		return -515519099;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ id:" + Id + ",effectIndex:" + EffectIndex + ",effectOffset:" + StringUtil.CollectionToString(EffectOffset) + ",healthStageList:" + StringUtil.CollectionToString(HealthStageList) + ",healthStageEffectIdList:" + StringUtil.CollectionToString(HealthStageEffectIdList) + ",size:" + StringUtil.CollectionToString(Size) + ",colliderType:" + ColliderType + ",health:" + Health + ",IgnoreDamage:" + IgnoreDamage + ",IgnoreAoe:" + IgnoreAoe + ",OcclusionType:" + OcclusionType + ",followType:" + FollowType + ",SpawnOffset:" + StringUtil.CollectionToString(SpawnOffset) + ",bIsNeedCreateOnGround:" + BIsNeedCreateOnGround + ",bIsNotVertical:" + BIsNotVertical + ",SpawneffectIndex:" + SpawneffectIndex + ",effectDelay:" + EffectDelay + ",aoeHitEffect:" + AoeHitEffect + ",DespawneffectIndex:" + DespawneffectIndex + ",time:" + Time + ",LimitCount:" + LimitCount + ",SoundEffectFadein:" + SoundEffectFadein + ",SoundEffectFadeout:" + SoundEffectFadeout + ",SoundEffectExist:" + SoundEffectExist + ",SoundEffectExistOff:" + SoundEffectExistOff + ",SoundEffectHit:" + SoundEffectHit + ",icon:" + Icon + ",MeshPath:" + MeshPath + ",ShowInfoPanel:" + ShowInfoPanel + ",}";
	}
}
