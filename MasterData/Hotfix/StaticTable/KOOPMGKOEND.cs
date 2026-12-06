using System.Collections.Generic;

public class KOOPMGKOEND
{
	private static Dictionary<uint, BJCCDKFBOBG> HBDKEOFOLKD = new Dictionary<uint, BJCCDKFBOBG>();

	private static Dictionary<uint, LMAKDPECGDF> LPPKLPKJFMO = new Dictionary<uint, LMAKDPECGDF>();

	private static Dictionary<uint, List<DCCMJOMJLDF>> AKDIBNBANLK = new Dictionary<uint, List<DCCMJOMJLDF>>();

	public static void EDIOKJOCPPK(LMAKDPECGDF BCOPOIMCJLB)
	{
		LPPKLPKJFMO.set_Item(BCOPOIMCJLB.AMOOGBFOCCJ, BCOPOIMCJLB);
	}

	public static void LBGGGEGHPMO(BJCCDKFBOBG DFNHBBOBKFO)
	{
		HBDKEOFOLKD.set_Item(DFNHBBOBKFO.AMOOGBFOCCJ, DFNHBBOBKFO);
		if (string.IsNullOrEmpty(DFNHBBOBKFO.JOGIIONLBAD))
		{
			return;
		}
		string[] array = DFNHBBOBKFO.JOGIIONLBAD.DJBJBDBOEHC(FOLNGIKNDAM.BMJKGGMKMKC);
		List<DCCMJOMJLDF> list = new List<DCCMJOMJLDF>();
		for (int i = 0; i < array.Length; i++)
		{
			string[] array2 = array[i].DJBJBDBOEHC(FOLNGIKNDAM.DLOCGCPIOLD);
			if (array2.Length >= 2)
			{
				list.Add(new DCCMJOMJLDF
				{
					KKGEHCPMFDC = (JDILJENLIDI)OGMHDLJIGCH.PDLDPGJKMDJ.MEKONCAOKFG(array2[0].BBIDCLOJABF()),
					NCCKGKBOBBB = OGMHDLJIGCH.PDLDPGJKMDJ.MEKONCAOKFG(array2[1].BBIDCLOJABF())
				});
			}
		}
		if (!AKDIBNBANLK.ContainsKey(DFNHBBOBKFO.AMOOGBFOCCJ))
		{
			AKDIBNBANLK.Add(DFNHBBOBKFO.AMOOGBFOCCJ, list);
		}
	}

	public static bool OMCFOBNEOMM(uint CPGODOAFLFF, out IReadOnlyCollection<DCCMJOMJLDF> FJCKKPPFOEF)
	{
		if (AKDIBNBANLK.TryGetValue(CPGODOAFLFF, out var value))
		{
			FJCKKPPFOEF = value;
			return true;
		}
		FJCKKPPFOEF = null;
		return false;
	}

	public static bool PLIKNCGDIGM(uint CPGODOAFLFF, out BJCCDKFBOBG ECEFNIJPPMG)
	{
		return HBDKEOFOLKD.TryGetValue(CPGODOAFLFF, out ECEFNIJPPMG);
	}

	public static void GCOIBHGFMOC()
	{
		HBDKEOFOLKD.Clear();
		foreach (KeyValuePair<uint, List<DCCMJOMJLDF>> item in AKDIBNBANLK)
		{
			item.Value.Clear();
		}
		AKDIBNBANLK.Clear();
		LPPKLPKJFMO.Clear();
	}

	public static bool LPIFHJAFBFM(uint CPGODOAFLFF, out LMAKDPECGDF BCOPOIMCJLB)
	{
		return LPPKLPKJFMO.TryGetValue(CPGODOAFLFF, out BCOPOIMCJLB);
	}
}
