using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

public sealed class EOHEFDGIHFI
{
	[CompilerGenerated]
	private readonly bool JHJDAMNAGII__BackingField;

	[CompilerGenerated]
	private readonly int AJNBIDDBDBC__BackingField;

	[CompilerGenerated]
	private readonly IReadOnlyList<KIDLKBDFPBL> BDEIPACHLEA__BackingField;

	public bool CJMIODAMPAK
	{
		[CompilerGenerated]
		get
		{
			return JHJDAMNAGII__BackingField;
		}
	}

	public int NIIHMGGLEBH
	{
		[CompilerGenerated]
		get
		{
			return AJNBIDDBDBC__BackingField;
		}
	}

	public int LCBAEAOCNBB => JCAAPPFMJHL.Count;

	public int GMBGOHOBBNG
	{
		get
		{
			if (!CJMIODAMPAK)
			{
				return 0;
			}
			return Math.Max(0, NIIHMGGLEBH - LCBAEAOCNBB);
		}
	}

	public bool ALBJDCBPOJM => LCBAEAOCNBB > 0;

	public IReadOnlyList<KIDLKBDFPBL> JCAAPPFMJHL
	{
		[CompilerGenerated]
		get
		{
			return BDEIPACHLEA__BackingField;
		}
	}

	public EOHEFDGIHFI(bool HNLNOGBIPGE, int BIEHAJENLNA, List<KIDLKBDFPBL> CCHBDAGDPOD)
	{
		JHJDAMNAGII__BackingField = HNLNOGBIPGE;
		AJNBIDDBDBC__BackingField = BIEHAJENLNA;
		BDEIPACHLEA__BackingField = CCHBDAGDPOD.AsReadOnly();
	}
}
