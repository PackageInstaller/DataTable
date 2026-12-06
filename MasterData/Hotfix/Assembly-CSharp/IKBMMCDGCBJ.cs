using CommonFrameWork;
using GF2.FixedMath;
using UnityEngine;

public class IKBMMCDGCBJ : Singleton<IKBMMCDGCBJ>, HHJNOAIMJDL
{
	public Vector3 DEMILDDLMBN
	{
		get
		{
			return new Vector3(Gizmos.color.r, Gizmos.color.g, Gizmos.color.b);
		}
		set
		{
			Gizmos.color = new Color(value.x, value.y, value.z);
		}
	}

	public void DMBMGOFAAHK(Vector3 FEJNILNCPEL, Vector3 BHPNAHLMIHE)
	{
		Gizmos.DrawLine(FEJNILNCPEL, BHPNAHLMIHE);
	}

	public void IFHKNAHKCGL(Vector3 OEKBDIEELED, Vector3 MICLJJNHJEA)
	{
		Gizmos.DrawWireCube(OEKBDIEELED, MICLJJNHJEA);
	}

	public void CAPNBNFAKKG(Vector3 OEKBDIEELED, fix64 KKLLNAOJDIL)
	{
		Gizmos.DrawWireSphere(OEKBDIEELED, KKLLNAOJDIL.AEGDKGKFIEC());
	}
}
