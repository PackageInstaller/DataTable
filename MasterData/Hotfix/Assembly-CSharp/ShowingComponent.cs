using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;

public class ShowingComponent : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class NPPJOMCKLBN
	{
		public Action action;

		public NPPJOMCKLBN()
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

		internal void EJHOGFLIHIL(object o)
		{
			action?.Invoke();
		}
	}

	[CompilerGenerated]
	private sealed class JJHFGPFJNNL
	{
		public Action action;

		internal void HKMBPCDLGGN(object o)
		{
			action?.Invoke();
		}

		public JJHFGPFJNNL()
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

	public float m_ShowTime = 0.3f;

	public float m_HideTime = 0.2f;

	public AJKNCHEJGEA DGGKIIMBBGH(Action EKKHGACDHMG)
	{
		NPPJOMCKLBN CS_0024_003C_003E8__locals2 = new NPPJOMCKLBN();
		CS_0024_003C_003E8__locals2.action = EKKHGACDHMG;
		return Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(m_ShowTime, (object o) =>
		{
			CS_0024_003C_003E8__locals2.action?.Invoke();
		});
	}

	public AJKNCHEJGEA IOPLCODEBCC(Action EKKHGACDHMG)
	{
		JJHFGPFJNNL CS_0024_003C_003E8__locals2 = new JJHFGPFJNNL();
		CS_0024_003C_003E8__locals2.action = EKKHGACDHMG;
		return Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(m_ShowTime + m_HideTime, (object o) =>
		{
			CS_0024_003C_003E8__locals2.action?.Invoke();
		});
	}
}
