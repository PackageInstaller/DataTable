using System.Collections.Generic;
using Lens.Framework.Core;
using Lens.Gameplay.Tools;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.DormProcess;

public class DormProcessBlackScreenMixer : PlayableBehaviour
{
	private static BlackScreenManager m_BlackScreenManager;

	private static bool m_IsInit;

	private PlayableDirector m_Director;

	internal IEnumerable<TimelineClip> m_Clips;

	public DormProcessBlackScreenTrack Track;

	public override void OnBehaviourPause(Playable playable, FrameData info)
	{
		base.OnBehaviourPause(playable, info);
		Release();
	}

	public override void ProcessFrame(Playable playable, FrameData info, object playerData)
	{
		Init();
		if (m_Director == null)
		{
			m_Director = playable.GetGraph().GetResolver() as PlayableDirector;
		}
		int num = 0;
		bool isEnable = false;
		foreach (TimelineClip clip in m_Clips)
		{
			DormProcessBlackScreenAsset behaviour = ((ScriptPlayable<DormProcessBlackScreenAsset>)playable.GetInput(num)).GetBehaviour();
			if (behaviour == null)
			{
				continue;
			}
			DormProcessBlackScreenClip dormProcessBlackScreenClip = clip.asset as DormProcessBlackScreenClip;
			float inputWeight = playable.GetInputWeight(num);
			if (m_Director.time >= clip.end || m_Director.time < clip.start)
			{
				if (dormProcessBlackScreenClip.IsClipPlaying)
				{
					dormProcessBlackScreenClip.Stop();
				}
			}
			else
			{
				if (!dormProcessBlackScreenClip.IsClipPlaying)
				{
					dormProcessBlackScreenClip.Play();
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

	private void Init()
	{
		if (!m_IsInit && Track.BlockScreenObj != null)
		{
			m_IsInit = true;
			m_BlackScreenManager?.Dispose();
			m_BlackScreenManager = Singleton<BlackScreenManager>.GetInstance();
			m_BlackScreenManager?.Initialize();
			BlackScreenManager.LoadGameobject(Track.BlockScreenObj);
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
