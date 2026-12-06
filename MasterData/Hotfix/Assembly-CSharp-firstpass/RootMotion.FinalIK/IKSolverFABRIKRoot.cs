using System;
using UnityEngine;

namespace RootMotion.FinalIK;

[Serializable]
public class IKSolverFABRIKRoot : IKSolver
{
	public int iterations = 4;

	[Range(0f, 1f)]
	public float rootPin;

	public FABRIKChain[] chains = new FABRIKChain[0];

	private bool zeroWeightApplied;

	private bool[] isRoot;

	private Vector3 rootDefaultPosition;

	protected override void LKOLLIOIEBI()
	{
		if (IKPositionWeight <= 0f && zeroWeightApplied)
		{
			return;
		}
		IKPositionWeight = Mathf.Clamp(IKPositionWeight, 0f, 1f);
		for (int i = 0; i < chains.Length; i++)
		{
			chains[i].ik.solver.IKPositionWeight = IKPositionWeight;
		}
		if (IKPositionWeight <= 0f)
		{
			zeroWeightApplied = true;
			return;
		}
		zeroWeightApplied = false;
		for (int j = 0; j < iterations; j++)
		{
			for (int k = 0; k < chains.Length; k++)
			{
				if (isRoot[k])
				{
					chains[k].FCCHDIONBNB(chains);
				}
			}
			Vector3 vector = COAPJPEPDFO();
			root.position = vector;
			for (int l = 0; l < chains.Length; l++)
			{
				if (isRoot[l])
				{
					chains[l].KKOJIKIGGNO(vector, chains);
				}
			}
		}
	}

	public override Point[] EGIGNBIDGBN()
	{
		Point[] GNCIPBELLEF = new Point[0];
		for (int i = 0; i < chains.Length; i++)
		{
			NGDGAMIBCGK(ref GNCIPBELLEF, chains[i]);
		}
		return GNCIPBELLEF;
	}

	public override Point GNGLOGNENCG(Transform PPJGFEAOAKE)
	{
		Point point = null;
		for (int i = 0; i < chains.Length; i++)
		{
			point = chains[i].ik.solver.GNGLOGNENCG(PPJGFEAOAKE);
			if (point != null)
			{
				return point;
			}
		}
		return null;
	}

	private bool LGPIIEOFNDC(int JFDBEBMJNEE)
	{
		for (int i = 0; i < chains.Length; i++)
		{
			for (int j = 0; j < chains[i].children.Length; j++)
			{
				if (chains[i].children[j] == JFDBEBMJNEE)
				{
					return false;
				}
			}
		}
		return true;
	}

	public override void JFNAPJILEAK()
	{
		rootDefaultPosition = root.localPosition;
		for (int i = 0; i < chains.Length; i++)
		{
			chains[i].ik.solver.JFNAPJILEAK();
		}
	}

	public override void KGADBPEOJDC()
	{
		if (initiated)
		{
			root.localPosition = rootDefaultPosition;
			for (int i = 0; i < chains.Length; i++)
			{
				chains[i].ik.solver.KGADBPEOJDC();
			}
		}
	}

	private Vector3 COAPJPEPDFO()
	{
		Vector3 position = root.position;
		if (rootPin >= 1f)
		{
			return position;
		}
		float num = 0f;
		for (int i = 0; i < chains.Length; i++)
		{
			if (isRoot[i])
			{
				num += chains[i].pull;
			}
		}
		for (int j = 0; j < chains.Length; j++)
		{
			if (isRoot[j] && num > 0f)
			{
				position += (chains[j].ik.solver.bones[0].solverPosition - root.position) * (chains[j].pull / Mathf.Clamp(num, 1f, num));
			}
		}
		return Vector3.Lerp(position, root.position, rootPin);
	}

	protected override void DFFODAOPDON()
	{
		for (int i = 0; i < chains.Length; i++)
		{
			chains[i].DIJEBFFMCGA();
		}
		isRoot = new bool[chains.Length];
		for (int j = 0; j < chains.Length; j++)
		{
			isRoot[j] = LGPIIEOFNDC(j);
		}
	}

	private void NGDGAMIBCGK(ref Point[] GNCIPBELLEF, FABRIKChain HIHEBIDDNAP)
	{
		Point[] array = HIHEBIDDNAP.ik.solver.EGIGNBIDGBN();
		Array.Resize(ref GNCIPBELLEF, GNCIPBELLEF.Length + array.Length);
		int num = 0;
		for (int i = GNCIPBELLEF.Length - array.Length; i < GNCIPBELLEF.Length; i++)
		{
			GNCIPBELLEF[i] = array[num];
			num++;
		}
	}

	public override bool AFFJPPPMDLD(ref string DKMPBDOFJNA)
	{
		if (chains.Length == 0)
		{
			DKMPBDOFJNA = "IKSolverFABRIKRoot contains no chains.";
			return false;
		}
		FABRIKChain[] array = chains;
		for (int i = 0; i < array.Length; i++)
		{
			if (!array[i].AFFJPPPMDLD(ref DKMPBDOFJNA))
			{
				return false;
			}
		}
		for (int j = 0; j < chains.Length; j++)
		{
			for (int k = 0; k < chains.Length; k++)
			{
				if (j != k && chains[j].ik == chains[k].ik)
				{
					DKMPBDOFJNA = chains[j].ik.name + " is represented more than once in IKSolverFABRIKRoot chain.";
					return false;
				}
			}
		}
		for (int l = 0; l < chains.Length; l++)
		{
			for (int m = 0; m < chains[l].children.Length; m++)
			{
				int num = chains[l].children[m];
				if (num < 0)
				{
					DKMPBDOFJNA = chains[l].ik.name + "IKSolverFABRIKRoot chain at index " + l + " has invalid children array. Child index is < 0.";
					return false;
				}
				if (num == l)
				{
					DKMPBDOFJNA = chains[l].ik.name + "IKSolverFABRIKRoot chain at index " + l + " has invalid children array. Child index is referencing to itself.";
					return false;
				}
				if (num >= chains.Length)
				{
					DKMPBDOFJNA = chains[l].ik.name + "IKSolverFABRIKRoot chain at index " + l + " has invalid children array. Child index > number of chains";
					return false;
				}
				for (int n = 0; n < chains.Length; n++)
				{
					if (num != n)
					{
						continue;
					}
					for (int num2 = 0; num2 < chains[n].children.Length; num2++)
					{
						if (chains[n].children[num2] == l)
						{
							DKMPBDOFJNA = "Circular parenting. " + chains[n].ik.name + " already has " + chains[l].ik.name + " listed as it's child.";
							return false;
						}
					}
				}
				for (int num3 = 0; num3 < chains[l].children.Length; num3++)
				{
					if (m != num3 && chains[l].children[num3] == num)
					{
						DKMPBDOFJNA = "Chain number " + num + " is represented more than once in the children of " + chains[l].ik.name;
						return false;
					}
				}
			}
		}
		return true;
	}
}
