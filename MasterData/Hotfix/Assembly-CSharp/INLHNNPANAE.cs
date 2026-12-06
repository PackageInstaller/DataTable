using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

public class INLHNNPANAE
{
	private const float NDLCFKIAECI = 100f;

	private const uint CGPHEIMFFGK = 76u;

	private GHCJGELIJML MOBCOKBIOAK(HADMJIALLOH OHOBGIGFMNL)
	{
		if (OHOBGIGFMNL == null)
		{
			return null;
		}
		HashSet<uint> oJADPOLGMML = new HashSet<uint>();
		List<BAFGDOHJGHK> oIEFDEOAMKF = JEABAANBIBE(OHOBGIGFMNL, oJADPOLGMML);
		List<List<BAFGDOHJGHK>> nPBPEOPNIEN = DFOOFFHGAGO(OHOBGIGFMNL, oJADPOLGMML);
		return new GHCJGELIJML(OHOBGIGFMNL.IHCHOJFOAAJ, (KLHLNPFLBCH)OHOBGIGFMNL.PAPJDGEPNMB, OHOBGIGFMNL.LOFOELMBDBM?.EFBNCCHMFCE ?? string.Empty, OHOBGIGFMNL.BFMLOLHOLPC?.EFBNCCHMFCE ?? string.Empty, OHOBGIGFMNL.AOOPGMPEJHF, OHOBGIGFMNL.MLBONCLPFGJ, OHOBGIGFMNL.AOOPGMPEJHF, OHOBGIGFMNL.HHMAEAELOEM, OHOBGIGFMNL.MHIHDFKKCHA, OHOBGIGFMNL.OONHIKJGODG == 1, NNNHPCGMMLM(OHOBGIGFMNL), MDBPBBKHOLE(OHOBGIGFMNL), oIEFDEOAMKF, nPBPEOPNIEN, FGEIMIDIADG(OHOBGIGFMNL), NPPEJADIIGG(OHOBGIGFMNL));
	}

	private float KFIJBFMDLMC(string IMBDBDFDNLH)
	{
		if (float.TryParse(IMBDBDFDNLH, NumberStyles.Float, CultureInfo.InvariantCulture, out var result))
		{
			return result;
		}
		float.TryParse(IMBDBDFDNLH, out result);
		return result;
	}

	private static void ALBHAFBOLED(uint JIIPEPEMJPO, uint MDGKPNMCALN, string MOCNOCHBIGD)
	{
	}

	private List<BAFGDOHJGHK> JEABAANBIBE(HADMJIALLOH OHOBGIGFMNL, HashSet<uint> OJADPOLGMML)
	{
		List<BAFGDOHJGHK> list = new List<BAFGDOHJGHK>();
		if (OHOBGIGFMNL.EOEGAAFJLHM == null)
		{
			return list;
		}
		for (int i = 0; i < OHOBGIGFMNL.EOEGAAFJLHM.Count; i++)
		{
			uint num = OHOBGIGFMNL.EOEGAAFJLHM[i];
			if (OJADPOLGMML.Add(num))
			{
				BAFGDOHJGHK bAFGDOHJGHK = JDKFHGHAFPE(num);
				if (bAFGDOHJGHK != null)
				{
					list.Add(bAFGDOHJGHK);
				}
			}
		}
		return list;
	}

	private List<List<BAFGDOHJGHK>> DFOOFFHGAGO(HADMJIALLOH OHOBGIGFMNL, HashSet<uint> OJADPOLGMML)
	{
		List<List<BAFGDOHJGHK>> list = new List<List<BAFGDOHJGHK>>();
		if (OHOBGIGFMNL.NHAGDDEJDLL == null)
		{
			return list;
		}
		for (int i = 0; i < OHOBGIGFMNL.NHAGDDEJDLL.Count; i++)
		{
			List<BAFGDOHJGHK> list2 = new List<BAFGDOHJGHK>();
			List<uint> list3 = DPHCBIGFEIF(OHOBGIGFMNL.IHCHOJFOAAJ, OHOBGIGFMNL.NHAGDDEJDLL[i]);
			for (int j = 0; j < list3.Count; j++)
			{
				uint num = list3.get_Item(j);
				if (!OJADPOLGMML.Add(num))
				{
					ALBHAFBOLED(OHOBGIGFMNL.IHCHOJFOAAJ, num, "duplicate target");
					continue;
				}
				BAFGDOHJGHK bAFGDOHJGHK = JDKFHGHAFPE(num);
				if (bAFGDOHJGHK == null)
				{
					ALBHAFBOLED(OHOBGIGFMNL.IHCHOJFOAAJ, num, "target config not found");
				}
				else
				{
					list2.Add(bAFGDOHJGHK);
				}
			}
			if (list2.Count > 0)
			{
				list.Add(list2);
			}
		}
		return list;
	}

	private List<IKGHFAOKOCG> JIMOGJLNCJF(IEnumerable<uint> BPCJAPCGBNI)
	{
		List<IKGHFAOKOCG> list = new List<IKGHFAOKOCG>();
		if (BPCJAPCGBNI == null)
		{
			return list;
		}
		HashSet<uint> hashSet = new HashSet<uint>();
		foreach (uint item in BPCJAPCGBNI)
		{
			if (item != 0 && hashSet.Add(item))
			{
				IKGHFAOKOCG iKGHFAOKOCG = NKDNGLICIAD(item);
				if (iKGHFAOKOCG != null)
				{
					list.Add(iKGHFAOKOCG);
				}
			}
		}
		return list;
	}

	private IKGHFAOKOCG NKDNGLICIAD(uint FLAGOKDGNPL)
	{
		if (FLAGOKDGNPL == 0)
		{
			return null;
		}
		CHICGOEJHIL dataById = LKPKEOCIFAI.ACGFDCAHBIE.GetDataById(FLAGOKDGNPL);
		if (dataById == null)
		{
			return null;
		}
		return new IKGHFAOKOCG(dataById.IHCHOJFOAAJ, dataById.PAPJDGEPNMB, dataById.BGHNGDJOPPC, dataById.MLFAICGELIL, dataById.MOJFFFDCIOM, dataById.BJLEOIPFPBO);
	}

	private List<NIDANONEAAM> FGEIMIDIADG(HADMJIALLOH OHOBGIGFMNL)
	{
		List<NIDANONEAAM> list = new List<NIDANONEAAM>();
		if (OHOBGIGFMNL.EBCBACLDIMF == null)
		{
			return list;
		}
		for (int i = 0; i < OHOBGIGFMNL.EBCBACLDIMF.OMLJOLDNBOE.Count && i < OHOBGIGFMNL.EBCBACLDIMF.DNKINNAGKKE.Count; i++)
		{
			list.Add(new NIDANONEAAM(OHOBGIGFMNL.EBCBACLDIMF.OMLJOLDNBOE[i], OHOBGIGFMNL.EBCBACLDIMF.DNKINNAGKKE[i]));
		}
		return list;
	}

	private List<LCNFGBJJLLC> NPPEJADIIGG(HADMJIALLOH OHOBGIGFMNL)
	{
		List<LCNFGBJJLLC> list = new List<LCNFGBJJLLC>();
		if (string.IsNullOrWhiteSpace(OHOBGIGFMNL.KFFGMIMOKLG))
		{
			return list;
		}
		string[] array = OHOBGIGFMNL.KFFGMIMOKLG.Split(',');
		for (int i = 0; i < array.Length; i++)
		{
			string text = array[i]?.Trim();
			string[] array2 = text?.Split(':');
			if (array2 == null || array2.Length != 3 || !uint.TryParse(array2[0], out var result) || !uint.TryParse(array2[1], out var result2) || !uint.TryParse(array2[2], out var result3) || result == 0 || result2 == 0 || result3 == 0)
			{
				NJEEMOAJHDJ(OHOBGIGFMNL.IHCHOJFOAAJ, text);
			}
			else if (LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(result2) == null)
			{
				NJEEMOAJHDJ(OHOBGIGFMNL.IHCHOJFOAAJ, text);
			}
			else
			{
				list.Add(new LCNFGBJJLLC(result, result2, result3));
			}
		}
		return list;
	}

	public List<GHCJGELIJML> CPMDJOJFPHK()
	{
		List<GHCJGELIJML> list = new List<GHCJGELIJML>();
		LKPKEOCIFAI.KJPEADEJLAH.ForcePreLoadAll();
		LKPKEOCIFAI.AALLPHFMKFE.ForcePreLoadAll();
		LKPKEOCIFAI.ACGFDCAHBIE.ForcePreLoadAll();
		List<HADMJIALLOH> list2 = LKPKEOCIFAI.KJPEADEJLAH.GetList();
		if (list2 == null)
		{
			return list;
		}
		for (int i = 0; i < list2.Count; i++)
		{
			GHCJGELIJML gHCJGELIJML = MOBCOKBIOAK(list2.get_Item(i));
			if (gHCJGELIJML != null)
			{
				list.Add(gHCJGELIJML);
			}
		}
		return list;
	}

	private POLFKFKIBFK GPNMDDIEKKI(uint FLAGOKDGNPL)
	{
		OMIONEBGOJB dataById = LKPKEOCIFAI.DPDEIFLOINK.GetDataById(FLAGOKDGNPL);
		if (dataById == null)
		{
			return new POLFKFKIBFK(FLAGOKDGNPL, MKHGICGKFKH.None, 1, new List<int> { 0 }, new List<int> { 1 }, new List<int> { 0 }, new List<int> { 0 });
		}
		return new POLFKFKIBFK(dataById.IHCHOJFOAAJ, dataById.PAPJDGEPNMB, dataById.CCFNJIAIHMB, new List<int>(dataById.BGHNGDJOPPC), new List<int>(dataById.MLFAICGELIL), new List<int>(dataById.MOJFFFDCIOM), new List<int>(dataById.BJLEOIPFPBO), dataById.GDOIMPJOAPF);
	}

	private static void NJEEMOAJHDJ(uint JIIPEPEMJPO, string AKOPIEPIMGE)
	{
	}

	public INLHNNPANAE()
	{
		//IL_0003: Invalid comparison between Unknown and I
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	private List<uint> NNNHPCGMMLM(HADMJIALLOH OHOBGIGFMNL)
	{
		List<uint> list = new List<uint>();
		for (int i = 0; i < OHOBGIGFMNL.ALDHODIFIEJ.Count; i++)
		{
			list.Add(OHOBGIGFMNL.ALDHODIFIEJ[i]);
		}
		return list;
	}

	internal static Vector2 GCBKOBPLCNM(uint LMHEDIJCOJE, string IMBDBDFDNLH)
	{
		if (string.IsNullOrWhiteSpace(IMBDBDFDNLH))
		{
			return Vector2.zero;
		}
		int num = LMHEDIJCOJE switch
		{
			2u => 2, 
			1u => 1, 
			_ => 0, 
		};
		string[] array = IMBDBDFDNLH.Split(',');
		if (num == 0 || array.Length != num)
		{
			return Vector2.zero;
		}
		Vector2 zero = Vector2.zero;
		for (int i = 0; i < num; i++)
		{
			if (!float.TryParse(array[i], NumberStyles.Float, CultureInfo.InvariantCulture, out var result) || float.IsNaN(result) || float.IsInfinity(result) || result <= 0f)
			{
				return Vector2.zero;
			}
			zero.set_Item(i, result / 100f);
		}
		return zero;
	}

	private BAFGDOHJGHK JDKFHGHAFPE(uint MDGKPNMCALN)
	{
		AOKOAENIODH dataById = LKPKEOCIFAI.NEEDPLDMGCG.GetDataById(MDGKPNMCALN);
		if (dataById == null)
		{
			return null;
		}
		POLFKFKIBFK fJPEDDJOIPP = GPNMDDIEKKI(dataById.LOAHMCHNFJN);
		List<IKGHFAOKOCG> jNCOAEFKIDO = JIMOGJLNCJF(dataById.CPLLCMOCKMI);
		return new BAFGDOHJGHK(dataById.PBCFNHDFBKI, dataById.NJMEEHFJBDF?.EFBNCCHMFCE ?? string.Empty, dataById.BKKAPDGPHJN, dataById.AKLDKDNDKIP, BBBJDMAEDJH(dataById.AIKOEBEIHPM), dataById.DFCKEGLOKNN, NHLMLJLOPLM(dataById.DFCKEGLOKNN, dataById.HALLANOGNDC), fJPEDDJOIPP, jNCOAEFKIDO, dataById.PBIPMMHIDBI == 1, new List<uint>(dataById.KCKIAJDCBPA), new List<uint>(dataById.GADFCKHHHOE), dataById.IEPJMIFCGBD, GCBKOBPLCNM(dataById.DFCKEGLOKNN, dataById.LJBNJKCNDOM));
	}

	private static List<uint> DPHCBIGFEIF(uint JIIPEPEMJPO, string IMBDBDFDNLH)
	{
		List<uint> list = new List<uint>();
		if (string.IsNullOrWhiteSpace(IMBDBDFDNLH))
		{
			return list;
		}
		string[] array = IMBDBDFDNLH.Split(',');
		for (int i = 0; i < array.Length; i++)
		{
			if (uint.TryParse(array[i].Trim(), NumberStyles.None, CultureInfo.InvariantCulture, out var result) && result != 0)
			{
				list.Add(result);
			}
		}
		return list;
	}

	private Vector2 NHLMLJLOPLM(uint LMHEDIJCOJE, string IMBDBDFDNLH)
	{
		if (string.IsNullOrEmpty(IMBDBDFDNLH))
		{
			return Vector2.zero;
		}
		string[] array = IMBDBDFDNLH.Split(',');
		switch (LMHEDIJCOJE)
		{
		case 1u:
		{
			float num3 = KFIJBFMDLMC(array[0]) / 100f;
			if (!(num3 > 0f))
			{
				return Vector2.zero;
			}
			return new Vector2(num3, 0f);
		}
		case 2u:
		{
			if (array.Length < 2)
			{
				return Vector2.zero;
			}
			float num = KFIJBFMDLMC(array[0]) / 100f;
			float num2 = KFIJBFMDLMC(array[1]) / 100f;
			if (!(num > 0f) || !(num2 > 0f))
			{
				return Vector2.zero;
			}
			return new Vector2(num, num2);
		}
		default:
			return Vector2.zero;
		}
	}

	private List<OILMGFLEBNC> MDBPBBKHOLE(HADMJIALLOH OHOBGIGFMNL)
	{
		List<OILMGFLEBNC> list = new List<OILMGFLEBNC>();
		if (OHOBGIGFMNL.GEOGHOODCKP == null)
		{
			return list;
		}
		for (int i = 0; i < OHOBGIGFMNL.GEOGHOODCKP.Count; i++)
		{
			uint num = OHOBGIGFMNL.GEOGHOODCKP[i];
			if (num != 0 && num != 76)
			{
				IMNBKECFGEE dataById = LKPKEOCIFAI.AALLPHFMKFE.GetDataById(num);
				if (dataById == null)
				{
					list.Add(new OILMGFLEBNC(num, KNILGICBDAN.None, null, null, null, null));
				}
				else
				{
					list.Add(new OILMGFLEBNC(dataById.IHCHOJFOAAJ, (KNILGICBDAN)dataById.PAPJDGEPNMB, dataById.BGHNGDJOPPC, dataById.MLFAICGELIL, dataById.MOJFFFDCIOM, dataById.BJLEOIPFPBO));
				}
			}
		}
		return list;
	}

	private Vector3? BBBJDMAEDJH(string IMBDBDFDNLH)
	{
		if (string.IsNullOrWhiteSpace(IMBDBDFDNLH))
		{
			return null;
		}
		string[] array = IMBDBDFDNLH.Split(',');
		if (array.Length != 3 || !float.TryParse(array[0], NumberStyles.Float, CultureInfo.InvariantCulture, out var result) || !float.TryParse(array[1], NumberStyles.Float, CultureInfo.InvariantCulture, out var result2) || !float.TryParse(array[2], NumberStyles.Float, CultureInfo.InvariantCulture, out var result3) || float.IsNaN(result) || float.IsInfinity(result) || float.IsNaN(result2) || float.IsInfinity(result2) || float.IsNaN(result3) || float.IsInfinity(result3))
		{
			return null;
		}
		return new Vector3(result / 100f, result2 / 100f, result3 / 100f);
	}
}
