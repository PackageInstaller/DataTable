using System;
using System.Collections.Generic;
using System.Reflection;

[DefaultMember("Item")]
public class HIJLJALPMEM
{
	private Dictionary<NIHDAEAFJCK, uint> LPLGDGAKOGJ = new Dictionary<NIHDAEAFJCK, uint>();

	private Dictionary<NIHDAEAFJCK, global::NPLPILHHFFD<uint, uint>> JPALHBKINPG = new Dictionary<NIHDAEAFJCK, global::NPLPILHHFFD<uint, uint>>();

	private global::EDGIDBKDAHN<NIHDAEAFJCK, uint, uint> BPJDDDEDNFI;

	// C# has no syntax for parameterized property 'BBIPLPPPFFN'.
	public uint JOKJKBCBJAG(NIHDAEAFJCK JJHIEGJDPCP)
	{
		LPLGDGAKOGJ.TryGetValue(JJHIEGJDPCP, out var value);
		return value;
	}

	public void HPBNKJPDKIC(NIHDAEAFJCK JJHIEGJDPCP, uint IMBDBDFDNLH)
	{
		if (LPLGDGAKOGJ.ContainsKey(JJHIEGJDPCP))
		{
			uint nHLLDNKMFMG = LPLGDGAKOGJ.get_Item(JJHIEGJDPCP);
			LPLGDGAKOGJ.set_Item(JJHIEGJDPCP, value);
			AIBANLGPMHI(JJHIEGJDPCP, nHLLDNKMFMG, value);
		}
		else
		{
			LPLGDGAKOGJ.Add(JJHIEGJDPCP, value);
			AIBANLGPMHI(JJHIEGJDPCP, 0u, value);
		}
	}

	public bool DIMELKHKKAG(NIHDAEAFJCK JJHIEGJDPCP, out uint IMBDBDFDNLH)
	{
		return LPLGDGAKOGJ.TryGetValue(JJHIEGJDPCP, out IMBDBDFDNLH);
	}

	public void MODICEEOPPK(NIHDAEAFJCK JJHIEGJDPCP, Action<uint, uint> FGNENDIPBHM)
	{
		if (JPALHBKINPG.TryGetValue(JJHIEGJDPCP, out var value))
		{
			value = global::NPLPILHHFFD<uint, uint>.LIPKFHHPDOF(value, FGNENDIPBHM);
		}
	}

	public void MODJBIPIJDB(Action<NIHDAEAFJCK, uint, uint> FGNENDIPBHM)
	{
		if (BPJDDDEDNFI == null)
		{
			BPJDDDEDNFI = NNDNGNKGHKB.GMBACJEEACH<global::EDGIDBKDAHN<NIHDAEAFJCK, uint, uint>>();
		}
		BPJDDDEDNFI = global::EDGIDBKDAHN<NIHDAEAFJCK, uint, uint>.PFGINIDOEPH(BPJDDDEDNFI, FGNENDIPBHM);
	}

	public void NHHMLMMACDK(Action<NIHDAEAFJCK, uint, uint> FGNENDIPBHM)
	{
		if (BPJDDDEDNFI != null)
		{
			BPJDDDEDNFI = global::EDGIDBKDAHN<NIHDAEAFJCK, uint, uint>.LIPKFHHPDOF(BPJDDDEDNFI, FGNENDIPBHM);
		}
	}

	public void BKLNOBHICGJ(NIHDAEAFJCK JJHIEGJDPCP, Action<uint, uint> FGNENDIPBHM)
	{
		if (!JPALHBKINPG.TryGetValue(JJHIEGJDPCP, out var value))
		{
			value = NNDNGNKGHKB.GMBACJEEACH<global::NPLPILHHFFD<uint, uint>>();
			JPALHBKINPG.Add(JJHIEGJDPCP, value);
		}
		value = global::NPLPILHHFFD<uint, uint>.PFGINIDOEPH(value, FGNENDIPBHM);
	}

	public bool KEMEPJCKFBB(NIHDAEAFJCK JJHIEGJDPCP)
	{
		return LPLGDGAKOGJ.ContainsKey(JJHIEGJDPCP);
	}

	private void AIBANLGPMHI(NIHDAEAFJCK JJHIEGJDPCP, uint NHLLDNKMFMG, uint JOCLPKEJGPM)
	{
		if (JPALHBKINPG.TryGetValue(JJHIEGJDPCP, out var value))
		{
			value.HEKHPDNAFMB(JOCLPKEJGPM, NHLLDNKMFMG);
		}
		BPJDDDEDNFI?.HEKHPDNAFMB(JJHIEGJDPCP, JOCLPKEJGPM, NHLLDNKMFMG);
	}
}
