using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using GF2.Data;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class HUDNameplate : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class DBDNBAABEOB
	{
		public SmoothMask reduceBar;

		public HUDNameplate _003C_003E4__this;

		public SmoothMask bar;

		public Image reduceBarImg;

		internal float OMOGLCMGIKI()
		{
			return reduceBar.FillAmount;
		}

		public DBDNBAABEOB()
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
			reduceBar.FillAmount = x;
		}

		internal void BPKJLMDHOPO()
		{
			reduceBar.gameObject.SetActive(value: false);
			if (_003C_003E4__this.EDOCDGDLHCF.Count > 0)
			{
				float iNINKAHFCEO = _003C_003E4__this.EDOCDGDLHCF.Dequeue();
				_003C_003E4__this.BNCMCBBEFOL(bar, reduceBar, reduceBarImg, iNINKAHFCEO);
			}
		}
	}

	[CompilerGenerated]
	private sealed class GEPBCAOBOMN
	{
		public SmoothMask bar;

		public SmoothMask increaseBar;

		internal void EHBFJJMEDBK(float x)
		{
			bar.FillAmount = x;
		}

		public GEPBCAOBOMN()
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

		internal void BEEFIJGEIGJ()
		{
			increaseBar.gameObject.SetActive(value: false);
		}

		internal float NMBFBHOMAPM()
		{
			return bar.FillAmount;
		}
	}

	[CompilerGenerated]
	private sealed class DPGKMBDIFBN : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public HUDNameplate _003C_003E4__this;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xBD*/;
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
				/*Error near IL_0002: Unknown opcode: 0xBD*/;
			}
		}

		[DebuggerHidden]
		public DPGKMBDIFBN(int _003C_003E1__state)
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
			HUDNameplate hUDNameplate = _003C_003E4__this;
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
			if (hUDNameplate.NHMPPLPFFNO <= hUDNameplate.DissolveFrameCount)
			{
				hUDNameplate.NHMPPLPFFNO++;
				hUDNameplate.DissolveMaterial.SetFloat(JOHKBFMDKME, (float)hUDNameplate.NHMPPLPFFNO * 1f / (float)hUDNameplate.DissolveFrameCount);
				Graphic[] mKKCIKNJJNB = hUDNameplate.MKKCIKNJJNB;
				foreach (Graphic graphic in mKKCIKNJJNB)
				{
					if (graphic != null)
					{
						graphic.SetAllDirty();
					}
				}
				_003C_003E2__current = new WaitForEndOfFrame();
				_003C_003E1__state = 1;
				return true;
			}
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
	private sealed class ANGPNINOCCG
	{
		public Image bar;

		public Image increaseBar;

		internal void PNEHNMFILIK()
		{
			increaseBar.gameObject.SetActive(value: false);
		}

		public ANGPNINOCCG()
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

		internal void JFGGBPMJJHG(float x)
		{
			bar.fillAmount = x;
		}

		internal float KDAPLCDKFCJ()
		{
			return bar.fillAmount;
		}
	}

	[CompilerGenerated]
	private sealed class GOAHPPLHONJ
	{
		public Image reduceBar;

		internal void ALNFKMODDAF()
		{
			reduceBar.gameObject.SetActive(value: false);
		}

		public GOAHPPLHONJ()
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

		internal void BFEHNPBBJNN(float x)
		{
			reduceBar.fillAmount = x;
		}

		internal float CDALIJIMFFA()
		{
			return reduceBar.fillAmount;
		}
	}

	protected Transform EANLGNOHIBE;

	protected GameObject ENDFNLAFBJB;

	protected GameObject OPDMLICAIHL;

	protected GameObject EBBMJDJGCFG;

	public Transform m_InSceneNodeTrans;

	private Transform ELAGMPENKJM;

	private Transform FCIIDCAGADE;

	private Transform FCOOJJACBKH;

	public Transform mKillSign;

	private Transform PEDMEPMEKOO;

	private Transform PJKPAGNDABJ;

	private Transform PNEMNFACADC;

	private Transform LGJPIJNDNEE;

	private SmoothMask PBCGCKFOLIC;

	private SmoothMask GHPBMJBFFAN;

	private SmoothMask NNKEOEBABPC;

	private SmoothMask ABDMGAJGFPP;

	private Transform IOCMCKGFPOC;

	private Transform EJALOOCMLMD;

	private Text HEKKHOILICA;

	private Transform PPACEKBAMFG;

	private Text IOPNJIBCHHA;

	private Transform JLILBCAMBIM;

	private Animator EOBHELMIIEL;

	private Transform NPBCHMDLALD;

	private CanvasGroup LCIKCAPNAHD;

	private Transform CMCOGCOAPAM;

	private Image ODPBDGPMOAN;

	private Image KCLODALOOOP;

	private Image MJHJIHDEGLK;

	private Image DKODILMKKGB;

	private Image PHFBMPCOJCB;

	private SmoothMask EMBPKLCJFLE;

	private SmoothMask JJEMGKAAFEK;

	private SmoothMask ACPKDKFLANN;

	protected GameObject OILHBIFOOCB;

	protected GameObject BLDEGFDNLKH;

	protected GameObject DBKIJCBPJAL;

	protected Image NNKCPHNPPCD;

	protected Image AIONJILHIAE;

	protected Image DECNBNIDFNO;

	protected Image BFNNGDBEKBB;

	protected Image JECNPHFCBEF;

	protected Image AJGIBCCPCEP;

	protected Image GAOFBMCPIFM;

	protected Image AIOAACOAGMO;

	protected Image ADDLJCKIDLK;

	protected Image HPPAEJNCGPK;

	protected Image GEHIAPEMAHH;

	protected Image EJEJBEOGKFA;

	protected Image HHDNDMELPMK;

	protected Image JGJGDLMABAF;

	protected Image PIJBEPDOABI;

	[SerializeField]
	public AnimationCurve m_Anim;

	[SerializeField]
	public int m_FillSpeed = 80;

	[SerializeField]
	public float m_ReduceTime = 0.15f;

	private List<GameObject> PDKPGOIGJNG = new List<GameObject>(5);

	private Animator OKFLJFIDGIM;

	private CanvasGroup BBIOOMDFPIA;

	private int NHMPPLPFFNO;

	private static int JOHKBFMDKME = Shader.PropertyToID("_DissolveLerp");

	public PJMEFLLGFDF state;

	private List<GameObject> OGCGMIFHPBP = new List<GameObject>();

	private HLKACLLOALA OKADCKGBFCK;

	[SerializeField]
	protected Material DissolveMaterial;

	[SerializeField]
	protected int DissolveFrameCount;

	private CanvasGroup HOBLNJJHJKP;

	private CanvasGroup IPMCJEJHIMN;

	public KIGIFPPMDJM enemyData;

	public LPFKNBIDLKJ robotEnemyData;

	public readonly string[] HPColors = new string[4] { "5fc8e3", "dc5a22", "d6a738", "9ac24b" };

	private string[] ODPFLIDEAFC = new string[5] { "Icon_SimcombatGold_Enemy_1", "Icon_SimcombatGold_Enemy_2", "Icon_SimcombatGold_Enemy_3", "Icon_SimcombatGold_Enemy_4", "Icon_SimcombatGold_Enemy_5" };

	private AJKNCHEJGEA LJNHMNBLOGC;

	[NonSerialized]
	public int tempSuppressValue;

	private int KMDHINMCGBO;

	private int AFENFIECNCO;

	private int DLINJJLCHHP;

	private int GIFKONJBJOP;

	private List<Transform> LNCIAFIKBMJ = new List<Transform>(4);

	private int FBBAGCCCEKN;

	private bool CBHLHPJLLJI;

	private int MMNFKEOKCEH;

	private bool OKHKJNDNEID;

	private JNPLIJFMHMB HKBPHFMPNKJ = JNPLIJFMHMB.eEmbattle;

	private EMNADILLNLD[] AOFIJMPBENJ;

	private EMNADILLNLD[] EHKPJODLLHI;

	private List<GameObject> OPMHNJLAHGH = new List<GameObject>();

	private Dictionary<int, GameObject> GMBBCNOGNDH = new Dictionary<int, GameObject>();

	private List<int> OOHHBOOEFGD = new List<int>();

	private List<int> LKMAFBGNCGK = new List<int>();

	private List<int> LKHGPECLIHD = new List<int>();

	private Dictionary<int, PNJBKICKDLH> MPIJMJPPAIG = new Dictionary<int, PNJBKICKDLH>();

	private Transform OEBAPHBKKLG;

	private Image FMFMDCJPIPE;

	private Tweener KPKPFICGJAI;

	private Tweener KMKOKFMJHAB;

	private Queue<float> EDOCDGDLHCF = new Queue<float>();

	private Queue<float> HGMJFEPGBOB = new Queue<float>();

	private int PDDNNIFGGOF = 1;

	private bool PIIBKCOIONI = true;

	private Vector3 OKDGOALJIMJ;

	private List<FPJOLKOMCBK> CONPIGNMEDN;

	private bool PJNEOMIAOBP = true;

	private bool GKFKMNAMOAL;

	private Vector3 LCKBLJEHGAH;

	private Vector3 EOLCMEAGAII;

	private Vector3 OIBGPPKMEND;

	private Graphic[] MKKCIKNJJNB;

	private List<FPJOLKOMCBK> EIKLDCDPLAG
	{
		get
		{
			if (CONPIGNMEDN == null)
			{
				CONPIGNMEDN = new List<FPJOLKOMCBK>();
			}
			return CONPIGNMEDN;
		}
	}

	public void IPAEBGPDJMH(float ADJPNLHAAGF)
	{
		HNGCFMPDNJF(EMBPKLCJFLE, ADJPNLHAAGF);
		HNGCFMPDNJF(ACPKDKFLANN, 0f);
		ACPKDKFLANN.gameObject.SetActive(value: false);
	}

	public void BGFFDFOGOMN(int IMBDBDFDNLH)
	{
	}

	public void ECDABNCMNAP(int DFEOLOMNKLF, int KOALGAPPHMK, LGKCHFJHBCM PLDNADKNAIA, HOOKCBGHHLC LKALAAJENMF)
	{
	}

	private void OnDestroy()
	{
		for (int num = OGCGMIFHPBP.Count - 1; num > -1; num--)
		{
			GameObject gameObject = OGCGMIFHPBP.get_Item(num);
			if (gameObject != null)
			{
				Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(gameObject);
			}
		}
		OGCGMIFHPBP.Clear();
		for (int num2 = LNCIAFIKBMJ.Count - 1; num2 > -1; num2--)
		{
			Transform transform = LNCIAFIKBMJ.get_Item(num2);
			if ((bool)transform)
			{
				Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(transform.gameObject);
			}
		}
		LNCIAFIKBMJ.Clear();
		if ((bool)OILHBIFOOCB)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(OILHBIFOOCB);
		}
		OILHBIFOOCB = null;
		if ((bool)BLDEGFDNLKH)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(BLDEGFDNLKH);
		}
		BLDEGFDNLKH = null;
		if ((bool)DBKIJCBPJAL)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(DBKIJCBPJAL);
		}
		DBKIJCBPJAL = null;
		EIKLDCDPLAG.Clear();
		CONPIGNMEDN = null;
	}

	public void OMLNKICEMJG(FEAOJHGABFL EFKLPICPEEE)
	{
		_ = (float)EFKLPICPEEE.FNLEFMLEHNK / (float)EFKLPICPEEE.BOLNHJPCGLC;
		MDPHNIIDJPP(EFKLPICPEEE);
		AMGDDDNCKCA(EFKLPICPEEE);
	}

	private void DEGHKIPLCEH()
	{
		if (OKADCKGBFCK.KCDNHHPGFJC(DevelopProperty.MaxPotential) <= 0)
		{
			return;
		}
		PPACEKBAMFG.gameObject.SetActive(value: true);
		for (int i = 0; i < PDKPGOIGJNG.Count; i++)
		{
			PDKPGOIGJNG.get_Item(i).SetActive(value: true);
			Transform transform = PDKPGOIGJNG.get_Item(i).GetComponent<LuaBindingNew>().GMBACJEEACH<Transform>("mTransDeep");
			if (i < OKADCKGBFCK.KCDNHHPGFJC(DevelopProperty.Potential))
			{
				transform.gameObject.SetActive(value: true);
			}
			else
			{
				transform.gameObject.SetActive(value: false);
			}
		}
	}

	public void OMCGNPHNLIK(BDMBBEEBBJP PLJIMODMACH, int MNMPFGBEPLO, int CDNPBBCEPAO)
	{
		MLCBIPNBJLE(new AGMPMJJAINI(PLJIMODMACH));
		OENJGOMDGGL(OKADCKGBFCK.HPMLIOLJFFH, LKPKEOCIFAI.NFHGNKKDPII.HGAHFLMPLNO);
		float num = OKADCKGBFCK.KCDNHHPGFJC(DevelopProperty.Hp);
		int num2 = OKADCKGBFCK.KCDNHHPGFJC(DevelopProperty.MaxHp);
		IPAEBGPDJMH((num + (float)MNMPFGBEPLO) / (float)num2);
		int num3 = OKADCKGBFCK.KCDNHHPGFJC(DevelopProperty.WillValue);
		int nDLMLAFKFII = OKADCKGBFCK.KCDNHHPGFJC(DevelopProperty.MaxWillValue);
		MJKMGPHLLMF(num3 + CDNPBBCEPAO, nDLMLAFKFII);
	}

	public void FDCHEKJPFDJ(HCMEGELGGDA IOJPEFJHEJM)
	{
		OKADCKGBFCK.FDCHEKJPFDJ(IOJPEFJHEJM);
	}

	public void JADHGNPGCKM()
	{
		EOBHELMIIEL.SetInteger("NameplateSwitch", 2);
	}

	public void CBKOANFPNHI(bool FMDHHEJLPML)
	{
		DissolveMaterial.SetFloat(JOHKBFMDKME, 0f);
		if (FMDHHEJLPML)
		{
			MKKCIKNJJNB = GetComponentsInChildren<Graphic>();
			Graphic[] mKKCIKNJJNB = MKKCIKNJJNB;
			for (int i = 0; i < mKKCIKNJJNB.Length; i++)
			{
				mKKCIKNJJNB[i].material = DissolveMaterial;
			}
			NHMPPLPFFNO = 0;
			GameRoot.Instance.StartCoroutine(JJGPAJOBOAO());
		}
		else
		{
			Graphic[] mKKCIKNJJNB = GetComponentsInChildren<Graphic>();
			for (int i = 0; i < mKKCIKNJJNB.Length; i++)
			{
				mKKCIKNJJNB[i].material = null;
			}
		}
	}

	public void DBAPFPGOACP(LGKCHFJHBCM PLDNADKNAIA)
	{
		int num = (int)PLDNADKNAIA.COCDDNACICJ;
		FCIIDCAGADE.gameObject.SetActive(num != 0);
	}

	public void PBPLEAIEFNO(float IGKKMECGIKH, float BCILGMAAHAO)
	{
		int num = Math.Max(OKADCKGBFCK.BOLNHJPCGLC, OKADCKGBFCK.KCDNHHPGFJC(DevelopProperty.MaxHp));
		float num2 = OKADCKGBFCK.GDINNFLFIBD;
		float num3 = 0f;
		float num4 = 0f;
		LGJPIJNDNEE.gameObject.SetActive(value: true);
		if (IGKKMECGIKH != 0f || BCILGMAAHAO != 0f)
		{
			if (IGKKMECGIKH != 0f)
			{
				num3 = num2;
				num4 = ((!(num2 - IGKKMECGIKH > 0f)) ? 0f : (num2 - IGKKMECGIKH));
			}
			else if (BCILGMAAHAO != 0f)
			{
				num3 = num2 + BCILGMAAHAO;
				num4 = num2;
			}
			NNKEOEBABPC.gameObject.SetActive(value: true);
		}
		else
		{
			num4 = num2;
			NNKEOEBABPC.gameObject.SetActive(value: false);
			if (num2 == 0f)
			{
				LGJPIJNDNEE.gameObject.SetActive(value: false);
			}
		}
		NNKEOEBABPC.FillAmount = num3 / (float)num;
		PBCGCKFOLIC.FillAmount = num4 / (float)num;
	}

	private void FDDGDLIEKEG()
	{
		int num = OKADCKGBFCK.KCDNHHPGFJC(DevelopProperty.MaxPotential);
		PPACEKBAMFG.gameObject.SetActive(num != 0);
		if (num <= PDKPGOIGJNG.Count)
		{
			return;
		}
		for (int i = 0; i < num; i++)
		{
			if (PDKPGOIGJNG.Count < i + 1)
			{
				if (i == 0)
				{
					PDKPGOIGJNG.Add(JLILBCAMBIM.gameObject);
				}
				else
				{
					PDKPGOIGJNG.Add(UnityEngine.Object.Instantiate(JLILBCAMBIM.gameObject, JLILBCAMBIM.parent, worldPositionStays: false));
				}
			}
		}
	}

	public void HPGLJLNDOGC(SmoothMask OLMDOLGNCOL, SmoothMask DNEGOHNBBAO, Image ANLMIIJOOHM, float ININKAHFCEO)
	{
		if (KPKPFICGJAI != null && KPKPFICGJAI.active && KPKPFICGJAI.IsPlaying())
		{
			if (!EDOCDGDLHCF.Contains(ININKAHFCEO))
			{
				EDOCDGDLHCF.Enqueue(ININKAHFCEO);
			}
		}
		else
		{
			BNCMCBBEFOL(OLMDOLGNCOL, DNEGOHNBBAO, ANLMIIJOOHM, ININKAHFCEO);
		}
	}

	private void ONLGFEMKDMC(Image JJBFCCLIDKJ, Image EICBBNEAHOJ, float LDHPBAIGAGN, float MKEMAJFGGCH)
	{
		JJBFCCLIDKJ.transform.gameObject.SetActive(value: true);
		RectTransform component = EICBBNEAHOJ.GetComponent<RectTransform>();
		float num = component.rect.width * LDHPBAIGAGN;
		float num2 = component.rect.width * EICBBNEAHOJ.fillAmount;
		RectTransform component2 = JJBFCCLIDKJ.GetComponent<RectTransform>();
		JJBFCCLIDKJ.fillAmount = 1f;
		component2.sizeDelta = new Vector2(num - num2, component2.sizeDelta.y);
		component2.anchoredPosition = new Vector2(num2 + MKEMAJFGGCH, 0f);
	}

	public List<FPJOLKOMCBK> EDMHONHEMPJ(IReadOnlyList<FPJOLKOMCBK> EJPEBFLLLEB)
	{
		EIKLDCDPLAG.Clear();
		for (int i = 0; i < EJPEBFLLLEB.Count; i++)
		{
			FPJOLKOMCBK fPJOLKOMCBK = EJPEBFLLLEB.get_Item(i);
			if (fPJOLKOMCBK.KGHCBLOMOJM != null && fPJOLKOMCBK.KGHCBLOMOJM.KKPPGNAGBME && !fPJOLKOMCBK.LADOMFNPHAO)
			{
				EIKLDCDPLAG.Add(EJPEBFLLLEB.get_Item(i));
			}
		}
		EIKLDCDPLAG.Reverse();
		while (EIKLDCDPLAG.Count > BNGMAKOMKFF.MGJINJMKOOC)
		{
			EIKLDCDPLAG.RemoveAt(BNGMAKOMKFF.MGJINJMKOOC);
		}
		return EIKLDCDPLAG;
	}

	private void MDPHNIIDJPP(FEAOJHGABFL EFKLPICPEEE)
	{
	}

	public bool KBHNNINKJLI()
	{
		if (DOIAAKIFOEE.BMMABFOLLPO == 0)
		{
			return false;
		}
		if (DOIAAKIFOEE.BMMABFOLLPO == 2)
		{
			return true;
		}
		if (DOIAAKIFOEE.BMMABFOLLPO == 1)
		{
			if (OKADCKGBFCK != null)
			{
				return OKADCKGBFCK.HPMLIOLJFFH == StageSide.Player2;
			}
			return true;
		}
		return false;
	}

	public void CGANCIBEJML(bool JMIBAFKJDJF)
	{
		if (PIIBKCOIONI != JMIBAFKJDJF)
		{
			PIIBKCOIONI = JMIBAFKJDJF;
			if (JMIBAFKJDJF)
			{
				m_InSceneNodeTrans.localPosition = OKDGOALJIMJ;
				IPMCJEJHIMN.alpha = 1f;
				HOBLNJJHJKP.alpha = 1f;
			}
			else
			{
				m_InSceneNodeTrans.localPosition = new Vector3(0f, -10000f, 0f);
				IPMCJEJHIMN.alpha = 0f;
				HOBLNJJHJKP.alpha = 0f;
			}
		}
		m_InSceneNodeTrans.gameObject.SetActive(JMIBAFKJDJF);
	}

	public void DFCKMKBPJIJ(uint IHCHOJFOAAJ)
	{
		if (Singleton<OGNDAJIEOHA>.Instance.PLIAKPIMEOB != null && Singleton<OGNDAJIEOHA>.Instance.PLIAKPIMEOB.PAPJDGEPNMB == 20)
		{
			OBNDPEFMLBD dataById = LKPKEOCIFAI.HJACKGNMAOD.GetDataById(Singleton<OGNDAJIEOHA>.Instance.PLIAKPIMEOB.IHCHOJFOAAJ);
			if (dataById.JBHBOPPCCAK.Count != 0 && !(OEBAPHBKKLG == null))
			{
				KHBOOABEOGJ dataById2 = LKPKEOCIFAI.OPLCJNEJGDI.GetDataById(dataById.JBHBOPPCCAK[0]);
				OEBAPHBKKLG.gameObject.SetActive(value: true);
				BMCGJDOPACL(dataById2.CEOICIIJGNG, 1, IHCHOJFOAAJ);
				BMCGJDOPACL(dataById2.FGJPLGAPHDM, 2, IHCHOJFOAAJ);
				BMCGJDOPACL(dataById2.ANFBEELJJLL, 3, IHCHOJFOAAJ);
				BMCGJDOPACL(dataById2.JIDIPGMLNNM, 4, IHCHOJFOAAJ);
				BMCGJDOPACL(dataById2.LBAMLKGMGGD, 5, IHCHOJFOAAJ);
			}
		}
	}

	public void CKOIIDKOMCM()
	{
		int num = OKADCKGBFCK.GDINNFLFIBD;
		int num2 = Math.Max(OKADCKGBFCK.BOLNHJPCGLC, OKADCKGBFCK.KCDNHHPGFJC(DevelopProperty.MaxHp));
		PBCGCKFOLIC.FillAmount = 1f * (float)num / (float)num2;
		if (num <= 0)
		{
			LGJPIJNDNEE.gameObject.SetActive(value: false);
		}
	}

	private void GDLNDENJHOM(string LOFOELMBDBM, GameObject OLFKOCIOJEB, GameObject NMMILDIJDLE, Image ALAAGJBFLJB, Image FIILFLEGILK, Image FONBPOMIDNN, Image JJBFCCLIDKJ, Image HFMMHFFDEOH, int OJAPNMDDBJM)
	{
		if (!OLFKOCIOJEB)
		{
			LuaBindingNew component = (OLFKOCIOJEB = UnityEngine.Object.Instantiate(Singleton<JIHMNDGPNMF>.Instance.JFEKMOCMPDN(LOFOELMBDBM, MOAEJIFDJCF: false), NMMILDIJDLE.transform, worldPositionStays: false)).GetComponent<LuaBindingNew>();
			ALAAGJBFLJB = component.GMBACJEEACH<Image>("mHPBgBar");
			FIILFLEGILK = component.GMBACJEEACH<Image>("mHPBar");
			FONBPOMIDNN = component.GMBACJEEACH<Image>("mHPResultBar");
			JJBFCCLIDKJ = component.GMBACJEEACH<Image>("mHPLightBar");
			ACPKDKFLANN = component.GMBACJEEACH<SmoothMask>("mHPLightMaskBar");
			JJEMGKAAFEK = component.GMBACJEEACH<SmoothMask>("mHPResultMaskBar");
			EMBPKLCJFLE = component.GMBACJEEACH<SmoothMask>("mHPMaskBar");
			HFMMHFFDEOH = FIILFLEGILK;
		}
		KCLODALOOOP = FIILFLEGILK;
		MJHJIHDEGLK = ALAAGJBFLJB;
		DKODILMKKGB = FONBPOMIDNN;
		PHFBMPCOJCB = JJBFCCLIDKJ;
		ODPBDGPMOAN = HFMMHFFDEOH;
		ENDFNLAFBJB.SetActive(OJAPNMDDBJM == 1);
		OPDMLICAIHL.SetActive(OJAPNMDDBJM == 2);
		EBBMJDJGCFG.SetActive(OJAPNMDDBJM == 3);
	}

	public void FFILDIEMKGM()
	{
	}

	public void MHCBHMHCEJC(string LOFOELMBDBM)
	{
		transform.name = LOFOELMBDBM;
	}

	private void NGBDIAILFMJ(List<int> HDDHOJDEMMN = null)
	{
		OOHHBOOEFGD.Clear();
		MPIJMJPPAIG.Clear();
		List<int> list;
		if (OKADCKGBFCK != null)
		{
			if (HDDHOJDEMMN != null)
			{
				list = HDDHOJDEMMN;
			}
			else
			{
				list = OKADCKGBFCK.EFGPFIDHMIO;
				if (OKADCKGBFCK.JFNKIECOFIL != null && OKADCKGBFCK.JFNKIECOFIL.Count > 0)
				{
					if (list == null)
					{
						list = OKADCKGBFCK.JFNKIECOFIL;
					}
					else
					{
						list.AddRange(OKADCKGBFCK.JFNKIECOFIL);
					}
				}
			}
		}
		else
		{
			list = HDDHOJDEMMN;
		}
		if (list == null || list.Count <= 0)
		{
			return;
		}
		foreach (int item in list)
		{
			OOHHBOOEFGD.Add(item);
			MPIJMJPPAIG.Add(item, PNJBKICKDLH.Orignal);
		}
	}

	public void FJKICOACDHB()
	{
		if (Singleton<OGNDAJIEOHA>.Instance != null && Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB != null)
		{
			if (Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB.BFNMHCFDELN == JNPLIJFMHMB.eEmbattle && HKBPHFMPNKJ == JNPLIJFMHMB.eStart)
			{
				FPNPPHIPMGF(JLDANEKNAAH: false, GJNONNLBMBE: true);
			}
			else if (HKBPHFMPNKJ == JNPLIJFMHMB.eStart && OKADCKGBFCK != null && OKADCKGBFCK.HPMLIOLJFFH == StageSide.Player1)
			{
				FPNPPHIPMGF(JLDANEKNAAH: false, GJNONNLBMBE: true);
			}
		}
	}

	public void FAGHHFMMNLH()
	{
		LuaBindingNew component = GetComponent<LuaBindingNew>();
		EANLGNOHIBE = component.GMBACJEEACH<Transform>("mRoot");
		Transform transform = component.GMBACJEEACH<Transform>("mGrpNormalNewHPBar");
		ENDFNLAFBJB = transform.gameObject;
		Transform transform2 = component.GMBACJEEACH<Transform>("mGrpDifficultNewHPBar");
		OPDMLICAIHL = transform2.gameObject;
		Transform transform3 = component.GMBACJEEACH<Transform>("mGrpBossNewHPBar");
		EBBMJDJGCFG = transform3.gameObject;
		m_InSceneNodeTrans = component.GMBACJEEACH<Transform>("mInSceneNodeTrans");
		ELAGMPENKJM = component.GMBACJEEACH<Transform>("mTipNode");
		FCIIDCAGADE = component.GMBACJEEACH<Transform>("mTransReduceHarm");
		FCOOJJACBKH = component.GMBACJEEACH<Transform>("mImgElement");
		mKillSign = component.GMBACJEEACH<Transform>("mKillSign");
		PEDMEPMEKOO = component.GMBACJEEACH<Transform>("mBuffsRoot");
		PJKPAGNDABJ = component.GMBACJEEACH<Transform>("mTransCriSign");
		PNEMNFACADC = component.GMBACJEEACH<Transform>("mTransSuppressRoot");
		LGJPIJNDNEE = component.GMBACJEEACH<Transform>("mShieldRoot");
		PBCGCKFOLIC = component.GMBACJEEACH<SmoothMask>("mSMShieldBar");
		GHPBMJBFFAN = component.GMBACJEEACH<SmoothMask>("mSMShieldReduceBar");
		NNKEOEBABPC = component.GMBACJEEACH<SmoothMask>("mSMShieldLightReduceBar");
		ABDMGAJGFPP = component.GMBACJEEACH<SmoothMask>("mSMShieldIncreaseBar");
		IOCMCKGFPOC = component.GMBACJEEACH<Transform>("mAniMaximumsSuppress");
		EJALOOCMLMD = component.GMBACJEEACH<Transform>("mNameplate");
		HEKKHOILICA = component.GMBACJEEACH<Text>("mTextName");
		PPACEKBAMFG = component.GMBACJEEACH<Transform>("mTransDeepBar");
		IOPNJIBCHHA = component.GMBACJEEACH<Text>("mTextSuppres");
		JLILBCAMBIM = component.GMBACJEEACH<Transform>("mTransDeepBarItem");
		EOBHELMIIEL = component.GMBACJEEACH<Animator>("mAnimator");
		NPBCHMDLALD = component.GMBACJEEACH<Transform>("mTransNameCon");
		LCIKCAPNAHD = component.GMBACJEEACH<CanvasGroup>("mRootCanvasGroup");
		OEBAPHBKKLG = component.GMBACJEEACH<Transform>("mTransGold");
		FMFMDCJPIPE = component.GMBACJEEACH<Image>("mIconGold");
		CMCOGCOAPAM = FCOOJJACBKH.GetComponent<ScrollListChild>().childItem;
	}

	public void BGFFDFOGOMN(float IMBDBDFDNLH)
	{
	}

	private void Awake()
	{
		FAGHHFMMNLH();
		BBIOOMDFPIA = EANLGNOHIBE.GetComponent<CanvasGroup>();
		HOBLNJJHJKP = ELAGMPENKJM.GetComponent<CanvasGroup>();
		OKFLJFIDGIM = transform.GetComponent<Animator>();
	}

	private unsafe void HNGCFMPDNJF(SmoothMask OLMDOLGNCOL, float IMBDBDFDNLH)
	{
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = *(int*)(nint)/*Error near IL_0003: Stack underflow*/;
	}

	private unsafe void PENBCHIKJOP(Image JJBFCCLIDKJ, Image EICBBNEAHOJ, float LDHPBAIGAGN, float MKEMAJFGGCH)
	{
		//IL_0060: Invalid comparison between Unknown and VT
		//IL_0003: Invalid comparison between Unknown and I4
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Invalid comparison between Unknown and I4
		//IL_005f->IL005f: Incompatible stack heights: 1 vs 0
		if (/*Error near IL_0002: Stack underflow*/ >= /*Error near IL_0002: Stack underflow*/)
		{
			if ((int)/*Error near IL_0005: Stack underflow*/ <= (int)checked((byte)/*Error near IL_0003: Stack underflow*/))
			{
				if (/*Error near IL_000a: Stack underflow*/ >= /*Error near IL_000a: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_000f: Stack underflow*/ != 0)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_0014: Stack underflow*/ == 0)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0016: Stack underflow*/ == /*Error near IL_0016: Stack underflow*/)
				{
					_ = 6 & -1;
					/*Error near IL_0019: Unknown opcode: 0xAA*/;
				}
				if ((int)/*Error near IL_0054: Stack underflow*/ != 0)
				{
					/*Error: Invalid branch target*/;
				}
				_003F val = /*Error near IL_0055: Stack underflow*/+ /*Error near IL_0055: Stack underflow*/;
				if (/*Error near IL_005a: Stack underflow*/ != val)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_005a: Metadata token must be either a methoddef, memberref or methodspec*/;
			}
			_ = /*Error near IL_003f: Stack underflow*/& /*Error near IL_003f: Stack underflow*/;
			/*Error near IL_003f: stloc 49 (out-of-bounds)*/;
			if (/*Error near IL_0043: Stack underflow*/ < /*Error near IL_0043: Stack underflow*/)
			{
				if (/*Error near IL_0045: Stack underflow*/ <= /*Error near IL_0045: Stack underflow*/)
				{
					if ((int)/*Error near IL_0048: Stack underflow*/ <= 5)
					{
						/*Error: Invalid branch target*/;
					}
					/*Error near IL_0048: Unknown opcode: 0xB2*/;
				}
				_ = 2;
				/*Error: End of method reached without returning.*/;
			}
			if (/*Error near IL_005e: Stack underflow*/ < /*Error near IL_005e: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = *(byte*)(nint)/*Error near IL_005f: Stack underflow*/;
		}
		Rect rect = default;
		if (Unsafe.As<_003F, UIntPtr>(ref /*Error near IL_0062: Stack underflow*/) >= Unsafe.As<Rect, UIntPtr>(ref rect))
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0062: Invalid branch target*/;
	}

	public void CPHMDFPBDBI(int DFEOLOMNKLF, FEAOJHGABFL IOJPEFJHEJM)
	{
		int num = GCCCOMFEONA(IOJPEFJHEJM.BOLNHJPCGLC, IOJPEFJHEJM.JMJGDAGECHD(DevelopProperty.MaxHp, GMBJCDEDILC: true));
		float iNINKAHFCEO = (float)DFEOLOMNKLF * 1f / (float)num;
		LFLFIBHDDKO(EMBPKLCJFLE, JJEMGKAAFEK, iNINKAHFCEO);
		DKODILMKKGB.color = new Color(1f, 1f, 1f);
	}

	public void MJKMGPHLLMF(int PCCDFGIPOCB, int NDLMLAFKFII, bool GMFHBPGCDKC = false, int PFOFDJHFBLE = 0)
	{
		IOPNJIBCHHA.text = $"{PCCDFGIPOCB}";
	}

	public void NBNMMOFBCDB()
	{
		EOBHELMIIEL.SetInteger("NameplateSwitch", 0);
	}

	private int GCCCOMFEONA(int KOALGAPPHMK, int FHIAAGBIFOL = 0)
	{
		if (FHIAAGBIFOL == 0)
		{
			FHIAAGBIFOL = OKADCKGBFCK.KCDNHHPGFJC(DevelopProperty.MaxHp, GMBJCDEDILC: true);
		}
		return Mathf.Max(KOALGAPPHMK, FHIAAGBIFOL);
	}

	public void LIBFGBJLHGF()
	{
		if (GKFKMNAMOAL && PJNEOMIAOBP)
		{
			if (LCIKCAPNAHD.alpha == 0f)
			{
				LCIKCAPNAHD.alpha = 1f;
				EOBHELMIIEL.SetTrigger("FadeIn");
			}
			GKFKMNAMOAL = false;
		}
	}

	public void FANJFGBMDJN(Camera NKAPEHMHMDB, bool AMFOGCOALCN)
	{
		float num;
		if (!AMFOGCOALCN)
		{
			num = 1f;
			transform.localScale = Vector3.one * num;
			return;
		}
		float num2 = Math.Abs(1.5f - NKAPEHMHMDB.transform.position.y);
		if (num2 < 1f)
		{
			num2 = 1f;
		}
		num = 12f / num2;
		if ((double)num > 1.3)
		{
			num = 1.3f;
		}
		transform.localScale = Vector3.one * num;
	}

	private void HDPEBBGLGAE(SmoothMask OLMDOLGNCOL, SmoothMask DNEGOHNBBAO, float ININKAHFCEO)
	{
	}

	private string AKKLJJFFNLF(StageSide OAGOCGIFFLP)
	{
		string result = string.Empty;
		switch (OAGOCGIFFLP)
		{
		case StageSide.Player1:
			result = ((Singleton<OGNDAJIEOHA>.Instance.PLPMIMIMGCB == OAGOCGIFFLP) ? HPColors[0] : HPColors[1]);
			break;
		case StageSide.Player2:
			result = ((Singleton<OGNDAJIEOHA>.Instance.PLPMIMIMGCB == OAGOCGIFFLP) ? HPColors[0] : HPColors[1]);
			break;
		case StageSide.Player3:
			result = HPColors[2];
			break;
		case StageSide.Player4:
			result = HPColors[3];
			break;
		}
		return result;
	}

	private bool OEAAHDCMOLC()
	{
		StageSide stageSide = Singleton<OGNDAJIEOHA>.Instance.GBMIEDHBDOM;
		if (stageSide == Singleton<OGNDAJIEOHA>.Instance.PLPMIMIMGCB && stageSide == OKADCKGBFCK.HPMLIOLJFFH && !OKADCKGBFCK.OHAAPMNAEPF)
		{
			return true;
		}
		return false;
	}

	public void OFGMPCCEDLJ(int LKGPDHDLFOG)
	{
		ACPKDKFLANN.gameObject.SetActive(value: false);
		float num = OKADCKGBFCK.KCDNHHPGFJC(DevelopProperty.Hp);
		int num2 = OKADCKGBFCK.KCDNHHPGFJC(DevelopProperty.MaxHp);
		float iNINKAHFCEO = num / (float)num2;
		HPGLJLNDOGC(EMBPKLCJFLE, JJEMGKAAFEK, DKODILMKKGB, iNINKAHFCEO);
	}

	private void FCGELMGFFOJ()
	{
		LKMAFBGNCGK.Clear();
		GEDOJPFMCMG gEDOJPFMCMG = Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.FCEHIPINJJN(OKADCKGBFCK.IEBJBCIMBDM);
		if (gEDOJPFMCMG == null || gEDOJPFMCMG.LADOMFNPHAO)
		{
			return;
		}
		LKHGPECLIHD.Clear();
		CICBDNJLIBA.LCKBDCGFPHC(gEDOJPFMCMG.LMBCPBEHLAE(), LKHGPECLIHD);
		foreach (int item in LKHGPECLIHD)
		{
			if (!MPIJMJPPAIG.ContainsKey(item) && item != 0)
			{
				LKMAFBGNCGK.Add(item);
				MPIJMJPPAIG.Add(item, PNJBKICKDLH.Buff);
			}
		}
	}

	public void JPMGGLICMPB(Image PAAGKCEAOCH, StageSide FHPKDNAEBCJ)
	{
		string text = AKKLJJFFNLF(FHPKDNAEBCJ);
		if (enemyData != null && OKADCKGBFCK.HPMLIOLJFFH == StageSide.Player2 && (enemyData.LLHOLOLDGHL == 2 || enemyData.LLHOLOLDGHL == 3))
		{
			text = "F55221";
		}
		ColorUtility.TryParseHtmlString("#" + text, out var color);
		PAAGKCEAOCH.color = color;
	}

	public void FPNPPHIPMGF(bool JLDANEKNAAH, bool GJNONNLBMBE = false)
	{
		JLBDGAMFEBE();
		if (JLDANEKNAAH == PJNEOMIAOBP)
		{
			return;
		}
		PJNEOMIAOBP = JLDANEKNAAH;
		if (JLDANEKNAAH)
		{
			if (LCIKCAPNAHD.alpha != 0f)
			{
				EOBHELMIIEL.SetTrigger("FadeIn");
			}
		}
		else if (GJNONNLBMBE)
		{
			EOBHELMIIEL.SetTrigger("FadeOut");
			LCIKCAPNAHD.alpha = 0f;
			GKFKMNAMOAL = true;
		}
		else
		{
			EOBHELMIIEL.SetTrigger("FadeOut");
		}
	}

	private void JLBDGAMFEBE()
	{
		if (OKADCKGBFCK.LADOMFNPHAO)
		{
			PJNEOMIAOBP = false;
		}
	}

	private void GDLIPJDGHHF()
	{
		int num = OKADCKGBFCK.IHJPDFHFHHD;
		PNEMNFACADC.gameObject.SetActive(num != 0);
		IOPNJIBCHHA.text = num.ToString();
	}

	public void MMGKDANJJIE()
	{
		if (OKADCKGBFCK != null)
		{
			FCGELMGFFOJ();
		}
		int count = MPIJMJPPAIG.Count;
		FCOOJJACBKH.gameObject.SetActive(count != 0 && KBHNNINKJLI());
		GMBBCNOGNDH.Clear();
		if (OPMHNJLAHGH.Count > count)
		{
			for (int i = count; i < OPMHNJLAHGH.Count; i++)
			{
				OPMHNJLAHGH.get_Item(i).SetActive(value: false);
			}
		}
		for (int j = 0; j < count; j++)
		{
			if (OPMHNJLAHGH.Count == j)
			{
				GameObject gameObject = UnityEngine.Object.Instantiate(CMCOGCOAPAM.gameObject);
				gameObject.transform.SetParent(FCOOJJACBKH, worldPositionStays: false);
				gameObject.transform.localScale = Vector3.one;
				OPMHNJLAHGH.Add(gameObject);
			}
			int num = 0;
			if (j < OOHHBOOEFGD.Count)
			{
				num = OOHHBOOEFGD.get_Item(j);
			}
			else if (j - OOHHBOOEFGD.Count < LKMAFBGNCGK.Count)
			{
				num = LKMAFBGNCGK.get_Item(j - OOHHBOOEFGD.Count);
			}
			GameObject gameObject2 = OPMHNJLAHGH.get_Item(j);
			gameObject2.SetActive(value: true);
			LuaBindingNew component = gameObject2.GetComponent<LuaBindingNew>();
			Transform transform = component.GMBACJEEACH<Transform>("mTranConstant");
			Transform transform2 = component.GMBACJEEACH<Transform>("mTranNegative");
			Transform transform3 = component.GMBACJEEACH<Transform>("mTranRelease");
			Image image = component.GMBACJEEACH<Image>("mImgElement");
			if (MPIJMJPPAIG.TryGetValue(num, out var value))
			{
				MDMJDHJHNHF dataById = LKPKEOCIFAI.GJCANLMIECC.GetDataById(num);
				image.sprite = APCFNMEIDEM.NBGFBKGKBJN(dataById.HJANMMINPGN + "_S");
				transform.gameObject.SetActive(value == PNJBKICKDLH.Orignal);
				transform2.gameObject.SetActive(value == PNJBKICKDLH.Buff);
				transform3.gameObject.SetActive(value: false);
				GMBBCNOGNDH.Add(num, gameObject2);
			}
			else
			{
				gameObject2.SetActive(value: false);
			}
		}
	}

	private void LFFLEMFEEBM(List<int> JBCELGIHLDJ = null)
	{
		NGBDIAILFMJ(JBCELGIHLDJ);
		MMGKDANJJIE();
	}

	private void LKLCKGNDIDI(Image OLMDOLGNCOL, Image DNEGOHNBBAO, float ININKAHFCEO)
	{
		GOAHPPLHONJ CS_0024_003C_003E8__locals6 = new GOAHPPLHONJ();
		CS_0024_003C_003E8__locals6.reduceBar = DNEGOHNBBAO;
		float duration = Mathf.Abs(ININKAHFCEO - CS_0024_003C_003E8__locals6.reduceBar.fillAmount) * (100f / (float)m_FillSpeed);
		CS_0024_003C_003E8__locals6.reduceBar.gameObject.SetActive(value: true);
		OLMDOLGNCOL.fillAmount = ININKAHFCEO;
		TweenerCore<float, float, FloatOptions> t = DOTween.To(() => CS_0024_003C_003E8__locals6.reduceBar.fillAmount, (float x) =>
		{
			CS_0024_003C_003E8__locals6.reduceBar.fillAmount = x;
		}, ININKAHFCEO, duration).SetEase(Ease.Linear);
		t.OnComplete(() =>
		{
			CS_0024_003C_003E8__locals6.reduceBar.gameObject.SetActive(value: false);
		});
		t.Play();
	}

	[IteratorStateMachine(typeof(DPGKMBDIFBN))]
	private IEnumerator JJGPAJOBOAO()
	{
		//yield-return decompiler failed: Could not find currentField
		return new DPGKMBDIFBN(0)
		{
			_003C_003E4__this = this
		};
	}

	public void DPNCBMOMLKI(float ADJPNLHAAGF)
	{
		_ = 0f;
	}

	public void DFMGFAAPBEF(int KJJPFNEEAKM)
	{
		IPAEBGPDJMH((float)KJJPFNEEAKM / 100f);
	}

	public void MLCBIPNBJLE(HLKACLLOALA IEELGIJIDAL)
	{
		OKADCKGBFCK = IEELGIJIDAL;
		GDLIPJDGHHF();
		IEELGIJIDAL.KCDNHHPGFJC(DevelopProperty.MaxShieldHp);
		int num = OKADCKGBFCK.GDINNFLFIBD;
		LGJPIJNDNEE.gameObject.SetActive(num != 0);
		tempSuppressValue = OKADCKGBFCK.BDILEKECPDO;
		KMDHINMCGBO = OKADCKGBFCK.BOLNHJPCGLC;
		AFENFIECNCO = OKADCKGBFCK.IHJPDFHFHHD;
		PFIAOLDJLAP(num);
		FDDGDLIEKEG();
		DFCKMKBPJIJ(IEELGIJIDAL.LCJGEJKPIFD?.IHCHOJFOAAJ ?? 0);
		NGCPBMMGAKJ(IEELGIJIDAL.LCJGEJKPIFD?.BJHIGAPDGBP ?? 0);
		LFFLEMFEEBM();
		DEGHKIPLCEH();
		enemyData = OKADCKGBFCK.LCJGEJKPIFD;
		IEGIDPNGJOF();
		JLPPHMMNOFN();
		HKBPHFMPNKJ = JNPLIJFMHMB.eStart;
		FJKICOACDHB();
		if (OKADCKGBFCK.HPMLIOLJFFH == StageSide.Player1)
		{
			NPBCHMDLALD.gameObject.SetActive(value: true);
			HEKKHOILICA.text = OKADCKGBFCK.MOLMKCBPIAH;
		}
		else
		{
			NPBCHMDLALD.gameObject.SetActive(value: false);
		}
	}

	public void OENJGOMDGGL(StageSide FHPKDNAEBCJ, string NKMHIOIBMJN)
	{
		string text = AKKLJJFFNLF(FHPKDNAEBCJ);
		ColorUtility.TryParseHtmlString("#" + text, out var color);
		KCLODALOOOP.color = color;
		ColorUtility.TryParseHtmlString("#" + NKMHIOIBMJN, out var _);
		MJHJIHDEGLK.color = color;
		MMJCJHGDHGJ.DGGKOILCEBJ(MJHJIHDEGLK, 0.1f);
	}

	public void IMHNMCBCCIN()
	{
		if (enemyData != null)
		{
			if (enemyData.LLHOLOLDGHL == 2)
			{
				GDLNDENJHOM("Combat/NameplateDifficultHPBarV2.prefab", BLDEGFDNLKH, OPDMLICAIHL, AIOAACOAGMO, JECNPHFCBEF, GEHIAPEMAHH, JGJGDLMABAF, AIONJILHIAE, 2);
			}
			else if (enemyData.LLHOLOLDGHL == 3)
			{
				GDLNDENJHOM("Combat/NameplateBossHPBarV2.prefab", DBKIJCBPJAL, EBBMJDJGCFG, ADDLJCKIDLK, AJGIBCCPCEP, EJEJBEOGKFA, PIJBEPDOABI, DECNBNIDFNO, 3);
			}
			else
			{
				GDLNDENJHOM("Combat/NameplateNormalHPBarV2.prefab", OILHBIFOOCB, ENDFNLAFBJB, GAOFBMCPIFM, BFNNGDBEKBB, HPPAEJNCGPK, HHDNDMELPMK, NNKCPHNPPCD, 1);
			}
		}
		else if (robotEnemyData != null)
		{
			GDLNDENJHOM("Combat/NameplateNormalHPBarV2.prefab", OILHBIFOOCB, ENDFNLAFBJB, GAOFBMCPIFM, BFNNGDBEKBB, HPPAEJNCGPK, HHDNDMELPMK, NNKCPHNPPCD, 1);
		}
		else
		{
			GDLNDENJHOM("Combat/NameplateNormalHPBarV2.prefab", OILHBIFOOCB, ENDFNLAFBJB, GAOFBMCPIFM, BFNNGDBEKBB, HPPAEJNCGPK, HHDNDMELPMK, NNKCPHNPPCD, 1);
		}
		ACPKDKFLANN.gameObject.SetActive(value: false);
	}

	public void KEAEEMJJBFM(int DFEOLOMNKLF, int KOALGAPPHMK, LGKCHFJHBCM PLDNADKNAIA, HOOKCBGHHLC LKALAAJENMF)
	{
	}

	private void DAGHMBJNLND(List<FPJOLKOMCBK> EJPEBFLLLEB)
	{
		_ = DLINJJLCHHP;
		_ = DLINJJLCHHP;
		_ = 0;
	}

	public void CGAJFFNDHCA()
	{
		FCOOJJACBKH.gameObject.SetActive(KBHNNINKJLI());
	}

	public void FNKEGAOPJHD(float LCHFINGILBK)
	{
		int num = Math.Max(OKADCKGBFCK.BOLNHJPCGLC, OKADCKGBFCK.KCDNHHPGFJC(DevelopProperty.MaxHp));
		if (num != 0)
		{
			_ = LCHFINGILBK / (float)num;
		}
	}

	private unsafe void AIHKJJGBPKA(HLKACLLOALA EFKLPICPEEE)
	{
		//IL_000f: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			*(double*)(nint)/*Error near IL_000c: Stack underflow*/ = 4.929286580706489E-148;
			if (/*Error near IL_000e: Stack underflow*/ >= /*Error near IL_000e: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0014: Stack underflow*/ > 4)
			{
				/*Error: Invalid branch target*/;
			}
			switch ((int)/*Error near IL_003c: Stack underflow*/)
			{
			default:
				/*Error: End of method reached without returning.*/;
			case 0:
				/*Error: Invalid branch target*/;
			case 1:
				/*Error: Invalid branch target*/;
			case 2:
				/*Error: Invalid branch target*/;
			case 3:
				/*Error: Invalid branch target*/;
			case 4:
				/*Error: Invalid branch target*/;
			case 5:
				/*Error: Invalid branch target*/;
			case 6:
				/*Error: Invalid branch target*/;
			case 7:
				/*Error: Invalid branch target*/;
			}
		}
		if (/*Error near IL_002d: Stack underflow*/ > /*Error near IL_002d: Stack underflow*/)
		{
			if (/*Error near IL_0032: Stack underflow*/ == /*Error near IL_0032: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			switch ((int)/*Error near IL_003c: Stack underflow*/)
			{
			default:
				/*Error: End of method reached without returning.*/;
			case 0:
				/*Error: Invalid branch target*/;
			}
		}
		/*Error near IL_0031: Metadata token must be either a methoddef, memberref or methodspec*/;
	}

	public void NKGKLNBDFMN()
	{
		List<FPJOLKOMCBK> list = EDMHONHEMPJ(OKADCKGBFCK.DIKIAIPKKEG);
		List<FPJOLKOMCBK> list2 = global::CBJBMMNFNCJ<List<FPJOLKOMCBK>>.BPNNBLKPKGL();
		foreach (FPJOLKOMCBK item in OKADCKGBFCK.DIKIAIPKKEG)
		{
			if (item != null && !item.LADOMFNPHAO && item.KGHCBLOMOJM.KKPPGNAGBME && list.Contains(item))
			{
				list2.Add(item);
			}
		}
		NCBICJMNJAM(list2);
		PEDMEPMEKOO.parent.gameObject.SetActive(OGCGMIFHPBP.Count != 0);
		global::CBJBMMNFNCJ<List<FPJOLKOMCBK>>.ReleaseGlobal(list2);
	}

	public void DPAEGOPAPPI(bool JMIBAFKJDJF)
	{
		PJKPAGNDABJ.gameObject.SetActive(JMIBAFKJDJF);
	}

	private void BMCGJDOPACL(string IADPPFAFLEM, int JJDBINEHHEK, uint IHCHOJFOAAJ)
	{
		if (FMFMDCJPIPE == null || string.IsNullOrEmpty(IADPPFAFLEM))
		{
			return;
		}
		_ = IADPPFAFLEM.Split(FOLNGIKNDAM.DLOCGCPIOLD)[1];
		string[] array = IADPPFAFLEM.Split(FOLNGIKNDAM.DLOCGCPIOLD)[0].Split(FOLNGIKNDAM.JCPGMGCIBNJ);
		foreach (string text in array)
		{
			if (!string.IsNullOrEmpty(text) && IHCHOJFOAAJ == uint.Parse(text))
			{
				FMFMDCJPIPE.sprite = APCFNMEIDEM.PBDECEBAPDE(ODPFLIDEAFC[JJDBINEHHEK - 1]);
				break;
			}
		}
	}

	public void NGCPBMMGAKJ(uint IHCHOJFOAAJ)
	{
		if (Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB is IOPFGAFMMPO iOPFGAFMMPO)
		{
			uint num = LKPKEOCIFAI.KNKKICKJGDI.GetDataById(iOPFGAFMMPO.NNBEKCIJEKK).LIBLKGEACBI;
			BEFANNEEEME dataById = LKPKEOCIFAI.ICLIMAPLMGB.GetDataById(num);
			OEBAPHBKKLG.gameObject.SetActive(value: true);
			BMCGJDOPACL(dataById.CEOICIIJGNG, 1, IHCHOJFOAAJ);
			BMCGJDOPACL(dataById.FGJPLGAPHDM, 2, IHCHOJFOAAJ);
			BMCGJDOPACL(dataById.ANFBEELJJLL, 3, IHCHOJFOAAJ);
			BMCGJDOPACL(dataById.JIDIPGMLNNM, 4, IHCHOJFOAAJ);
			BMCGJDOPACL(dataById.LBAMLKGMGGD, 5, IHCHOJFOAAJ);
		}
	}

	public void NOMOOBLGMEJ(int HBHBKILAEMF, int EBOIGILDMPN, int GMMEHLDKOPF)
	{
	}

	public void OAFJLFHLAHP()
	{
		ACPKDKFLANN.gameObject.SetActive(value: false);
		NNKEOEBABPC.gameObject.SetActive(value: false);
		FCIIDCAGADE.gameObject.SetActive(value: false);
	}

	public void LKCCNGIJIEP(HCMEGELGGDA IOJPEFJHEJM)
	{
		if (OKADCKGBFCK == null)
		{
			OKADCKGBFCK = new JECKHIGNGIM(IOJPEFJHEJM);
		}
		else
		{
			FDCHEKJPFDJ(IOJPEFJHEJM);
		}
	}

	public void PNBMFHKKNFO(int NAMCNIHPEPF)
	{
		if (GMBBCNOGNDH.ContainsKey(NAMCNIHPEPF))
		{
			GMBBCNOGNDH.get_Item(NAMCNIHPEPF).GetComponent<LuaBindingNew>().GMBACJEEACH<Transform>("mTranRelease")
				.gameObject.SetActive(value: true);
		}
	}

	private void BNCMCBBEFOL(SmoothMask OLMDOLGNCOL, SmoothMask DNEGOHNBBAO, Image ANLMIIJOOHM, float ININKAHFCEO)
	{
		DBDNBAABEOB CS_0024_003C_003E8__locals22 = new DBDNBAABEOB();
		CS_0024_003C_003E8__locals22.reduceBar = DNEGOHNBBAO;
		CS_0024_003C_003E8__locals22._003C_003E4__this = this;
		CS_0024_003C_003E8__locals22.bar = OLMDOLGNCOL;
		CS_0024_003C_003E8__locals22.reduceBarImg = ANLMIIJOOHM;
		if ((double)Mathf.Abs(ININKAHFCEO - CS_0024_003C_003E8__locals22.reduceBar.FillAmount) < 1E-05)
		{
			return;
		}
		float duration = Mathf.Abs(ININKAHFCEO - CS_0024_003C_003E8__locals22.reduceBar.FillAmount) * (100f / (float)m_FillSpeed);
		CS_0024_003C_003E8__locals22.reduceBar.FillAmount = CS_0024_003C_003E8__locals22.bar.FillAmount;
		CS_0024_003C_003E8__locals22.bar.FillAmount = ININKAHFCEO;
		if (ININKAHFCEO - CS_0024_003C_003E8__locals22.reduceBar.FillAmount > 0f)
		{
			CS_0024_003C_003E8__locals22.reduceBarImg.color = new Color(1f, 1f, 1f);
		}
		else
		{
			CS_0024_003C_003E8__locals22.reduceBarImg.color = new Color(1f, 201f / 255f, 161f / 255f);
		}
		CS_0024_003C_003E8__locals22.reduceBar.gameObject.SetActive(value: true);
		KPKPFICGJAI = DOTween.To(() => CS_0024_003C_003E8__locals22.reduceBar.FillAmount, (float x) =>
		{
			CS_0024_003C_003E8__locals22.reduceBar.FillAmount = x;
		}, ININKAHFCEO, duration).SetEase(m_Anim);
		KPKPFICGJAI.Play();
		KPKPFICGJAI.OnComplete(() =>
		{
			CS_0024_003C_003E8__locals22.reduceBar.gameObject.SetActive(value: false);
			if (CS_0024_003C_003E8__locals22._003C_003E4__this.EDOCDGDLHCF.Count > 0)
			{
				float iNINKAHFCEO = CS_0024_003C_003E8__locals22._003C_003E4__this.EDOCDGDLHCF.Dequeue();
				CS_0024_003C_003E8__locals22._003C_003E4__this.BNCMCBBEFOL(CS_0024_003C_003E8__locals22.bar, CS_0024_003C_003E8__locals22.reduceBar, CS_0024_003C_003E8__locals22.reduceBarImg, iNINKAHFCEO);
			}
		});
	}

	public void DMBJFNIDAAH(long IHCHOJFOAAJ, HOOKCBGHHLC LKALAAJENMF)
	{
		uint eICKOKPLAJM = OKADCKGBFCK.HOHEFNPLCLH;
		uint kJIHJJBIAOP = 1u;
		Singleton<ADBOKEOJBJO>.Instance.AJEODGCDBDF(ELAGMPENKJM, (int)IHCHOJFOAAJ, LKALAAJENMF, KHGFLENCFJF: true, eICKOKPLAJM, kJIHJJBIAOP);
	}

	public void AGLNNACIFDM()
	{
		DEGHKIPLCEH();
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

	public void JJDEONJJAPM(int DFEOLOMNKLF)
	{
		state = PJMEFLLGFDF.kNormal;
		int kMDHINMCGBO = OKADCKGBFCK.KCDNHHPGFJC(DevelopProperty.MaxHp);
		KMDHINMCGBO = kMDHINMCGBO;
		AFENFIECNCO = OKADCKGBFCK.KCDNHHPGFJC(DevelopProperty.MaxWillValue);
		kMDHINMCGBO = GCCCOMFEONA(OKADCKGBFCK.KCDNHHPGFJC(DevelopProperty.MaxHp));
		IPAEBGPDJMH((float)DFEOLOMNKLF * 1f / (float)kMDHINMCGBO);
		AIHKJJGBPKA(OKADCKGBFCK);
		OFIPJGGIFPL(JMIBAFKJDJF: false);
		AKAOCLMNGLG();
	}

	public void LHMDKKDCNLB(int IGKKMECGIKH, FEAOJHGABFL IOJPEFJHEJM)
	{
		int num = GCCCOMFEONA(IOJPEFJHEJM.BOLNHJPCGLC, IOJPEFJHEJM.JMJGDAGECHD(DevelopProperty.MaxHp, GMBJCDEDILC: true));
		if ((float)IGKKMECGIKH * 1f / (float)num > 0f && !LGJPIJNDNEE.gameObject.activeSelf)
		{
			LGJPIJNDNEE.gameObject.SetActive(value: true);
			PBCGCKFOLIC.gameObject.SetActive(value: true);
			ABDMGAJGFPP.gameObject.SetActive(value: true);
		}
	}

	private void NNLDCOGFDLI(int PCCDFGIPOCB, int NDLMLAFKFII)
	{
	}

	public void OFIPJGGIFPL(bool JMIBAFKJDJF)
	{
		mKillSign.gameObject.SetActive(JMIBAFKJDJF);
	}

	public void AIGFHIIGOFO()
	{
		OKADCKGBFCK = null;
		if ((bool)OILHBIFOOCB)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(OILHBIFOOCB);
		}
		OILHBIFOOCB = null;
		if ((bool)BLDEGFDNLKH)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(BLDEGFDNLKH);
		}
		BLDEGFDNLKH = null;
		if ((bool)DBKIJCBPJAL)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(DBKIJCBPJAL);
		}
		DBKIJCBPJAL = null;
	}

	public void LFLFIBHDDKO(SmoothMask OLMDOLGNCOL, SmoothMask GFCDOJGONNC, float ININKAHFCEO)
	{
		GEPBCAOBOMN CS_0024_003C_003E8__locals8 = new GEPBCAOBOMN();
		CS_0024_003C_003E8__locals8.bar = OLMDOLGNCOL;
		CS_0024_003C_003E8__locals8.increaseBar = GFCDOJGONNC;
		float duration = Mathf.Abs(ININKAHFCEO - CS_0024_003C_003E8__locals8.increaseBar.FillAmount) * (100f / (float)m_FillSpeed);
		CS_0024_003C_003E8__locals8.increaseBar.gameObject.SetActive(value: true);
		CS_0024_003C_003E8__locals8.increaseBar.FillAmount = ININKAHFCEO;
		TweenerCore<float, float, FloatOptions> t = DOTween.To(() => CS_0024_003C_003E8__locals8.bar.FillAmount, (float x) =>
		{
			CS_0024_003C_003E8__locals8.bar.FillAmount = x;
		}, ININKAHFCEO, duration).SetEase(Ease.Linear);
		t.OnComplete(() =>
		{
			CS_0024_003C_003E8__locals8.increaseBar.gameObject.SetActive(value: false);
		});
		t.Play();
	}

	private void CNLMFMMPADK(Image OLMDOLGNCOL, Image GFCDOJGONNC, float ININKAHFCEO)
	{
		ANGPNINOCCG CS_0024_003C_003E8__locals8 = new ANGPNINOCCG();
		CS_0024_003C_003E8__locals8.bar = OLMDOLGNCOL;
		CS_0024_003C_003E8__locals8.increaseBar = GFCDOJGONNC;
		float duration = Mathf.Abs(ININKAHFCEO - CS_0024_003C_003E8__locals8.increaseBar.fillAmount) * (100f / (float)m_FillSpeed);
		CS_0024_003C_003E8__locals8.increaseBar.gameObject.SetActive(value: true);
		CS_0024_003C_003E8__locals8.increaseBar.fillAmount = ININKAHFCEO;
		TweenerCore<float, float, FloatOptions> t = DOTween.To(() => CS_0024_003C_003E8__locals8.bar.fillAmount, (float x) =>
		{
			CS_0024_003C_003E8__locals8.bar.fillAmount = x;
		}, ININKAHFCEO, duration).SetEase(Ease.Linear);
		t.OnComplete(() =>
		{
			CS_0024_003C_003E8__locals8.increaseBar.gameObject.SetActive(value: false);
		});
		t.Play();
	}

	public void AOICLNLPCCE(Image OLMDOLGNCOL, Image DNEGOHNBBAO, float ININKAHFCEO)
	{
	}

	public void KGOPGBGLAAM(int KDOEMGEJCFP, FEAOJHGABFL IOJPEFJHEJM)
	{
		ACPKDKFLANN.gameObject.SetActive(value: false);
		state = PJMEFLLGFDF.kAniDamage;
		int num = GCCCOMFEONA(IOJPEFJHEJM.BOLNHJPCGLC, IOJPEFJHEJM.JMJGDAGECHD(DevelopProperty.MaxHp, GMBJCDEDILC: true));
		float iNINKAHFCEO = (float)KDOEMGEJCFP * 1f / (float)num;
		HPGLJLNDOGC(EMBPKLCJFLE, JJEMGKAAFEK, DKODILMKKGB, iNINKAHFCEO);
	}

	public void OBNKPJEOBEJ(long IHCHOJFOAAJ, AMOLJFDNBBA HCPOADIFHII)
	{
		Singleton<ADBOKEOJBJO>.Instance.AJEODGCDBDF(ELAGMPENKJM, (int)IHCHOJFOAAJ, HCPOADIFHII);
	}

	public void JIHKDENLCCD(int DFEOLOMNKLF, int KOALGAPPHMK, int LCHFINGILBK, uint FEEFMPNHIOM, int PCCDFGIPOCB, int PFMJGBMKCNL, int LBBLICNGNMG, uint BHEFEOACDDB, string LOFOELMBDBM, List<int> JBCELGIHLDJ, HCMEGELGGDA MJCGECFOFLP)
	{
		string nKMHIOIBMJN = LKPKEOCIFAI.NFHGNKKDPII.HGAHFLMPLNO;
		StageSide stageSide = StageSide.Player2;
		if (LBBLICNGNMG != 0)
		{
			stageSide = (StageSide)Math.Pow(2.0, LBBLICNGNMG - 1);
		}
		KMDHINMCGBO = KOALGAPPHMK;
		AFENFIECNCO = PCCDFGIPOCB;
		IPAEBGPDJMH((float)DFEOLOMNKLF * 1f / (float)KOALGAPPHMK);
		if (PFMJGBMKCNL != 0)
		{
			DPNCBMOMLKI((float)PCCDFGIPOCB * 1f / (float)PFMJGBMKCNL);
		}
		else
		{
			PNEMNFACADC.gameObject.SetActive(value: false);
		}
		OENJGOMDGGL(stageSide, nKMHIOIBMJN);
		PFIAOLDJLAP();
		tempSuppressValue = PCCDFGIPOCB;
		LGJPIJNDNEE.gameObject.SetActive(LGJPIJNDNEE.gameObject.activeSelf && LCHFINGILBK != 0);
		HKBPHFMPNKJ = JNPLIJFMHMB.eEmbattle;
		int num = PFMJGBMKCNL;
		PNEMNFACADC.gameObject.SetActive(num != 0);
		IOPNJIBCHHA.text = num.ToString();
		PPACEKBAMFG.gameObject.SetActive(value: false);
		LFFLEMFEEBM(JBCELGIHLDJ);
		if (stageSide == StageSide.Player2)
		{
			NPBCHMDLALD.gameObject.SetActive(value: false);
		}
		if (MJCGECFOFLP != null)
		{
			LKCCNGIJIEP(MJCGECFOFLP);
			NKGKLNBDFMN();
		}
	}

	private int DLKGEPLOCNF(int NABMDEOGLPE, int FHIAAGBIFOL = 0)
	{
		if (FHIAAGBIFOL == 0)
		{
			FHIAAGBIFOL = OKADCKGBFCK.KCDNHHPGFJC(DevelopProperty.MaxWillValue, GMBJCDEDILC: true);
		}
		return Mathf.Max(NABMDEOGLPE, FHIAAGBIFOL);
	}

	private void PFIAOLDJLAP(int LCHFINGILBK = 0)
	{
		PBCGCKFOLIC.gameObject.SetActive(value: true);
		PBCGCKFOLIC.FillAmount = 0f;
		ABDMGAJGFPP.gameObject.SetActive(value: false);
		ABDMGAJGFPP.FillAmount = 0f;
		GHPBMJBFFAN.gameObject.SetActive(value: false);
		GHPBMJBFFAN.FillAmount = 0f;
		NNKEOEBABPC.gameObject.SetActive(value: false);
		NNKEOEBABPC.FillAmount = 0f;
	}

	public void KCDDLLMDOMJ(int LKGPDHDLFOG)
	{
		int pCCDFGIPOCB = OKADCKGBFCK.KCDNHHPGFJC(DevelopProperty.WillValue);
		int nDLMLAFKFII = OKADCKGBFCK.KCDNHHPGFJC(DevelopProperty.MaxWillValue);
		MJKMGPHLLMF(pCCDFGIPOCB, nDLMLAFKFII, GMFHBPGCDKC: true, LKGPDHDLFOG);
	}

	private void JLPPHMMNOFN()
	{
		if (OKADCKGBFCK.EPBFGENJKFI == null)
		{
			return;
		}
		List<HKGPJAKNMDP> list = new List<HKGPJAKNMDP>(4);
		list.AddRange(OKADCKGBFCK.EPBFGENJKFI);
		for (int i = 0; i < list.Count; i++)
		{
			HKGPJAKNMDP hKGPJAKNMDP = list.get_Item(i);
			if (hKGPJAKNMDP != null && hKGPJAKNMDP.OHJJNCNJCCN.GEGFPOOFMCO != null)
			{
				uint num = hKGPJAKNMDP.OHJJNCNJCCN.GEGFPOOFMCO.EOOIEBLCAEH;
				if (num != 0)
				{
					DLINJJLCHHP = (int)num;
				}
			}
		}
	}

	public void APGKNBGBLAP()
	{
		EOBHELMIIEL.SetInteger("NameplateSwitch", 1);
	}

	private void NCBICJMNJAM(List<FPJOLKOMCBK> DDAPOIOBLPI)
	{
		int num = Mathf.Min(DDAPOIOBLPI.Count, BNGMAKOMKFF.MGJINJMKOOC);
		if (OGCGMIFHPBP.Count > num)
		{
			for (int i = num; i < OGCGMIFHPBP.Count; i++)
			{
				OGCGMIFHPBP.get_Item(i).SetActive(value: false);
			}
		}
		for (int j = 0; j < num; j++)
		{
			if (OGCGMIFHPBP.Count == j)
			{
				GameObject gameObject = Singleton<JIHMNDGPNMF>.Instance.EDLCGCOJHEO("Combat/ComBatBtnSkillBuffItemV2.prefab");
				gameObject.transform.SetParent(PEDMEPMEKOO, worldPositionStays: false);
				gameObject.transform.localScale = Vector3.one;
				OGCGMIFHPBP.Add(gameObject);
			}
			GameObject gameObject2 = OGCGMIFHPBP.get_Item(j);
			gameObject2.SetActive(value: true);
			LuaBindingNew component = gameObject2.GetComponent<LuaBindingNew>();
			Image image = component.GMBACJEEACH<Image>("mImgIcon");
			Text text = component.GMBACJEEACH<Text>("mTransText");
			FPJOLKOMCBK fPJOLKOMCBK = DDAPOIOBLPI.get_Item(j);
			int num2 = fPJOLKOMCBK.NGPABPFGPOL;
			if (num2 == -1 || num2 == 1)
			{
				text.text = "";
			}
			else
			{
				text.text = num2.ToString();
				text.gameObject.SetActive(value: true);
			}
			image.sprite = APCFNMEIDEM.EDNEPIAHFOO(fPJOLKOMCBK.KGHCBLOMOJM.LOKLNIFDLHI);
		}
	}

	public void AKAOCLMNGLG()
	{
		foreach (GameObject value in GMBBCNOGNDH.Values)
		{
			value.GetComponent<LuaBindingNew>().GMBACJEEACH<Transform>("mTranRelease").gameObject.SetActive(value: false);
		}
	}

	private void AMGDDDNCKCA(FEAOJHGABFL EFKLPICPEEE)
	{
	}

	public void IEGIDPNGJOF()
	{
		if (enemyData != null && OKADCKGBFCK.HPMLIOLJFFH == StageSide.Player2)
		{
			if (enemyData.LLHOLOLDGHL == 2)
			{
				GDLNDENJHOM("Combat/NameplateDifficultHPBarV2.prefab", BLDEGFDNLKH, OPDMLICAIHL, AIOAACOAGMO, JECNPHFCBEF, GEHIAPEMAHH, JGJGDLMABAF, AIONJILHIAE, 2);
			}
			else if (enemyData.LLHOLOLDGHL == 3)
			{
				GDLNDENJHOM("Combat/NameplateBossHPBarV2.prefab", DBKIJCBPJAL, EBBMJDJGCFG, ADDLJCKIDLK, AJGIBCCPCEP, EJEJBEOGKFA, PIJBEPDOABI, DECNBNIDFNO, 3);
			}
			else
			{
				GDLNDENJHOM("Combat/NameplateNormalHPBarV2.prefab", OILHBIFOOCB, ENDFNLAFBJB, GAOFBMCPIFM, BFNNGDBEKBB, HPPAEJNCGPK, HHDNDMELPMK, NNKCPHNPPCD, 1);
			}
		}
		else
		{
			GDLNDENJHOM("Combat/NameplateNormalHPBarV2.prefab", OILHBIFOOCB, ENDFNLAFBJB, GAOFBMCPIFM, BFNNGDBEKBB, HPPAEJNCGPK, HHDNDMELPMK, NNKCPHNPPCD, 1);
		}
		ACPKDKFLANN.gameObject.SetActive(value: false);
	}
}
