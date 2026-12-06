using CommonFrameWork;
using GF2.Message;
using UnityEngine;

public class IELHDHPMPMJ : MHENBDMLMAE
{
	public GEDOJPFMCMG CBIJMMCFJHF;

	public CombatTimeCountDownItem AHAGAHFJIEI;

	private JEMOHMDKCNI LHBEJACNLHF;

	private RectTransform EDCCLABFKIF;

	private RectTransform FGEEBCJFJGA;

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
			AHAGAHFJIEI.transform.position = NKAPEHMHMDB.WorldToScreenPoint(HIBJHKBGELE);
		}
	}

	private void HJOMJBKODMC()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(25u, EPJIPAOHLCD);
		Singleton<MessageSystemEx>.Instance.AddListener(611u, ANDBHPJELFJ);
	}

	private void ANDBHPJELFJ(DNJBEJGCEKM IHIJNGMLPPK)
	{
		if (IHIJNGMLPPK.PGLIFEADPLM is GEDOJPFMCMG gEDOJPFMCMG && CBIJMMCFJHF.GPNEDNDNELJ == gEDOJPFMCMG.GPNEDNDNELJ)
		{
			AHAGAHFJIEI.FCJDEAAHIDN();
		}
	}

	private void EPJIPAOHLCD(DNJBEJGCEKM IHIJNGMLPPK)
	{
		if (CBIJMMCFJHF != null && (StageSide)IHIJNGMLPPK.PGLIFEADPLM == Singleton<OGNDAJIEOHA>.Instance.PLPMIMIMGCB)
		{
			OOBMAFNFHCM();
		}
	}

	public virtual void DACBMJGCAPK()
	{
		ALFCODKNEDA();
		if (AHAGAHFJIEI != null)
		{
			Singleton<ADBOKEOJBJO>.Instance.IKMDDOILJOO((int)CBIJMMCFJHF.GPNEDNDNELJ);
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(AHAGAHFJIEI.gameObject);
			AHAGAHFJIEI = null;
		}
	}

	public void OOBMAFNFHCM()
	{
		if (CBIJMMCFJHF is BALGKLDJEIK { ECPHDCOPOIK: var iMBDBDFDNLH } bALGKLDJEIK)
		{
			_ = bALGKLDJEIK.MBACKPBDABK;
			AHAGAHFJIEI.JABFPDMNMGJ(iMBDBDFDNLH);
		}
	}

	public void Clear()
	{
		ALFCODKNEDA();
	}

	public void FPNPPHIPMGF(bool DIFGLDKONEM)
	{
		AHAGAHFJIEI.FPNPPHIPMGF(DIFGLDKONEM);
	}

	public IELHDHPMPMJ()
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

	public void LPGHBBNLIFA(GEDOJPFMCMG IOJPEFJHEJM, GameObject LLJMDMEOLKJ, CombatTimeCountDownItem KPNJGDEJHMJ)
	{
		CBIJMMCFJHF = IOJPEFJHEJM;
		AHAGAHFJIEI = KPNJGDEJHMJ;
		AHAGAHFJIEI.Reset();
		LHBEJACNLHF = IOJPEFJHEJM.AEMIODFJKKJ as JEMOHMDKCNI;
		if (AHAGAHFJIEI.transform.parent != null)
		{
			EDCCLABFKIF = AHAGAHFJIEI.transform.parent.GetComponent<RectTransform>();
		}
		FGEEBCJFJGA = AHAGAHFJIEI.transform.GetComponent<RectTransform>();
		AHAGAHFJIEI.MHCBHMHCEJC($"TIMECOUNTDOWN_{CBIJMMCFJHF.BOJNNPENBGF.HEAKDELLBPK}{CBIJMMCFJHF.GPNEDNDNELJ}");
		AHAGAHFJIEI.transform.localScale = Vector3.one;
		AHAGAHFJIEI.AJFGHIAABOI(CBIJMMCFJHF.HPMLIOLJFFH);
		HJOMJBKODMC();
		OOBMAFNFHCM();
	}

	public void PKCIKMMAODB(Camera NKAPEHMHMDB, bool PEFHFIHFKCH, Camera CHDILGJOOFN, Canvas HIGLIEHAPOC)
	{
		if (AHAGAHFJIEI == null)
		{
			return;
		}
		JEMOHMDKCNI lHBEJACNLHF = LHBEJACNLHF;
		if (lHBEJACNLHF != null)
		{
			if (NHKIJGDPKLJ == null)
			{
				NHKIJGDPKLJ = lHBEJACNLHF.MPJKALMKEDE(PIMILFHPNJI.RoleHeadTagNode);
			}
			if (NHKIJGDPKLJ != null && NHKIJGDPKLJ.MLLNNPOCEDM != null)
			{
				if (PEFHFIHFKCH || (NHKIJGDPKLJ.OPADFCOKLIM - JECMCMLEGAO).magnitude > 0.01f)
				{
					IKFEKJOELCN(NHKIJGDPKLJ.OPADFCOKLIM, NKAPEHMHMDB, CHDILGJOOFN, HIGLIEHAPOC);
					JECMCMLEGAO = NHKIJGDPKLJ.OPADFCOKLIM;
				}
				AHAGAHFJIEI.FANJFGBMDJN(NKAPEHMHMDB, MPLEMOLEAPP);
			}
			else
			{
				AHAGAHFJIEI.FPNPPHIPMGF(JLDANEKNAAH: false);
			}
		}
		else
		{
			AHAGAHFJIEI.FPNPPHIPMGF(JLDANEKNAAH: false);
		}
	}

	private void ALFCODKNEDA()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(25u, EPJIPAOHLCD);
		Singleton<MessageSystemEx>.Instance.RemoveListener(611u, ANDBHPJELFJ);
	}
}
