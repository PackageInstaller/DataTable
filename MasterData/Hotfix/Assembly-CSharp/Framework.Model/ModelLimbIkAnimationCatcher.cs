using System.Collections.Generic;
using RootMotion.FinalIK;
using UnityEngine;

namespace Framework.Model;

public class ModelLimbIkAnimationCatcher : MonoBehaviour
{
	private List<IKSolverLimb> NLODJFNOAII = new List<IKSolverLimb>();

	private static string GGDLJFNPKLK = "ik";

	private Animator OKFLJFIDGIM;

	private float KEMKDMGGPOP;

	private void Awake()
	{
		LimbIK[] components = GetComponents<LimbIK>();
		foreach (LimbIK limbIK in components)
		{
			NLODJFNOAII.Add(limbIK.DHGJKKAFHDN() as IKSolverLimb);
		}
		OKFLJFIDGIM = GetComponent<Animator>();
	}

	private void Update()
	{
		KEMKDMGGPOP = OKFLJFIDGIM.GetFloat(GGDLJFNPKLK);
		foreach (IKSolverLimb item in NLODJFNOAII)
		{
			item.IKRotationWeight = KEMKDMGGPOP;
			item.IKPositionWeight = KEMKDMGGPOP;
		}
	}
}
