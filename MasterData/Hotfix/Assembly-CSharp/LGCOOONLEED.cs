using System;
using System.Runtime.CompilerServices;
using UnityEngine;

public sealed class LGCOOONLEED
{
	[CompilerGenerated]
	private byte GPJOICHIBFM__BackingField;

	[CompilerGenerated]
	private float AFPDGGJNEEP__BackingField;

	[CompilerGenerated]
	private int APKJGJNGMKN__BackingField;

	[CompilerGenerated]
	private int CJFPNFDBEND__BackingField;

	[CompilerGenerated]
	private Vector3[] DIIIPGFOEMH__BackingField;

	public byte NOIONHMEMJM
	{
		[CompilerGenerated]
		get
		{
			return GPJOICHIBFM__BackingField;
		}
		[CompilerGenerated]
		set
		{
			GPJOICHIBFM__BackingField = value;
		}
	}

	public float KMMKDFGCGLI
	{
		[CompilerGenerated]
		get
		{
			return AFPDGGJNEEP__BackingField;
		}
		[CompilerGenerated]
		internal set
		{
			AFPDGGJNEEP__BackingField = value;
		}
	}

	public int GLGAPBLMBGG
	{
		[CompilerGenerated]
		get
		{
			return APKJGJNGMKN__BackingField;
		}
		[CompilerGenerated]
		internal set
		{
			APKJGJNGMKN__BackingField = value;
		}
	}

	public int DGCDJNJGJAC
	{
		[CompilerGenerated]
		get
		{
			return CJFPNFDBEND__BackingField;
		}
		[CompilerGenerated]
		internal set
		{
			CJFPNFDBEND__BackingField = value;
		}
	}

	public Vector3[] NILBILDENEF
	{
		[CompilerGenerated]
		get
		{
			return DIIIPGFOEMH__BackingField;
		}
		[CompilerGenerated]
		set
		{
			DIIIPGFOEMH__BackingField = value;
		}
	}

	public bool NFPCBJLKFBL => GNCIIDCCPBA.FGBENMAHLFD(NOIONHMEMJM);

	public bool FGAPPFFKMOK => GNCIIDCCPBA.CCLFOPCEDAE(NOIONHMEMJM);

	public bool DOPGNGCNDJH => GNCIIDCCPBA.HJCGMDDGIKI(NOIONHMEMJM);

	public bool IANKLLLJLEJ => GNCIIDCCPBA.DOOMOMAKIHN(NOIONHMEMJM);

	public bool IAKGHFHDKIM => GNCIIDCCPBA.MLJPKDAOHAJ(NOIONHMEMJM);

	public bool HLMBAFOGBEE => GNCIIDCCPBA.OBAHIMMDAKC(NOIONHMEMJM);

	public bool OCLAMNGGFDO => NOIONHMEMJM != 0;

	internal static LGCOOONLEED[] MBJEKCKOAJM(JJJEONFDBOC MNIJCHDOADL)
	{
		OKMLDIBBGLO oKMLDIBBGLO = MNIJCHDOADL.IEDCKKJPOEK;
		LGCOOONLEED[] array = new LGCOOONLEED[oKMLDIBBGLO.PLOJGEPEHHL];
		OKNNBHKDIEB oKNNBHKDIEB = oKMLDIBBGLO.BMCPMDKNFKH;
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = new LGCOOONLEED
			{
				NILBILDENEF = new Vector3[oKNNBHKDIEB.JOKJKBCBJAG(i)]
			};
		}
		return array;
	}

	public LGCOOONLEED MIAONEDPMMA()
	{
		LGCOOONLEED lGCOOONLEED = new LGCOOONLEED();
		lGCOOONLEED.NOIONHMEMJM = NOIONHMEMJM;
		lGCOOONLEED.GLGAPBLMBGG = GLGAPBLMBGG;
		lGCOOONLEED.NILBILDENEF = new Vector3[NILBILDENEF.Length];
		Array.Copy(NILBILDENEF, lGCOOONLEED.NILBILDENEF, NILBILDENEF.Length);
		lGCOOONLEED.DGCDJNJGJAC = DGCDJNJGJAC;
		lGCOOONLEED.KMMKDFGCGLI = KMMKDFGCGLI;
		return lGCOOONLEED;
	}

	public LGCOOONLEED()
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
