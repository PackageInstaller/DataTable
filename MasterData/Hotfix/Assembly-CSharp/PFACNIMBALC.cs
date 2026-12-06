using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Reflection;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.Profiling;

public static class PFACNIMBALC
{
	public struct PAAONJCEOCE
	{
		public string KFNDEJKNOGB;

		public string HCACLDKOOCC;

		public int KKBIGLKFNEE;

		public int IMKGBHBPEJF;

		public int HGBMIMNKEPL;

		public int EEPJKOHEMPH;

		public int IKNGEIGNJMH;

		public int NFCMMJABABD;

		public int PBEFJFPPFKG;

		public string EPGFAECGGPE()
		{
			return $"loader={KFNDEJKNOGB}, error={HCACLDKOOCC}, loadQ={KKBIGLKFNEE}, unloadQ={IMKGBHBPEJF}, loadingTasks={HGBMIMNKEPL}, loadedPaths={EEPJKOHEMPH}, loadedHandles={IKNGEIGNJMH}, maybeLeakPaths={NFCMMJABABD}, maybeLeakHandles={PBEFJFPPFKG}";
		}
	}

	public struct PBIKHGOGHOL
	{
		public long KAPLAAGGCME;

		public long IAEBFALFFJL;

		public long AJPBLIPKIEN;

		public long OOMHGJNCDHO;

		public string EPGFAECGGPE()
		{
			return "memAllocated=" + HJDNNFGCJED(KAPLAAGGCME) + ", memReserved=" + HJDNNFGCJED(IAEBFALFFJL) + ", memUnusedReserved=" + HJDNNFGCJED(AJPBLIPKIEN) + ", monoUsed=" + HJDNNFGCJED(OOMHGJNCDHO);
		}
	}

	public struct MDFPLIPJNIP
	{
		public string KFNDEJKNOGB;

		public string HCACLDKOOCC;

		public bool HGKDKCNPHLM;

		public bool KKMMEKGDFDE;

		public int PIFDMDPKEFK;

		public int BJONHHBCJJF;

		public bool GJLOAAGFOHA;

		public string EPGFAECGGPE()
		{
			return $"loader={KFNDEJKNOGB}, error={HCACLDKOOCC}, direct={HGKDKCNPHLM}, fallbackUpdate={KKMMEKGDFDE}, releasedCount={PIFDMDPKEFK}, updatePasses={BJONHHBCJJF}, queueDrained={GJLOAAGFOHA}";
		}
	}

	[CompilerGenerated]
	private sealed class GCJFPOMGAJN : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public Func<bool> isNo3Executed;

		public int observeFrames;

		public int logInterval;

		public bool forceUnloadUnusedAssets;

		private int _003Cframe_003E5__2;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0007: Stack underflow*/ < /*Error near IL_0007: Stack underflow*/)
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
				if (/*Error near IL_0007: Stack underflow*/ < /*Error near IL_0007: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error: End of method reached without returning.*/;
			}
		}

		[DebuggerHidden]
		public GCJFPOMGAJN(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			PAAONJCEOCE pAAONJCEOCE4;
			PBIKHGOGHOL pBIKHGOGHOL4;
			switch (_003C_003E1__state)
			{
			default:
				return false;
			case 0:
			{
				_003C_003E1__state = -1;
				if (isNo3Executed == null || !isNo3Executed())
				{
					UnityEngine.Debug.LogWarning("[No3Verify] TestCaseNo3 was not executed, skip verify.");
					return false;
				}
				PAAONJCEOCE pAAONJCEOCE2 = NEGCPKOBMDM();
				PBIKHGOGHOL pBIKHGOGHOL2 = APJAOHJHHAB();
				UnityEngine.Debug.Log("[No3Verify][Begin] " + pAAONJCEOCE2.EPGFAECGGPE() + " " + pBIKHGOGHOL2.EPGFAECGGPE());
				_003Cframe_003E5__2 = 1;
				goto IL_0102;
			}
			case 1:
				_003C_003E1__state = -1;
				_003Cframe_003E5__2++;
				goto IL_0102;
			case 2:
				{
					_003C_003E1__state = -1;
					PAAONJCEOCE pAAONJCEOCE = NEGCPKOBMDM();
					PBIKHGOGHOL pBIKHGOGHOL = APJAOHJHHAB();
					UnityEngine.Debug.Log("[No3Verify][PostUnloadUnusedAssets] " + pAAONJCEOCE.EPGFAECGGPE() + " " + pBIKHGOGHOL.EPGFAECGGPE());
					return false;
				}
				IL_0102:
				if (_003Cframe_003E5__2 <= observeFrames)
				{
					if (_003Cframe_003E5__2 == 1 || _003Cframe_003E5__2 == observeFrames || _003Cframe_003E5__2 % logInterval == 0)
					{
						PAAONJCEOCE pAAONJCEOCE3 = NEGCPKOBMDM();
						PBIKHGOGHOL pBIKHGOGHOL3 = APJAOHJHHAB();
						UnityEngine.Debug.Log($"[No3Verify][F{_003Cframe_003E5__2}] {pAAONJCEOCE3.EPGFAECGGPE()} {pBIKHGOGHOL3.EPGFAECGGPE()}");
					}
					_003C_003E2__current = null;
					_003C_003E1__state = 1;
					return true;
				}
				pAAONJCEOCE4 = NEGCPKOBMDM();
				pBIKHGOGHOL4 = APJAOHJHHAB();
				UnityEngine.Debug.Log("[No3Verify][End] " + pAAONJCEOCE4.EPGFAECGGPE() + " " + pBIKHGOGHOL4.EPGFAECGGPE());
				if (!forceUnloadUnusedAssets)
				{
					return false;
				}
				_003C_003E2__current = AKHIGPLDDGH();
				_003C_003E1__state = 2;
				return true;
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
	private sealed class MILJIDLDIEA : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		private AsyncOperation _003CunloadRequest_003E5__2;

		unsafe object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				//IL_0004: Invalid comparison between Unknown and I4
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_0006: Stack underflow*/ >= (int)checked((uint)(*unchecked((int*)(nint)/*Error near IL_0003: Stack underflow*/))))
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		unsafe object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				//IL_0004: Invalid comparison between Unknown and I4
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_0006: Stack underflow*/ >= (int)checked((uint)(*unchecked((int*)(nint)/*Error near IL_0003: Stack underflow*/))))
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		[DebuggerHidden]
		public MILJIDLDIEA(int _003C_003E1__state)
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
				_003CunloadRequest_003E5__2 = Resources.UnloadUnusedAssets();
				goto IL_0046;
			case 1:
				_003C_003E1__state = -1;
				goto IL_0046;
			case 2:
				{
					_003C_003E1__state = -1;
					return false;
				}
				IL_0046:
				if (!_003CunloadRequest_003E5__2.isDone)
				{
					_003C_003E2__current = null;
					_003C_003E1__state = 1;
					return true;
				}
				GC.Collect();
				GC.WaitForPendingFinalizers();
				GC.Collect();
				_003C_003E2__current = null;
				_003C_003E1__state = 2;
				return true;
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

	private static object NOLJJNCCIMK(object IEELGIJIDAL, string CPHCEFHNNBM)
	{
		if (IEELGIJIDAL == null || string.IsNullOrEmpty(CPHCEFHNNBM))
		{
			return null;
		}
		BindingFlags bindingAttr = BindingFlags.Instance | BindingFlags.NonPublic;
		FieldInfo field = IEELGIJIDAL.GetType().GetField(CPHCEFHNNBM, bindingAttr);
		if (field == null)
		{
			return null;
		}
		return field.GetValue(IEELGIJIDAL);
	}

	public static void KIBOJCGCHGK(bool GFNKLLBLKLK = false, string LBAGFFMFJLC = null, bool HJKIELKLMEJ = true, int PMDNNPAGKPG = 16, bool EPCGJKKJMAP = true)
	{
		long cBGJPGEAHKH = 0L;
		PAAONJCEOCE pAAONJCEOCE = default;
		if (GFNKLLBLKLK)
		{
			cBGJPGEAHKH = Profiler.GetTotalAllocatedMemoryLong();
			pAAONJCEOCE = NEGCPKOBMDM();
		}
		MDFPLIPJNIP mDFPLIPJNIP = default;
		if (HJKIELKLMEJ)
		{
			mDFPLIPJNIP = IGPHOPJJJGC(GFNKLLBLKLK: false, LBAGFFMFJLC, 0, CHEEBPGFGIC: true, PMDNNPAGKPG);
		}
		if (EPCGJKKJMAP)
		{
			Resources.UnloadUnusedAssets();
			GC.Collect();
			GC.WaitForPendingFinalizers();
			GC.Collect();
		}
		if (GFNKLLBLKLK)
		{
			long totalAllocatedMemoryLong = Profiler.GetTotalAllocatedMemoryLong();
			PAAONJCEOCE pAAONJCEOCE2 = NEGCPKOBMDM();
			UnityEngine.Debug.Log(string.Format("[ImmediateReleaseMemory] context={0}, runMemoryCollect={1}, flushResult=({2}), before={3}, after={4}, beforeState=({5}), afterState=({6})", LBAGFFMFJLC ?? "n/a", EPCGJKKJMAP, mDFPLIPJNIP.EPGFAECGGPE(), HJDNNFGCJED(cBGJPGEAHKH), HJDNNFGCJED(totalAllocatedMemoryLong), pAAONJCEOCE.EPGFAECGGPE(), pAAONJCEOCE2.EPGFAECGGPE()));
		}
	}

	[IteratorStateMachine(typeof(MILJIDLDIEA))]
	public static IEnumerator AKHIGPLDDGH()
	{
		//yield-return decompiler failed: Could not find currentField
		return new MILJIDLDIEA(0);
	}

	private static int HNPPFICCNKF(object KDMJPBHLCHM)
	{
		if (!(KDMJPBHLCHM is IEnumerable enumerable))
		{
			return 0;
		}
		int num = 0;
		foreach (object item in enumerable)
		{
			if (item != null)
			{
				object iMBDBDFDNLH = item.GetType().GetProperty("Value", BindingFlags.Instance | BindingFlags.Public)?.GetValue(item, null);
				num += NJHHJBLJDAJ(iMBDBDFDNLH);
			}
		}
		return num;
	}

	public static MDFPLIPJNIP IGPHOPJJJGC(bool GFNKLLBLKLK = false, string LBAGFFMFJLC = null, int MAJILEBAICM = 0, bool CHEEBPGFGIC = true, int PMDNNPAGKPG = 16)
	{
		MDFPLIPJNIP result = new MDFPLIPJNIP
		{
			KFNDEJKNOGB = "<null>",
			HCACLDKOOCC = "none",
			HGKDKCNPHLM = false,
			KKMMEKGDFDE = false,
			PIFDMDPKEFK = 0,
			BJONHHBCJJF = 0,
			GJLOAAGFOHA = true
		};
		try
		{
			AHLDGDCHIPA aHLDGDCHIPA = Singleton<AHLDGDCHIPA>.Instance;
			if (aHLDGDCHIPA == null)
			{
				result.HCACLDKOOCC = "ResourceManager.Instance == null";
				return result;
			}
			object obj = NOLJJNCCIMK(aHLDGDCHIPA, "m_ResourceLoader");
			if (obj == null)
			{
				result.HCACLDKOOCC = "m_ResourceLoader == null";
				return result;
			}
			result.KFNDEJKNOGB = obj.GetType().FullName;
			if (DBKCEOJGOKF(obj, MAJILEBAICM, out var DBHJJAIPMAI, out var ENIEIPAHPCC))
			{
				result.HGKDKCNPHLM = true;
				result.PIFDMDPKEFK = DBHJJAIPMAI;
				result.GJLOAAGFOHA = ENIEIPAHPCC;
			}
			else if (CHEEBPGFGIC)
			{
				result.KKMMEKGDFDE = true;
				result.BJONHHBCJJF = IEMAEFBGFNE(PMDNNPAGKPG, out var ENIEIPAHPCC2);
				result.GJLOAAGFOHA = ENIEIPAHPCC2;
			}
			else
			{
				result.HCACLDKOOCC = "direct unload queue flush unavailable and fallback disabled";
				result.GJLOAAGFOHA = false;
			}
		}
		catch (Exception ex)
		{
			result.HCACLDKOOCC = "Flush exception: " + ex.Message;
			result.GJLOAAGFOHA = false;
		}
		if (GFNKLLBLKLK)
		{
			UnityEngine.Debug.Log("[FlushLoaderReleaseQueueOnly] context=" + (LBAGFFMFJLC ?? "n/a") + ", " + result.EPGFAECGGPE());
		}
		return result;
	}

	private static string HJDNNFGCJED(long CBGJPGEAHKH)
	{
		return $"{(float)CBGJPGEAHKH / 1048576f:F1}MB";
	}

	private static int LBIBGPLBAJI(object IEELGIJIDAL, string CPHCEFHNNBM)
	{
		return NJHHJBLJDAJ(NOLJJNCCIMK(IEELGIJIDAL, CPHCEFHNNBM));
	}

	private static bool DBKCEOJGOKF(object PKIDNMFEDKI, int MAJILEBAICM, out int DBHJJAIPMAI, out bool ENIEIPAHPCC)
	{
		DBHJJAIPMAI = 0;
		ENIEIPAHPCC = true;
		if (PKIDNMFEDKI == null)
		{
			return false;
		}
		BindingFlags bindingAttr = BindingFlags.Instance | BindingFlags.NonPublic;
		Type type = PKIDNMFEDKI.GetType();
		FieldInfo field = type.GetField("m_UnloadAssetQueue", bindingAttr);
		MethodInfo method = type.GetMethod("UnloadAsset_Internal", bindingAttr, null, new Type[3]
		{
			typeof(string),
			typeof(Type),
			typeof(string)
		}, null);
		if (field == null || method == null)
		{
			return false;
		}
		object value = field.GetValue(PKIDNMFEDKI);
		if (value == null)
		{
			return true;
		}
		Type type2 = value.GetType();
		PropertyInfo property = type2.GetProperty("Count", BindingFlags.Instance | BindingFlags.Public);
		MethodInfo method2 = type2.GetMethod("Dequeue", BindingFlags.Instance | BindingFlags.Public, null, Type.EmptyTypes, null);
		if (property == null || method2 == null)
		{
			return false;
		}
		int num = ((MAJILEBAICM <= 0) ? int.MaxValue : MAJILEBAICM);
		while ((int)property.GetValue(value, null) > 0 && DBHJJAIPMAI < num)
		{
			object obj = method2.Invoke(value, null);
			if (obj == null)
			{
				break;
			}
			string text = GJAOJDIFGEC(obj, "Item1") as string;
			Type type3 = GJAOJDIFGEC(obj, "Item2") as Type;
			string text2 = GJAOJDIFGEC(obj, "Item3") as string;
			if (!string.IsNullOrEmpty(text) && !(type3 == null))
			{
				if (string.IsNullOrEmpty(text2))
				{
					text2 = "toolkit-flush";
				}
				method.Invoke(PKIDNMFEDKI, new object[3] { text, type3, text2 });
				DBHJJAIPMAI++;
			}
		}
		ENIEIPAHPCC = (int)property.GetValue(value, null) == 0;
		return true;
	}

	private static PAAONJCEOCE NEGCPKOBMDM()
	{
		PAAONJCEOCE result = new PAAONJCEOCE
		{
			KFNDEJKNOGB = "<null>",
			HCACLDKOOCC = "none",
			KKBIGLKFNEE = -1,
			IMKGBHBPEJF = -1,
			HGBMIMNKEPL = -1,
			EEPJKOHEMPH = -1,
			IKNGEIGNJMH = -1,
			NFCMMJABABD = -1,
			PBEFJFPPFKG = -1
		};
		try
		{
			AHLDGDCHIPA aHLDGDCHIPA = Singleton<AHLDGDCHIPA>.Instance;
			if (aHLDGDCHIPA == null)
			{
				result.HCACLDKOOCC = "ResourceManager.Instance == null";
				return result;
			}
			BindingFlags bindingAttr = BindingFlags.Instance | BindingFlags.NonPublic;
			FieldInfo field = aHLDGDCHIPA.GetType().GetField("m_ResourceLoader", bindingAttr);
			if (field == null)
			{
				result.HCACLDKOOCC = "m_ResourceLoader field missing";
				return result;
			}
			object value = field.GetValue(aHLDGDCHIPA);
			if (value == null)
			{
				result.HCACLDKOOCC = "m_ResourceLoader == null";
				return result;
			}
			Type type = value.GetType();
			result.KFNDEJKNOGB = type.FullName;
			if (type.Name.Contains("AddressableResourceLoader"))
			{
				object obj = NOLJJNCCIMK(value, "m_LoadedAssets");
				object obj2 = NOLJJNCCIMK(value, "m_MaybeLeakLoadedAssets");
				result.KKBIGLKFNEE = LBIBGPLBAJI(value, "m_LoadAssetQueue");
				result.IMKGBHBPEJF = LBIBGPLBAJI(value, "m_UnloadAssetQueue");
				result.HGBMIMNKEPL = LBIBGPLBAJI(value, "m_LoadingAssetLoadTasks");
				result.EEPJKOHEMPH = NJHHJBLJDAJ(obj);
				result.IKNGEIGNJMH = HNPPFICCNKF(obj);
				result.NFCMMJABABD = NJHHJBLJDAJ(obj2);
				result.PBEFJFPPFKG = HNPPFICCNKF(obj2);
				return result;
			}
			if (type.Name.Contains("EditorResourceLoader"))
			{
				result.KKBIGLKFNEE = LBIBGPLBAJI(value, "m_SceneLoadTasks");
				result.IMKGBHBPEJF = LBIBGPLBAJI(value, "m_NeedDelAssetObjects");
				result.HGBMIMNKEPL = LBIBGPLBAJI(value, "m_LoadingTasks");
				result.EEPJKOHEMPH = LBIBGPLBAJI(value, "m_AssetObjects");
				result.IKNGEIGNJMH = result.EEPJKOHEMPH;
				result.NFCMMJABABD = 0;
				result.PBEFJFPPFKG = 0;
				return result;
			}
			result.HCACLDKOOCC = "unsupported loader type:" + type.Name;
			return result;
		}
		catch (Exception ex)
		{
			result.HCACLDKOOCC = "snapshot exception: " + ex.Message;
			return result;
		}
	}

	private static PBIKHGOGHOL APJAOHJHHAB()
	{
		return new PBIKHGOGHOL
		{
			KAPLAAGGCME = Profiler.GetTotalAllocatedMemoryLong(),
			IAEBFALFFJL = Profiler.GetTotalReservedMemoryLong(),
			AJPBLIPKIEN = Profiler.GetTotalUnusedReservedMemoryLong(),
			OOMHGJNCDHO = Profiler.GetMonoUsedSizeLong()
		};
	}

	private static int NJHHJBLJDAJ(object IMBDBDFDNLH)
	{
		if (IMBDBDFDNLH == null)
		{
			return 0;
		}
		if (IMBDBDFDNLH is ICollection collection)
		{
			return collection.Count;
		}
		PropertyInfo property = IMBDBDFDNLH.GetType().GetProperty("Count", BindingFlags.Instance | BindingFlags.Public);
		if (property != null && property.PropertyType == typeof(int))
		{
			return (int)property.GetValue(IMBDBDFDNLH, null);
		}
		return 0;
	}

	private static bool AJHKNFGMKAA(object PKIDNMFEDKI)
	{
		if (PKIDNMFEDKI == null)
		{
			return false;
		}
		int num = LBIBGPLBAJI(PKIDNMFEDKI, "m_LoadAssetQueue");
		int num2 = LBIBGPLBAJI(PKIDNMFEDKI, "m_UnloadAssetQueue");
		int num3 = LBIBGPLBAJI(PKIDNMFEDKI, "m_LoadingAssetLoadTasks");
		int num4 = LBIBGPLBAJI(PKIDNMFEDKI, "m_LoadingSceneLoadTasks");
		if (num > 0 || num2 > 0 || num3 > 0 || num4 > 0)
		{
			return true;
		}
		int num5 = LBIBGPLBAJI(PKIDNMFEDKI, "m_LoadingTasks");
		int num6 = LBIBGPLBAJI(PKIDNMFEDKI, "m_SceneLoadTasks");
		if (num5 > 0 || num6 > 0)
		{
			return true;
		}
		return false;
	}

	private static void CKJKIBIHNGP(object PKIDNMFEDKI)
	{
		PKIDNMFEDKI?.GetType().GetMethod("Update", BindingFlags.Instance | BindingFlags.Public)?.Invoke(PKIDNMFEDKI, null);
	}

	private static object GJAOJDIFGEC(object FFDMBCLJGFO, string LOFOELMBDBM)
	{
		if (FFDMBCLJGFO == null || string.IsNullOrEmpty(LOFOELMBDBM))
		{
			return null;
		}
		Type type = FFDMBCLJGFO.GetType();
		FieldInfo field = type.GetField(LOFOELMBDBM, BindingFlags.Instance | BindingFlags.Public);
		if (field != null)
		{
			return field.GetValue(FFDMBCLJGFO);
		}
		return type.GetProperty(LOFOELMBDBM, BindingFlags.Instance | BindingFlags.Public)?.GetValue(FFDMBCLJGFO, null);
	}

	private static int IEMAEFBGFNE(int GPHCJNMGMPP, out bool ENIEIPAHPCC)
	{
		ENIEIPAHPCC = true;
		if (GPHCJNMGMPP <= 0)
		{
			return 0;
		}
		AHLDGDCHIPA aHLDGDCHIPA = Singleton<AHLDGDCHIPA>.Instance;
		if (aHLDGDCHIPA == null)
		{
			return 0;
		}
		object obj = NOLJJNCCIMK(aHLDGDCHIPA, "m_ResourceLoader");
		if (obj == null)
		{
			return 0;
		}
		int num = 0;
		for (int i = 0; i < GPHCJNMGMPP; i++)
		{
			CKJKIBIHNGP(obj);
			num++;
			if (!AJHKNFGMKAA(obj))
			{
				return num;
			}
		}
		ENIEIPAHPCC = !AJHKNFGMKAA(obj);
		return num;
	}

	[IteratorStateMachine(typeof(GCJFPOMGAJN))]
	public static IEnumerator GLGFAOAFKMI(Func<bool> CNEJNHNABMB, int NHHNLJIFMIH = 300, int KJOGIMAMENM = 60, bool CIHEHGMOBOF = true)
	{
		//yield-return decompiler failed: Could not find currentField
		return new GCJFPOMGAJN(0)
		{
			isNo3Executed = CNEJNHNABMB,
			observeFrames = NHHNLJIFMIH,
			logInterval = KJOGIMAMENM,
			forceUnloadUnusedAssets = CIHEHGMOBOF
		};
	}
}
