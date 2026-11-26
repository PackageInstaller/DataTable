using System.Collections.Generic;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Log;
using Lens.Framework.Extension;
using Lens.Gameplay.Modules.Azur.Montage.Behaviours;
using UnityEngine;

namespace Lens.Gameplay.Modules.Azur.Montage;

public class MontageAnimationMixer : MontageMixer
{
	private AnimancerHelperBehaviour m_AnimancerHelper;

	private EMontageAnimationUpdateMode m_UpdateMode;

	private float m_Speed = 1f;

	public AnimancerHelperBehaviour AnimancerHelper => m_AnimancerHelper;

	public override void SetBinding(Object binding)
	{
		base.SetBinding(binding);
		Animator animator = binding as Animator;
		if (!animator)
		{
			MJLog.LogError(StringTool.Format("MontageAnimationMixer Animator为Null！{0}", binding));
			return;
		}
		m_AnimancerHelper = animator.gameObject.GetOrAddComponent<AnimancerHelperBehaviour>();
		m_AnimancerHelper.InitAnimancer();
	}

	public override void ProcessFrame()
	{
		AnimancerHelper.ClearCurFrameStateCache();
		switch (m_UpdateMode)
		{
		case EMontageAnimationUpdateMode.Normal:
			AnimancerHelper.ResumeGraph();
			UpdateRunningAnimation();
			break;
		case EMontageAnimationUpdateMode.ManualSpeed:
			AnimancerHelper.ResumeGraph();
			UpdateRunningAnimation();
			break;
		case EMontageAnimationUpdateMode.ManualEvaluate:
			AnimancerHelper.PauseGraph();
			UpdateRunningAnimation();
			AnimancerHelper.Evaluate();
			break;
		}
		AnimancerHelper.ResetNoRunningState();
	}

	public void SetUpdateMode(EMontageAnimationUpdateMode mode)
	{
		m_UpdateMode = mode;
	}

	public void SetSpeed(float speed)
	{
		m_Speed = speed;
	}

	private void UpdateRunningAnimation()
	{
		int num = 0;
		for (int i = 0; i < m_mixTrackList.Count; i++)
		{
			if (!(m_mixTrackList.get_Item(i) is MontageAnimationTrack montageAnimationTrack))
			{
				continue;
			}
			MontageFrameData frameData = montageAnimationTrack.SubPlayer.UpdateContext.frameData;
			List<MontageClip> runningClips = montageAnimationTrack.RunningClips;
			int num2 = 0;
			for (int j = 0; j < runningClips.Count; j++)
			{
				MontageClip montageClip = runningClips.get_Item(j);
				if (!(montageClip.ClipData is MontageAnimationClipData montageAnimationClipData))
				{
					continue;
				}
				for (int k = 0; k < montageAnimationClipData.clips.Count; k++)
				{
					int layerIndex = num + k;
					AnimationClip animationClip = montageAnimationClipData.clips.get_Item(k);
					if ((bool)animationClip)
					{
						AnimancerHelper.SetLayerAdditive(layerIndex, isAdditive: false);
						AnimancerHelper.Play(animationClip, (float)(frameData.curTime - montageAnimationClipData.start), layerIndex, montageClip.Weight, m_Speed, m_UpdateMode, montageAnimationTrack.IsPaused);
						if (montageAnimationTrack.IsPaused)
						{
							AnimancerHelper.Pause(animationClip, layerIndex);
						}
					}
				}
				num2 = montageAnimationClipData.clips.Count;
			}
			num += num2;
			if (montageAnimationTrack.TrackData is MontageAnimationTrackData montageAnimationTrackData && (bool)montageAnimationTrackData.additiveAnimationClip)
			{
				AnimancerHelper.SetLayerAdditive(num, isAdditive: true);
				AnimancerHelper.Play(montageAnimationTrackData.additiveAnimationClip, (float)frameData.curTime, num, 1f, m_Speed, m_UpdateMode, montageAnimationTrack.IsPaused);
				if (montageAnimationTrack.IsPaused)
				{
					AnimancerHelper.Pause(montageAnimationTrackData.additiveAnimationClip, num);
				}
				num++;
			}
		}
	}
}
