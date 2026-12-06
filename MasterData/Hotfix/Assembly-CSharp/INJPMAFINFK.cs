using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Live2D.Cubism.Core.Unmanaged;

public sealed class INJPMAFINFK
{
	[CompilerGenerated]
	private int FNDDKMCFKFH__BackingField;

	[CompilerGenerated]
	private string[] FBLFJNFDHKB__BackingField;

	[CompilerGenerated]
	private KPCLOGKDKNK ILMJCBJOMNO__BackingField;

	[CompilerGenerated]
	private OKNNBHKDIEB ADHMDMCIKMC__BackingField;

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

	public KPCLOGKDKNK MNIHCCLJFNH
	{
		[CompilerGenerated]
		get
		{
			return ILMJCBJOMNO__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			ILMJCBJOMNO__BackingField = value;
		}
	}

	public OKNNBHKDIEB PDPGJFIGODH
	{
		[CompilerGenerated]
		get
		{
			return ADHMDMCIKMC__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			ADHMDMCIKMC__BackingField = value;
		}
	}

	internal unsafe INJPMAFINFK(IntPtr JPDKPOMLKAC)
	{
		int num = 0;
		PLOJGEPEHHL = CubismCoreDll.GetPartCount(JPDKPOMLKAC);
		num = CubismCoreDll.GetPartCount(JPDKPOMLKAC);
		AILLJFKNAEJ = new string[num];
		IntPtr* partIds = (IntPtr*)CubismCoreDll.GetPartIds(JPDKPOMLKAC);
		for (int i = 0; i < num; i++)
		{
			AILLJFKNAEJ[i] = Marshal.PtrToStringAnsi(partIds[i]);
		}
		num = CubismCoreDll.GetPartCount(JPDKPOMLKAC);
		MNIHCCLJFNH = new KPCLOGKDKNK(CubismCoreDll.GetPartOpacities(JPDKPOMLKAC), num);
		num = CubismCoreDll.GetPartCount(JPDKPOMLKAC);
		PDPGJFIGODH = new OKNNBHKDIEB(CubismCoreDll.GetPartParentPartIndices(JPDKPOMLKAC), num);
	}
}
