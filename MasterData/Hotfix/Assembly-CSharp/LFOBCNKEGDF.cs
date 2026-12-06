using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

public class LFOBCNKEGDF : MLJHLLHMJNB
{
	[CompilerGenerated]
	private sealed class BMLDLOEDLKJ
	{
		public LFOBCNKEGDF _003C_003E4__this;

		public Action onEvent;

		public BMLDLOEDLKJ()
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

	private Action INFJPLDBAAF = () =>
	{
	};

	[CompilerGenerated]
	private readonly List<HPNADDBCDHN> JILPDMPPDGO__BackingField = new List<HPNADDBCDHN>();

	public List<HPNADDBCDHN> HJEABJFBEBI
	{
		[CompilerGenerated]
		get
		{
			return JILPDMPPDGO__BackingField;
		}
	}

	private void BHJJHABHLIL()
	{
		INFJPLDBAAF?.Invoke();
	}

	public void BPPPLLEIOLJ(Action PDDPAHFPPEC)
	{
		INFJPLDBAAF = (Action)Delegate.Remove(INFJPLDBAAF, PDDPAHFPPEC);
		this.FMKIEECNOOE();
	}

	public LFOBCNKEGDF BJBJNGEPBIG(HOOECKGLHMD JAMIINJFPOP)
	{
		JAMIINJFPOP.HBADCEFODGB(BHJJHABHLIL).HFIGDEMEFIE(this);
		return this;
	}

	public HPNADDBCDHN HBADCEFODGB(Action PDDPAHFPPEC)
	{
		BMLDLOEDLKJ CS_0024_003C_003E8__locals5 = new BMLDLOEDLKJ();
		CS_0024_003C_003E8__locals5._003C_003E4__this = this;
		CS_0024_003C_003E8__locals5.onEvent = PDDPAHFPPEC;
		INFJPLDBAAF = (Action)Delegate.Combine(INFJPLDBAAF, CS_0024_003C_003E8__locals5.onEvent);
		return new MKBHKFKDNCP(() =>
		{
			CS_0024_003C_003E8__locals5._003C_003E4__this.BPPPLLEIOLJ(CS_0024_003C_003E8__locals5.onEvent);
		});
	}
}
