using System;
using UnityEngine;

namespace RootMotion.FinalIK;

[Serializable]
public class FABRIKChain
{
	public FABRIK ik;

	[Range(0f, 1f)]
	public float pull = 1f;

	[Range(0f, 1f)]
	public float pin = 1f;

	public int[] children = new int[0];

	private Vector3 COAPJPEPDFO(FABRIKChain[] HIHEBIDDNAP)
	{
		Vector3 vector = ik.solver.JEIECADFLNO();
		if (pin >= 1f)
		{
			return vector;
		}
		float num = 0f;
		for (int i = 0; i < children.Length; i++)
		{
			num += HIHEBIDDNAP[children[i]].pull;
		}
		if (num <= 0f)
		{
			return vector;
		}
		if (num < 1f)
		{
			num = 1f;
		}
		Vector3 vector2 = vector;
		for (int j = 0; j < children.Length; j++)
		{
			Vector3 vector3 = HIHEBIDDNAP[children[j]].ik.solver.bones[0].solverPosition - vector;
			float num2 = HIHEBIDDNAP[children[j]].pull / num;
			vector2 += vector3 * num2;
		}
		if (pin <= 0f)
		{
			return vector2;
		}
		return vector2 + (vector - vector2) * pin;
	}

	public bool AFFJPPPMDLD(ref string DKMPBDOFJNA)
	{
		if (ik == null)
		{
			DKMPBDOFJNA = "IK unassigned in FABRIKChain.";
			return false;
		}
		if (!ik.solver.AFFJPPPMDLD(ref DKMPBDOFJNA))
		{
			return false;
		}
		return true;
	}

	public void FCCHDIONBNB(FABRIKChain[] HIHEBIDDNAP)
	{
		for (int i = 0; i < children.Length; i++)
		{
			HIHEBIDDNAP[children[i]].FCCHDIONBNB(HIHEBIDDNAP);
		}
		if (children.Length == 0)
		{
			ik.solver.PPFJJCPJMJK(ik.solver.JEIECADFLNO());
		}
		else
		{
			ik.solver.PPFJJCPJMJK(COAPJPEPDFO(HIHEBIDDNAP));
		}
	}

	public void DIJEBFFMCGA()
	{
		ik.enabled = false;
	}

	public void KKOJIKIGGNO(Vector3 DFMPIPGAKKI, FABRIKChain[] HIHEBIDDNAP)
	{
		ik.solver.BOGFPIIOCLN(DFMPIPGAKKI);
		for (int i = 0; i < children.Length; i++)
		{
			HIHEBIDDNAP[children[i]].KKOJIKIGGNO(ik.solver.bones[ik.solver.bones.Length - 1].transform.position, HIHEBIDDNAP);
		}
	}
}
