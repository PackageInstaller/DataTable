using System;
using System.Collections.Generic;
using System.Reflection;
using GF2.Data;

[DefaultMember("Item")]
public class PNFOOCPAJIJ : EGDFHCLGNNK
{
	private Dictionary<int, int> LPLGDGAKOGJ = new Dictionary<int, int>();

	private HashSet<int> FCJOBPPFALO = new HashSet<int>();

	private Dictionary<int, global::NPLPILHHFFD<int, int>> JPALHBKINPG = new Dictionary<int, global::NPLPILHHFFD<int, int>>();

	private global::EDGIDBKDAHN<int, int, int> PLKKMGDDGND;

	private HashSet<int> COPGNHIBFDJ = new HashSet<int>();

	private global::NPLPILHHFFD<Dictionary<int, int>, HashSet<int>> GOCCBKNCCOH;

	private static Dictionary<int, int> NFPDKJAAICC = new Dictionary<int, int>
	{
		{ 101, 1 },
		{ 2, 1 }
	};

	// C# has no syntax for parameterized property 'BBIPLPPPFFN'.
	public int JOKJKBCBJAG(int JJHIEGJDPCP)
	{
		if (FCJOBPPFALO.Contains(JJHIEGJDPCP))
		{
			return LPLGDGAKOGJ.get_Item(JJHIEGJDPCP);
		}
		return OMJCOOGGPJB(JJHIEGJDPCP);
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
		PLKKMGDDGND?.HEKHPDNAFMB(JJHIEGJDPCP, JOCLPKEJGPM, NHLLDNKMFMG);
	}

	public static int OMJCOOGGPJB(int JJHIEGJDPCP)
	{
		if (NFPDKJAAICC.TryGetValue(JJHIEGJDPCP, out var value))
		{
			return value;
		}
		return 0;
	}

	public override void GGMBBFPLMHH()
	{
		NIJCKENBIHJ();
	}

	public bool PJLPKNLMIEL(int JJHIEGJDPCP, out int IMBDBDFDNLH)
	{
		bool result;
		if (FCJOBPPFALO.Contains(JJHIEGJDPCP))
		{
			result = true;
			IMBDBDFDNLH = LPLGDGAKOGJ.get_Item(JJHIEGJDPCP);
		}
		else
		{
			result = false;
			IMBDBDFDNLH = 0;
		}
		return result;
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

	public void HABMCHPHLKJ(HCPJIOHJOOK.EHDJAOHOJHG.GFILOIEFEFH LJONBNCKNME)
	{
		if (LJONBNCKNME == null)
		{
			return;
		}
		foreach (HCPJIOHJOOK.EHDJAOHOJHG.HHKJNPCAKAK item in LJONBNCKNME.NAIBLNPMDLM)
		{
			COPGNHIBFDJ.Add(item.NLCEOGLCJCH);
			this.JOKJKBCBJAG(item.NLCEOGLCJCH);
			this.HPBNKJPDKIC(item.NLCEOGLCJCH, item.DNKINNAGKKE);
		}
		GOCCBKNCCOH?.HEKHPDNAFMB(LPLGDGAKOGJ, COPGNHIBFDJ);
		COPGNHIBFDJ.Clear();
	}

	public void BJCOKFPNDDF(Action<Dictionary<int, int>, HashSet<int>> FGNENDIPBHM)
	{
		if (GOCCBKNCCOH == null)
		{
			GOCCBKNCCOH = NNDNGNKGHKB.GMBACJEEACH<global::NPLPILHHFFD<Dictionary<int, int>, HashSet<int>>>();
		}
		GOCCBKNCCOH = global::NPLPILHHFFD<Dictionary<int, int>, HashSet<int>>.PFGINIDOEPH(GOCCBKNCCOH, FGNENDIPBHM);
	}

	public void NHHMLMMACDK(Action<int, int, int> FGNENDIPBHM)
	{
		if (PLKKMGDDGND != null)
		{
			PLKKMGDDGND = global::EDGIDBKDAHN<int, int, int>.LIPKFHHPDOF(PLKKMGDDGND, FGNENDIPBHM);
		}
	}

	public void MODJBIPIJDB(Action<int, int, int> FGNENDIPBHM)
	{
		if (PLKKMGDDGND == null)
		{
			PLKKMGDDGND = NNDNGNKGHKB.GMBACJEEACH<global::EDGIDBKDAHN<int, int, int>>();
		}
		PLKKMGDDGND = global::EDGIDBKDAHN<int, int, int>.PFGINIDOEPH(PLKKMGDDGND, FGNENDIPBHM);
	}

	public void OHJLNPCEIIM(Action<Dictionary<int, int>, HashSet<int>> FGNENDIPBHM)
	{
		if (GOCCBKNCCOH != null)
		{
			GOCCBKNCCOH = global::NPLPILHHFFD<Dictionary<int, int>, HashSet<int>>.LIPKFHHPDOF(GOCCBKNCCOH, FGNENDIPBHM);
		}
	}

	public override void NIJCKENBIHJ()
	{
		LPLGDGAKOGJ.Clear();
		FCJOBPPFALO.Clear();
		JPALHBKINPG.Clear();
		DENOHHHCDMK();
		if (PLKKMGDDGND != null)
		{
			PLKKMGDDGND.NIJCKENBIHJ();
			NNDNGNKGHKB.GBCNPCHKCBF(PLKKMGDDGND);
			PLKKMGDDGND = null;
		}
		COPGNHIBFDJ.Clear();
		if (GOCCBKNCCOH != null)
		{
			GOCCBKNCCOH.NIJCKENBIHJ();
			NNDNGNKGHKB.GBCNPCHKCBF(GOCCBKNCCOH);
			GOCCBKNCCOH = null;
		}
	}

	public void ONNBBEHONEN(DevelopProperty EFKLPICPEEE, int PFOFDJHFBLE)
	{
		this.HPBNKJPDKIC((int)EFKLPICPEEE, PFOFDJHFBLE);
	}
}
