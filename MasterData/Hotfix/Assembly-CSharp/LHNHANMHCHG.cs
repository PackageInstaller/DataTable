using System;
using System.Runtime.CompilerServices;

public readonly struct LHNHANMHCHG(int KFHKDLHKMLC, Func<bool> FAPMMFAGJFE)
{
	[CompilerGenerated]
	private readonly int GAEPKAHEKPH__BackingField = KFHKDLHKMLC;

	[CompilerGenerated]
	private readonly Func<bool> HPIJGOCJOKB__BackingField = FAPMMFAGJFE;

	public int MOMEFAKPFBL
	{
		[CompilerGenerated]
		get
		{
			return GAEPKAHEKPH__BackingField;
		}
	}

	public Func<bool> LFOBCGNGCPB
	{
		[CompilerGenerated]
		get
		{
			return HPIJGOCJOKB__BackingField;
		}
	}

	public bool AFFJPPPMDLD
	{
		get
		{
			if (MOMEFAKPFBL > 0)
			{
				return LFOBCGNGCPB != null;
			}
			return false;
		}
	}
}
