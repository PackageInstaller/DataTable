using System;
using System.Collections.Generic;
using System.Globalization;

internal static class PBBHPMGGMMH
{
	public static bool JFFOOEIMHPH(int BLBAOLKJKLI)
	{
		if (BLBAOLKJKLI != 1 && BLBAOLKJKLI != 2 && BLBAOLKJKLI != 4 && BLBAOLKJKLI != 5)
		{
			return BLBAOLKJKLI == 6;
		}
		return true;
	}

	public static List<JCENIBEDNEP> LCDPGLOIAGK(IEnumerable<PCLOBKKPDMP> MFNJJJENIBH, Func<PCLOBKKPDMP, int, string> GJNKCAAEJAJ)
	{
		List<JCENIBEDNEP> list = NCNJMPAJEPD();
		if (MFNJJJENIBH == null)
		{
			return list;
		}
		Dictionary<int, PCLOBKKPDMP> dictionary = new Dictionary<int, PCLOBKKPDMP>();
		List<PCLOBKKPDMP> list2 = new List<PCLOBKKPDMP>();
		foreach (PCLOBKKPDMP item in MFNJJJENIBH)
		{
			if (item == null || !JFFOOEIMHPH(item.DDFILLABJKL))
			{
				continue;
			}
			PCLOBKKPDMP pCLOBKKPDMP = NGHJKHAILOH(item);
			pCLOBKKPDMP.KCPECHFCGDA = CKNGPJBCGJK(pCLOBKKPDMP, GJNKCAAEJAJ);
			if (pCLOBKKPDMP.DAMAFFHJCHG == 1)
			{
				JCENIBEDNEP jCENIBEDNEP = HKMKEJCKHDH(list, pCLOBKKPDMP.DDFILLABJKL);
				if (jCENIBEDNEP != null)
				{
					jCENIBEDNEP.LBPOADKAFHA.Add(pCLOBKKPDMP);
					dictionary.set_Item(pCLOBKKPDMP.EEIHHPDOLBF, pCLOBKKPDMP);
				}
			}
			else if (pCLOBKKPDMP.DAMAFFHJCHG == 2)
			{
				list2.Add(pCLOBKKPDMP);
			}
		}
		for (int i = 0; i < list2.Count; i++)
		{
			PCLOBKKPDMP pCLOBKKPDMP2 = list2.get_Item(i);
			if (dictionary.TryGetValue(pCLOBKKPDMP2.CIMJNDGGMHA, out var value) && value.DDFILLABJKL == pCLOBKKPDMP2.DDFILLABJKL)
			{
				value.LFGKKNMKONL.Add(pCLOBKKPDMP2);
			}
		}
		return list;
	}

	public static JCENIBEDNEP HKMKEJCKHDH(IList<JCENIBEDNEP> HGIHBCLMEKB, int BLBAOLKJKLI)
	{
		if (HGIHBCLMEKB == null)
		{
			return null;
		}
		for (int i = 0; i < HGIHBCLMEKB.Count; i++)
		{
			if (HGIHBCLMEKB.get_Item(i) != null && HGIHBCLMEKB.get_Item(i).DDFILLABJKL == BLBAOLKJKLI)
			{
				return HGIHBCLMEKB.get_Item(i);
			}
		}
		return null;
	}

	public static string CKNGPJBCGJK(PCLOBKKPDMP MBGNAOPMGKG, Func<PCLOBKKPDMP, int, string> GJNKCAAEJAJ)
	{
		if (MBGNAOPMGKG == null || MBGNAOPMGKG.OANCLJDIAAL.Count == 0 || GJNKCAAEJAJ == null)
		{
			return "--";
		}
		object[] array = new object[MBGNAOPMGKG.OANCLJDIAAL.Count];
		for (int i = 0; i < MBGNAOPMGKG.OANCLJDIAAL.Count; i++)
		{
			string text = GJNKCAAEJAJ(MBGNAOPMGKG, MBGNAOPMGKG.OANCLJDIAAL.get_Item(i));
			if (string.IsNullOrEmpty(text))
			{
				AJADJIHCDCN.GPBIMAKLPOK(MBGNAOPMGKG.EEIHHPDOLBF, MBGNAOPMGKG.OANCLJDIAAL.get_Item(i));
			}
			array[i] = (string.IsNullOrEmpty(text) ? "--" : text);
		}
		if (string.IsNullOrEmpty(MBGNAOPMGKG.PDLJODGBIBL))
		{
			return array[0].ToString();
		}
		try
		{
			return string.Format(CultureInfo.InvariantCulture, MBGNAOPMGKG.PDLJODGBIBL, array);
		}
		catch (FormatException)
		{
			return array[0].ToString();
		}
	}

	public static List<JCENIBEDNEP> NCNJMPAJEPD()
	{
		return new List<JCENIBEDNEP>
		{
			new JCENIBEDNEP
			{
				DDFILLABJKL = 1,
				MOLMKCBPIAH = IDJGLPLFDCA.GMBACJEEACH(2015003)
			},
			new JCENIBEDNEP
			{
				DDFILLABJKL = 2,
				MOLMKCBPIAH = IDJGLPLFDCA.GMBACJEEACH(2015004)
			},
			new JCENIBEDNEP
			{
				DDFILLABJKL = 4,
				MOLMKCBPIAH = IDJGLPLFDCA.GMBACJEEACH(2015006)
			},
			new JCENIBEDNEP
			{
				DDFILLABJKL = 5,
				MOLMKCBPIAH = IDJGLPLFDCA.GMBACJEEACH(2015007)
			},
			new JCENIBEDNEP
			{
				DDFILLABJKL = 6,
				MOLMKCBPIAH = IDJGLPLFDCA.GMBACJEEACH(2015008)
			}
		};
	}

	private static PCLOBKKPDMP NGHJKHAILOH(PCLOBKKPDMP CHBEHMCJIID)
	{
		PCLOBKKPDMP pCLOBKKPDMP = new PCLOBKKPDMP();
		pCLOBKKPDMP.EEIHHPDOLBF = CHBEHMCJIID.EEIHHPDOLBF;
		pCLOBKKPDMP.KDJCJGALJNF = CHBEHMCJIID.KDJCJGALJNF;
		pCLOBKKPDMP.DDFILLABJKL = CHBEHMCJIID.DDFILLABJKL;
		pCLOBKKPDMP.DAMAFFHJCHG = CHBEHMCJIID.DAMAFFHJCHG;
		pCLOBKKPDMP.CIMJNDGGMHA = CHBEHMCJIID.CIMJNDGGMHA;
		pCLOBKKPDMP.BHPCKKBDJKE = CHBEHMCJIID.BHPCKKBDJKE;
		pCLOBKKPDMP.CBKAMNBKFLA = CHBEHMCJIID.CBKAMNBKFLA;
		pCLOBKKPDMP.PDLJODGBIBL = CHBEHMCJIID.PDLJODGBIBL;
		pCLOBKKPDMP.OANCLJDIAAL.AddRange(CHBEHMCJIID.OANCLJDIAAL);
		return pCLOBKKPDMP;
	}
}
