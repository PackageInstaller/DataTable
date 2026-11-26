using System;
using GPUSkinInstancing;

namespace Lens.Gameplay.Tools;

[Serializable]
public class GPUSkinAnimBehaviour : TimelineSpanBehaviour
{
	public string m_AnimName;

	public GPUSkinInstancingPreview Binding => m_Binding as GPUSkinInstancingPreview;

	public GPUSkinAnimBehaviour ClonedRuntimeBehavior => ClonedBehaviour as GPUSkinAnimBehaviour;

	public override void OnActionStart()
	{
		base.OnActionStart();
		GPUSkinInstancingPreview gPUSkinInstancingPreview = m_Binding as GPUSkinInstancingPreview;
		if ((bool)gPUSkinInstancingPreview)
		{
			float fadeTime = 0f;
			if (Clip != null && Clip.blendInDuration > 0.0)
			{
				fadeTime = (float)Clip.blendInDuration;
			}
			gPUSkinInstancingPreview.PlayAnimation(m_AnimName, 0f, fadeTime);
		}
	}

	public override void OnActionStop()
	{
		base.OnActionStop();
	}

	public override void OnActionUpdate(float curTime)
	{
		base.OnActionUpdate(curTime);
		_ = (bool)(m_Binding as GPUSkinInstancingPreview);
	}
}
