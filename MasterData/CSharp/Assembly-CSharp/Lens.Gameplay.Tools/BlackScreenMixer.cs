using System.Collections.Generic;
using Lens.Framework.Core;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Tools;

public class BlackScreenMixer : PlayableBehaviour
{
	private static BlackScreenManager m_BlackScreenManager;

	private static bool m_IsInit;

	private PlayableDirector m_Director;

	internal IEnumerable<TimelineClip> m_Clips;

	public override void OnBehaviourPause(Playable playable, FrameData info)
	{
		base.OnBehaviourPause(playable, info);
		Release();
	}

	public override void ProcessFrame(Playable playable, FrameData info, object playerData)
	{
		Init(playerData as GameObject);
		if (m_Director == null)
		{
			m_Director = playable.GetGraph().GetResolver() as PlayableDirector;
		}
		int num = 0;
		bool isEnable = false;
		foreach (TimelineClip clip in m_Clips)
		{
			BlackScreenAsset behaviour = ((ScriptPlayable<BlackScreenAsset>)playable.GetInput(num)).GetBehaviour();
			if (behaviour == null)
			{
				continue;
			}
			BlackScreenClip blackScreenClip = clip.asset as BlackScreenClip;
			float inputWeight = playable.GetInputWeight(num);
			if (m_Director.time >= clip.end || m_Director.time < clip.start)
			{
				if (blackScreenClip.IsClipPlaying)
				{
					blackScreenClip.Stop();
				}
			}
			else
			{
				if (!blackScreenClip.IsClipPlaying)
				{
					blackScreenClip.Play();
				}
				isEnable = true;
				if (inputWeight > 0f)
				{
					BlackScreenManager.SetWeight(behaviour.GetWeight(clip.duration));
					BlackScreenManager.SetMode(behaviour.mode);
					BlackScreenManager.SetColor(behaviour.color);
				}
			}
			num++;
		}
		BlackScreenManager.EnableBlackScreen(isEnable);
	}

	private void Init(GameObject go)
	{
		if (!m_IsInit)
		{
			m_IsInit = true;
			m_BlackScreenManager?.Dispose();
			m_BlackScreenManager = Singleton<BlackScreenManager>.GetInstance();
			m_BlackScreenManager?.Initialize();
			BlackScreenManager.LoadGameobject(go);
		}
	}

	private void Release()
	{
		if (m_IsInit)
		{
			m_IsInit = false;
			m_BlackScreenManager?.Dispose();
		}
		m_Director = null;
	}
}
