using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Live2D.Cubism.Core.Unmanaged;

public sealed class DPKBCBLAIHH
{
	[CompilerGenerated]
	private int FNDDKMCFKFH__BackingField;

	[CompilerGenerated]
	private string[] FBLFJNFDHKB__BackingField;

	[CompilerGenerated]
	private KPCLOGKDKNK BDMONNCCCDP__BackingField;

	[CompilerGenerated]
	private KPCLOGKDKNK NFFLIMLCOHC__BackingField;

	[CompilerGenerated]
	private KPCLOGKDKNK JGJMDCBGMME__BackingField;

	[CompilerGenerated]
	private KPCLOGKDKNK OBHKGGALJKF__BackingField;

	public int PLOJGEPEHHL
	{
		[CompilerGenerated]
		get
		{
			return FNDDKMCFKFH__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			FNDDKMCFKFH__BackingField = value;
		}
	}

	public string[] AILLJFKNAEJ
	{
		[CompilerGenerated]
		get
		{
			return FBLFJNFDHKB__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			FBLFJNFDHKB__BackingField = value;
		}
	}

	public KPCLOGKDKNK EOGFPPEJMAP
	{
		[CompilerGenerated]
		get
		{
			return BDMONNCCCDP__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			BDMONNCCCDP__BackingField = value;
		}
	}

	public KPCLOGKDKNK IFCGIPHNEFI
	{
		[CompilerGenerated]
		get
		{
			return NFFLIMLCOHC__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			NFFLIMLCOHC__BackingField = value;
		}
	}

	public KPCLOGKDKNK EDHNLMOGFCD
	{
		[CompilerGenerated]
		get
		{
			return JGJMDCBGMME__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			JGJMDCBGMME__BackingField = value;
		}
	}

	public KPCLOGKDKNK EEJDOMEICDN
	{
		[CompilerGenerated]
		get
		{
			return OBHKGGALJKF__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			OBHKGGALJKF__BackingField = value;
		}
	}

	internal unsafe DPKBCBLAIHH(IntPtr JPDKPOMLKAC)
	{
		int num = 0;
		PLOJGEPEHHL = CubismCoreDll.GetParameterCount(JPDKPOMLKAC);
		num = CubismCoreDll.GetParameterCount(JPDKPOMLKAC);
		AILLJFKNAEJ = new string[num];
		IntPtr* parameterIds = (IntPtr*)CubismCoreDll.GetParameterIds(JPDKPOMLKAC);
		for (int i = 0; i < num; i++)
		{
			AILLJFKNAEJ[i] = Marshal.PtrToStringAnsi(parameterIds[i]);
		}
		num = CubismCoreDll.GetParameterCount(JPDKPOMLKAC);
		EOGFPPEJMAP = new KPCLOGKDKNK(CubismCoreDll.GetParameterMinimumValues(JPDKPOMLKAC), num);
		num = CubismCoreDll.GetParameterCount(JPDKPOMLKAC);
		IFCGIPHNEFI = new KPCLOGKDKNK(CubismCoreDll.GetParameterMaximumValues(JPDKPOMLKAC), num);
		num = CubismCoreDll.GetParameterCount(JPDKPOMLKAC);
		EDHNLMOGFCD = new KPCLOGKDKNK(CubismCoreDll.GetParameterDefaultValues(JPDKPOMLKAC), num);
		num = CubismCoreDll.GetParameterCount(JPDKPOMLKAC);
		EEJDOMEICDN = new KPCLOGKDKNK(CubismCoreDll.GetParameterValues(JPDKPOMLKAC), num);
	}
}
