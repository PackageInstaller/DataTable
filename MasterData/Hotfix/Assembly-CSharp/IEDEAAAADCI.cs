using System;
using System.Collections.Generic;
using System.Reflection;

[DefaultMember("Item")]
public class IEDEAAAADCI
{
	private Dictionary<int, int> LPLGDGAKOGJ = new Dictionary<int, int>();

	private HashSet<int> FCJOBPPFALO = new HashSet<int>();

	private Dictionary<int, global::NPLPILHHFFD<int, int>> JPALHBKINPG = new Dictionary<int, global::NPLPILHHFFD<int, int>>();

	// C# has no syntax for parameterized property 'BBIPLPPPFFN'.
	public int JOKJKBCBJAG(HJMIAMGAJAI JJHIEGJDPCP)
	{
		return this.JOKJKBCBJAG((int)JJHIEGJDPCP);
	}

	public void HPBNKJPDKIC(HJMIAMGAJAI JJHIEGJDPCP, int IMBDBDFDNLH)
	{
		this.HPBNKJPDKIC((int)JJHIEGJDPCP, value);
	}

	// C# has no syntax for parameterized property 'BBIPLPPPFFN'.
	public int JOKJKBCBJAG(int JJHIEGJDPCP)
	{
		if (FCJOBPPFALO.Contains(JJHIEGJDPCP))
		{
			return LPLGDGAKOGJ.get_Item(JJHIEGJDPCP);
		}
		return 0;
	}

	public void HPBNKJPDKIC(int JJHIEGJDPCP, int IMBDBDFDNLH)
	{
		if (LPLGDGAKOGJ.ContainsKey(JJHIEGJDPCP))
		{
			int nHLLDNKMFMG = LPLGDGAKOGJ.get_Item(JJHIEGJDPCP);
			LPLGDGAKOGJ.set_Item(JJHIEGJDPCP, value);
			AIBANLGPMHI(JJHIEGJDPCP, nHLLDNKMFMG, value);
		}
		else
		{
			LPLGDGAKOGJ.Add(JJHIEGJDPCP, value);
			FCJOBPPFALO.Add(JJHIEGJDPCP);
			AIBANLGPMHI(JJHIEGJDPCP, 0, value);
		}
	}

	public void MODICEEOPPK(int JJHIEGJDPCP, Action<int, int> FGNENDIPBHM)
	{
		if (JPALHBKINPG.TryGetValue(JJHIEGJDPCP, out var value))
		{
			value = global::NPLPILHHFFD<int, int>.LIPKFHHPDOF(value, FGNENDIPBHM);
		}
	}

	private void AIBANLGPMHI(int JJHIEGJDPCP, int NHLLDNKMFMG, int JOCLPKEJGPM)
	{
		if (JPALHBKINPG.TryGetValue(JJHIEGJDPCP, out var value))
		{
			value.HEKHPDNAFMB(JOCLPKEJGPM, NHLLDNKMFMG);
		}
	}

	public void BKLNOBHICGJ(int JJHIEGJDPCP, Action<int, int> FGNENDIPBHM)
	{
		if (!JPALHBKINPG.TryGetValue(JJHIEGJDPCP, out var value))
		{
			value = NNDNGNKGHKB.GMBACJEEACH<global::NPLPILHHFFD<int, int>>();
			JPALHBKINPG.Add(JJHIEGJDPCP, value);
		}
		value = global::NPLPILHHFFD<int, int>.PFGINIDOEPH(value, FGNENDIPBHM);
	}

	public void GGMBBFPLMHH()
	{
	}

	public void NIJCKENBIHJ()
	{
		LPLGDGAKOGJ.Clear();
		FCJOBPPFALO.Clear();
		foreach (KeyValuePair<int, global::NPLPILHHFFD<int, int>> item in JPALHBKINPG)
		{
			NNDNGNKGHKB.GBCNPCHKCBF(item.Value);
		}
		JPALHBKINPG.Clear();
	}
}
