using System;
using UnityEngine;

namespace RootMotion.FinalIK;

[Serializable]
public class IKSolverFullBody : IKSolver
{
	[Range(0f, 10f)]
	public int iterations = 4;

	public FBIKChain[] chain = new FBIKChain[0];

	public IKEffector[] effectors = new IKEffector[0];

	public IKMappingSpine spineMapping = new IKMappingSpine();

	public IKMappingBone[] boneMappings = new IKMappingBone[0];

	public IKMappingLimb[] limbMappings = new IKMappingLimb[0];

	public bool FABRIKPass = true;

	public BAOKIKPBPCC OnPreRead;

	public BAOKIKPBPCC OnPreSolve;

	public CBCHOOEKOCG OnPreIteration;

	public CBCHOOEKOCG OnPostIteration;

	public BAOKIKPBPCC OnPreBend;

	public BAOKIKPBPCC OnPostSolve;

	public BAOKIKPBPCC OnStoreDefaultLocalState;

	public BAOKIKPBPCC OnFixTransforms;

	protected override void LKOLLIOIEBI()
	{
		if (IKPositionWeight <= 0f)
		{
			for (int i = 0; i < effectors.Length; i++)
			{
				effectors[i].positionOffset = Vector3.zero;
			}
		}
		else if (chain.Length != 0)
		{
			IKPositionWeight = Mathf.Clamp(IKPositionWeight, 0f, 1f);
			if (OnPreRead != null)
			{
				OnPreRead();
			}
			APHLDNFAHJM();
			if (OnPreSolve != null)
			{
				OnPreSolve();
			}
			JBAIHBCCAKG();
			if (OnPostSolve != null)
			{
				OnPostSolve();
			}
			AAOKGCFKMGK();
			for (int j = 0; j < effectors.Length; j++)
			{
				effectors[j].JIGMAHGCBPJ();
			}
		}
	}

	public IKEffector MFLOGMKLINF(Transform GIANBBJADPH)
	{
		for (int i = 0; i < effectors.Length; i++)
		{
			if (effectors[i].bone == GIANBBJADPH)
			{
				return effectors[i];
			}
		}
		return null;
	}

	public FBIKChain KGDIFAOBBJA(Transform PPJGFEAOAKE)
	{
		int num = OJCNDHCHNMC(PPJGFEAOAKE);
		if (num == -1)
		{
			return null;
		}
		return chain[num];
	}

	protected virtual void AAOKGCFKMGK()
	{
		if (IKPositionWeight <= 0f)
		{
			return;
		}
		if (iterations > 0)
		{
			spineMapping.AAOKGCFKMGK(this);
			for (int i = 0; i < boneMappings.Length; i++)
			{
				boneMappings[i].AAOKGCFKMGK(IKPositionWeight);
			}
		}
		for (int j = 0; j < limbMappings.Length; j++)
		{
			limbMappings[j].AAOKGCFKMGK(this, iterations > 0);
		}
	}

	public override void KGADBPEOJDC()
	{
		if (initiated && !(IKPositionWeight <= 0f))
		{
			spineMapping.KGADBPEOJDC();
			for (int i = 0; i < limbMappings.Length; i++)
			{
				limbMappings[i].KGADBPEOJDC();
			}
			for (int j = 0; j < boneMappings.Length; j++)
			{
				boneMappings[j].KGADBPEOJDC();
			}
			if (OnFixTransforms != null)
			{
				OnFixTransforms();
			}
		}
	}

	public int OJCNDHCHNMC(Transform PPJGFEAOAKE)
	{
		for (int i = 0; i < chain.Length; i++)
		{
			for (int j = 0; j < chain[i].nodes.Length; j++)
			{
				if (chain[i].nodes[j].transform == PPJGFEAOAKE)
				{
					return i;
				}
			}
		}
		return -1;
	}

	protected virtual void APHLDNFAHJM()
	{
		for (int i = 0; i < chain.Length; i++)
		{
			if (chain[i].bendConstraint.initiated)
			{
				chain[i].bendConstraint.MNNHCKFOMGJ(IKPositionWeight, MFLOGMKLINF(chain[i].nodes[2].transform).positionWeight);
			}
		}
		for (int j = 0; j < effectors.Length; j++)
		{
			effectors[j].AHFAENFHNIM(this);
		}
		for (int k = 0; k < effectors.Length; k++)
		{
			effectors[k].CLHDFAJKKFA(this);
		}
		for (int l = 0; l < chain.Length; l++)
		{
			chain[l].APHLDNFAHJM(this, iterations > 0);
		}
		if (iterations > 0)
		{
			spineMapping.APHLDNFAHJM();
			for (int m = 0; m < boneMappings.Length; m++)
			{
				boneMappings[m].APHLDNFAHJM();
			}
		}
		for (int n = 0; n < limbMappings.Length; n++)
		{
			limbMappings[n].APHLDNFAHJM();
		}
	}

	public override void JFNAPJILEAK()
	{
		spineMapping.JFNAPJILEAK();
		for (int i = 0; i < limbMappings.Length; i++)
		{
			limbMappings[i].JFNAPJILEAK();
		}
		for (int j = 0; j < boneMappings.Length; j++)
		{
			boneMappings[j].JFNAPJILEAK();
		}
		if (OnStoreDefaultLocalState != null)
		{
			OnStoreDefaultLocalState();
		}
	}

	public override bool AFFJPPPMDLD(ref string DKMPBDOFJNA)
	{
		if (chain == null)
		{
			DKMPBDOFJNA = "FBIK chain is null, can't initiate solver.";
			return false;
		}
		if (chain.Length == 0)
		{
			DKMPBDOFJNA = "FBIK chain length is 0, can't initiate solver.";
			return false;
		}
		for (int i = 0; i < chain.Length; i++)
		{
			if (!chain[i].AFFJPPPMDLD(ref DKMPBDOFJNA))
			{
				return false;
			}
		}
		IKEffector[] array = effectors;
		for (int j = 0; j < array.Length; j++)
		{
			if (!array[j].AFFJPPPMDLD(this, ref DKMPBDOFJNA))
			{
				return false;
			}
		}
		if (!spineMapping.AFFJPPPMDLD(this, ref DKMPBDOFJNA))
		{
			return false;
		}
		IKMappingLimb[] array2 = limbMappings;
		for (int j = 0; j < array2.Length; j++)
		{
			if (!array2[j].AFFJPPPMDLD(this, ref DKMPBDOFJNA))
			{
				return false;
			}
		}
		IKMappingBone[] array3 = boneMappings;
		for (int j = 0; j < array3.Length; j++)
		{
			if (!array3[j].AFFJPPPMDLD(this, ref DKMPBDOFJNA))
			{
				return false;
			}
		}
		return true;
	}

	public override Point GNGLOGNENCG(Transform PPJGFEAOAKE)
	{
		for (int i = 0; i < chain.Length; i++)
		{
			for (int j = 0; j < chain[i].nodes.Length; j++)
			{
				if (chain[i].nodes[j].transform == PPJGFEAOAKE)
				{
					return chain[i].nodes[j];
				}
			}
		}
		return null;
	}

	public void JPGADFPFHHD(Transform PPJGFEAOAKE, out int JNIIHGBPLKH, out int GAJPCGHJGAL)
	{
		JNIIHGBPLKH = OJCNDHCHNMC(PPJGFEAOAKE);
		if (JNIIHGBPLKH == -1)
		{
			GAJPCGHJGAL = -1;
		}
		else
		{
			GAJPCGHJGAL = chain[JNIIHGBPLKH].FDFPFBOFKLO(PPJGFEAOAKE);
		}
	}

	public Node HBHPEJABANN(int JNIIHGBPLKH, int GAJPCGHJGAL)
	{
		return chain[JNIIHGBPLKH].nodes[GAJPCGHJGAL];
	}

	protected override void DFFODAOPDON()
	{
		for (int i = 0; i < chain.Length; i++)
		{
			chain[i].DIJEBFFMCGA(this);
		}
		IKEffector[] array = effectors;
		for (int j = 0; j < array.Length; j++)
		{
			array[j].DIJEBFFMCGA(this);
		}
		spineMapping.DIJEBFFMCGA(this);
		IKMappingBone[] array2 = boneMappings;
		for (int j = 0; j < array2.Length; j++)
		{
			array2[j].DIJEBFFMCGA(this);
		}
		IKMappingLimb[] array3 = limbMappings;
		for (int j = 0; j < array3.Length; j++)
		{
			array3[j].DIJEBFFMCGA(this);
		}
	}

	protected virtual void OBGGBPIMNFA()
	{
		chain[0].ICKPDNIEKHL(this, NLPNOOFKECP: true);
	}

	public override Point[] EGIGNBIDGBN()
	{
		int num = 0;
		for (int i = 0; i < chain.Length; i++)
		{
			num += chain[i].nodes.Length;
		}
		Point[] array = new Point[num];
		int num2 = 0;
		for (int j = 0; j < chain.Length; j++)
		{
			for (int k = 0; k < chain[j].nodes.Length; k++)
			{
				array[num2] = chain[j].nodes[k];
				num2++;
			}
		}
		return array;
	}

	protected virtual void JBAIHBCCAKG()
	{
		if (iterations > 0)
		{
			for (int i = 0; i < ((!FABRIKPass) ? 1 : iterations); i++)
			{
				if (OnPreIteration != null)
				{
					OnPreIteration(i);
				}
				for (int j = 0; j < effectors.Length; j++)
				{
					if (effectors[j].isEndEffector)
					{
						effectors[j].Update(this);
					}
				}
				if (FABRIKPass)
				{
					chain[0].DKFGGMGIDHM(this);
					if (FABRIKPass)
					{
						chain[0].LGFKKLDMMIH(this);
					}
					for (int k = 0; k < effectors.Length; k++)
					{
						if (!effectors[k].isEndEffector)
						{
							effectors[k].Update(this);
						}
					}
				}
				chain[0].ICKPDNIEKHL(this);
				if (FABRIKPass)
				{
					chain[0].FCCHDIONBNB(this);
					for (int l = 0; l < effectors.Length; l++)
					{
						if (!effectors[l].isEndEffector)
						{
							effectors[l].Update(this);
						}
					}
					chain[0].KKOJIKIGGNO(this, chain[0].nodes[0].solverPosition);
				}
				if (OnPostIteration != null)
				{
					OnPostIteration(i);
				}
			}
		}
		if (OnPreBend != null)
		{
			OnPreBend();
		}
		for (int m = 0; m < effectors.Length; m++)
		{
			if (effectors[m].isEndEffector)
			{
				effectors[m].Update(this);
			}
		}
		OBGGBPIMNFA();
	}
}
