using System;
using UnityEngine;

namespace RootMotion.FinalIK;

[Serializable]
public class IKSolverLeg : IKSolver
{
	[Range(0f, 1f)]
	public float IKRotationWeight = 1f;

	public Quaternion IKRotation = Quaternion.identity;

	public Point pelvis = new Point();

	public Point thigh = new Point();

	public Point calf = new Point();

	public Point foot = new Point();

	public Point toe = new Point();

	public IKSolverVR.Leg leg = new IKSolverVR.Leg();

	public Vector3 heelOffset;

	private Vector3[] positions = new Vector3[6];

	private Quaternion[] rotations = new Quaternion[6];

	private void JBAIHBCCAKG()
	{
		leg.heelPositionOffset += heelOffset;
		leg.JJLEEIADGNJ();
		leg.PEIBLNFLPCH(1f);
		leg.JBAIHBCCAKG(BPFEHOBBNEF: true);
		leg.HCIPKFHDOHL();
	}

	protected override void DFFODAOPDON()
	{
		IKPosition = toe.transform.position;
		IKRotation = toe.transform.rotation;
		DIIELFEDCEA();
	}

	public bool JJGGDAHJEMD(Transform EEGEHJJIGOL, Transform MDKKLFJCCEP, Transform ACJOAMMKCLE, Transform EPHLMOAEEOJ, Transform NJCELGDENCC, Transform IIHMKDNGOAA)
	{
		pelvis.transform = EEGEHJJIGOL;
		thigh.transform = MDKKLFJCCEP;
		calf.transform = ACJOAMMKCLE;
		foot.transform = EPHLMOAEEOJ;
		toe.transform = NJCELGDENCC;
		DIJEBFFMCGA(IIHMKDNGOAA);
		return initiated;
	}

	protected override void LKOLLIOIEBI()
	{
		DIIELFEDCEA();
		JBAIHBCCAKG();
		KKOFLOEDLCF();
	}

	private void DIIELFEDCEA()
	{
		leg.IKPosition = IKPosition;
		leg.positionWeight = IKPositionWeight;
		leg.IKRotation = IKRotation;
		leg.rotationWeight = IKRotationWeight;
		positions[0] = root.position;
		positions[1] = pelvis.transform.position;
		positions[2] = thigh.transform.position;
		positions[3] = calf.transform.position;
		positions[4] = foot.transform.position;
		positions[5] = toe.transform.position;
		rotations[0] = root.rotation;
		rotations[1] = pelvis.transform.rotation;
		rotations[2] = thigh.transform.rotation;
		rotations[3] = calf.transform.rotation;
		rotations[4] = foot.transform.rotation;
		rotations[5] = toe.transform.rotation;
		leg.DIIELFEDCEA(positions, rotations, IGFKPBJPEDH: false, IHFFHBBBMEI: false, NBLIMGCGGLG: false, GDEONNALMDM: true, JHIEDLGHHBA: true, 1, 2);
	}

	public override void JFNAPJILEAK()
	{
		thigh.JFNAPJILEAK();
		calf.JFNAPJILEAK();
		foot.JFNAPJILEAK();
		toe.JFNAPJILEAK();
	}

	public override bool AFFJPPPMDLD(ref string DKMPBDOFJNA)
	{
		if (pelvis.transform == null || thigh.transform == null || calf.transform == null || foot.transform == null || toe.transform == null)
		{
			DKMPBDOFJNA = "Please assign all bone slots of the Leg IK solver.";
			return false;
		}
		UnityEngine.Object[] iIMDABNHAKL = new Transform[5] { pelvis.transform, thigh.transform, calf.transform, foot.transform, toe.transform };
		Transform transform = (Transform)GCLKFHLGHLF.HMOCKAJEFGD(iIMDABNHAKL);
		if (transform != null)
		{
			DKMPBDOFJNA = transform.name + " is represented multiple times in the LegIK.";
			return false;
		}
		return true;
	}

	private void KKOFLOEDLCF()
	{
		leg.KKOFLOEDLCF(ref positions, ref rotations);
		thigh.transform.rotation = rotations[2];
		calf.transform.rotation = rotations[3];
		foot.transform.rotation = rotations[4];
		toe.transform.rotation = rotations[5];
		calf.transform.position = positions[3];
		foot.transform.position = positions[4];
	}

	public override void KGADBPEOJDC()
	{
		if (initiated)
		{
			thigh.KLCJMLOLBAG();
			calf.KLCJMLOLBAG();
			foot.KLCJMLOLBAG();
			toe.KLCJMLOLBAG();
		}
	}

	public override Point[] EGIGNBIDGBN()
	{
		return new Point[5] { pelvis, thigh, calf, foot, toe };
	}

	public override Point GNGLOGNENCG(Transform PPJGFEAOAKE)
	{
		if (pelvis.transform == PPJGFEAOAKE)
		{
			return pelvis;
		}
		if (thigh.transform == PPJGFEAOAKE)
		{
			return thigh;
		}
		if (calf.transform == PPJGFEAOAKE)
		{
			return calf;
		}
		if (foot.transform == PPJGFEAOAKE)
		{
			return foot;
		}
		if (toe.transform == PPJGFEAOAKE)
		{
			return toe;
		}
		return null;
	}
}
