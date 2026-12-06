using System;
using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Threading;
using Common.Debug;
using CommonFrameWork;
using GF2.Message;
using GF2.SDK;
using LitJson;
using LogEngine;
using MICASDK;
using Playstation.SDKBridge;
using StaticTable;
using UnityEngine;
using UnityEngine.Profiling;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;
using Utage;
using XLua.LuaUiBind;

public class LoginNew : MonoBehaviour
{
	public class CDBABFHOICG : ILogHelper
	{
		public struct CMJDPGOLEJO(eLogLevel JJDBINEHHEK, object DKMPBDOFJNA, string OKCDJEBPNLL)
		{
			public eLogLevel CBLHHMLLKCE = JJDBINEHHEK;

			public string FDGEILFLDCM = DKMPBDOFJNA?.ToString();

			public string OCECKAFCOOI = OKCDJEBPNLL;
		}

		private static ConcurrentQueue<CMJDPGOLEJO> GGDPCEIMKMD = new ConcurrentQueue<CMJDPGOLEJO>();

		public void Log(LogLevel JJDBINEHHEK, object GFNKLLBLKLK)
		{
			switch (JJDBINEHHEK)
			{
			case LogLevel.Debug:
				GGDPCEIMKMD.Enqueue(new CMJDPGOLEJO(eLogLevel.eLOG_DEBUG, GFNKLLBLKLK, null));
				break;
			case LogLevel.Info:
				GGDPCEIMKMD.Enqueue(new CMJDPGOLEJO(eLogLevel.eLOG_INFO, GFNKLLBLKLK, null));
				break;
			case LogLevel.Warn:
				GGDPCEIMKMD.Enqueue(new CMJDPGOLEJO(eLogLevel.eLOG_WARNING, GFNKLLBLKLK, null));
				break;
			case LogLevel.Error:
				GGDPCEIMKMD.Enqueue(new CMJDPGOLEJO(eLogLevel.eLOG_ERROR, GFNKLLBLKLK, StackTraceUtility.ExtractStackTrace()));
				break;
			}
		}

		public void Update()
		{
			CMJDPGOLEJO result;
			while (GGDPCEIMKMD.TryDequeue(out result))
			{
				switch (result.CBLHHMLLKCE)
				{
				case eLogLevel.eLOG_DEBUG:
				case eLogLevel.eLOG_WARNING:
					break;
				case eLogLevel.eLOG_INFO:
					LoggerHelper.Info(result.FDGEILFLDCM);
					break;
				case eLogLevel.eLOG_ERROR:
				case eLogLevel.eLOG_EXCEPT:
				case eLogLevel.eLOG_CRITICAL:
					LoggerHelper.Error(result.FDGEILFLDCM + "\r\n" + result.OCECKAFCOOI);
					break;
				default:
					throw new ArgumentOutOfRangeException();
				}
			}
		}

		public CDBABFHOICG()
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

	public class JKHBFLLFHFA : TraceListener
	{
		public unsafe override void Write(string IHIJNGMLPPK)
		{
			//IL_0003: Invalid comparison between Unknown and I4
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0005: Stack underflow*/ != 3)
			{
				/*Error: Invalid branch target*/;
			}
			if (*(byte*)(*(short*)(nint)/*Error near IL_0006: Stack underflow*/) < 3)
			{
				/*Error: Invalid branch target*/;
			}
			_ = *(long*)(nint)/*Error near IL_000c: Stack underflow*/;
			/*Error: End of method reached without returning.*/;
		}

		public unsafe override void WriteLine(string IHIJNGMLPPK)
		{
			//IL_0003: Invalid comparison between Unknown and I4
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0005: Stack underflow*/ != 3)
			{
				/*Error: Invalid branch target*/;
			}
			if (*(byte*)(*(short*)(nint)/*Error near IL_0006: Stack underflow*/) < 3)
			{
				/*Error: Invalid branch target*/;
			}
			_ = *(long*)(nint)/*Error near IL_000c: Stack underflow*/;
			/*Error: End of method reached without returning.*/;
		}
	}

	private class HEGMILNMMGC : JHGPNNCAFPP
	{
		public void DCKLJNEPDFE()
		{
		}

		public void AFHJOJLCELP()
		{
			Profiler.EndThreadProfiling();
		}

		public void PNDHHMMGPEB(string LOFOELMBDBM)
		{
		}

		public HEGMILNMMGC()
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

		public void OGOLAIEEJID(string LOFOELMBDBM)
		{
		}
	}

	[CompilerGenerated]
	private sealed class KNPBPOBHOAE
	{
		public Dictionary<string, string> serverDic;

		public LoginNew _003C_003E4__this;

		internal void AGFBAMLELLK(string serverName)
		{
			HMOAEGPCOLE CS_0024_003C_003E8__locals7 = new HMOAEGPCOLE();
			CS_0024_003C_003E8__locals7.CS_0024_003C_003E8__locals1 = this;
			CS_0024_003C_003E8__locals7.serverName = serverName;
			if (serverDic.ContainsKey(CS_0024_003C_003E8__locals7.serverName))
			{
				_003C_003E4__this.EAMEDOBFOEH(() =>
				{
					CS_0024_003C_003E8__locals7.CS_0024_003C_003E8__locals1._003C_003E4__this.OCNEJDJFJAC(CS_0024_003C_003E8__locals7.serverName, CS_0024_003C_003E8__locals7.CS_0024_003C_003E8__locals1.serverDic.get_Item(CS_0024_003C_003E8__locals7.serverName));
				});
			}
		}

		public KNPBPOBHOAE()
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
	private sealed class HMOAEGPCOLE
	{
		public string serverName;

		public KNPBPOBHOAE CS_0024_003C_003E8__locals1;

		public HMOAEGPCOLE()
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

		internal void DAKGJKEBNEJ()
		{
			CS_0024_003C_003E8__locals1._003C_003E4__this.OCNEJDJFJAC(serverName, CS_0024_003C_003E8__locals1.serverDic.get_Item(serverName));
		}
	}

	[CompilerGenerated]
	private sealed class IBJCCPBLCAH
	{
		public Action callback;

		public IBJCCPBLCAH()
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

		internal void ILFPOGMEOCA(object param)
		{
			callback?.Invoke();
		}
	}

	[CompilerGenerated]
	private sealed class EBDDFLKJDKM : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public float timer;

		public LoginNew _003C_003E4__this;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xAA*/;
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
				/*Error near IL_0002: Unknown opcode: 0xAA*/;
			}
		}

		[DebuggerHidden]
		public EBDDFLKJDKM(int _003C_003E1__state)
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
			LoginNew loginNew = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				_003C_003E2__current = new WaitForSeconds(timer);
				_003C_003E1__state = 1;
				return true;
			case 1:
				_003C_003E1__state = -1;
				loginNew.FCIOKLIGPEO();
				if (!KBEBLHEANKM.JMCMDBIOGOP())
				{
					break;
				}
				goto IL_0070;
			case 2:
				{
					_003C_003E1__state = -1;
					goto IL_0070;
				}
				IL_0070:
				if (!loginNew.POEOGLGKANI)
				{
					_003C_003E2__current = null;
					_003C_003E1__state = 2;
					return true;
				}
				loginNew.UILoginPanel.SetActive(value: true);
				loginNew.mButtonLogin.gameObject.SetActive(value: true);
				break;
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
	private sealed class NCGJCMPIAIG
	{
		public LoginNew _003C_003E4__this;

		public List<ServerInfoData> list;

		public NCGJCMPIAIG()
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

		internal void PJPDKMOJHGL(int index)
		{
			_003C_003E4__this.GJJEDHEGMHB(list.get_Item(index));
		}
	}

	[CompilerGenerated]
	private sealed class GFEMMBLMIMI : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public LoginNew _003C_003E4__this;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((nuint)((sbyte[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] >= (nuint)unchecked((nint)null))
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
				if ((nuint)((sbyte[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] >= (nuint)unchecked((nint)null))
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		[DebuggerHidden]
		public GFEMMBLMIMI(int _003C_003E1__state)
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
			LoginNew kLEKEKBHFIK = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				_003C_003E2__current = new WaitForSeconds(0.1f);
				_003C_003E1__state = 1;
				return true;
			case 1:
				_003C_003E1__state = -1;
				Singleton<MessageSystemEx>.Instance.SendMessage(new DNJBEJGCEKM(4004u, kLEKEKBHFIK, null));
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
	private sealed class FNKIKGAKKDP
	{
		public LoginNew _003C_003E4__this;

		public string tablePath;

		public DMKMMCGGAKC languageType;

		internal void GNBCBNKMHME(object o)
		{
			CancellationToken fLJLLILPOHI = (CancellationToken)o;
			if (fLJLLILPOHI.IsCancellationRequested)
			{
				_003C_003E4__this.POEOGLGKANI = true;
				return;
			}
			Singleton<ResUpdateSys>.Instance.HJNODPCGDKE(tablePath, languageType, fLJLLILPOHI);
			_003C_003E4__this.POEOGLGKANI = true;
			_003C_003E4__this.EADBJIIFBLO?.Cancel();
			_003C_003E4__this.EADBJIIFBLO = null;
		}

		public FNKIKGAKKDP()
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

	public Transform serverRoot;

	public Text serverTag;

	public Text serverCurrent;

	public Button serverSelectBtn;

	public Transform UpdatePanel;

	private AIKLNPLNJJL EJHMFABJAHG;

	private Text LIJHOIDIKBE;

	private Text PHOEKHJNPFL;

	private SmoothMask BOLABKBLEEL;

	private Text JIPLKIOJCBJ;

	public Button mButtonLogin;

	public Transform mTransStartGame;

	public Transform mTransReconnect;

	public Transform mTransCustomService;

	public Button mButtonCustomService;

	public Button mSwitchAccount;

	public Transform mVideoBG;

	public Button mButtonAudio;

	public Transform AudioSettingRoot;

	public Button mButtonCloseAudioSetting;

	public Button mButtonUser;

	public Button CahceClear;

	public Toggle mNewToggle;

	public InputField mAccount;

	public GameObject LoginUI;

	public GameObject UILoginPanel;

	public Toggle LoginToggle;

	public Toggle ResolutionToggle;

	[SerializeField]
	private Toggle SkipTutorialToggle;

	[SerializeField]
	private GameObject IsOnGo;

	public GameObject TestUIRoot;

	public Dropdown mDropdown;

	public Text VersionText;

	public Text ResourceText;

	public Button mUIContainerExitGame;

	private ResUpdateSys.DAOEPPJPCAD DCNCKLOKFJM;

	public Button mAgeTipBtn;

	public Button mCloseAgeTipBtn;

	public GameObject mAgeTipUIObj;

	public Text mAgeTipContentText;

	public Text mAgeTipTitleText;

	public Text mCloseAgeTipBtnText;

	public ScrollRect mAgeTipUIScroll;

	public Text mVersionText;

	public Text mEditionNoText;

	public GameObject mSelectServerObj;

	public Button mSelectServerBtn;

	public GameObject mAlienChannelRootLogo;

	public GameObject mAppropriateAgeTipLogo;

	public GameObject mAppLogo;

	public GameObject mChinaCopyRight;

	public GameObject mAlienCopyRight;

	private Font FPKPGBNDGHO;

	public const string LoadingMovieKey = "LoadingMovie";

	public const string TitleAudioSuffixKey = "TitleAudioSuffix";

	private EFEHBNBJBFI.OLLBPPGBNME ENIGPCLAEJD;

	private EFEHBNBJBFI.ANDNEEEHJGC JPCAHJOELKI;

	private bool AAAJIOOGOOO;

	private bool LHPLMCOKFKJ;

	private string ACACBIKBHMF = string.Empty;

	private float HODHKFMKAKA;

	private AJKNCHEJGEA NPGMHILJIPO;

	private bool LGAAPJOIIJE;

	private bool POEOGLGKANI;

	private CancellationTokenSource EADBJIIFBLO;

	private bool JHAEDFMNIJO;

	private int NLCJHBJBBMD;

	private GameObject INPKOAGFBIJ;

	private JIPFPJEFHPM AMKHHEKMAAE;

	private void NAKJMJIOCFD(DNJBEJGCEKM DKMPBDOFJNA)
	{
		CCIPGEHHCMN();
	}

	[CompilerGenerated]
	private void NOMPOFJCPGN(object GACKLBCIBDH)
	{
		mAgeTipUIScroll.content.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, mAgeTipContentText.rectTransform.rect.height + 20f);
	}

	private void HFELBKJEDLH(DNJBEJGCEKM DKMPBDOFJNA)
	{
		CNPMFJIPHMD cNPMFJIPHMD = LKPKEOCIFAI.FNGEMGGMCKE[0];
		if (cNPMFJIPHMD != null)
		{
			string text = cNPMFJIPHMD.BFAAGMMEFHM;
			if (PlayerPrefs.HasKey("LoadingMovie"))
			{
				if (PlayerPrefs.GetString("LoadingMovie") != text)
				{
					PlayerPrefs.SetString("LoadingMovie", text);
					PlayerPrefs.Save();
				}
			}
			else
			{
				PlayerPrefs.SetString("LoadingMovie", text);
				PlayerPrefs.Save();
			}
			CriSimpleVideoPlayer component = mVideoBG.GetComponent<CriSimpleVideoPlayer>();
			if (component.DDBEIDNCDON() != text)
			{
				if (!KBEBLHEANKM.JMCMDBIOGOP())
				{
					component.OFCHJEBIIKP();
				}
				component.ODCNFLOPNOL();
			}
		}
		AFEALKIENGO aFEALKIENGO = LKPKEOCIFAI.IJPCJMCDEBM[0];
		if (aFEALKIENGO == null)
		{
			return;
		}
		string text2 = aFEALKIENGO.BOOKJAMNFIJ;
		if (PlayerPrefs.HasKey("TitleAudioSuffix"))
		{
			if (PlayerPrefs.GetString("TitleAudioSuffix") != text2)
			{
				PlayerPrefs.SetString("TitleAudioSuffix", text2);
				PlayerPrefs.Save();
			}
		}
		else
		{
			PlayerPrefs.SetString("TitleAudioSuffix", text2);
			PlayerPrefs.Save();
		}
	}

	[IteratorStateMachine(typeof(GFEMMBLMIMI))]
	public IEnumerator NHEABKCHNIJ()
	{
		//yield-return decompiler failed: Could not find currentField
		return new GFEMMBLMIMI(0)
		{
			_003C_003E4__this = this
		};
	}

	private void EFNJBOJCKOP(GameObject BPNAMLNEDMJ)
	{
		mAgeTipUIObj.transform.Find("Root").GetComponent<Animator>().SetTrigger("ComDialog_FadeOut");
		Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.33f, (object GACKLBCIBDH) =>
		{
			mAgeTipUIObj.SetActive(value: false);
		});
	}

	private void PIAGKMKGPKM()
	{
		if (KBEBLHEANKM.LHPJEEKKJCE())
		{
			Text component = mTransStartGame.Find(OMDFJIJGIBD()).GetComponent<Text>();
			if (component.font == null && FPKPGBNDGHO != null)
			{
				component.font = FPKPGBNDGHO;
			}
			FontUtils.TryChangeTextFontToJP(component);
		}
	}

	private void NDOGPNDLJBE(DNJBEJGCEKM DKMPBDOFJNA)
	{
		ENIGPCLAEJD = null;
		AAAJIOOGOOO = false;
	}

	private void DJIHNCAJBFC(DNJBEJGCEKM IHIJNGMLPPK)
	{
		PPIDNOIKHBD();
		MCFGENLMFNL();
	}

	private void PGNAMCOGJLA()
	{
	}

	private void JGONEMDEOBE()
	{
		if (KBEBLHEANKM.BMFEIGNDHHH())
		{
			GameSettingConfig.DeleteKey("SDKLogin");
		}
		Singlet<PlatformLoginManager>.Instance.SwitchAccount();
	}

	private void IIKOGNBABOE(DNJBEJGCEKM DKMPBDOFJNA)
	{
		JPCAHJOELKI = DKMPBDOFJNA.PGLIFEADPLM as EFEHBNBJBFI.ANDNEEEHJGC;
		string languageStringContent = LanguageDataManager.Instance.GetLanguageStringContent(19L);
		ulong num = JPCAHJOELKI.EKLEGKFHHJK();
		ONLJHMKAACK(languageStringContent, 0f, 0f, num);
		LHPLMCOKFKJ = true;
	}

	private void IFEAFGKCJFI()
	{
		if (NLCJHBJBBMD != 0)
		{
			try
			{
				if (ClientConfig.ResVersion.Res < NLCJHBJBBMD)
				{
					ResUtils.KMEPOBHIEGG kMEPOBHIEGG = ResUtils.POLCJAFBJDB(NLCJHBJBBMD);
					if (kMEPOBHIEGG == ResUtils.KMEPOBHIEGG.Finish)
					{
						INPKOAGFBIJ?.SetActive(value: false);
					}
					else
					{
						BDLOGGCEMMG();
						if (INPKOAGFBIJ != null)
						{
							INPKOAGFBIJ.SetActive(value: true);
							Transform transform = INPKOAGFBIJ.transform.Find("Btn_Preload");
							if (transform != null)
							{
								transform.GetComponent<Button>().onClick.AddListener(OEFGLJCANAN);
							}
							Text text = INPKOAGFBIJ.transform.Find("GrpTip/Text_Preload")?.GetComponent<Text>();
							if (!Singleton<ResUpdateSys>.Instance.IJIDOKGHBAP)
							{
								Singleton<ResUpdateSys>.Instance.LoadStaticTablePB();
							}
							if (kMEPOBHIEGG == ResUtils.KMEPOBHIEGG.Downloading)
							{
								if (text != null)
								{
									text.text = HOMJKCMHFCE.OEFJKLGKDEC(80417);
								}
							}
							else if (text != null)
							{
								text.text = HOMJKCMHFCE.OEFJKLGKDEC(80416);
							}
						}
					}
				}
				else if (INPKOAGFBIJ != null)
				{
					INPKOAGFBIJ.SetActive(value: false);
				}
				return;
			}
			catch (Exception ex)
			{
				LoggerHelper.Error("Init PreDownloadRes Error:" + ex.Message);
				return;
			}
		}
		if (INPKOAGFBIJ != null)
		{
			INPKOAGFBIJ.SetActive(value: false);
		}
	}

	private void Start()
	{
		ENKEEEGOHLP();
		HKAONKEPGPF();
		IOAHPGBIFOF();
		MAPCNFCJKGM();
		EHLFBKFEEHF();
		OFBOFOMFFOC();
		BBNECEFAJMC();
		BKLNOBHICGJ();
		AIBNMEKAEOB();
		GBEOLMPBHPO();
		EKPIAOALIOB();
	}

	private void LJDLBNBMONH(string DKMPBDOFJNA, float CJKIMHCCNEJ)
	{
		if (float.IsNaN(CJKIMHCCNEJ))
		{
			CJKIMHCCNEJ = 0f;
		}
		BOLABKBLEEL.FillAmount = CJKIMHCCNEJ / 100f;
		LIJHOIDIKBE.text = $"{DKMPBDOFJNA} [{CJKIMHCCNEJ:N2}%]";
		PHOEKHJNPFL.text = "";
	}

	private void BMFMGJIKPNB()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(33003u, MJJDMFNHBDB);
		Singleton<MessageSystemEx>.Instance.RemoveListener(33004u, IDOGNDDJEBO);
		Singleton<MessageSystemEx>.Instance.RemoveListener(33007u, IIKOGNBABOE);
		Singleton<MessageSystemEx>.Instance.RemoveListener(33012u, NLMHFFHNDOG);
		Singleton<MessageSystemEx>.Instance.RemoveListener(35004u, NMCBKOCCNLK);
		Singleton<MessageSystemEx>.Instance.RemoveListener(35005u, JNNLMLPKJLH);
		Singleton<MessageSystemEx>.Instance.RemoveListener(35006u, EMHAJJCMJHK);
		Singleton<MessageSystemEx>.Instance.RemoveListener(35008u, FJIMPDBBLLK);
		Singleton<MessageSystemEx>.Instance.RemoveListener(35009u, IPEMLPGPPGO);
		Singleton<MessageSystemEx>.Instance.RemoveListener(33026u, HFELBKJEDLH);
		Singleton<MessageSystemEx>.Instance.RemoveListener(35014u, HIFPHHMGILF);
		Singleton<MessageSystemEx>.Instance.RemoveListener(35017u, BDDMHNMIEEF);
		Singleton<MessageSystemEx>.Instance.RemoveListener(35018u, NDOGPNDLJBE);
		Singleton<MessageSystemEx>.Instance.RemoveListener(35019u, KFDBKKEIHGO);
		Singleton<MessageSystemEx>.Instance.RemoveListener(35029u, MNPPJPCAJFC);
	}

	private void OFBOFOMFFOC()
	{
		mAgeTipContentText.text = LanguageDataManager.Instance.GetLanguageStringContent(8L);
		mAgeTipTitleText.text = LanguageDataManager.Instance.GetLanguageStringContent(7L);
		mCloseAgeTipBtnText.text = LanguageDataManager.Instance.GetLanguageStringContent(12L);
		LIJHOIDIKBE.text = LanguageDataManager.Instance.GetLanguageStringContent(4L);
	}

	private void BDDMHNMIEEF(DNJBEJGCEKM DKMPBDOFJNA)
	{
		float num = (float)DKMPBDOFJNA.PGLIFEADPLM;
		if (float.IsNaN(num))
		{
			num = 0f;
		}
		string languageStringContent = LanguageDataManager.Instance.GetLanguageStringContent(21L);
		LJDLBNBMONH(languageStringContent, num);
	}

	private void KFDBKKEIHGO(DNJBEJGCEKM DKMPBDOFJNA)
	{
		LHPLMCOKFKJ = false;
		JPCAHJOELKI = null;
	}

	private void HAOIDLAIFPJ(bool ABAPFLNCMHC)
	{
		DebugCenter.Instance.GGKJCGLJEKO(EBCNKEFEGNE.TutorialDebug, !ABAPFLNCMHC);
	}

	private void FKEIJPEOJPK(GameObject BPNAMLNEDMJ)
	{
		Singlet<PlatformLoginManager>.Instance.UserCenter();
	}

	private void KODJCHFMEAD()
	{
		NKPCJIMOOLG.GNFCOGGNDKE(" --------RealLogin");
		if (KBEBLHEANKM.JMCMDBIOGOP())
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(35030u, null, mAccount.text);
		}
		else
		{
			Singlet<PlatformLoginManager>.Instance.Login(mAccount.text, null);
		}
		JNFIKBKHKLP();
	}

	private void EMHAJJCMJHK(DNJBEJGCEKM DKMPBDOFJNA)
	{
		Dictionary<string, string> obj = DKMPBDOFJNA.PGLIFEADPLM as Dictionary<string, string>;
		string oEIPDCMDMME = obj.get_Item("msg");
		string s = obj.get_Item("size");
		string s2 = obj.get_Item("speed");
		string s3 = obj.get_Item("percent");
		ONLJHMKAACK(oEIPDCMDMME, float.Parse(s3), float.Parse(s2), float.Parse(s));
	}

	private void MPAIAPBINGH(string IPPJJFBOCBI)
	{
		try
		{
			if (!BHDIBIAHANP(ClientConfig.ClientVersion, GameSettingConfig.GetString("CodeResVersion")))
			{
				MPMMAGFGNPC(IPPJJFBOCBI);
				LanguageDataManager.Instance.IGACELKPMAH(GameRoot.Instance.LanguageType);
			}
			else
			{
				LanguageDataManager.Instance.IGACELKPMAH(GameRoot.Instance.LanguageType);
			}
		}
		catch (Exception)
		{
			MPMMAGFGNPC(IPPJJFBOCBI);
			MPAIAPBINGH(IPPJJFBOCBI);
		}
	}

	private void MAMCDNKEOJB(GameObject BPNAMLNEDMJ)
	{
		mAgeTipUIObj.SetActive(value: true);
		Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.1f, (object GACKLBCIBDH) =>
		{
			mAgeTipUIScroll.content.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, mAgeTipContentText.rectTransform.rect.height + 20f);
		});
	}

	private void HHLIFHDPEHL(DNJBEJGCEKM DKMPBDOFJNA)
	{
	}

	private void MJJDMFNHBDB(DNJBEJGCEKM DKMPBDOFJNA)
	{
		ENIGPCLAEJD = DKMPBDOFJNA.PGLIFEADPLM as EFEHBNBJBFI.OLLBPPGBNME;
		string languageStringContent = LanguageDataManager.Instance.GetLanguageStringContent(19L);
		long num = ENIGPCLAEJD.HDNNGHEFKGP(EFEHBNBJBFI.AMLCLADHJAF.Download);
		ONLJHMKAACK(languageStringContent, 0f, 0f, num);
		AAAJIOOGOOO = true;
	}

	private void DCNEDCAHNAF(GameObject BPNAMLNEDMJ)
	{
		if ((bool)typeof(PlatformLoginManager).GetMethod("CanShowCustomerCenter").Invoke(Singlet<PlatformLoginManager>.Instance, new object[0]))
		{
			Singlet<PlatformLoginManager>.Instance.CustomerCenter();
		}
		else
		{
			PDOCNHDPILG.DLPJCGHFIBL(LanguageDataManager.Instance.GetLanguageStringContent(145L));
		}
	}

	private void MODICEEOPPK()
	{
		BMFMGJIKPNB();
		KDKFCEIADME();
	}

	[IteratorStateMachine(typeof(EBDDFLKJDKM))]
	private IEnumerator HJFOEPFIGOO(float IGGJIGCDGHA)
	{
		//yield-return decompiler failed: Could not find currentField
		return new EBDDFLKJDKM(0)
		{
			_003C_003E4__this = this,
			timer = IGGJIGCDGHA
		};
	}

	private bool KKJKCPCHEGN()
	{
		if (null != serverRoot)
		{
			return true;
		}
		return false;
	}

	private void FKBPJCKLBMO()
	{
	}

	private void PMOCMIOADCP()
	{
		if (KBEBLHEANKM.JMCMDBIOGOP())
		{
			mUIContainerExitGame.KJKHOEOBEPE(JLDANEKNAAH: false);
			mSwitchAccount.KJKHOEOBEPE(JLDANEKNAAH: false);
			mTransCustomService.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
	}

	private void Update()
	{
		HJEINLECKPA();
		PGNAMCOGJLA();
	}

	private void IJPODGDABOP(DNJBEJGCEKM IHIJNGMLPPK)
	{
		mButtonLogin.gameObject.SetActive(value: false);
		Animator component = mTransStartGame.GetComponent<Animator>();
		if (component != null)
		{
			component.SetTrigger("GrpStart_FadeOut");
		}
		DOIAAKIFOEE.OIBJIHEODFH();
		Singleton<JPNCPBHPNLA>.Instance.MPCNKJNKGOL();
		DHLHJBCNFGG.GCHGHJONMIB();
		GameRoot.Instance.KEOFHCPAJHM();
	}

	private void DAEGAGDGNKG(GameObject BPNAMLNEDMJ)
	{
		AudioSettingRoot.gameObject.SetActive(value: false);
	}

	private void NAOKOGABGLN()
	{
		MessageBox.ShowTopMessageBox(LanguageDataManager.Instance.GetLanguageStringContent(119L), LanguageDataManager.Instance.GetLanguageStringContent(120L), null, (object BPHHALPPCME) =>
		{
			AIBNMEKAEOB();
			EKPIAOALIOB();
			IDGEINJANAK(null);
			Singleton<MessageSystemEx>.Instance.SendMessage(35013u, null);
		});
	}

	private void LNDPINBLLDM()
	{
		_ = 3;
		/*Error near IL_0001: Unknown opcode: 0xAC*/;
	}

	private void JNFIKBKHKLP()
	{
		try
		{
			LKPKEOCIFAI.PEDBKAPFHAB.ForcePreLoadAll();
			LKPKEOCIFAI.DBHBPOIKAPB.ForcePreLoadAll();
			LoggerHelper.Info("AbilityWrapper.Wrap");
			JFPHANECBIP.DINPBADKNJN();
		}
		catch (Exception)
		{
		}
	}

	private void IPEMLPGPPGO(DNJBEJGCEKM DKMPBDOFJNA)
	{
		float dEFOAMHMDLH = (float)DKMPBDOFJNA.PGLIFEADPLM;
		if (string.IsNullOrEmpty(ACACBIKBHMF))
		{
			ACACBIKBHMF = LanguageDataManager.Instance.GetLanguageStringContent(20L);
		}
		DANCLAAOPDM(ACACBIKBHMF, dEFOAMHMDLH);
	}

	private void DANCLAAOPDM(string OEIPDCMDMME, float DEFOAMHMDLH)
	{
		if (float.IsNaN(DEFOAMHMDLH))
		{
			DEFOAMHMDLH = 0f;
		}
		BOLABKBLEEL.FillAmount = DEFOAMHMDLH / 100f;
		LIJHOIDIKBE.text = $"{OEIPDCMDMME} [{DEFOAMHMDLH:N2}%]";
		PHOEKHJNPFL.text = "";
	}

	private void JNNLMLPKJLH(DNJBEJGCEKM DKMPBDOFJNA)
	{
		string text = DKMPBDOFJNA.PGLIFEADPLM as string;
		LIJHOIDIKBE.text = text;
		PHOEKHJNPFL.text = "";
		BOLABKBLEEL.FillAmount = 0f;
	}

	private void OCNEJDJFJAC(string HNPJFBPMHPD, string EELGFOCJNJL)
	{
		ClientConfig.CurrentServerName = HNPJFBPMHPD;
		GameSettingConfig.SetString("SelectedServerName", HNPJFBPMHPD);
		AMKHHEKMAAE?.IIJOBKKCIDG(HNPJFBPMHPD);
		CCIPGEHHCMN();
		AIBNMEKAEOB();
		EKPIAOALIOB();
		Singleton<MessageSystemEx>.Instance.SendMessage(35024u, EELGFOCJNJL);
	}

	private void HIFPHHMGILF(DNJBEJGCEKM DKMPBDOFJNA)
	{
		float num = (float)DKMPBDOFJNA.PGLIFEADPLM;
		if (float.IsNaN(num))
		{
			num = 0f;
		}
		string languageStringContent = LanguageDataManager.Instance.GetLanguageStringContent(119L);
		FFHFNJLIDMJ(languageStringContent, num);
	}

	private void NLMHFFHNDOG(DNJBEJGCEKM DKMPBDOFJNA)
	{
		float num = (float)DKMPBDOFJNA.PGLIFEADPLM;
		string languageStringContent = LanguageDataManager.Instance.GetLanguageStringContent(21L);
		if (float.IsNaN(num))
		{
			num = 0f;
		}
		BOLABKBLEEL.FillAmount = num;
		LIJHOIDIKBE.text = $"{languageStringContent} [{num * 100f:N2}%]";
		PHOEKHJNPFL.text = "";
	}

	private bool MPMMAGFGNPC(string IPPJJFBOCBI)
	{
		bool result = false;
		TextAsset textAsset = Resources.Load<TextAsset>("Table/" + IPPJJFBOCBI);
		if (textAsset != null)
		{
			if (!Directory.Exists(FFHMEDHDOCG.DDEILPGDLMM()))
			{
				Directory.CreateDirectory(FFHMEDHDOCG.DDEILPGDLMM());
			}
			File.WriteAllBytes(FFHMEDHDOCG.DDEILPGDLMM() + IPPJJFBOCBI + ".bytes", textAsset.bytes);
			result = true;
		}
		return result;
	}

	private void IOAHPGBIFOF()
	{
		Singleton<AccountNetCmdHandler>.Instance.FMKLGGOPFMO = mNewToggle.isOn;
		ResolutionToggle.isOn = false;
		LoginToggle.isOn = false;
		if ((bool)SkipTutorialToggle)
		{
			SkipTutorialToggle.gameObject.SetActive(value: false);
		}
		mButtonLogin.gameObject.SetActive(value: false);
		mTransStartGame.gameObject.SetActive(value: false);
		if (KBEBLHEANKM.LHPJEEKKJCE() && mTransReconnect != null)
		{
			mTransReconnect.gameObject.SetActive(value: false);
		}
		TestUIRoot.SetActive(KBEBLHEANKM.CMHFNFBJDOF());
		JCMHIJININM();
		FKBPJCKLBMO();
		if (PlayerPrefs.HasKey("uid"))
		{
			mAccount.text = PlayerPrefs.GetString("uid");
		}
		Text component = mTransStartGame.Find(OMDFJIJGIBD()).GetComponent<Text>();
		component.text = LanguageDataManager.Instance.GetLanguageStringContent(132L);
		FPKPGBNDGHO = component.font;
		if (KBEBLHEANKM.LHPJEEKKJCE() && mTransReconnect != null)
		{
			mTransReconnect.Find("GrpText/Text").GetComponent<Text>().text = LanguageDataManager.Instance.GetLanguageStringContent(137L);
		}
		bool active = KBEBLHEANKM.LHPJEEKKJCE() && GameRoot.Instance.ChannelType == PlatformSetting.ChannelType.HaoPlay && !KKJKCPCHEGN();
		if (mSelectServerObj != null)
		{
			mSelectServerObj.gameObject.SetActive(active);
		}
	}

	private void OBPCBBCLPKL(object BLBAOLKJKLI)
	{
		if (KBEBLHEANKM.JMCMDBIOGOP())
		{
			PlaystationSDKBridge.IMEHFOJFKKB.GIEPJKEJDDG();
		}
	}

	private void PPIDNOIKHBD()
	{
		NCGJCMPIAIG CS_0024_003C_003E8__locals8 = new NCGJCMPIAIG();
		CS_0024_003C_003E8__locals8._003C_003E4__this = this;
		if (!KBEBLHEANKM.CMHFNFBJDOF())
		{
			return;
		}
		mDropdown.options.Clear();
		TestUIRoot.SetActive(KBEBLHEANKM.CMHFNFBJDOF());
		CS_0024_003C_003E8__locals8.list = PlatformLoginManager.PlatConfig.ServerInfoDict.Values.ToList();
		int valueWithoutNotify = 0;
		for (int i = 0; i < CS_0024_003C_003E8__locals8.list.Count; i++)
		{
			Dropdown.OptionData item = new Dropdown.OptionData(CS_0024_003C_003E8__locals8.list.get_Item(i).zone + ":" + CS_0024_003C_003E8__locals8.list.get_Item(i).gameAddr);
			mDropdown.options.Add(item);
			if (CS_0024_003C_003E8__locals8.list.get_Item(i) == PlatformLoginManager.PlatConfig.CurServerInfo)
			{
				valueWithoutNotify = i;
			}
		}
		mDropdown.onValueChanged.RemoveAllListeners();
		mDropdown.onValueChanged.AddListener((int index) =>
		{
			CS_0024_003C_003E8__locals8._003C_003E4__this.GJJEDHEGMHB(CS_0024_003C_003E8__locals8.list.get_Item(index));
		});
		mDropdown.SetValueWithoutNotify(valueWithoutNotify);
		mDropdown.RefreshShownValue();
	}

	private void JCMHIJININM()
	{
		if (KBEBLHEANKM.CMHFNFBJDOF())
		{
			TestUIRoot.transform.localPosition -= new Vector3(0f, 60f, 0f);
			RectTransform template = mDropdown.template;
			if (!(template == null))
			{
				Vector2 sizeDelta = template.sizeDelta;
				template.sizeDelta = sizeDelta + new Vector2(0f, -100f);
			}
		}
	}

	private bool GMOMJHHEMPE()
	{
		if (GameRoot.Instance.OJJEHDMPAEB())
		{
			MessageBox.ShowTopMessageBox(LanguageDataManager.Instance.GetLanguageStringContent(112L), LanguageDataManager.Instance.GetLanguageStringContent(153L), null, OBPCBBCLPKL, null, -100, showCancelButton: false);
			return true;
		}
		return false;
	}

	private void HJEINLECKPA()
	{
		if (AAAJIOOGOOO && ENIGPCLAEJD != null)
		{
			float num = ENIGPCLAEJD.ALOPDJDECOA(EFEHBNBJBFI.AMLCLADHJAF.Download) * 100f;
			if (num < 99.9f)
			{
				long num2 = ENIGPCLAEJD.HDNNGHEFKGP(EFEHBNBJBFI.AMLCLADHJAF.Download);
				float gMLNMKJCLGK = Singleton<ILGCDGNEIGJ>.Instance.BLNIDDBNDBF;
				string languageStringContent = LanguageDataManager.Instance.GetLanguageStringContent(19L);
				ONLJHMKAACK(languageStringContent, num, gMLNMKJCLGK, num2);
			}
			else
			{
				float num3 = ENIGPCLAEJD.ALOPDJDECOA(EFEHBNBJBFI.AMLCLADHJAF.Unzip) * 100f;
				string languageStringContent2 = LanguageDataManager.Instance.GetLanguageStringContent(20L);
				float dEFOAMHMDLH = num3;
				DANCLAAOPDM(languageStringContent2, dEFOAMHMDLH);
			}
		}
		else if (LHPLMCOKFKJ && JPCAHJOELKI != null)
		{
			if (JPCAHJOELKI.LKKNMJPKDPF() == EFEHBNBJBFI.HAIBEIBFFHP.Down)
			{
				float dFCMDJMDEJM = JPCAHJOELKI.EKLEGKFHHJK();
				float gMLNMKJCLGK2 = JPCAHJOELKI.KPHLGPELAPL();
				float dEFOAMHMDLH2 = JPCAHJOELKI.ALOPDJDECOA();
				string languageStringContent3 = LanguageDataManager.Instance.GetLanguageStringContent(19L);
				ONLJHMKAACK(languageStringContent3, dEFOAMHMDLH2, gMLNMKJCLGK2, dFCMDJMDEJM);
			}
			else if (JPCAHJOELKI.LKKNMJPKDPF() == EFEHBNBJBFI.HAIBEIBFFHP.Unzip)
			{
				string languageStringContent4 = LanguageDataManager.Instance.GetLanguageStringContent(20L);
				float dEFOAMHMDLH3 = JPCAHJOELKI.ALOPDJDECOA();
				DANCLAAOPDM(languageStringContent4, dEFOAMHMDLH3);
			}
			else
			{
				LHPLMCOKFKJ = false;
				JPCAHJOELKI = null;
			}
		}
	}

	private void OMJCIMPKJDP()
	{
		JHAEDFMNIJO = true;
		StartCoroutine(ResUtils.HLAEGMBHMHK(ECFBNHLDEBG));
	}

	private void KDKFCEIADME()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(35012u, IJPODGDABOP);
		Singleton<MessageSystemEx>.Instance.RemoveListener(35021u, NHDDLBPEPHK);
		Singleton<MessageSystemEx>.Instance.RemoveListener(35002u, DJIHNCAJBFC);
		Singleton<MessageSystemEx>.Instance.RemoveListener(35016u, NAKJMJIOCFD);
		Singleton<MessageSystemEx>.Instance.RemoveListener(33008u, EPACOOADBEH);
		Singleton<MessageSystemEx>.Instance.RemoveListener(35020u, BCGPLAOGEOH);
		Singleton<MessageSystemEx>.Instance.RemoveListener(35022u, HHLIFHDPEHL);
		Singleton<MessageSystemEx>.Instance.RemoveListener(33025u, AENMHAIBEEL);
		Singleton<MessageSystemEx>.Instance.RemoveListener(33028u, DNKDDMJELGG);
		Singleton<MessageSystemEx>.Instance.RemoveListener(33013u, GAKLDDPCPIM);
		AMKHHEKMAAE?.MODICEEOPPK();
	}

	private void PKCLKEBBCCL()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(33003u, MJJDMFNHBDB);
		Singleton<MessageSystemEx>.Instance.AddListener(33004u, IDOGNDDJEBO);
		Singleton<MessageSystemEx>.Instance.AddListener(33007u, IIKOGNBABOE);
		Singleton<MessageSystemEx>.Instance.AddListener(33012u, NLMHFFHNDOG);
		Singleton<MessageSystemEx>.Instance.AddListener(35004u, NMCBKOCCNLK);
		Singleton<MessageSystemEx>.Instance.AddListener(35005u, JNNLMLPKJLH);
		Singleton<MessageSystemEx>.Instance.AddListener(35006u, EMHAJJCMJHK);
		Singleton<MessageSystemEx>.Instance.AddListener(35008u, FJIMPDBBLLK);
		Singleton<MessageSystemEx>.Instance.AddListener(35009u, IPEMLPGPPGO);
		Singleton<MessageSystemEx>.Instance.AddListener(33026u, HFELBKJEDLH);
		Singleton<MessageSystemEx>.Instance.AddListener(35014u, HIFPHHMGILF);
		Singleton<MessageSystemEx>.Instance.AddListener(35017u, BDDMHNMIEEF);
		Singleton<MessageSystemEx>.Instance.AddListener(35018u, NDOGPNDLJBE);
		Singleton<MessageSystemEx>.Instance.AddListener(35019u, KFDBKKEIHGO);
		Singleton<MessageSystemEx>.Instance.AddListener(35029u, MNPPJPCAJFC);
	}

	private void BDLOGGCEMMG()
	{
		if (INPKOAGFBIJ != null)
		{
			return;
		}
		GameObject gameObject = Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<GameObject>("Assets/_UI/Login/BtnPreload.prefab");
		if (!(gameObject != null))
		{
			return;
		}
		RectTransform component = (INPKOAGFBIJ = UnityEngine.Object.Instantiate(gameObject, mTransStartGame.parent)).GetComponent<RectTransform>();
		RectTransform component2 = mSelectServerObj.GetComponent<RectTransform>();
		RectTransform component3 = mTransCustomService.GetComponent<RectTransform>();
		component.anchorMax = component2.anchorMax;
		component.anchorMin = component2.anchorMin;
		if (mTransStartGame != null)
		{
			if (mSelectServerObj.activeSelf)
			{
				Vector2 vector = component3.anchoredPosition - component2.anchoredPosition;
				component.anchoredPosition = component2.anchoredPosition - vector;
			}
			else if (mTransCustomService.gameObject.activeSelf)
			{
				component.anchoredPosition = component2.anchoredPosition;
			}
			else
			{
				component.anchoredPosition = component3.anchoredPosition;
			}
		}
	}

	private void NHDDLBPEPHK(DNJBEJGCEKM IHIJNGMLPPK)
	{
		HOKGNJPDKMN();
		FFDBEBGCBLD(NMBFAHLNFFF: true);
	}

	private void PIMDCOBCAOB()
	{
		bool flag = KBEBLHEANKM.LHPJEEKKJCE();
		if (mAlienCopyRight != null)
		{
			mAlienCopyRight.SetActive(flag);
		}
		if (mChinaCopyRight != null)
		{
			mChinaCopyRight.SetActive(!flag);
		}
	}

	private void OnDestroy()
	{
		MODICEEOPPK();
		HOKGNJPDKMN();
	}

	private void ENKEEEGOHLP()
	{
		string getClientVersion = ResUtils.GetGetClientVersion();
		string text = "Ver:" + getClientVersion;
		mVersionText.text = text;
	}

	private string OMDFJIJGIBD()
	{
		string result = "GrpText/Text";
		if (KBEBLHEANKM.JMCMDBIOGOP())
		{
			result = "GrpText/Root/Text";
		}
		return result;
	}

	private void MCFGENLMFNL()
	{
		KBEBLHEANKM.CMHFNFBJDOF();
	}

	private void HOKGNJPDKMN()
	{
		if (NPGMHILJIPO != null)
		{
			Singleton<GIFAMAJJIJH>.Instance.LACFIFENPBK(NPGMHILJIPO);
		}
	}

	[CompilerGenerated]
	private void LOFIAAKAEOM(object BPHHALPPCME)
	{
		AIBNMEKAEOB();
		EKPIAOALIOB();
		IDGEINJANAK(null);
		Singleton<MessageSystemEx>.Instance.SendMessage(35013u, null);
	}

	private void GBEOLMPBHPO()
	{
		Singleton<MessageSystemEx>.Instance.SendMessage(35015u, this);
	}

	private void OEFGLJCANAN()
	{
		EKPIAOALIOB();
		Singleton<MessageSystemEx>.Instance.SendMessage(33000u, 33011);
	}

	private void JLMOPLAFCFN()
	{
		if (KBEBLHEANKM.LHPJEEKKJCE() || KBEBLHEANKM.JMCMDBIOGOP())
		{
			string text = "en";
			if (GameSettingConfig.GetInt("LanguageTypeKey", -1) == -1)
			{
				switch (Application.systemLanguage)
				{
				case SystemLanguage.Japanese:
					text = "jp";
					break;
				case SystemLanguage.Korean:
					text = "ko";
					break;
				case SystemLanguage.ChineseTraditional:
					text = "tw";
					break;
				case SystemLanguage.Chinese:
				case SystemLanguage.ChineseSimplified:
					text = "cn";
					break;
				case SystemLanguage.French:
					text = "fr";
					break;
				case SystemLanguage.German:
					text = "de";
					break;
				case SystemLanguage.Spanish:
					text = "es";
					break;
				case SystemLanguage.Portuguese:
					text = "pt";
					break;
				case SystemLanguage.Thai:
					text = "th";
					break;
				}
				int languageTypeByTag = ClientConfig.GetLanguageTypeByTag(text);
				if (KBEBLHEANKM.BAJCCPMCAIN())
				{
					GameRoot.Instance.LanguageType = DMKMMCGGAKC.VT_VI;
				}
				else
				{
					GameRoot.Instance.LanguageType = (DMKMMCGGAKC)languageTypeByTag;
				}
			}
		}
		string text2 = "Enus";
		switch (GameRoot.Instance?.LanguageType)
		{
		case DMKMMCGGAKC.CN:
			text2 = "Cn";
			break;
		case DMKMMCGGAKC.JA_JP:
			text2 = "Jajp";
			break;
		case DMKMMCGGAKC.KO_KR:
			text2 = "Kokr";
			break;
		case DMKMMCGGAKC.EN_US:
			text2 = "Enus";
			break;
		case DMKMMCGGAKC.ZH_TC:
			text2 = "Zhtc";
			break;
		case DMKMMCGGAKC.FR_FR:
			text2 = "Frfr";
			break;
		case DMKMMCGGAKC.DE_DE:
			text2 = "Dede";
			break;
		case DMKMMCGGAKC.ES_ES:
			text2 = "Eses";
			break;
		case DMKMMCGGAKC.PT_PT:
			text2 = "Ptpt";
			break;
		case DMKMMCGGAKC.TH_TH:
			text2 = "Thth";
			break;
		case DMKMMCGGAKC.VT_VI:
			text2 = "Vtvi";
			break;
		}
		string text3 = "LangPackageTable" + text2 + "BuiltinData";
		if (!Directory.Exists(FFHMEDHDOCG.DDEILPGDLMM()) || !File.Exists(FFHMEDHDOCG.DDEILPGDLMM() + text3 + ".bytes"))
		{
			MPMMAGFGNPC(text3);
		}
		LPHFNACMGDH.KCPMLKCBILF(FMDHHEJLPML: false);
		LPHFNACMGDH.DOKFPOFDHCF(FFHMEDHDOCG.DDEILPGDLMM());
		MPAIAPBINGH(text3);
	}

	private void NMCBKOCCNLK(DNJBEJGCEKM DKMPBDOFJNA)
	{
		string text = DKMPBDOFJNA.PGLIFEADPLM as string;
		LIJHOIDIKBE.text = text;
		PHOEKHJNPFL.text = "";
		BOLABKBLEEL.FillAmount = 1f;
	}

	private void BBNECEFAJMC()
	{
		Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.5f, (object BPNAMLNEDMJ) =>
		{
			mVideoBG.gameObject.SetActive(value: true);
		});
	}

	private void EPACOOADBEH(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xAF*/;
	}

	[CompilerGenerated]
	private void KJGCDBJODLH(object BPNAMLNEDMJ)
	{
		mVideoBG.gameObject.SetActive(value: true);
	}

	private void ONLJHMKAACK(string OEIPDCMDMME, float DEFOAMHMDLH, float GMLNMKJCLGK, float DFCMDJMDEJM)
	{
		if (float.IsNaN(DEFOAMHMDLH))
		{
			DEFOAMHMDLH = 0f;
		}
		if (float.IsNaN(GMLNMKJCLGK) || GMLNMKJCLGK < 0f)
		{
			GMLNMKJCLGK = 0f;
		}
		if (float.IsNaN(DFCMDJMDEJM))
		{
			DFCMDJMDEJM = 0f;
		}
		BOLABKBLEEL.FillAmount = DEFOAMHMDLH / 100f;
		float num = GMLNMKJCLGK / 1024f / 1024f;
		float num2 = DFCMDJMDEJM / 1024f / 1024f;
		if (num2 > 1024f)
		{
			float num3 = num2 * DEFOAMHMDLH / 100f;
			if (num3 > 1024f)
			{
				LIJHOIDIKBE.text = $"{OEIPDCMDMME} [{num3 / 1024f:N2}GB/{num2 / 1024f:N2}GB]";
			}
			else
			{
				LIJHOIDIKBE.text = $"{OEIPDCMDMME} [{num3:N2}MB/{num2 / 1024f:N2}GB]";
			}
		}
		else
		{
			float num4 = num2 * DEFOAMHMDLH / 100f;
			LIJHOIDIKBE.text = $"{OEIPDCMDMME} [{num4:N2}MB/{num2:N2}MB]";
		}
		if (num < 1f)
		{
			PHOEKHJNPFL.text = $"{Mathf.CeilToInt(num * 1024f)}KB/S";
		}
		else
		{
			PHOEKHJNPFL.text = $"{Mathf.CeilToInt(num)}MB/S";
		}
	}

	private void FCIOKLIGPEO()
	{
		GameSettingConfig.SetBool("ClientFirstInstall", value: true);
		UpdatePanel.gameObject.SetActive(value: false);
		GameSettingConfig.SetBool("ClientFirstInstall", value: true);
		if (KBEBLHEANKM.JMCMDBIOGOP())
		{
			UILoginPanel.SetActive(POEOGLGKANI);
			mButtonLogin.gameObject.SetActive(POEOGLGKANI);
		}
		else
		{
			UILoginPanel.SetActive(value: true);
			mButtonLogin.gameObject.SetActive(value: true);
		}
		PIAGKMKGPKM();
		if (KBEBLHEANKM.BMFEIGNDHHH() && !KBEBLHEANKM.JMCMDBIOGOP())
		{
			bool flag = (bool)typeof(PlatformLoginManager).GetMethod("IsInitilized").Invoke(Singlet<PlatformLoginManager>.Instance, new object[0]);
			bool flag2 = (bool)typeof(PlatformLoginManager).GetMethod("IsChangeSDkServerFailed").Invoke(Singlet<PlatformLoginManager>.Instance, new object[0]);
			if (!flag | flag2)
			{
				mTransStartGame.gameObject.SetActive(value: false);
				mTransReconnect.gameObject.SetActive(value: true);
				LGAAPJOIIJE = true;
			}
			else
			{
				mTransStartGame.gameObject.SetActive(value: true);
				mTransReconnect.gameObject.SetActive(value: false);
				LGAAPJOIIJE = false;
			}
		}
		else
		{
			LGAAPJOIIJE = false;
			mTransStartGame.gameObject.SetActive(value: true);
		}
		TestUIRoot.SetActive(KBEBLHEANKM.CMHFNFBJDOF());
		ENKEEEGOHLP();
		FFDBEBGCBLD(NMBFAHLNFFF: true);
		FJGFBHLABKF();
		Singleton<KOOODOBOGBA>.Instance.KGMHJINBNED();
		StartCoroutine(NHEABKCHNIJ());
		if ((bool)DevicesGrading.m_cpuConfig)
		{
			Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(DevicesGrading.m_cpuConfig);
		}
		if ((bool)DevicesGrading.m_pcConfig)
		{
			Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(DevicesGrading.m_pcConfig);
		}
		DevicesGrading.OBPFDHJFDHH(Singleton<AHLDGDCHIPA>.Instance.MOHJAFJIHFL<PCConfig>("Assets/CpuGrade/PCConfig.asset"));
		MessageBox.BGEOHDGJPOC();
		try
		{
			Singleton<MBHDLHCPHHN>.Instance.LPGHBBNLIFA();
			Singleton<MBHDLHCPHHN>.Instance.IGNGHLFJLEN();
			Singleton<MBHDLHCPHHN>.Instance.MJGMEHKLALF();
			if ((bool)UguiNovelText.s_UguiNovelTextSettings)
			{
				Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(UguiNovelText.s_UguiNovelTextSettings);
			}
			string lJOKKHADJFE = "Assets/Adv/Prefabs/ScriptableObject/TextSettings.asset";
			UguiNovelText.s_UguiNovelTextSettings = Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<UguiNovelTextSettings>(lJOKKHADJFE);
			Singleton<AHLDGDCHIPA>.Instance.EOAHMMEFCBH(UguiNovelText.s_UguiNovelTextSettings, lJOKKHADJFE);
			CriWareAudioController.JPFDACBGPHD();
			PBFFJGGCJIH.KLDOLOKIMNM();
			Singleton<NNIJOGMCHKA>.Instance.EHPANKPBPDC();
		}
		catch (Exception ex)
		{
			UnityEngine.Debug.LogError(" LoginPanel Error: " + ex.Message + "\n" + ex.StackTrace);
		}
		IDKEFIAGFGE();
	}

	private void Awake()
	{
		KBFJOPPFGPM();
		JLMOPLAFCFN();
		GFINJGJMNMI();
		CCEDMLKHFHA();
		PIMDCOBCAOB();
		IDKEFIAGFGE();
		DOGMKPGMPHC();
	}

	private void AIBNMEKAEOB()
	{
		if (EADBJIIFBLO != null)
		{
			EADBJIIFBLO.Cancel();
			EADBJIIFBLO = null;
		}
		Singleton<ResUpdateSys>.Instance.MMEPFGBGDLI();
	}

	private void CACDAGACCLB()
	{
		//IL_0026: Invalid comparison between Unknown and I4
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Invalid comparison between Unknown and I4
		/*Error: starg 226 (out-of-bounds)*/;
		if (/*Error near IL_0004: Stack underflow*/ <= /*Error near IL_0004: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0009: Stack underflow*/ > /*Error near IL_0009: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000b: Stack underflow*/ <= /*Error near IL_000b: Stack underflow*/)
		{
			if ((int)/*Error near IL_000f: Stack underflow*/ < (int)checked((uint)(/*Error near IL_000c: Stack underflow*/ + /*Error near IL_000c: Stack underflow*/)))
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_000f: Unknown opcode: 0xBD*/;
		}
		if ((int)/*Error near IL_0028: Stack underflow*/ <= 2)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0028: Unknown opcode: 0xBB*/;
	}

	private void GHCPMAFPGOI()
	{
		KCIANDMECAD();
		OMJCIMPKJDP();
		if (KBEBLHEANKM.JMCMDBIOGOP())
		{
			PEOPKODPCJP();
		}
		if (KBEBLHEANKM.LHPJEEKKJCE() && mTransCustomService != null)
		{
			mTransCustomService.gameObject.SetActive(!KBEBLHEANKM.JMCMDBIOGOP());
		}
		if (UpdatePanel.gameObject.activeInHierarchy)
		{
			float GCEFHJOMBFC = 0f;
			UpdatePanel.GetComponentInChildren<AniTime>().DCOBOHPHFFB("FadeOut", ref GCEFHJOMBFC);
			StartCoroutine(HJFOEPFIGOO(GCEFHJOMBFC));
		}
		else
		{
			FCIOKLIGPEO();
		}
	}

	[CompilerGenerated]
	private void DDFLJPBCHNB(object GACKLBCIBDH)
	{
		mAgeTipUIObj.SetActive(value: false);
	}

	[CompilerGenerated]
	private void BHEMJPFIGEO(object DMLAAAJAFLL)
	{
		FFDBEBGCBLD(NMBFAHLNFFF: true);
	}

	private void BKLNOBHICGJ()
	{
		PKCLKEBBCCL();
		NICODOGBNBJ();
	}

	private void ECFBNHLDEBG(int GCDMACNOFJK)
	{
		NLCJHBJBBMD = GCDMACNOFJK;
		IFEAFGKCJFI();
	}

	private void CCIPGEHHCMN()
	{
		Canvas component = GetComponent<Canvas>();
		if (!(component == null))
		{
			component.renderMode = RenderMode.ScreenSpaceOverlay;
		}
	}

	private void EHLFBKFEEHF()
	{
		LuaBindingNew component = UpdatePanel.GetComponent<LuaBindingNew>();
		BOLABKBLEEL = component.GMBACJEEACH<SmoothMask>("mSliderResource");
		BOLABKBLEEL.FillAmount = 0f;
		JIPLKIOJCBJ = component.GMBACJEEACH<Text>("mText_UpdateNumber");
		PHOEKHJNPFL = component.GMBACJEEACH<Text>("mText_Num");
		LIJHOIDIKBE = component.GMBACJEEACH<Text>("mText_Name");
		LoginUI.SetActive(value: false);
		UpdatePanel.gameObject.SetActive(value: true);
		Transform transform = UpdatePanel.Find("Root/GrpBottom/CreateReward");
		if (transform != null)
		{
			EJHMFABJAHG = new AIKLNPLNJJL();
			EJHMFABJAHG.LPGHBBNLIFA(transform);
			EJHMFABJAHG.FPNPPHIPMGF(!GameSettingConfig.HasKey("ClientFirstInstall"));
		}
	}

	private void PEOPKODPCJP()
	{
		FNKIKGAKKDP CS_0024_003C_003E8__locals9 = new FNKIKGAKKDP();
		CS_0024_003C_003E8__locals9._003C_003E4__this = this;
		if (Singleton<ResUpdateSys>.Instance.IJIDOKGHBAP)
		{
			POEOGLGKANI = true;
			return;
		}
		POEOGLGKANI = false;
		CS_0024_003C_003E8__locals9.tablePath = FFHMEDHDOCG.DDEILPGDLMM();
		CS_0024_003C_003E8__locals9.languageType = GameRoot.Instance.LanguageType;
		EADBJIIFBLO = new CancellationTokenSource();
		ThreadPool.QueueUserWorkItem((object o) =>
		{
			CancellationToken fLJLLILPOHI = (CancellationToken)o;
			if (fLJLLILPOHI.IsCancellationRequested)
			{
				CS_0024_003C_003E8__locals9._003C_003E4__this.POEOGLGKANI = true;
			}
			else
			{
				Singleton<ResUpdateSys>.Instance.HJNODPCGDKE(CS_0024_003C_003E8__locals9.tablePath, CS_0024_003C_003E8__locals9.languageType, fLJLLILPOHI);
				CS_0024_003C_003E8__locals9._003C_003E4__this.POEOGLGKANI = true;
				CS_0024_003C_003E8__locals9._003C_003E4__this.EADBJIIFBLO?.Cancel();
				CS_0024_003C_003E8__locals9._003C_003E4__this.EADBJIIFBLO = null;
			}
		}, EADBJIIFBLO.Token);
	}

	private void MNPPJPCAJFC(DNJBEJGCEKM DKMPBDOFJNA)
	{
		UILoginPanel.SetActive(value: true);
		mButtonLogin.gameObject.SetActive(value: true);
		GMOMJHHEMPE();
	}

	private void FFDBEBGCBLD(bool NMBFAHLNFFF)
	{
		if (CahceClear != null)
		{
			CahceClear.enabled = NMBFAHLNFFF;
		}
		if (mSwitchAccount != null)
		{
			mSwitchAccount.enabled = NMBFAHLNFFF;
		}
		if (mDropdown != null)
		{
			mDropdown.enabled = NMBFAHLNFFF;
		}
	}

	private void EAMEDOBFOEH(Action JJKNCOLEFOO)
	{
		IBJCCPBLCAH CS_0024_003C_003E8__locals2 = new IBJCCPBLCAH();
		CS_0024_003C_003E8__locals2.callback = JJKNCOLEFOO;
		MessageBox.ShowTopMessageBox(LanguageDataManager.Instance.GetLanguageStringContent(112L), LanguageDataManager.Instance.GetLanguageStringContent(135L), null, (object param) =>
		{
			CS_0024_003C_003E8__locals2.callback?.Invoke();
		});
	}

	private void GFINJGJMNMI()
	{
		if (!KBEBLHEANKM.LHPJEEKKJCE() || mAppLogo == null)
		{
			return;
		}
		Transform transform = mAppLogo.transform.Find("Img_Logo_CHS");
		if (KBEBLHEANKM.BAJCCPMCAIN())
		{
			Transform transform2 = mAppLogo.transform.Find("Img_Logo_VN");
			transform?.gameObject.SetActive(value: false);
			transform2?.gameObject.SetActive(value: true);
			return;
		}
		switch (GameRoot.Instance?.LanguageType)
		{
		case DMKMMCGGAKC.CN:
			transform?.gameObject?.SetActive(value: true);
			break;
		case DMKMMCGGAKC.ZH_TC:
		{
			Transform transform5 = mAppLogo.transform.Find("Img_Logo_CHT");
			if (transform5 != null)
			{
				transform5.gameObject.SetActive(value: true);
				transform?.gameObject?.SetActive(value: false);
			}
			break;
		}
		case DMKMMCGGAKC.JA_JP:
		{
			Transform transform4 = mAppLogo.transform.Find("Img_Logo_JP");
			if (transform4 != null)
			{
				transform4.gameObject.SetActive(value: true);
				transform?.gameObject?.SetActive(value: false);
			}
			break;
		}
		case DMKMMCGGAKC.KO_KR:
		{
			Transform transform6 = mAppLogo.transform.Find("Img_Logo_KR");
			if (transform6 != null)
			{
				transform6.gameObject.SetActive(value: true);
				transform?.gameObject?.SetActive(value: false);
			}
			break;
		}
		default:
		{
			Transform transform3 = mAppLogo.transform.Find("Img_Logo_US");
			if (transform3 != null)
			{
				transform3.gameObject.SetActive(value: true);
				transform?.gameObject?.SetActive(value: false);
			}
			break;
		}
		}
	}

	private void EEHDKLJCGJB()
	{
		HOKGNJPDKMN();
		NPGMHILJIPO = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(5f, (object DMLAAAJAFLL) =>
		{
			FFDBEBGCBLD(NMBFAHLNFFF: true);
		});
	}

	private void AENMHAIBEEL(DNJBEJGCEKM DKMPBDOFJNA)
	{
		LoggerHelper.Info("OnChangeSDKServerFail");
		LGAAPJOIIJE = true;
		UILoginPanel.SetActive(value: true);
		mButtonLogin.gameObject.SetActive(value: true);
		mTransReconnect.gameObject.SetActive(value: true);
		UpdatePanel.gameObject.SetActive(value: false);
	}

	private void ILPJKFHAFBK(GameObject BPNAMLNEDMJ)
	{
		KNPBPOBHOAE CS_0024_003C_003E8__locals11 = new KNPBPOBHOAE();
		CS_0024_003C_003E8__locals11._003C_003E4__this = this;
		CS_0024_003C_003E8__locals11.serverDic = ClientConfig.ReqServerList;
		if (CS_0024_003C_003E8__locals11.serverDic == null)
		{
			LoggerHelper.Error("服务器列表为空");
			return;
		}
		string currentServerName = ClientConfig.CurrentServerName;
		CMMCFDOENDA.FJCKNDEFDKB(CS_0024_003C_003E8__locals11.serverDic, currentServerName, (string serverName) =>
		{
			HMOAEGPCOLE CS_0024_003C_003E8__locals15 = new HMOAEGPCOLE();
			CS_0024_003C_003E8__locals15.CS_0024_003C_003E8__locals1 = CS_0024_003C_003E8__locals11;
			CS_0024_003C_003E8__locals15.serverName = serverName;
			if (CS_0024_003C_003E8__locals11.serverDic.ContainsKey(CS_0024_003C_003E8__locals15.serverName))
			{
				CS_0024_003C_003E8__locals11._003C_003E4__this.EAMEDOBFOEH(() =>
				{
					CS_0024_003C_003E8__locals15.CS_0024_003C_003E8__locals1._003C_003E4__this.OCNEJDJFJAC(CS_0024_003C_003E8__locals15.serverName, CS_0024_003C_003E8__locals15.CS_0024_003C_003E8__locals1.serverDic.get_Item(CS_0024_003C_003E8__locals15.serverName));
				});
			}
		});
	}

	private void EKPIAOALIOB()
	{
		UpdatePanel.gameObject.SetActive(value: true);
		mButtonLogin.gameObject.SetActive(value: false);
		mTransStartGame.gameObject.SetActive(value: false);
		if (KBEBLHEANKM.LHPJEEKKJCE() && mTransReconnect != null)
		{
			mTransReconnect.gameObject.SetActive(value: false);
		}
		UILoginPanel.SetActive(value: false);
		LoginUI.SetActive(value: false);
	}

	private void GJJEDHEGMHB(ServerInfoData KLNFKBICIJF)
	{
		CCIPGEHHCMN();
		CACDAGACCLB();
		GameSettingConfig.SetString("NET_SERVER_IP_ADDR", KLNFKBICIJF.zone);
		AIBNMEKAEOB();
		PlatformLoginManager.PlatConfig.ExternalSetPlatInfo(KLNFKBICIJF);
		EKPIAOALIOB();
	}

	private void IDGEINJANAK(DNJBEJGCEKM DKMPBDOFJNA)
	{
		float cJKIMHCCNEJ = 0f;
		string languageStringContent = LanguageDataManager.Instance.GetLanguageStringContent(119L);
		FFHFNJLIDMJ(languageStringContent, cJKIMHCCNEJ);
	}

	private void MAPCNFCJKGM()
	{
		if (mButtonLogin.gameObject != null)
		{
			EventTriggerListener.GMBACJEEACH(mButtonLogin.gameObject).onClick = MAMOGHKBANN;
		}
		if (mButtonAudio != null)
		{
			EventTriggerListener.GMBACJEEACH(mButtonAudio.gameObject).onClick = IHHNFAKHIAK;
		}
		if (mButtonCloseAudioSetting != null)
		{
			EventTriggerListener.GMBACJEEACH(mButtonCloseAudioSetting.gameObject).onClick = DAEGAGDGNKG;
		}
		if (mButtonUser != null)
		{
			EventTriggerListener.GMBACJEEACH(mButtonUser.gameObject).onClick = FKEIJPEOJPK;
		}
		if (mAgeTipBtn != null)
		{
			EventTriggerListener.GMBACJEEACH(mAgeTipBtn.gameObject).onClick = MAMCDNKEOJB;
		}
		if (mCloseAgeTipBtn != null)
		{
			EventTriggerListener.GMBACJEEACH(mCloseAgeTipBtn.gameObject).onClick = EFNJBOJCKOP;
		}
		if (mSelectServerBtn != null)
		{
			EventTriggerListener.GMBACJEEACH(mSelectServerBtn.gameObject).onClick = ILPJKFHAFBK;
		}
		if (KBEBLHEANKM.LHPJEEKKJCE() && mButtonCustomService != null)
		{
			EventTriggerListener.GMBACJEEACH(mButtonCustomService.gameObject).onClick = DCNEDCAHNAF;
		}
		AMKHHEKMAAE?.Start(ILPJKFHAFBK);
		mSwitchAccount.onClick.AddListener(JGONEMDEOBE);
		mNewToggle.onValueChanged.AddListener(BDKNOKGCHKB);
		mUIContainerExitGame.onClick.AddListener(LNDPINBLLDM);
		PMOCMIOADCP();
		SkipTutorialToggle.onValueChanged.AddListener(HAOIDLAIFPJ);
		CahceClear.onClick.AddListener(NAOKOGABGLN);
	}

	private void DNKDDMJELGG(DNJBEJGCEKM DKMPBDOFJNA)
	{
		HOKGNJPDKMN();
		FFDBEBGCBLD(NMBFAHLNFFF: true);
		BCGPLAOGEOH(null);
	}

	private void IHHNFAKHIAK(GameObject BPNAMLNEDMJ)
	{
		AudioSettingRoot.gameObject.SetActive(value: true);
	}

	private void GAKLDDPCPIM(DNJBEJGCEKM DKMPBDOFJNA)
	{
		UpdatePanel.gameObject.SetActive(value: false);
		mButtonLogin.gameObject.SetActive(value: true);
		mTransStartGame.gameObject.SetActive(value: true);
		if (KBEBLHEANKM.LHPJEEKKJCE() && mTransReconnect != null)
		{
			mTransReconnect.gameObject.SetActive(value: false);
		}
		UILoginPanel.SetActive(value: true);
		LoginUI.SetActive(GameRoot.Instance.LoginServerType == -1);
		OMJCIMPKJDP();
	}

	private void BDKNOKGCHKB(bool EIPOGFFOLCB)
	{
		Singleton<AccountNetCmdHandler>.Instance.FMKLGGOPFMO = EIPOGFFOLCB;
	}

	private void IDKEFIAGFGE()
	{
		Canvas component = GetComponent<Canvas>();
		if (!(component == null))
		{
			Camera camera = transform.Find("UICamera")?.GetComponent<Camera>();
			if (!(camera == null) && !(GraphicsSettings.renderPipelineAsset == null))
			{
				component.renderMode = RenderMode.ScreenSpaceCamera;
				component.worldCamera = camera;
				UniversalAdditionalCameraData universalAdditionalCameraData = camera.GetUniversalAdditionalCameraData();
				universalAdditionalCameraData.renderType = CameraRenderType.CustomUILinear;
				universalAdditionalCameraData.SetRenderer(1);
			}
		}
	}

	private void KBFJOPPFGPM()
	{
	}

	private void CCEDMLKHFHA()
	{
		if (KBEBLHEANKM.LHPJEEKKJCE())
		{
			mAppropriateAgeTipLogo?.SetActive(value: false);
			if (!(mAlienChannelRootLogo == null))
			{
				mAlienChannelRootLogo.SetActive(value: true);
				Transform transform = mAlienChannelRootLogo.transform.Find("ImgHAOPLAY");
				Transform transform2 = mAlienChannelRootLogo.transform.Find("ImgSUNBORN");
				Transform transform3 = mAlienChannelRootLogo.transform.Find("ImgTHSGame");
				mAlienChannelRootLogo.transform.Find("ImgMICA")?.gameObject?.SetActive(value: true);
				if (GameRoot.Instance.ChannelType == PlatformSetting.ChannelType.HaoPlay)
				{
					transform2?.gameObject?.SetActive(value: false);
					transform?.gameObject?.SetActive(value: true);
					transform3?.gameObject?.SetActive(value: false);
				}
				else if (KBEBLHEANKM.BAJCCPMCAIN())
				{
					transform2?.gameObject?.SetActive(value: false);
					transform?.gameObject?.SetActive(value: false);
					transform3?.gameObject?.SetActive(value: true);
				}
				else
				{
					transform2?.gameObject?.SetActive(value: true);
					transform?.gameObject?.SetActive(value: false);
					transform3?.gameObject?.SetActive(value: false);
				}
			}
		}
		else
		{
			if (mAppropriateAgeTipLogo != null)
			{
				mAppropriateAgeTipLogo.SetActive(value: true);
			}
			if (mAlienChannelRootLogo != null)
			{
				mAlienChannelRootLogo.SetActive(value: false);
			}
		}
	}

	private void FFHFNJLIDMJ(string DKMPBDOFJNA, float CJKIMHCCNEJ)
	{
		if (float.IsNaN(CJKIMHCCNEJ))
		{
			CJKIMHCCNEJ = 0f;
		}
		BOLABKBLEEL.FillAmount = CJKIMHCCNEJ / 100f;
		LIJHOIDIKBE.text = $"{DKMPBDOFJNA} [{CJKIMHCCNEJ:N2}%]";
		PHOEKHJNPFL.text = "";
	}

	private void NICODOGBNBJ()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(35012u, IJPODGDABOP);
		Singleton<MessageSystemEx>.Instance.AddListener(35021u, NHDDLBPEPHK);
		Singleton<MessageSystemEx>.Instance.AddListener(35002u, DJIHNCAJBFC);
		Singleton<MessageSystemEx>.Instance.AddListener(35016u, NAKJMJIOCFD);
		Singleton<MessageSystemEx>.Instance.AddListener(33008u, EPACOOADBEH);
		Singleton<MessageSystemEx>.Instance.AddListener(35020u, BCGPLAOGEOH);
		Singleton<MessageSystemEx>.Instance.AddListener(35022u, HHLIFHDPEHL);
		Singleton<MessageSystemEx>.Instance.AddListener(33025u, AENMHAIBEEL);
		Singleton<MessageSystemEx>.Instance.AddListener(33028u, DNKDDMJELGG);
		Singleton<MessageSystemEx>.Instance.AddListener(33013u, GAKLDDPCPIM);
		AMKHHEKMAAE?.BKLNOBHICGJ();
	}

	private void FJGFBHLABKF()
	{
		LoginUI.SetActive(GameRoot.Instance.LoginServerType == -1);
	}

	public bool BHDIBIAHANP(GFVersion JCGMMANDMJD, string DBPHFOBPILG)
	{
		try
		{
			if (GFVersion.TryParse(DBPHFOBPILG, out var result))
			{
				LoggerHelper.Info($"ClientResult: {result.Major} {result.Minor} {result.Client}");
				if (JCGMMANDMJD.Major != result.Major)
				{
					return false;
				}
				if (JCGMMANDMJD.Minor != result.Minor)
				{
					return false;
				}
				if (JCGMMANDMJD.Client != result.Client)
				{
					return false;
				}
				return true;
			}
			return false;
		}
		catch (Exception)
		{
			return false;
		}
	}

	private void HKAONKEPGPF()
	{
		CIDPBNNJCFO.LENFOHBOHED(new HEGMILNMMGC());
		Texture.allowThreadedTextureCreation = true;
		EBCJIPKAPGO.CDBMPCFCPOC(EBCJIPKAPGO.FKLBLEGNADL.eLow);
		Application.targetFrameRate = EBCJIPKAPGO.OIGNLOMJACA();
	}

	private void MAMOGHKBANN(GameObject BPNAMLNEDMJ)
	{
		if (KBEBLHEANKM.JMCMDBIOGOP() && GMOMJHHEMPE())
		{
			return;
		}
		KFKAAODFDAO kFKAAODFDAO = new KFKAAODFDAO(PHLOHBPOEOA.ClickStart, 0, 2, "0", 0L, 0L);
		Singleton<MessageSystemEx>.Instance.SendMessage(LPHEALCCDFF.AppStartFunnelLog, null, kFKAAODFDAO);
		if (KBEBLHEANKM.BMFEIGNDHHH() && !KBEBLHEANKM.JMCMDBIOGOP())
		{
			if (!(bool)typeof(PlatformLoginManager).GetMethod("IsInitilized").Invoke(Singlet<PlatformLoginManager>.Instance, null))
			{
				typeof(PlatformLoginManager).GetMethod("ReInitialize").Invoke(Singlet<PlatformLoginManager>.Instance, null);
				return;
			}
			if ((bool)typeof(PlatformLoginManager).GetMethod("IsChangeSDkServerFailed").Invoke(Singlet<PlatformLoginManager>.Instance, null))
			{
				typeof(PlatformLoginManager).GetMethod("ChangeSDKServer", new Type[0]).Invoke(Singlet<PlatformLoginManager>.Instance, null);
				return;
			}
		}
		if (LGAAPJOIIJE)
		{
			LGAAPJOIIJE = false;
			DNKDDMJELGG(null);
		}
		else if (string.IsNullOrEmpty(mAccount.text) && GameRoot.Instance.LoginServerType == -1)
		{
			UnityEngine.Debug.LogError("账号为空");
		}
		else
		{
			if (Time.realtimeSinceStartup - HODHKFMKAKA < 3f)
			{
				return;
			}
			HODHKFMKAKA = Time.realtimeSinceStartup;
			if (Singleton<AccountNetCmdHandler>.Instance.GFEEMLPBKOD)
			{
				NKPCJIMOOLG.CKHGCCLDHFA("点击登录  等待之前的Login ！！！");
				return;
			}
			if (GameRoot.Instance.ChannelType == PlatformSetting.ChannelType.Bili && GameRoot.Instance.PlatformType == PlatformSetting.PlatformType.WIN)
			{
				try
				{
					TextAsset textAsset = Resources.Load<TextAsset>("Config/mica_sdk");
					if (textAsset != null)
					{
						JsonData jsonData = JsonMapper.ToObject(textAsset.text);
						jsonData.set_Item("ADChannelID", (JsonData)"bzpc");
						typeof(AccountAgent).GetField("_configJson", BindingFlags.Instance | BindingFlags.NonPublic).SetValue(Singlet<PlatformLoginManager>.Instance.AccountAgent, jsonData);
					}
				}
				catch (Exception ex)
				{
					NKPCJIMOOLG.CKHGCCLDHFA("OnLoginSelect:" + ex.ToString());
				}
			}
			FFDBEBGCBLD(NMBFAHLNFFF: false);
			EEHDKLJCGJB();
			KODJCHFMEAD();
		}
	}

	public void IDOGNDDJEBO(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xAF*/;
	}

	public void AJFELAHCILP(GameObject BPNAMLNEDMJ)
	{
		PlayerPrefs.DeleteKey("localUID");
		Singlet<PlatformLoginManager>.Instance.LogOut();
	}

	private void KCIANDMECAD()
	{
		if (KBEBLHEANKM.JMCMDBIOGOP())
		{
			HOMJKCMHFCE.JPDHPBOICCI("ps");
			return;
		}
		if (KBEBLHEANKM.BAJCCPMCAIN())
		{
			HOMJKCMHFCE.JPDHPBOICCI("vn");
		}
		else if (KBEBLHEANKM.LHPJEEKKJCE())
		{
			if (KBEBLHEANKM.CMHFNFBJDOF())
			{
				if (DebugCenter.Instance.RegionType == DebugCenter.PHJBOCABHFC.none)
				{
					HOMJKCMHFCE.JPDHPBOICCI(null);
				}
				else
				{
					HOMJKCMHFCE.JPDHPBOICCI(DebugCenter.Instance.RegionType.ToString());
				}
			}
			else if (KBEBLHEANKM.OKNPILEHHAG())
			{
				HOMJKCMHFCE.JPDHPBOICCI(ClientConfig.CurrentServerName);
			}
			else
			{
				HOMJKCMHFCE.JPDHPBOICCI("us");
			}
		}
		else if (KBEBLHEANKM.JMCMDBIOGOP())
		{
			HOMJKCMHFCE.JPDHPBOICCI("ps");
		}
		else
		{
			HOMJKCMHFCE.JPDHPBOICCI("cn");
		}
		Singleton<MessageSystemEx>.Instance.SendMessage(33026u, null);
	}

	private void FJIMPDBBLLK(DNJBEJGCEKM DKMPBDOFJNA)
	{
		string oEIPDCMDMME = DKMPBDOFJNA.PGLIFEADPLM as string;
		string text = (ACACBIKBHMF = LanguageDataManager.Instance.GetLanguageStringContent(20L));
		LIJHOIDIKBE.text = text;
		DANCLAAOPDM(oEIPDCMDMME, 0f);
	}

	private void BCGPLAOGEOH(DNJBEJGCEKM DKMPBDOFJNA)
	{
		CCIPGEHHCMN();
		CACDAGACCLB();
		AIBNMEKAEOB();
		EKPIAOALIOB();
	}

	private void DOGMKPGMPHC()
	{
		bool flag = KBEBLHEANKM.LHPJEEKKJCE() && GameRoot.Instance.ChannelType == PlatformSetting.ChannelType.HaoPlay && KKJKCPCHEGN();
		if (flag)
		{
			AMKHHEKMAAE = new JIPFPJEFHPM();
		}
		if (AMKHHEKMAAE != null)
		{
			AMKHHEKMAAE.GLBPBKBLCOE(serverRoot, serverTag, serverCurrent, serverSelectBtn);
		}
		if (null != serverRoot)
		{
			serverRoot.gameObject.SetActive(flag);
		}
	}
}
