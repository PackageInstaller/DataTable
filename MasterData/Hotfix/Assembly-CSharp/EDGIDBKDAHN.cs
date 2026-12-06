using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

public class EDGIDBKDAHN<T1, T2, T3> : EIMLDMBKGLN
{
	private HashSet<Action<T1, T2, T3>> HHJKDGBHIDB;

	private bool AHDPGPMCIOF;

	private HashSet<Action<T1, T2, T3>> BDFCOLAPMEF;

	private HashSet<Action<T1, T2, T3>> BMPEEOGNBIB;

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

	[SpecialName]
	public static global::EDGIDBKDAHN<T1, T2, T3> PFGINIDOEPH(global::EDGIDBKDAHN<T1, T2, T3> MDFFKBLPAJC, Action<T1, T2, T3> EKKHGACDHMG)
	{
		if (EKKHGACDHMG != null)
		{
			if (MDFFKBLPAJC.HHJKDGBHIDB == null)
			{
				MDFFKBLPAJC.HHJKDGBHIDB = new HashSet<Action<T1, T2, T3>>();
			}
			if (MDFFKBLPAJC.AHDPGPMCIOF)
			{
				if (MDFFKBLPAJC.BDFCOLAPMEF == null)
				{
					MDFFKBLPAJC.BDFCOLAPMEF = new HashSet<Action<T1, T2, T3>>();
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

	public void HEKHPDNAFMB(T1 CBEPKGCGNMF, T2 AEGNOJDEGMA, T3 KPALCFEGDLB)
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
		foreach (Action<T1, T2, T3> item in HHJKDGBHIDB)
		{
			item?.Invoke(CBEPKGCGNMF, AEGNOJDEGMA, KPALCFEGDLB);
		}
		AHDPGPMCIOF = false;
		if (BMPEEOGNBIB != null && BMPEEOGNBIB.Count > 0)
		{
			foreach (Action<T1, T2, T3> item2 in BMPEEOGNBIB)
			{
				HHJKDGBHIDB.Remove(item2);
			}
			BMPEEOGNBIB.Clear();
		}
		if (BDFCOLAPMEF == null || BDFCOLAPMEF.Count <= 0)
		{
			return;
		}
		foreach (Action<T1, T2, T3> item3 in BDFCOLAPMEF)
		{
			HHJKDGBHIDB.Add(item3);
		}
		BDFCOLAPMEF.Clear();
	}

	[SpecialName]
	public static global::EDGIDBKDAHN<T1, T2, T3> LIPKFHHPDOF(global::EDGIDBKDAHN<T1, T2, T3> MDFFKBLPAJC, Action<T1, T2, T3> EKKHGACDHMG)
	{
		if (EKKHGACDHMG != null && MDFFKBLPAJC.HHJKDGBHIDB != null && MDFFKBLPAJC.HHJKDGBHIDB.Contains(EKKHGACDHMG))
		{
			if (MDFFKBLPAJC.AHDPGPMCIOF)
			{
				if (MDFFKBLPAJC.BMPEEOGNBIB == null)
				{
					MDFFKBLPAJC.BMPEEOGNBIB = new HashSet<Action<T1, T2, T3>>();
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

	public void GGMBBFPLMHH()
	{
		HHJKDGBHIDB = null;
		AHDPGPMCIOF = false;
		BDFCOLAPMEF = null;
		BMPEEOGNBIB = null;
	}

	public EDGIDBKDAHN()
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

	public void NIJCKENBIHJ()
	{
		HHJKDGBHIDB?.Clear();
		BDFCOLAPMEF?.Clear();
		BMPEEOGNBIB?.Clear();
	}
}
