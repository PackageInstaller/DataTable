using System;
using System.Runtime.CompilerServices;

public sealed class OCJLJOOBCMH : MHENBDMLMAE
{
	private byte[] HMKKGBMNMJK;

	[CompilerGenerated]
	private int BLMJBGALILB__BackingField;

	[CompilerGenerated]
	private int CDGHBHEHFJB__BackingField;

	[CompilerGenerated]
	private int NEAMNDIIJNI__BackingField;

	public int ADFJIOPPCGK
	{
		[CompilerGenerated]
		get
		{
			return BLMJBGALILB__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			BLMJBGALILB__BackingField = value;
		}
	}

	public int LFBGOBBCKDE
	{
		[CompilerGenerated]
		get
		{
			return CDGHBHEHFJB__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			CDGHBHEHFJB__BackingField = value;
		}
	}

	public int KIHBECLLEMO
	{
		[CompilerGenerated]
		get
		{
			return NEAMNDIIJNI__BackingField;
		}
		[CompilerGenerated]
		set
		{
			NEAMNDIIJNI__BackingField = value;
		}
	}

	public void Clear()
	{
		HMKKGBMNMJK = null;
		ADFJIOPPCGK = 0;
		LFBGOBBCKDE = 0;
	}

	public OCJLJOOBCMH()
	{
		HMKKGBMNMJK = null;
		ADFJIOPPCGK = 0;
		LFBGOBBCKDE = 0;
	}

	public byte[] DEFJLDNALDG()
	{
		return HMKKGBMNMJK;
	}

	public static OCJLJOOBCMH CPHAJOBJLKL(byte[] CBGJPGEAHKH, int MKEMAJFGGCH, int JKGKBGCPPDN)
	{
		if (CBGJPGEAHKH == null)
		{
			throw new Exception("Bytes is invalid.");
		}
		if (MKEMAJFGGCH < 0 || MKEMAJFGGCH >= CBGJPGEAHKH.Length)
		{
			throw new Exception("Offset is invalid.");
		}
		if (JKGKBGCPPDN <= 0 || MKEMAJFGGCH + JKGKBGCPPDN > CBGJPGEAHKH.Length)
		{
			throw new Exception("Length is invalid.");
		}
		OCJLJOOBCMH oCJLJOOBCMH = global::CBJBMMNFNCJ<OCJLJOOBCMH>.BPNNBLKPKGL();
		oCJLJOOBCMH.HMKKGBMNMJK = CBGJPGEAHKH;
		oCJLJOOBCMH.ADFJIOPPCGK = MKEMAJFGGCH;
		oCJLJOOBCMH.LFBGOBBCKDE = JKGKBGCPPDN;
		return oCJLJOOBCMH;
	}
}
