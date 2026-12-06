using System.Runtime.CompilerServices;
using UnityEngine;

public class KBKAGNHHHOB : EKECIPHMAMD, BNLDIHEGMIB, OEKIFGPLMFM
{
	public Vector3 LLNFIDOBHCG;

	public Vector3 ADFJIOPPCGK;

	public Vector3 KBMNHHOBIIA;

	[CompilerGenerated]
	private Quaternion NHEFINONNJB__BackingField = Quaternion.identity;

	public Quaternion MBBACMGANGM
	{
		[CompilerGenerated]
		get
		{
			return NHEFINONNJB__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			NHEFINONNJB__BackingField = value;
		}
	}

	public void IJBDMFAILJC(Vector3 PLBJLNMMDCI, Quaternion LLKOLAIIBDB)
	{
		MBBACMGANGM = Quaternion.Euler(0f, LLKOLAIIBDB.eulerAngles.y, 0f);
		ENGLIKKKHOB(PLBJLNMMDCI);
	}

	public void ENGLIKKKHOB(Vector3 PLBJLNMMDCI)
	{
		LLNFIDOBHCG = PLBJLNMMDCI + MBBACMGANGM * ADFJIOPPCGK;
	}

	public bool IFJABGMAMOB(Vector3 PLBJLNMMDCI)
	{
		Vector3 vector = Quaternion.Inverse(MBBACMGANGM) * (PLBJLNMMDCI - LLNFIDOBHCG);
		Vector3 vector2 = KBMNHHOBIIA * 0.5f;
		if (Mathf.Abs(vector.x) <= Mathf.Abs(vector2.x) && Mathf.Abs(vector.y) <= Mathf.Abs(vector2.y))
		{
			return Mathf.Abs(vector.z) <= Mathf.Abs(vector2.z);
		}
		return false;
	}

	public KBKAGNHHHOB(Vector3 PLBJLNMMDCI, Vector3 MKEMAJFGGCH, Vector3 MICLJJNHJEA)
	{
		ADFJIOPPCGK = MKEMAJFGGCH;
		KBMNHHOBIIA = MICLJJNHJEA;
		IJBDMFAILJC(PLBJLNMMDCI, Quaternion.identity);
	}

	public bool IFFPPDILBLP(NOIBENINIII DKCCIKDMMLJ)
	{
		return IFJABGMAMOB(DKCCIKDMMLJ.DIMLPEDMIBI.FMFKPIGFEJD.position);
	}
}
