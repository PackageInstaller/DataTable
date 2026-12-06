using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class EFJHPPEOBGH
{
	private static readonly int BJKGNLCELJA = Animator.StringToHash("Switch");

	private const string LHFFEAOHOMA = "Ani_SakuraLotteryMainSupportItem_TicketFadeIn";

	private uint LNELHJPOFHG;

	private MGIJNOJKAHI NEEBPPIPBBP;

	private uint GBFDGLCHEBG;

	private Action<uint> LCFOKDFLPPJ;

	private AJKNCHEJGEA DAJCDMAMFBD;

	private bool EHFGLLKDDKI;

	private bool LGIMLACNINC;

	private Action OGIGBGPDDGK;

	private Action EBJAODJNIBE;

	private Animator CNCEBFFGFKM;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text GACKDDBADPB;

	private Text EGGFMCMCMOK;

	private Button FCNAEBHCFKJ;

	private RectTransform JBKLADBMFNM;

	private Text LNHCHHAPOEN;

	private Text AGDNJCJBHCC;

	private TextImgColorList NCPBONKPFAE;

	private TextImgColorList BIGEKJAFHBC;

	private Image PFJILKMKLEL;

	private Image LCOJJPDPIEE;

	private RectTransform FNLKGPIBJAD;

	private Animator KNLOEPNJDIK;

	private Animation KMMKCGKLGFO;

	private Button CNGKLLAMINE;

	public void FEGJNFHOALM(Action EKKHGACDHMG)
	{
		EBJAODJNIBE = EKKHGACDHMG;
	}

	private void CPBPLPALKHJ(bool NFPEGJCGIIF, bool MOIDHDJJFIN)
	{
		EHFGLLKDDKI = NFPEGJCGIIF;
		CNCEBFFGFKM?.SetBool(BJKGNLCELJA, !EHFGLLKDDKI);
		(NFPEGJCGIIF ? OGIGBGPDDGK : EBJAODJNIBE)();
		Singleton<MessageSystemEx>.Instance.SendMessage(42022u, NEEBPPIPBBP?.IHCHOJFOAAJ ?? 0, new bool[2] { EHFGLLKDDKI, MOIDHDJJFIN });
	}

	public void CPBPLPALKHJ(bool MOIDHDJJFIN = false)
	{
		CPBPLPALKHJ(NFPEGJCGIIF: true, MOIDHDJJFIN);
	}

	public RectTransform IGPGPFPFPKL()
	{
		return IIOABMACGMK as RectTransform;
	}

	[CompilerGenerated]
	private void LOFDEJLFKEI(GameObject BPHHALPPCME)
	{
		if (EHFGLLKDDKI)
		{
			MAEPBBCAGMK(MOIDHDJJFIN: true);
		}
		else
		{
			CPBPLPALKHJ(MOIDHDJJFIN: true);
		}
	}

	private void FOFPJFLLPOE(float LMPKNNDBFFF, Action<object> JJKNCOLEFOO)
	{
		NHPGIPCGJAJ();
		DAJCDMAMFBD = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(LMPKNNDBFFF, JJKNCOLEFOO);
	}

	public void OOBMAFNFHCM()
	{
		if (NEEBPPIPBBP != null)
		{
			LNHCHHAPOEN.text = (GBFDGLCHEBG + 1).ToString();
			int max = Mathf.Max(0, BIGEKJAFHBC.ImageColor.Count - 1);
			PFJILKMKLEL.color = BIGEKJAFHBC.ImageColor.get_Item(Mathf.Clamp((int)GBFDGLCHEBG, 0, max));
			int max2 = Mathf.Max(0, NCPBONKPFAE.ImageColor.Count - 1);
			LCOJJPDPIEE.color = NCPBONKPFAE.ImageColor.get_Item(Mathf.Clamp((int)GBFDGLCHEBG, 0, max2));
			EGGFMCMCMOK.text = NEEBPPIPBBP.FGJDDMCFHPA.EFBNCCHMFCE;
			GACKDDBADPB.text = (Singleton<IPEAKAMJFIH>.Instance.DOHBJNDAPME ? Singleton<IPEAKAMJFIH>.Instance.HCDGEMMFNOH(NEEBPPIPBBP.IHCHOJFOAAJ).ToString() : IPEAKAMJFIH.CHHIIJMLDOD());
			if (LGIMLACNINC)
			{
				long num = Singleton<IPEAKAMJFIH>.Instance.EBECFOKDHMP(NEEBPPIPBBP.IHCHOJFOAAJ);
				AGDNJCJBHCC.text = num.ToString();
				FNLKGPIBJAD.KJKHOEOBEPE(num > 0);
			}
			else
			{
				FNLKGPIBJAD.KJKHOEOBEPE(JLDANEKNAAH: false);
			}
		}
	}

	public void MAEPBBCAGMK(bool MOIDHDJJFIN = false)
	{
		CPBPLPALKHJ(NFPEGJCGIIF: false, MOIDHDJJFIN);
	}

	private void NHPGIPCGJAJ()
	{
		if (DAJCDMAMFBD != null)
		{
			DAJCDMAMFBD.OFCHJEBIIKP();
			DAJCDMAMFBD = null;
		}
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		GACKDDBADPB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TotalVoted");
		EGGFMCMCMOK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Content");
		FCNAEBHCFKJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Vote");
		JBKLADBMFNM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BtnVote");
		LNHCHHAPOEN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Index");
		AGDNJCJBHCC = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_MyVoted");
		NCPBONKPFAE = EBPOFLJGDIC.GMBACJEEACH<TextImgColorList>("mTextImgColorList_Img_LightL");
		BIGEKJAFHBC = EBPOFLJGDIC.GMBACJEEACH<TextImgColorList>("mTextImgColorList_Img_LightR");
		PFJILKMKLEL = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_LightR");
		LCOJJPDPIEE = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_LightL");
		FNLKGPIBJAD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_MyVote");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		KMMKCGKLGFO = EBPOFLJGDIC.GMBACJEEACH<Animation>("mAnimation_Trans_Ticket");
		CNGKLLAMINE = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnDetails");
	}

	[CompilerGenerated]
	private void EKAHNKMHIPF(GameObject BPHHALPPCME)
	{
		IPEAKAMJFIH.HOABBFBJDMA(NEEBPPIPBBP, LCFOKDFLPPJ);
	}

	public EFJHPPEOBGH(Transform IIHMKDNGOAA, uint BBADBPKMNDA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		LNELHJPOFHG = BBADBPKMNDA;
		ButtonEventTriggerListener.GMBACJEEACH(FCNAEBHCFKJ).onClick = (GameObject BPHHALPPCME) =>
		{
			IPEAKAMJFIH.HOABBFBJDMA(NEEBPPIPBBP, LCFOKDFLPPJ);
		};
		ButtonEventTriggerListener.GMBACJEEACH(CNGKLLAMINE).onClick = (GameObject BPHHALPPCME) =>
		{
			if (EHFGLLKDDKI)
			{
				MAEPBBCAGMK(MOIDHDJJFIN: true);
			}
			else
			{
				CPBPLPALKHJ(MOIDHDJJFIN: true);
			}
		};
		CNCEBFFGFKM = CNGKLLAMINE.GetComponent<Animator>();
		CNCEBFFGFKM.keepAnimatorControllerStateOnDisable = true;
	}

	public uint KFFFBLGILKI()
	{
		return NEEBPPIPBBP?.IHCHOJFOAAJ ?? 0;
	}

	public void BBIBCCAEIBA(Action EKKHGACDHMG)
	{
		OGIGBGPDDGK = EKKHGACDHMG;
	}

	public void CLABKPOANCK(Action JJKNCOLEFOO = null)
	{
		KMMKCGKLGFO.Play("Ani_SakuraLotteryMainSupportItem_TicketFadeIn");
	}

	public void PKBKGFGNFBL(uint JFDBEBMJNEE, MGIJNOJKAHI DMLAAAJAFLL, Action<uint> JJKNCOLEFOO, bool MNKDPLBGIAP)
	{
		GBFDGLCHEBG = JFDBEBMJNEE;
		NEEBPPIPBBP = DMLAAAJAFLL;
		LCFOKDFLPPJ = JJKNCOLEFOO;
		LGIMLACNINC = MNKDPLBGIAP;
		OOBMAFNFHCM();
		HNPDKPBBNJF.EJIOKCJNFOL(FCNAEBHCFKJ, MNKDPLBGIAP);
		HNPDKPBBNJF.EJIOKCJNFOL(CNGKLLAMINE, !MNKDPLBGIAP);
	}

	public void MHEEICBDOEE()
	{
		NHPGIPCGJAJ();
	}
}
