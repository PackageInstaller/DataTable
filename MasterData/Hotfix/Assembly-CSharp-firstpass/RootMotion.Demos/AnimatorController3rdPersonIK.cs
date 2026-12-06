using System;
using RootMotion.FinalIK;
using UnityEngine;

namespace RootMotion.Demos;

public class AnimatorController3rdPersonIK : AnimatorController3rdPerson
{
	[Range(0f, 1f)]
	public float headLookWeight = 1f;

	public Vector3 gunHoldOffset;

	public Vector3 leftHandOffset;

	public Recoil recoil;

	private AimIK HBPNFJKEJPH;

	private FullBodyBipedIK PLCPKFDFEGJ;

	private Vector3 ODANEGIEEPD;

	private Vector3 FEJFHKOMLJG;

	private Quaternion BDOOMFKBJIG;

	private Vector3 FEAFENPJLNB;

	private Quaternion FNHJHIBEJEN;

	protected override void Start()
	{
		base.Start();
		HBPNFJKEJPH = GetComponent<AimIK>();
		PLCPKFDFEGJ = GetComponent<FullBodyBipedIK>();
		IKSolverFullBodyBiped solver = PLCPKFDFEGJ.solver;
		solver.OnPreRead = (IKSolver.BAOKIKPBPCC)Delegate.Combine(solver.OnPreRead, new IKSolver.BAOKIKPBPCC(PAAGMGMOHMH));
		HBPNFJKEJPH.enabled = false;
		PLCPKFDFEGJ.enabled = false;
		ODANEGIEEPD = PLCPKFDFEGJ.references.head.InverseTransformVector(PLCPKFDFEGJ.references.root.forward);
		JODIKCJCEIP.SetLayerWeight(1, 1f);
	}

	private void ACPDBHOHOEF()
	{
		HBPNFJKEJPH.solver.IKPosition = FEAFENPJLNB;
		HBPNFJKEJPH.solver.Update();
	}

	private void DIIELFEDCEA()
	{
		FEJFHKOMLJG = PLCPKFDFEGJ.references.rightHand.InverseTransformPoint(PLCPKFDFEGJ.references.leftHand.position);
		BDOOMFKBJIG = Quaternion.Inverse(PLCPKFDFEGJ.references.rightHand.rotation) * PLCPKFDFEGJ.references.leftHand.rotation;
	}

	private void LIFLLMJELIH()
	{
		FNHJHIBEJEN = PLCPKFDFEGJ.references.rightHand.rotation;
		Vector3 vector = PLCPKFDFEGJ.references.rightHand.rotation * gunHoldOffset;
		PLCPKFDFEGJ.solver.rightHandEffector.positionOffset += vector;
		if (recoil != null)
		{
			recoil.PPMJOBNJHAC(FNHJHIBEJEN * BDOOMFKBJIG, FNHJHIBEJEN);
		}
		PLCPKFDFEGJ.solver.Update();
		if (recoil != null)
		{
			PLCPKFDFEGJ.references.rightHand.rotation = recoil.rotationOffset * FNHJHIBEJEN;
			PLCPKFDFEGJ.references.leftHand.rotation = recoil.rotationOffset * FNHJHIBEJEN * BDOOMFKBJIG;
		}
		else
		{
			PLCPKFDFEGJ.references.rightHand.rotation = FNHJHIBEJEN;
			PLCPKFDFEGJ.references.leftHand.rotation = FNHJHIBEJEN * BDOOMFKBJIG;
		}
	}

	private void PAAGMGMOHMH()
	{
		Quaternion quaternion = ((recoil != null) ? (recoil.rotationOffset * FNHJHIBEJEN) : FNHJHIBEJEN);
		Vector3 vector = PLCPKFDFEGJ.references.rightHand.position + PLCPKFDFEGJ.solver.rightHandEffector.positionOffset + quaternion * FEJFHKOMLJG;
		PLCPKFDFEGJ.solver.leftHandEffector.positionOffset += vector - PLCPKFDFEGJ.references.leftHand.position - PLCPKFDFEGJ.solver.leftHandEffector.positionOffset + quaternion * leftHandOffset;
	}

	private void OnDestroy()
	{
		if (PLCPKFDFEGJ != null)
		{
			IKSolverFullBodyBiped solver = PLCPKFDFEGJ.solver;
			solver.OnPreRead = (IKSolver.BAOKIKPBPCC)Delegate.Remove(solver.OnPreRead, new IKSolver.BAOKIKPBPCC(PAAGMGMOHMH));
		}
	}

	public override void FEEJPOONKEC(Vector3 APOFOJPBCFG, bool PHMPAFCIINF, Vector3 KNHHLJBPCHB, Vector3 FEAFENPJLNB)
	{
		base.FEEJPOONKEC(APOFOJPBCFG, PHMPAFCIINF, KNHHLJBPCHB, FEAFENPJLNB);
		this.FEAFENPJLNB = FEAFENPJLNB;
		DIIELFEDCEA();
		ACPDBHOHOEF();
		LIFLLMJELIH();
		ACPDBHOHOEF();
		BHJKLNOKPKJ(FEAFENPJLNB);
	}

	private void BHJKLNOKPKJ(Vector3 CFGDGCENDIO)
	{
		Quaternion b = Quaternion.FromToRotation(PLCPKFDFEGJ.references.head.rotation * ODANEGIEEPD, CFGDGCENDIO - PLCPKFDFEGJ.references.head.position);
		PLCPKFDFEGJ.references.head.rotation = Quaternion.Lerp(Quaternion.identity, b, headLookWeight) * PLCPKFDFEGJ.references.head.rotation;
	}
}
