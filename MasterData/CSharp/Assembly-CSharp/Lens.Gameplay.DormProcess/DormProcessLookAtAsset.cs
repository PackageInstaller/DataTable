using System;
using Lens.Gameplay.Utility.LookAt.FinalIK;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.DormProcess;

[Serializable]
public class DormProcessLookAtAsset : PlayableBehaviour
{
	[HideInInspector]
	public DormProcessCharacterAnimationControl Control;

	[NonSerialized]
	public TimelineClip timelineClip;

	public DormProcessLookAtParam Param = new DormProcessLookAtParam();

	private float m_LastTotalWeight;

	private float m_LastBodyWeight;

	private float m_LastHeadWeight;

	private float m_LastEyesWeight;

	public override void OnGraphStop(Playable playable)
	{
	}

	public override void OnBehaviourPlay(Playable playable, FrameData info)
	{
		OnUpdateLookAtValue();
	}

	public override void OnBehaviourPause(Playable playable, FrameData info)
	{
		if (Param.IsExitRevert && !(Control == null) && !(Control.CharacterActor == null))
		{
			LookAtController controller = Control.CharacterActor.GetController();
			if (!(controller == null) && !(controller.ik == null))
			{
				controller.ik.solver.bodyWeight = m_LastBodyWeight;
				controller.ik.solver.headWeight = m_LastHeadWeight;
				controller.ik.solver.eyesWeight = m_LastEyesWeight;
				controller.weight = m_LastTotalWeight;
			}
		}
	}

	public void OnUpdateLookAtValue()
	{
		if (!(Control == null) && !(Control.CharacterActor == null))
		{
			LookAtController controller = Control.CharacterActor.GetController();
			if (!(controller == null) && !(controller.ik == null))
			{
				m_LastBodyWeight = controller.ik.solver.bodyWeight;
				m_LastHeadWeight = controller.ik.solver.headWeight;
				m_LastEyesWeight = controller.ik.solver.eyesWeight;
				m_LastTotalWeight = controller.weight;
				controller.weight = Param.TotalWeight;
				controller.ik.solver.bodyWeight = Param.BodyWeight;
				controller.ik.solver.headWeight = Param.HeadWeight;
				controller.ik.solver.eyesWeight = Param.EyesWeight;
			}
		}
	}
}
