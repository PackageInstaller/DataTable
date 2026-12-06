using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class EBKFKAJNIIE
{
	private static readonly string HFEHGDMKLBL = "Switch";

	private static readonly int CMKMKKMOPEC = 0;

	private static readonly int EMPBAGCKNEH = 1;

	private static readonly int MINMIPPLIGD = 6046;

	private static readonly int AIBHGLFAFAF = 6047;

	private Animator CLOKIGELEMC;

	private Text GCFPNGFMHAG;

	private Transform AEHBELHNMIN;

	private Image BFHLFPFAPID;

	private Image CGDIEMJEKPN;

	private Text PIJLPMDJMGB;

	private Transform JAKKLGIHGEO;

	private Image JKNOEKIKJCN;

	private Image GKFGNKNHLBM;

	private GHJINGEHKHC JMCIPLKBBGP;

	private void ICHEHEGOMDL(Transform IIHMKDNGOAA, Image NLJNODMLJEK, Image LPJKAOALMPI, DJNKOKAJJMF OFGKMCAMJFI, long MDGKPNMCALN)
	{
		bool flag = !OFGKMCAMJFI.PHOIOIIFILL && MDGKPNMCALN != 0;
		IIHMKDNGOAA.gameObject.SetActive(flag);
		if (flag)
		{
			GEDOJPFMCMG gEDOJPFMCMG = Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.FCEHIPINJJN(MDGKPNMCALN);
			if (gEDOJPFMCMG == null)
			{
				IIHMKDNGOAA.gameObject.SetActive(value: false);
				return;
			}
			string gFHNAHCPKBN = gEDOJPFMCMG.BOJNNPENBGF.NMNNDHHFFIC;
			string cLPIBAHMDDP = gEDOJPFMCMG.BOJNNPENBGF.BFBADFOJAOI;
			NLJNODMLJEK.sprite = APCFNMEIDEM.MGDHICNJGFG(gFHNAHCPKBN, cLPIBAHMDDP);
			string text = Nameplate.AKKLJJFFNLF(gEDOJPFMCMG.HPMLIOLJFFH);
			ColorUtility.TryParseHtmlString("#" + text, out var color);
			LPJKAOALMPI.color = color;
		}
	}

	public EBKFKAJNIIE(GHJINGEHKHC DOOKDDOEPED, Transform OFMMBJAKPIN)
	{
		JMCIPLKBBGP = DOOKDDOEPED;
		LuaBindingNew component = OFMMBJAKPIN.GetComponent<LuaBindingNew>();
		CLOKIGELEMC = component.GMBACJEEACH<Animator>("m_AnimatorSwitcher");
		GCFPNGFMHAG = component.GMBACJEEACH<Text>("m_TextStep1");
		AEHBELHNMIN = component.GMBACJEEACH<Transform>("m_TransStep1HeadRoot");
		BFHLFPFAPID = component.GMBACJEEACH<Image>("m_ImgStep1Head");
		PIJLPMDJMGB = component.GMBACJEEACH<Text>("m_TextStep2");
		CGDIEMJEKPN = component.GMBACJEEACH<Image>("m_ImgStep1Round");
		PIJLPMDJMGB = component.GMBACJEEACH<Text>("m_TextStep2");
		JAKKLGIHGEO = component.GMBACJEEACH<Transform>("m_TransStep2HeadRoot");
		JKNOEKIKJCN = component.GMBACJEEACH<Image>("m_ImgStep2Head");
		GKFGNKNHLBM = component.GMBACJEEACH<Image>("m_ImgStep2Round");
		AEHBELHNMIN.gameObject.SetActive(value: false);
		JAKKLGIHGEO.gameObject.SetActive(value: false);
	}

	private void MCNNCANDNIB(Text EFAOABPGIJN, DJNKOKAJJMF OFGKMCAMJFI)
	{
		int iPHIGCPAMGO = (OFGKMCAMJFI.PHOIOIIFILL ? AIBHGLFAFAF : MINMIPPLIGD);
		EFAOABPGIJN.text = HOMJKCMHFCE.OEFJKLGKDEC(iPHIGCPAMGO);
	}

	public void OOBMAFNFHCM(DCLHKGBAGPK MKEOJELDMHD)
	{
		if (MKEOJELDMHD != null)
		{
			int value = ((MKEOJELDMHD.PGLLCMFIALA == 0) ? CMKMKKMOPEC : EMPBAGCKNEH);
			CLOKIGELEMC.SetInteger(HFEHGDMKLBL, value);
			DJNKOKAJJMF lIHPPLDIEKE = MKEOJELDMHD.LIHPPLDIEKE;
			DJNKOKAJJMF bJGELCAKBLD = MKEOJELDMHD.BJGELCAKBLD;
			MCNNCANDNIB(GCFPNGFMHAG, lIHPPLDIEKE);
			MCNNCANDNIB(PIJLPMDJMGB, bJGELCAKBLD);
			ICHEHEGOMDL(AEHBELHNMIN, BFHLFPFAPID, CGDIEMJEKPN, lIHPPLDIEKE, MKEOJELDMHD.PGLLCMFIALA);
			long kDBBMNHAMFE = MKEOJELDMHD.KDBBMNHAMFE;
			ICHEHEGOMDL(JAKKLGIHGEO, JKNOEKIKJCN, GKFGNKNHLBM, bJGELCAKBLD, kDBBMNHAMFE);
		}
	}
}
