using System;

public static class AHDCJBHAOIM
{
	public static bool JDCBMGGIFPE(this COLCDHCDNKK FBEJPKLEAMK, out int CHELPAKEKJD, out int FAANHOOCANF)
	{
		CHELPAKEKJD = 0;
		FAANHOOCANF = 0;
		string[] array = FBEJPKLEAMK.JAEAJPOPOIN.Split(':');
		if (array.Length == 0)
		{
			return false;
		}
		if (!int.TryParse(array[0], out CHELPAKEKJD))
		{
			return false;
		}
		if (array.Length <= 1)
		{
			return true;
		}
		if (!int.TryParse(array[1], out FAANHOOCANF))
		{
			return false;
		}
		return true;
	}

	public static bool MENJJCBBIHK(this COLCDHCDNKK FBEJPKLEAMK, out DayOfWeek OMJNKFEIPEI)
	{
		OMJNKFEIPEI = DayOfWeek.Monday;
		if (int.TryParse(FBEJPKLEAMK.MIPEEHACPHH, out var result))
		{
			if (result == 7)
			{
				OMJNKFEIPEI = DayOfWeek.Sunday;
			}
			else
			{
				OMJNKFEIPEI = (DayOfWeek)result;
			}
			return true;
		}
		return false;
	}

	public static bool CNHAJKGPCII(this COLCDHCDNKK FBEJPKLEAMK, out int NPFIMMGKEMM)
	{
		if (int.TryParse(FBEJPKLEAMK.MIPEEHACPHH, out NPFIMMGKEMM))
		{
			return true;
		}
		NPFIMMGKEMM = 1;
		return false;
	}
}
