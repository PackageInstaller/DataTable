using System;
using System.Runtime.CompilerServices;

public class PPHIGILNIPB<T, K, S> : HOOECKGLHMD
{
	[CompilerGenerated]
	private sealed class JANAEOIDJEO
	{
		public global::PPHIGILNIPB<T, K, S> _003C_003E4__this;

		public Action<T, K, S> onEvent;

		internal void JNLMNHIDOMH()
		{
			_003C_003E4__this.BPPPLLEIOLJ(onEvent);
		}

		public JANAEOIDJEO()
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

	[CompilerGenerated]
	private sealed class CDANLJJBANC
	{
		public Action onEvent;

		internal void MPOGJKLGIIF(T _, K __, S ___)
		{
			onEvent();
		}

		public CDANLJJBANC()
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

	private Action<T, K, S> INFJPLDBAAF = (T t, K k, S s) =>
	{
	};

	public HPNADDBCDHN HBADCEFODGB(Action<T, K, S> PDDPAHFPPEC)
	{
		JANAEOIDJEO CS_0024_003C_003E8__locals5 = new JANAEOIDJEO();
		CS_0024_003C_003E8__locals5._003C_003E4__this = this;
		CS_0024_003C_003E8__locals5.onEvent = PDDPAHFPPEC;
		INFJPLDBAAF = (Action<T, K, S>)Delegate.Combine(INFJPLDBAAF, CS_0024_003C_003E8__locals5.onEvent);
		return new MKBHKFKDNCP(() =>
		{
			CS_0024_003C_003E8__locals5._003C_003E4__this.BPPPLLEIOLJ(CS_0024_003C_003E8__locals5.onEvent);
		});
	}

	private HPNADDBCDHN JPBAHMJOLBJ(Action PDDPAHFPPEC)
	{
		CDANLJJBANC CS_0024_003C_003E8__locals2 = new CDANLJJBANC();
		CS_0024_003C_003E8__locals2.onEvent = PDDPAHFPPEC;
		return HBADCEFODGB((T _, K __, S ___) =>
		{
			CS_0024_003C_003E8__locals2.onEvent();
		});
	}

	HPNADDBCDHN HOOECKGLHMD.HBADCEFODGB(Action PDDPAHFPPEC)
	{
		//ILSpy generated this explicit interface implementation from .override directive in JPBAHMJOLBJ
		return this.JPBAHMJOLBJ(PDDPAHFPPEC);
	}

	public void BPPPLLEIOLJ(Action<T, K, S> PDDPAHFPPEC)
	{
		INFJPLDBAAF = (Action<T, K, S>)Delegate.Remove(INFJPLDBAAF, PDDPAHFPPEC);
	}

	public void BHJJHABHLIL(T GIANBBJADPH, K BEHMKEPMCJI, S ILNNHDBMNMF)
	{
		INFJPLDBAAF?.Invoke(GIANBBJADPH, BEHMKEPMCJI, ILNNHDBMNMF);
	}
}
