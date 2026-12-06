using System;
using System.Reflection;
using System.Runtime.CompilerServices;

[DefaultMember("Item")]
public sealed class KPCLOGKDKNK
{
	[CompilerGenerated]
	private int CDGHBHEHFJB__BackingField;

	[CompilerGenerated]
	private unsafe float* MMEBFDOPKOM__BackingField;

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
	public unsafe float JOKJKBCBJAG(int JFDBEBMJNEE)
	{
		return ILDDBBFHLJL[JFDBEBMJNEE];
	}

	public unsafe void HPBNKJPDKIC(int JFDBEBMJNEE, float IMBDBDFDNLH)
	{
		ILDDBBFHLJL[JFDBEBMJNEE] = value;
	}

	private unsafe float* ILDDBBFHLJL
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

	public unsafe void KKOFLOEDLCF(float[] EJAPKFKLGAL)
	{
		int num = EJAPKFKLGAL.Length;
		float* ptr = ILDDBBFHLJL;
		fixed (float* ptr2 = EJAPKFKLGAL)
		{
			for (int i = 0; i < num; i++)
			{
				ptr[i] = ptr2[i];
			}
		}
	}

	public unsafe void DIIELFEDCEA(float[] EJAPKFKLGAL)
	{
		float* ptr = ILDDBBFHLJL;
		_ = EJAPKFKLGAL.Length;
		fixed (float* ptr2 = EJAPKFKLGAL)
		{
			for (int i = 0; i < LFBGOBBCKDE; i++)
			{
				ptr2[i] = ptr[i];
			}
		}
	}

	internal unsafe KPCLOGKDKNK(IntPtr IJFEJPCDBKJ, int JKGKBGCPPDN)
	{
		ILDDBBFHLJL = (float*)IJFEJPCDBKJ.ToPointer();
		LFBGOBBCKDE = JKGKBGCPPDN;
	}

	internal unsafe KPCLOGKDKNK(float* IJFEJPCDBKJ, int JKGKBGCPPDN)
	{
		ILDDBBFHLJL = IJFEJPCDBKJ;
		LFBGOBBCKDE = JKGKBGCPPDN;
	}
}
