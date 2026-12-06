using CommonFrameWork;
using GF2.Message;
using UnityEngine;
using UnityEngine.UI;

public class FHNNBCNJOHJ
{
	public enum ODAKKCEHMCO
	{
		skill,
		buff
	}

	private Transform NBDCJEFOPML;

	public GameObject HKHNLOMKDMN;

	public ODAKKCEHMCO KPHMIKPDGJC;

	private FPJOLKOMCBK HHHHMNOKGBJ;

	private HOOKCBGHHLC JNFHKNADJIA;

	private Image OCCJPOKFCEG;

	private Button CMABLGIBKDK;

	private void PMPDICPLJJK(DNJBEJGCEKM IHIJNGMLPPK)
	{
		if (IHIJNGMLPPK.NGKDJOAJPGD is FHNNBCNJOHJ fHNNBCNJOHJ && fHNNBCNJOHJ != this && CMABLGIBKDK != null)
		{
			CMABLGIBKDK.interactable = true;
		}
	}

	public void PKBKGFGNFBL(HOOKCBGHHLC DMLAAAJAFLL, uint NCKEHOOIOGM, uint HPFLMKLHDDH, float NOBPOLLDIMP)
	{
		KPHMIKPDGJC = ODAKKCEHMCO.skill;
		JNFHKNADJIA = DMLAAAJAFLL;
		OCCJPOKFCEG.sprite = APCFNMEIDEM.FJJMIHIFIEA(DMLAAAJAFLL.HJANMMINPGN);
		OCCJPOKFCEG.gameObject.SetActive(value: true);
	}

	public void GGMBBFPLMHH(Transform CIKOMNEDFOD)
	{
		NBDCJEFOPML.SetParent(CIKOMNEDFOD, worldPositionStays: false);
		NBDCJEFOPML.gameObject.SetActive(value: true);
	}

	public void NIJCKENBIHJ(Transform HIEMEMMPBIM)
	{
		NBDCJEFOPML.SetParent(HIEMEMMPBIM, worldPositionStays: false);
		NBDCJEFOPML.gameObject.SetActive(value: false);
	}

	public void GCOIBHGFMOC()
	{
		Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(HKHNLOMKDMN);
		Singleton<MessageSystemEx>.Instance.RemoveListener(101076u, PMPDICPLJJK);
		NBDCJEFOPML = null;
		HHHHMNOKGBJ = null;
		JNFHKNADJIA = null;
	}

	public void LPGHBBNLIFA(Transform CIKOMNEDFOD)
	{
		HKHNLOMKDMN = Singleton<JIHMNDGPNMF>.Instance.EDLCGCOJHEO("UICommonFramework/ComBtnSkillItemV2.prefab");
		HKHNLOMKDMN.transform.SetParent(CIKOMNEDFOD, worldPositionStays: false);
		NBDCJEFOPML = HKHNLOMKDMN.transform;
		CMABLGIBKDK = NBDCJEFOPML.GetComponent<Button>();
		OCCJPOKFCEG = BJELBPNBMGF.HFDJAMHIMAA<Image>(HKHNLOMKDMN.transform, "GrpNor/Img_Icon");
		CMABLGIBKDK.onClick.AddListener(EOMCDHBNGEH);
		Singleton<MessageSystemEx>.Instance.AddListener(101076u, PMPDICPLJJK);
	}

	public void PKBKGFGNFBL(HOOKCBGHHLC DMLAAAJAFLL)
	{
		string[] array = DMLAAAJAFLL.BODFFHBGOKO.Split(FOLNGIKNDAM.DLOCGCPIOLD);
		uint nCKEHOOIOGM = 0u;
		uint hPFLMKLHDDH = 0u;
		float nOBPOLLDIMP = 0f;
		if (array.Length == 3)
		{
			hPFLMKLHDDH = uint.Parse(array[0]);
			nCKEHOOIOGM = uint.Parse(array[2]);
		}
		PKBKGFGNFBL(DMLAAAJAFLL, nCKEHOOIOGM, hPFLMKLHDDH, nOBPOLLDIMP);
	}

	public FHNNBCNJOHJ()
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

	public void EOMCDHBNGEH()
	{
		if (KPHMIKPDGJC == ODAKKCEHMCO.buff && HHHHMNOKGBJ != null)
		{
			AMOLJFDNBBA aMOLJFDNBBA = HHHHMNOKGBJ.KGHCBLOMOJM;
			Singleton<MessageSystemEx>.Instance.SendMessage(101076u, new string[4]
			{
				aMOLJFDNBBA.LOFOELMBDBM.EFBNCCHMFCE,
				JPKBLHJDOAI.MEKONCAOKFG(aMOLJFDNBBA.JNKJGPLPKNN),
				(HHHHMNOKGBJ.ECPHDCOPOIK == -1) ? "--" : (HHHHMNOKGBJ.ECPHDCOPOIK + HOMJKCMHFCE.OEFJKLGKDEC(80015)),
				HHHHMNOKGBJ.NGPABPFGPOL + HOMJKCMHFCE.OEFJKLGKDEC(80017)
			}, this);
		}
		else if (KPHMIKPDGJC == ODAKKCEHMCO.skill && JNFHKNADJIA != null)
		{
			HOOKCBGHHLC jNFHKNADJIA = JNFHKNADJIA;
			Singleton<MessageSystemEx>.Instance.SendMessage(1084u, null, new string[2]
			{
				jNFHKNADJIA.LOFOELMBDBM.EFBNCCHMFCE,
				JPKBLHJDOAI.MEKONCAOKFG(jNFHKNADJIA.JNKJGPLPKNN)
			});
			Singleton<MessageSystemEx>.Instance.SendMessage(101076u, new string[4]
			{
				jNFHKNADJIA.LOFOELMBDBM.EFBNCCHMFCE,
				JPKBLHJDOAI.MEKONCAOKFG(jNFHKNADJIA.JNKJGPLPKNN),
				(jNFHKNADJIA.FNCNCBJOBGL == 0 || jNFHKNADJIA.FNCNCBJOBGL == -1) ? "--" : (jNFHKNADJIA.FNCNCBJOBGL + HOMJKCMHFCE.OEFJKLGKDEC(80015)),
				(jNFHKNADJIA.IGBJAGHOKMM == 0) ? "--" : (jNFHKNADJIA.IGBJAGHOKMM + "m")
			}, this);
		}
		CMABLGIBKDK.interactable = false;
	}
}
