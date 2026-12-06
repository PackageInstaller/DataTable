using System;
using System.Runtime.CompilerServices;

public class OMMHDIPFLAF<T, K> : HOOECKGLHMD
{
	[CompilerGenerated]
	private sealed class FCJIFCFKPBG
	{
		public global::OMMHDIPFLAF<T, K> _003C_003E4__this;

		public Action<T, K> onEvent;

		public FCJIFCFKPBG()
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

		internal void JNLMNHIDOMH()
		{
			_003C_003E4__this.BPPPLLEIOLJ(onEvent);
		}
	}

	[CompilerGenerated]
	private sealed class CIECJJEOIBK
	{
		public Action onEvent;

		internal void MPOGJKLGIIF(T _, K __)
		{
			onEvent();
		}

		public CIECJJEOIBK()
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

	private Action<T, K> INFJPLDBAAF = (T t, K k) =>
	{
	};

	private HPNADDBCDHN JPBAHMJOLBJ(Action PDDPAHFPPEC)
	{
		CIECJJEOIBK CS_0024_003C_003E8__locals2 = new CIECJJEOIBK();
		CS_0024_003C_003E8__locals2.onEvent = PDDPAHFPPEC;
		return HBADCEFODGB((T _, K __) =>
		{
			CS_0024_003C_003E8__locals2.onEvent();
		});
	}

	HPNADDBCDHN HOOECKGLHMD.HBADCEFODGB(Action PDDPAHFPPEC)
	{
		//ILSpy generated this explicit interface implementation from .override directive in JPBAHMJOLBJ
		return this.JPBAHMJOLBJ(PDDPAHFPPEC);
	}

	public HPNADDBCDHN HBADCEFODGB(Action<T, K> PDDPAHFPPEC)
	{
		FCJIFCFKPBG CS_0024_003C_003E8__locals5 = new FCJIFCFKPBG();
		CS_0024_003C_003E8__locals5._003C_003E4__this = this;
		CS_0024_003C_003E8__locals5.onEvent = PDDPAHFPPEC;
		INFJPLDBAAF = (Action<T, K>)Delegate.Combine(INFJPLDBAAF, CS_0024_003C_003E8__locals5.onEvent);
		return new MKBHKFKDNCP(() =>
		{
			CS_0024_003C_003E8__locals5._003C_003E4__this.BPPPLLEIOLJ(CS_0024_003C_003E8__locals5.onEvent);
		});
	}

	public void BHJJHABHLIL(T GIANBBJADPH, K BEHMKEPMCJI)
	{
		INFJPLDBAAF?.Invoke(GIANBBJADPH, BEHMKEPMCJI);
	}

	public void BPPPLLEIOLJ(Action<T, K> PDDPAHFPPEC)
	{
		INFJPLDBAAF = (Action<T, K>)Delegate.Remove(INFJPLDBAAF, PDDPAHFPPEC);
	}
}
