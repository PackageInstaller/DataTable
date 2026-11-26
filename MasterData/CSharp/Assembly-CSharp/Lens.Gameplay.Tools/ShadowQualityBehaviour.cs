using System;
using UnityEngine.Playables;
using UnityEngine.Rendering.Azur;

namespace Lens.Gameplay.Tools;

[Serializable]
public class ShadowQualityBehaviour : PlayableBehaviour
{
	private ShadowQualityProxy shadowQualityProxy;

	private bool hasCompoennt;

	public bool shadowQualityProxyEnable;

	public float csmDistance;

	public void SetVolumeProfile(VolumeProfile volumeProfile)
	{
		if (!(volumeProfile == null))
		{
			hasCompoennt = volumeProfile.TryGet<ShadowQualityProxy>(out shadowQualityProxy);
		}
	}

	public override void OnBehaviourPlay(Playable playable, FrameData info)
	{
		if (hasCompoennt && !shadowQualityProxy.active)
		{
			shadowQualityProxy.active = true;
		}
	}

	public override void ProcessFrame(Playable playable, FrameData info, object playerData)
	{
		if (hasCompoennt)
		{
			shadowQualityProxy.isShadowQualityProxyEnable.overrideState = true;
			shadowQualityProxy.isShadowQualityProxyEnable.value = shadowQualityProxyEnable;
			shadowQualityProxy.csmDistance.overrideState = true;
			shadowQualityProxy.csmDistance.value = csmDistance;
		}
	}

	public override void OnBehaviourPause(Playable playable, FrameData info)
	{
		if (hasCompoennt && shadowQualityProxy.active)
		{
			shadowQualityProxy.active = false;
		}
	}
}
