using System;
using System.Collections.Generic;
using Azur.Gameplay.Log;
using Lens.Framework;
using Lens.Framework.Avatar;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.World.PerformAction;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class PresentationUtility
{
	public enum EPerformActionType
	{
		PlayAnimation,
		PlayAnimBySetInt
	}

	private static List<EffectControl> m_effectControlList = new List<EffectControl>();

	public static void SyncSkillNotice(EntityHandle entity, int skillId, int time)
	{
		if (skillId != 0)
		{
			SkillNoticeArgs skillNoticeArgs = ClassManager.Get<SkillNoticeArgs>();
			skillNoticeArgs.skillId = skillId;
			skillNoticeArgs.time = time;
			EntityManager.MainPlayer.GetEntity<AliveEntity>().DispatchUIEvent(EUIEventType.SkillNotice, skillNoticeArgs);
			_ = AzurWorld.Instance.IsMulitPlayerOnlineMode;
			if (entity.GetEntity<AliveEntity>().shouldSync)
			{
				ServiceProxy.Instance.Get<PresentationService>().SendSkillNotice(entity.GetEntity<AliveEntity>().data.UUID, skillId, time);
			}
		}
	}

	public static int SyncMediaPackPlay(EntityHandle entity, string effectKey, float duration, EEffectBindType bindType, Vector3 offset)
	{
		if (string.IsNullOrEmpty(effectKey))
		{
			return 0;
		}
		int num = MediaPackUtility.MediaPackPlay(effectKey, entity, duration, Vector3.zero, bindType, "", offset);
		_ = AzurWorld.Instance.IsMulitPlayerOnlineMode;
		if (num != 0 && entity.GetEntity<AliveEntity>().shouldSync)
		{
			ServiceProxy.Instance.Get<PresentationService>().SendMediaPackPlay(entity.GetEntity<AliveEntity>().data.UUID, effectKey, duration, bindType, offset);
		}
		return num;
	}

	public static void SyncCustomMediaPackPlay(EntityHandle entity, EMediaPackBattleEvent battleEvent)
	{
		MediaPackUtility.CustomMediaPackPlay(entity, battleEvent);
		_ = AzurWorld.Instance.IsMulitPlayerOnlineMode;
		if (entity.GetEntity<AliveEntity>().shouldSync)
		{
			ServiceProxy.Instance.Get<PresentationService>().SendCustomMediaPackPlay(entity.GetEntity<AliveEntity>().data.UUID, battleEvent);
		}
	}

	public static void SyncDissolveEntity(EntityHandle entity, float time, bool isShow)
	{
		WorldHelper.DissolveEntityNew(entity, destroy: false, time, isShow);
		_ = AzurWorld.Instance.IsMulitPlayerOnlineMode;
		if (entity.GetEntity<AliveEntity>().shouldSync)
		{
			ServiceProxy.Instance.Get<PresentationService>().SendDissolveEntity(entity.GetEntity<AliveEntity>().data.UUID, time, isShow);
		}
	}

	public static void SyncSetPrefabEffectActive(EntityHandle entity, bool active, List<string> effectNames, List<string> meshNames)
	{
		bool flag = false;
		IModel model = entity.GetEntity<AliveEntity>().model;
		ActiveBevAgent activeBevAgent = model.agentProxy.Get<ActiveBevAgent>();
		if (effectNames != null && effectNames.Count > 0)
		{
			for (int i = 0; i < effectNames.Count; i++)
			{
				EffectControl effectControl = model.Get<EffectControl>(effectNames.get_Item(i));
				if ((bool)effectControl)
				{
					activeBevAgent.ApplyActive(effectControl.gameObject, active);
					flag = true;
				}
			}
		}
		if (meshNames != null && meshNames.Count > 0)
		{
			for (int j = 0; j < meshNames.Count; j++)
			{
				Renderer renderer = model.Get<Renderer>(meshNames.get_Item(j));
				if ((bool)renderer)
				{
					activeBevAgent.ApplyActive(renderer.gameObject, active);
					flag = true;
				}
			}
		}
		_ = AzurWorld.Instance.IsMulitPlayerOnlineMode;
		if (flag && entity.GetEntity<AliveEntity>().shouldSync)
		{
			ServiceProxy.Instance.Get<PresentationService>().SendSetPrefabEffectActive(entity.GetEntity<AliveEntity>().data.UUID, active, effectNames, meshNames);
		}
	}

	public static void SyncPlayVoice(EntityHandle entity, int voiceId)
	{
		if (voiceId != 0)
		{
			AliveVoiceManager.PlayVoice(voiceId);
			_ = AzurWorld.Instance.IsMulitPlayerOnlineMode;
			if (entity.GetEntity<AliveEntity>().shouldSync)
			{
				ServiceProxy.Instance.Get<PresentationService>().SendPlayVoice(entity.GetEntity<AliveEntity>().data.UUID, voiceId);
			}
		}
	}

	public static int SyncSetPerformAction(EntityHandle entity, EPerformActionType actionType, string animName, float crossfadeTime, float waitTime, bool hideHud, bool needAutoStop, Action<int, bool> onPerformEnd)
	{
		if (entity == null || string.IsNullOrEmpty(animName))
		{
			return 0;
		}
		BasePerformAction basePerformAction = null;
		switch (actionType)
		{
		case EPerformActionType.PlayAnimation:
		{
			PlayAnimationAction playAnimationAction = ClassManager.Get<PlayAnimationAction>();
			playAnimationAction.SetParam(animName, crossfadeTime, waitTime, needAutoStop);
			playAnimationAction.EntityId = entity.GetEntity<AliveEntity>().data.entityId;
			basePerformAction = playAnimationAction;
			break;
		}
		case EPerformActionType.PlayAnimBySetInt:
		{
			PlayAnimBySetIntAction playAnimBySetIntAction = ClassManager.Get<PlayAnimBySetIntAction>();
			playAnimBySetIntAction.SetParam(animName, waitTime, hideHud, needAutoStop);
			playAnimBySetIntAction.EntityId = entity.GetEntity<AliveEntity>().data.entityId;
			basePerformAction = playAnimBySetIntAction;
			break;
		}
		default:
			MJLog.LogError("SyncSetPerformAction Invalid actionType: {0}", actionType);
			break;
		}
		if (basePerformAction == null)
		{
			return 0;
		}
		if (onPerformEnd != null)
		{
			basePerformAction.SetEndCall(onPerformEnd);
		}
		int num = entity.GetEntity<WorldEntity>().worldData.PerformProperty.SetPerformAction(basePerformAction);
		if (entity.GetEntity<WorldEntity>().shouldSync)
		{
			ServiceProxy.Instance.Get<PresentationService>().SendSetPerformAction(entity.GetEntity<WorldEntity>().data.UUID, actionType, animName, crossfadeTime, waitTime, hideHud, needAutoStop, num);
		}
		return num;
	}

	public static void SyncStopPerformAction(WorldEntity entity, int performID)
	{
		if (entity != null && performID != 0)
		{
			entity.worldData.PerformProperty.StopPerformAction(performID);
			_ = AzurWorld.Instance.IsMulitPlayerOnlineMode;
			if (entity.shouldSync)
			{
				ServiceProxy.Instance.Get<PresentationService>().SendStopPerformAction(entity.data.UUID, performID);
			}
		}
	}
}
