using System.Runtime.CompilerServices;
using GF2.FixedMath;
using UnityEngine;

public class IELNCFDLIPB
{
	private BDMBBEEBBJP LHNLBNABPBD;

	public bool JLDANEKNAAH;

	public fix64 KDABNCFBFKB;

	public float GKJKFMLEGMH;

	public fix64 AAGDNCONIEA;

	public fix64 JFNAFPBAOLB = fix64.MEKONCAOKFG(0);

	public fix64 PKEHIHCPBHI = fix64.MEKONCAOKFG(0.025);

	public float IKHLPGEJBEB;

	public float OFFAFLMJNDK;

	public const float LMGCJFHLABB = 1f;

	public fix64 HEBEDGMDAPJ;

	public fix64 HEHFGPFHINA;

	public bool NPCJIGKJMBE;

	public bool PEOKHBMLPKL;

	public bool EGCBBOLGNBG;

	public int IBKKFCFNPCI;

	[CompilerGenerated]
	private Quaternion CPKEJBLKBIK__BackingField = Quaternion.identity;

	public bool BOFCHPIPANP;

	public ViewConeController.LAMHGCIHFPG JGAFDEMKGGB;

	public Quaternion HMHECKBKDDD
	{
		[CompilerGenerated]
		get
		{
			return CPKEJBLKBIK__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			CPKEJBLKBIK__BackingField = value;
		}
	}

	public Transform FFOAIJPLJMH => LHNLBNABPBD.DIMLPEDMIBI.FMFKPIGFEJD;

	public void GNJOEHEMFAF(Quaternion GOKLEPHMCJB)
	{
		HMHECKBKDDD = GOKLEPHMCJB;
		BOFCHPIPANP = true;
	}

	public bool PHFHKGMPJGP()
	{
		if (!JLDANEKNAAH)
		{
			return false;
		}
		if (LHNLBNABPBD.BDPGJLFBBAE)
		{
			return false;
		}
		if (LHNLBNABPBD.NCFAPAOJKLP)
		{
			return false;
		}
		if (LHNLBNABPBD.ILBCCJGNAGL)
		{
			return false;
		}
		if (!LHNLBNABPBD.IFHJNNPIJAD)
		{
			return false;
		}
		if (LHNLBNABPBD.BMCIMKEPKIP)
		{
			return false;
		}
		ICKNDEEKFDO iCKNDEEKFDO = LHNLBNABPBD.DOFMJJNEHJK;
		if (iCKNDEEKFDO == ICKNDEEKFDO.Destroy)
		{
			return false;
		}
		return true;
	}

	public IELNCFDLIPB(BDMBBEEBBJP LHNLBNABPBD)
	{
		this.LHNLBNABPBD = LHNLBNABPBD;
	}
}
