using System.Collections;
using System.Collections.Generic;

[BEHBPPGFFJE]
public class CBJBMMNFNCJ<T> : OEGAHNECILO where T : class, new()
{
	protected static readonly HashSet<T> LFGGGPMDCPL;

	protected static readonly List<T> HPOEHDGDCCF;

	private static void FCPGOMPBDOK(HashSet<T> HKAOAFCKCIP, List<T> GPFAOFBGKCJ, int FOAHCCMACGD)
	{
		if (FOAHCCMACGD == 0)
		{
			HKAOAFCKCIP.Clear();
			GPFAOFBGKCJ.Clear();
			return;
		}
		while (GPFAOFBGKCJ.Count > FOAHCCMACGD)
		{
			T item = GPFAOFBGKCJ.get_Item(GPFAOFBGKCJ.Count - 1);
			GPFAOFBGKCJ.RemoveAt(GPFAOFBGKCJ.Count - 1);
			HKAOAFCKCIP.Remove(item);
		}
	}

	public void FCPGOMPBDOK(int FOAHCCMACGD)
	{
		NMHIKGPNBIJ(FOAHCCMACGD);
	}

	public T KIOMHMGBHLJ()
	{
		return BPNNBLKPKGL();
	}

	public static void ReleaseGlobalObject(object obj)
	{
		DKNJFGMENNC((T)obj);
	}

	public static void NMHIKGPNBIJ(int FOAHCCMACGD)
	{
		lock (LFGGGPMDCPL)
		{
			FCPGOMPBDOK(LFGGGPMDCPL, HPOEHDGDCCF, FOAHCCMACGD);
		}
	}

	public static void ReleaseGlobal(T obj)
	{
		DKNJFGMENNC(obj);
	}

	public static T BPNNBLKPKGL()
	{
		lock (LFGGGPMDCPL)
		{
			if (HPOEHDGDCCF.Count > 0)
			{
				int index = HPOEHDGDCCF.Count - 1;
				T val = HPOEHDGDCCF.get_Item(index);
				HPOEHDGDCCF.RemoveAt(index);
				LFGGGPMDCPL.Remove(val);
				return val;
			}
			return new T();
		}
	}

	private static void NIJCKENBIHJ()
	{
		lock (LFGGGPMDCPL)
		{
			LFGGGPMDCPL.Clear();
			HPOEHDGDCCF.Clear();
		}
	}

	public CBJBMMNFNCJ(int OKIHDECNDKB, int AOMCFPFOEJK)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0005: Stack underflow*/ != /*Error near IL_0003: Stack underflow*// /*Error near IL_0003: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	public CBJBMMNFNCJ(int OKIHDECNDKB)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0005: Stack underflow*/ != /*Error near IL_0003: Stack underflow*// /*Error near IL_0003: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	public void PHMFBAOGBPJ(int OAMOGKBNMHB)
	{
		lock (LFGGGPMDCPL)
		{
			int count = LFGGGPMDCPL.Count;
			if (HPOEHDGDCCF.Capacity < OAMOGKBNMHB)
			{
				HPOEHDGDCCF.Capacity = OAMOGKBNMHB;
			}
			for (int i = 0; i < OAMOGKBNMHB - count; i++)
			{
				T item = new T();
				LFGGGPMDCPL.Add(item);
				HPOEHDGDCCF.Add(item);
			}
		}
	}

	private static void DKNJFGMENNC(T BPNAMLNEDMJ)
	{
		if (BPNAMLNEDMJ != null)
		{
			if (!(BPNAMLNEDMJ is MHENBDMLMAE mHENBDMLMAE))
			{
				if (!(BPNAMLNEDMJ is IList list))
				{
					if (!(BPNAMLNEDMJ is IDictionary dictionary))
					{
						if (BPNAMLNEDMJ is ICollection<T> collection)
						{
							collection.Clear();
						}
					}
					else
					{
						dictionary.Clear();
					}
				}
				else
				{
					list.Clear();
				}
			}
			else
			{
				mHENBDMLMAE.Clear();
			}
		}
		lock (LFGGGPMDCPL)
		{
			if (LFGGGPMDCPL.Add(BPNAMLNEDMJ))
			{
				HPOEHDGDCCF.Add(BPNAMLNEDMJ);
			}
		}
	}

	static CBJBMMNFNCJ()
	{
		LFGGGPMDCPL = new HashSet<T>();
		HPOEHDGDCCF = new List<T>();
		OEGAHNECILO.ACOBFMNMJHJ.Add(NIJCKENBIHJ);
	}

	public void GCOIBHGFMOC(T BPNAMLNEDMJ)
	{
		DKNJFGMENNC(BPNAMLNEDMJ);
	}
}
