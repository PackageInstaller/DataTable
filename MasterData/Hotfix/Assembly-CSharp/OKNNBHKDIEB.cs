using System;
using System.Reflection;
using System.Runtime.CompilerServices;

[DefaultMember("Item")]
public sealed class OKNNBHKDIEB
{
	[CompilerGenerated]
	private int CDGHBHEHFJB__BackingField;

	[CompilerGenerated]
	private unsafe int* MMEBFDOPKOM__BackingField;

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
	public unsafe int JOKJKBCBJAG(int JFDBEBMJNEE)
	{
		return ILDDBBFHLJL[JFDBEBMJNEE];
	}

	public unsafe void HPBNKJPDKIC(int JFDBEBMJNEE, int IMBDBDFDNLH)
	{
		ILDDBBFHLJL[JFDBEBMJNEE] = value;
	}

	private unsafe int* ILDDBBFHLJL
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

	internal unsafe OKNNBHKDIEB(IntPtr IJFEJPCDBKJ, int JKGKBGCPPDN)
	{
		ILDDBBFHLJL = (int*)IJFEJPCDBKJ.ToPointer();
		LFBGOBBCKDE = JKGKBGCPPDN;
	}

	internal unsafe OKNNBHKDIEB(int* IJFEJPCDBKJ, int JKGKBGCPPDN)
	{
		ILDDBBFHLJL = IJFEJPCDBKJ;
		LFBGOBBCKDE = JKGKBGCPPDN;
	}

	public unsafe void KKOFLOEDLCF(int[] EJAPKFKLGAL)
	{
		int num = EJAPKFKLGAL.Length;
		int* ptr = ILDDBBFHLJL;
		fixed (int* ptr2 = EJAPKFKLGAL)
		{
			for (int i = 0; i < num; i++)
			{
				ptr[i] = ptr2[i];
			}
		}
	}

	public unsafe void DIIELFEDCEA(int[] EJAPKFKLGAL)
	{
		int* ptr = ILDDBBFHLJL;
		_ = EJAPKFKLGAL.Length;
		fixed (int* ptr2 = EJAPKFKLGAL)
		{
			for (int i = 0; i < LFBGOBBCKDE; i++)
			{
				ptr2[i] = ptr[i];
			}
		}
	}
}
