using System;
using UnityEngine;

namespace RootMotion.FinalIK;

public class ShoulderRotator : MonoBehaviour
{
	[Tooltip("Weight of shoulder rotation")]
	public float weight = 1.5f;

	[Tooltip("The greater the offset, the sooner the shoulder will start rotating")]
	public float offset = 0.2f;

	private FullBodyBipedIK PLCPKFDFEGJ;

	private bool FFCKJDNJJJE;

	private void Start()
	{
		PLCPKFDFEGJ = GetComponent<FullBodyBipedIK>();
		IKSolverFullBodyBiped solver = PLCPKFDFEGJ.solver;
		solver.OnPostUpdate = (IKSolver.BAOKIKPBPCC)Delegate.Combine(solver.OnPostUpdate, new IKSolver.BAOKIKPBPCC(DGMMOBNIFHD));
	}

	private void OnDestroy()
	{
		if (PLCPKFDFEGJ != null)
		{
			IKSolverFullBodyBiped solver = PLCPKFDFEGJ.solver;
			solver.OnPostUpdate = (IKSolver.BAOKIKPBPCC)Delegate.Remove(solver.OnPostUpdate, new IKSolver.BAOKIKPBPCC(DGMMOBNIFHD));
		}
	}

	private void GIFOFCABLGF(FullBodyBipedChain HIHEBIDDNAP, float HKBKMKOIBMD, float MKEMAJFGGCH)
	{
		Quaternion b = Quaternion.FromToRotation(LEGOGCLAPPC(HIHEBIDDNAP).swingDirection, PLCPKFDFEGJ.solver.OMBGDBFDBAJ(HIHEBIDDNAP).position - LEGOGCLAPPC(HIHEBIDDNAP).transform.position);
		Vector3 vector = PLCPKFDFEGJ.solver.OMBGDBFDBAJ(HIHEBIDDNAP).position - PLCPKFDFEGJ.solver.ADCJAMCMMKC(HIHEBIDDNAP).bone1.position;
		float num = PLCPKFDFEGJ.solver.KGDIFAOBBJA(HIHEBIDDNAP).nodes[0].length + PLCPKFDFEGJ.solver.KGDIFAOBBJA(HIHEBIDDNAP).nodes[1].length;
		float num2 = vector.magnitude / num - 1f + MKEMAJFGGCH;
		num2 = Mathf.Clamp(num2 * HKBKMKOIBMD, 0f, 1f);
		Quaternion quaternion = Quaternion.Lerp(Quaternion.identity, b, num2 * PLCPKFDFEGJ.solver.OMBGDBFDBAJ(HIHEBIDDNAP).positionWeight * PLCPKFDFEGJ.solver.IKPositionWeight);
		PLCPKFDFEGJ.solver.ADCJAMCMMKC(HIHEBIDDNAP).parentBone.rotation = quaternion * PLCPKFDFEGJ.solver.ADCJAMCMMKC(HIHEBIDDNAP).parentBone.rotation;
	}

	private void DGMMOBNIFHD()
	{
		if (!(PLCPKFDFEGJ == null) && !(PLCPKFDFEGJ.solver.IKPositionWeight <= 0f))
		{
			if (FFCKJDNJJJE)
			{
				FFCKJDNJJJE = false;
				return;
			}
			GIFOFCABLGF(FullBodyBipedChain.LeftArm, weight, offset);
			GIFOFCABLGF(FullBodyBipedChain.RightArm, weight, offset);
			FFCKJDNJJJE = true;
			PLCPKFDFEGJ.solver.Update();
		}
	}

	private IKMapping.BoneMap LEGOGCLAPPC(FullBodyBipedChain HIHEBIDDNAP)
	{
		return PLCPKFDFEGJ.solver.ADCJAMCMMKC(HIHEBIDDNAP).AEEPCHGCDFG(IKMappingLimb.BoneMapType.Parent);
	}
}
