using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public class LAECKNOHJKC : PFBMJGNNMAN
{
	private Dictionary<uint, OHBIOIAAMIP> HGDHJNCKMIL = new Dictionary<uint, OHBIOIAAMIP>();

	private List<OHBIOIAAMIP> DFCODANOPBG = new List<OHBIOIAAMIP>();

	private const int GAPAODDIKHO = 10;

	private int HNCEPIAHCIG;

	private ObjectPool<OHBIOIAAMIP> IKOBKEEIBNN;

	public override void FLEEKHBILKG()
	{
		HGDHJNCKMIL.Clear();
		DFCODANOPBG.Clear();
		HNCEPIAHCIG = 0;
		IKOBKEEIBNN = new ObjectPool<OHBIOIAAMIP>(OHBIOIAAMIP.ILLFODIJPML, OHBIOIAAMIP.DGJAIFIAEKB, collectionCheck: true, OHBIOIAAMIP.DGNEGPKKAHF);
	}

	public void FJDFEFCMCGA(uint EJBJBIGCNKB)
	{
		if (HGDHJNCKMIL.TryGetValue(EJBJBIGCNKB, out var value))
		{
			IKOBKEEIBNN.Release(value);
			HGDHJNCKMIL.Remove(EJBJBIGCNKB);
			DFCODANOPBG.Remove(value);
		}
	}

	public void MKENONFJONN(BDMBBEEBBJP LHNLBNABPBD, IELNCFDLIPB GBIBNCCCLLH)
	{
		if (LHNLBNABPBD != null && !HGDHJNCKMIL.ContainsKey(LHNLBNABPBD.JIKEGFMPGMP))
		{
			OHBIOIAAMIP oHBIOIAAMIP = IKOBKEEIBNN.Get();
			oHBIOIAAMIP.LDMFAIPFPJA(LHNLBNABPBD, GBIBNCCCLLH);
			HGDHJNCKMIL.set_Item(LHNLBNABPBD.JIKEGFMPGMP, oHBIOIAAMIP);
			DFCODANOPBG.Add(oHBIOIAAMIP);
		}
	}

	public override void LKOLLIOIEBI(float PHLIBECGKMO)
	{
		int hNCEPIAHCIG = HNCEPIAHCIG;
		int num = Mathf.Min(hNCEPIAHCIG + 10, DFCODANOPBG.Count);
		for (int i = hNCEPIAHCIG; i < num; i++)
		{
			DFCODANOPBG.get_Item(i).Update();
		}
		HNCEPIAHCIG = ((num < DFCODANOPBG.Count) ? num : 0);
	}

	public override void NICOKPIEMHN()
	{
		foreach (OHBIOIAAMIP value in HGDHJNCKMIL.Values)
		{
			value.BGEOHDGJPOC();
			IKOBKEEIBNN.Release(value);
		}
		HGDHJNCKMIL.Clear();
		DFCODANOPBG.Clear();
	}

	public override void GHPCAEGMIMN()
	{
	}
}
