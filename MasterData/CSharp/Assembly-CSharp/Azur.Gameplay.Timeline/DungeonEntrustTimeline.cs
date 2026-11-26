using System;
using Lens.Gameplay.Managers.CostumeChangeManager;
using Lens.Gameplay.UI.Util;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Rendering.Azur;

namespace Azur.Gameplay.Timeline;

public class DungeonEntrustTimeline : TimelineModule
{
	private Transform m_entityTransform;

	private RealWeatherController m_weatherController;

	private const string k_StateConfigPath = "UI/Entrust/timeline_entrust_stateMachine.asset";

	public void InitTimelineLoad(string scenePath, string timelinePath, string state, string[] excludedHeroTimelineStateIds, int heroConfigId, bool isFirstInit, Action<bool> onAllLoaded, Vector3 position, Vector3 rotate, float sceneTime, bool forceLoop)
	{
		InitTimeline(new InitLoadParams
		{
			StateConfigPath = "UI/Entrust/timeline_entrust_stateMachine.asset",
			TimelinePath = timelinePath,
			InitState = state,
			ExcludedStateIds = excludedHeroTimelineStateIds,
			ScenePath = scenePath,
			WeaponId = 0,
			MainActor = new ActorLoadSpec
			{
				AssetType = EAssetType.Actor,
				HeroConfigId = heroConfigId
			},
			isForce = forceLoop
		}, () =>
		{
			m_entityTransform = (TimelineHandle?.Asset as GameObject)?.transform;
			m_weatherController = (SceneHandle?.Asset as GameObject)?.GetComponentInChildren<RealWeatherController>();
			SetTimelinePos(position);
			SetTimelineRotate(rotate);
			SetSceneTime(sceneTime);
			_DisableMagicCloth();
			onAllLoaded?.Invoke(obj: true);
		});
	}

	public void SetTimelinePos(Vector3 pos)
	{
		if (!(m_entityTransform == null))
		{
			m_entityTransform.localPosition = pos;
		}
	}

	public void SetTimelineRotate(Vector3 rot)
	{
		if (!(m_entityTransform == null))
		{
			m_entityTransform.localRotation = Quaternion.Euler(rot);
		}
	}

	public void SetSceneTime(float time)
	{
		m_weatherController?.SetTime(time, 0f);
	}

	private void _DisableMagicCloth()
	{
		GameObject gameObject = ((ActorHandle != null) ? (ActorHandle.Asset as GameObject) : null);
		if (!(gameObject == null))
		{
			BiologyAvatar biologyAvatar = GameUtil.GetModComponent(typeof(BiologyAvatar), gameObject) as BiologyAvatar;
			if (biologyAvatar != null)
			{
				biologyAvatar.magicaClothActive = false;
			}
		}
	}

	public void SampleToLastFrameAndStop()
	{
		PlayableDirector activePlayableDirector = GetActivePlayableDirector();
		if (!(activePlayableDirector == null) && !(activePlayableDirector.playableAsset == null))
		{
			activePlayableDirector.time = activePlayableDirector.duration;
			activePlayableDirector.Evaluate();
			activePlayableDirector.Pause();
		}
	}
}
