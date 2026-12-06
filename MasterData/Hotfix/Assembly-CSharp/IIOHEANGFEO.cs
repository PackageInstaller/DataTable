using CommonFrameWork;
using DG.Tweening;
using GF2.Message;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class IIOHEANGFEO : JAGBMBGBLGN
{
	private RectTransform LHBKGDHMKAD;

	private Text GNEKILMCAMG;

	private Sequence LCMOMCEOIIA;

	private Image EGBPDCFEDPB;

	private Animation EEDNBGAEAAL;

	private const int LIAJHOKAFPH = 40;

	private const float MKLGCENPBKL = 1.5f;

	private const float AMCEMECDFDG = 0.3f;

	private const float FKIGEGKEJOD = 0.3f;

	private Transform EHBGPLNBGHL;

	public override void CDHKMPEHKPC(object HCPOADIFHII, int IAPEBFCDNBC = 0, uint EICKOKPLAJM = 0u, uint KJIHJJBIAOP = 0u)
	{
		GGMBBFPLMHH();
		FJCKNDEFDKB(HCPOADIFHII, IAPEBFCDNBC, EICKOKPLAJM, KJIHJJBIAOP);
	}

	protected override void MHIOJJOMPLN()
	{
		base.MHIOJJOMPLN();
		if (!PDPHMBEOMPG)
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(72u, HKIHIBBFLOA, 2);
		}
	}

	public override void CPHAJOBJLKL(Transform NMMILDIJDLE)
	{
		LLJMDMEOLKJ = Singleton<JIHMNDGPNMF>.Instance.EDLCGCOJHEO("Combat/NameplateSkillShowItemV3.prefab");
		if (LLJMDMEOLKJ != null)
		{
			LuaBindingNew component = LLJMDMEOLKJ.GetComponent<LuaBindingNew>();
			GNEKILMCAMG = component.GMBACJEEACH<Text>("mTxtName");
			LHBKGDHMKAD = LLJMDMEOLKJ.GetComponent<RectTransform>();
			EGBPDCFEDPB = component.GMBACJEEACH<Image>("mImgIcon");
			EHBGPLNBGHL = component.GMBACJEEACH<Transform>("mTransSkill");
			EEDNBGAEAAL = component.GMBACJEEACH<Animation>("mAnimation");
			if (NMMILDIJDLE != null)
			{
				LLJMDMEOLKJ.transform.SetParent(NMMILDIJDLE);
				LLJMDMEOLKJ.transform.localScale = new Vector3(1f, 1f, 1f);
				LLJMDMEOLKJ.transform.localPosition = Vector3.zero;
				LLJMDMEOLKJ.transform.localEulerAngles = Vector3.zero;
			}
			GGMBBFPLMHH();
		}
	}

	protected override void GGMBBFPLMHH()
	{
		base.GGMBBFPLMHH();
		LLJMDMEOLKJ.SetActive(value: true);
	}

	private void CAGNIOINLCK(int IAPEBFCDNBC)
	{
		LCMOMCEOIIA = DOTween.Sequence();
		EEDNBGAEAAL.Play();
		LCMOMCEOIIA.AppendInterval(2.7f);
		LCMOMCEOIIA.Play();
		LCMOMCEOIIA.OnComplete(MHIOJJOMPLN);
	}

	public override void FJCKNDEFDKB(object FCMKJABEDAA, int IAPEBFCDNBC = 0, uint EICKOKPLAJM = 0u, uint KJIHJJBIAOP = 0u)
	{
		HOOKCBGHHLC hOOKCBGHHLC = (HOOKCBGHHLC)FCMKJABEDAA;
		if (GNEKILMCAMG != null)
		{
			GNEKILMCAMG.text = hOOKCBGHHLC.LOFOELMBDBM.EFBNCCHMFCE;
		}
		bool flag = !string.IsNullOrEmpty(hOOKCBGHHLC.HJANMMINPGN);
		if (flag)
		{
			EGBPDCFEDPB.sprite = APCFNMEIDEM.FJJMIHIFIEA(hOOKCBGHHLC.HJANMMINPGN);
		}
		EHBGPLNBGHL.gameObject.SetActive(flag);
		CAGNIOINLCK(IAPEBFCDNBC);
	}
}
