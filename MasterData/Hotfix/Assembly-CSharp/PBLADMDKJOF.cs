using System.Collections.Generic;
using GF.DarKov;

public static class PBLADMDKJOF
{
	private static readonly List<JLGPFKGLGEP> EAKPNCJOOFA = new List<JLGPFKGLGEP>();

	public static IReadOnlyList<JLGPFKGLGEP> IDPMDDNACHI => EAKPNCJOOFA;

	public static void GNCHLMIOCBK(JLGPFKGLGEP CBFDFEGPHDG)
	{
		if (CBFDFEGPHDG != null)
		{
			EAKPNCJOOFA.Remove(CBFDFEGPHDG);
		}
	}

	public static void NIJCKENBIHJ()
	{
		EAKPNCJOOFA.Clear();
	}

	public static JLGPFKGLGEP MPEAJMDKKHL(object AGFOOEIJDHF, int DBCJOJGIAGB)
	{
		if (AGFOOEIJDHF == null)
		{
			return null;
		}
		for (int i = 0; i < EAKPNCJOOFA.Count; i++)
		{
			JLGPFKGLGEP jLGPFKGLGEP = EAKPNCJOOFA.get_Item(i);
			if (jLGPFKGLGEP != null && jLGPFKGLGEP.AGFOOEIJDHF == AGFOOEIJDHF && jLGPFKGLGEP.DBCJOJGIAGB == DBCJOJGIAGB)
			{
				return jLGPFKGLGEP;
			}
		}
		return null;
	}

	public static List<JLGPFKGLGEP> CCNNKDHAGDB(object AGFOOEIJDHF)
	{
		List<JLGPFKGLGEP> list = new List<JLGPFKGLGEP>();
		if (AGFOOEIJDHF == null)
		{
			return list;
		}
		for (int i = 0; i < EAKPNCJOOFA.Count; i++)
		{
			JLGPFKGLGEP jLGPFKGLGEP = EAKPNCJOOFA.get_Item(i);
			if (jLGPFKGLGEP != null && jLGPFKGLGEP.AGFOOEIJDHF == AGFOOEIJDHF)
			{
				list.Add(jLGPFKGLGEP);
			}
		}
		return list;
	}

	public static JLGPFKGLGEP JICBBPKPFFC(StateMachineData JBCKIICAEIB, int DBCJOJGIAGB)
	{
		for (int i = 0; i < EAKPNCJOOFA.Count; i++)
		{
			JLGPFKGLGEP jLGPFKGLGEP = EAKPNCJOOFA.get_Item(i);
			if (jLGPFKGLGEP != null && jLGPFKGLGEP.IFFPPDILBLP(JBCKIICAEIB, DBCJOJGIAGB))
			{
				return jLGPFKGLGEP;
			}
		}
		return null;
	}

	public static List<JLGPFKGLGEP> ADEMIHKLGOO(StateMachineData JBCKIICAEIB)
	{
		List<JLGPFKGLGEP> list = new List<JLGPFKGLGEP>();
		for (int i = 0; i < EAKPNCJOOFA.Count; i++)
		{
			JLGPFKGLGEP jLGPFKGLGEP = EAKPNCJOOFA.get_Item(i);
			if (jLGPFKGLGEP != null && jLGPFKGLGEP.JBCKIICAEIB == JBCKIICAEIB)
			{
				list.Add(jLGPFKGLGEP);
			}
		}
		return list;
	}

	public static void HBADCEFODGB(JLGPFKGLGEP CBFDFEGPHDG)
	{
		if (CBFDFEGPHDG != null && !EAKPNCJOOFA.Contains(CBFDFEGPHDG))
		{
			EAKPNCJOOFA.Add(CBFDFEGPHDG);
		}
	}
}
