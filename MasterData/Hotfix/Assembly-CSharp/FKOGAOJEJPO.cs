using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

public class FKOGAOJEJPO : BBDLMJHBGNJ, KEACCMCJOOH
{
	[CompilerGenerated]
	private sealed class MLFAILGHNEJ
	{
		public BBDLMJHBGNJ capturedTask;

		public FKOGAOJEJPO _003C_003E4__this;

		internal void PPADEEKBHBJ()
		{
			_003C_003E4__this.GBGNGPDJBGD(capturedTask);
		}

		public MLFAILGHNEJ()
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
	private sealed class ABHDCACKDDC
	{
		public FKOGAOJEJPO _003C_003E4__this;

		public BBDLMJHBGNJ task;

		internal void OBEJPJEOBHA()
		{
			_003C_003E4__this.GBGNGPDJBGD(task);
		}

		public ABHDCACKDDC()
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
	private Action DANBDNCODGE__BackingField;

	private readonly List<BBDLMJHBGNJ> DDIEJAJHMPA = new List<BBDLMJHBGNJ>();

	private PCKCMHDIHLL CCAHDMJKLIO;

	private int MDCLLOJBBEC;

	private int MOHLNCNMAKL;

	private bool LMLOIKHPMKN;

	public Action LCJPHCHEHGO
	{
		[CompilerGenerated]
		get
		{
			return DANBDNCODGE__BackingField;
		}
		[CompilerGenerated]
		set
		{
			DANBDNCODGE__BackingField = value;
		}
	}

	public bool AEACLBMCOGB()
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public void GGMBBFPLMHH()
	{
		DDIEJAJHMPA.Clear();
		MDCLLOJBBEC = 0;
		MOHLNCNMAKL = 0;
		LMLOIKHPMKN = false;
		LCJPHCHEHGO = null;
	}

	public void KDJGOAOGOLM()
	{
		foreach (BBDLMJHBGNJ item in DDIEJAJHMPA)
		{
			item.KDJGOAOGOLM();
		}
		DDIEJAJHMPA.Clear();
		LMLOIKHPMKN = false;
	}

	public FKOGAOJEJPO CLHPKCEFGDK(PCKCMHDIHLL GDOKHMHOCKH)
	{
		if (LMLOIKHPMKN)
		{
			throw new InvalidOperationException("Cannot change mode while executing");
		}
		CCAHDMJKLIO = GDOKHMHOCKH;
		return this;
	}

	public void DGFCIHCNDKP()
	{
		if (LMLOIKHPMKN)
		{
			return;
		}
		if (DDIEJAJHMPA.Count == 0)
		{
			LCJPHCHEHGO?.Invoke();
			return;
		}
		LMLOIKHPMKN = true;
		MDCLLOJBBEC = 0;
		MOHLNCNMAKL = 0;
		if (CCAHDMJKLIO == PCKCMHDIHLL.Parallel)
		{
			foreach (BBDLMJHBGNJ item in DDIEJAJHMPA)
			{
				MLFAILGHNEJ CS_0024_003C_003E8__locals6 = new MLFAILGHNEJ();
				CS_0024_003C_003E8__locals6._003C_003E4__this = this;
				CS_0024_003C_003E8__locals6.capturedTask = item;
				CS_0024_003C_003E8__locals6.capturedTask.LCJPHCHEHGO = () =>
				{
					CS_0024_003C_003E8__locals6._003C_003E4__this.GBGNGPDJBGD(CS_0024_003C_003E8__locals6.capturedTask);
				};
				CS_0024_003C_003E8__locals6.capturedTask.DGFCIHCNDKP();
			}
			return;
		}
		OIOAMGNKODA();
	}

	public FKOGAOJEJPO HELKFDBANBP(BBDLMJHBGNJ CALAGKJPPDG)
	{
		if (LMLOIKHPMKN)
		{
			throw new InvalidOperationException("Cannot add task while executing");
		}
		DDIEJAJHMPA.Add(CALAGKJPPDG);
		return this;
	}

	public void NIJCKENBIHJ()
	{
		GGMBBFPLMHH();
	}

	private void GBGNGPDJBGD(BBDLMJHBGNJ IGDPDPKKMLC)
	{
		IGDPDPKKMLC.LCJPHCHEHGO = null;
		MDCLLOJBBEC++;
		if (CCAHDMJKLIO == PCKCMHDIHLL.Sequential)
		{
			MOHLNCNMAKL++;
			if (MOHLNCNMAKL < DDIEJAJHMPA.Count)
			{
				OIOAMGNKODA();
				return;
			}
			LMLOIKHPMKN = false;
			LCJPHCHEHGO?.Invoke();
			BFBOFABHFJK.GCOIBHGFMOC(this);
		}
		else if (MDCLLOJBBEC == DDIEJAJHMPA.Count)
		{
			LMLOIKHPMKN = false;
			LCJPHCHEHGO?.Invoke();
			BFBOFABHFJK.GCOIBHGFMOC(this);
		}
	}

	public static FKOGAOJEJPO KIOMHMGBHLJ()
	{
		return BFBOFABHFJK.KIOMHMGBHLJ<FKOGAOJEJPO>();
	}

	private void OIOAMGNKODA()
	{
		ABHDCACKDDC CS_0024_003C_003E8__locals6 = new ABHDCACKDDC();
		CS_0024_003C_003E8__locals6._003C_003E4__this = this;
		if (MOHLNCNMAKL < DDIEJAJHMPA.Count)
		{
			CS_0024_003C_003E8__locals6.task = DDIEJAJHMPA.get_Item(MOHLNCNMAKL);
			CS_0024_003C_003E8__locals6.task.LCJPHCHEHGO = () =>
			{
				CS_0024_003C_003E8__locals6._003C_003E4__this.GBGNGPDJBGD(CS_0024_003C_003E8__locals6.task);
			};
			CS_0024_003C_003E8__locals6.task.DGFCIHCNDKP();
		}
	}
}
