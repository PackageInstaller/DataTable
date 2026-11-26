using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Table;
using Lens.Framework;
using Lens.Framework.Core;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;
using Lens.Gameplay.Modules.BigWorld.Skill;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class SkillPlayer : IClass
{
	private EntityHandle m_entity;

	private AliveData m_data;

	private ConfigSkillControlData m_skillControlData;

	private bool m_streamingSettingsChanged;

	private int m_originStreamingMipmapsMaxFileIORequests;

	private int m_originAsyncUploadBufferSize;

	private int m_skillIndex;

	private int m_currentSubSkillIndex;

	private ISubSkillPlayer m_currentSubSkillPlayer;

	private readonly Dictionary<int, ISubSkillPlayer> m_Index2SubSkillPlayerMap = new Dictionary<int, ISubSkillPlayer>();

	private readonly Dictionary<int, ISubSkillPlayer> m_ID2SubSkillPlayerMap = new Dictionary<int, ISubSkillPlayer>();

	private List<string> m_ClipNames = new List<string>();

	private SkillUpdateType skillUpdateType;

	public int skillIndex => m_skillIndex;

	public int subSkillCount => m_Index2SubSkillPlayerMap.Count;

	public int currentSubSkillIndex => m_currentSubSkillIndex;

	public ISubSkillPlayer subSkillPlayer => m_currentSubSkillPlayer;

	public bool interruptReplay { get; private set; }

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void Initialize(EntityHandle entity, ConfigSkillControlData skillControlData, SkillUpdateType _skillUpdate = SkillUpdateType.NormalSkill, int level = 1)
	{
		m_entity = entity;
		m_data = entity.entity.data as AliveData;
		m_skillControlData = skillControlData;
		m_skillIndex = 0;
		if (m_entity.GetEntity<HeroEntity>() != null)
		{
			m_skillIndex = TDSkillEntryTable.GetSkillIndex(skillControlData.skillId, level);
		}
		skillUpdateType = _skillUpdate;
		for (int i = 0; i < skillControlData.skillPlayers.Count; i++)
		{
			ConfigSkillPlayerData data = skillControlData.skillPlayers[i];
			ISubSkillPlayer subSkillPlayer = null;
			switch (_skillUpdate)
			{
			case SkillUpdateType.NormalSkill:
				subSkillPlayer = ClassManager.Get<SubSkillPlayer>();
				break;
			case SkillUpdateType.PassiveSkill:
				subSkillPlayer = ClassManager.Get<PassiveSubSkillPlayer>();
				break;
			}
			if (subSkillPlayer != null)
			{
				SkillUseType skillUseType = ((m_entity.GetEntity<AliveEntity>().data.entityType == EEntityType.Independent) ? SkillUseType.Independent : SkillUseType.Normal);
				subSkillPlayer.Initialize(entity, skillControlData.skillId, data, i, skillUseType);
				m_Index2SubSkillPlayerMap.set_Item(i, subSkillPlayer);
				m_ID2SubSkillPlayerMap.set_Item(data.skillId, subSkillPlayer);
				if (subSkillPlayer.interruptReplay)
				{
					interruptReplay = subSkillPlayer.interruptReplay;
				}
			}
		}
	}

	private void StreamLoadEffects(int subSkillIndex)
	{
		if (AzurWorld.Instance.IsMulitPlayerOnlineMode && Macro.MULIT_BATTLE_DISIBLE_OTHER_PLAYER_EFFECT)
		{
			AliveData data = m_data;
			if (!data.isMainControl)
			{
				if (data.summonProperty.IsSummon())
				{
					AliveData aliveData = data.owner?.GetEntity<AliveEntity>()?.data;
					if (aliveData != null && (aliveData.entityType == EEntityType.Hero || aliveData.entityType == EEntityType.Independent || aliveData.entityType == EEntityType.Pet))
					{
						return;
					}
				}
				if (data.entityType == EEntityType.Hero || data.entityType == EEntityType.Independent || data.entityType == EEntityType.Pet)
				{
					return;
				}
			}
		}
		if (Define.projectType != EProjectType.Bundle)
		{
			return;
		}
		ConfigResourceMap skillResourceMap = SkillConfigManager.GetSkillResourceMap(m_skillControlData.skillId, subSkillIndex);
		if (!(skillResourceMap != null))
		{
			return;
		}
		for (int i = 0; i < skillResourceMap.effects.Count; i++)
		{
			TDMediaPack mediaPack = TDMediaPackTable.GetMediaPack(skillResourceMap.effects[i].value);
			if (!(mediaPack == null))
			{
				string vfxPrefab = mediaPack.GetVfxPrefab(0);
				if (!string.IsNullOrEmpty(vfxPrefab))
				{
					EffectManager.StartStreamLoadImmediate(vfxPrefab.GetHashCode());
				}
			}
		}
		for (int j = 0; j < skillResourceMap.hitEffects.Count; j++)
		{
			TDMediaPack mediaPack2 = TDMediaPackTable.GetMediaPack(skillResourceMap.hitEffects[j].value);
			if (!(mediaPack2 == null))
			{
				string vfxPrefab2 = mediaPack2.GetVfxPrefab(0);
				if (!string.IsNullOrEmpty(vfxPrefab2))
				{
					EffectManager.StartStreamLoadImmediate(vfxPrefab2.GetHashCode());
				}
			}
		}
	}

	public void Start(CustomBattleVerifyInfo skillVerifyInfo)
	{
		StartUltimateSkillStreamingSettings();
		if (m_skillControlData.switchByMoveType)
		{
			int key = (int)m_data.controlProperty.currentMoveType * 100;
			m_currentSubSkillPlayer = (m_ID2SubSkillPlayerMap.TryGetValue(key, out var value) ? value : m_Index2SubSkillPlayerMap.get_Item(0));
			m_currentSubSkillIndex = 0;
			StreamLoadEffects(m_currentSubSkillPlayer.subSkillIndex);
			m_currentSubSkillPlayer.Start(skillVerifyInfo);
		}
		else
		{
			m_currentSubSkillPlayer = m_Index2SubSkillPlayerMap.get_Item(m_skillIndex);
			m_currentSubSkillIndex = m_skillIndex;
			StreamLoadEffects(m_currentSubSkillPlayer.subSkillIndex);
			m_currentSubSkillPlayer.Start(skillVerifyInfo);
		}
		int skillId = m_skillControlData.skillId;
		int num = m_entity.GetEntity<AliveEntity>()?.data.skillProperty.GetSlotBySkillID(m_skillControlData.skillId) ?? 0;
		using OnSkillStartTransmitArgs onSkillStartTransmitArgs = ClassManager.Get<OnSkillStartTransmitArgs>();
		onSkillStartTransmitArgs.skillId = skillId;
		onSkillStartTransmitArgs.subSkillIndex = 0;
		onSkillStartTransmitArgs.skillSlot = num;
		m_entity.GetEntity<AliveEntity>().Transmit(ETransmitType.OnSkillStart, onSkillStartTransmitArgs);
		OnSkillStartArgs onSkillStartArgs = ClassManager.Get<OnSkillStartArgs>();
		onSkillStartArgs.skillId = skillId;
		onSkillStartArgs.slotId = num;
		onSkillStartArgs.entityId = m_data.entityId;
		ExternalManager.DispatchEvent(EExternalEventType.SkillStart, onSkillStartArgs);
		ClassManager.Free(onSkillStartArgs);
		EntitySampleInfoRecorder.WriteSkill(m_entity, skillId);
	}

	public void Start(int index, CustomBattleVerifyInfo skillVerifyInfo)
	{
		int skillId = m_skillControlData.skillId;
		int num = m_entity.GetEntity<AliveEntity>()?.data.skillProperty.GetSlotBySkillID(m_skillControlData.skillId) ?? 0;
		index = ((m_skillIndex == 0) ? index : m_skillIndex);
		index = Mathf.Clamp(index, 0, subSkillCount - 1);
		StartUltimateSkillStreamingSettings();
		if (m_skillControlData.switchByMoveType)
		{
			int key = (int)m_data.controlProperty.currentMoveType * 100 + index;
			m_currentSubSkillPlayer = (m_ID2SubSkillPlayerMap.TryGetValue(key, out var value) ? value : m_Index2SubSkillPlayerMap.get_Item(index));
			m_currentSubSkillIndex = 0;
			StreamLoadEffects(m_currentSubSkillPlayer.subSkillIndex);
			m_currentSubSkillPlayer.Start(skillVerifyInfo);
		}
		else
		{
			m_currentSubSkillPlayer = m_Index2SubSkillPlayerMap.get_Item(index);
			m_currentSubSkillIndex = index;
			StreamLoadEffects(m_currentSubSkillPlayer.subSkillIndex);
			m_currentSubSkillPlayer.Start(skillVerifyInfo);
		}
		using OnSkillStartTransmitArgs onSkillStartTransmitArgs = ClassManager.Get<OnSkillStartTransmitArgs>();
		onSkillStartTransmitArgs.skillId = skillId;
		onSkillStartTransmitArgs.subSkillIndex = index;
		onSkillStartTransmitArgs.skillSlot = num;
		m_entity.GetEntity<AliveEntity>().Transmit(ETransmitType.OnSkillStart, onSkillStartTransmitArgs);
		OnSkillStartArgs onSkillStartArgs = ClassManager.Get<OnSkillStartArgs>();
		onSkillStartArgs.entityId = m_data.entityId;
		onSkillStartArgs.skillId = skillId;
		onSkillStartArgs.slotId = num;
		ExternalManager.DispatchEvent(EExternalEventType.SkillStart, onSkillStartArgs);
		ClassManager.Free(onSkillStartArgs);
		EntitySampleInfoRecorder.WriteSkill(m_entity, skillId);
	}

	private void StartUltimateSkillStreamingSettings()
	{
		if (!m_streamingSettingsChanged && m_data.entityType == EEntityType.Hero && m_entity == EntityManager.ControllingEntity && m_data.skillProperty.GetSlotBySkillID(m_skillControlData.skillId) == 4)
		{
			m_originStreamingMipmapsMaxFileIORequests = QualitySettings.streamingMipmapsMaxFileIORequests;
			m_originAsyncUploadBufferSize = QualitySettings.asyncUploadBufferSize;
			m_streamingSettingsChanged = true;
			QualitySettings.streamingMipmapsMaxFileIORequests = 32;
			if (QualitySettings.asyncUploadBufferSize != 32)
			{
				QualitySettings.asyncUploadBufferSize = 32;
			}
		}
	}

	private void RestoreUltimateSkillStreamingSettings()
	{
		if (m_streamingSettingsChanged)
		{
			QualitySettings.streamingMipmapsMaxFileIORequests = m_originStreamingMipmapsMaxFileIORequests;
			if (QualitySettings.asyncUploadBufferSize != m_originAsyncUploadBufferSize)
			{
				QualitySettings.asyncUploadBufferSize = m_originAsyncUploadBufferSize;
			}
			m_streamingSettingsChanged = false;
		}
	}

	public bool CheckSkillAnimationClipLoaded(int index)
	{
		index = ((m_skillIndex == 0) ? index : m_skillIndex);
		index = Mathf.Clamp(index, 0, subSkillCount - 1);
		ISubSkillPlayer subSkillPlayer;
		if (m_skillControlData.switchByMoveType)
		{
			int key = (int)m_data.controlProperty.currentMoveType * 100 + index;
			subSkillPlayer = (m_ID2SubSkillPlayerMap.TryGetValue(key, out var value) ? value : m_Index2SubSkillPlayerMap.get_Item(index));
		}
		else
		{
			subSkillPlayer = m_Index2SubSkillPlayerMap.get_Item(index);
		}
		m_ClipNames.Clear();
		subSkillPlayer.GetSkillClipMotion(m_ClipNames);
		Lens.Gameplay.Modules.BigWorld.PlayableAnimator.RuntimeAnimatorController runtimeAnimatorController = m_entity.GetEntity<AliveEntity>().data.animator.runtimeAnimatorController;
		RuntimeAnimatorControllerLayer runtimeLayerByLayerIndex = runtimeAnimatorController.GetRuntimeLayerByLayerIndex(0);
		bool result = true;
		foreach (string clipName in m_ClipNames)
		{
			if (runtimeLayerByLayerIndex.GetState(clipName).runtimeMotion is RuntimeClipMotion { clipMotion: var clipMotion } && clipMotion.hasReferenceClipGroup && clipMotion.referenceClip == null)
			{
				result = false;
				runtimeAnimatorController.blackBoard.CheckClipLoadedAndAsync(clipMotion);
			}
		}
		return result;
	}

	public int GetIndexBySubSkillId(int skillSubId)
	{
		foreach (KeyValuePair<int, ISubSkillPlayer> item in m_Index2SubSkillPlayerMap)
		{
			if (item.Value.skillPlayerData.skillId == skillSubId)
			{
				return item.Key;
			}
		}
		return 0;
	}

	public void Stop()
	{
		RestoreUltimateSkillStreamingSettings();
		if (m_currentSubSkillPlayer != null)
		{
			m_currentSubSkillPlayer?.Stop();
			m_currentSubSkillPlayer = null;
			m_entity.GetEntity<AliveEntity>().handler.boardCastEventHandler?.Invoke(EBoardCastEventType.OnSkillEnd, m_skillControlData.skillId);
			m_entity.GetEntity<AliveEntity>().data.skillProperty.SetPlayedEnd(playedEnd: false);
		}
	}

	public void Update(float deltaTime)
	{
		m_currentSubSkillPlayer?.Update(deltaTime);
	}

	public void Dispatch(ESkillEventType type, BaseSkillEventArgs args)
	{
		m_currentSubSkillPlayer?.Dispatch(type, args);
	}

	public void SwitchSkillIndex(int index)
	{
		m_skillIndex = Mathf.Clamp(index, 0, m_Index2SubSkillPlayerMap.Count - 1);
	}

	public bool IsInSkill()
	{
		return m_currentSubSkillPlayer != null;
	}

	public Dictionary<int, ISkillBehavior> GetSkillPlayer()
	{
		return m_currentSubSkillPlayer?.GetSkillPlayer();
	}

	public void OnReset()
	{
		RestoreUltimateSkillStreamingSettings();
		m_entity = null;
		m_data = null;
		m_skillControlData = default;
		m_skillIndex = 0;
		m_currentSubSkillIndex = 0;
		m_currentSubSkillPlayer = null;
		interruptReplay = false;
		foreach (KeyValuePair<int, ISubSkillPlayer> item in m_Index2SubSkillPlayerMap)
		{
			ClassManager.Free(item.Value);
		}
		m_Index2SubSkillPlayerMap.Clear();
		m_ID2SubSkillPlayerMap.Clear();
		m_ClipNames.Clear();
	}
}
