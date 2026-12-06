using System.Runtime.CompilerServices;
using UnityEngine;

public struct CPBDOLJNLND : LKBDKDBONLE
{
	private const float MBJHILAEGLO = 100f;

	[CompilerGenerated]
	private Vector3 OOJNGCGKHIC__BackingField;

	[CompilerGenerated]
	private Vector3 DGCCIMDIONH__BackingField;

	[CompilerGenerated]
	private Vector3 NHMJEBMBBGA__BackingField;

	[CompilerGenerated]
	private Vector3 OJDOHLEJNEL__BackingField;

	[CompilerGenerated]
	private Vector3 BOPEDKIPDEB__BackingField;

	[CompilerGenerated]
	private Vector3 OIDKPHAENJE__BackingField;

	public Vector3 LPNFECJHPAN
	{
		[CompilerGenerated]
		get
		{
			return OOJNGCGKHIC__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			OOJNGCGKHIC__BackingField = value;
		}
	}

	public Vector3 DPGGJNAAJJO
	{
		[CompilerGenerated]
		get
		{
			return DGCCIMDIONH__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			DGCCIMDIONH__BackingField = value;
		}
	}

	public Vector3 PFNMMNOCEDL
	{
		[CompilerGenerated]
		get
		{
			return NHMJEBMBBGA__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			NHMJEBMBBGA__BackingField = value;
		}
	}

	public Vector3 NMPNMHNLPGE
	{
		[CompilerGenerated]
		get
		{
			return OJDOHLEJNEL__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			OJDOHLEJNEL__BackingField = value;
		}
	}

	public Vector3 GPHDCFACILF
	{
		[CompilerGenerated]
		get
		{
			return BOPEDKIPDEB__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			BOPEDKIPDEB__BackingField = value;
		}
	}

	public Vector3 OGAKLFKBAFA
	{
		[CompilerGenerated]
		get
		{
			return OIDKPHAENJE__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			OIDKPHAENJE__BackingField = value;
		}
	}

	private bool PLNDFADCIDH(string[] DABCNBOGPBL, int JFDBEBMJNEE, out Vector3 HIBJHKBGELE)
	{
		HIBJHKBGELE = Vector3.zero;
		if (DABCNBOGPBL.Length > JFDBEBMJNEE && float.TryParse(DABCNBOGPBL[JFDBEBMJNEE], out var result))
		{
			HIBJHKBGELE.y = result;
			return true;
		}
		return false;
	}

	private bool HINPLMNJMJJ(string[] DABCNBOGPBL, int JFDBEBMJNEE, out Vector3 HIBJHKBGELE)
	{
		HIBJHKBGELE = Vector3.zero;
		if (DABCNBOGPBL.Length > JFDBEBMJNEE && LBKIEKEGODH.ODOJILNEDEL(DABCNBOGPBL[JFDBEBMJNEE], out HIBJHKBGELE))
		{
			return true;
		}
		return false;
	}

	public void MCJIKJFDIIN(string BLBAOLKJKLI)
	{
		string[] dABCNBOGPBL = BLBAOLKJKLI.Split(';');
		Vector3 HIBJHKBGELE = Vector3.zero;
		Vector3 HIBJHKBGELE2 = Vector3.zero;
		Vector3 HIBJHKBGELE3 = Vector3.zero;
		Vector3 HIBJHKBGELE4 = Vector3.zero;
		Vector3 HIBJHKBGELE5 = Vector3.zero;
		Vector3 HIBJHKBGELE6 = Vector3.zero;
		if ((1u & (HINPLMNJMJJ(dABCNBOGPBL, 0, out HIBJHKBGELE) ? 1u : 0u) & (PLNDFADCIDH(dABCNBOGPBL, 1, out HIBJHKBGELE2) ? 1u : 0u) & (HINPLMNJMJJ(dABCNBOGPBL, 2, out HIBJHKBGELE3) ? 1u : 0u) & (PLNDFADCIDH(dABCNBOGPBL, 3, out HIBJHKBGELE4) ? 1u : 0u) & (HINPLMNJMJJ(dABCNBOGPBL, 4, out HIBJHKBGELE5) ? 1u : 0u) & (PLNDFADCIDH(dABCNBOGPBL, 5, out HIBJHKBGELE6) ? 1u : 0u)) == 0)
		{
			ICGIBJMKKJL.JDBICMFCDPD("EsElevatorTrans Param 无法解析出部分参数, param:" + BLBAOLKJKLI);
		}
		LPNFECJHPAN = HIBJHKBGELE / 100f;
		DPGGJNAAJJO = HIBJHKBGELE2;
		PFNMMNOCEDL = HIBJHKBGELE3 / 100f;
		NMPNMHNLPGE = HIBJHKBGELE4;
		GPHDCFACILF = HIBJHKBGELE5 / 100f;
		OGAKLFKBAFA = HIBJHKBGELE6;
	}
}
