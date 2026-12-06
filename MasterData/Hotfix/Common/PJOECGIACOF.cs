using System;
using GF2.FixedMath;

public static class PJOECGIACOF
{
	private static string[] ODAJDKNBHCE = new string[1];

	private static string FOCDCCKEDIG = "true";

	public static bool EHIHNJMAGPN(this string INDFEGPJJLP)
	{
		if (string.IsNullOrEmpty(INDFEGPJJLP))
		{
			return false;
		}
		bool result = false;
		char c = INDFEGPJJLP.ToLower().get_Chars(0);
		if (c == 't' || c == 'f')
		{
			bool.TryParse(INDFEGPJJLP, out result);
		}
		else
		{
			result = INDFEGPJJLP == "1";
		}
		return result;
	}

	public static long[] PDJAANBDNJB(this string INDFEGPJJLP, string EMGLGPHIBEH = ",")
	{
		if (string.IsNullOrEmpty(INDFEGPJJLP))
		{
			return new long[0];
		}
		ODAJDKNBHCE[0] = EMGLGPHIBEH;
		string[] array = INDFEGPJJLP.Split(ODAJDKNBHCE, StringSplitOptions.RemoveEmptyEntries);
		int num = array.Length;
		long[] array2 = new long[num];
		for (int i = 0; i < num; i++)
		{
			array2[i] = array[i].AAFLHNFCGGB();
		}
		return array2;
	}

	public static fix64 IGBABKOKKKD(this string INDFEGPJJLP)
	{
		float.TryParse(INDFEGPJJLP, out var result);
		return fix64.MEKONCAOKFG(result);
	}

	public static bool CKIFJINKFBM(this string INDFEGPJJLP)
	{
		if (string.IsNullOrEmpty(INDFEGPJJLP))
		{
			return false;
		}
		if (INDFEGPJJLP.Trim().ToLower() == FOCDCCKEDIG)
		{
			return true;
		}
		return false;
	}

	public static fixV3 CIGJEDMOMGH(this string INDFEGPJJLP, string AOIBBJCJIFG = ",")
	{
		if (string.IsNullOrEmpty(INDFEGPJJLP))
		{
			return new fixV3(0, 0, 0);
		}
		ODAJDKNBHCE[0] = AOIBBJCJIFG;
		string[] array = INDFEGPJJLP.Split(ODAJDKNBHCE, StringSplitOptions.RemoveEmptyEntries);
		if (array.Length != 3)
		{
			return new fixV3(0, 0, 0);
		}
		return new fixV3(fix64.MEKONCAOKFG(array[0].PEJFEFKAJNC()), fix64.MEKONCAOKFG(array[1].PEJFEFKAJNC()), fix64.MEKONCAOKFG(array[2].PEJFEFKAJNC()));
	}

	public static float[] KCMIKGAOAPO(this string INDFEGPJJLP, string EMGLGPHIBEH = ",")
	{
		if (string.IsNullOrEmpty(INDFEGPJJLP))
		{
			return new float[0];
		}
		ODAJDKNBHCE[0] = EMGLGPHIBEH;
		string[] array = INDFEGPJJLP.Split(ODAJDKNBHCE, StringSplitOptions.RemoveEmptyEntries);
		int num = array.Length;
		float[] array2 = new float[num];
		for (int i = 0; i < num; i++)
		{
			array2[i] = array[i].PEJFEFKAJNC();
		}
		return array2;
	}

	public static int[] INAPHDBHBBM(this string INDFEGPJJLP, string EMGLGPHIBEH = ",")
	{
		if (string.IsNullOrEmpty(INDFEGPJJLP))
		{
			return new int[0];
		}
		ODAJDKNBHCE[0] = EMGLGPHIBEH;
		string[] array = INDFEGPJJLP.Split(ODAJDKNBHCE, StringSplitOptions.RemoveEmptyEntries);
		int num = array.Length;
		int[] array2 = new int[num];
		for (int i = 0; i < num; i++)
		{
			array2[i] = array[i].BGEHJPHGIKO();
		}
		return array2;
	}

	public static string[] JOMFEBEOLCK(this string INDFEGPJJLP, string[] EMGLGPHIBEH)
	{
		if (string.IsNullOrEmpty(INDFEGPJJLP))
		{
			return new string[0];
		}
		return INDFEGPJJLP.Split(EMGLGPHIBEH, StringSplitOptions.None);
	}

	public static float PEJFEFKAJNC(this string INDFEGPJJLP)
	{
		float.TryParse(INDFEGPJJLP, out var result);
		return result;
	}

	public static string[] CNDBFKIMHIG(this string INDFEGPJJLP, string EMGLGPHIBEH = ",")
	{
		if (string.IsNullOrEmpty(INDFEGPJJLP))
		{
			return new string[0];
		}
		ODAJDKNBHCE[0] = EMGLGPHIBEH;
		return INDFEGPJJLP.Split(ODAJDKNBHCE, StringSplitOptions.None);
	}

	public static ulong LKCGGLIAAHO(this string INDFEGPJJLP)
	{
		ulong.TryParse(INDFEGPJJLP, out var result);
		return result;
	}

	public static int BGEHJPHGIKO(this string INDFEGPJJLP)
	{
		int.TryParse(INDFEGPJJLP, out var result);
		return result;
	}

	public static bool[] GPNAJPHNFMC(this string INDFEGPJJLP, string EMGLGPHIBEH = ",")
	{
		if (string.IsNullOrEmpty(INDFEGPJJLP))
		{
			return new bool[0];
		}
		ODAJDKNBHCE[0] = EMGLGPHIBEH;
		string[] array = INDFEGPJJLP.Split(ODAJDKNBHCE, StringSplitOptions.RemoveEmptyEntries);
		int num = array.Length;
		bool[] array2 = new bool[num];
		for (int i = 0; i < num; i++)
		{
			array2[i] = array[i].CKIFJINKFBM();
		}
		return array2;
	}

	public static uint KBPCOLMMOPB(this string INDFEGPJJLP)
	{
		uint.TryParse(INDFEGPJJLP, out var result);
		return result;
	}

	public static long AAFLHNFCGGB(this string INDFEGPJJLP)
	{
		long.TryParse(INDFEGPJJLP, out var result);
		return result;
	}
}
