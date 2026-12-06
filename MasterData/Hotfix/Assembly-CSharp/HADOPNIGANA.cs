using System.Collections.Generic;

public class HADOPNIGANA
{
	private Dictionary<uint, HashSet<BDMBBEEBBJP>> DBECLPIELGJ = new Dictionary<uint, HashSet<BDMBBEEBBJP>>(100);

	private Dictionary<BDMBBEEBBJP, uint> OCOOJGLLDKF = new Dictionary<BDMBBEEBBJP, uint>(100);

	private void GEBNHJNLBIO()
	{
		OCOOJGLLDKF.Clear();
		DBECLPIELGJ.Clear();
	}

	public HashSet<BDMBBEEBBJP> DHPAIKOJPDI(uint HBHJPAJAFIH)
	{
		if (DBECLPIELGJ.TryGetValue(HBHJPAJAFIH, out var value))
		{
			return value;
		}
		return null;
	}

	private void IHGOAHAHGIM(uint HBHJPAJAFIH, BDMBBEEBBJP LHNLBNABPBD)
	{
		HashSet<BDMBBEEBBJP> value = null;
		if (DBECLPIELGJ.TryGetValue(HBHJPAJAFIH, out value))
		{
			value.Remove(LHNLBNABPBD);
		}
	}

	private void FLJEKEDPPDP(uint HBHJPAJAFIH, BDMBBEEBBJP LHNLBNABPBD)
	{
		HashSet<BDMBBEEBBJP> value = null;
		if (!DBECLPIELGJ.TryGetValue(HBHJPAJAFIH, out value))
		{
			value = new HashSet<BDMBBEEBBJP>();
			DBECLPIELGJ.Add(HBHJPAJAFIH, value);
		}
		value.Add(LHNLBNABPBD);
	}

	public void DEMMLFPCBCM()
	{
	}

	public void AJIBGHMFJOM(BDMBBEEBBJP LHNLBNABPBD)
	{
		if (LHNLBNABPBD == null)
		{
			return;
		}
		bool flag = LHNLBNABPBD.NOKINELJHBP();
		NCNLJOAEJGK nCNLJOAEJGK = LHNLBNABPBD.COAJIAIFHLN.FHLDLJFHCML;
		if (nCNLJOAEJGK == null)
		{
			return;
		}
		uint num = OEOECJDKKGM.OOMJHFMKNCA(nCNLJOAEJGK.HMAFMFPMMAA, nCNLJOAEJGK.PDJKLHDPGMC);
		if (OCOOJGLLDKF.TryGetValue(LHNLBNABPBD, out var value))
		{
			if (flag)
			{
				OCOOJGLLDKF.Remove(LHNLBNABPBD);
				IHGOAHAHGIM(value, LHNLBNABPBD);
			}
			else if (value != num)
			{
				IHGOAHAHGIM(value, LHNLBNABPBD);
				OCOOJGLLDKF.set_Item(LHNLBNABPBD, num);
				FLJEKEDPPDP(num, LHNLBNABPBD);
			}
		}
		else
		{
			OCOOJGLLDKF.Add(LHNLBNABPBD, num);
			FLJEKEDPPDP(num, LHNLBNABPBD);
		}
	}
}
