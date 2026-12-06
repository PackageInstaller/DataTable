using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using AOT;
using UnityEngine;

namespace Live2D.Cubism.Core;

internal static class CubismLogging
{
	private unsafe delegate void LIAJFGMBLJM(char* DKMPBDOFJNA);

	[CompilerGenerated]
	private static LIAJFGMBLJM DIAPKACINON__BackingField;

	private static LIAJFGMBLJM ENPNBINGMPG
	{
		[CompilerGenerated]
		get
		{
			return DIAPKACINON__BackingField;
		}
		[CompilerGenerated]
		set
		{
			DIAPKACINON__BackingField = value;
		}
	}

	[DllImport("Live2DCubismCore", EntryPoint = "csmSetLogFunction")]
	private static extern void BLIHFEOIPBL(IntPtr PHEJDAOCKDJ);

	[MonoPInvokeCallback(typeof(LIAJFGMBLJM))]
	private unsafe static void GEKLPFDHOBA(char* DKMPBDOFJNA)
	{
		string text = Marshal.PtrToStringAnsi(new IntPtr(DKMPBDOFJNA));
		Debug.LogFormat("[Cubism] Core: {0}.", text);
	}

	[RuntimeInitializeOnLoadMethod]
	private unsafe static void Initialize()
	{
		ENPNBINGMPG = GEKLPFDHOBA;
		BLIHFEOIPBL(Marshal.GetFunctionPointerForDelegate(ENPNBINGMPG));
	}
}
