using System;
using System.Runtime.CompilerServices;

public class IGNONBCMKFF<T> : HOOECKGLHMD
{
	[CompilerGenerated]
	private sealed class EILCFKCMEMN
	{
		public global::IGNONBCMKFF<T> _003C_003E4__this;

		public Action<T> onEvent;

		internal void JNLMNHIDOMH()
		{
			_003C_003E4__this.BPPPLLEIOLJ(onEvent);
		}

		public EILCFKCMEMN()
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
	private sealed class CDKNNIKMIMB
	{
		public Action onEvent;

		public CDKNNIKMIMB()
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

		internal void MPOGJKLGIIF(T _)
		{
			onEvent();
		}
	}

	private Action<T> INFJPLDBAAF = (T e) =>
	{
	};

	private HPNADDBCDHN JPBAHMJOLBJ(Action PDDPAHFPPEC)
	{
		CDKNNIKMIMB CS_0024_003C_003E8__locals2 = new CDKNNIKMIMB();
		CS_0024_003C_003E8__locals2.onEvent = PDDPAHFPPEC;
		return HBADCEFODGB((T _) =>
		{
			CS_0024_003C_003E8__locals2.onEvent();
		});
	}

	HPNADDBCDHN HOOECKGLHMD.HBADCEFODGB(Action PDDPAHFPPEC)
	{
		//ILSpy generated this explicit interface implementation from .override directive in JPBAHMJOLBJ
		return this.JPBAHMJOLBJ(PDDPAHFPPEC);
	}

	public HPNADDBCDHN HBADCEFODGB(Action<T> PDDPAHFPPEC)
	{
		EILCFKCMEMN CS_0024_003C_003E8__locals5 = new EILCFKCMEMN();
		CS_0024_003C_003E8__locals5._003C_003E4__this = this;
		CS_0024_003C_003E8__locals5.onEvent = PDDPAHFPPEC;
		INFJPLDBAAF = (Action<T>)Delegate.Combine(INFJPLDBAAF, CS_0024_003C_003E8__locals5.onEvent);
		return new MKBHKFKDNCP(() =>
		{
			CS_0024_003C_003E8__locals5._003C_003E4__this.BPPPLLEIOLJ(CS_0024_003C_003E8__locals5.onEvent);
		});
	}

	public void BHJJHABHLIL(T GIANBBJADPH)
	{
		INFJPLDBAAF?.Invoke(GIANBBJADPH);
	}

	public void BPPPLLEIOLJ(Action<T> PDDPAHFPPEC)
	{
		INFJPLDBAAF = (Action<T>)Delegate.Remove(INFJPLDBAAF, PDDPAHFPPEC);
	}
}
