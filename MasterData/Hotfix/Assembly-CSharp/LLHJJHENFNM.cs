using CommonFrameWork;
using GF2.Message;
using UnityEngine;

public class LLHJJHENFNM : MHENBDMLMAE
{
	public GEDOJPFMCMG CBIJMMCFJHF;

	public IncubationNameplate OMKDBIGDLGN;

	private JEMOHMDKCNI LHBEJACNLHF;

	private RectTransform EDCCLABFKIF;

	private RectTransform FGEEBCJFJGA;

	private GameObject FPCBGNHIOKI;

	private bool APILLHCGNJF;

	private bool MPLEMOLEAPP;

	private PNKNHPBGGFG NHKIJGDPKLJ;

	private Vector3 JECMCMLEGAO;

	public GEDOJPFMCMG MEPGNAHLAMK => CBIJMMCFJHF;

	protected void IKFEKJOELCN(Vector3 HIBJHKBGELE, Camera NKAPEHMHMDB, Camera CHDILGJOOFN, Canvas HIGLIEHAPOC)
	{
		if (FGEEBCJFJGA != null && CHDILGJOOFN != null && EDCCLABFKIF != null)
		{
			if (HIGLIEHAPOC != null)
			{
				HNPDKPBBNJF.FEKOJFEJNMA(CHDILGJOOFN, HIBJHKBGELE, HIGLIEHAPOC.transform as RectTransform, FGEEBCJFJGA, NKAPEHMHMDB);
			}
		}
		else if (NKAPEHMHMDB != null)
		{
			OMKDBIGDLGN.transform.position = NKAPEHMHMDB.WorldToScreenPoint(HIBJHKBGELE);
		}
	}

	private void EPJIPAOHLCD(DNJBEJGCEKM IHIJNGMLPPK)
	{
		if (CBIJMMCFJHF != null && (StageSide)IHIJNGMLPPK.PGLIFEADPLM == Singleton<OGNDAJIEOHA>.Instance.PLPMIMIMGCB)
		{
			OOBMAFNFHCM();
		}
	}

	private void ANDBHPJELFJ(DNJBEJGCEKM IHIJNGMLPPK)
	{
		if (IHIJNGMLPPK.PGLIFEADPLM is GEDOJPFMCMG gEDOJPFMCMG && CBIJMMCFJHF.GPNEDNDNELJ == gEDOJPFMCMG.GPNEDNDNELJ)
		{
			OMKDBIGDLGN.FCJDEAAHIDN();
		}
	}

	private void ALFCODKNEDA()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(25u, EPJIPAOHLCD);
		Singleton<MessageSystemEx>.Instance.RemoveListener(611u, ANDBHPJELFJ);
	}

	public void FPNPPHIPMGF(bool DIFGLDKONEM, bool GJNONNLBMBE = false)
	{
		OMKDBIGDLGN.FPNPPHIPMGF(DIFGLDKONEM, GJNONNLBMBE);
	}

	public void PKCIKMMAODB(Camera NKAPEHMHMDB, bool PEFHFIHFKCH, Camera CHDILGJOOFN, Canvas HIGLIEHAPOC)
	{
		if (OMKDBIGDLGN == null)
		{
			return;
		}
		JEMOHMDKCNI lHBEJACNLHF = LHBEJACNLHF;
		if (lHBEJACNLHF != null)
		{
			APILLHCGNJF = lHBEJACNLHF.GENHMNKEKID;
			if (NHKIJGDPKLJ == null)
			{
				if (CBIJMMCFJHF is BALGKLDJEIK bALGKLDJEIK && bALGKLDJEIK.GJOEDMDBMHL())
				{
					NHKIJGDPKLJ = lHBEJACNLHF.MPJKALMKEDE(PIMILFHPNJI.RoleHeadTagNode);
				}
				else
				{
					NHKIJGDPKLJ = lHBEJACNLHF.MPJKALMKEDE(PIMILFHPNJI.NameplateNode);
				}
			}
			if (NHKIJGDPKLJ != null && NHKIJGDPKLJ.MLLNNPOCEDM != null)
			{
				OMKDBIGDLGN.CGANCIBEJML(APILLHCGNJF);
				if (PEFHFIHFKCH || (NHKIJGDPKLJ.OPADFCOKLIM - JECMCMLEGAO).magnitude > 0.01f)
				{
					IKFEKJOELCN(NHKIJGDPKLJ.OPADFCOKLIM, NKAPEHMHMDB, CHDILGJOOFN, HIGLIEHAPOC);
					JECMCMLEGAO = NHKIJGDPKLJ.OPADFCOKLIM;
				}
				OMKDBIGDLGN.FANJFGBMDJN(NKAPEHMHMDB, MPLEMOLEAPP);
			}
			else
			{
				OMKDBIGDLGN.FPNPPHIPMGF(JLDANEKNAAH: false);
			}
		}
		else
		{
			OMKDBIGDLGN.FPNPPHIPMGF(JLDANEKNAAH: false);
		}
	}

	private void HJOMJBKODMC()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(25u, EPJIPAOHLCD);
		Singleton<MessageSystemEx>.Instance.AddListener(611u, ANDBHPJELFJ);
	}

	public virtual void DACBMJGCAPK()
	{
		ALFCODKNEDA();
		if (OMKDBIGDLGN != null)
		{
			Singleton<ADBOKEOJBJO>.Instance.IKMDDOILJOO((int)CBIJMMCFJHF.GPNEDNDNELJ);
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(OMKDBIGDLGN.gameObject);
			OMKDBIGDLGN = null;
		}
	}

	public void OOBMAFNFHCM()
	{
		if (CBIJMMCFJHF != null)
		{
			int num = Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.AACGCENCIHM(CBIJMMCFJHF.MBKFGKEGDKO);
			int num2 = Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.KBBHKLEOEHJ(CBIJMMCFJHF.MBKFGKEGDKO);
			OMKDBIGDLGN.JABFPDMNMGJ(num);
			OMKDBIGDLGN.JIECJAGAGBC(1f - (float)num * 1f / (float)num2);
		}
	}

	public LLHJJHENFNM()
	{
		//IL_0003: Invalid comparison between Unknown and I
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public void LPGHBBNLIFA(GEDOJPFMCMG IOJPEFJHEJM, GameObject LLJMDMEOLKJ, IncubationNameplate KPNJGDEJHMJ)
	{
		CBIJMMCFJHF = IOJPEFJHEJM;
		OMKDBIGDLGN = KPNJGDEJHMJ;
		OMKDBIGDLGN.Reset();
		LHBEJACNLHF = IOJPEFJHEJM.AEMIODFJKKJ as JEMOHMDKCNI;
		FPCBGNHIOKI = LLJMDMEOLKJ;
		if (OMKDBIGDLGN.transform.parent != null)
		{
			EDCCLABFKIF = OMKDBIGDLGN.transform.parent.GetComponent<RectTransform>();
		}
		FGEEBCJFJGA = OMKDBIGDLGN.transform.GetComponent<RectTransform>();
		OMKDBIGDLGN.MHCBHMHCEJC($"INCUBATOR_{CBIJMMCFJHF.BOJNNPENBGF.HEAKDELLBPK}{CBIJMMCFJHF.GPNEDNDNELJ}");
		OMKDBIGDLGN.transform.localScale = new Vector3(0.014f, 0.014f, 0.014f);
		HJOMJBKODMC();
		OOBMAFNFHCM();
	}

	public void Clear()
	{
		ALFCODKNEDA();
	}
}
