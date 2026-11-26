using System.Collections.Generic;
using System.Runtime.CompilerServices;
using AK.Wwise;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.Config;
using Lens.Gameplay.UI;
using UnityEngine;

namespace Azur.Gameplay.KiboDuelArena;

public sealed class KiboArenaAudioComponent : BaseComponent
{
	private sealed class AttentionEntry
	{
		public int EntityId;

		public ulong SourceGuid;

		public int FormationOrder;

		public float Value;

		public GameObject Target;
	}

	private sealed class ReferenceTokenComparer : IEqualityComparer<object>
	{
		public static readonly ReferenceTokenComparer Instance = new ReferenceTokenComparer();

		public new bool Equals(object left, object right)
		{
			return left == right;
		}

		public int GetHashCode(object value)
		{
			return RuntimeHelpers.GetHashCode(value);
		}
	}

	private sealed class AttentionCache
	{
		public int Level;

		public GameObject Target;
	}

	private static readonly float[] DefaultGradeScores = new float[9] { 1f, 2f, 3f, 4f, 5f, 6f, 7f, 8f, 9f };

	private static readonly float[] DefaultStageScores = new float[4] { 1f, 2f, 3f, 4f };

	private readonly Dictionary<EKiboArenaAudioState, HashSet<object>> m_StateTokens = new Dictionary<EKiboArenaAudioState, HashSet<object>>();

	private readonly Dictionary<int, AttentionCache> m_AttentionCache = new Dictionary<int, AttentionCache>();

	private readonly List<AttentionEntry> m_AttentionEntries = new List<AttentionEntry>(3);

	private readonly HashSet<int> m_ActiveAttentionEntities = new HashSet<int>();

	private readonly List<int> m_RemovedAttentionEntities = new List<int>();

	private readonly List<TDPetGrade> m_GradeRanges = new List<TDPetGrade>(9);

	private readonly HashSet<ulong> m_MissingGradeWarnedGuids = new HashSet<ulong>();

	private IList<float> m_GradeScores = DefaultGradeScores;

	private IList<float> m_StageScores = DefaultStageScores;

	private EKiboArenaAudioState m_CurrentState;

	private EKiboDuelStageType m_LastStage;

	private float m_UpdateInterval = 1f;

	private float m_LowHpThreshold = 0.3f;

	private float m_LowHpMultiplier = 1.5f;

	private float m_NextUpdateTime;

	private int m_CurrentQuantity = -1;

	private bool m_AttentionDirty;

	private bool m_Started;

	private bool m_TooManyKiboWarned;

	private bool m_InvalidGradeTableWarned;

	private bool m_InvalidConfigWarned;

	protected override void OnCreate()
	{
		m_StateTokens.set_Item(EKiboArenaAudioState.Summon, new HashSet<object>(ReferenceTokenComparer.Instance));
		m_StateTokens.set_Item(EKiboArenaAudioState.Idle, new HashSet<object>(ReferenceTokenComparer.Instance));
		m_StateTokens.set_Item(EKiboArenaAudioState.Timeline, new HashSet<object>(ReferenceTokenComparer.Instance));
		m_StateTokens.set_Item(EKiboArenaAudioState.End, new HashSet<object>(ReferenceTokenComparer.Instance));
		EventAdapter<EWorldEvent>.instance.RegisterEvent(EWorldEvent.KiboArenaInFightChange, OnInFightChanged);
	}

	public override void OnStart()
	{
		ClearStateTokens();
		ValidateConfig();
		m_Started = true;
		m_CurrentState = EKiboArenaAudioState.ING;
		ApplyState(EKiboArenaAudioState.ING, force: true);
		m_LastStage = m_Data.currentStage;
		m_AttentionDirty = true;
		m_NextUpdateTime = 0f;
		UpdateAttentionIfNeeded();
		UpdateQuantity();
	}

	public override void OnEnd()
	{
		ResetAttentionCache();
		ClearStateTokens();
		ApplyState(EKiboArenaAudioState.ING, force: true);
		m_CurrentState = EKiboArenaAudioState.ING;
		m_Started = false;
		m_AttentionDirty = false;
		SetQuantity(0);
		m_CurrentQuantity = -1;
	}

	protected override void OnDispose()
	{
		EventAdapter<EWorldEvent>.instance.UnregisterEvent(EWorldEvent.KiboArenaInFightChange, OnInFightChanged);
		ResetAttentionCache();
		ClearStateTokens();
		m_MissingGradeWarnedGuids.Clear();
		m_CurrentQuantity = -1;
	}

	protected override void OnUpdate(float deltaTime)
	{
		if (!m_Started)
		{
			return;
		}
		if (m_LastStage != m_Data.currentStage)
		{
			m_LastStage = m_Data.currentStage;
			if (m_LastStage == EKiboDuelStageType.Battle)
			{
				NotifyAttentionChanged();
			}
			else
			{
				ResetAttentionCache();
			}
		}
		UpdateAttentionIfNeeded();
	}

	public void EnterState(EKiboArenaAudioState state, object token)
	{
		if (m_Started && state != EKiboArenaAudioState.ING && token != null && m_StateTokens.ContainsKey(state))
		{
			if (state > EKiboArenaAudioState.Idle)
			{
				m_StateTokens.get_Item(EKiboArenaAudioState.Summon).Clear();
			}
			if (m_StateTokens.get_Item(state).Add(token))
			{
				RefreshState();
			}
		}
	}

	public void ExitState(EKiboArenaAudioState state, object token)
	{
		if (m_Started && token != null && m_StateTokens.TryGetValue(state, out var value) && value.Remove(token))
		{
			RefreshState();
		}
	}

	public void NotifyAttentionChanged()
	{
		m_AttentionDirty = true;
		m_NextUpdateTime = 0f;
		if (m_Started && m_Data.currentStage == EKiboDuelStageType.Battle)
		{
			UpdateAttentionIfNeeded();
		}
	}

	private void OnInFightChanged(EWorldEvent e, VarList v)
	{
		if (e == EWorldEvent.KiboArenaInFightChange && m_Started)
		{
			UpdateQuantity();
		}
	}

	private void UpdateQuantity()
	{
		KiboDuelArenaManager kiboDuelArenaMgr = AzurWorld.KiboDuelArenaMgr;
		int value = 0;
		if (kiboDuelArenaMgr != null && kiboDuelArenaMgr.IsInKiBoDuel())
		{
			value = kiboDuelArenaMgr.GetSelfListEnitityId().Count + kiboDuelArenaMgr.GetEnemyListEnitityId().Count;
		}
		SetQuantity(Mathf.Clamp(value, 0, 6));
	}

	private void SetQuantity(int quantity)
	{
		if (quantity != m_CurrentQuantity)
		{
			m_CurrentQuantity = quantity;
			AudioManager.SetRTPCValue("RTPC_Quantity", quantity, 0uL);
		}
	}

	private void RefreshState()
	{
		EKiboArenaAudioState state = EKiboArenaAudioState.ING;
		bool flag = m_StateTokens.get_Item(EKiboArenaAudioState.Idle).Count > 0;
		for (EKiboArenaAudioState eKiboArenaAudioState = EKiboArenaAudioState.End; eKiboArenaAudioState > EKiboArenaAudioState.ING; eKiboArenaAudioState--)
		{
			if (!((eKiboArenaAudioState == EKiboArenaAudioState.Timeline) & flag) && m_StateTokens.get_Item(eKiboArenaAudioState).Count > 0)
			{
				state = eKiboArenaAudioState;
				break;
			}
		}
		ApplyState(state, force: false);
	}

	private void ApplyState(EKiboArenaAudioState state, bool force)
	{
		if (force || m_CurrentState != state)
		{
			switch (state)
			{
			case EKiboArenaAudioState.End:
				AudioManager.Play("Play_SFX_System_QiboBattle_BattleEnd");
				break;
			}
			m_CurrentState = state;
			AudioManager.SetState("QiboFight", state.ToString());
		}
	}

	private void ClearStateTokens()
	{
		foreach (HashSet<object> value in m_StateTokens.Values)
		{
			value.Clear();
		}
	}

	private void ValidateConfig()
	{
		BattleConfigData data = BattleConfigManager.Data;
		bool flag = false;
		if (data.kiboArenaAudioAttentionUpdateInterval > 0f && !float.IsInfinity(data.kiboArenaAudioAttentionUpdateInterval))
		{
			m_UpdateInterval = data.kiboArenaAudioAttentionUpdateInterval;
		}
		else
		{
			m_UpdateInterval = 1f;
			flag = true;
		}
		if (data.kiboArenaAudioAttentionGradeScores != null && data.kiboArenaAudioAttentionGradeScores.Count == DefaultGradeScores.Length)
		{
			m_GradeScores = data.kiboArenaAudioAttentionGradeScores;
		}
		else
		{
			m_GradeScores = DefaultGradeScores;
			flag = true;
		}
		if (data.kiboArenaAudioAttentionStageScores != null && data.kiboArenaAudioAttentionStageScores.Count == DefaultStageScores.Length)
		{
			m_StageScores = data.kiboArenaAudioAttentionStageScores;
		}
		else
		{
			m_StageScores = DefaultStageScores;
			flag = true;
		}
		if (float.IsNaN(data.kiboArenaAudioAttentionLowHpThreshold) || float.IsInfinity(data.kiboArenaAudioAttentionLowHpThreshold))
		{
			m_LowHpThreshold = 0.3f;
			flag = true;
		}
		else
		{
			m_LowHpThreshold = Mathf.Clamp01(data.kiboArenaAudioAttentionLowHpThreshold);
			if (!Mathf.Approximately(m_LowHpThreshold, data.kiboArenaAudioAttentionLowHpThreshold))
			{
				flag = true;
			}
		}
		m_LowHpMultiplier = data.kiboArenaAudioAttentionLowHpMultiplier;
		if (m_LowHpMultiplier <= 0f || float.IsNaN(m_LowHpMultiplier) || float.IsInfinity(m_LowHpMultiplier))
		{
			m_LowHpMultiplier = 1.5f;
			flag = true;
		}
		if (flag && !m_InvalidConfigWarned)
		{
			m_InvalidConfigWarned = true;
		}
	}

	private void UpdateAttentionIfNeeded()
	{
		if (m_Data.currentStage == EKiboDuelStageType.Battle)
		{
			float unscaledTime = Time.unscaledTime;
			if (m_AttentionDirty || !(unscaledTime < m_NextUpdateTime))
			{
				m_AttentionDirty = false;
				m_NextUpdateTime = unscaledTime + m_UpdateInterval;
				RecalculateAttention();
			}
		}
	}

	private void RecalculateAttention()
	{
		m_AttentionEntries.Clear();
		m_ActiveAttentionEntities.Clear();
		List<int> kiboArenaSelfInFightEntityIds = KiboDuelAPI.GetKiboArenaSelfInFightEntityIds();
		List<ulong> list = StoreManager.GetStore<KiboArenaStore>()?.AllFormationPetGuid;
		PetStore store = StoreManager.GetStore<PetStore>();
		if (kiboArenaSelfInFightEntityIds != null)
		{
			foreach (int item in kiboArenaSelfInFightEntityIds)
			{
				KiBoEntity kiBoEntity = EntityManager.GetEntity(item)?.GetEntity<KiBoEntity>();
				if (kiBoEntity == null || kiBoEntity.model == null || kiBoEntity.model.gameObject == null)
				{
					continue;
				}
				float num = kiBoEntity.data.aliveProperty.hp.ToFloat();
				float num2 = kiBoEntity.data.aliveProperty.maxHp.ToFloat();
				if (!(num <= 0f) && !(num2 <= 0f))
				{
					ulong source_pet_guid = kiBoEntity.data.source_pet_guid;
					TDPet data = TDBaseTable<TDPetTable, TDPet, int>.GetData(kiBoEntity.data.configId);
					int num3 = ((data.rowOffset == 0) ? 1 : Mathf.Clamp(data.petStage, 1, 4));
					uint valueOrDefault = (store?.GetPet(source_pet_guid)?.grade).GetValueOrDefault();
					int gradeTier = GetGradeTier(source_pet_guid, valueOrDefault, data);
					float num4 = ((num / num2 < m_LowHpThreshold) ? m_LowHpMultiplier : 1f);
					int num5 = list?.IndexOf(source_pet_guid) ?? int.MaxValue;
					if (num5 < 0)
					{
						num5 = int.MaxValue;
					}
					m_AttentionEntries.Add(new AttentionEntry
					{
						EntityId = item,
						SourceGuid = source_pet_guid,
						FormationOrder = num5,
						Value = (m_GradeScores.get_Item(gradeTier - 1) + m_StageScores.get_Item(num3 - 1)) * num4,
						Target = kiBoEntity.model.gameObject
					});
				}
			}
		}
		m_AttentionEntries.Sort(CompareAttentionEntry);
		if (m_AttentionEntries.Count > 3 && !m_TooManyKiboWarned)
		{
			m_TooManyKiboWarned = true;
		}
		for (int i = 0; i < m_AttentionEntries.Count; i++)
		{
			AttentionEntry attentionEntry = m_AttentionEntries.get_Item(i);
			int attentionLevel = GetAttentionLevel(i, m_AttentionEntries.Count);
			m_ActiveAttentionEntities.Add(attentionEntry.EntityId);
			ApplyAttentionLevel(attentionEntry, attentionLevel);
		}
		ResetRemovedAttentionObjects();
	}

	private int GetGradeTier(ulong sourceGuid, uint rawGrade, TDPet petConfig)
	{
		if (rawGrade == 0 || petConfig.rowOffset == 0)
		{
			WarnMissingGrade(sourceGuid);
			return 1;
		}
		m_GradeRanges.Clear();
		foreach (KeyValuePair<int, TDPetGrade> item in TDBaseTable<TDPetGradeTable, TDPetGrade, int>.GetInstance())
		{
			TDPetGrade value = item.Value;
			if (value.petRank == petConfig.petStage && value.petRare == petConfig.petrare && value.grade != null && value.grade.Count >= 2)
			{
				m_GradeRanges.Add(value);
			}
		}
		m_GradeRanges.Sort((TDPetGrade left, TDPetGrade right) => left.grade.get_Item(0).CompareTo(right.grade.get_Item(0)));
		if (m_GradeRanges.Count == 0)
		{
			if (!m_InvalidGradeTableWarned)
			{
				m_InvalidGradeTableWarned = true;
			}
			return 1;
		}
		for (int num = 0; num < m_GradeRanges.Count; num++)
		{
			List<int> grade = m_GradeRanges.get_Item(num).grade;
			if (rawGrade >= grade.get_Item(0) && rawGrade <= grade.get_Item(1))
			{
				return Mathf.Clamp(num + 1, 1, 9);
			}
		}
		if (rawGrade >= m_GradeRanges.get_Item(0).grade.get_Item(0))
		{
			return Mathf.Clamp(m_GradeRanges.Count, 1, 9);
		}
		return 1;
	}

	private void WarnMissingGrade(ulong sourceGuid)
	{
		m_MissingGradeWarnedGuids.Add(sourceGuid);
	}

	private static int CompareAttentionEntry(AttentionEntry left, AttentionEntry right)
	{
		int num = left.Value.CompareTo(right.Value);
		if (num != 0)
		{
			return num;
		}
		num = left.FormationOrder.CompareTo(right.FormationOrder);
		if (num == 0)
		{
			return left.SourceGuid.CompareTo(right.SourceGuid);
		}
		return num;
	}

	private static int GetAttentionLevel(int sortedIndex, int count)
	{
		if (count <= 1)
		{
			return 1;
		}
		return count switch
		{
			2 => sortedIndex, 
			3 => sortedIndex, 
			_ => Mathf.Clamp(Mathf.RoundToInt((float)sortedIndex * 2f / (float)(count - 1)), 0, 2), 
		};
	}

	private void ApplyAttentionLevel(AttentionEntry entry, int level)
	{
		if (m_AttentionCache.TryGetValue(entry.EntityId, out var value))
		{
			if (value.Target == entry.Target && value.Level == level)
			{
				return;
			}
			if (value.Target != null && value.Target != entry.Target)
			{
				AudioManager.SetRTPCValue("RTPC_Attention", 0f, value.Target);
			}
		}
		else
		{
			value = new AttentionCache();
			m_AttentionCache.Add(entry.EntityId, value);
		}
		AudioManager.SetRTPCValue("RTPC_Attention", level, entry.Target);
		value.Level = level;
		value.Target = entry.Target;
	}

	private void ResetRemovedAttentionObjects()
	{
		m_RemovedAttentionEntities.Clear();
		foreach (KeyValuePair<int, AttentionCache> item in m_AttentionCache)
		{
			if (!m_ActiveAttentionEntities.Contains(item.Key))
			{
				if (item.Value.Target != null)
				{
					AudioManager.SetRTPCValue("RTPC_Attention", 0f, item.Value.Target);
				}
				m_RemovedAttentionEntities.Add(item.Key);
			}
		}
		foreach (int removedAttentionEntity in m_RemovedAttentionEntities)
		{
			m_AttentionCache.Remove(removedAttentionEntity);
		}
	}

	private void ResetAttentionCache()
	{
		foreach (AttentionCache value in m_AttentionCache.Values)
		{
			if (value.Target != null)
			{
				AudioManager.SetRTPCValue("RTPC_Attention", 0f, value.Target);
			}
		}
		m_AttentionCache.Clear();
		m_AttentionEntries.Clear();
		m_ActiveAttentionEntities.Clear();
		m_RemovedAttentionEntities.Clear();
	}
}
