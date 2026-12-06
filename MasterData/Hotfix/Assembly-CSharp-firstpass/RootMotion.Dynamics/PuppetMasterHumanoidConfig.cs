using System;
using UnityEngine;

namespace RootMotion.Dynamics;

[CreateAssetMenu(fileName = "PuppetMaster Humanoid Config", menuName = "PuppetMaster/Humanoid Config", order = 1)]
public class PuppetMasterHumanoidConfig : ScriptableObject
{
	[Serializable]
	public class HumanoidMuscle
	{
		[HideInInspector]
		public string name;

		public HumanBodyBones bone;

		public Muscle.Props props;

		public HumanoidMuscle()
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Invalid field token*/;
		}
	}

	[PCJDMNDKGFL("Simulation")]
	public PuppetMaster.State state;

	public PuppetMaster.StateSettings stateSettings = PuppetMaster.StateSettings.Default;

	public PuppetMaster.Mode mode;

	public float blendTime = 0.1f;

	public bool fixTargetTransforms = true;

	public int solverIterationCount = 6;

	public bool visualizeTargetPose = true;

	[PCJDMNDKGFL("Master Weights")]
	[Range(0f, 1f)]
	public float mappingWeight = 1f;

	[Range(0f, 1f)]
	public float pinWeight = 1f;

	[Range(0f, 1f)]
	public float muscleWeight = 1f;

	[PCJDMNDKGFL("Joint and Muscle Settings")]
	public float muscleSpring = 100f;

	public float muscleDamper;

	[Range(1f, 8f)]
	public float pinPow = 4f;

	[Range(0f, 100f)]
	public float pinDistanceFalloff = 5f;

	public bool angularPinning;

	public bool updateJointAnchors = true;

	public bool supportTranslationAnimation;

	public bool angularLimits;

	public bool internalCollisions;

	[PCJDMNDKGFL("Individual Muscle Settings")]
	public HumanoidMuscle[] muscles = new HumanoidMuscle[0];

	private Muscle PCOEAHJLFBM(HumanBodyBones OONEJMNHIIJ, Animator JODIKCJCEIP, PuppetMaster IODHGLEDMGI)
	{
		if (OONEJMNHIIJ == HumanBodyBones.LastBone)
		{
			return null;
		}
		Transform boneTransform = JODIKCJCEIP.GetBoneTransform(OONEJMNHIIJ);
		if (boneTransform == null)
		{
			return null;
		}
		Muscle[] array = IODHGLEDMGI.muscles;
		foreach (Muscle muscle in array)
		{
			if (muscle.target == boneTransform)
			{
				return muscle;
			}
		}
		return null;
	}

	public void KJJDCAEPAGF(PuppetMaster PDHMIFOADMN)
	{
		if (PDHMIFOADMN.targetRoot == null)
		{
			Debug.LogWarning("Please assign 'Target Root' for PuppetMaster using a Humanoid Config.", PDHMIFOADMN.transform);
			return;
		}
		if (PDHMIFOADMN.DPKKOIOBJKH == null)
		{
			Debug.LogError("PuppetMaster 'Target Root' does not have an Animator component. Can not use Humanoid Config.", PDHMIFOADMN.transform);
			return;
		}
		if (!PDHMIFOADMN.DPKKOIOBJKH.isHuman)
		{
			Debug.LogError("PuppetMaster target is not a Humanoid. Can not use Humanoid Config.", PDHMIFOADMN.transform);
			return;
		}
		PDHMIFOADMN.state = state;
		PDHMIFOADMN.stateSettings = stateSettings;
		PDHMIFOADMN.mode = mode;
		PDHMIFOADMN.blendTime = blendTime;
		PDHMIFOADMN.fixTargetTransforms = fixTargetTransforms;
		PDHMIFOADMN.solverIterationCount = solverIterationCount;
		PDHMIFOADMN.visualizeTargetPose = visualizeTargetPose;
		PDHMIFOADMN.mappingWeight = mappingWeight;
		PDHMIFOADMN.pinWeight = pinWeight;
		PDHMIFOADMN.muscleWeight = muscleWeight;
		PDHMIFOADMN.muscleSpring = muscleSpring;
		PDHMIFOADMN.muscleDamper = muscleDamper;
		PDHMIFOADMN.pinPow = pinPow;
		PDHMIFOADMN.pinDistanceFalloff = pinDistanceFalloff;
		PDHMIFOADMN.angularPinning = angularPinning;
		PDHMIFOADMN.updateJointAnchors = updateJointAnchors;
		PDHMIFOADMN.supportTranslationAnimation = supportTranslationAnimation;
		PDHMIFOADMN.angularLimits = angularLimits;
		PDHMIFOADMN.internalCollisions = internalCollisions;
		for (int i = 0; i < muscles.Length; i++)
		{
			Muscle muscle = PCOEAHJLFBM(muscles[i].bone, PDHMIFOADMN.DPKKOIOBJKH, PDHMIFOADMN);
			if (muscle == null && i < PDHMIFOADMN.muscles.Length)
			{
				muscle = PDHMIFOADMN.muscles[i];
			}
			if (muscle != null)
			{
				HumanoidMuscle humanoidMuscle = muscles[i];
				muscle.props.group = humanoidMuscle.props.group;
				muscle.props.mappingWeight = humanoidMuscle.props.mappingWeight;
				muscle.props.muscleDamper = humanoidMuscle.props.muscleDamper;
				muscle.props.muscleWeight = humanoidMuscle.props.muscleWeight;
				muscle.props.pinWeight = humanoidMuscle.props.pinWeight;
			}
		}
	}
}
