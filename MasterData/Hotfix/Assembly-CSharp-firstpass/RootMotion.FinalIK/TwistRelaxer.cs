using System;
using UnityEngine;

namespace RootMotion.FinalIK;

public class TwistRelaxer : MonoBehaviour
{
	public IK ik;

	[Tooltip("If using multiple solvers, add them in inverse hierarchical order - first forearm roll bone, then forearm bone and upper arm bone.")]
	public TwistSolver[] twistSolvers = new TwistSolver[0];

	private void OnDestroy()
	{
		if (ik != null)
		{
			IKSolver iKSolver = ik.DHGJKKAFHDN();
			iKSolver.OnPostUpdate = (IKSolver.BAOKIKPBPCC)Delegate.Remove(iKSolver.OnPostUpdate, new IKSolver.BAOKIKPBPCC(BCOLJDDDBOE));
		}
	}

	private void BCOLJDDDBOE()
	{
		if (ik != null)
		{
			TwistSolver[] array = twistSolvers;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].JLCCKJEOPEF();
			}
		}
	}

	public void Start()
	{
		if (twistSolvers.Length == 0)
		{
			Debug.LogError("TwistRelaxer has no TwistSolvers. TwistRelaxer.cs was restructured for FIK v2.0 to support multiple relaxers on the same body part and TwistRelaxer components need to be set up again, sorry for the inconvenience!", transform);
			return;
		}
		TwistSolver[] array = twistSolvers;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].DIJEBFFMCGA();
		}
		if (ik != null)
		{
			IKSolver iKSolver = ik.DHGJKKAFHDN();
			iKSolver.OnPostUpdate = (IKSolver.BAOKIKPBPCC)Delegate.Combine(iKSolver.OnPostUpdate, new IKSolver.BAOKIKPBPCC(BCOLJDDDBOE));
		}
	}

	private void LateUpdate()
	{
		if (ik == null)
		{
			TwistSolver[] array = twistSolvers;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].JLCCKJEOPEF();
			}
		}
	}
}
