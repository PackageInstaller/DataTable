using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Data;
using GF2.Message;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class HFNBNPCDKFN
{
	public readonly struct GJCCIOJHDLN(BDECDKOIEJO PAPJDGEPNMB, long IHCHOJFOAAJ, int JJHIEGJDPCP)
	{
		public readonly BDECDKOIEJO BDECDKOIEJO = PAPJDGEPNMB;

		public readonly long CJFMKBOELMI = IHCHOJFOAAJ;

		public readonly int DNKINNAGKKE = JJHIEGJDPCP;
	}

	private enum PLLJLHKLGAD
	{
		normal,
		canNotMove,
		canNotSkill,
		actEnd,
		withdrawSucc,
		dead
	}

	[CompilerGenerated]
	private sealed class KOCCLAOOHLO : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public HFNBNPCDKFN _003C_003E4__this;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = ((ushort[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/];
				/*Error near IL_0003: Unknown opcode: 0xA8*/;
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
				_ = ((ushort[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/];
				/*Error near IL_0003: Unknown opcode: 0xA8*/;
			}
		}

		[DebuggerHidden]
		public KOCCLAOOHLO(int _003C_003E1__state)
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
			HFNBNPCDKFN hFNBNPCDKFN = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				_003C_003E2__current = new WaitForSeconds(2f);
				_003C_003E1__state = 1;
				return true;
			case 1:
				_003C_003E1__state = -1;
				if (hFNBNPCDKFN.OKFLJFIDGIM != null && hFNBNPCDKFN.OKFLJFIDGIM.gameObject.activeInHierarchy)
				{
					hFNBNPCDKFN.OKFLJFIDGIM?.SetInteger("Switch", 1);
				}
				if (hFNBNPCDKFN.FKNFMFGFEJJ != null)
				{
					hFNBNPCDKFN.FKNFMFGFEJJ.enabled = false;
				}
				return false;
			}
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
	private sealed class DACCNKCHGJA : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public HFNBNPCDKFN _003C_003E4__this;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = ((long[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/];
				/*Error near IL_0003: Unknown opcode: 0xA8*/;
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
				_ = ((long[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/];
				/*Error near IL_0003: Unknown opcode: 0xA8*/;
			}
		}

		[DebuggerHidden]
		public DACCNKCHGJA(int _003C_003E1__state)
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
			HFNBNPCDKFN hFNBNPCDKFN = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				_003C_003E2__current = new WaitForSeconds(0.5f);
				_003C_003E1__state = 1;
				return true;
			case 1:
				_003C_003E1__state = -1;
				if (hFNBNPCDKFN.OKFLJFIDGIM != null)
				{
					hFNBNPCDKFN.OKFLJFIDGIM.SetInteger("Switch", 2);
				}
				return false;
			}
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
	private sealed class GEJPACGOPPG : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public HFNBNPCDKFN _003C_003E4__this;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = ((double[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/];
				/*Error near IL_0003: Unknown opcode: 0xA8*/;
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
				_ = ((double[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/];
				/*Error near IL_0003: Unknown opcode: 0xA8*/;
			}
		}

		[DebuggerHidden]
		public GEJPACGOPPG(int _003C_003E1__state)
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
			HFNBNPCDKFN hFNBNPCDKFN = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				_003C_003E2__current = new WaitForSeconds(0.6f);
				_003C_003E1__state = 1;
				return true;
			case 1:
				_003C_003E1__state = -1;
				if (hFNBNPCDKFN.FKNFMFGFEJJ != null)
				{
					hFNBNPCDKFN.FKNFMFGFEJJ.enabled = false;
				}
				return false;
			}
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

	private readonly Transform GBECLKOMFOO;

	private readonly Image FJFJHNBDGDA;

	private readonly Transform HFACIHFNPNC;

	private readonly Transform FBLEGKHANPJ;

	private GameObject LLJMDMEOLKJ;

	private readonly Image OJMKFMBDIDM;

	private Transform GIHGDACJKAO;

	private Transform MEKJPFNEOMO;

	private Image DHFMOKMACHM;

	private PLLJLHKLGAD EFGGFBHLIMG;

	private bool AEGBDPPNNHC;

	private readonly int CIDIGJLODMP = 22;

	public Button FKNFMFGFEJJ;

	private EventTriggerListener FGNENDIPBHM;

	private HCMEGELGGDA IOGFBKLIEBA;

	private Animator OKFLJFIDGIM;

	private Image IFNOMJCNEDL;

	private Text CCLNEGHMPOF;

	private Text DPGKDDONNPL;

	private bool DAHLIPPODKD;

	private Transform EKHCDKCPHLH;

	private SmoothMask BIPEIOFDBNB;

	private Image HLDDGLALELL;

	private Image FKPDKJIGBDL;

	private Transform NFINIBIGJDE;

	private Transform FKOBNGJKGDA;

	private Text MGHAEOFFMOG;

	private Text JGLHEDJMCBK;

	private Transform DCILMCKDPPF;

	private readonly List<HKGPJAKNMDP> KPGAMDGOFDE = new List<HKGPJAKNMDP>(4);

	private readonly List<GameObject> JLBNCDMNOJI = new List<GameObject>(4);

	private Queue<GJCCIOJHDLN> JMMHECICEAO = new Queue<GJCCIOJHDLN>();

	private AJKNCHEJGEA DEPDHNIBCJB;

	private bool KMAHFFNNFKK = true;

	private bool MODGLOCFJCA = true;

	private Material FDBOEAJODLL;

	private static readonly int IOOPFNBJGCM = Shader.PropertyToID("_Desaturation");

	[CompilerGenerated]
	private long JCENOIAFFCL__BackingField;

	public long GGCNAAFDMME
	{
		[CompilerGenerated]
		get
		{
			return JCENOIAFFCL__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			JCENOIAFFCL__BackingField = value;
		}
	}

	public void MHEEICBDOEE()
	{
		if (DEPDHNIBCJB != null && !DEPDHNIBCJB.LLLONELJNAG)
		{
			DEPDHNIBCJB.OFCHJEBIIKP();
		}
		FKNFMFGFEJJ.onClick.RemoveListener(GLEJHHPMKEI);
		if (LLJMDMEOLKJ != null)
		{
			UnityEngine.Object.Destroy(LLJMDMEOLKJ);
			LLJMDMEOLKJ = null;
		}
		GameRoot.Instance.StopCoroutine(EMOKGCBCMIF());
		GameRoot.Instance.StopCoroutine(FBPGAIFODHD());
		GameRoot.Instance.StopCoroutine(BLABHANKOPB());
		Singleton<MessageSystemEx>.Instance.RemoveListener(61u, KHKDJLDKGFO);
		for (int num = JLBNCDMNOJI.Count - 1; num >= 0; num--)
		{
			UnityEngine.Object.Destroy(JLBNCDMNOJI.get_Item(num));
		}
	}

	public void AFJBEANGFHP(bool DOPNDNCHIAB)
	{
		if (DOPNDNCHIAB)
		{
			GBECLKOMFOO.gameObject.SetActive(value: false);
		}
	}

	private void MGCHHEJLLCM()
	{
		FKOBNGJKGDA.gameObject.SetActive(value: false);
		if (KMAHFFNNFKK && LLJMDMEOLKJ.activeSelf && JMMHECICEAO.Count != 0)
		{
			HDLDOEDBAOM(JMMHECICEAO.Dequeue());
		}
	}

	private void CAHAJBAPFPH()
	{
		if (MODGLOCFJCA)
		{
			LLJMDMEOLKJ.SetActive(value: true);
		}
		FJFJHNBDGDA.material = null;
		HFACIHFNPNC.gameObject.SetActive(value: false);
		FBLEGKHANPJ.gameObject.SetActive(value: false);
		GBECLKOMFOO.gameObject.SetActive(value: false);
		GIHGDACJKAO.gameObject.SetActive(value: false);
		if (DAHLIPPODKD)
		{
			IOGFBKLIEBA.JEMOHMDKCNI.KGKLBBJNEKO?.KPAJPCHOEPJ(0f);
		}
		switch (EFGGFBHLIMG)
		{
		case PLLJLHKLGAD.normal:
			FJFJHNBDGDA.material = null;
			IMLBFALAEKJ(FJFJHNBDGDA, FMKLDLMEPEO: false);
			break;
		case PLLJLHKLGAD.actEnd:
		{
			StageSide stageSide = Singleton<OGNDAJIEOHA>.Instance.GBMIEDHBDOM;
			IOGFBKLIEBA.JEMOHMDKCNI.KGKLBBJNEKO?.KPAJPCHOEPJ(0.6f);
			DAHLIPPODKD = true;
			if (stageSide == Singleton<OGNDAJIEOHA>.Instance.PLPMIMIMGCB)
			{
				GBECLKOMFOO.gameObject.SetActive(value: true);
			}
			break;
		}
		case PLLJLHKLGAD.dead:
			if (OKFLJFIDGIM.gameObject.activeInHierarchy)
			{
				OKFLJFIDGIM.SetInteger("Switch", 1);
			}
			PLODCPLOAKB();
			break;
		case PLLJLHKLGAD.withdrawSucc:
			GIHGDACJKAO.gameObject.SetActive(value: true);
			FKNFMFGFEJJ.interactable = true;
			if (OKFLJFIDGIM.gameObject.activeInHierarchy)
			{
				OKFLJFIDGIM.SetInteger("Switch", 2);
			}
			GameRoot.Instance.StartCoroutineSys(FBPGAIFODHD());
			GameRoot.Instance.StartCoroutineSys(BLABHANKOPB());
			break;
		}
		if (IOGFBKLIEBA.KFEFKPKMNBF < IOGFBKLIEBA.ANALHNPJFKJ)
		{
			MMJCJHGDHGJ.DGGKOILCEBJ(HLDDGLALELL, 0.5f);
			MMJCJHGDHGJ.DGGKOILCEBJ(FKPDKJIGBDL, 0f);
			NFINIBIGJDE.gameObject.SetActive(value: false);
			OKFLJFIDGIM?.SetBool("DeepBarFull", value: false);
		}
		else
		{
			MMJCJHGDHGJ.DGGKOILCEBJ(HLDDGLALELL, 1f);
			MMJCJHGDHGJ.DGGKOILCEBJ(FKPDKJIGBDL, 1f);
			NFINIBIGJDE.gameObject.SetActive(value: true);
			OKFLJFIDGIM?.SetBool("DeepBarFull", value: true);
		}
	}

	private void PBJFIJINJDE()
	{
		FKNFMFGFEJJ.enabled = true;
		if ((bool)FJFJHNBDGDA)
		{
			FJFJHNBDGDA.color = new Color(1f, 1f, 1f);
		}
	}

	public void NFOPGHCNEHD(BDECDKOIEJO LDAAMIJPECN, long GEEIOAEFEIG, int IMBDBDFDNLH)
	{
		if (KMAHFFNNFKK && LLJMDMEOLKJ.activeSelf && JMMHECICEAO.Count == 0)
		{
			HDLDOEDBAOM(new GJCCIOJHDLN(LDAAMIJPECN, GEEIOAEFEIG, IMBDBDFDNLH));
		}
		else
		{
			JMMHECICEAO.Enqueue(new GJCCIOJHDLN(LDAAMIJPECN, GEEIOAEFEIG, IMBDBDFDNLH));
		}
	}

	public HFNBNPCDKFN(Transform NMMILDIJDLE)
	{
		Transform transform = UnityEngine.Object.Instantiate(Singleton<JIHMNDGPNMF>.Instance.FEFGPJKFHJM("ComBatChrList2ItemV2.prefab", MOAEJIFDJCF: false), NMMILDIJDLE, worldPositionStays: false).transform;
		LLJMDMEOLKJ = transform.gameObject;
		EFGGFBHLIMG = PLLJLHKLGAD.normal;
		LuaBindingNew component = transform.GetComponent<LuaBindingNew>();
		FJFJHNBDGDA = component.GMBACJEEACH<Image>("mAvatar");
		OJMKFMBDIDM = component.GMBACJEEACH<Image>("mImg_HP");
		MEKJPFNEOMO = component.GMBACJEEACH<Transform>("mTransShieldRoot");
		MEKJPFNEOMO = transform.Find("Root/Content/GrpHpBar/GrpShieldBar");
		DHFMOKMACHM = component.GMBACJEEACH<Image>("mImg_Shield");
		FBLEGKHANPJ = component.GMBACJEEACH<Transform>("mCantUseSkillTrans");
		HFACIHFNPNC = component.GMBACJEEACH<Transform>("mCantMoveTrans");
		GBECLKOMFOO = component.GMBACJEEACH<Transform>("mActionFinishTrans");
		GIHGDACJKAO = component.GMBACJEEACH<Transform>("mTransWithdraw");
		IFNOMJCNEDL = component.GMBACJEEACH<Image>("mDutyImage");
		FKNFMFGFEJJ = component.GMBACJEEACH<Button>("mBtnSelf");
		FKNFMFGFEJJ.onClick.AddListener(GLEJHHPMKEI);
		FKNFMFGFEJJ.enabled = true;
		OKFLJFIDGIM = component.GMBACJEEACH<Animator>("mAnimator");
		DCILMCKDPPF = component.GMBACJEEACH<Transform>("mPCKeyRoot");
		CCLNEGHMPOF = component.GMBACJEEACH<Text>("mTextName");
		DPGKDDONNPL = component.GMBACJEEACH<Text>("mTextHp");
		JGLHEDJMCBK = MHCKECCEIAH.HHLHDJKKDAG(DCILMCKDPPF);
		DCILMCKDPPF.gameObject.SetActive(value: false);
		EKHCDKCPHLH = component.GMBACJEEACH<Transform>("mTransDeepRoot");
		BIPEIOFDBNB = component.GMBACJEEACH<SmoothMask>("mSmDeep");
		HLDDGLALELL = component.GMBACJEEACH<Image>("mImgDeep");
		FKPDKJIGBDL = component.GMBACJEEACH<Image>("mImgDeepBg");
		NFINIBIGJDE = component.GMBACJEEACH<Transform>("mTransDeepFx");
		FKOBNGJKGDA = component.GMBACJEEACH<Transform>("mTransDeepNum");
		MGHAEOFFMOG = component.GMBACJEEACH<Text>("mTxtDeepNum");
		FDBOEAJODLL = Singleton<JIHMNDGPNMF>.Instance.MDOFIDEIOGB("CombatChrList2ItemV2_ImgAvatar_Desaturation");
		OKFLJFIDGIM.keepAnimatorControllerStateOnDisable = true;
		Singleton<MessageSystemEx>.Instance.AddListener(61u, KHKDJLDKGFO);
	}

	[CompilerGenerated]
	private void KMNIBCPLPBE(object BPHHALPPCME)
	{
		MGCHHEJLLCM();
	}

	private void KBOMPEJFOLI(BDECDKOIEJO LDAAMIJPECN, long GEEIOAEFEIG, int IMBDBDFDNLH)
	{
		if (Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.EPNMLFLMPJF(GEEIOAEFEIG).HPMLIOLJFFH == Singleton<OGNDAJIEOHA>.Instance.PLPMIMIMGCB || Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB is MGANEMELNOE)
		{
			NFOPGHCNEHD(LDAAMIJPECN, GEEIOAEFEIG, IMBDBDFDNLH);
		}
	}

	public void FJIADMJFFBN(AMOLJFDNBBA DMLAAAJAFLL)
	{
		AMBANFAFCHA();
	}

	private void KNAJPPNIMLK()
	{
		EKHCDKCPHLH.gameObject.SetActive(IOGFBKLIEBA.ANALHNPJFKJ != 0);
		if (IOGFBKLIEBA.ANALHNPJFKJ != 0)
		{
			BIPEIOFDBNB.FillAmount = 1f * (float)IOGFBKLIEBA.KFEFKPKMNBF / (float)IOGFBKLIEBA.ANALHNPJFKJ;
		}
	}

	private void KHKDJLDKGFO(DNJBEJGCEKM IHIJNGMLPPK)
	{
		if (CABDKIHGEDP.NKFPKIKGMLE)
		{
			return;
		}
		long num = (long)IHIJNGMLPPK.PGLIFEADPLM;
		BDECDKOIEJO lDAAMIJPECN = (BDECDKOIEJO)IHIJNGMLPPK.NGKDJOAJPGD;
		int num2 = (int)IHIJNGMLPPK.JOKJKBCBJAG("Potential");
		if (num2 == 0 || GGCNAAFDMME != num)
		{
			return;
		}
		HCMEGELGGDA hCMEGELGGDA = Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.EPNMLFLMPJF(GGCNAAFDMME);
		if (hCMEGELGGDA != null)
		{
			int num3 = hCMEGELGGDA.KFEFKPKMNBF;
			EKHCDKCPHLH.gameObject.SetActive(hCMEGELGGDA.ANALHNPJFKJ != 0);
			if (hCMEGELGGDA.ANALHNPJFKJ != 0)
			{
				BIPEIOFDBNB.FillAmount = 1f * (float)num3 / (float)hCMEGELGGDA.ANALHNPJFKJ;
			}
			if (num3 >= hCMEGELGGDA.ANALHNPJFKJ && hCMEGELGGDA.ANALHNPJFKJ != 0)
			{
				OKFLJFIDGIM?.SetBool("DeepBarFull", value: true);
			}
			else
			{
				OKFLJFIDGIM?.SetBool("DeepBarFull", value: false);
			}
			if (hCMEGELGGDA.ANALHNPJFKJ != 0 && num2 != 0)
			{
				KBOMPEJFOLI(lDAAMIJPECN, num, num2);
			}
		}
	}

	public void AMBANFAFCHA(bool IKAGEMOMDKO = false)
	{
		PLLJLHKLGAD eFGGFBHLIMG = EFGGFBHLIMG;
		if (IOGFBKLIEBA.CMDCHMKIDID)
		{
			EFGGFBHLIMG = PLLJLHKLGAD.withdrawSucc;
		}
		else if (!IOGFBKLIEBA.OHAAPMNAEPF)
		{
			EFGGFBHLIMG = PLLJLHKLGAD.actEnd;
		}
		else if (IOGFBKLIEBA.GFBBPOKJGNF != GFBBPOKJGNF.kAlive)
		{
			EFGGFBHLIMG = PLLJLHKLGAD.dead;
		}
		else
		{
			EFGGFBHLIMG = PLLJLHKLGAD.normal;
		}
		if (EFGGFBHLIMG != PLLJLHKLGAD.dead && eFGGFBHLIMG == PLLJLHKLGAD.dead)
		{
			PBJFIJINJDE();
		}
		CAHAJBAPFPH();
		FIMGGEEDDEF();
	}

	[IteratorStateMachine(typeof(KOCCLAOOHLO))]
	private IEnumerator EMOKGCBCMIF()
	{
		//yield-return decompiler failed: Could not find currentField
		return new KOCCLAOOHLO(0)
		{
			_003C_003E4__this = this
		};
	}

	public void IMLBFALAEKJ(Image HOLIGFLIEDK, bool FMKLDLMEPEO)
	{
		if (FMKLDLMEPEO)
		{
			PMAFIEGEGJB(HOLIGFLIEDK, 1f);
		}
		else
		{
			PMAFIEGEGJB(HOLIGFLIEDK, 0f);
		}
	}

	[IteratorStateMachine(typeof(DACCNKCHGJA))]
	private IEnumerator FBPGAIFODHD()
	{
		//yield-return decompiler failed: Could not find currentField
		return new DACCNKCHGJA(0)
		{
			_003C_003E4__this = this
		};
	}

	private void OEPKJGIADMC(HCMEGELGGDA MJCGECFOFLP)
	{
		_ = 4;
		/*Error near IL_0001: Unknown opcode: 0xFB*/;
	}

	public void FPNPPHIPMGF(bool FMDHHEJLPML)
	{
		if (MODGLOCFJCA)
		{
			if (FMDHHEJLPML)
			{
				GMGBFDPMBLE();
			}
			if (FMDHHEJLPML)
			{
				LLJMDMEOLKJ.SetActive(value: true);
				OKFLJFIDGIM?.ResetTrigger("FadeIn");
				OKFLJFIDGIM?.ResetTrigger("FadeOut");
				OKFLJFIDGIM?.SetTrigger("FadeIn");
			}
			else
			{
				OKFLJFIDGIM?.ResetTrigger("FadeIn");
				OKFLJFIDGIM?.ResetTrigger("FadeOut");
				OKFLJFIDGIM?.SetTrigger("FadeOut");
			}
		}
		else if (!FMDHHEJLPML)
		{
			LLJMDMEOLKJ.SetActive(FMDHHEJLPML);
		}
	}

	public void PMAFIEGEGJB(Image HOLIGFLIEDK, float NNLHKPCNNHF)
	{
		if (FDBOEAJODLL == null)
		{
			return;
		}
		_ = IOOPFNBJGCM;
		if ((bool)HOLIGFLIEDK && (bool)HOLIGFLIEDK.material && (bool)HOLIGFLIEDK.material.shader)
		{
			if (HOLIGFLIEDK.material.shader.name == "gf_shader/ui/gf_ui_desaturate")
			{
				HOLIGFLIEDK.material.SetFloat(IOOPFNBJGCM, NNLHKPCNNHF);
			}
			else if (NNLHKPCNNHF != 0f)
			{
				HOLIGFLIEDK.material = FDBOEAJODLL;
				FDBOEAJODLL.SetFloat(IOOPFNBJGCM, NNLHKPCNNHF);
			}
		}
	}

	private void GMGBFDPMBLE()
	{
		if (IOGFBKLIEBA.KFEFKPKMNBF >= IOGFBKLIEBA.ANALHNPJFKJ && IOGFBKLIEBA.ANALHNPJFKJ != 0)
		{
			OKFLJFIDGIM?.SetBool("DeepBarFull", value: true);
		}
		else
		{
			OKFLJFIDGIM?.SetBool("DeepBarFull", value: false);
		}
	}

	public void HDLDOEDBAOM(GJCCIOJHDLN NOAPKOLBNDF)
	{
		if (DEPDHNIBCJB != null && !DEPDHNIBCJB.LLLONELJNAG)
		{
			DEPDHNIBCJB.OFCHJEBIIKP();
		}
		FKOBNGJKGDA.gameObject.SetActive(value: true);
		if (NOAPKOLBNDF.BDECDKOIEJO == BDECDKOIEJO.Storage)
		{
			MGHAEOFFMOG.text = $"+{NOAPKOLBNDF.DNKINNAGKKE}";
		}
		else
		{
			MGHAEOFFMOG.text = $"-{NOAPKOLBNDF.DNKINNAGKKE}";
		}
		DEPDHNIBCJB = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(1f, (object BPHHALPPCME) =>
		{
			MGCHHEJLLCM();
		});
	}

	public void HKLJHEHMBNB(bool PPPEAFMFOCE)
	{
		MODGLOCFJCA = PPPEAFMFOCE;
	}

	public void OCJHPGDFPFE(bool IMBDBDFDNLH)
	{
		if (IOGFBKLIEBA.GFBBPOKJGNF == GFBBPOKJGNF.kAlive)
		{
			FKNFMFGFEJJ.interactable = !IMBDBDFDNLH;
		}
		AMBANFAFCHA();
	}

	public void AONDAFKHOGN()
	{
		if (KMAHFFNNFKK && LLJMDMEOLKJ.activeSelf && JMMHECICEAO.Count != 0)
		{
			HDLDOEDBAOM(JMMHECICEAO.Dequeue());
		}
	}

	private void PLODCPLOAKB()
	{
		OJMKFMBDIDM.fillAmount = 0f;
		FKNFMFGFEJJ.enabled = true;
		FKNFMFGFEJJ.interactable = true;
		GameRoot.Instance.StartCoroutineSys(EMOKGCBCMIF());
		IMLBFALAEKJ(FJFJHNBDGDA, FMKLDLMEPEO: true);
	}

	[IteratorStateMachine(typeof(GEJPACGOPPG))]
	private IEnumerator BLABHANKOPB()
	{
		//yield-return decompiler failed: Could not find currentField
		return new GEJPACGOPPG(0)
		{
			_003C_003E4__this = this
		};
	}

	public void IKEJHHGJEMI()
	{
		KMAHFFNNFKK = true;
		AONDAFKHOGN();
		GMGBFDPMBLE();
		OKFLJFIDGIM?.ResetTrigger("FadeOut");
		OKFLJFIDGIM?.ResetTrigger("FadeIn");
		OKFLJFIDGIM?.SetTrigger("FadeIn");
	}

	public void JDILFIPPPDL(HCMEGELGGDA MJCGECFOFLP, int JFDBEBMJNEE, bool PKMOINEKCNC = false)
	{
		IOGFBKLIEBA = MJCGECFOFLP;
		GGCNAAFDMME = MJCGECFOFLP.GPNEDNDNELJ;
		FPNPPHIPMGF(FMDHHEJLPML: true);
		if (IOGFBKLIEBA.GKIBOEFGHHH == Singleton<OGNDAJIEOHA>.Instance.PLPMIMIMGCB)
		{
			FJFJHNBDGDA.sprite = APCFNMEIDEM.MGDHICNJGFG(IOGFBKLIEBA.BOJNNPENBGF.NMNNDHHFFIC, IOGFBKLIEBA.BOJNNPENBGF.BFBADFOJAOI);
		}
		else
		{
			FJFJHNBDGDA.sprite = APCFNMEIDEM.MGDHICNJGFG(IOGFBKLIEBA.BOJNNPENBGF.NMNNDHHFFIC, IOGFBKLIEBA.BOJNNPENBGF.BFBADFOJAOI);
		}
		if (MJCGECFOFLP.BOJNNPENBGF.LPONIGMCBGN > 0)
		{
			NJEACMNLNFB dataById = LKPKEOCIFAI.POFLOCECNIK.GetDataById(MJCGECFOFLP.BOJNNPENBGF.LPONIGMCBGN);
			if (dataById != null)
			{
				IFNOMJCNEDL.sprite = APCFNMEIDEM.NICJEEFJIAD(dataById.HJANMMINPGN);
			}
		}
		if (PKMOINEKCNC)
		{
			KNAJPPNIMLK();
		}
		JGLHEDJMCBK.text = $"F{JFDBEBMJNEE + 1}";
		CCLNEGHMPOF.text = MJCGECFOFLP.BOJNNPENBGF.HEAKDELLBPK;
		AMBANFAFCHA();
		LLKLHODCNGO();
		OEPKJGIADMC(MJCGECFOFLP);
		KPGAMDGOFDE.Clear();
		KPGAMDGOFDE.Add(MJCGECFOFLP.PMLGOPCMMLM(JBIKOJNGKIP.NormalSkill));
		KPGAMDGOFDE.Add(MJCGECFOFLP.PMLGOPCMMLM(JBIKOJNGKIP.SuperSkill));
		KPGAMDGOFDE.Add(MJCGECFOFLP.PMLGOPCMMLM(JBIKOJNGKIP.ActiveSkill2));
		KPGAMDGOFDE.Add(MJCGECFOFLP.PMLGOPCMMLM(JBIKOJNGKIP.Passive));
	}

	public void GFBJCNBKEMP()
	{
		KMAHFFNNFKK = false;
		OKFLJFIDGIM?.ResetTrigger("FadeIn");
		OKFLJFIDGIM?.ResetTrigger("FadeOut");
		OKFLJFIDGIM?.SetTrigger("FadeOut");
	}

	public void LLKLHODCNGO()
	{
		if (IOGFBKLIEBA != null && EFGGFBHLIMG != PLLJLHKLGAD.dead)
		{
			OJMKFMBDIDM.fillAmount = (float)IOGFBKLIEBA.FNLEFMLEHNK / (float)IOGFBKLIEBA.BOLNHJPCGLC;
			int num = IOGFBKLIEBA.JMJGDAGECHD(DevelopProperty.ShieldHp);
			int num2 = IOGFBKLIEBA.JMJGDAGECHD(DevelopProperty.MaxShieldHp, GMBJCDEDILC: true);
			float fillAmount = ((num2 != 0) ? ((float)num / (float)num2) : 0f);
			DHFMOKMACHM.fillAmount = fillAmount;
			DPGKDDONNPL.text = $"{IOGFBKLIEBA.FNLEFMLEHNK}/{IOGFBKLIEBA.BOLNHJPCGLC}";
		}
		else
		{
			if (IOGFBKLIEBA != null)
			{
				DPGKDDONNPL.text = string.Format("<color=#{0}>{1}</color>/{2}", "FF5E41", IOGFBKLIEBA.FNLEFMLEHNK, IOGFBKLIEBA.BOLNHJPCGLC);
			}
			OJMKFMBDIDM.fillAmount = 0f;
		}
	}

	private void FIMGGEEDDEF()
	{
		_ = 4;
		/*Error near IL_0001: Unknown opcode: 0xFB*/;
	}

	private void GLEJHHPMKEI()
	{
		if (!IOGFBKLIEBA.LADOMFNPHAO)
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(5001203u, IOGFBKLIEBA);
		}
	}
}
