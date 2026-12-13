using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.Scene;

public class NormalSceneActor : ActorBase
{
	protected DynamicBoneGroupController m_dynamicBoneGroupCtrl;

	public void PlayStepSound(AnimationEvent _1)
	{
	}

	public void PlaySound(AnimationEvent _1)
	{
		if (!(_1.stringParameter == "Play_footsteps_common"))
		{
			AudioPlayUtility.Play3DSound(_1.stringParameter, soundRoot);
		}
	}

	public override void InitDynamicBoneCtrl()
	{
		m_dynamicBoneGroupCtrl = GetComponentInChildren<DynamicBoneGroupController>();
		if ((bool)m_dynamicBoneGroupCtrl)
		{
			m_dynamicBoneGroupCtrl.SetStandByEnable(_1: false);
		}
	}

	public override void UnInitialize()
	{
		base.UnInitialize();
		ResetScale();
	}

	public void SetStandByEnable(bool _1)
	{
		if ((bool)m_dynamicBoneGroupCtrl)
		{
			m_dynamicBoneGroupCtrl.SetStandByEnable(_1);
		}
	}
}
