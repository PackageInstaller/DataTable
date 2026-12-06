using System;
using UnityEngine;

namespace DarkSpace.AVG;

public static class DzInputUtil
{
	private static bool DNKBNPIIJHJ = true;

	private static readonly float DPEFNNAPOMN = 0.1f;

	public static bool HPJINMPKBEM
	{
		get
		{
			return DNKBNPIIJHJ;
		}
		set
		{
			DNKBNPIIJHJ = value;
		}
	}

	public static bool JMGKEANFGOL()
	{
		if (!HPJINMPKBEM)
		{
			return false;
		}
		if (Input.GetAxis("Mouse ScrollWheel") >= DPEFNNAPOMN)
		{
			return true;
		}
		return false;
	}

	[Obsolete("Use IsMouseRightButtonDown instead")]
	public static bool DDJNCIFNMGP()
	{
		if (!HPJINMPKBEM)
		{
			return false;
		}
		return BGJGBEOBAIM();
	}

	internal static bool CEAMGAHHOOG()
	{
		return Input.GetKeyDown(KeyCode.Escape);
	}

	public static bool HPGDEBKGOBG()
	{
		if (!HPJINMPKBEM)
		{
			return false;
		}
		if (Input.GetAxis("Mouse ScrollWheel") <= 0f - DPEFNNAPOMN)
		{
			return true;
		}
		return false;
	}

	public static bool FKOIJCEJIOB()
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public static bool CADAOAJDDML()
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public static bool DAICEKDKCPD()
	{
		return Application.platform == RuntimePlatform.WebGLPlayer;
	}

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
	private static void OnRuntimeInitialize()
	{
		HPJINMPKBEM = false;
	}

	public static bool FCEAPNMNLPG()
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	internal static bool NGNLNBANIBH(KeyCode ENOPGNALLNL)
	{
		if (!HPJINMPKBEM)
		{
			return false;
		}
		return Input.GetKeyDown(ENOPGNALLNL);
	}

	public static bool KDHNADBOLKC()
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public static bool BGJGBEOBAIM()
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}
}
