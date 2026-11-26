using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Modules.Azur.Montage;

public class MontageAnimatorTrack : MontageTrack
{
	public override void OnLateUpdate(MontageFrameData frameData)
	{
		base.OnLateUpdate(frameData);
		if (m_runningClips.Count == 0 || !(Binding is Animator animator) || !animator.gameObject.activeInHierarchy)
		{
			return;
		}
		List<MontageClip> runningClips = m_runningClips;
		MontageAnimatorClipData montageAnimatorClipData = runningClips.get_Item(runningClips.Count - 1).ClipData as MontageAnimatorClipData;
		AnimatorStateInfo currentAnimatorStateInfo = animator.GetCurrentAnimatorStateInfo(0);
		AnimatorStateInfo nextAnimatorStateInfo = animator.GetNextAnimatorStateInfo(0);
		int num = ((nextAnimatorStateInfo.fullPathHash != 0) ? nextAnimatorStateInfo.fullPathHash : currentAnimatorStateInfo.fullPathHash);
		if (montageAnimatorClipData.animStateHash != num)
		{
			if (m_runningClips.Count > 1)
			{
				List<MontageClip> runningClips2 = m_runningClips;
				MontageAnimatorClipData montageAnimatorClipData2 = runningClips2.get_Item(runningClips2.Count - 2).ClipData as MontageAnimatorClipData;
				animator.CrossFade(montageAnimatorClipData.animStateHash, (float)(montageAnimatorClipData2.end - montageAnimatorClipData.start));
			}
			else
			{
				animator.CrossFade(montageAnimatorClipData.animStateHash, 0.1f);
			}
		}
		else if (frameData.deltaTime == 0f)
		{
			double num2 = (frameData.curTime - montageAnimatorClipData.start) / montageAnimatorClipData.duration;
			animator.Play(montageAnimatorClipData.animStateHash, 0, (float)num2);
		}
		if (IsPaused)
		{
			animator.speed = 0f;
		}
		else
		{
			animator.speed = SubPlayer.Speed;
		}
	}
}
