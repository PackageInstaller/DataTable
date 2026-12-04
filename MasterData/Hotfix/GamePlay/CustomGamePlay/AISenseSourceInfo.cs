#define LOG_PUBLISH
using System;
using System.Collections.Generic;
using CSnap.Core;
using Entitas;
using cfg.AI;

namespace CustomGamePlay;

public struct AISenseSourceInfo : IComparable<AISenseSourceInfo>, IEquatable<AISenseSourceInfo>
{
	public World World;

	public FAISenseSourceId SourceId;

	public uint EntityID;

	public AIPerceptionUpdateInfo LastUpdateInfo;

	private List<AIStimulus> m_SenseLastStimuli;

	public float Score;

	public float DistanceScore;

	public float SenseScore;

	public static readonly float InvalidScore = float.NegativeInfinity;

	private bool? _cachedAnySuccessfullySensed;

	private bool? _cachedAnySuccessfullySensedExceptTeamHearing;

	public List<AIStimulus> SenseLastStimuli
	{
		get
		{
			if (m_SenseLastStimuli == null)
			{
				Entity entity = World.GetEntity(EntityID);
				if (entity != null)
				{
					AIPerceptionUtility.GetSenseSourceLastSenseStimuli(entity.GetComponent<AIPerceptionComponent, Game>(), SourceId, out m_SenseLastStimuli);
				}
				else
				{
					m_SenseLastStimuli = CollectionPool<List<AIStimulus>, AIStimulus>.Get();
					InvalidateCache();
				}
			}
			return m_SenseLastStimuli;
		}
	}

	public bool IsValid => !IsInvalid;

	public bool IsInvalid
	{
		get
		{
			if (SourceId == 0)
			{
				return true;
			}
			if (World == null)
			{
				return true;
			}
			Entity entity = World.GetEntity(SourceId.EntityId);
			Entity entity2 = World.GetEntity(EntityID);
			if (entity == null)
			{
				return true;
			}
			if (PawnUtil.IsSafe(entity) || PawnUtil.IsDead(entity))
			{
				return true;
			}
			bool flag = entity2.HasTag(61);
			bool flag2 = entity.HasTag(61);
			if (flag != flag2)
			{
				Log.Publish($"[rose][AISense] {entity.ID}  IsInvalid to {entity2.ID} because of area");
				return true;
			}
			return !AIPerceptionUtility.CheckSourceValid(World, SourceId.EntityId);
		}
	}

	public bool LastSuccessfullySensed
	{
		get
		{
			if (IsValid)
			{
				return LastUpdateInfo.Stimulus.SuccessfullySensed;
			}
			return false;
		}
	}

	public bool AnySuccessfullySensed
	{
		get
		{
			if (!_cachedAnySuccessfullySensed.HasValue)
			{
				_cachedAnySuccessfullySensed = CalculateAnySuccessfullySensed();
			}
			return _cachedAnySuccessfullySensed.Value;
		}
	}

	public bool AnySuccessfullySensedExceptTeamHearing
	{
		get
		{
			if (!_cachedAnySuccessfullySensedExceptTeamHearing.HasValue)
			{
				_cachedAnySuccessfullySensedExceptTeamHearing = CalculateAnySuccessfullySensedExceptTeamHearing();
			}
			return _cachedAnySuccessfullySensedExceptTeamHearing.Value;
		}
	}

	public bool IsHostile
	{
		get
		{
			Entity entity = World.GetEntity(EntityID);
			if (entity != null)
			{
				return AIPerceptionUtility.GetSenseSourceIsHostile(entity.GetComponent<AIPerceptionComponent, Game>(), SourceId);
			}
			return false;
		}
	}

	public float GetPostProcessedSumThreatValue(AIHatredConfig hatredConfig)
	{
		float num = 0f;
		foreach (AIStimulus senseLastStimulus in SenseLastStimuli)
		{
			float threatValue = senseLastStimulus.ThreatValue;
			float num2 = 0f;
			if (senseLastStimulus.IsValid)
			{
				num2 = ((!senseLastStimulus.SenseSourceType.HasFlag(PerceptionSourceType.kSenseDamage)) ? threatValue : (threatValue * (float)hatredConfig.DamageCoefficient));
			}
			num += num2;
		}
		return num;
	}

	private bool CalculateAnySuccessfullySensed()
	{
		if (SenseLastStimuli == null || !IsValid || !IsHostile)
		{
			return false;
		}
		for (int i = 0; i < SenseLastStimuli.Count; i++)
		{
			if (SenseLastStimuli[i].ActiveAndSuccessfullySensed)
			{
				return true;
			}
		}
		return false;
	}

	public void InvalidateCache()
	{
		_cachedAnySuccessfullySensed = null;
	}

	private bool CalculateAnySuccessfullySensedExceptTeamHearing()
	{
		if (SenseLastStimuli == null || !IsValid || !IsHostile)
		{
			return false;
		}
		for (int i = 0; i < SenseLastStimuli.Count; i++)
		{
			AIStimulus hearStimuli = SenseLastStimuli[i];
			if (hearStimuli.SenseSourceType != PerceptionSourceType.kSenseNone && hearStimuli.ActiveAndSuccessfullySensed)
			{
				if (!hearStimuli.SenseSourceType.HasFlag(PerceptionSourceType.kSenseHearing))
				{
					return true;
				}
				if (AICombatUtility.CanReceiveNoiseEvent(World, EntityID, hearStimuli))
				{
					return true;
				}
			}
		}
		return false;
	}

	public int CompareTo(AISenseSourceInfo other)
	{
		bool flag = float.IsNegativeInfinity(Score) || float.IsNaN(Score);
		bool flag2 = float.IsNegativeInfinity(other.Score) || float.IsNaN(other.Score);
		if (flag & flag2)
		{
			return 0;
		}
		if (flag)
		{
			return 1;
		}
		if (flag2)
		{
			return -1;
		}
		return Score.CompareTo(other.Score) * -1;
	}

	public bool Equals(AISenseSourceInfo other)
	{
		return object.Equals(SourceId, other.SourceId);
	}

	public override bool Equals(object obj)
	{
		if (obj is AISenseSourceInfo other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return SourceId.GetHashCode();
	}
}
