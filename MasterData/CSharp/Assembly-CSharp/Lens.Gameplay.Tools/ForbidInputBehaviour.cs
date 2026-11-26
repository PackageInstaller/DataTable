using System;
using Lens.Framework.Managers;
using UnityEngine;
using UnityEngine.Playables;

namespace Lens.Gameplay.Tools;

[Serializable]
public class ForbidInputBehaviour : PlayableBehaviour
{
	private bool m_IsForbidInput;

	public override void OnBehaviourPause(Playable playable, FrameData info)
	{
		base.OnBehaviourPause(playable, info);
		if (m_IsForbidInput)
		{
			m_IsForbidInput = false;
			InputManager.ForbidInput(fobid: false, InputManager.EForbidInputReason.PlayTimeline);
		}
	}

	public override void ProcessFrame(Playable playable, FrameData info, object playerData)
	{
		base.ProcessFrame(playable, info, playerData);
		if (!Application.isPlaying)
		{
			return;
		}
		double time = playable.GetTime();
		double duration = playable.GetDuration();
		if (!m_IsForbidInput)
		{
			if (time > 0.0 && time < playable.GetDuration() && !Mathf.Approximately((float)time, (float)duration))
			{
				m_IsForbidInput = true;
				InputManager.ForbidInput(fobid: true, InputManager.EForbidInputReason.PlayTimeline);
			}
		}
		else if (time == 0.0 || Mathf.Approximately((float)time, (float)duration))
		{
			m_IsForbidInput = false;
			InputManager.ForbidInput(fobid: false, InputManager.EForbidInputReason.PlayTimeline);
		}
	}
}
