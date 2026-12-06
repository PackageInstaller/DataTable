using System;
using UnityEngine;

public static class LKAIIFMLDBO
{
	private static bool DNKBNPIIJHJ = false;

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

	public static bool CBIOLIGLFEN()
	{
		if (!Application.isEditor)
		{
			return BEFDONBNFHA();
		}
		return true;
	}

	public static bool CADAOAJDDML()
	{
		if (CBIOLIGLFEN() || DAICEKDKCPD())
		{
			return Input.GetKeyDown(KeyCode.Space);
		}
		return false;
	}

	public static bool FKOIJCEJIOB()
	{
		if (CBIOLIGLFEN() || DAICEKDKCPD())
		{
			return Input.GetKeyDown(KeyCode.Return);
		}
		return false;
	}

	internal static bool CEAMGAHHOOG()
	{
		return Input.GetKeyDown(KeyCode.Escape);
	}

	public static bool KDHNADBOLKC()
	{
		if (CBIOLIGLFEN() || DAICEKDKCPD())
		{
			return Input.GetKeyDown(KeyCode.Escape);
		}
		return false;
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

	internal static bool NGNLNBANIBH(KeyCode ENOPGNALLNL)
	{
		if (!HPJINMPKBEM)
		{
			return false;
		}
		return Input.GetKeyDown(ENOPGNALLNL);
	}

	public static bool BGJGBEOBAIM()
	{
		if (!HPJINMPKBEM)
		{
			return false;
		}
		if (CBIOLIGLFEN() || DAICEKDKCPD())
		{
			return GFInput.GetMouseButtonDown(1);
		}
		return false;
	}

	public static bool FCEAPNMNLPG()
	{
		if (!HPJINMPKBEM)
		{
			return false;
		}
		if (CBIOLIGLFEN() || DAICEKDKCPD())
		{
			if (!Input.GetKey(KeyCode.LeftControl))
			{
				return Input.GetKey(KeyCode.RightControl);
			}
			return true;
		}
		return false;
	}

	public static bool DAICEKDKCPD()
	{
		return Application.platform == RuntimePlatform.WebGLPlayer;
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

	public static bool BEFDONBNFHA()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		_ = /*Error near IL_0002: Stack underflow*/| 3;
		_ = 808596019;
		/*Error near IL_0008: Metadata token must be either a methoddef, memberref or methodspec*/;
	}
}
