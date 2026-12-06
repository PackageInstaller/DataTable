using System.Collections.Generic;

internal static class EHPIJCNEFDF
{
	public static DMKADGNKAHF BBPEDPOAMGE(uint GLMHFKJLMDP, uint INJCHNFONDA, long DKNCLPFNBIN)
	{
		FALEJFKFJAB fALEJFKFJAB = NBIGHOPNEMG.HJDOGMMOIGF;
		if (fALEJFKFJAB == null || DKNCLPFNBIN <= 0 || GLMHFKJLMDP == 0 || !fALEJFKFJAB.BGHMKINCFNF.TryGetValue(GLMHFKJLMDP, out var value))
		{
			return null;
		}
		NJEDNGHNLKB nJEDNGHNLKB = value?.GOIGHHDIENL?.PABGLILHIAN();
		if (nJEDNGHNLKB == null || nJEDNGHNLKB.LPPNHNIELOA != INJCHNFONDA || nJEDNGHNLKB.MEGFONCMLPG != (ulong)DKNCLPFNBIN)
		{
			return null;
		}
		NOIBENINIII nOIBENINIII = DMAIBPDOCDD.NCNAIGCOEIB?.GFNAAIIAOCK?.AGKLHECLKBL;
		if (fALEJFKFJAB.NJPHIOHJBJJ == GLMHFKJLMDP && nOIBENINIII?.MFIOGNJJLCB != null && value.GOIGHHDIENL.CAPOIBMIJAF != null && nOIBENINIII.GOOJKACKHMK?.CHDAKFFBBOA == value.GOIGHHDIENL.CAPOIBMIJAF.HHCCPINIOMA)
		{
			return nOIBENINIII.MFIOGNJJLCB;
		}
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		ADKGHNILDJD aDKGHNILDJD = DMAIBPDOCDD.NCNAIGCOEIB?.JMGPPEECDGE;
		if (aDKGHNILDJD != null)
		{
			LKPKEOCIFAI.JOADBBHMNJO.ForcePreLoadAll();
			foreach (HEOKCNMKBJH item in LKPKEOCIFAI.JOADBBHMNJO.GetList())
			{
				if (aDKGHNILDJD.IKFCPMJMFGO((int)item.IHCHOJFOAAJ, out var IMBDBDFDNLH))
				{
					dictionary.set_Item((int)item.IHCHOJFOAAJ, IMBDBDFDNLH);
				}
			}
		}
		return DMOFDKLKDNC(value.GGIPJPMBKJM, dictionary);
	}

	internal static DMKADGNKAHF DMOFDKLKDNC(IReadOnlyDictionary<int, int> EFADGFJLCPP, IReadOnlyDictionary<int, int> PJDEJLFGAHH)
	{
		DMKADGNKAHF dMKADGNKAHF = new DMKADGNKAHF();
		if (EFADGFJLCPP != null)
		{
			foreach (KeyValuePair<int, int> item in EFADGFJLCPP)
			{
				dMKADGNKAHF.FADGANKEPKE(item.Key, item.Value);
			}
		}
		if (PJDEJLFGAHH != null)
		{
			foreach (KeyValuePair<int, int> item2 in PJDEJLFGAHH)
			{
				dMKADGNKAHF.FADGANKEPKE(item2.Key, item2.Value);
			}
		}
		return dMKADGNKAHF;
	}
}
