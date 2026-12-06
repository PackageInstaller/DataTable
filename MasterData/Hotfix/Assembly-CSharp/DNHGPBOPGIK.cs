using CommonFrameWork;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class DNHGPBOPGIK : JAGBMBGBLGN
{
	private RectTransform LHBKGDHMKAD;

	private Text GNEKILMCAMG;

	private Sequence LCMOMCEOIIA;

	private Color EMEAAFOLNNO;

	private Color KFIBKBPOANH;

	private Color BJFHFBAINBJ;

	private Image BPFEKNKNAFE;

	private Animator EOBHELMIIEL;

	private const int LIAJHOKAFPH = 40;

	private const float MKLGCENPBKL = 0.6f;

	private const float AMCEMECDFDG = 0.3f;

	private const float FKIGEGKEJOD = 0.3f;

	private const string HLIFFGBLKFP = "#2eacd0";

	private const string FKKFMHBEHAB = "#e94f3a";

	private const string BEOHBKHFKAK = "#000000";

	protected override void MHIOJJOMPLN()
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error near IL_0002: Invalid branch target*/;
		}
		if (/*Error near IL_0021: Stack underflow*/ > /*Error near IL_0021: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0021: Unknown opcode: 0xBE*/;
	}

	protected override void GGMBBFPLMHH()
	{
		base.GGMBBFPLMHH();
		GNEKILMCAMG.color = new Color(KFIBKBPOANH.r, KFIBKBPOANH.g, KFIBKBPOANH.b, 0f);
		LHBKGDHMKAD.anchoredPosition = Vector2.zero;
		LLJMDMEOLKJ.SetActive(value: true);
	}

	private void CAGNIOINLCK(int IAPEBFCDNBC, ulong COMOPPJNCBP)
	{
		LCMOMCEOIIA = DOTween.Sequence();
		EOBHELMIIEL.Rebind();
		if ((COMOPPJNCBP & 2) != 0L)
		{
			EOBHELMIIEL.SetBool("Buff", value: false);
		}
		else
		{
			EOBHELMIIEL.SetBool("Buff", value: true);
		}
		LCMOMCEOIIA.AppendInterval(2.5f);
		LCMOMCEOIIA.Play();
		LCMOMCEOIIA.OnComplete(MHIOJJOMPLN);
	}

	public override void CPHAJOBJLKL(Transform NMMILDIJDLE)
	{
		LLJMDMEOLKJ = Singleton<JIHMNDGPNMF>.Instance.EDLCGCOJHEO("Combat/NameplateBuffShowItemV3.prefab");
		if (LLJMDMEOLKJ != null)
		{
			LuaBindingNew component = LLJMDMEOLKJ.GetComponent<LuaBindingNew>();
			GNEKILMCAMG = component.GMBACJEEACH<Text>("mTxtName");
			LHBKGDHMKAD = LLJMDMEOLKJ.GetComponent<RectTransform>();
			BPFEKNKNAFE = component.GMBACJEEACH<Image>("mImgIcon");
			EOBHELMIIEL = component.GMBACJEEACH<Animator>("mAnimator");
			EOBHELMIIEL.keepAnimatorControllerStateOnDisable = true;
			ColorUtility.TryParseHtmlString("#000000", out BJFHFBAINBJ);
			KFIBKBPOANH = GNEKILMCAMG.color;
			if (NMMILDIJDLE != null)
			{
				LLJMDMEOLKJ.gameObject.transform.SetParent(NMMILDIJDLE);
				LLJMDMEOLKJ.gameObject.transform.localScale = new Vector3(1f, 1f, 1f);
				LLJMDMEOLKJ.transform.localPosition = Vector3.zero;
				LLJMDMEOLKJ.transform.localEulerAngles = Vector3.zero;
			}
			GGMBBFPLMHH();
		}
	}

	public override void CDHKMPEHKPC(object HCPOADIFHII, int IAPEBFCDNBC = 0, uint EICKOKPLAJM = 0u, uint KJIHJJBIAOP = 0u)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0006: Stack underflow*/ > (int)((sbyte[])/*Error near IL_0004: Stack underflow*/)[checked(/*Error near IL_0003: Stack underflow*/ - /*Error near IL_0003: Stack underflow*/)])
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0008: Stack underflow*/ > /*Error near IL_0008: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000a: Stack underflow*/ < /*Error near IL_000a: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000c: Stack underflow*/ >= /*Error near IL_000c: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_000c: Invalid branch target*/;
	}

	public override void FJCKNDEFDKB(object HCPOADIFHII, int IAPEBFCDNBC = 0, uint EICKOKPLAJM = 0u, uint KJIHJJBIAOP = 0u)
	{
		AMOLJFDNBBA aMOLJFDNBBA = (AMOLJFDNBBA)HCPOADIFHII;
		EAEGOBPPEJE dataById = LKPKEOCIFAI.IIJJLHEJDJG.GetDataById(aMOLJFDNBBA.BJHIGAPDGBP, ignoreEmpty: true);
		if (dataById != null && dataById != null)
		{
			ulong cOMOPPJNCBP = dataById.NPHIFIMDPEA;
			if (GNEKILMCAMG != null)
			{
				GNEKILMCAMG.text = aMOLJFDNBBA.LOFOELMBDBM.EFBNCCHMFCE;
			}
			if (BPFEKNKNAFE != null)
			{
				BPFEKNKNAFE.sprite = APCFNMEIDEM.EDNEPIAHFOO(aMOLJFDNBBA.LOKLNIFDLHI);
			}
			CAGNIOINLCK(IAPEBFCDNBC, cOMOPPJNCBP);
		}
	}
}
