using System;
using System.Reflection;
using System.Runtime.CompilerServices;

[DefaultMember("Item")]
public sealed class MJDMGAALFAO
{
	[CompilerGenerated]
	private int CDGHBHEHFJB__BackingField;

	[CompilerGenerated]
	private unsafe byte* MMEBFDOPKOM__BackingField;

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

	public unsafe bool AFFJPPPMDLD
	{
		get
		{
			if (ILDDBBFHLJL != null)
			{
				return LFBGOBBCKDE > 0;
			}
			return false;
		}
	}

	// C# has no syntax for parameterized property 'BBIPLPPPFFN'.
	public unsafe byte JOKJKBCBJAG(int JFDBEBMJNEE)
	{
		return ILDDBBFHLJL[JFDBEBMJNEE];
	}

	public unsafe void HPBNKJPDKIC(int JFDBEBMJNEE, byte IMBDBDFDNLH)
	{
		ILDDBBFHLJL[JFDBEBMJNEE] = value;
	}

	private unsafe byte* ILDDBBFHLJL
	{
		[CompilerGenerated]
		get
		{
			return MMEBFDOPKOM__BackingField;
		}
		[CompilerGenerated]
		set
		{
			MMEBFDOPKOM__BackingField = value;
		}
	}

	internal unsafe MJDMGAALFAO(byte* IJFEJPCDBKJ, int JKGKBGCPPDN)
	{
		ILDDBBFHLJL = IJFEJPCDBKJ;
		LFBGOBBCKDE = JKGKBGCPPDN;
	}

	internal unsafe MJDMGAALFAO(IntPtr IJFEJPCDBKJ, int JKGKBGCPPDN)
	{
		ILDDBBFHLJL = (byte*)IJFEJPCDBKJ.ToPointer();
		LFBGOBBCKDE = JKGKBGCPPDN;
	}

	public unsafe void DIIELFEDCEA(byte[] EJAPKFKLGAL)
	{
		byte* ptr = ILDDBBFHLJL;
		_ = EJAPKFKLGAL.Length;
		fixed (byte* ptr2 = EJAPKFKLGAL)
		{
			for (int i = 0; i < LFBGOBBCKDE; i++)
			{
				ptr2[i] = ptr[i];
			}
		}
	}

	public unsafe void KKOFLOEDLCF(byte[] EJAPKFKLGAL)
	{
		int num = EJAPKFKLGAL.Length;
		byte* ptr = ILDDBBFHLJL;
		fixed (byte* ptr2 = EJAPKFKLGAL)
		{
			for (int i = 0; i < num; i++)
			{
				ptr[i] = ptr2[i];
			}
		}
	}
}
