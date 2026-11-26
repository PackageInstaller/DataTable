using System.Collections.Generic;
using Azur.Gameplay.Core.Misc;
using Gameplay.Modules.BigWorld.Core.Synchronizing;
using Protocal.Cs;

namespace Lens.Gameplay.Modules.BigWorld.Service;

public class PresentationNetwork : BaseNetwork
{
	private Dictionary<int, int> m_performIdMap;

	public override void InitNetwork(EntityHandle entityHandle)
	{
		base.InitNetwork(entityHandle);
	}

	public override void ChangePlayerNetworkState()
	{
		base.ChangePlayerNetworkState();
		m_performIdMap?.Clear();
	}

	public override void Dispose()
	{
		m_performIdMap?.Clear();
		base.Dispose();
	}

	public void OnDispatchEvent(DispatchEventMsg msg)
	{
		if (msg.eventType == 4)
		{
			PresentationUtility.SyncSkillNotice(m_EntityHandle, msg.intValue1, msg.intValue2);
		}
	}

	public void OnMediaPackPlay(MediaPackPlayMsg msg)
	{
		PresentationUtility.SyncMediaPackPlay(m_EntityHandle, msg.effectKey, Converter.ToFloat(msg.duration), (EEffectBindType)msg.bindType, msg.offset.ToClientPos());
	}

	public void OnCustomMediaPackPlay(CustomMediaPackPlayMsg msg)
	{
		PresentationUtility.SyncCustomMediaPackPlay(m_EntityHandle, (EMediaPackBattleEvent)msg.battleEvent);
	}

	public void OnDissolveEntity(DissolveEntityMsg msg)
	{
		PresentationUtility.SyncDissolveEntity(m_EntityHandle, Converter.ToFloat(msg.time), msg.isShow);
	}

	public void OnSetPrefabEffectActive(SetPrefabEffectActiveMsg msg)
	{
		PresentationUtility.SyncSetPrefabEffectActive(m_EntityHandle, msg.active, msg.effectNames, msg.meshNames);
	}

	public void OnPlayVoice(PlayVoiceMsg msg)
	{
		PresentationUtility.SyncPlayVoice(m_EntityHandle, msg.voiceId);
	}

	public void OnSetPerformAction(SetPerformActionMsg msg)
	{
		int value = PresentationUtility.SyncSetPerformAction(m_EntityHandle, (PresentationUtility.EPerformActionType)msg.actionType, msg.animName, Converter.ToFloat(msg.crossfadeTime), Converter.ToFloat(msg.waitTime), msg.hideHud, msg.needAutoStop, null);
		if (m_performIdMap == null)
		{
			m_performIdMap = new Dictionary<int, int>();
		}
		m_performIdMap.set_Item(msg.performID, value);
	}

	public void OnStopPerformAction(StopPerformActionMsg msg)
	{
		if (m_performIdMap != null && m_performIdMap.TryGetValue(msg.performID, out var value))
		{
			PresentationUtility.SyncStopPerformAction(m_EntityHandle.GetEntity<WorldEntity>(), value);
			m_performIdMap.Remove(msg.performID);
		}
	}
}
