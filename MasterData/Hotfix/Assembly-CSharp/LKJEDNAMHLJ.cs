using System;
using System.Reflection;
using System.Runtime.CompilerServices;

[DefaultMember("Item")]
public sealed class LKJEDNAMHLJ
{
	[CompilerGenerated]
	private int CDGHBHEHFJB__BackingField;

	[CompilerGenerated]
	private unsafe ushort* MMEBFDOPKOM__BackingField;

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
	public unsafe ushort JOKJKBCBJAG(int JFDBEBMJNEE)
	{
		return ILDDBBFHLJL[JFDBEBMJNEE];
	}

	public unsafe void HPBNKJPDKIC(int JFDBEBMJNEE, ushort IMBDBDFDNLH)
	{
		ILDDBBFHLJL[JFDBEBMJNEE] = value;
	}

	private unsafe ushort* ILDDBBFHLJL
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

	public unsafe void KKOFLOEDLCF(ushort[] EJAPKFKLGAL)
	{
		int num = EJAPKFKLGAL.Length;
		ushort* ptr = ILDDBBFHLJL;
		fixed (ushort* ptr2 = EJAPKFKLGAL)
		{
			for (int i = 0; i < num; i++)
			{
				ptr[i] = ptr2[i];
			}
		}
	}

	internal unsafe LKJEDNAMHLJ(ushort* IJFEJPCDBKJ, int JKGKBGCPPDN)
	{
		ILDDBBFHLJL = IJFEJPCDBKJ;
		LFBGOBBCKDE = JKGKBGCPPDN;
	}

	public unsafe void DIIELFEDCEA(ushort[] EJAPKFKLGAL)
	{
		ushort* ptr = ILDDBBFHLJL;
		_ = EJAPKFKLGAL.Length;
		fixed (ushort* ptr2 = EJAPKFKLGAL)
		{
			for (int i = 0; i < LFBGOBBCKDE; i++)
			{
				ptr2[i] = ptr[i];
			}
		}
	}

	internal unsafe LKJEDNAMHLJ(IntPtr IJFEJPCDBKJ, int JKGKBGCPPDN)
	{
		ILDDBBFHLJL = (ushort*)IJFEJPCDBKJ.ToPointer();
		LFBGOBBCKDE = JKGKBGCPPDN;
	}
}
