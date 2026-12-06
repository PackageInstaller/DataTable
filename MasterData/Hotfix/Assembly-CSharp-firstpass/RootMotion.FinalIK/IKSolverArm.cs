using System;
using UnityEngine;

namespace RootMotion.FinalIK;

[Serializable]
public class IKSolverArm : IKSolver
{
	[Range(0f, 1f)]
	public float IKRotationWeight = 1f;

	public Quaternion IKRotation = Quaternion.identity;

	public Point chest = new Point();

	public Point shoulder = new Point();

	public Point upperArm = new Point();

	public Point forearm = new Point();

	public Point hand = new Point();

	public bool isLeft;

	public IKSolverVR.Arm arm = new IKSolverVR.Arm();

	private Vector3[] positions = new Vector3[6];

	private Quaternion[] rotations = new Quaternion[6];

	protected override void DFFODAOPDON()
	{
		IKPosition = hand.transform.position;
		IKRotation = hand.transform.rotation;
		DIIELFEDCEA();
	}

	private void DIIELFEDCEA()
	{
		arm.IKPosition = IKPosition;
		arm.positionWeight = IKPositionWeight;
		arm.IKRotation = IKRotation;
		arm.rotationWeight = IKRotationWeight;
		positions[0] = root.position;
		positions[1] = chest.transform.position;
		positions[2] = shoulder.transform.position;
		positions[3] = upperArm.transform.position;
		positions[4] = forearm.transform.position;
		positions[5] = hand.transform.position;
		rotations[0] = root.rotation;
		rotations[1] = chest.transform.rotation;
		rotations[2] = shoulder.transform.rotation;
		rotations[3] = upperArm.transform.rotation;
		rotations[4] = forearm.transform.rotation;
		rotations[5] = hand.transform.rotation;
		arm.DIIELFEDCEA(positions, rotations, IGFKPBJPEDH: false, IHFFHBBBMEI: false, NBLIMGCGGLG: true, GDEONNALMDM: false, JHIEDLGHHBA: false, 1, 2);
	}

	public override void JFNAPJILEAK()
	{
		shoulder.JFNAPJILEAK();
		upperArm.JFNAPJILEAK();
		forearm.JFNAPJILEAK();
		hand.JFNAPJILEAK();
	}

	protected override void LKOLLIOIEBI()
	{
		DIIELFEDCEA();
		JBAIHBCCAKG();
		KKOFLOEDLCF();
	}

	public override Point GNGLOGNENCG(Transform PPJGFEAOAKE)
	{
		if (chest.transform == PPJGFEAOAKE)
		{
			return chest;
		}
		if (shoulder.transform == PPJGFEAOAKE)
		{
			return shoulder;
		}
		if (upperArm.transform == PPJGFEAOAKE)
		{
			return upperArm;
		}
		if (forearm.transform == PPJGFEAOAKE)
		{
			return forearm;
		}
		if (hand.transform == PPJGFEAOAKE)
		{
			return hand;
		}
		return null;
	}

	public bool JJGGDAHJEMD(Transform IOIIHKILKEP, Transform JHAKFJOLMFI, Transform LOEHDMJABOC, Transform DGHMANCBANL, Transform MFCBCEADHPJ, Transform IIHMKDNGOAA)
	{
		chest.transform = IOIIHKILKEP;
		shoulder.transform = JHAKFJOLMFI;
		upperArm.transform = LOEHDMJABOC;
		forearm.transform = DGHMANCBANL;
		hand.transform = MFCBCEADHPJ;
		DIJEBFFMCGA(IIHMKDNGOAA);
		return initiated;
	}

	public override Point[] EGIGNBIDGBN()
	{
		return new Point[5] { chest, shoulder, upperArm, forearm, hand };
	}

	private void JBAIHBCCAKG()
	{
		arm.JJLEEIADGNJ();
		arm.PEIBLNFLPCH(1f);
		arm.JBAIHBCCAKG(isLeft);
		arm.HCIPKFHDOHL();
	}

	public override void KGADBPEOJDC()
	{
		if (initiated)
		{
			shoulder.KLCJMLOLBAG();
			upperArm.KLCJMLOLBAG();
			forearm.KLCJMLOLBAG();
			hand.KLCJMLOLBAG();
		}
	}

	private void KKOFLOEDLCF()
	{
		arm.KKOFLOEDLCF(ref positions, ref rotations);
		shoulder.transform.rotation = rotations[2];
		upperArm.transform.rotation = rotations[3];
		forearm.transform.rotation = rotations[4];
		hand.transform.rotation = rotations[5];
		forearm.transform.position = positions[4];
		hand.transform.position = positions[5];
	}

	public override bool AFFJPPPMDLD(ref string DKMPBDOFJNA)
	{
		if (chest.transform == null || shoulder.transform == null || upperArm.transform == null || forearm.transform == null || hand.transform == null)
		{
			DKMPBDOFJNA = "Please assign all bone slots of the Arm IK solver.";
			return false;
		}
		UnityEngine.Object[] iIMDABNHAKL = new Transform[5] { chest.transform, shoulder.transform, upperArm.transform, forearm.transform, hand.transform };
		Transform transform = (Transform)GCLKFHLGHLF.HMOCKAJEFGD(iIMDABNHAKL);
		if (transform != null)
		{
			DKMPBDOFJNA = transform.name + " is represented multiple times in the ArmIK.";
			return false;
		}
		return true;
	}
}
