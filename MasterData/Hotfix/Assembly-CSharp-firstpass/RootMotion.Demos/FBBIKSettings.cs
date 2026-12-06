using System;
using RootMotion.FinalIK;
using UnityEngine;

namespace RootMotion.Demos;

public class FBBIKSettings : MonoBehaviour
{
	[Serializable]
	public class Limb
	{
		public FBIKChain.Smoothing reachSmoothing;

		public float maintainRelativePositionWeight;

		public float mappingWeight = 1f;

		public void KHHAIAPMDAF(FullBodyBipedChain HIHEBIDDNAP, IKSolverFullBodyBiped NJJAAKBPFPF)
		{
			NJJAAKBPFPF.KGDIFAOBBJA(HIHEBIDDNAP).reachSmoothing = reachSmoothing;
			NJJAAKBPFPF.OMBGDBFDBAJ(HIHEBIDDNAP).maintainRelativePositionWeight = maintainRelativePositionWeight;
			NJJAAKBPFPF.ADCJAMCMMKC(HIHEBIDDNAP).weight = mappingWeight;
		}
	}

	public FullBodyBipedIK ik;

	public bool disableAfterStart;

	public Limb leftArm;

	public Limb rightArm;

	public Limb leftLeg;

	public Limb rightLeg;

	public float rootPin;

	public bool bodyEffectChildNodes = true;

	private void Start()
	{
		Debug.Log("FBBIKSettings is deprecated, you can now edit all the settings from the custom inspector of the FullBodyBipedIK component.");
		MJAKGMMILFM();
		if (disableAfterStart)
		{
			enabled = false;
		}
	}

	public void MJAKGMMILFM()
	{
		if (!(ik == null))
		{
			leftArm.KHHAIAPMDAF(FullBodyBipedChain.LeftArm, ik.solver);
			rightArm.KHHAIAPMDAF(FullBodyBipedChain.RightArm, ik.solver);
			leftLeg.KHHAIAPMDAF(FullBodyBipedChain.LeftLeg, ik.solver);
			rightLeg.KHHAIAPMDAF(FullBodyBipedChain.RightLeg, ik.solver);
			ik.solver.chain[0].pin = rootPin;
			ik.solver.bodyEffector.effectChildNodes = bodyEffectChildNodes;
		}
	}

	private void Update()
	{
		MJAKGMMILFM();
	}
}
