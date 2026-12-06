using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

public class PIGHHDIBLHA
{
	public class PCMBDMCIFGJ
	{
		[CompilerGenerated]
		private int LFPDJEHKFCA__BackingField;

		public int PIEOMJMKPAH;

		public bool DLHCICKADMG;

		[CompilerGenerated]
		private bool PNOHDOGLGOD__BackingField;

		public int FODKELJEPFH
		{
			[CompilerGenerated]
			get
			{
				return LFPDJEHKFCA__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				LFPDJEHKFCA__BackingField = value;
			}
		}

		protected bool PKLOJACNLNH
		{
			[CompilerGenerated]
			get
			{
				return PNOHDOGLGOD__BackingField;
			}
			[CompilerGenerated]
			set
			{
				PNOHDOGLGOD__BackingField = value;
			}
		}

		public PCMBDMCIFGJ()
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

		protected void MNHDBKPOCEM(int IMBDBDFDNLH, bool DFDAPOPCMAP)
		{
			if (PKLOJACNLNH && !DFDAPOPCMAP && IMBDBDFDNLH > FODKELJEPFH)
			{
				IMBDBDFDNLH = FODKELJEPFH;
			}
			FODKELJEPFH = IMBDBDFDNLH;
		}
	}

	private Dictionary<int, PCMBDMCIFGJ> LPLGDGAKOGJ = new Dictionary<int, PCMBDMCIFGJ>(256);

	private Dictionary<int, global::CPFGEBAMIBM<int, int>> JPALHBKINPG = new Dictionary<int, global::CPFGEBAMIBM<int, int>>();

	private global::GJPEOAKFIBL<int, int, int> PLKKMGDDGND;

	internal Dictionary<int, PCMBDMCIFGJ> DBGOLOGCEBL => LPLGDGAKOGJ;

	public void NHHMLMMACDK(global::APPOJILLOII<int, int, int> FGNENDIPBHM)
	{
		if (PLKKMGDDGND != null)
		{
			PLKKMGDDGND.MODICEEOPPK(FGNENDIPBHM);
		}
	}

	public void MODICEEOPPK(int JJHIEGJDPCP, global::EGKIFDODHGM<int, int> FGNENDIPBHM)
	{
		if (JPALHBKINPG.TryGetValue(JJHIEGJDPCP, out var value))
		{
			value.MODICEEOPPK(FGNENDIPBHM);
		}
	}

	public void MODJBIPIJDB(global::APPOJILLOII<int, int, int> FGNENDIPBHM)
	{
		if (PLKKMGDDGND == null)
		{
			PLKKMGDDGND = new global::GJPEOAKFIBL<int, int, int>();
		}
		PLKKMGDDGND.BKLNOBHICGJ(FGNENDIPBHM);
	}

	public void BKLNOBHICGJ(int JJHIEGJDPCP, global::EGKIFDODHGM<int, int> FGNENDIPBHM)
	{
		if (!JPALHBKINPG.TryGetValue(JJHIEGJDPCP, out var value))
		{
			value = new global::CPFGEBAMIBM<int, int>();
			JPALHBKINPG.Add(JJHIEGJDPCP, value);
		}
		value.BKLNOBHICGJ(FGNENDIPBHM);
	}

	internal void AIBANLGPMHI(int JJHIEGJDPCP, int NHLLDNKMFMG, int JOCLPKEJGPM)
	{
		if (JOCLPKEJGPM != NHLLDNKMFMG)
		{
			if (JPALHBKINPG.TryGetValue(JJHIEGJDPCP, out var value))
			{
				value.KPOBJBNKLJP(JOCLPKEJGPM, NHLLDNKMFMG);
			}
			PLKKMGDDGND?.KPOBJBNKLJP(JJHIEGJDPCP, JOCLPKEJGPM, NHLLDNKMFMG);
		}
	}

	public void GGMBBFPLMHH()
	{
		NIJCKENBIHJ();
	}

	internal void NIJCKENBIHJ(Action HMMFKIOCGIL)
	{
		LPLGDGAKOGJ.Clear();
		JPALHBKINPG.Clear();
		HMMFKIOCGIL?.Invoke();
		if (PLKKMGDDGND != null)
		{
			PLKKMGDDGND.CLKGDNFMIEO();
			PLKKMGDDGND = null;
		}
	}

	public void NIJCKENBIHJ()
	{
		NIJCKENBIHJ(null);
	}
}
