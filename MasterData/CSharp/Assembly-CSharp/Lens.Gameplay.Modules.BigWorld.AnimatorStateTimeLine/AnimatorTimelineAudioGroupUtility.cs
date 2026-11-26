using System.Collections.Generic;

namespace Lens.Gameplay.Modules.BigWorld.AnimatorStateTimeLine;

public static class AnimatorTimelineAudioGroupUtility
{
	public static bool TryPassGroupCD(AnimatorTimelineAudioGroupScope scope, string groupId, AnimatorTimelineAudioGroupRuntimeContextSet contexts)
	{
		return contexts?.TryPassGroupCD(scope, groupId) ?? true;
	}

	public static void TryPlayEnter(EntityHandle entity, AnimatorTimelineAudioGroupScope scope, string groupId, AnimatorTimelineAudioGroupRuntimeContextSet contexts)
	{
		AnimatorTimelineAudioGroupInfo animatorTimelineAudioGroupInfo = contexts?.GetGroupById(scope, groupId);
		if (animatorTimelineAudioGroupInfo != null && !string.IsNullOrEmpty(animatorTimelineAudioGroupInfo.enterAudioEvent) && contexts.TryPassEnterCD(scope, animatorTimelineAudioGroupInfo))
		{
			TryPlay(entity, animatorTimelineAudioGroupInfo.enterAudioEvent);
		}
	}

	public static void TryPlayExit(EntityHandle entity, AnimatorTimelineAudioGroupScope scope, string groupId, AnimatorTimelineAudioGroupRuntimeContextSet contexts)
	{
		AnimatorTimelineAudioGroupInfo animatorTimelineAudioGroupInfo = contexts?.GetGroupById(scope, groupId);
		if (animatorTimelineAudioGroupInfo != null && !string.IsNullOrEmpty(animatorTimelineAudioGroupInfo.exitAudioEvent) && contexts.TryPassExitCD(scope, animatorTimelineAudioGroupInfo))
		{
			TryPlay(entity, animatorTimelineAudioGroupInfo.exitAudioEvent);
		}
	}

	public static void ResetSharedRuntime()
	{
		AnimatorTimelineSharedAudioGroupRuntimeRegistry.Reset();
	}

	internal static bool TryPassCD(Dictionary<string, float> playTimes, string key, int cdMs)
	{
		if (string.IsNullOrEmpty(key) || cdMs <= 0)
		{
			return true;
		}
		float globalTime = TimeManager.globalTime;
		if (playTimes.TryGetValue(key, out var value) && globalTime - value < (float)cdMs * 0.001f)
		{
			return false;
		}
		playTimes.set_Item(key, globalTime);
		return true;
	}

	private static void TryPlay(EntityHandle entity, string audioEventName)
	{
		if (entity == null || !entity.IsValid() || string.IsNullOrEmpty(audioEventName))
		{
			return;
		}
		Entity entity2 = entity.GetEntity<Entity>();
		if (entity2 != null && (!(entity2 is UIHeroEntity uIHeroEntity) || uIHeroEntity.uiHeroEntityData.entityEntranceType != EUIEntityEntranceType.Situation) && !(entity2.data is AliveData { IsMute: not false }))
		{
			string entityAudioEventName = GetEntityAudioEventName(entity2, audioEventName);
			if (!string.IsNullOrEmpty(entityAudioEventName))
			{
				EntitySoundUtility.Play(entity, entityAudioEventName);
			}
		}
	}

	private static string GetEntityAudioEventName(Entity entity, string audioEventName)
	{
		if (!EntityUtility.IsPlayerCampMainControl(entity.data as AliveData))
		{
			return audioEventName + "_3P";
		}
		return audioEventName;
	}
}
