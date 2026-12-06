using System.Runtime.CompilerServices;
using GF.DarKov;
using UnityEngine;

public class GNINIAJECAG : BNLDIHEGMIB, OEKIFGPLMFM
{
	public Vector3 LLNFIDOBHCG;

	public Vector3 ADFJIOPPCGK;

	[CompilerGenerated]
	private float HAINBCIDGGD__BackingField;

	[CompilerGenerated]
	private float OOJHJGNPOPE__BackingField;

	private readonly DNKPGHODBLK BFALFNLKLDL = new DNKPGHODBLK();

	private bool DBDGNDKEFME;

	public bool PFLMDHJGFPK = true;

	public float JACBPAFOIKJ
	{
		[CompilerGenerated]
		get
		{
			return HAINBCIDGGD__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			HAINBCIDGGD__BackingField = value;
		}
	}

	public float EFBOPPNEMKD
	{
		[CompilerGenerated]
		get
		{
			return OOJHJGNPOPE__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			OOJHJGNPOPE__BackingField = value;
		}
	}

	public void NMEMPNFCFNJ(Vector3 KJHBGFCCFCE)
	{
		BFALFNLKLDL.IPGPDBMCGHN = KJHBGFCCFCE;
	}

	public void NFOIIMBNDPP(float OGGOMBMLIJF)
	{
		BFALFNLKLDL.LJKIKIIAGFJ = Mathf.Clamp(OGGOMBMLIJF, 1f, 360f);
	}

	public GNINIAJECAG(Vector3 PLBJLNMMDCI, Vector3 MKEMAJFGGCH, float BMGFAKDNLOB, float KIIDNOANPGL, float OGGOMBMLIJF, Vector3 KJHBGFCCFCE)
	{
		ADFJIOPPCGK = MKEMAJFGGCH;
		LLNFIDOBHCG = PLBJLNMMDCI + MKEMAJFGGCH;
		HMGJEACCDAE(BMGFAKDNLOB);
		JBKBDKPBDJG(KIIDNOANPGL);
		NFOIIMBNDPP(OGGOMBMLIJF);
		NMEMPNFCFNJ(KJHBGFCCFCE);
	}

	public void HMGJEACCDAE(float KKLLNAOJDIL)
	{
		JACBPAFOIKJ = Mathf.Max(0f, KKLLNAOJDIL);
		BFALFNLKLDL.FPDIAICBIPN = JACBPAFOIKJ;
	}

	public void JBKBDKPBDJG(float KKLLNAOJDIL)
	{
		EFBOPPNEMKD = Mathf.Max(0f, KKLLNAOJDIL);
		BFALFNLKLDL.OMHELDEEMOD = EFBOPPNEMKD;
		DBDGNDKEFME = false;
	}

	public void CCFBECEFILK(bool NMBFAHLNFFF)
	{
		PFLMDHJGFPK = NMBFAHLNFFF;
	}

	public void ENGLIKKKHOB(Vector3 PLBJLNMMDCI)
	{
		LLNFIDOBHCG = PLBJLNMMDCI + ADFJIOPPCGK;
		DBDGNDKEFME = false;
	}

	private bool JLDDIGHMAJN(Vector3 AFEANGCIHIP)
	{
		if (!DBDGNDKEFME)
		{
			DarKovGameRoot.NCKFCHONFCG(out var HLIPHBIPNJE);
			BFALFNLKLDL.GCFFHIJGGKN(HLIPHBIPNJE);
			DBDGNDKEFME = true;
		}
		return BFALFNLKLDL.GPINJKGCFKN(AFEANGCIHIP);
	}

	public bool IFFPPDILBLP(NOIBENINIII DKCCIKDMMLJ)
	{
		Vector3 aFEANGCIHIP = DKCCIKDMMLJ.COAJIAIFHLN.NNIKPDKALCI;
		if (!BFALFNLKLDL.KCLIJAAMAGB.Equals(LLNFIDOBHCG))
		{
			BFALFNLKLDL.KCLIJAAMAGB = LLNFIDOBHCG;
			DBDGNDKEFME = false;
		}
		if (!BFALFNLKLDL.NAFOIHAFGBC(aFEANGCIHIP))
		{
			return false;
		}
		if (!PFLMDHJGFPK || BFALFNLKLDL.MONBHLIAPKK(aFEANGCIHIP))
		{
			return true;
		}
		return !JLDDIGHMAJN(aFEANGCIHIP);
	}

	public void JHKEJLHEODG()
	{
		DBDGNDKEFME = false;
	}
}
