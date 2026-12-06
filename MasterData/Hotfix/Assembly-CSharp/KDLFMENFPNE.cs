using System;
using System.Collections.Generic;
using System.Reflection;

[DefaultMember("Item")]
public abstract class KDLFMENFPNE<TKey, TValue>
{
	protected Dictionary<TKey, TValue> LPLGDGAKOGJ = new Dictionary<TKey, TValue>(8);

	protected HashSet<TKey> FCJOBPPFALO = new HashSet<TKey>();

	protected Dictionary<TKey, global::NPLPILHHFFD<TValue, TValue>> JPALHBKINPG;

	// C# has no syntax for parameterized property 'BBIPLPPPFFN'.
	public TValue JOKJKBCBJAG(TKey JJHIEGJDPCP)
	{
		if (FCJOBPPFALO.Contains(JJHIEGJDPCP))
		{
			return LPLGDGAKOGJ.get_Item(JJHIEGJDPCP);
		}
		return default;
	}

	public void HPBNKJPDKIC(TKey JJHIEGJDPCP, TValue IMBDBDFDNLH)
	{
		if (LPLGDGAKOGJ.ContainsKey(JJHIEGJDPCP))
		{
			TValue nHLLDNKMFMG = LPLGDGAKOGJ.get_Item(JJHIEGJDPCP);
			LPLGDGAKOGJ.set_Item(JJHIEGJDPCP, value);
			AIBANLGPMHI(JJHIEGJDPCP, nHLLDNKMFMG, value);
		}
		else
		{
			LPLGDGAKOGJ.Add(JJHIEGJDPCP, value);
			FCJOBPPFALO.Add(JJHIEGJDPCP);
			AIBANLGPMHI(JJHIEGJDPCP, default, value);
		}
	}

	protected void AIBANLGPMHI(TKey JJHIEGJDPCP, TValue NHLLDNKMFMG, TValue JOCLPKEJGPM)
	{
		if (JPALHBKINPG != null && JPALHBKINPG.TryGetValue(JJHIEGJDPCP, out var value))
		{
			value.HEKHPDNAFMB(JOCLPKEJGPM, NHLLDNKMFMG);
		}
	}

	public void BKLNOBHICGJ(TKey JJHIEGJDPCP, Action<TValue, TValue> FGNENDIPBHM)
	{
		if (JPALHBKINPG == null)
		{
			JPALHBKINPG = new Dictionary<TKey, global::NPLPILHHFFD<TValue, TValue>>(8);
		}
		if (!JPALHBKINPG.TryGetValue(JJHIEGJDPCP, out var value))
		{
			value = new global::NPLPILHHFFD<TValue, TValue>();
			JPALHBKINPG.Add(JJHIEGJDPCP, value);
		}
		value = global::NPLPILHHFFD<TValue, TValue>.PFGINIDOEPH(value, FGNENDIPBHM);
	}

	public void GGMBBFPLMHH()
	{
		LPLGDGAKOGJ.Clear();
		FCJOBPPFALO.Clear();
		if (JPALHBKINPG != null)
		{
			JPALHBKINPG.Clear();
		}
	}

	public void MODICEEOPPK(TKey JJHIEGJDPCP, Action<TValue, TValue> FGNENDIPBHM)
	{
		if (JPALHBKINPG != null && JPALHBKINPG.TryGetValue(JJHIEGJDPCP, out var value))
		{
			value = global::NPLPILHHFFD<TValue, TValue>.LIPKFHHPDOF(value, FGNENDIPBHM);
		}
	}

	public void GCOIBHGFMOC()
	{
		GGMBBFPLMHH();
		LPLGDGAKOGJ = null;
		FCJOBPPFALO = null;
		JPALHBKINPG = null;
	}
}
