using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using CustomLive2d;
using Live2D.Cubism.Rendering.Masking;
using UI.MultiPlatform;
using UnityEngine;
using UnityEngine.UI;
using Utage;

public class AdvEngineController : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class BMOBFFPIEAM
	{
		public string Label;

		public Func<AdvImportScenarioSheet, bool> _003C_003E9__2;

		public Func<AdvImportBook, bool> _003C_003E9__1;

		internal bool AEPJLODCMIG(AdvImportBook d)
		{
			if (d != null)
			{
				return d.ImportGridList.Any((AdvImportScenarioSheet g) => g?.Name.Contains(Label) ?? false);
			}
			return false;
		}

		internal bool AOCIALJNBBH(AdvChapterData c)
		{
			if (c != null)
			{
				return c.DataList.Any((AdvImportBook d) => d != null && d.ImportGridList.Any((AdvImportScenarioSheet g) => g?.Name.Contains(Label) ?? false));
			}
			return false;
		}

		public BMOBFFPIEAM()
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

		internal bool HPIOHAPJDFM(AdvImportScenarioSheet g)
		{
			return g?.Name.Contains(Label) ?? false;
		}
	}

	[CompilerGenerated]
	private sealed class KBJPAPCHNDI : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public AdvEngineController _003C_003E4__this;

		public string label;

		public int page;

		public Action onComplete;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0004: Stack underflow*/ >= /*Error near IL_0002: ldloc 1 (out-of-bounds)*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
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
				if (/*Error near IL_0004: Stack underflow*/ >= /*Error near IL_0002: ldloc 1 (out-of-bounds)*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		[DebuggerHidden]
		public KBJPAPCHNDI(int _003C_003E1__state)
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
			AdvEngineController advEngineController = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				advEngineController.GCKEKIHDCJN = true;
				advEngineController.PLPPMFNOBAO.StartScenario(label, page);
				break;
			case 1:
				_003C_003E1__state = -1;
				break;
			}
			if (!advEngineController.PLPPMFNOBAO.IsEndOrPauseScenario)
			{
				advEngineController.GCKEKIHDCJN = false;
				_003C_003E2__current = null;
				_003C_003E1__state = 1;
				return true;
			}
			if (onComplete != null)
			{
				onComplete();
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

	public static AdvEngineController inst;

	[SerializeField]
	protected AdvEngine advEngine;

	[SerializeField]
	protected AdvEngineStarter starter;

	[SerializeField]
	protected AdvAudioSpectrum advAudioSpectrum;

	[SerializeField]
	private Camera bg;

	public GFButton checkAuto;

	public bool isAutoPlay;

	public static int CommanderHintID = 100;

	private CubismMaskTexture OEDHIAOFDFF;

	private Material FBKMNHGMCEP;

	private Material ADMOHOIALJI;

	public CustomLive2dMaskCommandBuffer customLive2dMaskCommandBuffer;

	[CompilerGenerated]
	private bool JOFJIJJPMBP__BackingField;

	private float ODGFMPHHFOE = -1f;

	private Image IFOCBMCPLKL;

	private Animator GHPHAOMLMKI;

	private GFPSHintContainer MJKNMINNLPE;

	[CompilerGenerated]
	private bool LJDGEDHADHJ__BackingField;

	public static AdvEngineController IMEHFOJFKKB => inst;

	public AdvEngine PLPPMFNOBAO => advEngine;

	public AdvEngineStarter GFNJKEABLFD => starter;

	public AdvAudioSpectrum OKCDJDLCAGH => advAudioSpectrum;

	public CubismMaskTexture JKMJLEEHILA => OEDHIAOFDFF;

	public Material EDPHPKPNMKK => FBKMNHGMCEP;

	public Material FMLIMIIDNLP => ADMOHOIALJI;

	public bool GCKEKIHDCJN
	{
		[CompilerGenerated]
		get
		{
			return JOFJIJJPMBP__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			JOFJIJJPMBP__BackingField = value;
		}
	}

	public bool CNDMLFAJJMA
	{
		[CompilerGenerated]
		get
		{
			return LJDGEDHADHJ__BackingField;
		}
		[CompilerGenerated]
		set
		{
			LJDGEDHADHJ__BackingField = value;
		}
	}

	private void Awake()
	{
		inst = gameObject.GetComponent<AdvEngineController>();
		IFOCBMCPLKL = checkAuto.transform.Find("ImgIcon").GetComponent<Image>();
		GHPHAOMLMKI = checkAuto.transform.GetComponent<Animator>();
		EDCJDKCLNMH();
		isAutoPlay = PlayerPrefs.GetInt(Singleton<AccountNetCmdHandler>.Instance.GetUID() + EGEKMMDHLGO.LKLNBFFNMON) == 1;
		advEngine.Config.IsAutoBrPage = isAutoPlay;
		JLOFMHHFLBB();
	}

	private void Update()
	{
	}

	private void EDCJDKCLNMH()
	{
		GameObject gameObject = UIElementSwitch.OANLFLLJLIJ(checkAuto);
		if (gameObject != null)
		{
			MJKNMINNLPE = gameObject.GetComponent<GFPSHintContainer>();
		}
	}

	public void MPCIAPBDOEF(float GMLNMKJCLGK)
	{
		if (ODGFMPHHFOE < 0f)
		{
			ODGFMPHHFOE = PLPPMFNOBAO.Config.MessageSpeed;
		}
		PLPPMFNOBAO.Config.MessageSpeed = GMLNMKJCLGK;
	}

	private void OnDestroy()
	{
		inst = null;
		global::MHBIAGNFBKD<KCEMGIFGEAP>.EEHDNOKMDPB().GCOIBHGFMOC();
	}

	private void BKENGDJKEJM()
	{
	}

	private void Start()
	{
		BOMPOBOAJCD();
		GAEJABLIOEB();
	}

	public void IGNNHHJGMAI(bool IDJOLHPECMD)
	{
		advAudioSpectrum.gameObject.SetActive(IDJOLHPECMD && !CNDMLFAJJMA);
	}

	public void KLNMDGINDBL(string NKBLLIDEIHL, int LHKIBIICEFP, Action NBMEINEPCOJ, Action BIOOPLBMKHE)
	{
		KLNMDGINDBL(NKBLLIDEIHL, LHKIBIICEFP, null, NBMEINEPCOJ, BIOOPLBMKHE);
	}

	public void FOIPOIGNBKP()
	{
		if (ODGFMPHHFOE >= 0f)
		{
			PLPPMFNOBAO.Config.MessageSpeed = ODGFMPHHFOE;
		}
	}

	public void BOMPOBOAJCD()
	{
		if (isAutoPlay)
		{
			if (NCLIFGJMABN.HMPIAHGAOHN())
			{
				if (MJKNMINNLPE == null)
				{
					EDCJDKCLNMH();
				}
				if (MJKNMINNLPE != null)
				{
					MJKNMINNLPE.DMHCGNACDFI(710082);
				}
			}
			else
			{
				GHPHAOMLMKI.SetBool("Auto", value: true);
			}
		}
		else if (NCLIFGJMABN.HMPIAHGAOHN())
		{
			if (MJKNMINNLPE == null)
			{
				EDCJDKCLNMH();
			}
			if (MJKNMINNLPE != null)
			{
				MJKNMINNLPE.DMHCGNACDFI(109002);
			}
		}
		else
		{
			GHPHAOMLMKI.SetBool("Auto", value: false);
			IFOCBMCPLKL.transform.localRotation = Quaternion.identity;
		}
		advEngine.MessageWindowManager.CurrentWindow?.MessageWindow?.SwitchAutoAni(isAutoPlay);
	}

	public void KLNMDGINDBL(string NKBLLIDEIHL, int LHKIBIICEFP)
	{
		StartCoroutine(IGPHODEPBDC(NKBLLIDEIHL, LHKIBIICEFP, null));
	}

	private void GAEJABLIOEB()
	{
		global::MHBIAGNFBKD<KCEMGIFGEAP>.EEHDNOKMDPB().LPGHBBNLIFA();
	}

	public void OnTapSkip()
	{
		IONHDDLBOPP iONHDDLBOPP = Singleton<FBMILMFLJFI>.Instance.FCEJBCNIDFE<IONHDDLBOPP>();
		if (iONHDDLBOPP != null)
		{
			iONHDDLBOPP.KFCKJCKGPOE = true;
		}
		if (!advEngine.IsEndScenario)
		{
			advEngine.EndScenario();
		}
	}

	public void LMNDIBMPBNI()
	{
		StartCoroutine(GFNJKEABLFD.LoadEngineAsync(() =>
		{
			UnityEngine.Debug.LogError("载入失败！");
		}));
	}

	private bool NJEDAEEGNBA(string MJLOJFKOEED)
	{
		BMOBFFPIEAM CS_0024_003C_003E8__locals2 = new BMOBFFPIEAM();
		CS_0024_003C_003E8__locals2.Label = MJLOJFKOEED;
		return starter.Scenarios.Chapters.Exists((AdvChapterData c) => c != null && c.DataList.Any((AdvImportBook d) => d != null && d.ImportGridList.Any((AdvImportScenarioSheet g) => g?.Name.Contains(CS_0024_003C_003E8__locals2.Label) ?? false)));
	}

	[IteratorStateMachine(typeof(KBJPAPCHNDI))]
	private IEnumerator IGPHODEPBDC(string NKBLLIDEIHL, int LHKIBIICEFP, Action NBMEINEPCOJ)
	{
		//yield-return decompiler failed: Could not find currentField
		return new KBJPAPCHNDI(0)
		{
			_003C_003E4__this = this,
			label = NKBLLIDEIHL,
			page = LHKIBIICEFP,
			onComplete = NBMEINEPCOJ
		};
	}

	protected virtual void LateUpdate()
	{
	}

	public void AOOMJIOKDJI(bool GLJODAEEPPA)
	{
		if (bg != null)
		{
			bg.backgroundColor = (GLJODAEEPPA ? Color.clear : Color.black);
		}
	}

	public void KLNMDGINDBL(string NKBLLIDEIHL, int LHKIBIICEFP, Action NBMEINEPCOJ)
	{
		string text = NKBLLIDEIHL;
		if (Singleton<AccountNetCmdHandler>.Instance.FMGODIJHCAL != 0)
		{
			text = ((Singleton<AccountNetCmdHandler>.Instance.FMGODIJHCAL != 2) ? ("JP_" + NKBLLIDEIHL) : ("EN_" + NKBLLIDEIHL));
		}
		else
		{
			text = "CN_" + NKBLLIDEIHL;
		}
		if (starter.Scenarios == null || starter.Scenarios.Chapters == null)
		{
			UnityEngine.Debug.LogError("AVG异常，Scenarios/Chapters为空");
			NBMEINEPCOJ();
		}
		else if (NJEDAEEGNBA(text))
		{
			StartCoroutine(IGPHODEPBDC(text, LHKIBIICEFP, NBMEINEPCOJ));
		}
		else if (NJEDAEEGNBA(NKBLLIDEIHL))
		{
			StartCoroutine(IGPHODEPBDC(NKBLLIDEIHL, LHKIBIICEFP, NBMEINEPCOJ));
		}
		else
		{
			UnityEngine.Debug.Log("未找到对应的剧情：" + NKBLLIDEIHL + "！ 请检查 Adv.scenarios 及相关 .chapter.asset配置文件");
			NBMEINEPCOJ();
		}
	}

	private void JLOFMHHFLBB()
	{
		LanguageManagerBase instance = LanguageManagerBase.Instance;
		switch (GameRoot.Instance.LanguageType)
		{
		case DMKMMCGGAKC.CN:
			instance.CurrentLanguage = "ChineseSimplified";
			break;
		case DMKMMCGGAKC.JA_JP:
			instance.CurrentLanguage = "Japanese";
			break;
		case DMKMMCGGAKC.EN_US:
			instance.CurrentLanguage = "English";
			break;
		case DMKMMCGGAKC.KO_KR:
			break;
		}
	}

	public void KLNMDGINDBL(string NKBLLIDEIHL, int LHKIBIICEFP, Action GIINMGPHJHD, Action NBMEINEPCOJ, Action BIOOPLBMKHE)
	{
		if (string.IsNullOrEmpty(NKBLLIDEIHL))
		{
			BIOOPLBMKHE?.Invoke();
			UnityEngine.Debug.LogErrorFormat("シナリオラベルが空です");
			return;
		}
		if (NKBLLIDEIHL.get_Chars(0) == '*')
		{
			NKBLLIDEIHL = NKBLLIDEIHL.Substring(1);
		}
		if (PLPPMFNOBAO.DataManager.FindScenarioData(NKBLLIDEIHL) == null)
		{
			BIOOPLBMKHE?.Invoke();
			UnityEngine.Debug.LogErrorFormat("{0}はまだロードされていないか、存在しないシナリオです", NKBLLIDEIHL);
		}
		else
		{
			GIINMGPHJHD?.Invoke();
			KLNMDGINDBL(NKBLLIDEIHL, LHKIBIICEFP, NBMEINEPCOJ);
		}
	}

	public virtual void OnTapAuto()
	{
		isAutoPlay = !isAutoPlay;
		advEngine.Config.IsAutoBrPage = isAutoPlay;
		PlayerPrefs.SetInt(Singleton<AccountNetCmdHandler>.Instance.GetUID() + EGEKMMDHLGO.LKLNBFFNMON, isAutoPlay ? 1 : 0);
		BOMPOBOAJCD();
	}

	public void OMAAAOABIMI()
	{
		IONHDDLBOPP iONHDDLBOPP = Singleton<FBMILMFLJFI>.Instance.FCEJBCNIDFE<IONHDDLBOPP>();
		if (iONHDDLBOPP != null)
		{
			iONHDDLBOPP.MAAAEGGLGON = iONHDDLBOPP.KDAAKOENDAD - 1;
			iONHDDLBOPP.KFCKJCKGPOE = true;
		}
		if (!advEngine.IsEndScenario)
		{
			advEngine.EndScenario();
		}
	}
}
