using UnityEngine;

namespace Lens.Gameplay.Modules.Azur.Montage;

public class MontageActivationTrack : MontageTrack
{
	public override void OnLateUpdate(MontageFrameData frameData)
	{
		base.OnLateUpdate(frameData);
		if (Binding is GameObject gameObject)
		{
			gameObject.SetActive(m_runningClips.Count > 0);
		}
	}

	public override bool NeedUpdate()
	{
		return true;
	}
}
