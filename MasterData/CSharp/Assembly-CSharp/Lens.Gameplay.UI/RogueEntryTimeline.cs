using System;
using Azur.Gameplay.Timeline;
using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;
using UnityEngine.Rendering.Azur;

namespace Lens.Gameplay.UI;

public class RogueEntryTimeline : TimelineModule
{
	private const string ScenePath = "Assets/ResourcesAssets/Program/UIScene/Standlone/Rogue/pre_rogue_ui_01.prefab";

	private const string MobileScenePath = "Assets/ResourcesAssets/Program/UIScene/Mobile/Rogue/pre_rogue_ui_01.prefab";

	private const string Clip_Start = "uirogue_start";

	private const string Clip_Loop = "uirogue_loop";

	private const string Clip_Action01 = "uirogue_loop_action01";

	private const string Clip_Action02 = "uirogue_loop_action02";

	private int m_loopNumber;

	private int m_randomLoopNumber;

	private int m_randomActionId;

	private bool m_cutinOpened;

	public void Init(Action onLoaded)
	{
		UIManager.OpenCutin(1);
		m_cutinOpened = true;
		string scenePath = (AppConfigManager.IsMobilePlatformForUI ? "Assets/ResourcesAssets/Program/UIScene/Mobile/Rogue/pre_rogue_ui_01.prefab" : "Assets/ResourcesAssets/Program/UIScene/Standlone/Rogue/pre_rogue_ui_01.prefab");
		InitTimeline(new InitLoadParams
		{
			TimelinePath = "Assets/ResourcesAssets/Timeline/UI/Rogue/199003",
			StateConfigPath = "UI/Rogue/199003/timeline_rogue_stateMachine.asset",
			InitState = "Start",
			ScenePath = scenePath,
			MainActor = new ActorLoadSpec
			{
				AssetType = EAssetType.Actor,
				HeroConfigId = 199003
			}
		}, () =>
		{
			SetSceneTime();
			SetVisible(visible: true);
			Play("Start");
			UISceneManager.SetSceneVisible();
			CloseCutin();
			onLoaded?.Invoke();
		});
		TimelineNextStateResolver = GetNextTimelineState;
	}

	public override void Destroy()
	{
		CloseCutin();
		base.Destroy();
	}

	private void CloseCutin()
	{
		if (m_cutinOpened)
		{
			m_cutinOpened = false;
			UIManager.CloseCutin();
		}
	}

	private void SetSceneTime()
	{
		if (!(SceneObj == null))
		{
			RealWeatherController componentInChildren = SceneObj.GetComponentInChildren<RealWeatherController>();
			if (!(componentInChildren == null))
			{
				float sceneTimeOfDay = GameTime.GetSceneTimeOfDay();
				componentInChildren.SetTime((sceneTimeOfDay > 600f && sceneTimeOfDay < 1800f) ? 1600f : 2200f);
			}
		}
	}

	private string GetNextTimelineState(string state, string clipName)
	{
		switch (clipName)
		{
		case "uirogue_start":
			m_randomLoopNumber = UnityEngine.Random.Range(2, 6);
			m_randomActionId = UnityEngine.Random.Range(1, 3);
			m_loopNumber = 0;
			return "Loop";
		case "uirogue_loop":
			m_loopNumber++;
			if (m_loopNumber > m_randomLoopNumber)
			{
				string result = ((m_randomActionId == 1) ? "Action01" : "Action02");
				m_randomActionId = UnityEngine.Random.Range(1, 3);
				m_loopNumber = 0;
				return result;
			}
			return "Loop";
		case "uirogue_loop_action01":
		case "uirogue_loop_action02":
			return "Loop";
		default:
			return null;
		}
	}
}
