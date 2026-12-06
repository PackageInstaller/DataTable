using System.Runtime.CompilerServices;

public class PJFGEFNDEIA : HCJBDCOCNMO
{
	[CompilerGenerated]
	private int EFKMHKJNFLB__BackingField;

	public int PGFHGNNBODG
	{
		[CompilerGenerated]
		get
		{
			return EFKMHKJNFLB__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			EFKMHKJNFLB__BackingField = value;
		}
	}

	public override void MHNDHHHNDFB(string[] AGPGLEMOGIM, int BELBFACBIAH)
	{
		base.MHNDHHHNDFB(AGPGLEMOGIM, BELBFACBIAH);
		int[] array = AGPGLEMOGIM[1].MNPKAMFPDKC(FOLNGIKNDAM.BBGAPLBKDPF);
		foreach (int num in array)
		{
			if (num > 0)
			{
				PGFHGNNBODG |= 1 << num - 1;
			}
		}
	}

	public PJFGEFNDEIA()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Metadata token must be either a methoddef, memberref or methodspec*/;
	}
}
