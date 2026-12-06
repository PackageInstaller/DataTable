using System;
using System.Runtime.CompilerServices;

public class CJLCCNOOHEH : HOOECKGLHMD
{
	[CompilerGenerated]
	private sealed class BCMLCJHKAMF
	{
		public CJLCCNOOHEH _003C_003E4__this;

		public Action onEvent;

		internal void JNLMNHIDOMH()
		{
			_003C_003E4__this.BPPPLLEIOLJ(onEvent);
		}

		public BCMLCJHKAMF()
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

	private Action INFJPLDBAAF = () =>
	{
	};

	public HPNADDBCDHN HBADCEFODGB(Action PDDPAHFPPEC)
	{
		BCMLCJHKAMF CS_0024_003C_003E8__locals5 = new BCMLCJHKAMF();
		CS_0024_003C_003E8__locals5._003C_003E4__this = this;
		CS_0024_003C_003E8__locals5.onEvent = PDDPAHFPPEC;
		INFJPLDBAAF = (Action)Delegate.Combine(INFJPLDBAAF, CS_0024_003C_003E8__locals5.onEvent);
		return new MKBHKFKDNCP(() =>
		{
			CS_0024_003C_003E8__locals5._003C_003E4__this.BPPPLLEIOLJ(CS_0024_003C_003E8__locals5.onEvent);
		});
	}

	public void BHJJHABHLIL()
	{
		INFJPLDBAAF?.Invoke();
	}

	public void BPPPLLEIOLJ(Action PDDPAHFPPEC)
	{
		INFJPLDBAAF = (Action)Delegate.Remove(INFJPLDBAAF, PDDPAHFPPEC);
	}
}
