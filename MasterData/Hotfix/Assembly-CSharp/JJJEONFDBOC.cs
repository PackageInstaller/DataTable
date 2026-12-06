using System;
using System.Runtime.CompilerServices;
using Live2D.Cubism.Core.Unmanaged;

public sealed class JJJEONFDBOC
{
	[CompilerGenerated]
	private DPKBCBLAIHH IGMMCFMKNFP__BackingField;

	[CompilerGenerated]
	private INJPMAFINFK CEBENPGLNDB__BackingField;

	[CompilerGenerated]
	private OKMLDIBBGLO BFCIOCLGJOE__BackingField;

	[CompilerGenerated]
	private JFDBAGBNMJG LDHAMCLGGEN__BackingField;

	[CompilerGenerated]
	private IntPtr MODAPNDFNGF__BackingField;

	public DPKBCBLAIHH BJMDHBMDEPI
	{
		[CompilerGenerated]
		get
		{
			return IGMMCFMKNFP__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			IGMMCFMKNFP__BackingField = value;
		}
	}

	public INJPMAFINFK PCKGGIMNNOC
	{
		[CompilerGenerated]
		get
		{
			return CEBENPGLNDB__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			CEBENPGLNDB__BackingField = value;
		}
	}

	public OKMLDIBBGLO IEDCKKJPOEK
	{
		[CompilerGenerated]
		get
		{
			return BFCIOCLGJOE__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			BFCIOCLGJOE__BackingField = value;
		}
	}

	public JFDBAGBNMJG BKKHEHABGDE
	{
		[CompilerGenerated]
		get
		{
			return LDHAMCLGGEN__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			LDHAMCLGGEN__BackingField = value;
		}
	}

	public IntPtr OBNIGNBCFLG
	{
		[CompilerGenerated]
		get
		{
			return MODAPNDFNGF__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			MODAPNDFNGF__BackingField = value;
		}
	}

	private JJJEONFDBOC(MENGKDOKEJB CGLGEMCCIJM)
	{
		uint sizeofModel = CubismCoreDll.GetSizeofModel(CGLGEMCCIJM.OBNIGNBCFLG);
		IntPtr intPtr = LDHJMENKEIO.OJKCKCMPBDL((int)sizeofModel, 16);
		if (!(intPtr == IntPtr.Zero))
		{
			OBNIGNBCFLG = CubismCoreDll.InitializeModelInPlace(CGLGEMCCIJM.OBNIGNBCFLG, intPtr, sizeofModel);
			if (OBNIGNBCFLG == IntPtr.Zero)
			{
				LDHJMENKEIO.NFAHFFNLBGI(intPtr);
				return;
			}
			BJMDHBMDEPI = new DPKBCBLAIHH(OBNIGNBCFLG);
			PCKGGIMNNOC = new INJPMAFINFK(OBNIGNBCFLG);
			IEDCKKJPOEK = new OKMLDIBBGLO(OBNIGNBCFLG);
			BKKHEHABGDE = new JFDBAGBNMJG(OBNIGNBCFLG);
		}
	}

	public void GCOIBHGFMOC()
	{
		if (!(OBNIGNBCFLG == IntPtr.Zero))
		{
			LDHJMENKEIO.NFAHFFNLBGI(OBNIGNBCFLG);
			OBNIGNBCFLG = IntPtr.Zero;
		}
	}

	public void Update()
	{
		if (!(OBNIGNBCFLG == IntPtr.Zero))
		{
			CubismCoreDll.UpdateModel(OBNIGNBCFLG);
		}
	}

	public static JJJEONFDBOC HGGFHKBKCML(MENGKDOKEJB CGLGEMCCIJM)
	{
		if (CGLGEMCCIJM == null)
		{
			return null;
		}
		JJJEONFDBOC jJJEONFDBOC = new JJJEONFDBOC(CGLGEMCCIJM);
		if (!(jJJEONFDBOC.OBNIGNBCFLG != IntPtr.Zero))
		{
			return null;
		}
		return jJJEONFDBOC;
	}
}
