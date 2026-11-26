using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Flows;
using Gameplay.Utility;
using Lens.Gameplay.Modules.BigWorld;
using Protocal.Cs;
using Protocal.ProtoID;
using UnityEngine;

public class PresentationService : BaseService, IServiceUpdate, IService
{
	private Dictionary<ulong, List<SetPrefabEffectActiveMsg>> m_prefabEffectActiveCache = new Dictionary<ulong, List<SetPrefabEffectActiveMsg>>();

	private HashSet<ulong> m_entityFlags = new HashSet<ulong>();

	private PresentationMsgs m_pendingMsgs;

	public float updateFrequency => 15f;

	private PresentationMsgs GetOrCreateMsg()
	{
		if (m_pendingMsgs == null)
		{
			m_pendingMsgs = ProtoFactory.Get<PresentationMsgs>();
		}
		return m_pendingMsgs;
	}

	public override void InitService()
	{
		base.InitService();
		AddNetListener(CSProtoIDType.SCProtoPresentationMsgsNtf, OnPresentationMsgsNtf);
		GameFlow.flowEvent.RegisterEvent(EGameFlowEvent.CutWorldStart, OnCutWorldStart);
	}

	private void Clear()
	{
		ClearPendingMsgs();
		foreach (KeyValuePair<ulong, List<SetPrefabEffectActiveMsg>> item in m_prefabEffectActiveCache)
		{
			List<SetPrefabEffectActiveMsg> value = item.Value;
			RecyclePrefabEffects(value);
			value.Clear();
			AzurCollectionPool<List<SetPrefabEffectActiveMsg>, SetPrefabEffectActiveMsg>.Release(value);
		}
		m_prefabEffectActiveCache.Clear();
		m_entityFlags.Clear();
	}

	private void ClearPendingMsgs()
	{
		if (m_pendingMsgs != null)
		{
			ProtoFactory.Recycle(m_pendingMsgs);
			m_pendingMsgs = ProtoFactory.Get<PresentationMsgs>();
		}
	}

	private static void RecyclePrefabEffects(List<SetPrefabEffectActiveMsg> effectList)
	{
		if (effectList != null)
		{
			for (int i = 0; i < effectList.Count; i++)
			{
				effectList.get_Item(i)?.Release();
			}
		}
	}

	private void OnCutWorldStart(EGameFlowEvent id, VarList args)
	{
		Clear();
	}

	public override void Dispose()
	{
		base.Dispose();
		GameFlow.flowEvent.UnregisterEvent(EGameFlowEvent.CutWorldStart, OnCutWorldStart);
		Clear();
		if (m_pendingMsgs != null)
		{
			ProtoFactory.Recycle(m_pendingMsgs);
			m_pendingMsgs = null;
		}
	}

	public void OnUpdate(float deltaTime)
	{
		if (m_pendingMsgs != null && (m_pendingMsgs.dispatchEventMsgs.Count != 0 || m_pendingMsgs.mediaPackPlayMsgs.Count != 0 || m_pendingMsgs.customMediaPackPlayMsgs.Count != 0 || m_pendingMsgs.dissolveEntityMsgs.Count != 0 || m_pendingMsgs.setPrefabEffectActiveMsgs.Count != 0 || m_pendingMsgs.playVoiceMsgs.Count != 0 || m_pendingMsgs.setPerformActionMsgs.Count != 0 || m_pendingMsgs.stopPerformActionMs.Count != 0))
		{
			NetManager.SendMessage(CSProtoIDType.CSProtoPresentationMsgs, m_pendingMsgs, null, isMask: false);
			m_pendingMsgs = null;
		}
	}

	public void ClearPauseData()
	{
		ClearPendingMsgs();
	}

	public void SendSkillNotice(ulong uuid, int skillId, int time)
	{
		DispatchEventMsg dispatchEventMsg = ProtoFactory.Get<DispatchEventMsg>();
		dispatchEventMsg.unitId = uuid;
		dispatchEventMsg.eventType = 4u;
		dispatchEventMsg.intValue1 = skillId;
		dispatchEventMsg.intValue2 = time;
		GetOrCreateMsg().dispatchEventMsgs.Add(dispatchEventMsg);
	}

	public void SendMediaPackPlay(ulong uuid, string effectKey, float duration, EEffectBindType bindType, Vector3 offset)
	{
		MediaPackPlayMsg mediaPackPlayMsg = ProtoFactory.Get<MediaPackPlayMsg>();
		mediaPackPlayMsg.unitId = uuid;
		mediaPackPlayMsg.effectKey = effectKey;
		mediaPackPlayMsg.duration = Converter.ToInt(duration);
		mediaPackPlayMsg.SetBindType((uint)bindType);
		mediaPackPlayMsg.offset = offset.ToServerPos();
		GetOrCreateMsg().mediaPackPlayMsgs.Add(mediaPackPlayMsg);
	}

	public void SendCustomMediaPackPlay(ulong uuid, EMediaPackBattleEvent battleEvent)
	{
		CustomMediaPackPlayMsg customMediaPackPlayMsg = ProtoFactory.Get<CustomMediaPackPlayMsg>();
		customMediaPackPlayMsg.unitId = uuid;
		customMediaPackPlayMsg.battleEvent = (uint)battleEvent;
		GetOrCreateMsg().customMediaPackPlayMsgs.Add(customMediaPackPlayMsg);
	}

	public void SendDissolveEntity(ulong uuid, float time, bool isShow)
	{
		DissolveEntityMsg dissolveEntityMsg = ProtoFactory.Get<DissolveEntityMsg>();
		dissolveEntityMsg.unitId = uuid;
		dissolveEntityMsg.time = Converter.ToInt(time);
		dissolveEntityMsg.SetIsShow(isShow);
		GetOrCreateMsg().dissolveEntityMsgs.Add(dissolveEntityMsg);
	}

	public void SendSetPrefabEffectActive(ulong uuid, bool active, List<string> effectNames, List<string> meshNames)
	{
		SetPrefabEffectActiveMsg setPrefabEffectActiveMsg = ProtoFactory.Get<SetPrefabEffectActiveMsg>();
		setPrefabEffectActiveMsg.unitId = uuid;
		setPrefabEffectActiveMsg.SetActive(active);
		setPrefabEffectActiveMsg.effectNames.AddRange(effectNames);
		setPrefabEffectActiveMsg.meshNames.AddRange(meshNames);
		GetOrCreateMsg().setPrefabEffectActiveMsgs.Add(setPrefabEffectActiveMsg);
	}

	public void SendPlayVoice(ulong uuid, int voiceId)
	{
		PlayVoiceMsg playVoiceMsg = ProtoFactory.Get<PlayVoiceMsg>();
		playVoiceMsg.unitId = uuid;
		playVoiceMsg.voiceId = voiceId;
		GetOrCreateMsg().playVoiceMsgs.Add(playVoiceMsg);
	}

	public void SendSetPerformAction(ulong uuid, PresentationUtility.EPerformActionType actionType, string animName, float crossfadeTime, float waitTime, bool hideHud, bool needAutoStop, int performID)
	{
		SetPerformActionMsg setPerformActionMsg = ProtoFactory.Get<SetPerformActionMsg>();
		setPerformActionMsg.unitId = uuid;
		setPerformActionMsg.SetActionType((uint)actionType);
		setPerformActionMsg.animName = animName;
		switch (actionType)
		{
		case PresentationUtility.EPerformActionType.PlayAnimation:
			setPerformActionMsg.crossfadeTime = Converter.ToInt(crossfadeTime);
			break;
		case PresentationUtility.EPerformActionType.PlayAnimBySetInt:
			setPerformActionMsg.waitTime = Converter.ToInt(waitTime);
			setPerformActionMsg.SetHideHud(hideHud);
			break;
		}
		setPerformActionMsg.SetNeedAutoStop(needAutoStop);
		setPerformActionMsg.performID = performID;
		GetOrCreateMsg().setPerformActionMsgs.Add(setPerformActionMsg);
	}

	public void SendStopPerformAction(ulong uuid, int performID)
	{
		StopPerformActionMsg stopPerformActionMsg = ProtoFactory.Get<StopPerformActionMsg>();
		stopPerformActionMsg.unitId = uuid;
		stopPerformActionMsg.performID = performID;
		GetOrCreateMsg().stopPerformActionMs.Add(stopPerformActionMsg);
	}

	public void SetPresentationInfoData(ulong uuid, PresentationInfoData data)
	{
		m_entityFlags.Add(uuid);
		if (m_prefabEffectActiveCache.TryGetValue(uuid, out var value))
		{
			RecyclePrefabEffects(value);
			value.Clear();
		}
		if (data == null || data.prefabEffects == null || data.prefabEffects.Count == 0)
		{
			if (value != null)
			{
				AzurCollectionPool<List<SetPrefabEffectActiveMsg>, SetPrefabEffectActiveMsg>.Release(value);
			}
			return;
		}
		if (value == null)
		{
			value = AzurCollectionPool<List<SetPrefabEffectActiveMsg>, SetPrefabEffectActiveMsg>.Get();
			m_prefabEffectActiveCache.Add(uuid, value);
		}
		foreach (SetPrefabEffectActiveMsg prefabEffect in data.prefabEffects)
		{
			prefabEffect.Retain();
			value.Add(prefabEffect);
		}
	}

	public void SyncPresentation(ulong uuid, bool isMainControl)
	{
		m_entityFlags.Remove(uuid);
		if (!m_prefabEffectActiveCache.TryGetValue(uuid, out var value))
		{
			return;
		}
		if (!isMainControl)
		{
			foreach (SetPrefabEffectActiveMsg item in value)
			{
				HandleSetPrefabEffectActive(item);
			}
		}
		RecyclePrefabEffects(value);
		value.Clear();
		AzurCollectionPool<List<SetPrefabEffectActiveMsg>, SetPrefabEffectActiveMsg>.Release(value);
		m_prefabEffectActiveCache.Remove(uuid);
	}

	private void OnPresentationMsgsNtf(int errorcode, object msgdata)
	{
		if (!(msgdata is PresentationMsgs presentationMsgs))
		{
			return;
		}
		using (new ProfilerScopeName("PresentationService.OnPresentationMsgsNtf"))
		{
			foreach (DispatchEventMsg dispatchEventMsg in presentationMsgs.dispatchEventMsgs)
			{
				HandleDispatchEvent(dispatchEventMsg);
			}
			foreach (MediaPackPlayMsg mediaPackPlayMsg in presentationMsgs.mediaPackPlayMsgs)
			{
				HandleMediaPackPlay(mediaPackPlayMsg);
			}
			foreach (CustomMediaPackPlayMsg customMediaPackPlayMsg in presentationMsgs.customMediaPackPlayMsgs)
			{
				HandleCustomMediaPackPlay(customMediaPackPlayMsg);
			}
			foreach (DissolveEntityMsg dissolveEntityMsg in presentationMsgs.dissolveEntityMsgs)
			{
				HandleDissolveEntity(dissolveEntityMsg);
			}
			foreach (SetPrefabEffectActiveMsg setPrefabEffectActiveMsg in presentationMsgs.setPrefabEffectActiveMsgs)
			{
				HandleSetPrefabEffectActive(setPrefabEffectActiveMsg);
			}
			foreach (PlayVoiceMsg playVoiceMsg in presentationMsgs.playVoiceMsgs)
			{
				HandlePlayVoice(playVoiceMsg);
			}
			foreach (SetPerformActionMsg setPerformActionMsg in presentationMsgs.setPerformActionMsgs)
			{
				HandleSetPerformAction(setPerformActionMsg);
			}
			foreach (StopPerformActionMsg stopPerformActionM in presentationMsgs.stopPerformActionMs)
			{
				HandleStopPerformAction(stopPerformActionM);
			}
		}
	}

	private void HandleDispatchEvent(DispatchEventMsg msg)
	{
		if (msg != null)
		{
			AliveEntity aliveEntityByUUID = BaseService.GetAliveEntityByUUID(msg.unitId);
			if (aliveEntityByUUID != null && !aliveEntityByUUID.data.isMainControl)
			{
				aliveEntityByUUID.presentationNetwork?.OnDispatchEvent(msg);
			}
		}
	}

	private void HandleMediaPackPlay(MediaPackPlayMsg msg)
	{
		if (msg != null)
		{
			AliveEntity aliveEntityByUUID = BaseService.GetAliveEntityByUUID(msg.unitId);
			if (aliveEntityByUUID != null && !aliveEntityByUUID.data.isMainControl)
			{
				aliveEntityByUUID.presentationNetwork?.OnMediaPackPlay(msg);
			}
		}
	}

	private void HandleCustomMediaPackPlay(CustomMediaPackPlayMsg msg)
	{
		if (msg != null)
		{
			AliveEntity aliveEntityByUUID = BaseService.GetAliveEntityByUUID(msg.unitId);
			if (aliveEntityByUUID != null && !aliveEntityByUUID.data.isMainControl)
			{
				aliveEntityByUUID.presentationNetwork?.OnCustomMediaPackPlay(msg);
			}
		}
	}

	private void HandleDissolveEntity(DissolveEntityMsg msg)
	{
		if (msg != null)
		{
			AliveEntity aliveEntityByUUID = BaseService.GetAliveEntityByUUID(msg.unitId);
			if (aliveEntityByUUID != null && !aliveEntityByUUID.data.isMainControl)
			{
				aliveEntityByUUID.presentationNetwork?.OnDissolveEntity(msg);
			}
		}
	}

	private void HandleSetPrefabEffectActive(SetPrefabEffectActiveMsg msg)
	{
		if (msg == null)
		{
			return;
		}
		AliveEntity aliveEntityByUUID = BaseService.GetAliveEntityByUUID(msg.unitId);
		if (aliveEntityByUUID != null)
		{
			if (!aliveEntityByUUID.data.isMainControl)
			{
				aliveEntityByUUID.presentationNetwork?.OnSetPrefabEffectActive(msg);
			}
		}
		else if (m_entityFlags.Contains(msg.unitId))
		{
			if (!m_prefabEffectActiveCache.TryGetValue(msg.unitId, out var value))
			{
				value = AzurCollectionPool<List<SetPrefabEffectActiveMsg>, SetPrefabEffectActiveMsg>.Get();
				m_prefabEffectActiveCache.Add(msg.unitId, value);
			}
			msg.Retain();
			value.Add(msg);
		}
	}

	private void HandlePlayVoice(PlayVoiceMsg msg)
	{
		if (msg != null)
		{
			AliveEntity aliveEntityByUUID = BaseService.GetAliveEntityByUUID(msg.unitId);
			if (aliveEntityByUUID != null && !aliveEntityByUUID.data.isMainControl)
			{
				aliveEntityByUUID.presentationNetwork?.OnPlayVoice(msg);
			}
		}
	}

	private void HandleSetPerformAction(SetPerformActionMsg msg)
	{
		if (msg != null)
		{
			AliveEntity aliveEntityByUUID = BaseService.GetAliveEntityByUUID(msg.unitId);
			if (aliveEntityByUUID != null && !aliveEntityByUUID.data.isMainControl)
			{
				aliveEntityByUUID.presentationNetwork?.OnSetPerformAction(msg);
			}
		}
	}

	private void HandleStopPerformAction(StopPerformActionMsg msg)
	{
		if (msg != null)
		{
			AliveEntity aliveEntityByUUID = BaseService.GetAliveEntityByUUID(msg.unitId);
			if (aliveEntityByUUID != null && !aliveEntityByUUID.data.isMainControl)
			{
				aliveEntityByUUID.presentationNetwork?.OnStopPerformAction(msg);
			}
		}
	}
}
