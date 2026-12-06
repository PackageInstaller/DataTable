using System.Collections.Generic;

public class JOLPLDKCLNG
{
	private static Dictionary<uint, List<DCCMJOMJLDF>> AKDIBNBANLK = new Dictionary<uint, List<DCCMJOMJLDF>>();

	private static Dictionary<uint, GBOCJAFKBJN> KNONBDGLJAL = new Dictionary<uint, GBOCJAFKBJN>();

	public static bool ECPONCLCGLO(uint CPGODOAFLFF, out IReadOnlyCollection<DCCMJOMJLDF> FJCKKPPFOEF)
	{
		if (AKDIBNBANLK.TryGetValue(CPGODOAFLFF, out var value))
		{
			FJCKKPPFOEF = value;
			return true;
		}
		FJCKKPPFOEF = null;
		return false;
	}

	public static void CPANKKGFGFG(GBOCJAFKBJN MGCBEJJHJPH)
	{
		if (KNONBDGLJAL.TryGetValue(MGCBEJJHJPH.AMOOGBFOCCJ, out var value))
		{
			if (!MGCBEJJHJPH.Equals(value))
			{
				NKPCJIMOOLG.HCACLDKOOCC($"新肉鸽V2 芯片技能重复, skillId:{MGCBEJJHJPH.AMOOGBFOCCJ} 表1:{MGCBEJJHJPH.GetType().Name}  {MGCBEJJHJPH.GetID()}\r\n表2:{value.GetType().Name} {value.GetID()}");
			}
			return;
		}
		KNONBDGLJAL.set_Item(MGCBEJJHJPH.AMOOGBFOCCJ, MGCBEJJHJPH);
		if (string.IsNullOrEmpty(MGCBEJJHJPH.JOGIIONLBAD))
		{
			return;
		}
		string[] array = MGCBEJJHJPH.JOGIIONLBAD.DJBJBDBOEHC(FOLNGIKNDAM.BMJKGGMKMKC);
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
		AKDIBNBANLK.set_Item(MGCBEJJHJPH.AMOOGBFOCCJ, list);
	}

	public static bool AODKPBDLMIH(uint CPGODOAFLFF, out GBOCJAFKBJN MGCBEJJHJPH)
	{
		return KNONBDGLJAL.TryGetValue(CPGODOAFLFF, out MGCBEJJHJPH);
	}

	public static void GCOIBHGFMOC()
	{
		KNONBDGLJAL.Clear();
		foreach (KeyValuePair<uint, List<DCCMJOMJLDF>> item in AKDIBNBANLK)
		{
			item.Value.Clear();
		}
		AKDIBNBANLK.Clear();
	}
}
