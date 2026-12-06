using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using DG.Tweening;
using GF2.Data;
using GF2.Message;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class OTSNameplate : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class PPANBJNDKNG
	{
		public float reduceValue;

		public OTSNameplate _003C_003E4__this;

		public Material bar;

		public float finalValue;

		internal void GGNEMOBPKLI()
		{
			if (_003C_003E4__this.OEKBJBMFHHH.IsActive() && _003C_003E4__this.KMDHINMCGBO > LKPKEOCIFAI.NFHGNKKDPII.BFJGPKBDOOJ)
			{
				_003C_003E4__this.OEKBJBMFHHH.text = $"{Math.Floor(finalValue * 100f)}%";
			}
			if (!(finalValue <= 0f) && !_003C_003E4__this.CBIJMMCFJHF.LADOMFNPHAO)
			{
				_003C_003E4__this.ODFNNBFFBBF = 0f;
				_003C_003E4__this.GCMJIICMOOP(bar, FOJGNLDHLAA.Normal);
			}
		}

		internal float MPPBNNHCDAP()
		{
			return reduceValue;
		}

		internal void DJCBCDCLMCN(float x)
		{
			_003C_003E4__this.CAGNOKPFPAH(bar, FOJGNLDHLAA.Result, x);
		}

		public PPANBJNDKNG()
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

	[CompilerGenerated]
	private sealed class MLPDLKPKIBO
	{
		public SmoothMask bar;

		public SmoothMask reduceBar;

		public OTSNameplate _003C_003E4__this;

		internal float OMOGLCMGIKI()
		{
			return bar.FillAmount;
		}

		public MLPDLKPKIBO()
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

		internal void HJONBLHOOON(float x)
		{
			bar.FillAmount = x;
		}

		internal float BPKJLMDHOPO()
		{
			return reduceBar.FillAmount;
		}

		internal void JPIJOLPFCHL(float x)
		{
			reduceBar.FillAmount = x;
		}

		internal void FNKNIOLIIIK()
		{
			reduceBar.gameObject.SetActive(value: false);
			if (_003C_003E4__this.EDOCDGDLHCF.Count > 0)
			{
				float iNINKAHFCEO = _003C_003E4__this.EDOCDGDLHCF.Dequeue();
				_003C_003E4__this.BNCMCBBEFOL(bar, reduceBar, iNINKAHFCEO);
			}
		}
	}

	[CompilerGenerated]
	private sealed class BEGAHBMBHOH : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public OTSNameplate _003C_003E4__this;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0007: Stack underflow*/ > /*Error near IL_0007: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error: End of method reached without returning.*/;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0007: Stack underflow*/ > /*Error near IL_0007: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error: End of method reached without returning.*/;
			}
		}

		[DebuggerHidden]
		public BEGAHBMBHOH(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			int num = _003C_003E1__state;
			OTSNameplate oTSNameplate = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				break;
			case 1:
				_003C_003E1__state = -1;
				break;
			}
			if (oTSNameplate.NHMPPLPFFNO <= oTSNameplate.DissolveFrameCount)
			{
				oTSNameplate.NHMPPLPFFNO++;
				oTSNameplate.DissolveMaterial.SetFloat(JOHKBFMDKME, (float)oTSNameplate.NHMPPLPFFNO * 1f / (float)oTSNameplate.DissolveFrameCount);
				_003C_003E2__current = new WaitForEndOfFrame();
				_003C_003E1__state = 1;
				return true;
			}
			Singleton<MessageSystemEx>.Instance.SendMessage(671u, null);
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}
	}

	[CompilerGenerated]
	private sealed class GCADHGAEDKF
	{
		public OTSNameplate _003C_003E4__this;

		public Material bar;

		public Action<object> _003C_003E9__3;

		internal void CGOFENJKJMJ()
		{
			JCDJGMKHCPD.OKBGKKEHCIA(_003C_003E4__this.IFJKBLPNOPK, JCDJGMKHCPD.FOKGLPDHEIB, _003C_003E4__this.MKNLOLHLGDL);
			Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.1f, (object o) =>
			{
				_003C_003E4__this.MGBLDKAINJN.color = _003C_003E4__this.MKNLOLHLGDL;
				_003C_003E4__this.CBKOANFPNHI(FMDHHEJLPML: true);
			});
		}

		public GCADHGAEDKF()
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

		internal void MFLJIFPLLNG(object o)
		{
			_003C_003E4__this.MGBLDKAINJN.color = _003C_003E4__this.MKNLOLHLGDL;
			_003C_003E4__this.CBKOANFPNHI(FMDHHEJLPML: true);
		}

		internal void NPCIIAEOEGL(int x)
		{
			_003C_003E4__this.CAGNOKPFPAH(bar, FOJGNLDHLAA.Normal, x);
		}
	}

	[NonSerialized]
	public Transform m_Root;

	[NonSerialized]
	protected GameObject HCJLBOGHDDN;

	protected Text CPJGEFCCHKI;

	protected Transform JDFKBAHBJFH;

	protected Image GAPOGFEECKM;

	protected Image ABMFNCLNJAP;

	protected Image NKKKNNIDJIG;

	protected RawImage MGBLDKAINJN;

	protected RawImage DKOPCALFEEK;

	protected RawImage CDHDDDCMFDO;

	protected Transform OBJDKGMCHEC;

	[NonSerialized]
	public Transform TransCriSign;

	[NonSerialized]
	public List<GameObject> LineList = new List<GameObject>(4);

	[NonSerialized]
	public GameObject dotobj1;

	[NonSerialized]
	public GameObject dotobj2;

	[SerializeField]
	protected Material DissolveMaterial;

	[SerializeField]
	protected int DissolveFrameCount;

	[SerializeField]
	public AnimationCurve m_Anim;

	[SerializeField]
	public int m_FillSpeed = 80;

	[SerializeField]
	public float m_ReduceTime = 0.15f;

	private CanvasGroup BBIOOMDFPIA;

	private CanvasGroup IPMCJEJHIMN;

	private Vector3 LCKBLJEHGAH;

	private Transform HIDBPBLJEPI;

	private Image JDCANGFAEGE;

	private Text JAPICDNGMCA;

	private Animator PJHIGFHJHLN;

	private Transform IODMPPLAAGM;

	private Animation FAODLEPDHAJ;

	private bool CCIDCPIEBMN = true;

	private Tweener KPKPFICGJAI;

	private Tweener KMKOKFMJHAB;

	private Tweener JOIEFCNHJHB;

	private Queue<float> EDOCDGDLHCF = new Queue<float>();

	private Queue<float> HGMJFEPGBOB = new Queue<float>();

	private GEDOJPFMCMG CBIJMMCFJHF;

	public KIGIFPPMDJM enemyData;

	private bool PIIBKCOIONI = true;

	private Vector3 OKDGOALJIMJ;

	private bool PJNEOMIAOBP = true;

	private static int JOHKBFMDKME = Shader.PropertyToID("_DissolveLerp");

	private int NHMPPLPFFNO;

	private bool NLDKHCCBLFI;

	private Material IFJKBLPNOPK;

	private Material FLAKABEIHBB;

	private Material GIHOKBIOGIP;

	private Color MKNLOLHLGDL = new Color(207f / 255f, 71f / 255f, 62f / 255f, 0.4f);

	private Color LCMHIAOOGJE = Color.white;

	private GameObject OLPPDJMHIJM;

	private Nameplate IBICKMOFPNK;

	private bool EKIPLJCOAKF;

	private Text NCFKJLMPPHM;

	private Text OEKBJBMFHHH;

	private Dictionary<Graphic, Material> NKDGEHGECCP;

	private static readonly string HOMPKLONLJP = "NameplateSwitch";

	private static readonly int NKCDIMKGABE = 0;

	private static readonly int HDEPGHKBJOL = 1;

	private static readonly int NCJJGHECNPA = 2;

	private static readonly int PMPCLEFJBNE = 3;

	private static readonly int AKBAIJLHFFK = 4;

	private static readonly int OGFDOKLKEAB = 99;

	private static readonly string POBDFNGAJCA = "Break";

	private static readonly string KLFHAGGPBFH = "BreaktoRed";

	private static readonly string MHFIFKLKIMG = "GrpNow_0";

	private static readonly string IHCCIEKOGDJ = "GrpAfter_0";

	private static readonly string KOIDNIONGEE = "SteadyGrpNow";

	private static readonly string MGHFKAPEJMP = "SteadyGrpAfter";

	private static readonly int PKHEBIPDCMA = 0;

	private static readonly int KOIACEOLCID = 1;

	private static readonly int ALAOKFEOMEN = 2;

	private static readonly string FODBFLEDPEK = "Preview";

	private static readonly string NLPDDLAEGBB = "Preview2";

	private static readonly int AEOPDOOALEC = 2;

	private static readonly int IBKADHEOJAP = 1;

	private static readonly int NCNHBDBHCCL = 0;

	private static readonly string PODIBHMCHPN = "Break";

	private float ODFNNBFFBBF;

	private float HIBDLCEOJFC;

	private int KMDHINMCGBO;

	private readonly JECKHIGNGIM KLGBFGPAIBB = new JECKHIGNGIM(null);

	private float FJBGCMHLOGK;

	private float CHPMNEJNFJK;

	public void IPAEBGPDJMH(float ADJPNLHAAGF)
	{
	}

	public void BGFFDFOGOMN(float IMBDBDFDNLH)
	{
	}

	public void IEGIDPNGJOF()
	{
		if (!NLDKHCCBLFI)
		{
			Material material = UnityEngine.Object.Instantiate(MGBLDKAINJN.GetComponent<Graphic>().material);
			MGBLDKAINJN.GetComponent<Graphic>().material = material;
			IFJKBLPNOPK = material;
			MGBLDKAINJN.gameObject.SetActive(value: true);
			Material material2 = UnityEngine.Object.Instantiate(DKOPCALFEEK.GetComponent<Graphic>().material);
			DKOPCALFEEK.GetComponent<Graphic>().material = material2;
			FLAKABEIHBB = material2;
			Material material3 = UnityEngine.Object.Instantiate(CDHDDDCMFDO.GetComponent<Graphic>().material);
			CDHDDDCMFDO.GetComponent<Graphic>().material = material3;
			GIHOKBIOGIP = material3;
			NLDKHCCBLFI = true;
		}
		else
		{
			MGBLDKAINJN.GetComponent<Graphic>().material = IFJKBLPNOPK;
			DKOPCALFEEK.GetComponent<Graphic>().material = FLAKABEIHBB;
			CDHDDDCMFDO.GetComponent<Graphic>().material = GIHOKBIOGIP;
		}
		MGBLDKAINJN.color = LCMHIAOOGJE;
		EKIPLJCOAKF = false;
		GCMJIICMOOP(IFJKBLPNOPK, FOJGNLDHLAA.Normal);
		CAGNOKPFPAH(IFJKBLPNOPK, FOJGNLDHLAA.Limit, 0f);
	}

	public void JIHKDENLCCD(int DFEOLOMNKLF, int KOALGAPPHMK, int LCHFINGILBK, uint FEEFMPNHIOM, int PCCDFGIPOCB, int LBBLICNGNMG, uint BHEFEOACDDB)
	{
		_ = LKPKEOCIFAI.NFHGNKKDPII.HGAHFLMPLNO;
		if (LBBLICNGNMG != 0)
		{
			_ = (int)Math.Pow(2.0, LBBLICNGNMG - 1);
		}
		IPAEBGPDJMH((float)DFEOLOMNKLF * 1f / (float)KOALGAPPHMK);
	}

	private void KKAOKOIPNEB(Material OLMDOLGNCOL, float ANMLGJEENHK, float ININKAHFCEO, Tweener EMGHKJGHGNK)
	{
		PPANBJNDKNG CS_0024_003C_003E8__locals21 = new PPANBJNDKNG();
		CS_0024_003C_003E8__locals21.reduceValue = ANMLGJEENHK;
		CS_0024_003C_003E8__locals21._003C_003E4__this = this;
		CS_0024_003C_003E8__locals21.bar = OLMDOLGNCOL;
		CS_0024_003C_003E8__locals21.finalValue = ININKAHFCEO;
		if ((double)Mathf.Abs(CS_0024_003C_003E8__locals21.reduceValue) < 1E-05)
		{
			return;
		}
		float num = Mathf.Abs(CS_0024_003C_003E8__locals21.reduceValue) * (100f / (float)IBICKMOFPNK.m_FillSpeed);
		if (num < 0.2f)
		{
			num *= 4f;
		}
		CAGNOKPFPAH(CS_0024_003C_003E8__locals21.bar, FOJGNLDHLAA.Normal, CS_0024_003C_003E8__locals21.finalValue);
		GCMJIICMOOP(CS_0024_003C_003E8__locals21.bar, FOJGNLDHLAA.Result);
		EMGHKJGHGNK = DOTween.To(() => CS_0024_003C_003E8__locals21.reduceValue, (float x) =>
		{
			CS_0024_003C_003E8__locals21._003C_003E4__this.CAGNOKPFPAH(CS_0024_003C_003E8__locals21.bar, FOJGNLDHLAA.Result, x);
		}, 0f, num).SetEase(IBICKMOFPNK.m_Anim);
		EMGHKJGHGNK.Play();
		EMGHKJGHGNK.OnComplete(() =>
		{
			if (CS_0024_003C_003E8__locals21._003C_003E4__this.OEKBJBMFHHH.IsActive() && CS_0024_003C_003E8__locals21._003C_003E4__this.KMDHINMCGBO > LKPKEOCIFAI.NFHGNKKDPII.BFJGPKBDOOJ)
			{
				CS_0024_003C_003E8__locals21._003C_003E4__this.OEKBJBMFHHH.text = $"{Math.Floor(CS_0024_003C_003E8__locals21.finalValue * 100f)}%";
			}
			if (!(CS_0024_003C_003E8__locals21.finalValue <= 0f) && !CS_0024_003C_003E8__locals21._003C_003E4__this.CBIJMMCFJHF.LADOMFNPHAO)
			{
				CS_0024_003C_003E8__locals21._003C_003E4__this.ODFNNBFFBBF = 0f;
				CS_0024_003C_003E8__locals21._003C_003E4__this.GCMJIICMOOP(CS_0024_003C_003E8__locals21.bar, FOJGNLDHLAA.Normal);
			}
		});
	}

	private void LKGJHKFLMBG(int PBHBAJEGALE, bool GNCHFNJNEJA = false)
	{
		IODMPPLAAGM.gameObject.SetActive(PBHBAJEGALE != 0);
		if (GNCHFNJNEJA)
		{
			FAODLEPDHAJ.Play();
		}
		else
		{
			FAODLEPDHAJ.Stop();
		}
	}

	public void NOMOOBLGMEJ(int HBHBKILAEMF, int EBOIGILDMPN, int GMMEHLDKOPF)
	{
	}

	public void OENJGOMDGGL(StageSide FHPKDNAEBCJ)
	{
		if (!AIPEKNCNEKB())
		{
			string text = JCDJGMKHCPD.AKKLJJFFNLF(FHPKDNAEBCJ);
			ColorUtility.TryParseHtmlString("#" + text, out var color);
			JCDJGMKHCPD.OKBGKKEHCIA(IFJKBLPNOPK, JCDJGMKHCPD.FOKGLPDHEIB, color);
			string text2 = JCDJGMKHCPD.BPKBLOAJHHJ(FHPKDNAEBCJ);
			ColorUtility.TryParseHtmlString("#" + text2, out var color2);
			JCDJGMKHCPD.OKBGKKEHCIA(IFJKBLPNOPK, JCDJGMKHCPD.HJPJBCDOLFJ, color2);
		}
		string text3 = JCDJGMKHCPD.EFFLKINKJME(FHPKDNAEBCJ);
		ColorUtility.TryParseHtmlString("#" + text3, out var color3);
		JCDJGMKHCPD.OKBGKKEHCIA(IFJKBLPNOPK, JCDJGMKHCPD.JHCPAAEKPLL, color3);
	}

	public void JJDEONJJAPM(int DFEOLOMNKLF)
	{
		int num = ELGKMKMIMJE();
		IPAEBGPDJMH((float)DFEOLOMNKLF * 1f / (float)num);
		OFIPJGGIFPL(JMIBAFKJDJF: false);
	}

	public bool AIPEKNCNEKB()
	{
		if (NCFKJLMPPHM.IsActive() && KMDHINMCGBO > LKPKEOCIFAI.NFHGNKKDPII.BFJGPKBDOOJ)
		{
			int mOOIAKONNFG = Mathf.CeilToInt(Nameplate.AGECLPLPMHI(KMDHINMCGBO, CBIJMMCFJHF.FNLEFMLEHNK));
			PJPANBCPEFE(mOOIAKONNFG);
			return true;
		}
		return false;
	}

	public void OMLNKICEMJG(FEAOJHGABFL EFKLPICPEEE)
	{
		if (!EKIPLJCOAKF)
		{
			MDPHNIIDJPP(EFKLPICPEEE);
		}
	}

	public void FFILDIEMKGM()
	{
		BPDNOJHOPEH();
	}

	private void OEBACFCGMDK()
	{
		if (CBIJMMCFJHF == null || CBIJMMCFJHF == null)
		{
			return;
		}
		GCMJIICMOOP(IFJKBLPNOPK, FOJGNLDHLAA.Normal);
		GCMJIICMOOP(FLAKABEIHBB, FOJGNLDHLAA.Normal);
		GCMJIICMOOP(GIHOKBIOGIP, FOJGNLDHLAA.Normal);
		int num = CBIJMMCFJHF.FNLEFMLEHNK;
		int num2 = ELGKMKMIMJE();
		float num3 = (float)num * 1f / (float)num2;
		CAGNOKPFPAH(IFJKBLPNOPK, FOJGNLDHLAA.Normal, num3);
		if (CBIJMMCFJHF is HPHKNEEAIHA { HHKDFLPHHAJ: not null } hPHKNEEAIHA && hPHKNEEAIHA.HHKDFLPHHAJ.IILPPJKCLIO == 3)
		{
			if (num2 > LKPKEOCIFAI.NFHGNKKDPII.BFJGPKBDOOJ)
			{
				OEKBJBMFHHH.text = $"{Math.Floor(num3 * 100f)}%";
			}
			else
			{
				OEKBJBMFHHH.text = "";
			}
		}
		int num4 = CBIJMMCFJHF.GDINNFLFIBD;
		int num5 = CBIJMMCFJHF.OEOOIJHDHDH;
		float iMBDBDFDNLH = JCDJGMKHCPD.IPBGANNMLMA(num4, num2);
		CAGNOKPFPAH(FLAKABEIHBB, FOJGNLDHLAA.Normal, iMBDBDFDNLH);
		float iMBDBDFDNLH2 = JCDJGMKHCPD.EAMKFKPCEBC(num5, num4, num2);
		CAGNOKPFPAH(GIHOKBIOGIP, FOJGNLDHLAA.Normal, iMBDBDFDNLH2);
		if (DKOPCALFEEK != null)
		{
			DKOPCALFEEK.gameObject.SetActive(num4 > 0);
		}
		if (CDHDDDCMFDO != null)
		{
			CDHDDDCMFDO.gameObject.SetActive(num5 > 0);
		}
	}

	public void CGANCIBEJML(bool JMIBAFKJDJF)
	{
		if (PIIBKCOIONI != JMIBAFKJDJF)
		{
			PIIBKCOIONI = JMIBAFKJDJF;
			if (JMIBAFKJDJF)
			{
				IPMCJEJHIMN.alpha = 1f;
			}
			else
			{
				IPMCJEJHIMN.alpha = 0f;
			}
		}
	}

	private void GEPIGPAMOHC(float AHHDLCGAEEC)
	{
		int num = ELGKMKMIMJE();
		float num2 = AHHDLCGAEEC / (float)num;
		float iMBDBDFDNLH = Mathf.Max(0f, num2 - 1f);
		CAGNOKPFPAH(IFJKBLPNOPK, FOJGNLDHLAA.Limit, iMBDBDFDNLH);
	}

	private void GPLJKHDICGP()
	{
		DPAEGOPAPPI(JMIBAFKJDJF: false);
		long num = long.MinValue;
		if (CBIJMMCFJHF is MJDGGFCLNLM mJDGGFCLNLM)
		{
			num = mJDGGFCLNLM.NKADKGAMLLJ;
		}
		else if (CBIJMMCFJHF is JLHMKBPLDGB jLHMKBPLDGB)
		{
			num = jLHMKBPLDGB.NKADKGAMLLJ;
		}
		else if (CBIJMMCFJHF is OAPGPFCGHPA oAPGPFCGHPA)
		{
			num = oAPGPFCGHPA.NKADKGAMLLJ;
		}
		if (Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB is NPJHBDMNFLC nPJHBDMNFLC)
		{
			if (nPJHBDMNFLC.OCCCBMACGKD.CBINCLPDCMI.Contains((uint)num))
			{
				DPAEGOPAPPI(JMIBAFKJDJF: true);
			}
		}
		else if (Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB is NIEPFPNHMBO nIEPFPNHMBO && nIEPFPNHMBO.CBINCLPDCMI.Contains((uint)num))
		{
			DPAEGOPAPPI(JMIBAFKJDJF: true);
		}
	}

	public void OAFJLFHLAHP()
	{
		DGGKOILCEBJ(1f);
		MEIADHMEBMP();
		OEBACFCGMDK();
		FFILDIEMKGM();
	}

	public void OAEMMLGAPFK()
	{
	}

	private float LADJCICKOEG(Material OLMDOLGNCOL, int LCHEENAAGGA)
	{
		return JCDJGMKHCPD.BHPDELIDIOP(OLMDOLGNCOL, LCHEENAAGGA);
	}

	public void MEIADHMEBMP()
	{
		FAODLEPDHAJ.Stop();
	}

	public void FNKEGAOPJHD(int LCHFINGILBK, int NBDFPGJJKDD)
	{
		int num = ELGKMKMIMJE();
		float iNINKAHFCEO = JCDJGMKHCPD.IPBGANNMLMA(LCHFINGILBK, num);
		AOICLNLPCCE(KMKOKFMJHAB, FLAKABEIHBB, iNINKAHFCEO, ref FJBGCMHLOGK);
		iNINKAHFCEO = JCDJGMKHCPD.EAMKFKPCEBC(NBDFPGJJKDD, LCHFINGILBK, num);
		AOICLNLPCCE(JOIEFCNHJHB, GIHOKBIOGIP, iNINKAHFCEO, ref CHPMNEJNFJK);
	}

	private void GDLIPJDGHHF()
	{
		int num = CBIJMMCFJHF.IHJPDFHFHHD;
		int pCCDFGIPOCB = CBIJMMCFJHF.BDILEKECPDO;
		if (num == 0)
		{
			PJHIGFHJHLN.gameObject.SetActive(value: false);
			CCIDCPIEBMN = false;
			return;
		}
		int num2 = EEJFDONKMDF(pCCDFGIPOCB, num);
		BPDNOJHOPEH();
		if (num2 == NKCDIMKGABE)
		{
			JDCANGFAEGE.sprite = APCFNMEIDEM.LJKFCBPIPDA("Icon_Steady_2");
			PJHIGFHJHLN.SetInteger(KOIDNIONGEE, PKHEBIPDCMA);
		}
		else if (num2 == HDEPGHKBJOL)
		{
			JDCANGFAEGE.sprite = APCFNMEIDEM.LJKFCBPIPDA("Icon_Steady_1");
			PJHIGFHJHLN.SetInteger(KOIDNIONGEE, KOIACEOLCID);
		}
		else if (num2 == AKBAIJLHFFK)
		{
			JDCANGFAEGE.sprite = APCFNMEIDEM.LJKFCBPIPDA("Icon_Steady_0");
			PJHIGFHJHLN.SetInteger(KOIDNIONGEE, ALAOKFEOMEN);
		}
		JAPICDNGMCA.text = pCCDFGIPOCB.ToString();
	}

	public void GONMDIAFIKN()
	{
		if (CBIJMMCFJHF == null)
		{
			return;
		}
		if (NKDGEHGECCP != null)
		{
			foreach (KeyValuePair<Graphic, Material> item in NKDGEHGECCP)
			{
				if (item.Key != null)
				{
					item.Key.material = item.Value;
				}
			}
		}
		OEBACFCGMDK();
		GDLIPJDGHHF();
	}

	private void Awake()
	{
		BBIOOMDFPIA = transform.GetComponent<CanvasGroup>();
		FAGHHFMMNLH();
	}

	[IteratorStateMachine(typeof(BEGAHBMBHOH))]
	private IEnumerator JJGPAJOBOAO()
	{
		//yield-return decompiler failed: Could not find currentField
		return new BEGAHBMBHOH(0)
		{
			_003C_003E4__this = this
		};
	}

	public void HPGLJLNDOGC(Material OLMDOLGNCOL, float ININKAHFCEO)
	{
		if (KPKPFICGJAI != null && KPKPFICGJAI.active && KPKPFICGJAI.IsPlaying())
		{
			ODFNNBFFBBF = DPHOJAAHEJL(IFJKBLPNOPK, FOJGNLDHLAA.Result);
			KPKPFICGJAI.Kill();
		}
		float num = DPHOJAAHEJL(IFJKBLPNOPK, FOJGNLDHLAA.Normal) - ININKAHFCEO;
		KKAOKOIPNEB(OLMDOLGNCOL, num + ODFNNBFFBBF, ININKAHFCEO, KPKPFICGJAI);
	}

	private void GCMJIICMOOP(Material OLMDOLGNCOL, FOJGNLDHLAA NCKJEFLCKJB)
	{
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xAE*/;
	}

	public void PKBKGFGNFBL(BHJKFCLIGPC DMLAAAJAFLL)
	{
		CBIJMMCFJHF = Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.FCEHIPINJJN(DMLAAAJAFLL.KKGEHCPMFDC.GPNEDNDNELJ);
		MLCBIPNBJLE(CBIJMMCFJHF);
		if (DMLAAAJAFLL.GDPFAFHJFJA(CBIJMMCFJHF.GPNEDNDNELJ, out var CBJNHMPKKCN))
		{
			int pBHBAJEGALE = (int)CBJNHMPKKCN.COCDDNACICJ;
			GPLJKHDICGP();
			LKGJHKFLMBG(pBHBAJEGALE, GNCHFNJNEJA: true);
		}
	}

	private void MDPHNIIDJPP(FEAOJHGABFL EFKLPICPEEE)
	{
		if (EFKLPICPEEE != null && KMDHINMCGBO != EFKLPICPEEE.BOLNHJPCGLC)
		{
			int num = ELGKMKMIMJE();
			float num2 = (float)EFKLPICPEEE.FNLEFMLEHNK / (float)num;
			float iMBDBDFDNLH = Mathf.Max(0f, num2 - 1f);
			if (num < EFKLPICPEEE.BOLNHJPCGLC)
			{
				CAGNOKPFPAH(IFJKBLPNOPK, FOJGNLDHLAA.Limit, iMBDBDFDNLH);
			}
			else if (num >= EFKLPICPEEE.BOLNHJPCGLC)
			{
				CAGNOKPFPAH(IFJKBLPNOPK, FOJGNLDHLAA.Limit, iMBDBDFDNLH);
			}
			KMDHINMCGBO = EFKLPICPEEE.BOLNHJPCGLC;
		}
	}

	public void GCOIBHGFMOC()
	{
		if ((bool)IBICKMOFPNK)
		{
			IBICKMOFPNK = null;
		}
		if ((bool)OLPPDJMHIJM)
		{
			Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(OLPPDJMHIJM);
		}
		if (NKDGEHGECCP != null)
		{
			NKDGEHGECCP.Clear();
		}
	}

	public void ACELMFBJKAL(Material OLMDOLGNCOL = null)
	{
		GCADHGAEDKF CS_0024_003C_003E8__locals12 = new GCADHGAEDKF();
		CS_0024_003C_003E8__locals12._003C_003E4__this = this;
		CS_0024_003C_003E8__locals12.bar = OLMDOLGNCOL;
		if (CS_0024_003C_003E8__locals12.bar == null)
		{
			CS_0024_003C_003E8__locals12.bar = IFJKBLPNOPK;
		}
		GCMJIICMOOP(CS_0024_003C_003E8__locals12.bar, FOJGNLDHLAA.Normal);
		JCDJGMKHCPD.OKBGKKEHCIA(IFJKBLPNOPK, JCDJGMKHCPD.FOKGLPDHEIB, Color.white);
		DOTween.To(() =>
		{
			/*Error: Stack underflow*/;
			_ = 8;
			/*Error: End of method reached without returning.*/;
		}, (int x) =>
		{
			CS_0024_003C_003E8__locals12._003C_003E4__this.CAGNOKPFPAH(CS_0024_003C_003E8__locals12.bar, FOJGNLDHLAA.Normal, x);
		}, 1, 0.2f).SetEase(Ease.Linear).OnComplete(() =>
		{
			JCDJGMKHCPD.OKBGKKEHCIA(CS_0024_003C_003E8__locals12._003C_003E4__this.IFJKBLPNOPK, JCDJGMKHCPD.FOKGLPDHEIB, CS_0024_003C_003E8__locals12._003C_003E4__this.MKNLOLHLGDL);
			Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.1f, (object o) =>
			{
				CS_0024_003C_003E8__locals12._003C_003E4__this.MGBLDKAINJN.color = CS_0024_003C_003E8__locals12._003C_003E4__this.MKNLOLHLGDL;
				CS_0024_003C_003E8__locals12._003C_003E4__this.CBKOANFPNHI(FMDHHEJLPML: true);
			});
		});
	}

	private void FLDOHCHBAJP(Material OLMDOLGNCOL, HCEOKBFIEBH EHOBLPENNHP)
	{
		JCDJGMKHCPD.HDKIFICMIKD(OLMDOLGNCOL, JCDJGMKHCPD.FPLMOBNONGG.get_Item(HCEOKBFIEBH.Normal));
		JCDJGMKHCPD.HDKIFICMIKD(OLMDOLGNCOL, JCDJGMKHCPD.FPLMOBNONGG.get_Item(HCEOKBFIEBH.Boss));
		JCDJGMKHCPD.HDKIFICMIKD(OLMDOLGNCOL, JCDJGMKHCPD.FPLMOBNONGG.get_Item(HCEOKBFIEBH.Difficult));
		JCDJGMKHCPD.NJKFMGEGGHO(OLMDOLGNCOL, JCDJGMKHCPD.FPLMOBNONGG.get_Item(EHOBLPENNHP));
	}

	public void CBKOANFPNHI(bool FMDHHEJLPML)
	{
		if (EKIPLJCOAKF)
		{
			return;
		}
		DissolveMaterial.SetFloat(JOHKBFMDKME, 0f);
		if (FMDHHEJLPML)
		{
			EKIPLJCOAKF = true;
			Graphic[] componentsInChildren = GetComponentsInChildren<Graphic>();
			if (NKDGEHGECCP == null)
			{
				NKDGEHGECCP = new Dictionary<Graphic, Material>(componentsInChildren.Length);
			}
			else
			{
				NKDGEHGECCP.Clear();
			}
			Graphic[] array = componentsInChildren;
			foreach (Graphic graphic in array)
			{
				if (graphic != null && graphic.gameObject.GetComponent<ParticleSystem>() == null)
				{
					NKDGEHGECCP.Add(graphic, graphic.material);
					graphic.material = DissolveMaterial;
				}
			}
			NHMPPLPFFNO = 0;
			GameRoot.Instance.StartCoroutine(JJGPAJOBOAO());
		}
		else
		{
			Graphic[] array = GetComponentsInChildren<Graphic>();
			for (int i = 0; i < array.Length; i++)
			{
				array[i].material = null;
			}
		}
	}

	public void DGGKOILCEBJ(float NCAKKBGLALN)
	{
		if (OEAAHDCMOLC())
		{
			BBIOOMDFPIA.alpha = 0.25f;
		}
		else
		{
			BBIOOMDFPIA.alpha = NCAKKBGLALN;
		}
	}

	public void MHCBHMHCEJC(string LOFOELMBDBM)
	{
		transform.name = LOFOELMBDBM;
	}

	public void LPGHBBNLIFA()
	{
		IEGIDPNGJOF();
	}

	public void FAGHHFMMNLH()
	{
		LuaBindingNew component = GetComponent<LuaBindingNew>();
		m_Root = component.GMBACJEEACH<Transform>("mRoot");
		MGBLDKAINJN = component.GMBACJEEACH<RawImage>("mGrpImgHPBar");
		MGBLDKAINJN.gameObject.SetActive(value: true);
		DKOPCALFEEK = component.GMBACJEEACH<RawImage>("mGrpImgShieldBar");
		CDHDDDCMFDO = component.GMBACJEEACH<RawImage>("mGrpImgVirtualShieldBar");
		CPJGEFCCHKI = component.GMBACJEEACH<Text>("mTargetName");
		JDFKBAHBJFH = component.GMBACJEEACH<Transform>("mTransShieldRoot");
		GAPOGFEECKM = component.GMBACJEEACH<Image>("SMShield");
		ABMFNCLNJAP = component.GMBACJEEACH<Image>("SMShieldResualt");
		NKKKNNIDJIG = component.GMBACJEEACH<Image>("SMShieldLight");
		Transform transform = component.GMBACJEEACH<Transform>("mKillSign");
		if (transform != null)
		{
			transform.gameObject.SetActive(value: false);
		}
		TransCriSign = component.GMBACJEEACH<Transform>("mTransCriSign");
		OBJDKGMCHEC = component.GMBACJEEACH<Transform>("mTransTipNode");
		HIDBPBLJEPI = component.GMBACJEEACH<Transform>("mTransNewSuppressNow");
		JDCANGFAEGE = component.GMBACJEEACH<Image>("mImgNewSuppressNow");
		JAPICDNGMCA = component.GMBACJEEACH<Text>("mTxtNewSuppressNow");
		PJHIGFHJHLN = component.GMBACJEEACH<Animator>("mAnimatorNewSuppress");
		PJHIGFHJHLN.keepAnimatorControllerStateOnDisable = true;
		IODMPPLAAGM = component.GMBACJEEACH<Transform>("mImgCoverNewSuppressNow");
		IODMPPLAAGM.gameObject.SetActive(value: false);
		FAODLEPDHAJ = component.GMBACJEEACH<Animation>("mAnimationNewSuppressNow");
		NCFKJLMPPHM = component.GMBACJEEACH<Text>("mTextHpNum");
		OEKBJBMFHHH = component.GMBACJEEACH<Text>("mTextHpPer");
		Transform transform2 = component.GMBACJEEACH<Transform>("m_LineList1");
		LineList.Add(transform2.gameObject);
		Transform transform3 = component.GMBACJEEACH<Transform>("m_LineList2");
		LineList.Add(transform3.gameObject);
		Transform transform4 = component.GMBACJEEACH<Transform>("m_LineList3");
		LineList.Add(transform4.gameObject);
		Transform transform5 = component.GMBACJEEACH<Transform>("m_LineList4");
		LineList.Add(transform5.gameObject);
		if (OLPPDJMHIJM == null)
		{
			OLPPDJMHIJM = Singleton<JIHMNDGPNMF>.Instance.FEFGPJKFHJM("HUDNameplate.prefab", MOAEJIFDJCF: false);
		}
		if (IBICKMOFPNK == null)
		{
			IBICKMOFPNK = OLPPDJMHIJM.GetComponent<Nameplate>();
		}
	}

	public void MJKMGPHLLMF(int PCCDFGIPOCB, int NDLMLAFKFII, bool GMFHBPGCDKC = false, int PFOFDJHFBLE = 0)
	{
		if (!CCIDCPIEBMN)
		{
			return;
		}
		BPDNOJHOPEH();
		if (PFOFDJHFBLE != 0)
		{
			int num = EEJFDONKMDF(PCCDFGIPOCB, CBIJMMCFJHF.IHJPDFHFHHD);
			if (num == NKCDIMKGABE)
			{
				JDCANGFAEGE.sprite = APCFNMEIDEM.LJKFCBPIPDA("Icon_Steady_2");
				PJHIGFHJHLN.SetInteger(KOIDNIONGEE, PKHEBIPDCMA);
			}
			else if (num == HDEPGHKBJOL)
			{
				JDCANGFAEGE.sprite = APCFNMEIDEM.LJKFCBPIPDA("Icon_Steady_1");
				PJHIGFHJHLN.SetInteger(KOIDNIONGEE, KOIACEOLCID);
			}
			else if (num == AKBAIJLHFFK)
			{
				JDCANGFAEGE.sprite = APCFNMEIDEM.LJKFCBPIPDA("Icon_Steady_0");
				PJHIGFHJHLN.SetInteger(KOIDNIONGEE, ALAOKFEOMEN);
			}
			JAPICDNGMCA.text = $"{PCCDFGIPOCB}";
		}
		if (PCCDFGIPOCB == 0)
		{
			PJHIGFHJHLN.SetBool(PODIBHMCHPN, value: true);
		}
	}

	public void IHLANAMBBKM(int JFDBEBMJNEE)
	{
	}

	private void BNCMCBBEFOL(SmoothMask OLMDOLGNCOL, SmoothMask DNEGOHNBBAO, float ININKAHFCEO)
	{
		MLPDLKPKIBO CS_0024_003C_003E8__locals15 = new MLPDLKPKIBO();
		CS_0024_003C_003E8__locals15.bar = OLMDOLGNCOL;
		CS_0024_003C_003E8__locals15.reduceBar = DNEGOHNBBAO;
		CS_0024_003C_003E8__locals15._003C_003E4__this = this;
		float duration = Mathf.Abs(ININKAHFCEO - CS_0024_003C_003E8__locals15.reduceBar.FillAmount) * (100f / (float)m_FillSpeed);
		DOTween.To(() => CS_0024_003C_003E8__locals15.bar.FillAmount, (float x) =>
		{
			CS_0024_003C_003E8__locals15.bar.FillAmount = x;
		}, ININKAHFCEO, m_ReduceTime).SetEase(Ease.Linear);
		CS_0024_003C_003E8__locals15.reduceBar.gameObject.SetActive(value: true);
		KPKPFICGJAI = DOTween.To(() => CS_0024_003C_003E8__locals15.reduceBar.FillAmount, (float x) =>
		{
			CS_0024_003C_003E8__locals15.reduceBar.FillAmount = x;
		}, ININKAHFCEO, duration).SetEase(m_Anim);
		KPKPFICGJAI.Play();
		KPKPFICGJAI.OnComplete(() =>
		{
			CS_0024_003C_003E8__locals15.reduceBar.gameObject.SetActive(value: false);
			if (CS_0024_003C_003E8__locals15._003C_003E4__this.EDOCDGDLHCF.Count > 0)
			{
				float iNINKAHFCEO = CS_0024_003C_003E8__locals15._003C_003E4__this.EDOCDGDLHCF.Dequeue();
				CS_0024_003C_003E8__locals15._003C_003E4__this.BNCMCBBEFOL(CS_0024_003C_003E8__locals15.bar, CS_0024_003C_003E8__locals15.reduceBar, iNINKAHFCEO);
			}
		});
	}

	public void FANJFGBMDJN(Camera NKAPEHMHMDB, bool AMFOGCOALCN)
	{
		float num;
		if (!AMFOGCOALCN)
		{
			num = 1.6f;
			transform.localScale = Vector3.one * num;
			return;
		}
		float num2 = Math.Abs(1.5f - NKAPEHMHMDB.transform.position.y);
		if (num2 < 1f)
		{
			num2 = 1f;
		}
		num = 12f / num2;
		if ((double)num > 1.6)
		{
			num = 1.6f;
		}
		transform.localScale = Vector3.one * num;
	}

	public void OFIPJGGIFPL(bool JMIBAFKJDJF)
	{
	}

	private void BPDNOJHOPEH()
	{
		PJHIGFHJHLN.SetBool(PODIBHMCHPN, value: false);
		PJHIGFHJHLN.SetInteger(FODBFLEDPEK, IBKADHEOJAP);
		PJHIGFHJHLN.SetInteger(NLPDDLAEGBB, IBKADHEOJAP);
		PJHIGFHJHLN.SetInteger(FODBFLEDPEK, NCNHBDBHCCL);
		PJHIGFHJHLN.SetInteger(NLPDDLAEGBB, NCNHBDBHCCL);
	}

	public void KGOPGBGLAAM(int KDOEMGEJCFP)
	{
		int num = ELGKMKMIMJE();
		float iNINKAHFCEO = (float)KDOEMGEJCFP * 1f / (float)num;
		HPGLJLNDOGC(IFJKBLPNOPK, iNINKAHFCEO);
		GEPIGPAMOHC(KDOEMGEJCFP);
	}

	private void CAGNOKPFPAH(Material OLMDOLGNCOL, FOJGNLDHLAA NCKJEFLCKJB, float IMBDBDFDNLH)
	{
		if (OLMDOLGNCOL == IFJKBLPNOPK && NCFKJLMPPHM.gameObject.activeSelf && NCKJEFLCKJB != FOJGNLDHLAA.IsHitting)
		{
			if (KMDHINMCGBO > LKPKEOCIFAI.NFHGNKKDPII.BFJGPKBDOOJ)
			{
				float num = Nameplate.AGECLPLPMHI(KMDHINMCGBO, IMBDBDFDNLH);
				int num2 = Mathf.CeilToInt(num);
				if (NCKJEFLCKJB == FOJGNLDHLAA.Normal)
				{
					if (num2 <= 1)
					{
						NCFKJLMPPHM.text = "";
					}
					else
					{
						NCFKJLMPPHM.text = "x" + num2;
					}
					PJPANBCPEFE(num2);
				}
				HNGCFMPDNJF(OLMDOLGNCOL, JCDJGMKHCPD.GNIHDIHGNPK.get_Item(NCKJEFLCKJB), num);
			}
			else
			{
				NCFKJLMPPHM.text = "";
				HNGCFMPDNJF(OLMDOLGNCOL, JCDJGMKHCPD.GNIHDIHGNPK.get_Item(NCKJEFLCKJB), IMBDBDFDNLH);
			}
		}
		else
		{
			HNGCFMPDNJF(OLMDOLGNCOL, JCDJGMKHCPD.GNIHDIHGNPK.get_Item(NCKJEFLCKJB), IMBDBDFDNLH);
		}
	}

	public void AOICLNLPCCE(Tweener EMGHKJGHGNK, Material OLMDOLGNCOL, float ININKAHFCEO, ref float CCDKLNJCLGA)
	{
		if (EMGHKJGHGNK != null && EMGHKJGHGNK.active && EMGHKJGHGNK.IsPlaying())
		{
			CCDKLNJCLGA = DPHOJAAHEJL(OLMDOLGNCOL, FOJGNLDHLAA.Result);
			EMGHKJGHGNK.Kill();
		}
		float num = DPHOJAAHEJL(OLMDOLGNCOL, FOJGNLDHLAA.Normal) - ININKAHFCEO;
		KKAOKOIPNEB(OLMDOLGNCOL, num + CCDKLNJCLGA, ININKAHFCEO, EMGHKJGHGNK);
	}

	public void DPAEGOPAPPI(bool JMIBAFKJDJF)
	{
		TransCriSign.gameObject.SetActive(JMIBAFKJDJF);
	}

	private int EEJFDONKMDF(int PCCDFGIPOCB, int BLHIFNLLDDI)
	{
		if (PCCDFGIPOCB == BLHIFNLLDDI)
		{
			return NKCDIMKGABE;
		}
		if (PCCDFGIPOCB == 0)
		{
			return AKBAIJLHFFK;
		}
		return HDEPGHKBJOL;
	}

	private bool OEAAHDCMOLC()
	{
		StageSide stageSide = Singleton<OGNDAJIEOHA>.Instance.GBMIEDHBDOM;
		if (CBIJMMCFJHF != null && stageSide == Singleton<OGNDAJIEOHA>.Instance.PLPMIMIMGCB && stageSide == CBIJMMCFJHF.HPMLIOLJFFH && !CBIJMMCFJHF.OHAAPMNAEPF)
		{
			return true;
		}
		return false;
	}

	public void CPHMDFPBDBI(int DFEOLOMNKLF, FEAOJHGABFL IOJPEFJHEJM)
	{
		int num = Math.Max(IOJPEFJHEJM.BOLNHJPCGLC, IOJPEFJHEJM.BOLNHJPCGLC);
		float iNINKAHFCEO = (float)DFEOLOMNKLF * 1f / (float)num;
		HPGLJLNDOGC(IFJKBLPNOPK, iNINKAHFCEO);
	}

	private void HNGCFMPDNJF(Material OLMDOLGNCOL, int LCHEENAAGGA, float IMBDBDFDNLH)
	{
		JCDJGMKHCPD.LCADCPBFPPK(OLMDOLGNCOL, LCHEENAAGGA, IMBDBDFDNLH);
	}

	private unsafe void HNGCFMPDNJF(SmoothMask OLMDOLGNCOL, float IMBDBDFDNLH)
	{
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = *(int*)(nint)/*Error near IL_0003: Stack underflow*/;
	}

	private void PJPANBCPEFE(int MOOIAKONNFG)
	{
		MOOIAKONNFG = Mathf.Max(MOOIAKONNFG - 2, 0);
		string text = JCDJGMKHCPD.GKEEINIMGEP(MOOIAKONNFG);
		ColorUtility.TryParseHtmlString("#" + text, out var color);
		JCDJGMKHCPD.OKBGKKEHCIA(IFJKBLPNOPK, JCDJGMKHCPD.FOKGLPDHEIB, color);
		string text2 = JCDJGMKHCPD.GKEEINIMGEP(MOOIAKONNFG + 1);
		ColorUtility.TryParseHtmlString("#" + text2, out var color2);
		JCDJGMKHCPD.OKBGKKEHCIA(IFJKBLPNOPK, JCDJGMKHCPD.JHCPAAEKPLL, color2);
	}

	public void MLCBIPNBJLE(GEDOJPFMCMG IEELGIJIDAL)
	{
		OFIPJGGIFPL(JMIBAFKJDJF: false);
		IEGIDPNGJOF();
		CBIJMMCFJHF = IEELGIJIDAL;
		if (CBIJMMCFJHF is HPHKNEEAIHA { HHKDFLPHHAJ: not null } hPHKNEEAIHA && hPHKNEEAIHA.HHKDFLPHHAJ.IILPPJKCLIO == 3)
		{
			NCFKJLMPPHM.gameObject.SetActive(value: true);
			OEKBJBMFHHH.gameObject.SetActive(value: true);
		}
		else
		{
			NCFKJLMPPHM.gameObject.SetActive(value: false);
			OEKBJBMFHHH.gameObject.SetActive(value: false);
		}
		KMDHINMCGBO = ELGKMKMIMJE();
		GDLIPJDGHHF();
		enemyData = LKPKEOCIFAI.BFMCMPGPCLP.GetDataById(CBIJMMCFJHF.MCGAGLHLLPG, ignoreEmpty: true);
		OEBACFCGMDK();
		OENJGOMDGGL(CBIJMMCFJHF.HPMLIOLJFFH);
		OMLNKICEMJG(CBIJMMCFJHF as FEAOJHGABFL);
		KLGBFGPAIBB.FDCHEKJPFDJ(CBIJMMCFJHF);
		CPJGEFCCHKI.text = KLGBFGPAIBB.MOLMKCBPIAH;
		GPLJKHDICGP();
	}

	private int ELGKMKMIMJE()
	{
		return CBIJMMCFJHF.JMJGDAGECHD(DevelopProperty.MaxHp, GMBJCDEDILC: true);
	}

	private float DPHOJAAHEJL(Material OLMDOLGNCOL, FOJGNLDHLAA NCKJEFLCKJB)
	{
		float num = LADJCICKOEG(OLMDOLGNCOL, JCDJGMKHCPD.GNIHDIHGNPK.get_Item(NCKJEFLCKJB));
		if (OLMDOLGNCOL == IFJKBLPNOPK && NCFKJLMPPHM.gameObject.activeSelf && NCKJEFLCKJB != FOJGNLDHLAA.IsHitting && KMDHINMCGBO > LKPKEOCIFAI.NFHGNKKDPII.BFJGPKBDOOJ)
		{
			return Nameplate.GEPOBCMIOFA(KMDHINMCGBO, num);
		}
		return num;
	}
}
