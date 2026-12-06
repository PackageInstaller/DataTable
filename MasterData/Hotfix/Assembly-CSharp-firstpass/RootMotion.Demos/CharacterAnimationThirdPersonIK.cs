using RootMotion.FinalIK;
using UnityEngine;

namespace RootMotion.Demos;

public class CharacterAnimationThirdPersonIK : CharacterAnimationThirdPerson
{
	private FullBodyBipedIK PLCPKFDFEGJ;

	private void LAJCHBDIPJF(IKEffector EFOLGKFBGPC, Quaternion LLKOLAIIBDB, float PPNMKJMCFHC)
	{
		Vector3 vector = EFOLGKFBGPC.bone.position - transform.position;
		Vector3 vector2 = LLKOLAIIBDB * vector - vector;
		EFOLGKFBGPC.positionOffset += vector2 * PPNMKJMCFHC;
	}

	protected override void LateUpdate()
	{
		base.LateUpdate();
		if (!(Vector3.Angle(transform.up, Vector3.up) <= 0.01f))
		{
			Quaternion lLKOLAIIBDB = Quaternion.FromToRotation(transform.up, Vector3.up);
			LAJCHBDIPJF(PLCPKFDFEGJ.solver.bodyEffector, lLKOLAIIBDB, 0.1f);
			LAJCHBDIPJF(PLCPKFDFEGJ.solver.leftShoulderEffector, lLKOLAIIBDB, 0.2f);
			LAJCHBDIPJF(PLCPKFDFEGJ.solver.rightShoulderEffector, lLKOLAIIBDB, 0.2f);
			LAJCHBDIPJF(PLCPKFDFEGJ.solver.leftHandEffector, lLKOLAIIBDB, 0.1f);
			LAJCHBDIPJF(PLCPKFDFEGJ.solver.rightHandEffector, lLKOLAIIBDB, 0.1f);
		}
	}

	protected override void Start()
	{
		base.Start();
		PLCPKFDFEGJ = GetComponent<FullBodyBipedIK>();
	}
}
