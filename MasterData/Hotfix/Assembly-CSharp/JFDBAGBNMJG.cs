using System;
using System.Runtime.CompilerServices;
using Live2D.Cubism.Core.Unmanaged;

public sealed class JFDBAGBNMJG
{
	[CompilerGenerated]
	private float NGILAONKIKA__BackingField;

	[CompilerGenerated]
	private float BMAOPAFJJPD__BackingField;

	[CompilerGenerated]
	private float ADOEKEOFCGB__BackingField;

	[CompilerGenerated]
	private float ENDACBMGFAL__BackingField;

	[CompilerGenerated]
	private float ODIFHKKKBNK__BackingField;

	public float NCHEFFOMKFH
	{
		[CompilerGenerated]
		get
		{
			return NGILAONKIKA__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			NGILAONKIKA__BackingField = value;
		}
	}

	public float JGPDBMAKINA
	{
		[CompilerGenerated]
		get
		{
			return BMAOPAFJJPD__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			BMAOPAFJJPD__BackingField = value;
		}
	}

	public float EFEBJJFDBAE
	{
		[CompilerGenerated]
		get
		{
			return ADOEKEOFCGB__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			ADOEKEOFCGB__BackingField = value;
		}
	}

	public float BPJDPLNGPMN
	{
		[CompilerGenerated]
		get
		{
			return ENDACBMGFAL__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			ENDACBMGFAL__BackingField = value;
		}
	}

	public float PPMMJDNBLCM
	{
		[CompilerGenerated]
		get
		{
			return ODIFHKKKBNK__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			ODIFHKKKBNK__BackingField = value;
		}
	}

	internal unsafe JFDBAGBNMJG(IntPtr JPDKPOMLKAC)
	{
		if (JPDKPOMLKAC == IntPtr.Zero)
		{
			return;
		}
		float[] array = new float[2];
		float[] array2 = new float[2];
		float[] array3 = new float[1];
		fixed (float* ptr = array)
		{
			fixed (float* ptr2 = array2)
			{
				fixed (float* ptr3 = array3)
				{
					CubismCoreDll.ReadCanvasInfo(JPDKPOMLKAC, (IntPtr)ptr, (IntPtr)ptr2, (IntPtr)ptr3);
					NCHEFFOMKFH = array[0];
					JGPDBMAKINA = array[1];
					EFEBJJFDBAE = array2[0];
					BPJDPLNGPMN = array2[1];
					PPMMJDNBLCM = array3[0];
				}
			}
		}
	}
}
