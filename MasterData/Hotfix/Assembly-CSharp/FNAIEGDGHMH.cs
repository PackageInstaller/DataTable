using System.Collections.Generic;

public class FNAIEGDGHMH : MHENBDMLMAE
{
	public StageSide ABJMHMEFHOE;

	private Dictionary<long, OFDDNOLPMMG> MPMMMFBBCOE = new Dictionary<long, OFDDNOLPMMG>();

	private global::CBJBMMNFNCJ<OFDDNOLPMMG> EOPBEKNJCFI = new global::CBJBMMNFNCJ<OFDDNOLPMMG>(8);

	public IReadOnlyDictionary<long, OFDDNOLPMMG> GIPAJBKHLEA => MPMMMFBBCOE;

	public long PBHPLHGENHL(long IHCHOJFOAAJ)
	{
		if (!MPMMMFBBCOE.TryGetValue(IHCHOJFOAAJ, out var value))
		{
			return 0L;
		}
		return value.KHCPNIKBHAL;
	}

	public void Clear()
	{
		ABJMHMEFHOE = StageSide.NAN;
		foreach (KeyValuePair<long, OFDDNOLPMMG> item in MPMMMFBBCOE)
		{
			EOPBEKNJCFI.GCOIBHGFMOC(item.Value);
		}
		MPMMMFBBCOE.Clear();
	}

	public void CFAGEAGKLIM(CCNAJFDBDHA JDMBIDKGKDE)
	{
		if (!MPMMMFBBCOE.ContainsKey(JDMBIDKGKDE.HDNOFLPMLOE))
		{
			OFDDNOLPMMG oFDDNOLPMMG = EOPBEKNJCFI.KIOMHMGBHLJ();
			oFDDNOLPMMG.CFAGEAGKLIM(JDMBIDKGKDE);
			MPMMMFBBCOE.Add(JDMBIDKGKDE.HDNOFLPMLOE, oFDDNOLPMMG);
		}
		else
		{
			MPMMMFBBCOE.get_Item(JDMBIDKGKDE.HDNOFLPMLOE).CFAGEAGKLIM(JDMBIDKGKDE);
		}
	}
}
