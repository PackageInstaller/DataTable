using System;
using System.Collections.Generic;

public static class IAPACIFBPMB
{
	public class BEBIEJJMOKD
	{
		private static int ICIOAHMIILH;

		public int BJHIGAPDGBP;

		public string GDKCAPKPHOL;

		public string PKODEHJJAIN;

		public int KFGDBJIGMLP;

		public int MNMOLEJFLEP;

		public int EMECOBNNOJF;

		public int DAILCOLJFJE;

		public int IKJLAONFEMP;

		public void LLNEPGFCFGP()
		{
			KFGDBJIGMLP--;
			MNMOLEJFLEP++;
			EMECOBNNOJF++;
		}

		public void LPHOHEPKHJE()
		{
			IKJLAONFEMP++;
		}

		public void OBJCGCLCHPI(int JOKFGPBGMNM)
		{
			KFGDBJIGMLP = JOKFGPBGMNM;
		}

		public BEBIEJJMOKD(string PHDMLCOGPHO, string GIDBNECCLLE)
		{
			BJHIGAPDGBP = ICIOAHMIILH++;
			GDKCAPKPHOL = PHDMLCOGPHO;
			PKODEHJJAIN = GIDBNECCLLE;
			KFGDBJIGMLP = 0;
			MNMOLEJFLEP = 0;
			EMECOBNNOJF = 0;
			DAILCOLJFJE = 0;
			IKJLAONFEMP = 0;
		}

		public void GBCNPCHKCBF()
		{
			MNMOLEJFLEP--;
			KFGDBJIGMLP++;
		}

		public void CGCDNDEIPFC()
		{
			DAILCOLJFJE++;
		}

		public void HAJHFHAIOLJ()
		{
			MNMOLEJFLEP++;
		}
	}

	public static List<BEBIEJJMOKD> CCKHMAGLOLO = new List<BEBIEJJMOKD>();

	public static Dictionary<string, BEBIEJJMOKD> KHHNFEPBJHM = new Dictionary<string, BEBIEJJMOKD>();

	public static void KILBMKBLDPK(string GIDBNECCLLE)
	{
		if (!string.IsNullOrEmpty(GIDBNECCLLE))
		{
			if (!KHHNFEPBJHM.TryGetValue(GIDBNECCLLE, out var value))
			{
				value = new BEBIEJJMOKD("Global", GIDBNECCLLE);
				KHHNFEPBJHM.Add(GIDBNECCLLE, value);
			}
			value.LLNEPGFCFGP();
		}
	}

	public static string AKGMBPMDBBK(Type PAPJDGEPNMB)
	{
		if (PAPJDGEPNMB == null)
		{
			return "";
		}
		Type[] genericArguments = PAPJDGEPNMB.GetGenericArguments();
		int num = genericArguments.Length;
		if (num > 0)
		{
			string[] array = PAPJDGEPNMB.Name.Split('`');
			string text = "";
			for (int i = 0; i < num; i++)
			{
				text = ((i != 0) ? (text + ", " + AKGMBPMDBBK(genericArguments[i])) : AKGMBPMDBBK(genericArguments[i]));
			}
			return array[0] + "<" + text + ">";
		}
		return PAPJDGEPNMB.Name;
	}

	public static void BAAKOCCNPIJ(string GIDBNECCLLE)
	{
		if (!string.IsNullOrEmpty(GIDBNECCLLE))
		{
			if (!KHHNFEPBJHM.TryGetValue(GIDBNECCLLE, out var value))
			{
				value = new BEBIEJJMOKD("Global", GIDBNECCLLE);
				KHHNFEPBJHM.Add(GIDBNECCLLE, value);
			}
			value.HAJHFHAIOLJ();
		}
	}

	public static void JOBMJGJGLAB(string GIDBNECCLLE)
	{
		if (!string.IsNullOrEmpty(GIDBNECCLLE))
		{
			if (!KHHNFEPBJHM.TryGetValue(GIDBNECCLLE, out var value))
			{
				value = new BEBIEJJMOKD("Global", GIDBNECCLLE);
				KHHNFEPBJHM.Add(GIDBNECCLLE, value);
			}
			value.GBCNPCHKCBF();
		}
	}

	public static BEBIEJJMOKD HBADCEFODGB(string PHDMLCOGPHO, string GIDBNECCLLE)
	{
		BEBIEJJMOKD bEBIEJJMOKD = new BEBIEJJMOKD(PHDMLCOGPHO, GIDBNECCLLE);
		CCKHMAGLOLO.Add(bEBIEJJMOKD);
		return bEBIEJJMOKD;
	}

	public static void FLJGAPHMCEG(string GIDBNECCLLE)
	{
		if (!string.IsNullOrEmpty(GIDBNECCLLE))
		{
			if (!KHHNFEPBJHM.TryGetValue(GIDBNECCLLE, out var value))
			{
				value = new BEBIEJJMOKD("Global", GIDBNECCLLE);
				KHHNFEPBJHM.Add(GIDBNECCLLE, value);
			}
			value.LPHOHEPKHJE();
		}
	}

	public static void FKBOJCDLOEH(string GIDBNECCLLE, int JOKFGPBGMNM)
	{
		if (!string.IsNullOrEmpty(GIDBNECCLLE))
		{
			if (!KHHNFEPBJHM.TryGetValue(GIDBNECCLLE, out var value))
			{
				value = new BEBIEJJMOKD("Global", GIDBNECCLLE);
				KHHNFEPBJHM.Add(GIDBNECCLLE, value);
			}
			value.OBJCGCLCHPI(JOKFGPBGMNM);
		}
	}

	public static void MJKICFOMOBK(string GIDBNECCLLE)
	{
		if (!string.IsNullOrEmpty(GIDBNECCLLE))
		{
			if (!KHHNFEPBJHM.TryGetValue(GIDBNECCLLE, out var value))
			{
				value = new BEBIEJJMOKD("Global", GIDBNECCLLE);
				KHHNFEPBJHM.Add(GIDBNECCLLE, value);
			}
			value.CGCDNDEIPFC();
		}
	}
}
