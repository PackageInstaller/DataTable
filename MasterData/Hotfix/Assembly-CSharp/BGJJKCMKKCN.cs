using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class BGJJKCMKKCN
{
	private const string LHFFEAOHOMA = "Ani_SakuraLotteryMainSupportItem_TicketFadeIn";

	private MGIJNOJKAHI NEEBPPIPBBP;

	private Action<uint> LCFOKDFLPPJ;

	private uint GBFDGLCHEBG;

	private AJKNCHEJGEA DAJCDMAMFBD;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text KCDGKDEJKGL;

	private Text EGGFMCMCMOK;

	private Text MJMIPKLNPOA;

	private Text PMJIDAHKJPI;

	private Button NIBLGLHHJDN;

	private Animation KMMKCGKLGFO;

	private RectTransform EDMPDLJJPLE;

	public void CLABKPOANCK(Action JJKNCOLEFOO = null)
	{
		KMMKCGKLGFO.Play("Ani_SakuraLotteryMainSupportItem_TicketFadeIn");
	}

	public RectTransform IGPGPFPFPKL()
	{
		return IIOABMACGMK as RectTransform;
	}

	public BGJJKCMKKCN(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		ButtonEventTriggerListener.GMBACJEEACH(NIBLGLHHJDN).onClick = (GameObject BPHHALPPCME) =>
		{
			IPEAKAMJFIH.HOABBFBJDMA(NEEBPPIPBBP, LCFOKDFLPPJ);
		};
	}

	public uint KFFFBLGILKI()
	{
		return NEEBPPIPBBP?.IHCHOJFOAAJ ?? 0;
	}

	public MGIJNOJKAHI GHMPEKMPECH()
	{
		return NEEBPPIPBBP;
	}

	public void MHEEICBDOEE()
	{
		if ((bool)IIOABMACGMK)
		{
			UnityEngine.Object.Destroy(IIOABMACGMK.gameObject);
		}
	}

	public void PKBKGFGNFBL(uint JFDBEBMJNEE, MGIJNOJKAHI DMLAAAJAFLL, Action<uint> JJKNCOLEFOO)
	{
		GBFDGLCHEBG = JFDBEBMJNEE;
		NEEBPPIPBBP = DMLAAAJAFLL;
		LCFOKDFLPPJ = JJKNCOLEFOO;
		OOBMAFNFHCM();
	}

	public void FJCKNDEFDKB()
	{
		HNPDKPBBNJF.EJIOKCJNFOL(IIOABMACGMK, JLDANEKNAAH: true);
	}

	[CompilerGenerated]
	private void GANEDFLGDCF(GameObject BPHHALPPCME)
	{
		IPEAKAMJFIH.HOABBFBJDMA(NEEBPPIPBBP, LCFOKDFLPPJ);
	}

	private void FOFPJFLLPOE(float LMPKNNDBFFF, Action<object> JJKNCOLEFOO)
	{
		NHPGIPCGJAJ();
		DAJCDMAMFBD = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(LMPKNNDBFFF, JJKNCOLEFOO);
	}

	public void BNMIMODLHDJ()
	{
		HNPDKPBBNJF.EJIOKCJNFOL(IIOABMACGMK, JLDANEKNAAH: false);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		KCDGKDEJKGL = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Header");
		EGGFMCMCMOK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Content");
		MJMIPKLNPOA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Score");
		PMJIDAHKJPI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_MyScore");
		NIBLGLHHJDN = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnGoOn");
		KMMKCGKLGFO = EBPOFLJGDIC.GMBACJEEACH<Animation>("mAnimation_Trans_Ticket");
		EDMPDLJJPLE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Ticket");
	}

	private void NHPGIPCGJAJ()
	{
		if (DAJCDMAMFBD != null)
		{
			DAJCDMAMFBD.OFCHJEBIIKP();
			DAJCDMAMFBD = null;
		}
	}

	public void OOBMAFNFHCM()
	{
		if (NEEBPPIPBBP != null)
		{
			HNPDKPBBNJF.EJIOKCJNFOL(KCDGKDEJKGL, JLDANEKNAAH: false);
			EGGFMCMCMOK.text = NEEBPPIPBBP.FGJDDMCFHPA.EFBNCCHMFCE;
			MJMIPKLNPOA.text = (Singleton<IPEAKAMJFIH>.Instance.DOHBJNDAPME ? Singleton<IPEAKAMJFIH>.Instance.HCDGEMMFNOH(NEEBPPIPBBP.IHCHOJFOAAJ).ToString() : IPEAKAMJFIH.CHHIIJMLDOD());
			long num = Singleton<IPEAKAMJFIH>.Instance.EBECFOKDHMP(NEEBPPIPBBP.IHCHOJFOAAJ);
			PMJIDAHKJPI.text = num.ToString();
			EDMPDLJJPLE.KJKHOEOBEPE(num > 0);
		}
	}
}
