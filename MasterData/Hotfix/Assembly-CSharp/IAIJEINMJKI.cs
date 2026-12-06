using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

public class IAIJEINMJKI : EIMLDMBKGLN
{
	private HashSet<Action> HHJKDGBHIDB;

	private bool AHDPGPMCIOF;

	private HashSet<Action> BDFCOLAPMEF;

	private HashSet<Action> BMPEEOGNBIB;

	public int PLOJGEPEHHL
	{
		get
		{
			if (HHJKDGBHIDB != null)
			{
				return HHJKDGBHIDB.Count;
			}
			return 0;
		}
	}

	public void GGMBBFPLMHH()
	{
		HHJKDGBHIDB = null;
		AHDPGPMCIOF = false;
		BDFCOLAPMEF = null;
		BMPEEOGNBIB = null;
	}

	[SpecialName]
	public static IAIJEINMJKI LIPKFHHPDOF(IAIJEINMJKI MDFFKBLPAJC, Action EKKHGACDHMG)
	{
		if (EKKHGACDHMG != null && MDFFKBLPAJC.HHJKDGBHIDB != null && MDFFKBLPAJC.HHJKDGBHIDB.Contains(EKKHGACDHMG))
		{
			if (MDFFKBLPAJC.AHDPGPMCIOF)
			{
				if (MDFFKBLPAJC.BMPEEOGNBIB == null)
				{
					MDFFKBLPAJC.BMPEEOGNBIB = new HashSet<Action>();
				}
				MDFFKBLPAJC.BMPEEOGNBIB.Add(EKKHGACDHMG);
			}
			else
			{
				MDFFKBLPAJC.HHJKDGBHIDB.Remove(EKKHGACDHMG);
			}
		}
		return MDFFKBLPAJC;
	}

	public IAIJEINMJKI()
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

	public void HEKHPDNAFMB()
	{
		if (HHJKDGBHIDB == null || HHJKDGBHIDB.Count <= 0)
		{
			return;
		}
		if (AHDPGPMCIOF)
		{
			ICGIBJMKKJL.HCACLDKOOCC("发生循环调用，请检查代码逻辑！");
			return;
		}
		AHDPGPMCIOF = true;
		try
		{
			foreach (Action item in HHJKDGBHIDB)
			{
				item?.Invoke();
			}
		}
		catch (Exception arg)
		{
			ICGIBJMKKJL.HCACLDKOOCC($"SafeEvent Invoke Exception: {arg}");
		}
		AHDPGPMCIOF = false;
		if (BMPEEOGNBIB != null && BMPEEOGNBIB.Count > 0)
		{
			foreach (Action item2 in BMPEEOGNBIB)
			{
				HHJKDGBHIDB.Remove(item2);
			}
			BMPEEOGNBIB.Clear();
		}
		if (BDFCOLAPMEF == null || BDFCOLAPMEF.Count <= 0)
		{
			return;
		}
		foreach (Action item3 in BDFCOLAPMEF)
		{
			HHJKDGBHIDB.Add(item3);
		}
		BDFCOLAPMEF.Clear();
	}

	[SpecialName]
	public static IAIJEINMJKI PFGINIDOEPH(IAIJEINMJKI MDFFKBLPAJC, Action EKKHGACDHMG)
	{
		if (EKKHGACDHMG != null)
		{
			if (MDFFKBLPAJC.HHJKDGBHIDB == null)
			{
				MDFFKBLPAJC.HHJKDGBHIDB = new HashSet<Action>();
			}
			if (MDFFKBLPAJC.AHDPGPMCIOF)
			{
				if (MDFFKBLPAJC.BDFCOLAPMEF == null)
				{
					MDFFKBLPAJC.BDFCOLAPMEF = new HashSet<Action>();
				}
				MDFFKBLPAJC.BDFCOLAPMEF.Add(EKKHGACDHMG);
			}
			else
			{
				MDFFKBLPAJC.HHJKDGBHIDB.Add(EKKHGACDHMG);
			}
		}
		return MDFFKBLPAJC;
	}

	public void NIJCKENBIHJ()
	{
		HHJKDGBHIDB?.Clear();
		BDFCOLAPMEF?.Clear();
		BMPEEOGNBIB?.Clear();
	}
}
