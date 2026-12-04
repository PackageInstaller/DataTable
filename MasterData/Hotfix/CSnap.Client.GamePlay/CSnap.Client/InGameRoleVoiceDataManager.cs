using System;
using System.Collections.Generic;
using System.Diagnostics;
using CSnap.Core;
using CSnap.Gameplay;
using CustomGamePlay;
using Entitas;
using Main.Client;
using UnityEngine;
using cfg;
using cfg.common;

namespace CSnap.Client;

public class InGameRoleVoiceDataManager
{
	internal readonly struct VoiceCooldownSnapshot(int eventId, bool hasEventTimestamp, long eventTimestamp, int groupId, bool hasGroupTimestamp, long groupTimestamp, int sharedGroupId, bool hasSharedGroupTimestamp, long sharedGroupTimestamp)
	{
		public readonly int EventId = eventId;

		public readonly bool HasEventTimestamp = hasEventTimestamp;

		public readonly long EventTimestamp = eventTimestamp;

		public readonly int GroupId = groupId;

		public readonly bool HasGroupTimestamp = hasGroupTimestamp;

		public readonly long GroupTimestamp = groupTimestamp;

		public readonly int SharedGroupId = sharedGroupId;

		public readonly bool HasSharedGroupTimestamp = hasSharedGroupTimestamp;

		public readonly long SharedGroupTimestamp = sharedGroupTimestamp;
	}

	private sealed class VoiceGroupCache
	{
		private readonly List<VoiceData> m_voices = new List<VoiceData>();

		private readonly int m_groupKey;

		private readonly int m_groupId;

		private readonly int m_triggerType;

		public VoiceGroupCache(int groupKey, int groupId, int triggerType)
		{
			m_groupKey = groupKey;
			m_groupId = groupId;
			m_triggerType = triggerType;
		}

		public void AddVoice(VoiceData voice)
		{
			if (voice != null && !m_voices.Contains(voice))
			{
				m_voices.Add(voice);
			}
		}

		public IEnumerable<VoiceData> EnumerateCandidates(List<VoiceData> buffer)
		{
			buffer.Clear();
			for (int i = 0; i < m_voices.Count; i++)
			{
				VoiceData voiceData = m_voices.get_Item(i);
				if (voiceData != null && voiceData.cfg != null && voiceData.TriggerType == m_triggerType && voiceData.CanPlay())
				{
					buffer.Add(voiceData);
				}
			}
			if (buffer.Count == 0)
			{
				yield break;
			}
			VoiceData primary = buffer.get_Item(0);
			int num = 0;
			for (int j = 0; j < buffer.Count; j++)
			{
				num += Mathf.Max(buffer.get_Item(j).cfg.VoiceProbability, 0);
			}
			if (num > 0)
			{
				int num2 = UnityEngine.Random.Range(0, num);
				int num3 = 0;
				for (int k = 0; k < buffer.Count; k++)
				{
					num3 += Mathf.Max(buffer.get_Item(k).cfg.VoiceProbability, 0);
					if (num2 < num3)
					{
						primary = buffer.get_Item(k);
						break;
					}
				}
			}
			else
			{
				primary = buffer.get_Item(UnityEngine.Random.Range(0, buffer.Count));
			}
			yield return primary;
			for (int l = 0; l < buffer.Count; l++)
			{
				VoiceData voiceData2 = buffer.get_Item(l);
				if (voiceData2 != primary)
				{
					yield return voiceData2;
				}
			}
		}
	}

	private sealed class VoiceRuntimeState
	{
		private readonly Dictionary<int, long> m_eventTimestamps = new Dictionary<int, long>();

		private readonly Dictionary<int, long> m_groupTimestamps = new Dictionary<int, long>();

		private readonly Dictionary<int, long> m_sharedGroupTimestamps = new Dictionary<int, long>();

		public long LogicalTimeMs { get; private set; }

		public int ActiveEventId { get; private set; }

		public int ActivePriority { get; private set; }

		public long ActiveEventStartMs { get; private set; }

		public bool HasActiveEvent => ActiveEventId != 0;

		public void Reset()
		{
			m_eventTimestamps.Clear();
			m_groupTimestamps.Clear();
			m_sharedGroupTimestamps.Clear();
			LogicalTimeMs = 0L;
			ActiveEventId = 0;
			ActivePriority = 0;
			ActiveEventStartMs = 0L;
		}

		public void Advance(float deltaTimeSeconds)
		{
			if (!(deltaTimeSeconds <= 0f))
			{
				LogicalTimeMs += (long)(deltaTimeSeconds * 1000f);
			}
		}

		public void SetActiveEvent(int eventId, int priority, long startTimestampMs)
		{
			ActiveEventId = eventId;
			ActivePriority = priority;
			ActiveEventStartMs = startTimestampMs;
		}

		public void ClearActiveEvent()
		{
			ActiveEventId = 0;
			ActivePriority = 0;
			ActiveEventStartMs = 0L;
		}

		public VoiceCooldownSnapshot CaptureSnapshot(VoiceEventDescriptor descriptor)
		{
			long value = 0L;
			bool hasEventTimestamp = descriptor.EventId != 0 && m_eventTimestamps.TryGetValue(descriptor.EventId, out value);
			long value2 = 0L;
			bool hasSharedGroupTimestamp = descriptor.SharedGroupId != 0 && m_sharedGroupTimestamps.TryGetValue(descriptor.SharedGroupId, out value2);
			return new VoiceCooldownSnapshot(descriptor.EventId, hasEventTimestamp, value, 0, hasGroupTimestamp: false, 0L, descriptor.SharedGroupId, hasSharedGroupTimestamp, value2);
		}

		public void RestoreSnapshot(VoiceCooldownSnapshot snapshot)
		{
			if (snapshot.EventId != 0)
			{
				if (snapshot.HasEventTimestamp)
				{
					m_eventTimestamps.set_Item(snapshot.EventId, snapshot.EventTimestamp);
				}
				else
				{
					m_eventTimestamps.Remove(snapshot.EventId);
				}
			}
			if (snapshot.SharedGroupId != 0)
			{
				if (snapshot.HasSharedGroupTimestamp)
				{
					m_sharedGroupTimestamps.set_Item(snapshot.SharedGroupId, snapshot.SharedGroupTimestamp);
				}
				else
				{
					m_sharedGroupTimestamps.Remove(snapshot.SharedGroupId);
				}
			}
		}

		public bool IsEventCooling(int eventId, int cooldownMs, long nowMs)
		{
			if (eventId == 0 || cooldownMs <= 0)
			{
				return false;
			}
			return IsWithinCooldown(GetTimestamp(m_eventTimestamps, eventId), cooldownMs, nowMs);
		}

		public bool IsGroupCooling(int groupId, int cooldownMs, long nowMs)
		{
			return false;
		}

		public bool IsSharedGroupCooling(int sharedGroupId, int cooldownMs, long nowMs)
		{
			if (sharedGroupId == 0 || cooldownMs <= 0)
			{
				return false;
			}
			return IsWithinCooldown(GetTimestamp(m_sharedGroupTimestamps, sharedGroupId), cooldownMs, nowMs);
		}

		public void MarkEventPlayed(VoiceEventDescriptor descriptor, long timestampMs)
		{
			if (descriptor.EventId != 0)
			{
				m_eventTimestamps.set_Item(descriptor.EventId, timestampMs);
			}
			if (descriptor.SharedGroupId != 0)
			{
				m_sharedGroupTimestamps.set_Item(descriptor.SharedGroupId, timestampMs);
			}
		}

		private static long GetTimestamp(Dictionary<int, long> map, int key)
		{
			if (!map.TryGetValue(key, out var value))
			{
				return long.MinValue;
			}
			return value;
		}

		private static bool IsWithinCooldown(long lastTimestamp, int cooldownMs, long nowMs)
		{
			if (lastTimestamp == long.MinValue)
			{
				return false;
			}
			return nowMs - lastTimestamp < cooldownMs;
		}
	}

	private static class VoicePriorityController
	{
		internal readonly struct Decision(bool shouldPlay, bool shouldInterrupt, string? reason)
		{
			public readonly bool ShouldPlay = shouldPlay;

			public readonly bool ShouldInterrupt = shouldInterrupt;

			public readonly string? Reason = reason;
		}

		public static Decision Evaluate(VoiceRuntimeState state, VoiceEventDescriptor descriptor, long nowMs)
		{
			if (state == null)
			{
				throw new ArgumentNullException("state");
			}
			if (state.IsEventCooling(descriptor.EventId, descriptor.EventCooldownMs, nowMs))
			{
				return new Decision(shouldPlay: false, shouldInterrupt: false, "event_cooldown");
			}
			if (state.IsSharedGroupCooling(descriptor.SharedGroupId, descriptor.SharedGroupCooldownMs, nowMs))
			{
				return new Decision(shouldPlay: false, shouldInterrupt: false, "shared_group_cooldown");
			}
			if (!state.HasActiveEvent)
			{
				return new Decision(shouldPlay: true, shouldInterrupt: false, null);
			}
			if (descriptor.Priority > state.ActivePriority)
			{
				return new Decision(shouldPlay: true, shouldInterrupt: true, null);
			}
			if (descriptor.Priority == state.ActivePriority)
			{
				return new Decision(shouldPlay: false, shouldInterrupt: false, "priority_equal");
			}
			return new Decision(shouldPlay: false, shouldInterrupt: false, "priority_lower");
		}
	}

	private bool m_bInit;

	private World? m_world;

	private uint m_roleEntityId;

	private uint m_roleCfgId;

	private List<VoiceData> m_listVoice;

	private List<VoicePlayData> m_listPlayQueue;

	private readonly List<VoiceData> m_coolingVoices = new List<VoiceData>();

	private readonly VoiceRuntimeState m_runtimeState = new VoiceRuntimeState();

	private readonly Dictionary<int, VoiceGroupCache> m_groupCacheMap = new Dictionary<int, VoiceGroupCache>();

	private readonly Dictionary<int, List<VoiceGroupCache>> m_triggerGroupMap = new Dictionary<int, List<VoiceGroupCache>>();

	private readonly HashSet<int> m_pendingEventIds = new HashSet<int>();

	private static readonly List<VoiceData> s_candidateBuffer = new List<VoiceData>();

	private int m_overrideSkinId;

	private uint m_activeEntityId;

	private static bool s_enableDebugLog = false;

	private float m_idleVoiceTimer;

	private float m_passiveVoiceCooldownTimer;

	private float m_PeriodTime = 1f;

	private const float IdleVoiceRetryIntervalSeconds = 2f;

	private const float LowHpThreshold = 0.35f;

	private const float PassiveVoiceCooldownSeconds = 10f;

	public void OnInit(World world, uint roleEntityId, uint roleCfgId)
	{
		m_world = world;
		m_roleEntityId = roleEntityId;
		m_roleCfgId = roleCfgId;
		m_listVoice = CollectionPool<List<VoiceData>, VoiceData>.Get();
		m_listPlayQueue = CollectionPool<List<VoicePlayData>, VoicePlayData>.Get();
		m_groupCacheMap.Clear();
		m_triggerGroupMap.Clear();
		m_pendingEventIds.Clear();
		m_runtimeState.Reset();
		m_idleVoiceTimer = 0f;
		m_passiveVoiceCooldownTimer = 0f;
		m_overrideSkinId = 0;
		m_activeEntityId = 0u;
		m_bInit = true;
		if (roleEntityId != 0 && roleCfgId != 0)
		{
			LoadRoleVoiceConfig();
		}
	}

	public void OnRelease()
	{
		m_roleEntityId = (m_roleCfgId = 0u);
		if (m_listVoice != null)
		{
			foreach (VoiceData item in m_listVoice)
			{
				item.cfg = null;
				GenericPool<VoiceData>.Release(item);
			}
			CollectionPool<List<VoiceData>, VoiceData>.Release(m_listVoice);
			m_listVoice = null;
		}
		if (m_listPlayQueue != null)
		{
			foreach (VoicePlayData item2 in m_listPlayQueue)
			{
				item2.OnRelease();
				GenericPool<VoicePlayData>.Release(item2);
			}
			CollectionPool<List<VoicePlayData>, VoicePlayData>.Release(m_listPlayQueue);
			m_listPlayQueue = null;
		}
		m_groupCacheMap.Clear();
		m_triggerGroupMap.Clear();
		m_coolingVoices.Clear();
		m_runtimeState.Reset();
		m_idleVoiceTimer = 0f;
		m_passiveVoiceCooldownTimer = 0f;
		m_activeEntityId = 0u;
		m_pendingEventIds.Clear();
		m_bInit = false;
		m_overrideSkinId = 0;
	}

	public bool IsEventCoolingByCfgId(int cfgId)
	{
		VoiceData voiceDataByCfgId = GetVoiceDataByCfgId(cfgId);
		if (voiceDataByCfgId == null || voiceDataByCfgId.cfg == null)
		{
			return false;
		}
		return m_runtimeState.IsEventCooling(voiceDataByCfgId.cfg.Id, voiceDataByCfgId.EventCooldownMs, m_runtimeState.LogicalTimeMs);
	}

	public bool IsSharedCooldownActive(int sharedGroupId, int cooldownMs)
	{
		if (sharedGroupId == 0 || cooldownMs <= 0)
		{
			return false;
		}
		return m_runtimeState.IsSharedGroupCooling(sharedGroupId, cooldownMs, m_runtimeState.LogicalTimeMs);
	}

	internal static void SetDebugLogging(bool enable)
	{
		s_enableDebugLog = enable;
	}

	public void SetOverrideSkin(int skinId)
	{
		m_overrideSkinId = skinId;
	}

	public void ReloadVoiceConfig()
	{
		if (!m_bInit)
		{
			return;
		}
		InterruptActiveQueue();
		m_runtimeState.ClearActiveEvent();
		if (m_listVoice != null)
		{
			for (int i = 0; i < m_listVoice.Count; i++)
			{
				VoiceData voiceData = m_listVoice.get_Item(i);
				if (voiceData != null)
				{
					voiceData.cfg = null;
					GenericPool<VoiceData>.Release(voiceData);
				}
			}
			m_listVoice.Clear();
		}
		m_groupCacheMap.Clear();
		m_triggerGroupMap.Clear();
		m_coolingVoices.Clear();
		m_runtimeState.Reset();
		m_idleVoiceTimer = 0f;
		m_activeEntityId = 0u;
		if (m_roleEntityId != 0 && m_roleCfgId != 0)
		{
			LoadRoleVoiceConfig();
		}
	}

	public bool PlayByCfgId(int cfgId, bool useThirdPersonEvent = false)
	{
		if (!m_bInit)
		{
			return false;
		}
		VoiceData voiceDataByCfgId = GetVoiceDataByCfgId(cfgId);
		if (voiceDataByCfgId != null)
		{
			return Play(voiceDataByCfgId, useThirdPersonEvent);
		}
		VoiceConfig voiceConfig = PbConfigManager.GetTables().TbVoiceConfig.Get(cfgId);
		if (voiceConfig != null)
		{
			VoiceData voiceData = GenericPool<VoiceData>.Get();
			voiceData.OnInit(voiceConfig, 0);
			m_listVoice.Add(voiceData);
			RegisterVoiceData(voiceData);
			return Play(voiceData, useThirdPersonEvent);
		}
		return false;
	}

	public bool PlayByType(int type)
	{
		if (!m_bInit)
		{
			return false;
		}
		int roleCfgId = (int)m_roleCfgId;
		int skinId = m_overrideSkinId;
		if (m_world != null && m_roleEntityId != 0)
		{
			Entity entity = m_world.GetEntity(m_roleEntityId);
			if (entity != null)
			{
				RoleAndWeaponSkinComponent component = entity.GetComponent<RoleAndWeaponSkinComponent>();
				if (component != null)
				{
					skinId = component.RoleSkinId;
				}
			}
		}
		foreach (VoiceData item in EnumerateVoiceCandidates(type))
		{
			if (item != null && item.cfg != null && IsHeroSkinMatch(item, roleCfgId, skinId) && !m_runtimeState.IsEventCooling(item.cfg.Id, item.EventCooldownMs, m_runtimeState.LogicalTimeMs) && !m_runtimeState.IsSharedGroupCooling(item.SharedCooldownGroupId, item.GlobalCooldownMs, m_runtimeState.LogicalTimeMs) && Play(item))
			{
				return true;
			}
		}
		return false;
	}

	private bool Play(VoiceData voiceData, bool useThirdPersonEvent = false)
	{
		if (voiceData == null || voiceData.cfg == null)
		{
			return false;
		}
		bool flag = false;
		bool flag2 = false;
		Entity entity = null;
		if (m_roleEntityId == 0 || m_world == null)
		{
			flag2 = true;
		}
		else
		{
			entity = m_world.GetEntity(m_roleEntityId);
			if (entity == null)
			{
				flag2 = true;
			}
			else
			{
				switch (voiceData.cfg.Voicetype)
				{
				case 1:
				{
					Entity entity4 = PawnUtil.LocalRoleEntity(m_world);
					if (entity4 != null && entity4.ID == m_roleEntityId)
					{
						flag2 = true;
						flag = true;
					}
					break;
				}
				case 2:
					flag2 = true;
					flag = true;
					break;
				case 31:
					flag2 = true;
					break;
				case 32:
				{
					Entity? entity3 = PawnUtil.LocalRoleEntity(m_world);
					RoleAvatarInfoComponent roleAvatarInfoComponent2 = ((entity3 != null) ? entity3.GetComponent<RoleAvatarInfoComponent>() : null);
					RoleAvatarInfoComponent component2 = entity.GetComponent<RoleAvatarInfoComponent>();
					if (roleAvatarInfoComponent2 != null && component2 != null && roleAvatarInfoComponent2.GroupId == component2.GroupId)
					{
						flag2 = true;
					}
					break;
				}
				case 33:
				{
					Entity? entity2 = PawnUtil.LocalRoleEntity(m_world);
					RoleAvatarInfoComponent roleAvatarInfoComponent = ((entity2 != null) ? entity2.GetComponent<RoleAvatarInfoComponent>() : null);
					RoleAvatarInfoComponent component = entity.GetComponent<RoleAvatarInfoComponent>();
					if (roleAvatarInfoComponent != null && component != null && roleAvatarInfoComponent.GroupId != component.GroupId)
					{
						flag2 = true;
					}
					break;
				}
				default:
					flag2 = true;
					break;
				}
			}
			if ((entity != null) & flag2)
			{
				flag = true;
			}
		}
		if (!flag2)
		{
			return false;
		}
		int roleCfgId = (int)m_roleCfgId;
		int num = m_overrideSkinId;
		if (entity != null)
		{
			RoleAndWeaponSkinComponent component3 = entity.GetComponent<RoleAndWeaponSkinComponent>();
			if (component3 != null)
			{
				num = component3.RoleSkinId;
			}
		}
		if (voiceData.cfg.HeroID != 0 && voiceData.cfg.HeroID != roleCfgId)
		{
			return false;
		}
		if (voiceData.cfg.SkinID != 0 && voiceData.cfg.SkinID != num)
		{
			return false;
		}
		uint num2 = entity?.ID ?? m_roleEntityId;
		VoiceEventDescriptor descriptor = voiceData.ToDescriptor();
		if (descriptor.EventId != 0 && m_pendingEventIds.Contains(descriptor.EventId))
		{
			return false;
		}
		VoicePriorityController.Decision decision = VoicePriorityController.Evaluate(m_runtimeState, descriptor, m_runtimeState.LogicalTimeMs);
		if (!decision.ShouldPlay)
		{
			return false;
		}
		bool flag3 = decision.ShouldInterrupt && (m_activeEntityId == 0 || m_activeEntityId == num2);
		if (decision.ShouldInterrupt)
		{
		}
		if (flag3)
		{
			InterruptActiveQueue();
		}
		VoiceCooldownSnapshot snapshot = m_runtimeState.CaptureSnapshot(descriptor);
		m_runtimeState.MarkEventPlayed(descriptor, m_runtimeState.LogicalTimeMs);
		bool flag4 = m_listPlayQueue.Count == 0;
		bool flag5 = flag3;
		if (!flag4 && !flag5)
		{
			m_runtimeState.RestoreSnapshot(snapshot);
			return false;
		}
		bool flag6;
		if (flag && entity != null)
		{
			flag6 = TryAddVoicePlayData(entity, voiceData, flag5, descriptor, snapshot, useThirdPersonEvent);
			if (flag6)
			{
				num2 = entity.ID;
			}
			else
			{
				flag6 = TryAddVoicePlayData(voiceData, flag5, descriptor, snapshot, useThirdPersonEvent);
				num2 = m_roleEntityId;
			}
		}
		else
		{
			flag6 = TryAddVoicePlayData(voiceData, flag5, descriptor, snapshot, useThirdPersonEvent);
		}
		if (!flag6)
		{
			m_runtimeState.RestoreSnapshot(snapshot);
			return false;
		}
		if (descriptor.EventId != 0)
		{
			m_pendingEventIds.Add(descriptor.EventId);
		}
		if (flag4 | flag5)
		{
			ProcessQueueFront();
		}
		return true;
	}

	public void Stop()
	{
		if (m_bInit && m_listPlayQueue.Count > 0)
		{
			VoicePlayData voicePlayData = m_listPlayQueue.get_Item(0);
			if (voicePlayData.isPlaying)
			{
				voicePlayData.Stop();
			}
			CleanupPendingVoice(voicePlayData);
			m_listPlayQueue.RemoveAt(0);
			voicePlayData.OnRelease();
			GenericPool<VoicePlayData>.Release(voicePlayData);
			m_runtimeState.ClearActiveEvent();
			m_activeEntityId = 0u;
			ProcessQueueFront();
		}
	}

	private bool TryAddVoicePlayData(Entity entity, VoiceData voiceData, bool prepend, VoiceEventDescriptor descriptor, VoiceCooldownSnapshot snapshot, bool useThirdPersonEvent)
	{
		EntityActor entityActor = m_world?.GetEntityActor<IEntityActor>(entity) as EntityActor;
		if (entityActor == null || !(entityActor is IAudioHandler audioHandler))
		{
			return false;
		}
		GameObject akGameObj = audioHandler.GetAkGameObj();
		if (akGameObj == null)
		{
			return false;
		}
		VoicePlayData voicePlayData = CreateVoicePlayData(voiceData, akGameObj, entity.ID, descriptor, snapshot, useThirdPersonEvent);
		EnqueueVoicePlayData(voicePlayData, prepend);
		return true;
	}

	private bool TryAddVoicePlayData(VoiceData voiceData, bool prepend, VoiceEventDescriptor descriptor, VoiceCooldownSnapshot snapshot, bool useThirdPersonEvent)
	{
		GameObject voxGlobalObject = AudioManager.Instance.VoxGlobalObject;
		if (voxGlobalObject == null)
		{
			return false;
		}
		VoicePlayData voicePlayData = CreateVoicePlayData(voiceData, voxGlobalObject, m_roleEntityId, descriptor, snapshot, useThirdPersonEvent);
		EnqueueVoicePlayData(voicePlayData, prepend);
		return true;
	}

	private VoicePlayData CreateVoicePlayData(VoiceData voiceData, GameObject akGameObject, uint ownerEntityId, VoiceEventDescriptor descriptor, VoiceCooldownSnapshot snapshot, bool useThirdPersonEvent)
	{
		VoicePlayData voicePlayData = GenericPool<VoicePlayData>.Get();
		voicePlayData.voiceData = voiceData;
		voicePlayData.akGobj = akGameObject;
		voicePlayData.OwnerEntityId = ownerEntityId;
		voicePlayData.Descriptor = descriptor;
		voicePlayData.HasDescriptor = true;
		voicePlayData.CooldownSnapshot = snapshot;
		voicePlayData.HasCooldownSnapshot = true;
		voicePlayData.UseThirdPersonEvent = useThirdPersonEvent;
		return voicePlayData;
	}

	private void CleanupPendingVoice(VoicePlayData playData)
	{
		if (playData == null)
		{
			return;
		}
		if (playData.HasCooldownSnapshot)
		{
			m_runtimeState.RestoreSnapshot(playData.CooldownSnapshot);
			playData.HasCooldownSnapshot = false;
		}
		if (playData.HasDescriptor)
		{
			int eventId = playData.Descriptor.EventId;
			if (eventId != 0)
			{
				m_pendingEventIds.Remove(eventId);
			}
		}
	}

	private void EnqueueVoicePlayData(VoicePlayData voicePlayData, bool prepend)
	{
		if (prepend && m_listPlayQueue.Count > 0)
		{
			m_listPlayQueue.Insert(0, voicePlayData);
		}
		else
		{
			m_listPlayQueue.Add(voicePlayData);
		}
	}

	private void InterruptActiveQueue()
	{
		if (m_listPlayQueue == null || m_listPlayQueue.Count == 0)
		{
			return;
		}
		for (int i = 0; i < m_listPlayQueue.Count; i++)
		{
			VoicePlayData voicePlayData = m_listPlayQueue.get_Item(i);
			if (i == 0 && voicePlayData.isPlaying)
			{
				voicePlayData.Stop();
			}
			CleanupPendingVoice(voicePlayData);
			voicePlayData.OnRelease();
			GenericPool<VoicePlayData>.Release(voicePlayData);
		}
		m_listPlayQueue.Clear();
		m_runtimeState.ClearActiveEvent();
		m_activeEntityId = 0u;
	}

	private VoiceData GetVoiceDataByCfgId(int cfgId)
	{
		foreach (VoiceData item in m_listVoice)
		{
			if (item.cfg != null && item.cfg.Id == cfgId)
			{
				return item;
			}
		}
		return null;
	}

	public void OnUpdate(float deltaTime)
	{
		if (!m_bInit)
		{
			return;
		}
		m_runtimeState.Advance(deltaTime);
		for (int num = m_coolingVoices.Count - 1; num >= 0; num--)
		{
			VoiceData voiceData = m_coolingVoices.get_Item(num);
			voiceData.OnUpdate(deltaTime);
			if (!voiceData.IsPlaying)
			{
				m_coolingVoices.RemoveAt(num);
			}
		}
		ProcessQueueFront();
		UpdateIdleVoice(deltaTime);
	}

	private void ProcessQueueFront()
	{
		int num = 0;
		while (m_listPlayQueue.Count > 0 && num < 16)
		{
			num++;
			VoicePlayData voicePlayData = m_listPlayQueue.get_Item(0);
			if (voicePlayData == null)
			{
				m_listPlayQueue.RemoveAt(0);
				continue;
			}
			if (voicePlayData.isPlaying)
			{
				m_activeEntityId = voicePlayData.OwnerEntityId;
				return;
			}
			if (voicePlayData.isFinish)
			{
				CleanupPendingVoice(voicePlayData);
				m_runtimeState.ClearActiveEvent();
				m_activeEntityId = 0u;
				m_listPlayQueue.RemoveAt(0);
				voicePlayData.OnRelease();
				GenericPool<VoicePlayData>.Release(voicePlayData);
				continue;
			}
			long logicalTimeMs = m_runtimeState.LogicalTimeMs;
			if (voicePlayData.ShouldDelayRetry(logicalTimeMs))
			{
				m_activeEntityId = 0u;
				return;
			}
			switch (voicePlayData.TryPlay(logicalTimeMs))
			{
			default:
				return;
			case VoicePlayData.VoicePlayStartResult.Success:
				if (voicePlayData.HasDescriptor)
				{
					VoiceEventDescriptor descriptor = voicePlayData.Descriptor;
					m_runtimeState.MarkEventPlayed(descriptor, logicalTimeMs);
					m_runtimeState.SetActiveEvent(descriptor.EventId, descriptor.Priority, logicalTimeMs);
				}
				else if (voicePlayData.voiceData != null && voicePlayData.voiceData.cfg != null)
				{
					VoiceEventDescriptor descriptor2 = (voicePlayData.Descriptor = voicePlayData.voiceData.ToDescriptor());
					voicePlayData.HasDescriptor = true;
					m_runtimeState.MarkEventPlayed(descriptor2, logicalTimeMs);
					m_runtimeState.SetActiveEvent(descriptor2.EventId, descriptor2.Priority, logicalTimeMs);
				}
				if (voicePlayData.voiceData != null && voicePlayData.voiceData.IsPlaying && !m_coolingVoices.Contains(voicePlayData.voiceData))
				{
					m_coolingVoices.Add(voicePlayData.voiceData);
				}
				voicePlayData.HasCooldownSnapshot = false;
				m_activeEntityId = voicePlayData.OwnerEntityId;
				return;
			case VoicePlayData.VoicePlayStartResult.Retry:
				if (m_runtimeState.HasActiveEvent)
				{
					m_runtimeState.ClearActiveEvent();
				}
				m_activeEntityId = 0u;
				return;
			case VoicePlayData.VoicePlayStartResult.Abort:
				CleanupPendingVoice(voicePlayData);
				m_listPlayQueue.RemoveAt(0);
				voicePlayData.OnRelease();
				GenericPool<VoicePlayData>.Release(voicePlayData);
				m_runtimeState.ClearActiveEvent();
				m_activeEntityId = 0u;
				break;
			}
		}
		if (m_listPlayQueue.Count == 0)
		{
			m_activeEntityId = 0u;
		}
		else
		{
			_ = 16;
		}
	}

	private void LoadRoleVoiceConfig()
	{
		if (m_roleEntityId == 0 || m_roleCfgId == 0)
		{
			return;
		}
		Tables tables = PbConfigManager.GetTables();
		if (tables.TbRoleBase.Get((int)m_roleCfgId) == null)
		{
			return;
		}
		Dictionary<int, int> dictionary = CollectionPool<Dictionary<int, int>, KeyValuePair<int, int>>.Get();
		_ = m_listVoice?.Count;
		int roleCfgId = (int)m_roleCfgId;
		try
		{
			foreach (VoiceConfig data in tables.TbVoiceConfig.DataList)
			{
				if (data.HeroID == 0 || data.HeroID == roleCfgId)
				{
					if (!dictionary.TryGetValue(data.TriggerType, out var value))
					{
						value = 1;
					}
					VoiceData voiceData = GenericPool<VoiceData>.Get();
					voiceData.OnInit(data, value);
					value += data.VoiceProbability + 1;
					dictionary.set_Item(data.TriggerType, value);
					m_listVoice.Add(voiceData);
					RegisterVoiceData(voiceData);
				}
			}
		}
		finally
		{
			CollectionPool<Dictionary<int, int>, KeyValuePair<int, int>>.Release(dictionary);
		}
	}

	private void UpdateIdleVoice(float deltaTime)
	{
		if (m_world == null || !LevelUtils.ChecKWorldValid(m_world) || m_roleEntityId == 0)
		{
			return;
		}
		Entity entity = m_world.GetEntity(m_roleEntityId);
		if (entity == null || PawnUtil.IsDead(entity) || m_world.IsStandalone || !LevelUtils.CheckMatchPhase(m_world, EGameMatchPhaseExtend.kMatchRoundInProgress) || Main.Client.MonoSingleton<GameStateMgr>.Instance.GetCurrentState() != 6)
		{
			return;
		}
		m_idleVoiceTimer += deltaTime;
		if (m_idleVoiceTimer < m_PeriodTime)
		{
			return;
		}
		m_idleVoiceTimer = 0f;
		if (m_runtimeState.HasActiveEvent || (m_listPlayQueue != null && m_listPlayQueue.Count > 0) || IsEntityInCombat(m_roleEntityId))
		{
			m_passiveVoiceCooldownTimer = 10f;
			return;
		}
		if (m_passiveVoiceCooldownTimer > 0f)
		{
			m_passiveVoiceCooldownTimer = Mathf.Max(0f, m_passiveVoiceCooldownTimer - m_PeriodTime);
			if (m_passiveVoiceCooldownTimer > 0f)
			{
				return;
			}
		}
		IAudioService service = m_world.GetService<IAudioService>(EServiceType.AudioService);
		if (service == null)
		{
			return;
		}
		if (IsLowHp(m_roleEntityId))
		{
			if (service.PostVoiceEx(m_world, m_roleEntityId, VoiceType.LowHP))
			{
				m_passiveVoiceCooldownTimer = 10f;
			}
		}
		else if (service.PostVoiceEx(m_world, m_roleEntityId, VoiceType.Idle))
		{
			m_passiveVoiceCooldownTimer = 10f;
		}
	}

	private bool HasIdleVoiceConfigured(IAudioService audioService)
	{
		if (audioService == null)
		{
			return false;
		}
		int roleCfgId = (int)m_roleCfgId;
		if (roleCfgId <= 0)
		{
			return false;
		}
		int skinId = ResolveCurrentSkinId();
		string eventName;
		return audioService.TryGetVoiceEventByHeroSkin(roleCfgId, skinId, 13, out eventName);
	}

	private int ResolveCurrentSkinId()
	{
		int num = m_overrideSkinId;
		if (num > 0)
		{
			return num;
		}
		if (m_world == null || m_roleEntityId == 0)
		{
			return num;
		}
		Entity entity = m_world.GetEntity(m_roleEntityId);
		if (entity == null)
		{
			return num;
		}
		RoleAndWeaponSkinComponent component = entity.GetComponent<RoleAndWeaponSkinComponent>();
		if (component != null && component.RoleSkinId != 0)
		{
			num = component.RoleSkinId;
		}
		return num;
	}

	private bool ShouldTriggerLowHp(IAudioService audioService)
	{
		if (audioService == null)
		{
			return false;
		}
		return IsLowHp(m_roleEntityId);
	}

	private bool HasLowHpVoiceConfigured(IAudioService audioService)
	{
		int roleCfgId = (int)m_roleCfgId;
		if (roleCfgId <= 0)
		{
			return false;
		}
		int skinId = ResolveCurrentSkinId();
		string eventName;
		return audioService.TryGetVoiceEventByHeroSkin(roleCfgId, skinId, 15, out eventName);
	}

	private bool IsLowHp(uint roleId)
	{
		if (m_world == null || roleId == 0)
		{
			return false;
		}
		float finalPropertyValue = PropertyUtils.GetFinalPropertyValue(m_world, roleId, EPropertyEnum.MaxHealth, (GamePlayTagContainerCfg)null, (List<BDRaisePropertyValue>)null, 1f, false);
		if (finalPropertyValue <= Mathf.Epsilon)
		{
			return false;
		}
		float num = PropertyUtils.GetFinalPropertyValue(m_world, roleId, EPropertyEnum.Health, (GamePlayTagContainerCfg)null, (List<BDRaisePropertyValue>)null, 1f, false);
		if (num < 0f)
		{
			num = 0f;
		}
		float num2 = num / finalPropertyValue;
		if (num2 > 0f)
		{
			return num2 <= 0.35f;
		}
		return false;
	}

	private bool IsEntityInCombat(uint entityId)
	{
		if (m_world == null || entityId == 0)
		{
			return false;
		}
		Entity entity = m_world.GetEntity(entityId);
		if (entity == null)
		{
			return false;
		}
		RoleAvatarInfoComponent component = entity.GetComponent<RoleAvatarInfoComponent>();
		if (component == null)
		{
			return false;
		}
		Entity entity2 = m_world.GetEntity(component.PlayerEntityId);
		if (entity2 == null)
		{
			return false;
		}
		PlayerCombatComponent component2 = entity2.GetComponent<PlayerCombatComponent, Game>();
		if (component2 != null)
		{
			return component2.GetPlayerCombatState == EPlayerCombatState.InCombat;
		}
		return false;
	}

	private static bool IsHeroSkinMatch(VoiceData voiceData, int heroId, int skinId)
	{
		if (voiceData.cfg == null)
		{
			return false;
		}
		if (voiceData.cfg.HeroID != 0 && voiceData.cfg.HeroID != heroId)
		{
			return false;
		}
		if (voiceData.cfg.SkinID == 0)
		{
			return true;
		}
		return voiceData.cfg.SkinID == skinId;
	}

	private IEnumerable<VoiceData> EnumerateVoiceCandidates(int triggerType)
	{
		if (!m_triggerGroupMap.TryGetValue(triggerType, out var value))
		{
			yield break;
		}
		foreach (VoiceGroupCache item in value)
		{
			foreach (VoiceData item2 in item.EnumerateCandidates(s_candidateBuffer))
			{
				yield return item2;
			}
		}
	}

	private void RegisterVoiceData(VoiceData voiceData)
	{
		if (voiceData == null || voiceData.cfg == null)
		{
			return;
		}
		int groupId = voiceData.GroupId;
		int triggerType = voiceData.TriggerType;
		int num = ((groupId != 0) ? groupId : (-voiceData.cfg.Id));
		if (!m_groupCacheMap.TryGetValue(num, out var value))
		{
			value = new VoiceGroupCache(num, groupId, triggerType);
			m_groupCacheMap.set_Item(num, value);
			if (!m_triggerGroupMap.TryGetValue(triggerType, out var value2))
			{
				value2 = new List<VoiceGroupCache>();
				m_triggerGroupMap.set_Item(triggerType, value2);
			}
			value2.Add(value);
		}
		value.AddVoice(voiceData);
	}

	[Conditional("LOG_NORMAL")]
	internal static void DebugLog(string message)
	{
		_ = s_enableDebugLog;
	}
}
