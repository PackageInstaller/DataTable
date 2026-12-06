using System;
using UnityEngine;

namespace CommonFrameWork;

public abstract class MonoSn<T> : MonoBehaviour where T : MonoSn<T>
{
	private static T BJNGHCLFJAL;

	public static T IMEHFOJFKKB
	{
		get
		{
			if (BJNGHCLFJAL == null)
			{
				BJNGHCLFJAL = UnityEngine.Object.FindObjectOfType(typeof(T)) as T;
				if (BJNGHCLFJAL == null)
				{
					BJNGHCLFJAL = new GameObject("Chinar Single of " + typeof(T).ToString(), typeof(T)).GetComponent<T>();
				}
			}
			return BJNGHCLFJAL;
		}
	}

	public unsafe void MHEEICBDOEE()
	{
		_ = *(IntPtr*)(nint)/*Error near IL_0001: Stack underflow*/;
		/*Error near IL_0001: Invalid metadata token*/;
	}

	private void Awake()
	{
		if (BJNGHCLFJAL == null)
		{
			BJNGHCLFJAL = this as T;
		}
	}

	protected MonoSn()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (short)/*Error near IL_0003: Stack underflow*/;
		if (/*Error near IL_0005: Stack underflow*/ < /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	private unsafe void OnApplicationQuit()
	{
		_ = *(IntPtr*)(nint)/*Error near IL_0001: Stack underflow*/;
		/*Error near IL_0001: Invalid metadata token*/;
	}
}
