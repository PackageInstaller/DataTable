using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class COBJJKBFEEO
{
	[CompilerGenerated]
	private sealed class KLAIKJNBBHL
	{
		public Action callback;

		public KLAIKJNBBHL()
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

		internal void OJNOIAKLBJE()
		{
			callback();
		}
	}

	private static readonly int ODNFFLKPKMC = Animator.StringToHash("Activation");

	private static readonly int HKDHPAFFEMK = Animator.StringToHash("FadeOut");

	private Graphic[] MFBAHPHCCDL;

	private UnityAction IDJEEPIACBN;

	private bool MMHFMNJKHBJ;

	private bool FJPKKBHCKFM;

	private string MPGDFILGEAE;

	private string LGKKOIHGLOL;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text DCLHIBHKHKB;

	private Text AEAEMNGPIFA;

	private GFButton KHFNHKIBFEF;

	private Image GCLAMIDCKEG;

	private RectTransform BOEJPKGECMD;

	private RectTransform DDKJEHBNIIB;

	private RectTransform MCAADKLAFIJ;

	private RectTransform IGFNHIPOPIA;

	private Animator OPDKEODDDDL;

	private CanvasGroup KEPOJNKHEJC;

	private Image BPMNNJKACLB;

	private Image HMPLPONPMBP;

	public Image GBHFPPDNAOC => GCLAMIDCKEG;

	public RectTransform OOBLACPBMGB => BOEJPKGECMD;

	public RectTransform OFPGFLAPNFH
	{
		get
		{
			if (GCLAMIDCKEG != null)
			{
				return GCLAMIDCKEG.rectTransform;
			}
			if (!(KHFNHKIBFEF != null))
			{
				return null;
			}
			return KHFNHKIBFEF.transform as RectTransform;
		}
	}

	private void BCADDDBGJLD(Color DEMILDDLMBN)
	{
		for (int i = 0; i < MFBAHPHCCDL.Length; i++)
		{
			Graphic graphic = MFBAHPHCCDL[i];
			if (!(graphic == null))
			{
				Color color = graphic.color;
				graphic.color = new Color(DEMILDDLMBN.r, DEMILDDLMBN.g, DEMILDDLMBN.b, color.a);
			}
		}
	}

	public void GMFAHCGMBKB(bool GKLHMFMBJBG, bool NIIFDJDJMNP)
	{
		if (DCLHIBHKHKB != null)
		{
			DCLHIBHKHKB.gameObject.JMHGAPHAOEO(GKLHMFMBJBG);
		}
		MMHFMNJKHBJ = NIIFDJDJMNP;
		ELHPKFFKGCK();
	}

	private void NACCEMILONO()
	{
		FJPKKBHCKFM = false;
		LGKKOIHGLOL = string.Empty;
		if (AEAEMNGPIFA != null)
		{
			AEAEMNGPIFA.text = string.Empty;
		}
		ELHPKFFKGCK();
	}

	public void JJCJPKAAONE(bool DOPNDNCHIAB)
	{
		if (KHFNHKIBFEF != null)
		{
			KHFNHKIBFEF.enabled = DOPNDNCHIAB;
		}
	}

	public void AKPGFBCHOBE()
	{
		OPDKEODDDDL?.SetTrigger(HKDHPAFFEMK);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		AEAEMNGPIFA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Time");
		KHFNHKIBFEF = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Icon");
		GCLAMIDCKEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon");
		BOEJPKGECMD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Cast");
		DDKJEHBNIIB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Root");
		MCAADKLAFIJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Light");
		IGFNHIPOPIA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Light2");
		OPDKEODDDDL = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Icon");
		KEPOJNKHEJC = EBPOFLJGDIC.GMBACJEEACH<CanvasGroup>("mCanvasGroup_Selected");
		BPMNNJKACLB = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Light1");
		HMPLPONPMBP = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Light2");
	}

	public void DPGGHKEPILI(bool KGLHBNLBMMA)
	{
		if (KEPOJNKHEJC != null)
		{
			KEPOJNKHEJC.enabled = !KGLHBNLBMMA;
			if (KGLHBNLBMMA)
			{
				KEPOJNKHEJC.alpha = 1f;
			}
		}
		KEPOJNKHEJC?.gameObject.JMHGAPHAOEO(KGLHBNLBMMA);
	}

	public void COMHIAMAPDB(bool KGLHBNLBMMA)
	{
		if (IGFNHIPOPIA != null && IGFNHIPOPIA.gameObject.activeSelf != KGLHBNLBMMA)
		{
			IGFNHIPOPIA.gameObject.SetActive(KGLHBNLBMMA);
		}
	}

	public void MBBHEJFBFKN(string CDDHFHBBCMD)
	{
		string text = CDDHFHBBCMD ?? string.Empty;
		if (!(MPGDFILGEAE == text))
		{
			MPGDFILGEAE = text;
			if (DDKJEHBNIIB != null)
			{
				DDKJEHBNIIB.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
			}
			if (DCLHIBHKHKB != null)
			{
				DCLHIBHKHKB.text = text;
			}
			NACCEMILONO();
		}
	}

	public void OOGHFKDJPJG(string BOKCMAMPIMN)
	{
		string text = BOKCMAMPIMN ?? string.Empty;
		if (!(LGKKOIHGLOL == text))
		{
			LGKKOIHGLOL = text;
			FJPKKBHCKFM = !string.IsNullOrWhiteSpace(BOKCMAMPIMN);
			if (AEAEMNGPIFA != null)
			{
				AEAEMNGPIFA.text = (FJPKKBHCKFM ? BOKCMAMPIMN : string.Empty);
			}
			ELHPKFFKGCK();
		}
	}

	private void GLMNGKPOMNH()
	{
		if (KHFNHKIBFEF != null && IDJEEPIACBN != null)
		{
			KHFNHKIBFEF.onClick.RemoveListener(IDJEEPIACBN);
		}
		IDJEEPIACBN = null;
	}

	public void MHEEICBDOEE()
	{
		JBOLBNLPJDK(KGLHBNLBMMA: false);
		COMHIAMAPDB(KGLHBNLBMMA: false);
		GLMNGKPOMNH();
	}

	public void BIAOPJMJOEO(Action JJKNCOLEFOO)
	{
		KLAIKJNBBHL CS_0024_003C_003E8__locals3 = new KLAIKJNBBHL();
		CS_0024_003C_003E8__locals3.callback = JJKNCOLEFOO;
		if (KHFNHKIBFEF == null)
		{
			return;
		}
		GLMNGKPOMNH();
		if (CS_0024_003C_003E8__locals3.callback != null)
		{
			IDJEEPIACBN = () =>
			{
				CS_0024_003C_003E8__locals3.callback();
			};
			KHFNHKIBFEF.onClick.AddListener(IDJEEPIACBN);
		}
	}

	public void HMBPIJFFIHB(bool KGLHBNLBMMA, Color DEMILDDLMBN, Vector2 MICLJJNHJEA)
	{
		if ((MCAADKLAFIJ != null) & KGLHBNLBMMA)
		{
			MCAADKLAFIJ.sizeDelta = MICLJJNHJEA;
			MCAADKLAFIJ.localScale = Vector3.one;
		}
		JBOLBNLPJDK(KGLHBNLBMMA, DEMILDDLMBN);
	}

	public COBJJKBFEEO(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		MFBAHPHCCDL = new Graphic[2] { BPMNNJKACLB, HMPLPONPMBP };
		DPGGHKEPILI(KGLHBNLBMMA: false);
		JBOLBNLPJDK(KGLHBNLBMMA: false);
		COMHIAMAPDB(KGLHBNLBMMA: false);
		NACCEMILONO();
	}

	private void ELHPKFFKGCK()
	{
		AEAEMNGPIFA?.gameObject.JMHGAPHAOEO(MMHFMNJKHBJ && FJPKKBHCKFM);
	}

	public void PDMONJJKONK()
	{
		OPDKEODDDDL?.SetTrigger(ODNFFLKPKMC);
	}

	public void CDHIFNGOEIO(bool NGADOECMJMP)
	{
		if (KHFNHKIBFEF != null)
		{
			KHFNHKIBFEF.interactable = NGADOECMJMP;
		}
	}

	public void JBOLBNLPJDK(bool KGLHBNLBMMA)
	{
		MCAADKLAFIJ?.gameObject.JMHGAPHAOEO(KGLHBNLBMMA);
	}

	public void JBOLBNLPJDK(bool KGLHBNLBMMA, Color DEMILDDLMBN)
	{
		if (KGLHBNLBMMA)
		{
			BCADDDBGJLD(DEMILDDLMBN);
		}
		JBOLBNLPJDK(KGLHBNLBMMA);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}
}
