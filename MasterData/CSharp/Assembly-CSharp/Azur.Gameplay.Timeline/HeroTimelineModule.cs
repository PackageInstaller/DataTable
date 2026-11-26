using System;
using Azur.Gameplay.PlayerModule;
using Lens.Gameplay.UI.Util;
using UnityEngine;
using UnityEngine.Playables;
using XLua;

namespace Azur.Gameplay.Timeline;

[LuaCallCSharp(GenFlag.No)]
public sealed class HeroTimelineModule : TimelineModule
{
	private const string StateConfigPath = "UI/Hero/timeline_hero_stateMachine.asset";

	private const string ScreenshotTimelineAssetName = "UI_ScreenShot_Initial";

	public void InitHeroTimeline(string timelinePath, string scenePath, string initState, string[] excludedStateIds, ActorLoadSpec actor, int weaponSkinId, bool forceLoop, Action onLoaded, string stateConfigPath = null, bool playOnLoaded = true)
	{
		InitTimeline(new InitLoadParams
		{
			Mode = ETimelineMode.StateMachine,
			StateConfigPath = (stateConfigPath ?? "UI/Hero/timeline_hero_stateMachine.asset"),
			TimelinePath = timelinePath,
			InitState = initState,
			ExcludedStateIds = excludedStateIds,
			ScenePath = scenePath,
			WeaponId = weaponSkinId,
			MainActor = actor,
			isForce = forceLoop,
			playOnLoaded = playOnLoaded
		}, onLoaded);
	}

	public void SetTimelineVisible(bool visible)
	{
		SetVisible(visible);
	}

	public void PlayState(string state, bool force)
	{
		if (force)
		{
			ForcePlay(state);
		}
		else
		{
			Play(state);
		}
	}

	public void RestartPlayback()
	{
		PlayableDirector activePlayableDirector = GetActivePlayableDirector();
		if (!(activePlayableDirector == null))
		{
			activePlayableDirector.time = 0.0;
			activePlayableDirector.Evaluate();
			activePlayableDirector.Play();
		}
	}

	public void StopPlayback()
	{
		GetActivePlayableDirector()?.Stop();
	}

	public bool IsTimelineLoading()
	{
		if (m_runtime != null)
		{
			return IsLoading();
		}
		return false;
	}

	public bool IsTimelineReady()
	{
		return IsInitialized;
	}

	public void Release()
	{
		Destroy();
	}

	public GameObject GetCurrentHeroActor()
	{
		return ActorHandle?.Asset as GameObject;
	}

	public void InitScreenshotTimeline(string timelinePath, int heroConfigId, AvatarData customAvatarData, Action onLoaded)
	{
		InitTimeline(new InitLoadParams
		{
			Mode = ETimelineMode.Simple,
			TimelinePath = timelinePath,
			InitClip = "UI_ScreenShot_Initial",
			MainActor = new ActorLoadSpec
			{
				AssetType = EAssetType.Actor,
				HeroConfigId = heroConfigId,
				Sex = (int)GameUtil.GetSexByHeroId(heroConfigId),
				CustomAvatarData = customAvatarData
			}
		}, onLoaded);
	}

	public void SetActorPositionAndRotation(Vector3 position, Vector3 rotation)
	{
		GameObject gameObject = ActorHandle?.Asset as GameObject;
		if (!(gameObject == null))
		{
			gameObject.transform.position = position;
			gameObject.transform.localEulerAngles = rotation;
		}
	}

	public void SetActorScale(Vector3 scale)
	{
		GameObject gameObject = ActorHandle?.Asset as GameObject;
		if (gameObject != null)
		{
			gameObject.transform.localScale = scale;
		}
	}
}
