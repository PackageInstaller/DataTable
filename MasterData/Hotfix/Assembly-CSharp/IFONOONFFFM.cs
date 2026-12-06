using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using CommonFrameWork;
using CriWare;
using UnityEngine;
using UnityEngine.Profiling;

public class IFONOONFFFM
{
	[CompilerGenerated]
	private sealed class FHBPPADKNJF : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		private int _003Cm_gen_003E5__2;

		private int _003Crepeat_003E5__3;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xE9*/;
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
				/*Error near IL_0002: Unknown opcode: 0xE9*/;
			}
		}

		[DebuggerHidden]
		public FHBPPADKNJF(int _003C_003E1__state)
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
				_003Cm_gen_003E5__2 = 0;
				_003Crepeat_003E5__3 = 7;
				break;
			case 1:
				_003C_003E1__state = -1;
				_003Crepeat_003E5__3--;
				GC.Collect(_003Cm_gen_003E5__2, GCCollectionMode.Default);
				break;
			}
			if (_003Crepeat_003E5__3 > 0)
			{
				_003C_003E2__current = DNCBGOOJFLF;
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
	private sealed class DEMOOBBLOGF : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		private int _003Crepeat_003E5__2;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xED*/;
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
				/*Error near IL_0002: Unknown opcode: 0xED*/;
			}
		}

		[DebuggerHidden]
		public DEMOOBBLOGF(int _003C_003E1__state)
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
				_003Crepeat_003E5__2 = 999;
				break;
			case 1:
				_003C_003E1__state = -1;
				_003Crepeat_003E5__2--;
				DGBADBINHDE();
				break;
			}
			if (_003Crepeat_003E5__2 > 0)
			{
				_003C_003E2__current = JOJGCHEFFDL;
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct IAFEPKMLNNB
	{
		public StringBuilder gStrBuilderSub;
	}

	private static AndroidJavaClass ELIFALKCLDC;

	private static LowAnimCtrData PANOHIPMMEK;

	public static bool NINHLFCPPEE = true;

	private static float PBJMLIIBEDM;

	public static bool CIACNDBKDHJ
	{
		get
		{
			if (Application.isMobilePlatform && Application.platform == RuntimePlatform.Android)
			{
				return false;
			}
			return true;
		}
	}

	public static bool HCFFOKPHEBK
	{
		get
		{
			if (Application.isMobilePlatform)
			{
				return Application.platform == RuntimePlatform.IPhonePlayer;
			}
			return false;
		}
	}

	private static WaitForEndOfFrame DNCBGOOJFLF => new WaitForEndOfFrame();

	private static WaitForSecondsRealtime JOJGCHEFFDL => new WaitForSecondsRealtime(10f);

	public static void PHFIHIMLPGG(MonoBehaviour FGLDALPGJIJ)
	{
	}

	[IteratorStateMachine(typeof(FHBPPADKNJF))]
	public static IEnumerator EEPFACBIAGP()
	{
		//yield-return decompiler failed: Could not find currentField
		return new FHBPPADKNJF(0);
	}

	public static bool EHFJNHLJKBN()
	{
		if (Application.isEditor)
		{
			return PlayerPrefs.HasKey("SimLowRam");
		}
		bool num = HCFFOKPHEBK && SystemInfo.systemMemorySize < 3584;
		bool flag = Application.isMobilePlatform && Application.platform == RuntimePlatform.Android && SystemInfo.systemMemorySize < 4096;
		return num | flag;
	}

	public static int DGIBGFDDICD(int IMBDBDFDNLH)
	{
		if (EHFJNHLJKBN())
		{
			return 1280;
		}
		return IMBDBDFDNLH;
	}

	[CompilerGenerated]
	internal static string KMDOLMGEMPD(float ADHGGGNNEEI, ref IAFEPKMLNNB P_1)
	{
		P_1.gStrBuilderSub.Length = 0;
		if (ADHGGGNNEEI > 524288f)
		{
			return P_1.gStrBuilderSub.AppendFormat("{0:F2}", ADHGGGNNEEI / 1048576f).Append(" MB").ToString();
		}
		if (ADHGGGNNEEI > 512f)
		{
			return P_1.gStrBuilderSub.AppendFormat("{0:F2}", ADHGGGNNEEI / 1024f).Append(" KB").ToString();
		}
		return P_1.gStrBuilderSub.AppendFormat("{0:F0}", ADHGGGNNEEI).Append(" Byte").ToString();
	}

	public static bool EENECLOJDOM(string LOFOELMBDBM, bool JAHDDDEHPHF = false)
	{
		if (PANOHIPMMEK == null)
		{
			PANOHIPMMEK = Singleton<AHLDGDCHIPA>.Instance.MOHJAFJIHFL<LowAnimCtrData>("Assets/CpuGrade/LowAnimCtrData.asset");
		}
		if ((bool)PANOHIPMMEK)
		{
			if (PANOHIPMMEK.PlayerNames != null && PANOHIPMMEK.PlayerNames.Length != 0)
			{
				string[] playerNames = PANOHIPMMEK.PlayerNames;
				for (int i = 0; i < playerNames.Length; i++)
				{
					if (playerNames[i].Equals(LOFOELMBDBM))
					{
						return true;
					}
				}
			}
			if (JAHDDDEHPHF && PANOHIPMMEK.EnemyNames != null && PANOHIPMMEK.EnemyNames.Length != 0)
			{
				string[] playerNames = PANOHIPMMEK.EnemyNames;
				for (int i = 0; i < playerNames.Length; i++)
				{
					if (playerNames[i].Equals(LOFOELMBDBM))
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	public static bool HHCNFDKCMID()
	{
		if (Application.isEditor)
		{
			return PlayerPrefs.HasKey("SimMidRam");
		}
		if (HCFFOKPHEBK && SystemInfo.systemMemorySize < 4096)
		{
			return SystemInfo.systemMemorySize >= 3584;
		}
		return false;
	}

	public static bool EBAFECDHDMI()
	{
		return Profiler.GetMonoHeapSizeLong() > 188880000;
	}

	[IteratorStateMachine(typeof(DEMOOBBLOGF))]
	private static IEnumerator AFPFMFNNFHM()
	{
		//yield-return decompiler failed: Could not find currentField
		return new DEMOOBBLOGF(0);
	}

	public static int IIPOMKLPMPH()
	{
		if (ELIFALKCLDC == null)
		{
			ELIFALKCLDC = new AndroidJavaClass("android.os.Build$VERSION");
		}
		if (ELIFALKCLDC != null)
		{
			return ELIFALKCLDC.GetStatic<int>("SDK_INT");
		}
		return -1;
	}

	public static void HJGFLJOEODN(MonoBehaviour FGLDALPGJIJ)
	{
	}

	public static bool CEDDLMPJLJD()
	{
		OPAIOHOAACK oIFHJLCBDCL = Singleton<FBMILMFLJFI>.Instance.OIFHJLCBDCL;
		if (oIFHJLCBDCL != OPAIOHOAACK.Battle)
		{
			return oIFHJLCBDCL == OPAIOHOAACK.DarkSpace;
		}
		return true;
	}

	private static void DGBADBINHDE()
	{
		IAFEPKMLNNB iAFEPKMLNNB = default;
		iAFEPKMLNNB.gStrBuilderSub = new StringBuilder();
		uint atomMemoryUsage = CriWare.Common.GetAtomMemoryUsage();
		UnityEngine.Debug.Log("CriWare Atom Mem Total " + KMDOLMGEMPD(atomMemoryUsage, ref iAFEPKMLNNB));
		uint manaMemoryUsage = CriWare.Common.GetManaMemoryUsage();
		UnityEngine.Debug.Log("CriWare Mana Mem Total " + KMDOLMGEMPD(manaMemoryUsage, ref iAFEPKMLNNB));
	}

	public static bool GBAGPDADFNN()
	{
		return Singleton<FBMILMFLJFI>.Instance.OIFHJLCBDCL == OPAIOHOAACK.Battle;
	}

	public static bool DHJHGPKPPKI()
	{
		if (!EHFJNHLJKBN())
		{
			return HHCNFDKCMID();
		}
		return true;
	}

	public IFONOONFFFM()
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

	public static bool HMANJPOECNA()
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}
}
