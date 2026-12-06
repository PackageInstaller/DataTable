using System;
using System.Collections.Generic;

public sealed class BAOKGOCAALM
{
	private readonly POCCCDAJGKG IKHLMFFFDNL;

	private readonly uint[] PEBHGNIHGHJ;

	private readonly HashSet<uint> AECINKNFLNH;

	private readonly Dictionary<uint, uint> GDPMCMFHHDJ;

	public IReadOnlyList<uint> ACMKDNJAOPM => PEBHGNIHGHJ;

	public int OIONPMGFGGK => PEBHGNIHGHJ.Length;

	public int LCBAEAOCNBB => GDPMCMFHHDJ.Count;

	public bool MKBACBHADCP => !PLLPKMHPMNO(IKHLMFFFDNL);

	public bool PLLPKMHPMNO(POCCCDAJGKG MJCKAFAFJCH)
	{
		if (MJCKAFAFJCH == null || !IKHLMFFFDNL.KBOKGHGIICP(MJCKAFAFJCH))
		{
			return false;
		}
		for (int i = 0; i < PEBHGNIHGHJ.Length; i++)
		{
			uint cBJNDIILHBB = PEBHGNIHGHJ[i];
			if (DINABJJDKJM(cBJNDIILHBB) != MJCKAFAFJCH.DINABJJDKJM(cBJNDIILHBB))
			{
				return false;
			}
		}
		return true;
	}

	public uint FALDEJNLHKM()
	{
		for (int i = 0; i < PEBHGNIHGHJ.Length; i++)
		{
			if (!GDPMCMFHHDJ.ContainsKey(PEBHGNIHGHJ[i]))
			{
				return PEBHGNIHGHJ[i];
			}
		}
		return 0u;
	}

	public uint DINABJJDKJM(uint CBJNDIILHBB)
	{
		IEOJPHIFHBF(CBJNDIILHBB);
		if (!GDPMCMFHHDJ.TryGetValue(CBJNDIILHBB, out var value))
		{
			return 0u;
		}
		return value;
	}

	private void IEOJPHIFHBF(uint CBJNDIILHBB)
	{
		if (CBJNDIILHBB == 0 || !AECINKNFLNH.Contains(CBJNDIILHBB))
		{
			throw new ArgumentOutOfRangeException("slotId");
		}
	}

	public bool OJAMAMJGGOG(uint KOKKEMABOMA, out uint CBJNDIILHBB)
	{
		CBJNDIILHBB = 0u;
		if (KOKKEMABOMA == 0)
		{
			return false;
		}
		for (int i = 0; i < PEBHGNIHGHJ.Length; i++)
		{
			uint num = PEBHGNIHGHJ[i];
			if (GDPMCMFHHDJ.TryGetValue(num, out var value) && value == KOKKEMABOMA)
			{
				CBJNDIILHBB = num;
				return true;
			}
		}
		return false;
	}

	public bool LGNFEBHGCHK(POCCCDAJGKG MJCKAFAFJCH)
	{
		if (MJCKAFAFJCH != null)
		{
			return IKHLMFFFDNL.PLLPKMHPMNO(MJCKAFAFJCH);
		}
		return false;
	}

	public IReadOnlyList<MDLIGFFKGIA> KDJHGPCBHLB()
	{
		List<MDLIGFFKGIA> list = new List<MDLIGFFKGIA>(LCBAEAOCNBB);
		for (int i = 0; i < PEBHGNIHGHJ.Length; i++)
		{
			uint num = PEBHGNIHGHJ[i];
			if (GDPMCMFHHDJ.TryGetValue(num, out var value))
			{
				list.Add(new MDLIGFFKGIA(num, value));
			}
		}
		return list;
	}

	internal void PBAHPKELHPH(uint CBJNDIILHBB, uint KOKKEMABOMA)
	{
		IEOJPHIFHBF(CBJNDIILHBB);
		if (KOKKEMABOMA == 0)
		{
			GDPMCMFHHDJ.Remove(CBJNDIILHBB);
		}
		else
		{
			GDPMCMFHHDJ.set_Item(CBJNDIILHBB, KOKKEMABOMA);
		}
	}

	public POCCCDAJGKG AKOKGHPMGBB()
	{
		if (!POCCCDAJGKG.HLCMLHODOEA(PEBHGNIHGHJ, KDJHGPCBHLB(), out var MJCKAFAFJCH, out var PGJKIKKCAPJ))
		{
			throw new InvalidOperationException(PGJKIKKCAPJ);
		}
		return MJCKAFAFJCH;
	}

	internal BAOKGOCAALM(POCCCDAJGKG FPCBBCBABEO)
	{
		IKHLMFFFDNL = FPCBBCBABEO;
		PEBHGNIHGHJ = FPCBBCBABEO.IFGHPHANGHH();
		AECINKNFLNH = new HashSet<uint>(PEBHGNIHGHJ);
		GDPMCMFHHDJ = FPCBBCBABEO.FDIFJALEBNA();
	}

	public bool KKFFJNGPEKD(uint CBJNDIILHBB)
	{
		if (CBJNDIILHBB != 0)
		{
			return AECINKNFLNH.Contains(CBJNDIILHBB);
		}
		return false;
	}
}
