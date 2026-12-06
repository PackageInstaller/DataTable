using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class PPIGNJCPALB
{
	private uint JMBFEJDHFBB;

	private uint LNELHJPOFHG;

	private DICHBKPMNOC PGEOIGDJHAK;

	private AOPONOIBMIH ALJBAGMABDF;

	private long DCAPNIDPBNK;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text ALECGJNLLNK;

	private GFButton NDMCEPBCGPF;

	private Image GBPKIOJKBPO;

	private RectTransform DLKGNKNFGEA;

	private RectTransform GNKBEFFADIE;

	private RectTransform HDNOCBKKKCH;

	private RectTransform ANBCDEOHFIK;

	private RectTransform CMECIBFHJGE;

	private RectTransform GMABLBJKBHF;

	public void PKBKGFGNFBL(uint BHILINOJCNC, uint JDOAEINPJFL, DICHBKPMNOC FOBIDJGLADL, AOPONOIBMIH KNMOBJELPNF, int JFDBEBMJNEE)
	{
		JMBFEJDHFBB = BHILINOJCNC;
		LNELHJPOFHG = JDOAEINPJFL;
		PGEOIGDJHAK = FOBIDJGLADL;
		ALJBAGMABDF = KNMOBJELPNF;
		DCAPNIDPBNK = ANHGHCNDEMC.IMEHFOJFKKB.INGKKACELNO;
		ALECGJNLLNK.text = (JFDBEBMJNEE + 1).ToString("D2");
		GBPKIOJKBPO.sprite = APCFNMEIDEM.DJPIJMGCPPB("ActivityMiniGame/CardFlip", ALJBAGMABDF.NHNNHGGCOIP);
		DLKGNKNFGEA.gameObject.SetActive(value: false);
		if (ANHGHCNDEMC.IMEHFOJFKKB.DGBDMECCNMH(ALJBAGMABDF.GICFPAGICGE) && DCAPNIDPBNK + 3600 * ALJBAGMABDF.EAFGFACGJOP - DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() <= 0)
		{
			DLKGNKNFGEA.gameObject.SetActive(value: false);
			if (!CLKMKLPEFKP())
			{
				HDNOCBKKKCH.gameObject.SetActive(value: true);
			}
			else
			{
				HDNOCBKKKCH.gameObject.SetActive(value: false);
			}
		}
		else
		{
			DLKGNKNFGEA.gameObject.SetActive(value: true);
			HDNOCBKKKCH.gameObject.SetActive(value: false);
		}
		uint num = ANHGHCNDEMC.IMEHFOJFKKB.MMPEBAHFKCC(ALJBAGMABDF.GICFPAGICGE);
		ANBCDEOHFIK.gameObject.SetActive(num >= 1);
		CMECIBFHJGE.gameObject.SetActive(num == 3 || num == 5 || num == 6 || num == 7);
		GMABLBJKBHF.gameObject.SetActive(num == 7);
		GNKBEFFADIE.gameObject.SetActive(num == 7);
		ButtonEventTriggerListener.GMBACJEEACH(NDMCEPBCGPF.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
		{
			CFHIPHDPNFF();
		};
	}

	private void CFHIPHDPNFF()
	{
		if (ANHGHCNDEMC.IMEHFOJFKKB.DGBDMECCNMH(ALJBAGMABDF.GICFPAGICGE))
		{
			long num = DCAPNIDPBNK + 3600 * ALJBAGMABDF.EAFGFACGJOP - DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
			if (num > 0)
			{
				PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(277003, EBMCDBOKCLI(num)));
				return;
			}
			MKKOAEJGJNM();
			Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main/Activity/FlipCard");
			CMIFOAOPMFC lCHDHKPOFMB = new CMIFOAOPMFC(JMBFEJDHFBB, LNELHJPOFHG, PGEOIGDJHAK, ALJBAGMABDF);
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UICardFlipMainPanel, lCHDHKPOFMB);
		}
		else
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(277002));
		}
	}

	public PPIGNJCPALB(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void MHEEICBDOEE()
	{
	}

	private bool CLKMKLPEFKP()
	{
		if (ANHGHCNDEMC.IPHFIIPCJCF == ANHGHCNDEMC.OPHKJCCLEPD.OperationActivity)
		{
			return Singleton<AGGGDPHMFMI>.Instance.KDKLBKHGLCN(JMBFEJDHFBB, ALJBAGMABDF.GICFPAGICGE);
		}
		return PGCDLFJOLEL.OOCOIBFDPPE("CardFlipEnterItemRedPoint" + ALJBAGMABDF.GICFPAGICGE) != 0;
	}

	private void MKKOAEJGJNM()
	{
		if (ANHGHCNDEMC.IPHFIIPCJCF == ANHGHCNDEMC.OPHKJCCLEPD.OperationActivity)
		{
			Singleton<AGGGDPHMFMI>.Instance.OFIDHBJGEJO(JMBFEJDHFBB, ALJBAGMABDF.GICFPAGICGE);
		}
		else
		{
			PGCDLFJOLEL.JLMFMPLFJFL("CardFlipEnterItemRedPoint" + ALJBAGMABDF.GICFPAGICGE, 1);
		}
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	[CompilerGenerated]
	private void NCHGKOHGDBP(GameObject PJIBLJBPEAO)
	{
		CFHIPHDPNFF();
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		NDMCEPBCGPF = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_CardFlipEnterItem");
		GBPKIOJKBPO = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Bg");
		DLKGNKNFGEA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Lock");
		GNKBEFFADIE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Finish");
		HDNOCBKKKCH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RedPoint");
		ANBCDEOHFIK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Score1");
		CMECIBFHJGE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Score2");
		GMABLBJKBHF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Score3");
	}

	private string EBMCDBOKCLI(long LMPKNNDBFFF)
	{
		_ = 1;
		/*Error near IL_0001: Unknown opcode: 0xC4*/;
	}
}
