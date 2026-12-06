using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;

[DebuggerStepThrough]
public class INCNMJKHMNB<T> : IEqualityComparer<T>
{
	[CompilerGenerated]
	private Func<T, T, bool> ABOBDLECALP__BackingField;

	public Func<T, T, bool> CHHOGPDBGGL
	{
		[CompilerGenerated]
		get
		{
			return ABOBDLECALP__BackingField;
		}
		[CompilerGenerated]
		protected set
		{
			ABOBDLECALP__BackingField = value;
		}
	}

	public INCNMJKHMNB(Func<T, T, bool> JJEBDHHFPMK)
	{
		CHHOGPDBGGL = JJEBDHHFPMK;
	}

	public bool AANOMJOAADJ(T MDLJCPCEJCM, T JNMGEKPDOCF)
	{
		return CHHOGPDBGGL(MDLJCPCEJCM, JNMGEKPDOCF);
	}

	int IEqualityComparer<T>.GetHashCode(T BPNAMLNEDMJ)
	{
		return HJBKGDJCPPE(BPNAMLNEDMJ);
	}

	public int HJBKGDJCPPE(T BPNAMLNEDMJ)
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	bool IEqualityComparer<T>.Equals(T MDLJCPCEJCM, T JNMGEKPDOCF)
	{
		return AANOMJOAADJ(MDLJCPCEJCM, JNMGEKPDOCF);
	}
}
