using System;
using System.Runtime.CompilerServices;

public sealed class NFGAGDKJJMC
{
	[CompilerGenerated]
	private sealed class ENAFPJKGBGK<T> where T : PMGFNCDEIDC
	{
		public Action<T> ready;

		public ENAFPJKGBGK()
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

		internal void MBGPDGIGOKJ(PMGFNCDEIDC value)
		{
			ready?.Invoke((T)value);
		}
	}

	private Action FKIBOEJDIPM;

	private PMGFNCDEIDC LCHJEOPGGJH;

	private Action<PMGFNCDEIDC> OJNLLIDKJNH;

	private Action<string> IIDLGENPNAA;

	[CompilerGenerated]
	private bool HFIAGJDPCIJ__BackingField;

	[CompilerGenerated]
	private bool MKELJBAFIDI__BackingField;

	public bool ANCLLGMIGPE
	{
		[CompilerGenerated]
		get
		{
			return HFIAGJDPCIJ__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			HFIAGJDPCIJ__BackingField = value;
		}
	}

	public bool KBDLKCCAOKG
	{
		[CompilerGenerated]
		get
		{
			return MKELJBAFIDI__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			MKELJBAFIDI__BackingField = value;
		}
	}

	private void LKLOBGGNJEG(PMGFNCDEIDC DOOKDDOEPED, string PGJKIKKCAPJ)
	{
		GAGEPMGJBLC(PGJKIKKCAPJ);
	}

	internal void DNGOOEBKGBL<T>(T DOOKDDOEPED, Action<T> JGOKJJCEKEH, Action<string> LEDAMGMLLHI) where T : PMGFNCDEIDC
	{
		ENAFPJKGBGK<T> CS_0024_003C_003E8__locals2 = new ENAFPJKGBGK<T>();
		CS_0024_003C_003E8__locals2.ready = JGOKJJCEKEH;
		LCHJEOPGGJH = DOOKDDOEPED;
		OJNLLIDKJNH = (PMGFNCDEIDC value) =>
		{
			CS_0024_003C_003E8__locals2.ready?.Invoke((T)value);
		};
		IIDLGENPNAA = LEDAMGMLLHI;
		if (DOOKDDOEPED == null)
		{
			GAGEPMGJBLC("暗区 UI 面板创建失败");
			return;
		}
		DOOKDDOEPED.HGEDFCCBHAA += JOBCHJPNNLB;
		DOOKDDOEPED.GOBDBGNMAAJ += LKLOBGGNJEG;
		if (DOOKDDOEPED.FDIOCHKGNKC)
		{
			JOBCHJPNNLB(DOOKDDOEPED);
		}
	}

	private void MHMNHHGDGPL()
	{
		if (LCHJEOPGGJH != null)
		{
			LCHJEOPGGJH.HGEDFCCBHAA -= JOBCHJPNNLB;
			LCHJEOPGGJH.GOBDBGNMAAJ -= LKLOBGGNJEG;
		}
		LCHJEOPGGJH = null;
	}

	private void JOBCHJPNNLB(PMGFNCDEIDC DOOKDDOEPED)
	{
		if (!KBDLKCCAOKG && !ANCLLGMIGPE)
		{
			ANCLLGMIGPE = true;
			MHMNHHGDGPL();
			OJNLLIDKJNH?.Invoke(DOOKDDOEPED);
			OJNLLIDKJNH = null;
			IIDLGENPNAA = null;
			FKIBOEJDIPM = null;
		}
	}

	private void GAGEPMGJBLC(string PGJKIKKCAPJ)
	{
		if (!KBDLKCCAOKG && !ANCLLGMIGPE)
		{
			ANCLLGMIGPE = true;
			MHMNHHGDGPL();
			Action fKIBOEJDIPM = FKIBOEJDIPM;
			FKIBOEJDIPM = null;
			fKIBOEJDIPM?.Invoke();
			IIDLGENPNAA?.Invoke(PGJKIKKCAPJ);
			OJNLLIDKJNH = null;
			IIDLGENPNAA = null;
		}
	}

	internal NFGAGDKJJMC(Action BJCDOJOJFDD)
	{
		FKIBOEJDIPM = BJCDOJOJFDD;
	}

	public void FLKHFKCODLD()
	{
		if (!ANCLLGMIGPE && !KBDLKCCAOKG)
		{
			KBDLKCCAOKG = true;
			MHMNHHGDGPL();
			Action fKIBOEJDIPM = FKIBOEJDIPM;
			FKIBOEJDIPM = null;
			fKIBOEJDIPM?.Invoke();
		}
	}
}
