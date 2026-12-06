using System;
using UnityEngine;

namespace RootMotion.FinalIK;

[Serializable]
public class FBIKChain
{
	[Serializable]
	public class ChildConstraint
	{
		public float pushElasticity;

		public float pullElasticity;

		[SerializeField]
		private Transform bone1;

		[SerializeField]
		private Transform bone2;

		private float crossFade;

		private float inverseCrossFade;

		private int chain1Index;

		private int chain2Index;

		public float nominalDistance { get; private set; }

		public bool isRigid { get; private set; }

		public ChildConstraint(Transform JCCCJEAEHCB, Transform OJDHCJHCAAJ, float JHKANGNLHCG = 0f, float IGMKLLCHHLN = 0f)
		{
			bone1 = JCCCJEAEHCB;
			bone2 = OJDHCJHCAAJ;
			pushElasticity = JHKANGNLHCG;
			pullElasticity = IGMKLLCHHLN;
		}

		public void DIJEBFFMCGA(IKSolverFullBody NJJAAKBPFPF)
		{
			chain1Index = NJJAAKBPFPF.OJCNDHCHNMC(bone1);
			chain2Index = NJJAAKBPFPF.OJCNDHCHNMC(bone2);
			CLHDFAJKKFA(NJJAAKBPFPF);
		}

		public void JBAIHBCCAKG(IKSolverFullBody NJJAAKBPFPF)
		{
			if (pushElasticity >= 1f && pullElasticity >= 1f)
			{
				return;
			}
			Vector3 vector = NJJAAKBPFPF.chain[chain2Index].nodes[0].solverPosition - NJJAAKBPFPF.chain[chain1Index].nodes[0].solverPosition;
			float magnitude = vector.magnitude;
			if (magnitude != nominalDistance && magnitude != 0f)
			{
				float num = 1f;
				if (!isRigid)
				{
					float num2 = ((magnitude > nominalDistance) ? pullElasticity : pushElasticity);
					num = 1f - num2;
				}
				num *= 1f - nominalDistance / magnitude;
				Vector3 vector2 = vector * num;
				NJJAAKBPFPF.chain[chain1Index].nodes[0].solverPosition += vector2 * crossFade;
				NJJAAKBPFPF.chain[chain2Index].nodes[0].solverPosition -= vector2 * inverseCrossFade;
			}
		}

		public void CLHDFAJKKFA(IKSolverFullBody NJJAAKBPFPF)
		{
			nominalDistance = Vector3.Distance(NJJAAKBPFPF.chain[chain1Index].nodes[0].transform.position, NJJAAKBPFPF.chain[chain2Index].nodes[0].transform.position);
			isRigid = pushElasticity <= 0f && pullElasticity <= 0f;
			if (isRigid)
			{
				float num = NJJAAKBPFPF.chain[chain1Index].pull - NJJAAKBPFPF.chain[chain2Index].pull;
				crossFade = 1f - (0.5f + num * 0.5f);
			}
			else
			{
				crossFade = 0.5f;
			}
			inverseCrossFade = 1f - crossFade;
		}
	}

	[Serializable]
	public enum Smoothing
	{
		None,
		Exponential,
		Cubic
	}

	[Range(0f, 1f)]
	public float pin;

	[Range(0f, 1f)]
	public float pull = 1f;

	[Range(0f, 1f)]
	public float push;

	[Range(-1f, 1f)]
	public float pushParent;

	[Range(0f, 1f)]
	public float reach = 0.1f;

	public Smoothing reachSmoothing = Smoothing.Exponential;

	public Smoothing pushSmoothing = Smoothing.Exponential;

	public IKSolver.Node[] nodes = new IKSolver.Node[0];

	public int[] children = new int[0];

	public ChildConstraint[] childConstraints = new ChildConstraint[0];

	public IKConstraintBend bendConstraint = new IKConstraintBend();

	private float rootLength;

	private bool initiated;

	private float length;

	private float distance;

	private IKSolver.Point p;

	private float reachForce;

	private float pullParentSum;

	private float[] crossFades;

	private float sqrMag1;

	private float sqrMag2;

	private float sqrMagDif;

	private const float maxLimbLength = 0.99999f;

	public bool AFFJPPPMDLD(ref string DKMPBDOFJNA)
	{
		if (nodes.Length == 0)
		{
			DKMPBDOFJNA = "FBIK chain contains no nodes.";
			return false;
		}
		IKSolver.Node[] array = nodes;
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i].transform == null)
			{
				DKMPBDOFJNA = "Node transform is null in FBIK chain.";
				return false;
			}
		}
		return true;
	}

	public void LGFKKLDMMIH(IKSolverFullBody NJJAAKBPFPF)
	{
		if (!initiated)
		{
			return;
		}
		for (int i = 0; i < children.Length; i++)
		{
			NJJAAKBPFPF.chain[children[i]].LGFKKLDMMIH(NJJAAKBPFPF);
		}
		if (reachForce <= 0f)
		{
			return;
		}
		Vector3 vector = nodes[2].solverPosition - nodes[0].solverPosition;
		if (!(vector == Vector3.zero))
		{
			float magnitude = vector.magnitude;
			Vector3 vector2 = vector / magnitude * length;
			float num = Mathf.Clamp(magnitude / length, 1f - reachForce, 1f + reachForce) - 1f;
			num = Mathf.Clamp(num + reachForce, -1f, 1f);
			switch (reachSmoothing)
			{
			case Smoothing.Exponential:
				num *= num;
				break;
			case Smoothing.Cubic:
				num *= num * num;
				break;
			}
			Vector3 vector3 = vector2 * Mathf.Clamp(num, 0f, magnitude);
			nodes[0].solverPosition += vector3 * (1f - nodes[0].effectorPositionWeight);
			nodes[2].solverPosition += vector3;
		}
	}

	private Vector3 ONPCFLBJPBM(Vector3 IFGBNJHLALG, Vector3 PDGHBPFFIJB, float JKGKBGCPPDN)
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0004: Stack underflow*/ >= /*Error near IL_0004: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = (double)/*Error near IL_0005: Stack underflow*/;
		/*Error near IL_0005: Invalid branch target*/;
	}

	public void IJOPIOHFDJN(Vector3 OPADFCOKLIM)
	{
		nodes[nodes.Length - 1].solverPosition = OPADFCOKLIM;
		for (int num = nodes.Length - 2; num > -1; num--)
		{
			nodes[num].solverPosition = ONPCFLBJPBM(nodes[num].solverPosition, nodes[num + 1].solverPosition, nodes[num].length);
		}
	}

	protected Vector3 FCEGBJHECKM(Vector3 MAFGBGEHLBJ, Vector3 MONIADGKGIK, float FIHEJCGCFMJ)
	{
		float num = (FIHEJCGCFMJ * FIHEJCGCFMJ + sqrMagDif) / 2f / FIHEJCGCFMJ;
		float y = (float)Math.Sqrt(Mathf.Clamp(sqrMag1 - num * num, 0f, float.PositiveInfinity));
		if (MAFGBGEHLBJ == Vector3.zero)
		{
			return Vector3.zero;
		}
		return Quaternion.LookRotation(MAFGBGEHLBJ, MONIADGKGIK) * new Vector3(0f, y, num);
	}

	public void APHLDNFAHJM(IKSolverFullBody NJJAAKBPFPF, bool BDAJPKMHDKK)
	{
		if (!initiated)
		{
			return;
		}
		for (int i = 0; i < nodes.Length; i++)
		{
			nodes[i].solverPosition = nodes[i].transform.position + nodes[i].offset;
		}
		DNLGGDLCCAF(NJJAAKBPFPF);
		if (!BDAJPKMHDKK)
		{
			return;
		}
		for (int j = 0; j < childConstraints.Length; j++)
		{
			childConstraints[j].CLHDFAJKKFA(NJJAAKBPFPF);
		}
		if (children.Length != 0)
		{
			float num = nodes[nodes.Length - 1].effectorPositionWeight;
			for (int k = 0; k < children.Length; k++)
			{
				num += NJJAAKBPFPF.chain[children[k]].nodes[0].effectorPositionWeight * NJJAAKBPFPF.chain[children[k]].pull;
			}
			num = Mathf.Clamp(num, 1f, float.PositiveInfinity);
			for (int l = 0; l < children.Length; l++)
			{
				crossFades[l] = NJJAAKBPFPF.chain[children[l]].nodes[0].effectorPositionWeight * NJJAAKBPFPF.chain[children[l]].pull / num;
			}
		}
		pullParentSum = 0f;
		for (int m = 0; m < children.Length; m++)
		{
			pullParentSum += NJJAAKBPFPF.chain[children[m]].pull;
		}
		pullParentSum = Mathf.Clamp(pullParentSum, 1f, float.PositiveInfinity);
		if (nodes.Length == 3)
		{
			reachForce = reach * Mathf.Clamp(nodes[2].effectorPositionWeight, 0f, 1f);
		}
		else
		{
			reachForce = 0f;
		}
		if (push > 0f && nodes.Length > 1)
		{
			distance = Vector3.Distance(nodes[0].transform.position, nodes[nodes.Length - 1].transform.position);
		}
	}

	private void HGJPMINHDKM(IKSolverFullBody NJJAAKBPFPF)
	{
		for (int i = 0; i < childConstraints.Length; i++)
		{
			childConstraints[i].JBAIHBCCAKG(NJJAAKBPFPF);
		}
	}

	public void FCCHDIONBNB(IKSolverFullBody NJJAAKBPFPF)
	{
		for (int i = 0; i < children.Length; i++)
		{
			NJJAAKBPFPF.chain[children[i]].FCCHDIONBNB(NJJAAKBPFPF);
		}
		if (children.Length == 0)
		{
			IJOPIOHFDJN(nodes[nodes.Length - 1].solverPosition);
			return;
		}
		Vector3 solverPosition = nodes[nodes.Length - 1].solverPosition;
		HGJPMINHDKM(NJJAAKBPFPF);
		for (int j = 0; j < children.Length; j++)
		{
			Vector3 vector = NJJAAKBPFPF.chain[children[j]].nodes[0].solverPosition;
			if (NJJAAKBPFPF.chain[children[j]].rootLength > 0f)
			{
				vector = ONPCFLBJPBM(nodes[nodes.Length - 1].solverPosition, NJJAAKBPFPF.chain[children[j]].nodes[0].solverPosition, NJJAAKBPFPF.chain[children[j]].rootLength);
			}
			if (pullParentSum > 0f)
			{
				solverPosition += (vector - nodes[nodes.Length - 1].solverPosition) * (NJJAAKBPFPF.chain[children[j]].pull / pullParentSum);
			}
		}
		IJOPIOHFDJN(Vector3.Lerp(solverPosition, nodes[nodes.Length - 1].solverPosition, pin));
	}

	public void DIJEBFFMCGA(IKSolverFullBody NJJAAKBPFPF)
	{
		initiated = false;
		IKSolver.Node[] array = nodes;
		foreach (IKSolver.Node obj in array)
		{
			obj.solverPosition = obj.transform.position;
		}
		DNLGGDLCCAF(NJJAAKBPFPF);
		ChildConstraint[] array2 = childConstraints;
		for (int i = 0; i < array2.Length; i++)
		{
			array2[i].DIJEBFFMCGA(NJJAAKBPFPF);
		}
		if (nodes.Length == 3)
		{
			bendConstraint.MNIFFBEPLKJ(nodes[0].transform, nodes[1].transform, nodes[2].transform);
			bendConstraint.DIJEBFFMCGA(NJJAAKBPFPF);
		}
		crossFades = new float[children.Length];
		initiated = true;
	}

	private void DNLGGDLCCAF(IKSolverFullBody NJJAAKBPFPF)
	{
		length = 0f;
		for (int i = 0; i < nodes.Length - 1; i++)
		{
			nodes[i].length = Vector3.Distance(nodes[i].transform.position, nodes[i + 1].transform.position);
			length += nodes[i].length;
			if (nodes[i].length == 0f)
			{
				FBGGNGGLJNB.CMHFCBLMKEL("Bone " + nodes[i].transform.name + " - " + nodes[i + 1].transform.name + " length is zero, can not solve.", nodes[i].transform);
				return;
			}
		}
		for (int j = 0; j < children.Length; j++)
		{
			NJJAAKBPFPF.chain[children[j]].rootLength = (NJJAAKBPFPF.chain[children[j]].nodes[0].transform.position - nodes[nodes.Length - 1].transform.position).magnitude;
			if (NJJAAKBPFPF.chain[children[j]].rootLength == 0f)
			{
				return;
			}
		}
		if (nodes.Length == 3)
		{
			sqrMag1 = nodes[0].length * nodes[0].length;
			sqrMag2 = nodes[1].length * nodes[1].length;
			sqrMagDif = sqrMag1 - sqrMag2;
		}
	}

	private void IIOOBCBDDNP(Vector3 OPADFCOKLIM)
	{
		if (rootLength > 0f)
		{
			OPADFCOKLIM = ONPCFLBJPBM(nodes[0].solverPosition, OPADFCOKLIM, rootLength);
		}
		nodes[0].solverPosition = OPADFCOKLIM;
		for (int i = 1; i < nodes.Length; i++)
		{
			nodes[i].solverPosition = ONPCFLBJPBM(nodes[i].solverPosition, nodes[i - 1].solverPosition, nodes[i - 1].length);
		}
	}

	public FBIKChain(float DJBHFMMJEAD, float EIMLKJLDPKF, params Transform[] LABABDAONKM)
	{
		pin = DJBHFMMJEAD;
		pull = EIMLKJLDPKF;
		ANLDEPCABGM(LABABDAONKM);
		children = new int[0];
	}

	public void FEHEKKODGEL(IKSolverFullBody NJJAAKBPFPF)
	{
		HGJPMINHDKM(NJJAAKBPFPF);
		for (int i = 0; i < children.Length; i++)
		{
			INHCONBBHGL(nodes[nodes.Length - 1], NJJAAKBPFPF.chain[children[i]].nodes[0], crossFades[i], NJJAAKBPFPF.chain[children[i]].rootLength);
		}
	}

	private void INHCONBBHGL(IKSolver.Node MAOCJJHALEG, IKSolver.Node GGHLMDBCKNN, float HABIGHFPFBO, float MEEPBPJJGMN)
	{
		Vector3 vector = GGHLMDBCKNN.solverPosition - MAOCJJHALEG.solverPosition;
		float magnitude = vector.magnitude;
		if (MEEPBPJJGMN != magnitude && magnitude != 0f)
		{
			Vector3 vector2 = vector * (1f - MEEPBPJJGMN / magnitude);
			MAOCJJHALEG.solverPosition += vector2 * HABIGHFPFBO;
			GGHLMDBCKNN.solverPosition -= vector2 * (1f - HABIGHFPFBO);
		}
	}

	public void ICKPDNIEKHL(IKSolverFullBody NJJAAKBPFPF, bool NLPNOOFKECP = false)
	{
		if (!initiated)
		{
			return;
		}
		for (int i = 0; i < children.Length; i++)
		{
			NJJAAKBPFPF.chain[children[i]].ICKPDNIEKHL(NJJAAKBPFPF, NLPNOOFKECP);
		}
		if (nodes.Length == 3)
		{
			Vector3 vector = nodes[2].solverPosition - nodes[0].solverPosition;
			float magnitude = vector.magnitude;
			if (magnitude != 0f)
			{
				float num = Mathf.Clamp(magnitude, 0f, length * 0.99999f);
				Vector3 mAFGBGEHLBJ = vector / magnitude * num;
				Vector3 mONIADGKGIK = ((NLPNOOFKECP && bendConstraint.initiated) ? bendConstraint.EEHINFFNBBM(NJJAAKBPFPF) : (nodes[1].solverPosition - nodes[0].solverPosition));
				Vector3 vector2 = FCEGBJHECKM(mAFGBGEHLBJ, mONIADGKGIK, num);
				nodes[1].solverPosition = nodes[0].solverPosition + vector2;
			}
		}
	}

	public FBIKChain()
	{
	}

	public void KKOJIKIGGNO(IKSolverFullBody NJJAAKBPFPF, Vector3 OPADFCOKLIM)
	{
		IIOOBCBDDNP(OPADFCOKLIM);
		int num = Mathf.Clamp(NJJAAKBPFPF.iterations, 2, 4);
		if (childConstraints.Length != 0)
		{
			for (int i = 0; i < num; i++)
			{
				FEHEKKODGEL(NJJAAKBPFPF);
			}
		}
		for (int j = 0; j < children.Length; j++)
		{
			NJJAAKBPFPF.chain[children[j]].KKOJIKIGGNO(NJJAAKBPFPF, nodes[nodes.Length - 1].solverPosition);
		}
	}

	public void ANLDEPCABGM(params Transform[] LKEIHEIDALH)
	{
		nodes = new IKSolver.Node[LKEIHEIDALH.Length];
		for (int i = 0; i < LKEIHEIDALH.Length; i++)
		{
			nodes[i] = new IKSolver.Node(LKEIHEIDALH[i]);
		}
	}

	public int FDFPFBOFKLO(Transform DAPJOOLFNEB)
	{
		for (int i = 0; i < nodes.Length; i++)
		{
			if (nodes[i].transform == DAPJOOLFNEB)
			{
				return i;
			}
		}
		return -1;
	}

	public Vector3 DKFGGMGIDHM(IKSolverFullBody NJJAAKBPFPF)
	{
		Vector3 zero = Vector3.zero;
		for (int i = 0; i < children.Length; i++)
		{
			zero += NJJAAKBPFPF.chain[children[i]].DKFGGMGIDHM(NJJAAKBPFPF) * NJJAAKBPFPF.chain[children[i]].pushParent;
		}
		nodes[nodes.Length - 1].solverPosition += zero;
		if (nodes.Length < 2)
		{
			return Vector3.zero;
		}
		if (push <= 0f)
		{
			return Vector3.zero;
		}
		Vector3 vector = nodes[2].solverPosition - nodes[0].solverPosition;
		float magnitude = vector.magnitude;
		if (magnitude == 0f)
		{
			return Vector3.zero;
		}
		float num = 1f - magnitude / distance;
		if (num <= 0f)
		{
			return Vector3.zero;
		}
		switch (pushSmoothing)
		{
		case Smoothing.Exponential:
			num *= num;
			break;
		case Smoothing.Cubic:
			num *= num * num;
			break;
		}
		Vector3 vector2 = -vector * num * push;
		nodes[0].solverPosition += vector2;
		return vector2;
	}
}
