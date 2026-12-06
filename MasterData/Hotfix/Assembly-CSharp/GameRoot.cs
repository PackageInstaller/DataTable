using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using CommonFrameWork;
using FPSTest;
using GF2.Message;
using GF2.SDK;
using HT.Framework.DebugHelp;
using LitJson;
using LogEngine;
using MICASDK;
using Sentry.Unity;
using UI.MultiPlatform;
using Unity.Profiling;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.Rendering;
using UnityEngine.UI;

[LCKEAHJOPBF(ONHPIAFNBKA.No)]
public class GameRoot : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class DHKHCLFJAEJ : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Invalid branch target*/;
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
				/*Error near IL_0002: Invalid branch target*/;
			}
		}

		[DebuggerHidden]
		public DHKHCLFJAEJ(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			if (_003C_003E1__state != 0)
			{
				return false;
			}
			_003C_003E1__state = -1;
			BetterStreamingAssets.Initialize();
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
	private sealed class BJDCIHKENBP : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public GameRoot _003C_003E4__this;

		public ECNCHBFLAIN system;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Not a type handle*/;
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
				/*Error near IL_0002: Not a type handle*/;
			}
		}

		[DebuggerHidden]
		public BJDCIHKENBP(int _003C_003E1__state)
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
			GameRoot gameRoot = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				if (!gameRoot.GDOFJHADKJC.Contains(system))
				{
					system.CLOLOIGJNFF();
					gameRoot.GDOFJHADKJC.Add(system);
				}
				_003C_003E2__current = null;
				_003C_003E1__state = 1;
				return true;
			case 1:
				_003C_003E1__state = -1;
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
	private sealed class PHJMEECDFBJ : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public ECNCHBFLAIN system;

		public GameRoot _003C_003E4__this;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xCA*/;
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
				/*Error near IL_0002: Unknown opcode: 0xCA*/;
			}
		}

		[DebuggerHidden]
		public PHJMEECDFBJ(int _003C_003E1__state)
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
			GameRoot gameRoot = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				system.CLOLOIGJNFF();
				gameRoot.GDOFJHADKJC.Add(system);
				_003C_003E2__current = null;
				_003C_003E1__state = 1;
				return true;
			case 1:
				_003C_003E1__state = -1;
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
	private sealed class ABNBDIBLMJO : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public GameRoot _003C_003E4__this;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xCE*/;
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
				/*Error near IL_0002: Unknown opcode: 0xCE*/;
			}
		}

		[DebuggerHidden]
		public ABNBDIBLMJO(int _003C_003E1__state)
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
			GameRoot kBCGLFOFBDE = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				Singleton<MessageSystemEx>.Instance.AddListener(4004u, kBCGLFOFBDE.OILLHKMJBHE);
				_003C_003E2__current = null;
				_003C_003E1__state = 1;
				return true;
			case 1:
				_003C_003E1__state = -1;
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
	private sealed class HLNFLCJOHCJ : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0004: Stack underflow*/ <= /*Error near IL_0004: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0006: Stack underflow*/ >= /*Error near IL_0006: Stack underflow*/)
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
				if (/*Error near IL_0004: Stack underflow*/ <= /*Error near IL_0004: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0006: Stack underflow*/ >= /*Error near IL_0006: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		[DebuggerHidden]
		public HLNFLCJOHCJ(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			switch (_003C_003E1__state)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				Singleton<DMAIBPDOCDD>.Instance.EHEJJNCPOFC();
				_003C_003E2__current = null;
				_003C_003E1__state = 1;
				return true;
			case 1:
				_003C_003E1__state = -1;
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
	private sealed class GHPGHDBEILJ : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public GameRoot _003C_003E4__this;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0004: Stack underflow*/ != /*Error near IL_0004: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0006: Stack underflow*/ >= /*Error near IL_0006: Stack underflow*/)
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
				if (/*Error near IL_0004: Stack underflow*/ != /*Error near IL_0004: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0006: Stack underflow*/ >= /*Error near IL_0006: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		[DebuggerHidden]
		public GHPGHDBEILJ(int _003C_003E1__state)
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
			GameRoot gameRoot = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				GCGFPPCLEOH.POKIHFKLHOF();
				gameRoot.LOPKBHPMENK = gameRoot.GetComponent<StatWatcher>();
				if (gameRoot.LOPKBHPMENK != null)
				{
					gameRoot.LOPKBHPMENK.enabled = true;
				}
				gameRoot.DNMBGNEOJPI();
				gameRoot.INFGEIIODKO();
				gameRoot.gameObject.GGIKAPJFCNL<CrashReporter>();
				if (GameSettingConfig.GetString("debug_fpscounter") != "")
				{
					gameRoot.gameObject.AddComponent<FPSCounter>();
				}
				gameRoot.CDDFIDCNBKJ = true;
				_003C_003E2__current = null;
				_003C_003E1__state = 1;
				return true;
			case 1:
				_003C_003E1__state = -1;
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
	private sealed class BJMCGOBNNPG : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public GameRoot _003C_003E4__this;

		public ECNCHBFLAIN system;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0004: Stack underflow*/ <= /*Error near IL_0004: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0006: Stack underflow*/ >= /*Error near IL_0006: Stack underflow*/)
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
				if (/*Error near IL_0004: Stack underflow*/ <= /*Error near IL_0004: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0006: Stack underflow*/ >= /*Error near IL_0006: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		[DebuggerHidden]
		public BJMCGOBNNPG(int _003C_003E1__state)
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
			GameRoot gameRoot = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				if (!gameRoot.GDOFJHADKJC.Contains(system))
				{
					system.CLOLOIGJNFF();
					gameRoot.GDOFJHADKJC.Add(system);
				}
				_003C_003E2__current = null;
				_003C_003E1__state = 1;
				return true;
			case 1:
				_003C_003E1__state = -1;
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
	private sealed class BBFDFMCEJOM : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public GameRoot _003C_003E4__this;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_0007: Stack underflow*/ != 0)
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
				if ((int)/*Error near IL_0007: Stack underflow*/ != 0)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error: End of method reached without returning.*/;
			}
		}

		[DebuggerHidden]
		public BBFDFMCEJOM(int _003C_003E1__state)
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
			GameRoot gameRoot = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				gameRoot.PKIDBHEBECN = true;
				_003C_003E2__current = null;
				_003C_003E1__state = 1;
				return true;
			case 1:
				_003C_003E1__state = -1;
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

	public string ClientVersion = "0.1.0.0.0";

	public bool ArtPreviewScene;

	public bool FullCharacterTest = true;

	public const string cRootName = "_GameRoot";

	public GameObject DebugRoot;

	private StatWatcher LOPKBHPMENK;

	[HideInInspector]
	public bool needCheckUpdate;

	public DMKMMCGGAKC LanguageType = DMKMMCGGAKC.JA_JP;

	private EFEHBNBJBFI LIFJIEAELAN;

	private ECNCHBFLAIN[] IOJNJIPOJCC = new ECNCHBFLAIN[3]
	{
		Singleton<DownloadSys>.Instance,
		Singleton<ILGCDGNEIGJ>.Instance,
		Singleton<MNNJGFGPHPK>.Instance
	};

	private ECNCHBFLAIN[] IFBMKNAGHKC = new ECNCHBFLAIN[29]
	{
		Singleton<OLIFGNKDKGL>.Instance,
		Singleton<PGDFNLMHIGH>.Instance,
		Singleton<AHLDGDCHIPA>.Instance,
		Singleton<DownloadSys>.Instance,
		Singleton<ILGCDGNEIGJ>.Instance,
		Singleton<MNNJGFGPHPK>.Instance,
		Singleton<IMNEKPAMOBK>.Instance,
		Singleton<OLOPEGPBALI>.Instance,
		Singleton<KCKFAOPPOGK>.Instance,
		Singleton<JIHMNDGPNMF>.Instance,
		Singleton<GHGCBIIEHFO>.Instance,
		Singleton<FBMILMFLJFI>.Instance,
		Singleton<DAKEBNIBNDP>.Instance,
		Singleton<KOOODOBOGBA>.Instance,
		Singleton<MessageSystemEx>.Instance,
		Singleton<GIFAMAJJIJH>.Instance,
		Singleton<KPCJJPMADCP>.Instance,
		Singleton<BOKKNKBDPAP>.Instance,
		Singleton<POIKMNKBCAF>.Instance,
		Singleton<COMGBHKHDOF>.Instance,
		Singleton<KIENJEIHOOM>.Instance,
		Singleton<ONBHCLCNKEA>.Instance,
		Singleton<IHNCCNCGBBM>.Instance,
		Singleton<BKIBOJKMDGF>.Instance,
		Singleton<ANOHKGCHPHH>.Instance,
		Singleton<EDKIFPKEJCF>.Instance,
		Singleton<INILNBIPACN>.Instance,
		Singleton<NNIJOGMCHKA>.Instance,
		Singleton<GLPNLDJOLPF>.Instance
	};

	private ECNCHBFLAIN[] LIDMEHPKDJB = new ECNCHBFLAIN[19]
	{
		Singleton<ONBHCLCNKEA>.Instance,
		Singleton<OLIFGNKDKGL>.Instance,
		Singleton<PGDFNLMHIGH>.Instance,
		Singleton<AHLDGDCHIPA>.Instance,
		Singleton<DownloadSys>.Instance,
		Singleton<ILGCDGNEIGJ>.Instance,
		Singleton<MNNJGFGPHPK>.Instance,
		Singleton<IMNEKPAMOBK>.Instance,
		Singleton<OLOPEGPBALI>.Instance,
		Singleton<KCKFAOPPOGK>.Instance,
		Singleton<JIHMNDGPNMF>.Instance,
		Singleton<MessageSystemEx>.Instance,
		Singleton<GHGCBIIEHFO>.Instance,
		Singleton<FBMILMFLJFI>.Instance,
		Singleton<DAKEBNIBNDP>.Instance,
		Singleton<GIFAMAJJIJH>.Instance,
		Singleton<KPCJJPMADCP>.Instance,
		Singleton<BOKKNKBDPAP>.Instance,
		Singleton<EDKIFPKEJCF>.Instance
	};

	private ECNCHBFLAIN[] NNLDOJPFFAO = new ECNCHBFLAIN[9]
	{
		Singleton<KOOODOBOGBA>.Instance,
		Singleton<POIKMNKBCAF>.Instance,
		Singleton<COMGBHKHDOF>.Instance,
		Singleton<KIENJEIHOOM>.Instance,
		Singleton<IHNCCNCGBBM>.Instance,
		Singleton<BKIBOJKMDGF>.Instance,
		Singleton<ANOHKGCHPHH>.Instance,
		Singleton<NNIJOGMCHKA>.Instance,
		Singleton<GLPNLDJOLPF>.Instance
	};

	private bool CDDFIDCNBKJ;

	private bool PKIDBHEBECN;

	private Queue<IEnumerator> BFKKIKBPGEA = new Queue<IEnumerator>();

	private Queue<IEnumerator> OBPLOJCGCKD = new Queue<IEnumerator>();

	private IEnumerator BGEJOMMJCDA;

	private IEnumerator OGHJKKHJMGL;

	public string DefaultDevelopmentServerName = "dev";

	public string DefaultBranch = "trunk";

	public JNPNBDMGFKB.JEJPLLIPMBJ AdapterPlatform = JNPNBDMGFKB.JEJPLLIPMBJ.Mobile;

	public PlatformSetting.RegionServerType OriginRegionServerType;

	public PlatformSetting.RegionServerType RegionServerType;

	public PlatformSetting.PlatformType PlatformType;

	public PlatformSetting.ChannelType ChannelType;

	public int LoginServerType;

	private List<ECNCHBFLAIN> GDOFJHADKJC = new List<ECNCHBFLAIN>();

	private static GameRoot KIADMKKOEEF;

	private string GEEBKOJJPNE = "6772af4b42";

	private string ECLBENECCGG = "ef52f82a7f";

	private LoginNew.CDBABFHOICG DFMNKEOOHPF;

	private static readonly MethodInfo BDKIBMFLCKF;

	public static bool EnableFreeCameraShortcut;

	private bool KBECBOBBKLI = true;

	private bool LPDDPNLCJON;

	public bool BEBMLCJKHDP => CDDFIDCNBKJ;

	public static GameRoot Instance
	{
		get
		{
			if (KIADMKKOEEF == null)
			{
				GameObject gameObject = GameObject.Find("_GameRoot");
				if (gameObject == null)
				{
					return null;
				}
				KIADMKKOEEF = gameObject.GetComponent<GameRoot>();
				if (KIADMKKOEEF == null)
				{
					return null;
				}
			}
			return KIADMKKOEEF;
		}
	}

	public void CNPBKPOBKKB()
	{
		for (int i = 0; i < GDOFJHADKJC.Count; i++)
		{
			GDOFJHADKJC.get_Item(i).CNPBKPOBKKB();
		}
	}

	[IteratorStateMachine(typeof(GHPGHDBEILJ))]
	[CompilerGenerated]
	private IEnumerator BDLMJMKNHGG()
	{
		//yield-return decompiler failed: Could not find currentField
		return new GHPGHDBEILJ(0)
		{
			_003C_003E4__this = this
		};
	}

	[IteratorStateMachine(typeof(ABNBDIBLMJO))]
	[CompilerGenerated]
	private IEnumerator AKJJMIJAPAF()
	{
		//yield-return decompiler failed: Could not find currentField
		return new ABNBDIBLMJO(0)
		{
			_003C_003E4__this = this
		};
	}

	private bool JJHIBENCHFB()
	{
		LoggerHelper.Info("GF2 Sentry ServerAllowReportSentry ...");
		if (KBEBLHEANKM.CMHFNFBJDOF())
		{
			LoggerHelper.Info("GF2 Sentry ServerAllowReportSentry Dev False ...");
			return false;
		}
		if (Singleton<ANOHKGCHPHH>.Instance.FBLIKIPELPP)
		{
			LoggerHelper.Info("GF2 Sentry ServerAllowReportSentry True ...");
			return true;
		}
		LoggerHelper.Info("GF2 Sentry ServerAllowReportSentry False ...");
		return false;
	}

	public void OILLHKMJBHE(DNJBEJGCEKM DEBMNNHHPOB)
	{
		ECNCHBFLAIN[] nNLDOJPFFAO = NNLDOJPFFAO;
		foreach (ECNCHBFLAIN hLIPHBIPNJE in nNLDOJPFFAO)
		{
			OBPLOJCGCKD.Enqueue(DPJPDODJFMK(hLIPHBIPNJE));
		}
		OBPLOJCGCKD.Enqueue(FJEJFDFKABF());
	}

	[CompilerGenerated]
	private void GOKPMNFEOJM(SentryUnityOptions EGDBNFCGDDA)
	{
		try
		{
			LECKOCCFLBP(Application.persistentDataPath + "/SentryNative");
			LECKOCCFLBP(Path.GetFullPath(Path.Combine(Application.dataPath, "..")) + "/.sentry-native");
		}
		catch (Exception)
		{
		}
		ScriptableObject.CreateInstance<GF2SentryRuntimeConfiguration>().Configure(EGDBNFCGDDA);
		EGDBNFCGDDA.Enabled = false;
		EGDBNFCGDDA.Dsn = "";
		EGDBNFCGDDA.WindowsNativeSupportEnabled = false;
		EGDBNFCGDDA.AndroidNativeSupportEnabled = false;
		EGDBNFCGDDA.IosNativeSupportEnabled = false;
		EGDBNFCGDDA.LinuxNativeSupportEnabled = false;
		EGDBNFCGDDA.MacosNativeSupportEnabled = false;
	}

	private void FKDMGGCFAHE()
	{
		try
		{
			string path = Path.Combine(Application.persistentDataPath, "Player-prev.log");
			if (File.Exists(path))
			{
				File.Delete(path);
			}
		}
		catch (Exception ex)
		{
			UnityEngine.Debug.LogError("Error:" + ex.Message);
		}
	}

	private void BNDGIDPIKDL()
	{
	}

	public void FixedUpdate()
	{
		JNAKFIMCMCL();
	}

	private void EONIJNCGFHH(Queue<IEnumerator> HFPNIAIPPMH, ref IEnumerator DOAMIAHMGBK)
	{
		if (!object.Equals(0, HFPNIAIPPMH.Count))
		{
			if (DOAMIAHMGBK == null)
			{
				DOAMIAHMGBK = HFPNIAIPPMH.Dequeue();
			}
			if (!DOAMIAHMGBK.MoveNext())
			{
				DOAMIAHMGBK = null;
			}
			else if (DOAMIAHMGBK.Current is IEnumerator)
			{
				DOAMIAHMGBK = DOAMIAHMGBK.Current as IEnumerator;
			}
		}
	}

	public void EBKFKJAHFDH(JNPNBDMGFKB.JEJPLLIPMBJ FOMFAONJJPG)
	{
		AdapterPlatform = FOMFAONJJPG;
		BDPLELCGEBI();
	}

	public void JCKDOJHLGEG()
	{
		if (LOPKBHPMENK != null)
		{
			LOPKBHPMENK.enabled = !LOPKBHPMENK.enabled;
		}
	}

	private void OHAHPDBIDBD()
	{
		string resourceCachePath = GameSettingConfig.GetResourceCachePath();
		LoggerHelper.Info(" ConfigPath " + resourceCachePath);
		JsonData splitConfig = SplitConfigUtilTypeClass.GetInstance().GetSplitConfig(resourceCachePath);
		if (splitConfig != null)
		{
			if (splitConfig.Contains("LoginType"))
			{
				string[] array = splitConfig.get_Item("LoginType").String.Split('.');
				RegionServerType = (PlatformSetting.RegionServerType)int.Parse(array[0]);
				PlatformType = (PlatformSetting.PlatformType)int.Parse(array[1]);
				ChannelType = (PlatformSetting.ChannelType)int.Parse(array[2]);
				LoginServerType = int.Parse(array[3]);
			}
			if (splitConfig.Contains("ClientVersion"))
			{
				ClientVersion = splitConfig.get_Item("ClientVersion").String;
			}
			if (splitConfig.Contains("ServerBranchName"))
			{
				DefaultBranch = splitConfig.get_Item("ServerBranchName").String;
				DefaultDevelopmentServerName = splitConfig.get_Item("ServerBranchName").String;
			}
		}
		else
		{
			LoggerHelper.Info("[GameRoot]configJson is null");
		}
	}

	public Coroutine StartCoroutineSys(IEnumerator routine)
	{
		return StartCoroutine(routine);
	}

	private void PKPOBCDMGGK()
	{
		if (KBEBLHEANKM.INDIGNBMJMP() && ChannelType != PlatformSetting.ChannelType.Bili)
		{
			FKDMGGCFAHE();
			UnityEngine.Debug.unityLogger.filterLogType = LogType.Warning;
		}
	}

	[IteratorStateMachine(typeof(HLNFLCJOHCJ))]
	[CompilerGenerated]
	internal static IEnumerator GBLLOOFIFBM()
	{
		//yield-return decompiler failed: Could not find currentField
		return new HLNFLCJOHCJ(0);
	}

	public void Update()
	{
		try
		{
			PlatformLoginManager instance = Singlet<PlatformLoginManager>.Instance;
			BDKIBMFLCKF?.Invoke(instance, null);
		}
		catch (TargetInvocationException ex)
		{
			LoggerHelper.Error(ex.InnerException?.ToString() ?? ex.ToString());
		}
		catch (Exception ex2)
		{
			LoggerHelper.Error(ex2.ToString());
		}
		UnityEngine.Debug.developerConsoleVisible = false;
		DFMNKEOOHPF?.Update();
		LIFJIEAELAN.Update();
		DKPKAKAEJLO.IMEHFOJFKKB.Update();
		if (!CDDFIDCNBKJ)
		{
			JFDILAFMMIO();
		}
		else
		{
			NEEKOPIIJGD();
			Singleton<NJAHFIIIBEB>.Instance.Update();
		}
		if (!PKIDBHEBECN)
		{
			CHBAGLHBAIC();
		}
		if (Input.GetKey(KeyCode.LeftAlt) && Input.GetKeyDown(KeyCode.Return))
		{
			switch (DOIAAKIFOEE.IGECGDACECE)
			{
			case 0:
				DOIAAKIFOEE.IGECGDACECE = 1;
				break;
			case 1:
				DOIAAKIFOEE.IGECGDACECE = 0;
				break;
			}
		}
	}

	private bool OEPMPKHAHHH()
	{
		try
		{
			IPAddress[] addressList = Dns.GetHostEntry("www.baidu.com").AddressList;
			for (int i = 0; i < addressList.Length; i++)
			{
				if (addressList[i].AddressFamily == AddressFamily.InterNetworkV6)
				{
					return true;
				}
			}
		}
		catch (Exception ex)
		{
			NKPCJIMOOLG.HCACLDKOOCC(" checkNetworkCnAsync error " + ex.Message);
		}
		return false;
	}

	private void OFFNOMPAAAL()
	{
		LoggerHelper.Info("GF2 Sentry ShutDownSentry START ...");
		LoggerHelper.EnableSentry = false;
		LoggerHelper.SetEnableSentryManual(isEnable: false);
		LoggerHelper.SetEnableSentryManual(isEnable: true, (SentryUnityOptions EGDBNFCGDDA) =>
		{
			try
			{
				LECKOCCFLBP(Application.persistentDataPath + "/SentryNative");
				LECKOCCFLBP(Path.GetFullPath(Path.Combine(Application.dataPath, "..")) + "/.sentry-native");
			}
			catch (Exception)
			{
			}
			ScriptableObject.CreateInstance<GF2SentryRuntimeConfiguration>().Configure(EGDBNFCGDDA);
			EGDBNFCGDDA.Enabled = false;
			EGDBNFCGDDA.Dsn = "";
			EGDBNFCGDDA.WindowsNativeSupportEnabled = false;
			EGDBNFCGDDA.AndroidNativeSupportEnabled = false;
			EGDBNFCGDDA.IosNativeSupportEnabled = false;
			EGDBNFCGDDA.LinuxNativeSupportEnabled = false;
			EGDBNFCGDDA.MacosNativeSupportEnabled = false;
		});
		LoggerHelper.Info("GF2 Sentry ShutDownSentry END ...");
	}

	private void OHNHEJEAEMD()
	{
		for (int num = GDOFJHADKJC.Count - 1; num >= 0; num--)
		{
			if (GDOFJHADKJC.get_Item(num) != null)
			{
				try
				{
					GDOFJHADKJC.get_Item(num).ClearSysData();
				}
				catch (Exception arg)
				{
					UnityEngine.Debug.LogError($"GameRoot Clear System Data Error：{GDOFJHADKJC.get_Item(num).GetType()} Message：{arg}");
				}
			}
		}
		for (int num2 = GDOFJHADKJC.Count - 1; num2 >= 0; num2--)
		{
			if (GDOFJHADKJC.get_Item(num2) != null)
			{
				try
				{
					GDOFJHADKJC.get_Item(num2).AOLIBMFIGEL();
				}
				catch (Exception arg2)
				{
					UnityEngine.Debug.LogError($"GameRoot Unload System Error：{GDOFJHADKJC.get_Item(num2).GetType()} Message：{arg2}");
				}
				GDOFJHADKJC.set_Item(num2, (ECNCHBFLAIN)null);
			}
		}
		GDOFJHADKJC.Clear();
		try
		{
			Singleton<DMAIBPDOCDD>.Instance.HHDHEEPJKHB();
		}
		catch (Exception arg3)
		{
			UnityEngine.Debug.LogError($"Destroy System Error: {arg3}");
		}
	}

	private void JFDILAFMMIO()
	{
		EONIJNCGFHH(BFKKIKBPGEA, ref BGEJOMMJCDA);
	}

	private void DNMBGNEOJPI()
	{
		Singleton<NODBLCLNAJG>.Instance.LPGHBBNLIFA();
	}

	public void Start()
	{
		Singleton<MBHDLHCPHHN>.Instance.FJADCPBDBJH();
		Screen.sleepTimeout = -1;
		if (SystemInfo.systemMemorySize >= 3584)
		{
			DebugCenter.Instance.GGKJCGLJEKO(EBCNKEFEGNE.EnableLog, BNPBMFCMPDL: true);
			LoggerHelper.EnableLog = true;
		}
		else
		{
			LoggerHelper.EnableLog = DebugCenter.Instance.FMHDOCKNKHF(EBCNKEFEGNE.EnableLog);
		}
		if (Instance.LoginServerType == -1 && !Application.isEditor)
		{
			new GFHACCLMAMO().CIADHEHLLEC();
		}
		EBCJIPKAPGO.CDBMPCFCPOC(EBCJIPKAPGO.FKLBLEGNADL.eLow);
		Application.targetFrameRate = EBCJIPKAPGO.OIGNLOMJACA();
		DebugCenter.Instance.GGKJCGLJEKO(EBCNKEFEGNE.EnableDirectorLog, BNPBMFCMPDL: true);
		if ((bool)DebugRoot)
		{
			DebugRoot.GGIKAPJFCNL<Debug_GMCommon>();
		}
		if (SystemInfo.SupportsRenderTextureFormat(RenderTextureFormat.ARGBHalf))
		{
			Graphics.activeTier = GraphicsTier.Tier2;
		}
		else if (SystemInfo.SupportsRenderTextureFormat(RenderTextureFormat.RGB111110Float))
		{
			Graphics.activeTier = GraphicsTier.Tier3;
		}
		else
		{
			Graphics.activeTier = GraphicsTier.Tier1;
		}
		QualitySettings.softVegetation = true;
		try
		{
			GDMKOKFJLEI();
		}
		catch (Exception ex)
		{
			NKPCJIMOOLG.HCACLDKOOCC(ex.ToString());
		}
		try
		{
			NEGELFDHKMC();
		}
		catch (Exception ex2)
		{
			NKPCJIMOOLG.HCACLDKOOCC(ex2.ToString());
		}
		Singleton<MessageSystemEx>.Instance.AddGlobalListener(1214u, PHFIHIMLPGG);
	}

	public void KEOFHCPAJHM(bool CPKOIADFCIL = false)
	{
		try
		{
			LoggerHelper.EnableSentry = false;
			LoggerHelper.EnableSentry = true;
			LoggerHelper.Info("GF2 Sentry UpdateSentryInfo START ... ");
			LoggerHelper.Info("GF2 Sentry UpdateSentryInfo onlyReportCrash: " + CPKOIADFCIL);
			LoggerHelper.EnableSentryOnlyCrashReport = CPKOIADFCIL;
			LoggerHelper.SentryLogLevel = eLogLevel.eLOG_ERROR;
			LoggerHelper.SentryBreadcrumbLevel = eLogLevel.eLOG_ERROR;
			LoggerHelper.BreadcrumbsMaxCount = 25;
			LoggerHelper.ClearSentryDefault();
			string value = "";
			string value2 = "";
			if (!CPKOIADFCIL)
			{
				uint num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
				value = num.ToString();
				DateTime dateTime = DKPKAKAEJLO.ODOGCFLNIEM(num);
				value2 = $"{dateTime.Year}-{dateTime.Month}-{dateTime.Day} {dateTime.Hour}:{dateTime.Minute}:{dateTime.Second}";
			}
			LoggerHelper.DefaultSentryTag = new Dictionary<string, string>
			{
				{ "GF2LogSource", "GF2UnityDebug" },
				{
					"GF2UID",
					CPKOIADFCIL ? "Unknown" : Singleton<AccountNetCmdHandler>.Instance.GetUID().ToString()
				},
				{
					"GF2ClientVersion",
					CPKOIADFCIL ? ClientVersion : ResUtils.GetGetClientVersion()
				},
				{
					"GF2RegionServerType",
					OriginRegionServerType.ToString()
				},
				{
					"GF2LoginServerType",
					LoginServerType.ToString()
				},
				{
					"GF2PlatformType",
					PlatformType.ToString()
				},
				{
					"GF2ChannelType",
					ChannelType.ToString()
				},
				{ "GF2AccountLoginTS", value },
				{ "GF2AccountLoginDate", value2 }
			};
			LoggerHelper.InitSentryScopeTag();
			KNBBLJOEMEJ();
			if (!CPKOIADFCIL && !JJHIBENCHFB())
			{
				LoggerHelper.EnableSentry = false;
			}
			LoggerHelper.Info("GF2 Sentry UpdateSentryInfo END ... ");
		}
		catch (Exception)
		{
			LoggerHelper.Info("GF2 Sentry UpdateSentryInfo throw Exception ... ");
		}
	}

	private void KCCHHDAOFOB()
	{
		try
		{
			Type type = Type.GetType("Plugins.MT_PS5_SDKS.MT_PS5_SDK_Lib.Base.LogU");
			if (type == null)
			{
				Console.WriteLine("未找到 LogU 类型");
				return;
			}
			FieldInfo field = type.GetField("isLogOpen", BindingFlags.Static | BindingFlags.Public);
			if (field == null)
			{
				Console.WriteLine("未找到 isLogOpen 属性");
				return;
			}
			if (!field.IsPublic)
			{
				Console.WriteLine("isLogOpen 属性是只读的，无法设置");
				return;
			}
			field.SetValue(null, true);
			Console.WriteLine("成功设置 LogU.isLogOpen = true");
		}
		catch (Exception ex)
		{
			Console.WriteLine("设置属性时发生错误: " + ex.Message);
		}
	}

	private void LECKOCCFLBP(string EBCDNACBOIH)
	{
		LoggerHelper.Info("GF2 Sentry ClearSentryNativeFiles: " + EBCDNACBOIH);
		if (Directory.Exists(EBCDNACBOIH))
		{
			string[] files = Directory.GetFiles(EBCDNACBOIH);
			foreach (string text in files)
			{
				LoggerHelper.Info("GF2 Sentry try delete file : " + text);
				try
				{
					File.Delete(text);
					LoggerHelper.Info("GF2 Sentry delete file : " + EBCDNACBOIH + "/" + text);
				}
				catch (Exception)
				{
				}
			}
			files = Directory.GetDirectories(EBCDNACBOIH);
			foreach (string text2 in files)
			{
				LoggerHelper.Info("GF2 Sentry try delete directory : " + text2);
				try
				{
					Directory.Delete(text2, recursive: true);
					LoggerHelper.Info("GF2 Sentry delete directory : " + EBCDNACBOIH + "/" + text2);
				}
				catch (Exception)
				{
				}
			}
		}
		else
		{
			LoggerHelper.Info("GF2 Sentry DoNot have sentryFilesPath:" + EBCDNACBOIH);
		}
	}

	private bool CKMIDIJOBFO()
	{
		try
		{
			DDJPLFHNGEN();
			LoggerHelper.OnApplicationExit();
		}
		catch (Exception)
		{
		}
		try
		{
			if (OEPMPKHAHHH())
			{
				DIBBDJIGONN();
			}
			else
			{
				Singlet<PlatformLoginManager>.Instance.QuitClient();
				ProcessHelper.KillProcess((uint)ProcessHelper.GetCurrentProcessID());
			}
		}
		catch (Exception)
		{
			ProcessHelper.KillProcess((uint)ProcessHelper.GetCurrentProcessID());
		}
		return false;
	}

	private void PHFIHIMLPGG(DNJBEJGCEKM DKMPBDOFJNA)
	{
		IFONOONFFFM.PHFIHIMLPGG(this);
	}

	public void OnApplicationFocus(bool LBOBOOFNJIE)
	{
		_ = Singleton<AccountNetCmdHandler>.Instance.IsLogin() & LBOBOOFNJIE;
		Singleton<MessageSystemEx>.Instance.SendMessage(4009u, LBOBOOFNJIE);
		Singleton<DMAIBPDOCDD>.Instance.GCJMMKHLHPN(LBOBOOFNJIE);
	}

	[IteratorStateMachine(typeof(DHKHCLFJAEJ))]
	private IEnumerator GNPFHAMJDDB()
	{
		//yield-return decompiler failed: Could not find currentField
		return new DHKHCLFJAEJ(0);
	}

	public bool GGIIACFLIEG()
	{
		if (PlatformType == PlatformSetting.PlatformType.ANDROID)
		{
			return ChannelType == PlatformSetting.ChannelType.Bili;
		}
		return false;
	}

	public bool OJJEHDMPAEB()
	{
		return LIFJIEAELAN.LCDONIPIMKF;
	}

	public void PCBOJDKFLDP()
	{
		Singleton<NODBLCLNAJG>.Instance.NIJCKENBIHJ();
	}

	private void EOFJHCGODCD()
	{
	}

	public bool DAKDPMJJOIG()
	{
		return PlatformType == PlatformSetting.PlatformType.ANDROID;
	}

	private void MCFGENLMFNL()
	{
	}

	private void GDMKOKFJLEI()
	{
		if (!ResUpdateConfig.Instance.UseAB)
		{
			ECNCHBFLAIN[] iFBMKNAGHKC = IFBMKNAGHKC;
			foreach (ECNCHBFLAIN hLIPHBIPNJE in iFBMKNAGHKC)
			{
				BFKKIKBPGEA.Enqueue(FJFKIKJOCNI(hLIPHBIPNJE));
			}
		}
		else
		{
			for (int j = 0; j < LIDMEHPKDJB.Length; j++)
			{
				BFKKIKBPGEA.Enqueue(NOHMIPMEEPM(LIDMEHPKDJB[j]));
			}
			BFKKIKBPGEA.Enqueue(AKJJMIJAPAF());
		}
		BFKKIKBPGEA.Enqueue(GBLLOOFIFBM());
	}

	private void BDPLELCGEBI()
	{
		UICanvasAdapter.ABNIEDHNPHP();
		UIResizeAdapter[] array = UnityEngine.Object.FindObjectsOfType<UIResizeAdapter>();
		for (int i = 0; i < array.Length; i++)
		{
			array[i].GGKJCGLJEKO();
		}
		UIEventSwitcher[] array2 = UnityEngine.Object.FindObjectsOfType<UIEventSwitcher>();
		for (int i = 0; i < array2.Length; i++)
		{
			array2[i].GGKJCGLJEKO();
		}
		UIElementSwitch[] array3 = UnityEngine.Object.FindObjectsOfType<UIElementSwitch>();
		for (int i = 0; i < array3.Length; i++)
		{
			array3[i].GGKJCGLJEKO();
		}
		SelectRectTransFormPresetGroup[] array4 = UnityEngine.Object.FindObjectsOfType<SelectRectTransFormPresetGroup>();
		for (int i = 0; i < array4.Length; i++)
		{
			array4[i].GGKJCGLJEKO();
		}
	}

	[IteratorStateMachine(typeof(BJMCGOBNNPG))]
	[CompilerGenerated]
	private IEnumerator DPJPDODJFMK(ECNCHBFLAIN HLIPHBIPNJE)
	{
		//yield-return decompiler failed: Could not find currentField
		return new BJMCGOBNNPG(0)
		{
			_003C_003E4__this = this,
			system = HLIPHBIPNJE
		};
	}

	static GameRoot()
	{
		KIADMKKOEEF = null;
		BDKIBMFLCKF = typeof(PlatformLoginManager).GetMethod("Update", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Type.EmptyTypes, null);
		EnableFreeCameraShortcut = false;
		LanguageUtilities.SetIsLatinLanguageFunc(CHFBKIONKEF);
	}

	private void OCMEENOPOFL(ECNCHBFLAIN HLIPHBIPNJE)
	{
		if (!GDOFJHADKJC.Contains(HLIPHBIPNJE))
		{
			HLIPHBIPNJE.CLOLOIGJNFF();
			GDOFJHADKJC.Add(HLIPHBIPNJE);
		}
	}

	public void Awake()
	{
		Type type = Type.GetType("RGSManager.GirlSingleInstance, MICASDK");
		if (type != null)
		{
			GameObject gameObject = new GameObject("GirlSingleInstance_New");
			if (gameObject.GetComponent(type) == null)
			{
				gameObject.AddComponent(type);
			}
		}
		else
		{
			UnityEngine.Debug.LogError("[RGSManager] MICASDK not found, GirlSingleInstance skipped.");
		}
		ONEICGFGGEP();
		OriginRegionServerType = RegionServerType;
		PKPOBCDMGGK();
		POFJKKAFPFO();
		Thread.CurrentThread.CurrentCulture = CultureInfo.InvariantCulture;
		Thread.CurrentThread.CurrentUICulture = CultureInfo.InvariantCulture;
		DFMNKEOOHPF = new LoginNew.CDBABFHOICG();
		NKPCJIMOOLG.LCNLKAGEKPK(DFMNKEOOHPF);
		System.Diagnostics.Debug.Listeners.Add(new LoginNew.JKHBFLLFHFA());
		GameSettingConfig.LoadGameConfig();
		if (KBEBLHEANKM.LHPJEEKKJCE() || KBEBLHEANKM.JMCMDBIOGOP())
		{
			int num = GameSettingConfig.GetInt("LanguageTypeKey", -1);
			if (num != -1)
			{
				Instance.LanguageType = (DMKMMCGGAKC)num;
			}
		}
		OHAHPDBIDBD();
		LPDDPNLCJON = false;
		MCFGENLMFNL();
		EOFJHCGODCD();
		if (LoginServerType != 0 && DebugCenter.Instance.FMHDOCKNKHF(EBCNKEFEGNE.UWAEnable))
		{
			try
			{
				Assembly assembly = Assembly.Load("youhu.unity_uwa_sdk");
				if (assembly != null)
				{
					Type type2 = assembly.GetType("UWAEngine");
					if (type2 != null)
					{
						MethodInfo method = type2.GetMethod("StaticInit", BindingFlags.Static | BindingFlags.Public);
						if (method != null)
						{
							method.Invoke(null, new object[1] { false });
						}
					}
				}
			}
			catch (Exception)
			{
			}
		}
		UnityEngine.Debug.developerConsoleVisible = false;
		if (BetterStreamingAssets.Root == null)
		{
			StartCoroutine(GNPFHAMJDDB());
		}
		FFHMEDHDOCG.CHGPJMEOKMA();
		ClientConfig.SetVersion(ClientVersion);
		foreach (LogType value in Enum.GetValues(typeof(LogType)))
		{
			_ = value;
		}
		string text = (PlayerPrefs.HasKey("StcTableVersion") ? PlayerPrefs.GetString("StcTableVersion") : "未缓存");
		LoggerHelper.Info($"当前RegionServerType:{OriginRegionServerType} " + $"当前PlatformType:{PlatformType} " + $"当前ChannelType:{ChannelType} " + $"当前LoginServerType:{LoginServerType} " + $"当前LanguageType:{LanguageType} " + "当前本地客户端缓存版本：" + ClientVersion + "   当前客户端表格版本：" + text + "当前请求的C_DEV_REQROOT_URL：" + ClientDefine.C_DEV_REQROOT_URL);
		UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
		GameObject gameObject2 = GameObject.Find("UICanvasRoot");
		if (gameObject2 != null)
		{
			UnityEngine.Object.DontDestroyOnLoad(gameObject2);
		}
		if (KBEBLHEANKM.INDIGNBMJMP())
		{
			if (!KBEBLHEANKM.CMHFNFBJDOF() && !ResUtils.LCPOMFCJBPK)
			{
				AntiCheatTypeClass.AntiCheatStart(isCN: true);
			}
		}
		else if (KBEBLHEANKM.LHPJEEKKJCE() && !KBEBLHEANKM.CMHFNFBJDOF())
		{
			AntiCheatTypeClass.AntiCheatStart(isCN: false);
		}
		AdapterPlatform = JNPNBDMGFKB.JEJPLLIPMBJ.PC;
		needCheckUpdate = !KBEBLHEANKM.CMHFNFBJDOF();
		LIFJIEAELAN = new EFEHBNBJBFI();
		NEFPLAAJFNK();
		Application.wantsToQuit += CKMIDIJOBFO;
		Singleton<MBHDLHCPHHN>.Instance.JEEGINFBBOA();
	}

	private void OnApplicationPause(bool KCILNKKMMAA)
	{
		if (KBEBLHEANKM.INDIGNBMJMP())
		{
			AntiCheatTypeClass.AntiCheatPause(isCN: true, KCILNKKMMAA);
		}
		else if (KBEBLHEANKM.LHPJEEKKJCE())
		{
			AntiCheatTypeClass.AntiCheatPause(isCN: false, KCILNKKMMAA);
		}
		Singleton<MessageSystemEx>.Instance.SendMessage(4010u, KCILNKKMMAA);
		Singleton<DMAIBPDOCDD>.Instance.MKIBMFGPFHB(KCILNKKMMAA);
	}

	private static bool CHFBKIONKEF()
	{
		if (Instance.LanguageType != DMKMMCGGAKC.EN_US && Instance.LanguageType != DMKMMCGGAKC.FR_FR && Instance.LanguageType != DMKMMCGGAKC.DE_DE && Instance.LanguageType != DMKMMCGGAKC.ES_ES && Instance.LanguageType != DMKMMCGGAKC.PT_PT && Instance.LanguageType != DMKMMCGGAKC.TH_TH)
		{
			return Instance.LanguageType == DMKMMCGGAKC.VT_VI;
		}
		return true;
	}

	private void DPDJMFMCINF()
	{
		if (KBECBOBBKLI && MonoSingleton<FreeCameraController>.IMEHFOJFKKB == null)
		{
			Camera.main.gameObject.AddComponent<FreeCameraController>();
		}
		if (MonoSingleton<FreeCameraController>.IMEHFOJFKKB != null)
		{
			MonoSingleton<FreeCameraController>.IMEHFOJFKKB.EIDLNOECEOA(KBECBOBBKLI);
		}
		UnityEngine.Debug.Log("[GameRoot] FreeCamera " + (KBECBOBBKLI ? "ON" : "OFF") + "  (Ctrl+U 切换, 设置 GameRoot.EnableFreeCameraShortcut=false 可禁用)");
		KBECBOBBKLI = !KBECBOBBKLI;
	}

	private void JNAKFIMCMCL()
	{
		using (new ProfilerMarker("_FixedUpdateAllSystem").Auto())
		{
			foreach (ECNCHBFLAIN item in GDOFJHADKJC)
			{
				item?.OPHOBEECLBC();
			}
			float deltaTime = Time.deltaTime;
			Singleton<DMAIBPDOCDD>.Instance.PAEMALJELEO(deltaTime);
		}
	}

	public void OnApplicationQuit()
	{
		DDJPLFHNGEN();
	}

	public void ICHKGJAMJHP(bool LHAKAMMMCHM)
	{
		if (Singleton<KOOODOBOGBA>.Instance.BAEBDOKBFOI != null)
		{
			Singleton<KOOODOBOGBA>.Instance.BAEBDOKBFOI.enabled = LHAKAMMMCHM;
		}
	}

	private void LGLJNKEJLLF()
	{
		LoggerHelper.Info("GF2 Sentry StartGF2Sentry Start ...");
		if (JJHIBENCHFB())
		{
			LoggerHelper.EnableSentry = true;
			LoggerHelper.SetEnableSentryManual(isEnable: true, (SentryUnityOptions options) =>
			{
				ScriptableObject.CreateInstance<GF2SentryRuntimeConfiguration>().Configure(options);
			});
			LoggerHelper.InitSentryScopeTag();
			LoggerHelper.Info("GF2 Sentry StartGF2Sentry End ...");
		}
	}

	public bool GAOLCFKIABL()
	{
		return ChannelType == PlatformSetting.ChannelType.Bili;
	}

	public void OFDOEHKHDFF(Coroutine EEPBANFOHEC)
	{
		StopCoroutine(EEPBANFOHEC);
	}

	private async void NEFPLAAJFNK()
	{
		await Task.Run((Action)FIJEMIMGMEB);
	}

	private void CHBAGLHBAIC()
	{
		EONIJNCGFHH(OBPLOJCGCKD, ref OGHJKKHJMGL);
	}

	private void ONEICGFGGEP()
	{
		if (KBEBLHEANKM.JMCMDBIOGOP())
		{
			Cursor.lockState = CursorLockMode.Locked;
			Cursor.visible = false;
			Input.simulateMouseWithTouches = false;
		}
	}

	private void FIJEMIMGMEB()
	{
		FCFGBJGCAKC.DINPBADKNJN();
	}

	private void NEEKOPIIJGD()
	{
		using (new ProfilerMarker("_UpdateAllSystem").Auto())
		{
			foreach (ECNCHBFLAIN item in GDOFJHADKJC)
			{
				item?.HIMGLOBHPPI();
			}
			float deltaTime = Time.deltaTime;
			Singleton<DMAIBPDOCDD>.Instance.Update(deltaTime);
		}
	}

	private void NEGELFDHKMC()
	{
		BFKKIKBPGEA.Enqueue(BDLMJMKNHGG());
	}

	public void LateUpdate()
	{
		FKOHAJEDDBH();
	}

	private void FKOHAJEDDBH()
	{
		using (new ProfilerMarker("_LateUpdateAllSystem").Auto())
		{
			foreach (ECNCHBFLAIN item in GDOFJHADKJC)
			{
				item?.HDEEKGGDAHK();
			}
			float deltaTime = Time.deltaTime;
			Singleton<DMAIBPDOCDD>.Instance.IFEOEGOLKAI(deltaTime);
		}
	}

	private void INFGEIIODKO()
	{
	}

	private void POFJKKAFPFO()
	{
		try
		{
			FieldInfo field = typeof(Text).GetField("m_NeedU200BBreakPoint", BindingFlags.Static | BindingFlags.NonPublic);
			if (!(field == null) && field.IsPrivate)
			{
				field.SetValue(null, KBEBLHEANKM.BAJCCPMCAIN());
			}
		}
		catch (Exception ex)
		{
			Console.WriteLine("设置属性时发生错误: " + ex.Message);
		}
	}

	private void KELBPBFKHHI()
	{
		if (!ResUpdateConfig.Instance.UseAB)
		{
			ECNCHBFLAIN[] iFBMKNAGHKC = IFBMKNAGHKC;
			foreach (ECNCHBFLAIN hLIPHBIPNJE in iFBMKNAGHKC)
			{
				OCMEENOPOFL(hLIPHBIPNJE);
			}
		}
		else
		{
			for (int j = 0; j < LIDMEHPKDJB.Length; j++)
			{
				LIDMEHPKDJB[j].CLOLOIGJNFF();
				GDOFJHADKJC.Add(LIDMEHPKDJB[j]);
			}
			Singleton<MessageSystemEx>.Instance.AddListener(4004u, OILLHKMJBHE);
		}
	}

	[IteratorStateMachine(typeof(BBFDFMCEJOM))]
	[CompilerGenerated]
	private IEnumerator FJEJFDFKABF()
	{
		//yield-return decompiler failed: Could not find currentField
		return new BBFDFMCEJOM(0)
		{
			_003C_003E4__this = this
		};
	}

	public bool LPMGLFGDADJ()
	{
		if (PlatformType == PlatformSetting.PlatformType.WIN)
		{
			return ChannelType == PlatformSetting.ChannelType.Bili;
		}
		return false;
	}

	private void KNBBLJOEMEJ()
	{
		LoggerHelper.Info("GF2 Sentry LogSentrySetting START ...");
		StringBuilder stringBuilder = new StringBuilder();
		foreach (KeyValuePair<string, string> item in LoggerHelper.DefaultSentryTag)
		{
			stringBuilder.AppendLine("Key: " + item.Key + ", Value: " + item.Value);
		}
		stringBuilder.AppendLine($"Key: LoggerHelper.EnableSentry, Value: {LoggerHelper.EnableSentry}");
		stringBuilder.AppendLine($"Key: LoggerHelper.EnableSentryOnlyCrashReport, Value: {LoggerHelper.EnableSentryOnlyCrashReport}");
		stringBuilder.AppendLine($"Key: LoggerHelper.SentryLogLevel, Value: {LoggerHelper.SentryLogLevel}");
		stringBuilder.AppendLine($"Key: LoggerHelper.SentryBreadcrumbLevel, Value: {LoggerHelper.SentryBreadcrumbLevel}");
		stringBuilder.AppendLine($"Key: LoggerHelper.BreadcrumbsMaxCount, Value: {LoggerHelper.BreadcrumbsMaxCount}");
		stringBuilder.AppendLine($"Key: IsServerAllowReportLog, Value: {Singleton<ANOHKGCHPHH>.Instance.FBLIKIPELPP}");
		stringBuilder.AppendLine($"Key: ServerAllowReportSentry Value: {JJHIBENCHFB()}");
		LoggerHelper.Info(stringBuilder.ToString());
		LoggerHelper.Info("GF2 Sentry LogSentrySetting END ...");
	}

	private void IJJCFIBPLJN()
	{
		for (int i = 0; i < IOJNJIPOJCC.Length; i++)
		{
			OCMEENOPOFL(IOJNJIPOJCC[i]);
		}
	}

	[IteratorStateMachine(typeof(PHJMEECDFBJ))]
	[CompilerGenerated]
	private IEnumerator NOHMIPMEEPM(ECNCHBFLAIN HLIPHBIPNJE)
	{
		//yield-return decompiler failed: Could not find currentField
		return new PHJMEECDFBJ(0)
		{
			_003C_003E4__this = this,
			system = HLIPHBIPNJE
		};
	}

	[IteratorStateMachine(typeof(BJDCIHKENBP))]
	[CompilerGenerated]
	private IEnumerator FJFKIKJOCNI(ECNCHBFLAIN HLIPHBIPNJE)
	{
		//yield-return decompiler failed: Could not find currentField
		return new BJDCIHKENBP(0)
		{
			_003C_003E4__this = this,
			system = HLIPHBIPNJE
		};
	}

	public void OnDestroy()
	{
		LIFJIEAELAN.GCOIBHGFMOC();
		OHNHEJEAEMD();
		LoggerHelper.OnApplicationExit();
	}

	private void DDJPLFHNGEN()
	{
		NKPCJIMOOLG.CKHGCCLDHFA("游戏退出！");
		if (LPMGLFGDADJ())
		{
			Singlet<PlatformLoginManager>.Instance.UnInitBiliPcSDK();
		}
		FEBFGMODJPK.FJLLINDMFFE();
		Singleton<FBMILMFLJFI>.Instance.LOADBBADNNB?.FJLLINDMFFE();
		LoggerHelper.Info("AbilityWrapper.Release");
		JFPHANECBIP.GCOIBHGFMOC();
		if (OEPMPKHAHHH())
		{
			DIBBDJIGONN();
		}
		else
		{
			Singlet<PlatformLoginManager>.Instance.QuitClient();
		}
	}

	private void DIBBDJIGONN()
	{
		UnityWebRequest unityWebRequest = UnityWebRequest.Get("https://gf2-zoneinfo.sunborngame.com/flexible_config");
		unityWebRequest.SendWebRequest();
		while (!unityWebRequest.isDone && string.IsNullOrEmpty(unityWebRequest.error))
		{
		}
		if (!string.IsNullOrEmpty(unityWebRequest.error) || unityWebRequest.downloadHandler.data.Length == 0)
		{
			unityWebRequest.Dispose();
			unityWebRequest = null;
			LoggerHelper.Info("登陆器设置数据为空！");
			Singlet<PlatformLoginManager>.Instance.QuitClient();
			ProcessHelper.KillProcess((uint)ProcessHelper.GetCurrentProcessID());
			return;
		}
		string text = unityWebRequest.downloadHandler.text;
		if (!string.IsNullOrEmpty(text))
		{
			try
			{
				string input = JsonMapper.ToObject(JsonMapper.ToObject(text).get_Item("data").get_Item("flexible_config")
					.get_Item("nexon_plug")
					.ToString()
					.Replace("\\", "")).get_Item("nexon_plug_version").ToString();
				string text2 = string.Empty;
				string clientPCLauncherPath = ClientConfigTypeClass.GetInstance().getClientPCLauncherPath();
				if (!string.IsNullOrWhiteSpace(clientPCLauncherPath))
				{
					Regex regex = new Regex("[1-9]{1}(\\.[0-9]{1}){2}");
					using StreamReader streamReader = new StreamReader(clientPCLauncherPath);
					string input2;
					while ((input2 = streamReader.ReadLine()) != null)
					{
						Match match = regex.Match(input2);
						if (match.Success)
						{
							text2 = match.Value;
							break;
						}
					}
				}
				if (!string.IsNullOrEmpty(text2) && Version.Parse(input) > Version.Parse(text2))
				{
					Singlet<PlatformLoginManager>.Instance.AccountAgent.NeedUpdate = true;
				}
				Singlet<PlatformLoginManager>.Instance.QuitClient();
			}
			catch (Exception)
			{
			}
		}
		unityWebRequest.Dispose();
		unityWebRequest = null;
		ProcessHelper.KillProcess((uint)ProcessHelper.GetCurrentProcessID());
	}

	public void OFDOEHKHDFF(IEnumerator EEPBANFOHEC)
	{
		StopCoroutine(EEPBANFOHEC);
	}
}
