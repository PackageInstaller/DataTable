using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;

public class CAHGGMPHJHB
{
	public readonly uint IFAGJBMDIEC;

	private DIAEJNMOHEA AILOOCAMGLO;

	private NCNLJOAEJGK[] HLMEPDMJHFM;

	[CompilerGenerated]
	private bool IPCJKGODDCG__BackingField;

	public DIAEJNMOHEA PFFJBHFBAFP => AILOOCAMGLO;

	public bool JNCPFGDIKGD
	{
		[CompilerGenerated]
		get
		{
			return IPCJKGODDCG__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			IPCJKGODDCG__BackingField = value;
		}
	}

	public CAHGGMPHJHB(uint PCBGAALPLEI, NCNLJOAEJGK[] FNMKOGOHBDM)
	{
		HLMEPDMJHFM = FNMKOGOHBDM;
		IFAGJBMDIEC = PCBGAALPLEI;
	}

	public void HMLIGKNDCMO(bool IJGFEIPLPLK)
	{
		JNCPFGDIKGD = IJGFEIPLPLK;
	}

	public void BGEOHDGJPOC()
	{
		AJLFJIMBBJM.MDOBNMNGPPI(AILOOCAMGLO);
		AILOOCAMGLO = null;
	}

	public void PAGFAABHEIO()
	{
		MAPIAJEHEMF(IJGFEIPLPLK: false);
	}

	public void NKJJPJCHPKL()
	{
		MAPIAJEHEMF(JNCPFGDIKGD);
	}

	public void MAPIAJEHEMF(bool IJGFEIPLPLK)
	{
		JNCPFGDIKGD = IJGFEIPLPLK;
		if (PFFJBHFBAFP != null)
		{
			PFFJBHFBAFP.FPNPPHIPMGF(IJGFEIPLPLK);
		}
	}

	public void BPGILHBPKAD()
	{
		NCNLJOAEJGK nCNLJOAEJGK = Singleton<AHNCODGNMBN>.Instance.IDIHLFKFLDF(HLMEPDMJHFM);
		Vector2 vector = Singleton<AHNCODGNMBN>.Instance.AMHFCFFDEGJ(HLMEPDMJHFM);
		float y = 0.1f;
		if (HLMEPDMJHFM.Length != 0)
		{
			NCNLJOAEJGK nCNLJOAEJGK2 = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.JINMJKMEGOE.EFNOKNLJFLE(HLMEPDMJHFM[0].GPNEDNDNELJ);
			y = ((HLMEPDMJHFM.Length != 0) ? nCNLJOAEJGK2.KLCPEBDGJAM.AEGDKGKFIEC() : 0.1f);
		}
		AILOOCAMGLO = AJLFJIMBBJM.IIBPCFJKPHL("Place_GuideArea", (int)vector.x + 1, (int)vector.y + 1);
		AILOOCAMGLO.OPADFCOKLIM = new Vector3(nCNLJOAEJGK.DNDDFBCEICN.x, y, nCNLJOAEJGK.DNDDFBCEICN.z);
	}
}
