using System;
using BlackJack.ProjectU;
using BlackJack.ProjectU.Scene;
using UnityEngine;
using UnityEngine.Playables;

[Serializable]
public class ActorLightChangeDirBehaviour : TimelineBehaviourEx
{
	private bool m_isPlayed;

	public override void OnPlayableCreate(Playable _1)
	{
		base.OnPlayableCreate(_1);
		m_isPlayed = false;
	}

	public override void PrepareFrame(Playable _1, FrameData _1)
	{
		base.PrepareFrame(_1, _1);
		if (m_isPlayed)
		{
			return;
		}
		m_isPlayed = true;
		ActorLightChangeDirClip clip = m_clip as ActorLightChangeDirClip;
		if (!(clip != null) || !MonoSingleton<BattleSceneCameraManager>.HasInstance() || BattleSceneTask.Instance == null || !(BattleSceneTask.Instance.SceneOverlay != null))
		{
			return;
		}
		if (clip.m_isUseLocalDir)
		{
			Vector3 vector = clip.dir;
			if (clip.m_isUseLocalDir)
			{
				Transform transform = clip.Owner.Find("LocalLightDir");
				if (transform != null)
				{
					vector = transform.eulerAngles;
				}
			}
			BattleSceneTask.Instance.SceneOverlay.StartChangeLightDir(vector, 0f);
		}
		else
		{
			MonoSingleton<BattleSceneCameraManager>.Instance.EventOnChangeLightDir = () =>
			{
				BattleSceneTask.Instance.SceneOverlay.StartChangeLightDir(clip.dir, 0f);
			};
		}
	}

	public override void OnBehaviourPause(Playable _1, FrameData _1)
	{
		base.OnBehaviourPause(_1, _1);
		if (!m_isPlayed || !MonoSingleton<BattleSceneCameraManager>.HasInstance() || BattleSceneTask.Instance == null || !(BattleSceneTask.Instance.SceneOverlay != null))
		{
			return;
		}
		ActorLightChangeDirClip actorLightChangeDirClip = m_clip as ActorLightChangeDirClip;
		if (actorLightChangeDirClip != null && actorLightChangeDirClip.m_isUseLocalDir)
		{
			BattleSceneTask.Instance.SceneOverlay.ResetLightDir();
			return;
		}
		MonoSingleton<BattleSceneCameraManager>.Instance.EventOnChangeLightDir = () =>
		{
			BattleSceneTask.Instance.SceneOverlay.ResetLightDir();
		};
	}
}
