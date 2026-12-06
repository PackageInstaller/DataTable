using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Rendering;

namespace CustomLive2d;

[ExecuteInEditMode]
[DefaultExecutionOrder(100)]
public class CustomLive2dMaskCommandBuffer : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class EBJCLINPOOD
	{
		public NPIFGPOMPOA source;

		public EBJCLINPOOD()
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

		internal bool MAHAMGEMGAM(NPIFGPOMPOA s)
		{
			return s == source;
		}
	}

	[CompilerGenerated]
	private static List<NPIFGPOMPOA> HBHGAGKIGFE__BackingField;

	[CompilerGenerated]
	private static CommandBuffer PBFFANGNNJF__BackingField;

	private static List<NPIFGPOMPOA> LBGJIAPKMDE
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

	private void LateUpdate()
	{
		if (MGEOINOPNPM)
		{
			MPAANOPPLKF();
			Graphics.ExecuteCommandBuffer(NFLNAENJKDC);
		}
	}

	public CustomLive2dMaskCommandBuffer()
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

	private static void MPAANOPPLKF()
	{
		NFLNAENJKDC.Clear();
		for (int i = 0; i < LBGJIAPKMDE.Count; i++)
		{
			LBGJIAPKMDE.get_Item(i).KNBGDEAFGPH(NFLNAENJKDC);
		}
	}

	internal static void GHIJELLBCPD(NPIFGPOMPOA IMJEPJKHLDA)
	{
		EBJCLINPOOD CS_0024_003C_003E8__locals2 = new EBJCLINPOOD();
		CS_0024_003C_003E8__locals2.source = IMJEPJKHLDA;
		NPDMGKJOMDO();
		LBGJIAPKMDE.RemoveAll((NPIFGPOMPOA s) => s == CS_0024_003C_003E8__locals2.source);
	}

	internal static void MAHFNHPAOED(NPIFGPOMPOA IMJEPJKHLDA)
	{
		NPDMGKJOMDO();
		if (!LBGJIAPKMDE.Contains(IMJEPJKHLDA))
		{
			LBGJIAPKMDE.Add(IMJEPJKHLDA);
		}
	}

	private static void NPDMGKJOMDO()
	{
		if (LBGJIAPKMDE == null)
		{
			LBGJIAPKMDE = new List<NPIFGPOMPOA>();
		}
		if (NFLNAENJKDC == null)
		{
			NFLNAENJKDC = new CommandBuffer
			{
				name = "CustomLive2d_MaskCommandBuffer"
			};
		}
		if (global::MHBIAGNFBKD<KCEMGIFGEAP>.EEHDNOKMDPB().DCJAMIGBOOG == null)
		{
			GameObject gameObject = new GameObject("CustomLive2d_MaskCommandBuffer")
			{
				hideFlags = HideFlags.None
			};
			if (!Application.isEditor || Application.isPlaying)
			{
				Object.DontDestroyOnLoad(gameObject);
			}
			gameObject.AddComponent<CustomLive2dMaskCommandBuffer>();
			global::MHBIAGNFBKD<KCEMGIFGEAP>.EEHDNOKMDPB().DCJAMIGBOOG = gameObject;
		}
	}
}
