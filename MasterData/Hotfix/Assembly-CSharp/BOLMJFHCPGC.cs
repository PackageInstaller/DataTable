using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class BOLMJFHCPGC
{
	[CompilerGenerated]
	private sealed class KLHFPAGPPDA
	{
		public BOLMJFHCPGC _003C_003E4__this;

		public Action delayCallback;

		internal void FFEHPBGJJAK(object o)
		{
			_003C_003E4__this.CMKLIOPHPCB = null;
			_003C_003E4__this.IIOABMACGMK.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
			delayCallback?.Invoke();
		}

		public KLHFPAGPPDA()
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
	}

	public Func<Vector3, Vector3> DIGBPALPCIE;

	public Vector3 DIINLJAIGAI = new Vector3(-0.75f, 1.8f, 0f);

	private BIDGEDHFFJD GDLEOKDBOJD;

	private float FJIOENMBHNN;

	private float CEOJENMKMAM;

	private float KNLALJMGKLN;

	private Tweener EGPNDPHIMOG;

	private Color JAIHLPHKIOD;

	private Color NMLOHGHKLAB;

	private Color MFEMOJICJMK;

	private bool DNGBPMAOLAK;

	private AJKNCHEJGEA CMKLIOPHPCB;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Animator IIELBLPBLKC;

	private Image HBIICEPNCLH;

	public void LPGHBBNLIFA()
	{
		float a = HBIICEPNCLH.color.a;
		JAIHLPHKIOD = BJELBPNBMGF.JPDCCPKBBJJ("f4f4f4", a);
		NMLOHGHKLAB = BJELBPNBMGF.JPDCCPKBBJJ("f0c663", a);
		MFEMOJICJMK = BJELBPNBMGF.JPDCCPKBBJJ("e2223d", a);
		DNGBPMAOLAK = false;
		GDLEOKDBOJD = PHLALMOHEID.NJDAHKKCOKB?.AGKLHECLKBL?.DIMLPEDMIBI?.BGKHMNBJOPK;
		if (GDLEOKDBOJD == null)
		{
			AGHHMENBCAK(IDJOLHPECMD: false);
			return;
		}
		GDLEOKDBOJD.LALBBCAIMLL.BKLNOBHICGJ(GLHADKOOMHC);
		PCPDLNNPPHL(GDLEOKDBOJD.CBNJPGBDLNH);
	}

	[CompilerGenerated]
	private void GFCKKEBBNKO(float IMBDBDFDNLH)
	{
		FJIOENMBHNN = IMBDBDFDNLH;
		POHBNHGGDFO(FJIOENMBHNN, CEOJENMKMAM);
		BHGJEAPCEFC(FJIOENMBHNN);
		KJCKCIOCCOO((CEOJENMKMAM > 0f) ? (FJIOENMBHNN / CEOJENMKMAM) : 0f);
	}

	public void FPNPPHIPMGF(bool ECACABAAFDJ)
	{
		if (CMKLIOPHPCB != null)
		{
			CMKLIOPHPCB.CMDIPCEEPHO();
			CMKLIOPHPCB = null;
		}
		IIELBLPBLKC.ResetTrigger("FadeOut");
		IIELBLPBLKC.SetTrigger("FadeIn");
		IIOABMACGMK.gameObject.JMHGAPHAOEO(ECACABAAFDJ);
	}

	public BOLMJFHCPGC(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	private void GLHADKOOMHC(int JOCLPKEJGPM, int NHLLDNKMFMG)
	{
		PCPDLNNPPHL(JOCLPKEJGPM, LDFDKFBCNIF: true);
	}

	private void CMPGFFFDOFG(bool JBNFHPBMHCI)
	{
		IIELBLPBLKC.SetBool("Mix", JBNFHPBMHCI);
	}

	private void PCPDLNNPPHL(int JOCLPKEJGPM, bool LDFDKFBCNIF = false)
	{
		if (EGPNDPHIMOG != null)
		{
			EGPNDPHIMOG.Kill();
			EGPNDPHIMOG = null;
		}
		KNLALJMGKLN = JOCLPKEJGPM;
		CEOJENMKMAM = GDLEOKDBOJD.CHEEELBJNCI;
		POHBNHGGDFO(KNLALJMGKLN, CEOJENMKMAM);
		bool flag = CEOJENMKMAM <= 0f || KNLALJMGKLN >= CEOJENMKMAM;
		if (!LDFDKFBCNIF)
		{
			BHGJEAPCEFC(KNLALJMGKLN);
			KJCKCIOCCOO((CEOJENMKMAM > 0f) ? (KNLALJMGKLN / CEOJENMKMAM) : 0f);
			AGHHMENBCAK(!flag);
			return;
		}
		float duration = 0.1f;
		EGPNDPHIMOG = DOTween.To(() => FJIOENMBHNN, (float IMBDBDFDNLH) =>
		{
			FJIOENMBHNN = IMBDBDFDNLH;
			POHBNHGGDFO(FJIOENMBHNN, CEOJENMKMAM);
			BHGJEAPCEFC(FJIOENMBHNN);
			KJCKCIOCCOO((CEOJENMKMAM > 0f) ? (FJIOENMBHNN / CEOJENMKMAM) : 0f);
		}, KNLALJMGKLN, duration).SetEase(Ease.Linear).OnComplete(() =>
		{
			if (CEOJENMKMAM > 0f && FJIOENMBHNN >= CEOJENMKMAM)
			{
				AGHHMENBCAK(IDJOLHPECMD: false);
			}
			EGPNDPHIMOG = null;
		})
			.Play();
		AGHHMENBCAK(IDJOLHPECMD: true);
	}

	[CompilerGenerated]
	private void HCGBNELFAIA()
	{
		if (CEOJENMKMAM > 0f && FJIOENMBHNN >= CEOJENMKMAM)
		{
			AGHHMENBCAK(IDJOLHPECMD: false);
		}
		EGPNDPHIMOG = null;
	}

	public void IFEOEGOLKAI()
	{
		if (DIGBPALPCIE != null && GDLEOKDBOJD != null)
		{
			IIOABMACGMK.position = DIGBPALPCIE(GDLEOKDBOJD.PKGABAEELAA + DIINLJAIGAI);
		}
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		IIELBLPBLKC = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAni_Root");
		HBIICEPNCLH = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Bar");
	}

	private void POHBNHGGDFO(float FOAHCCMACGD, float HIDMHKCBMGC)
	{
		if (HIDMHKCBMGC <= 0f)
		{
			DNGBPMAOLAK = false;
		}
		else if (FOAHCCMACGD <= 0f)
		{
			DNGBPMAOLAK = true;
		}
		else if (FOAHCCMACGD >= HIDMHKCBMGC)
		{
			DNGBPMAOLAK = false;
		}
	}

	public void FCJDEAAHIDN(Action DMHLOPFJMHI)
	{
		KLHFPAGPPDA CS_0024_003C_003E8__locals6 = new KLHFPAGPPDA();
		CS_0024_003C_003E8__locals6._003C_003E4__this = this;
		CS_0024_003C_003E8__locals6.delayCallback = DMHLOPFJMHI;
		if (!IIOABMACGMK.gameObject.activeSelf)
		{
			CS_0024_003C_003E8__locals6.delayCallback?.Invoke();
			return;
		}
		IIELBLPBLKC.ResetTrigger("FadeIn");
		IIELBLPBLKC.SetTrigger("FadeOut");
		CMKLIOPHPCB = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.17f, (object o) =>
		{
			CS_0024_003C_003E8__locals6._003C_003E4__this.CMKLIOPHPCB = null;
			CS_0024_003C_003E8__locals6._003C_003E4__this.IIOABMACGMK.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
			CS_0024_003C_003E8__locals6.delayCallback?.Invoke();
		});
	}

	private void BHGJEAPCEFC(float FOAHCCMACGD)
	{
		Color color;
		if (DNGBPMAOLAK)
		{
			color = MFEMOJICJMK;
		}
		else
		{
			color = ((FOAHCCMACGD < (float)Mathf.Abs(GDLEOKDBOJD.FNLDDGNHOFH)) ? NMLOHGHKLAB : JAIHLPHKIOD);
		}
		HBIICEPNCLH.color = color;
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		if (IDJOLHPECMD)
		{
			FPNPPHIPMGF(ECACABAAFDJ: true);
		}
		else
		{
			FCJDEAAHIDN(null);
		}
	}

	public void MHEEICBDOEE()
	{
		if (CMKLIOPHPCB != null)
		{
			CMKLIOPHPCB.CMDIPCEEPHO();
			CMKLIOPHPCB = null;
		}
		if (EGPNDPHIMOG != null)
		{
			EGPNDPHIMOG.Kill();
			EGPNDPHIMOG = null;
		}
		if (GDLEOKDBOJD != null)
		{
			GDLEOKDBOJD.LALBBCAIMLL.MODICEEOPPK(GLHADKOOMHC);
			GDLEOKDBOJD = null;
		}
	}

	private void KJCKCIOCCOO(float IPPLJAEKFGE)
	{
		HBIICEPNCLH.fillAmount = IPPLJAEKFGE;
	}

	[CompilerGenerated]
	private float NCCODNPFIMC()
	{
		return FJIOENMBHNN;
	}
}
