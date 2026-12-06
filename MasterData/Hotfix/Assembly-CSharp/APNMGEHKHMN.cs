using System.Collections.Generic;

public sealed class APNMGEHKHMN
{
	private readonly Dictionary<uint, CCGPGODDNDF> IFKLGJPBMOM = new Dictionary<uint, CCGPGODDNDF>();

	public bool HBADCEFODGB(CCGPGODDNDF NANICIJNHKA)
	{
		if (NANICIJNHKA == null || NANICIJNHKA.DECAHODEMEC == 0)
		{
			return false;
		}
		if (IFKLGJPBMOM.ContainsKey(NANICIJNHKA.DECAHODEMEC))
		{
			return false;
		}
		IFKLGJPBMOM.Add(NANICIJNHKA.DECAHODEMEC, NANICIJNHKA);
		return true;
	}

	public bool GNCHLMIOCBK(uint BELEJMIPJMO)
	{
		return IFKLGJPBMOM.Remove(BELEJMIPJMO);
	}

	public void BAOJKEHNGCB(List<CCGPGODDNDF> JNPKKNPHAOK)
	{
		if (JNPKKNPHAOK == null)
		{
			return;
		}
		JNPKKNPHAOK.Clear();
		foreach (CCGPGODDNDF value in IFKLGJPBMOM.Values)
		{
			JNPKKNPHAOK.Add(value);
		}
	}

	public bool EJFKOLNJNDA(uint BELEJMIPJMO, out CCGPGODDNDF NANICIJNHKA)
	{
		return IFKLGJPBMOM.TryGetValue(BELEJMIPJMO, out NANICIJNHKA);
	}

	public List<CCGPGODDNDF> MJBDNLBMIKG()
	{
		return new List<CCGPGODDNDF>(IFKLGJPBMOM.Values);
	}

	public void NIJCKENBIHJ()
	{
		IFKLGJPBMOM.Clear();
	}
}
