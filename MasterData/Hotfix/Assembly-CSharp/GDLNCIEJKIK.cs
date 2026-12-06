using System.Collections.Generic;

public class GDLNCIEJKIK : EGDFHCLGNNK
{
	private readonly Dictionary<GKDPHOGMCGO, HashSet<uint>> HNCCMJLJBEA;

	private readonly List<GKDPHOGMCGO> BGPBBFMBPNF;

	private readonly HashSet<uint> AKCKFJKFEDA;

	public void HBODFJGNJLL(GKDPHOGMCGO LCHEENAAGGA)
	{
		if (!BGPBBFMBPNF.Contains(LCHEENAAGGA))
		{
			BGPBBFMBPNF.Add(LCHEENAAGGA);
		}
	}

	public bool DFHFHGPANKN(GKDPHOGMCGO LCHEENAAGGA, out HashSet<uint> FFEPINLCAOM)
	{
		if (HNCCMJLJBEA.TryGetValue(LCHEENAAGGA, out var value))
		{
			FFEPINLCAOM = value;
			return true;
		}
		FFEPINLCAOM = null;
		return false;
	}

	public void INAFBJKNNGD(PNKPLPEDDHN FEEFMPNHIOM)
	{
		if (!HNCCMJLJBEA.TryGetValue(FEEFMPNHIOM.JMPIFFCAGBG, out var value))
		{
			value = new HashSet<uint>();
			HNCCMJLJBEA.Add(FEEFMPNHIOM.JMPIFFCAGBG, value);
		}
		value.Add(FEEFMPNHIOM.JEGDCFPBLEN);
	}

	public bool PLKLJKOCDHE(GKDPHOGMCGO LCHEENAAGGA)
	{
		return BGPBBFMBPNF?.Contains(LCHEENAAGGA) ?? false;
	}

	public void PBIKBBJPBDP()
	{
		BGPBBFMBPNF?.Clear();
	}

	public void ICFFGFNHNJE(GKDPHOGMCGO LCHEENAAGGA)
	{
		BGPBBFMBPNF?.Remove(LCHEENAAGGA);
	}

	public override void NIJCKENBIHJ()
	{
		HNCCMJLJBEA.Clear();
		BGPBBFMBPNF.Clear();
		AKCKFJKFEDA.Clear();
	}

	public void AAIGGAKPBDF(PNKPLPEDDHN FEEFMPNHIOM)
	{
		if (HNCCMJLJBEA.TryGetValue(FEEFMPNHIOM.JMPIFFCAGBG, out var value))
		{
			value.Remove(FEEFMPNHIOM.JEGDCFPBLEN);
		}
	}

	public GDLNCIEJKIK()
	{
		HNCCMJLJBEA = new Dictionary<GKDPHOGMCGO, HashSet<uint>>();
		BGPBBFMBPNF = new List<GKDPHOGMCGO>();
		AKCKFJKFEDA = new HashSet<uint>();
	}

	public override void GGMBBFPLMHH()
	{
	}
}
