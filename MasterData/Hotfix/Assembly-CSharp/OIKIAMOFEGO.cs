using System;
using System.Collections;
using System.Runtime.CompilerServices;
using CommonFrameWork;

internal sealed class OIKIAMOFEGO
{
	private sealed class HBDNAFEFEGE
	{
		public IEnumerator FKFFIEMHIBP;

		public Func<bool> AFFJPPPMDLD;

		public Action LCJPHCHEHGO;

		public Action KCOAADBMGAH;

		public int IAFJDOGNNLM;

		public int GOONHNJDEFO;

		public bool LEODJPDDNKK;

		public HBDNAFEFEGE()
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
	private sealed class IHGEJMGGFHL
	{
		public Action callback;

		public ELFHGMIKNKC frame;

		internal void FOPIPKNOMLC()
		{
			frame.OFCHJEBIIKP();
		}

		public IHGEJMGGFHL()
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

		internal void MAMKCJCLJDC(object _)
		{
			callback();
		}
	}

	[CompilerGenerated]
	private sealed class HOFDHDGABKM
	{
		public OIKIAMOFEGO _003C_003E4__this;

		public HBDNAFEFEGE batch;

		internal void KMHCHCNMPKH()
		{
			_003C_003E4__this.FDNOKBHMEKE(batch);
		}

		public HOFDHDGABKM()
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

	private int LMPNNOAMICJ;

	private HBDNAFEFEGE JHHHAEBMBNG;

	private readonly Func<Action, Action> CKHGAEDONJJ;

	[CompilerGenerated]
	private bool GKLJAIJHDGA__BackingField;

	public bool PLAMJBKKFGJ
	{
		[CompilerGenerated]
		get
		{
			return GKLJAIJHDGA__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			GKLJAIJHDGA__BackingField = value;
		}
	}

	public void Start(IEnumerator KKKMMJJKDHP, Func<bool> CFACBHFGIJJ, Action NBMEINEPCOJ = null)
	{
		int num = KHHPDJJLNGA();
		if (KKKMMJJKDHP == null)
		{
			return;
		}
		if (num != LMPNNOAMICJ)
		{
			(KKKMMJJKDHP as IDisposable)?.Dispose();
			return;
		}
		bool flag = false;
		PLAMJBKKFGJ = true;
		try
		{
			while (num == LMPNNOAMICJ && (CFACBHFGIJJ == null || CFACBHFGIJJ()) && num == LMPNNOAMICJ)
			{
				bool flag2 = KKKMMJJKDHP.MoveNext();
				if (num != LMPNNOAMICJ)
				{
					break;
				}
				if (!flag2)
				{
					flag = true;
					break;
				}
			}
		}
		finally
		{
			if (num == LMPNNOAMICJ)
			{
				PLAMJBKKFGJ = false;
			}
			(KKKMMJJKDHP as IDisposable)?.Dispose();
		}
		if (flag && num == LMPNNOAMICJ)
		{
			NBMEINEPCOJ?.Invoke();
		}
	}

	internal OIKIAMOFEGO(Func<Action, Action> OKKKCICNMEN)
	{
		CKHGAEDONJJ = OKKKCICNMEN ?? throw new ArgumentNullException("scheduleNextFrame");
	}

	private static Action OAJEGKFKJKF(Action JJKNCOLEFOO)
	{
		IHGEJMGGFHL CS_0024_003C_003E8__locals4 = new IHGEJMGGFHL();
		CS_0024_003C_003E8__locals4.callback = JJKNCOLEFOO;
		CS_0024_003C_003E8__locals4.frame = Singleton<GIFAMAJJIJH>.Instance.EAAAMKGNDAB(1, (object _) =>
		{
			CS_0024_003C_003E8__locals4.callback();
		});
		return () =>
		{
			CS_0024_003C_003E8__locals4.frame.OFCHJEBIIKP();
		};
	}

	public void GHOLMHKJBOP(IEnumerator KKKMMJJKDHP, Func<bool> CFACBHFGIJJ, int LKIKPILPNPB, Action NBMEINEPCOJ = null)
	{
		if (LKIKPILPNPB <= 0)
		{
			throw new ArgumentOutOfRangeException("stepsPerFrame");
		}
		int num = KHHPDJJLNGA();
		if (KKKMMJJKDHP != null)
		{
			if (num != LMPNNOAMICJ)
			{
				(KKKMMJJKDHP as IDisposable)?.Dispose();
				return;
			}
			HBDNAFEFEGE nFBGPDPNNKD = (JHHHAEBMBNG = new HBDNAFEFEGE
			{
				FKFFIEMHIBP = KKKMMJJKDHP,
				AFFJPPPMDLD = CFACBHFGIJJ,
				LCJPHCHEHGO = NBMEINEPCOJ,
				IAFJDOGNNLM = num,
				GOONHNJDEFO = LKIKPILPNPB
			});
			PLAMJBKKFGJ = true;
			FDNOKBHMEKE(nFBGPDPNNKD);
		}
	}

	private void CPNDNBJOLKI(HBDNAFEFEGE NFBGPDPNNKD, bool KHJGNCFHDKG)
	{
		if (JHHHAEBMBNG == NFBGPDPNNKD)
		{
			JHHHAEBMBNG = null;
			PLAMJBKKFGJ = false;
		}
		IEnumerator fKFFIEMHIBP = NFBGPDPNNKD.FKFFIEMHIBP;
		NFBGPDPNNKD.FKFFIEMHIBP = null;
		(fKFFIEMHIBP as IDisposable)?.Dispose();
		if (KHJGNCFHDKG && NFBGPDPNNKD.IAFJDOGNNLM == LMPNNOAMICJ)
		{
			NFBGPDPNNKD.LCJPHCHEHGO?.Invoke();
		}
	}

	public void FLKHFKCODLD()
	{
		KHHPDJJLNGA();
	}

	public OIKIAMOFEGO()
		: this(OAJEGKFKJKF)
	{
	}

	private void FDNOKBHMEKE(HBDNAFEFEGE NFBGPDPNNKD)
	{
		HOFDHDGABKM CS_0024_003C_003E8__locals19 = new HOFDHDGABKM();
		CS_0024_003C_003E8__locals19._003C_003E4__this = this;
		CS_0024_003C_003E8__locals19.batch = NFBGPDPNNKD;
		if (CS_0024_003C_003E8__locals19.batch.IAFJDOGNNLM != LMPNNOAMICJ)
		{
			return;
		}
		CS_0024_003C_003E8__locals19.batch.KCOAADBMGAH = null;
		bool kHJGNCFHDKG = false;
		bool flag = false;
		CS_0024_003C_003E8__locals19.batch.LEODJPDDNKK = true;
		try
		{
			for (int i = 0; i < CS_0024_003C_003E8__locals19.batch.GOONHNJDEFO; i++)
			{
				if (CS_0024_003C_003E8__locals19.batch.IAFJDOGNNLM != LMPNNOAMICJ || (CS_0024_003C_003E8__locals19.batch.AFFJPPPMDLD != null && !CS_0024_003C_003E8__locals19.batch.AFFJPPPMDLD()) || CS_0024_003C_003E8__locals19.batch.IAFJDOGNNLM != LMPNNOAMICJ)
				{
					return;
				}
				bool flag2 = CS_0024_003C_003E8__locals19.batch.FKFFIEMHIBP.MoveNext();
				if (CS_0024_003C_003E8__locals19.batch.IAFJDOGNNLM != LMPNNOAMICJ)
				{
					return;
				}
				if (!flag2)
				{
					kHJGNCFHDKG = true;
					return;
				}
			}
			flag = true;
		}
		finally
		{
			CS_0024_003C_003E8__locals19.batch.LEODJPDDNKK = false;
			if (!flag || CS_0024_003C_003E8__locals19.batch.IAFJDOGNNLM != LMPNNOAMICJ)
			{
				CPNDNBJOLKI(CS_0024_003C_003E8__locals19.batch, kHJGNCFHDKG);
			}
		}
		try
		{
			CS_0024_003C_003E8__locals19.batch.KCOAADBMGAH = CKHGAEDONJJ(() =>
			{
				CS_0024_003C_003E8__locals19._003C_003E4__this.FDNOKBHMEKE(CS_0024_003C_003E8__locals19.batch);
			});
		}
		catch
		{
			CPNDNBJOLKI(CS_0024_003C_003E8__locals19.batch, KHJGNCFHDKG: false);
			throw;
		}
	}

	private int KHHPDJJLNGA()
	{
		int result = ++LMPNNOAMICJ;
		PLAMJBKKFGJ = false;
		HBDNAFEFEGE jHHHAEBMBNG = JHHHAEBMBNG;
		JHHHAEBMBNG = null;
		if (jHHHAEBMBNG == null)
		{
			return result;
		}
		jHHHAEBMBNG.KCOAADBMGAH?.Invoke();
		jHHHAEBMBNG.KCOAADBMGAH = null;
		if (!jHHHAEBMBNG.LEODJPDDNKK)
		{
			CPNDNBJOLKI(jHHHAEBMBNG, KHJGNCFHDKG: false);
		}
		return result;
	}
}
