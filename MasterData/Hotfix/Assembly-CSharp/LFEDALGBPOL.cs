using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public static class LFEDALGBPOL
{
	[CompilerGenerated]
	private sealed class GFKAABAMAON
	{
		public UnityAction unityAction;

		public GFKAABAMAON()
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

		internal void ABNJEBPOCAG(GameObject go)
		{
			unityAction?.Invoke();
		}
	}

	public static void ABKMCKCGHPF(this Button IGFOELMFLOP, UnityAction NGEIIKICMFN)
	{
		GFKAABAMAON CS_0024_003C_003E8__locals2 = new GFKAABAMAON();
		CS_0024_003C_003E8__locals2.unityAction = NGEIIKICMFN;
		IGFOELMFLOP.LIBEDOBEFKF();
		MHCKECCEIAH.DCCGIKDBLPO(IGFOELMFLOP).onClick = (GameObject go) =>
		{
			CS_0024_003C_003E8__locals2.unityAction?.Invoke();
		};
	}

	private static void LIBEDOBEFKF(this Button IGFOELMFLOP)
	{
		MHCKECCEIAH.DCCGIKDBLPO(IGFOELMFLOP).MODICEEOPPK();
		ButtonSoundController[] components = IGFOELMFLOP.gameObject.GetComponents<ButtonSoundController>();
		if (components == null || components.Length == 0)
		{
			return;
		}
		ButtonSoundController[] array = components;
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i].IsGFButton && IGFOELMFLOP is GFButton gFButton)
			{
				gFButton.KNAIEHMMJBM.RemoveAllListeners();
				gFButton.FEKHJKFFPAE.RemoveAllListeners();
				gFButton.JMEGNLBOCJG.RemoveAllListeners();
				gFButton.HGLPLLCIFCM.RemoveAllListeners();
				break;
			}
		}
		array = components;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].Start();
		}
	}
}
