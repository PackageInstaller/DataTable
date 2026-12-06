using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Rendering;

namespace Live2D.Cubism.Rendering.Masking;

[ExecuteInEditMode]
public sealed class CubismMaskCommandBuffer : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class ALHGMEHKOLB
	{
		public FEPHOHAPFGL source;

		internal bool MAHAMGEMGAM(FEPHOHAPFGL s)
		{
			return s == source;
		}

		public ALHGMEHKOLB()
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
	private static List<FEPHOHAPFGL> HBHGAGKIGFE__BackingField;

	[CompilerGenerated]
	private static CommandBuffer PBFFANGNNJF__BackingField;

	private static List<FEPHOHAPFGL> LBGJIAPKMDE
	{
		[CompilerGenerated]
		get
		{
			return HBHGAGKIGFE__BackingField;
		}
		[CompilerGenerated]
		set
		{
			HBHGAGKIGFE__BackingField = value;
		}
	}

	private static CommandBuffer NFLNAENJKDC
	{
		[CompilerGenerated]
		get
		{
			return PBFFANGNNJF__BackingField;
		}
		[CompilerGenerated]
		set
		{
			PBFFANGNNJF__BackingField = value;
		}
	}

	private static bool MGEOINOPNPM
	{
		get
		{
			if (LBGJIAPKMDE != null)
			{
				return LBGJIAPKMDE.Count > 0;
			}
			return false;
		}
	}

	public CubismMaskCommandBuffer()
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

	private void LateUpdate()
	{
		if (MGEOINOPNPM)
		{
			MPAANOPPLKF();
			Graphics.ExecuteCommandBuffer(NFLNAENJKDC);
		}
	}

	internal static void GHIJELLBCPD(FEPHOHAPFGL IMJEPJKHLDA)
	{
		ALHGMEHKOLB CS_0024_003C_003E8__locals2 = new ALHGMEHKOLB();
		CS_0024_003C_003E8__locals2.source = IMJEPJKHLDA;
		NPDMGKJOMDO();
		LBGJIAPKMDE.RemoveAll((FEPHOHAPFGL s) => s == CS_0024_003C_003E8__locals2.source);
	}

	private static void MPAANOPPLKF()
	{
		NFLNAENJKDC.Clear();
		for (int i = 0; i < LBGJIAPKMDE.Count; i++)
		{
			LBGJIAPKMDE.get_Item(i).KNBGDEAFGPH(NFLNAENJKDC);
		}
	}

	private static void NPDMGKJOMDO()
	{
		if (LBGJIAPKMDE == null)
		{
			LBGJIAPKMDE = new List<FEPHOHAPFGL>();
		}
		if (NFLNAENJKDC == null)
		{
			NFLNAENJKDC = new CommandBuffer
			{
				name = "cubism_MaskCommandBuffer"
			};
		}
		GameObject gameObject = GameObject.Find("cubism_MaskCommandBuffer");
		if (gameObject == null)
		{
			gameObject = new GameObject("cubism_MaskCommandBuffer")
			{
				hideFlags = HideFlags.None
			};
			if (!Application.isEditor || Application.isPlaying)
			{
				Object.DontDestroyOnLoad(gameObject);
			}
			gameObject.AddComponent<CubismMaskCommandBuffer>();
		}
	}

	internal static void MAHFNHPAOED(FEPHOHAPFGL IMJEPJKHLDA)
	{
		NPDMGKJOMDO();
		if (!LBGJIAPKMDE.Contains(IMJEPJKHLDA))
		{
			LBGJIAPKMDE.Add(IMJEPJKHLDA);
		}
	}
}
