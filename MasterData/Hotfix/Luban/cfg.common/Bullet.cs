using System;
using System.Collections.Generic;
using Luban;
using Luban.Serialization;

namespace cfg.common;

public sealed class Bullet : BeanBase
{
	public readonly int Id;

	public readonly List<int> BulletTags;

	public readonly int BehaviorIndex;

	public readonly int MoveSpeed;

	public readonly int MaxDuration;

	public readonly List<int> Width;

	public readonly int EnvironmentCollisionScale;

	public readonly int BaseDamage;

	public readonly int MuzzleFlashEffectIndex;

	public readonly bool MuzzleFlashUseBulletPosition;

	public readonly bool MuzzleFlashUseFollow;

	public readonly int UseTeamColor;

	public readonly int BulletEffectIndex;

	public readonly List<int> BulletEffectScale;

	public readonly int TrailingEffectIdex;

	public readonly int BulletEffectType;

	public readonly int HitEffectIndex;

	public readonly int DecalEffectIndex;

	public readonly int EffectForwardType;

	public readonly int PhysicsMaterialEffectID;

	public readonly bool BIsOpenMaxMoveDistanceCheck;

	public readonly int MaxMoveDistance;

	public readonly int MaxSplitTimes;

	public readonly List<int> DamageTag;

	public readonly List<int> DistanceAttenuationCoe;

	public readonly string SoundEffectFadein;

	public readonly string SoundEffectFadeout;

	public readonly string SoundEffectHit;

	public const int __ID__ = -530129275;

	public Bullet(ByteBuf _buf)
	{
		Id = _buf.ReadInt();
		int num = Math.Min(_buf.ReadSize(), _buf.Size);
		BulletTags = new List<int>(num);
		for (int i = 0; i < num; i++)
		{
			int item = _buf.ReadInt();
			BulletTags.Add(item);
		}
		BehaviorIndex = _buf.ReadInt();
		MoveSpeed = _buf.ReadInt();
		MaxDuration = _buf.ReadInt();
		int num2 = Math.Min(_buf.ReadSize(), _buf.Size);
		Width = new List<int>(num2);
		for (int j = 0; j < num2; j++)
		{
			int item2 = _buf.ReadInt();
			Width.Add(item2);
		}
		EnvironmentCollisionScale = _buf.ReadInt();
		BaseDamage = _buf.ReadInt();
		MuzzleFlashEffectIndex = _buf.ReadInt();
		MuzzleFlashUseBulletPosition = _buf.ReadBool();
		MuzzleFlashUseFollow = _buf.ReadBool();
		UseTeamColor = _buf.ReadInt();
		BulletEffectIndex = _buf.ReadInt();
		int num3 = Math.Min(_buf.ReadSize(), _buf.Size);
		BulletEffectScale = new List<int>(num3);
		for (int k = 0; k < num3; k++)
		{
			int item3 = _buf.ReadInt();
			BulletEffectScale.Add(item3);
		}
		TrailingEffectIdex = _buf.ReadInt();
		BulletEffectType = _buf.ReadInt();
		HitEffectIndex = _buf.ReadInt();
		DecalEffectIndex = _buf.ReadInt();
		EffectForwardType = _buf.ReadInt();
		PhysicsMaterialEffectID = _buf.ReadInt();
		BIsOpenMaxMoveDistanceCheck = _buf.ReadBool();
		MaxMoveDistance = _buf.ReadInt();
		MaxSplitTimes = _buf.ReadInt();
		int num4 = Math.Min(_buf.ReadSize(), _buf.Size);
		DamageTag = new List<int>(num4);
		for (int l = 0; l < num4; l++)
		{
			int item4 = _buf.ReadInt();
			DamageTag.Add(item4);
		}
		int num5 = Math.Min(_buf.ReadSize(), _buf.Size);
		DistanceAttenuationCoe = new List<int>(num5);
		for (int m = 0; m < num5; m++)
		{
			int item5 = _buf.ReadInt();
			DistanceAttenuationCoe.Add(item5);
		}
		SoundEffectFadein = _buf.ReadString();
		SoundEffectFadeout = _buf.ReadString();
		SoundEffectHit = _buf.ReadString();
	}

	public static Bullet DeserializeBullet(ByteBuf _buf)
	{
		return new Bullet(_buf);
	}

	public override int GetTypeId()
	{
		return -530129275;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ id:" + Id + ",bulletTags:" + StringUtil.CollectionToString(BulletTags) + ",behaviorIndex:" + BehaviorIndex + ",moveSpeed:" + MoveSpeed + ",maxDuration:" + MaxDuration + ",width:" + StringUtil.CollectionToString(Width) + ",environmentCollisionScale:" + EnvironmentCollisionScale + ",baseDamage:" + BaseDamage + ",MuzzleFlashEffectIndex:" + MuzzleFlashEffectIndex + ",MuzzleFlashUseBulletPosition:" + MuzzleFlashUseBulletPosition + ",MuzzleFlashUseFollow:" + MuzzleFlashUseFollow + ",UseTeamColor:" + UseTeamColor + ",BulletEffectIndex:" + BulletEffectIndex + ",BulletEffectScale:" + StringUtil.CollectionToString(BulletEffectScale) + ",TrailingEffectIdex:" + TrailingEffectIdex + ",BulletEffectType:" + BulletEffectType + ",HitEffectIndex:" + HitEffectIndex + ",DecalEffectIndex:" + DecalEffectIndex + ",EffectForwardType:" + EffectForwardType + ",PhysicsMaterialEffectID:" + PhysicsMaterialEffectID + ",bIsOpenMaxMoveDistanceCheck:" + BIsOpenMaxMoveDistanceCheck + ",maxMoveDistance:" + MaxMoveDistance + ",maxSplitTimes:" + MaxSplitTimes + ",damageTag:" + StringUtil.CollectionToString(DamageTag) + ",distanceAttenuationCoe:" + StringUtil.CollectionToString(DistanceAttenuationCoe) + ",SoundEffectFadein:" + SoundEffectFadein + ",SoundEffectFadeout:" + SoundEffectFadeout + ",SoundEffectHit:" + SoundEffectHit + ",}";
	}
}
