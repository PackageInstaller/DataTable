using System.Collections.Generic;
using Unity.Mathematics;

public class FBIBNLIJJMG
{
	public int PAPJDGEPNMB;

	private Dictionary<uint, Dictionary<ulong, FOBLDKDDFDH>> EDFEJHLJJDE = new Dictionary<uint, Dictionary<ulong, FOBLDKDDFDH>>();

	private Dictionary<uint, uint> CFJMALFEJAG = new Dictionary<uint, uint>();

	public FBIBNLIJJMG(int DPHKIJKNJMH)
	{
		PAPJDGEPNMB = DPHKIJKNJMH;
	}

	public void COLDJCAAFOG(FOBLDKDDFDH OIAPNLFMIFI)
	{
		Dictionary<ulong, FOBLDKDDFDH> value = null;
		if (!EDFEJHLJJDE.TryGetValue(OIAPNLFMIFI.DOIGOCDGIPI, out value))
		{
			value = new Dictionary<ulong, FOBLDKDDFDH>();
			EDFEJHLJJDE.Add(OIAPNLFMIFI.DOIGOCDGIPI, value);
		}
		int num = 0;
		FOBLDKDDFDH value2 = null;
		ulong key = FJBMEHKALKE(OIAPNLFMIFI);
		if (!value.TryGetValue(key, out value2))
		{
			num = (int)OIAPNLFMIFI.INBEPFFJIJG;
			value.Add(key, OIAPNLFMIFI);
		}
		else
		{
			num = (int)(OIAPNLFMIFI.INBEPFFJIJG - value2.INBEPFFJIJG);
			value.set_Item(key, OIAPNLFMIFI);
		}
		if (!CFJMALFEJAG.ContainsKey(OIAPNLFMIFI.DOIGOCDGIPI))
		{
			CFJMALFEJAG.Add(OIAPNLFMIFI.DOIGOCDGIPI, (uint)num);
			return;
		}
		CFJMALFEJAG.get_Item(OIAPNLFMIFI.DOIGOCDGIPI);
		CFJMALFEJAG.set_Item(OIAPNLFMIFI.DOIGOCDGIPI, (uint)math.max(0L, CFJMALFEJAG.get_Item(OIAPNLFMIFI.DOIGOCDGIPI) + num));
		CFJMALFEJAG.get_Item(OIAPNLFMIFI.DOIGOCDGIPI);
	}

	public uint LNACOANGAAM(uint KOKKEMABOMA)
	{
		CFJMALFEJAG.TryGetValue(KOKKEMABOMA, out var value);
		return value;
	}

	public void BPHECINOEEH(ulong IHCHOJFOAAJ, uint CNAFOMFMBOJ)
	{
		if (EDFEJHLJJDE.TryGetValue(CNAFOMFMBOJ, out var value) && value.TryGetValue(IHCHOJFOAAJ, out var value2))
		{
			CFJMALFEJAG.get_Item(CNAFOMFMBOJ) -= value2.INBEPFFJIJG;
			value2.CBHNBBGNINH(0u);
		}
	}

	public void NIJCKENBIHJ()
	{
		EDFEJHLJJDE.Clear();
		CFJMALFEJAG.Clear();
	}

	public static ulong FJBMEHKALKE(FOBLDKDDFDH OIAPNLFMIFI)
	{
		ulong result = 0uL;
		if (OIAPNLFMIFI == null)
		{
			return result;
		}
		if (OIAPNLFMIFI.AJDEIELLOLG)
		{
			return OIAPNLFMIFI.NJPMDAPHGNJ;
		}
		return OIAPNLFMIFI.DOIGOCDGIPI;
	}
}
