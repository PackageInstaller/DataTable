using System;
using System.Collections.Generic;

public class DGAGCDIJHME
{
	public struct ONJMADNODMM
	{
		public int CBLHHMLLKCE;

		public int MPNPDDJICHI;

		public int DEGIHLKPONG;
	}

	public static int AOLHCJJKHBA(string ICGILLNFKMP)
	{
		int[] array = ICGILLNFKMP.MNPKAMFPDKC(FOLNGIKNDAM.DLOCGCPIOLD);
		int num = 0;
		int[] array2 = array;
		foreach (int num2 in array2)
		{
			if (num2 > 0)
			{
				num |= 1 << num2 - 1;
			}
		}
		return num;
	}

	private static bool GJOEOFEFONM(ONJMADNODMM FMJJCMPPEDI, ref int PHKIHNGFFMD, ref int DKEAKCEHBDF, ref string LGLIMEGBHON)
	{
		KIGIFPPMDJM dataById = LKPKEOCIFAI.BFMCMPGPCLP.GetDataById(FMJJCMPPEDI.MPNPDDJICHI);
		foreach (uint item in LKPKEOCIFAI.MBBJOJAPDPJ.GetDataById(dataById.PCMFFPODNGE).BJHIGAPDGBP)
		{
			GNHLLFLIHPL dataById2 = LKPKEOCIFAI.KMJKBMPAGKE.GetDataById(item);
			if (dataById2 != null && FMJJCMPPEDI.CBLHHMLLKCE >= dataById2.JKFLKCJPHNA && FMJJCMPPEDI.CBLHHMLLKCE < dataById2.MDECIIJKBMJ)
			{
				PHKIHNGFFMD = ((dataById2.ELJOPMMGKAH == -1) ? dataById.PEMGFIPJFAB : dataById2.ELJOPMMGKAH);
				LGLIMEGBHON = (dataById2.KBOAENIGFPA.Contains("-1") ? dataById.EFGPFIDHMIO : dataById2.KBOAENIGFPA);
				DKEAKCEHBDF = AOLHCJJKHBA(LGLIMEGBHON);
				return true;
			}
		}
		return false;
	}

	public static List<int> EOKLMPJCMEM(int DKEAKCEHBDF)
	{
		List<int> list = new List<int>();
		for (int i = 0; i < 31; i++)
		{
			if ((DKEAKCEHBDF & (1 << i)) != 0)
			{
				list.Add(i + 1);
			}
		}
		return list;
	}

	public static void AOLHCJJKHBA(ONJMADNODMM FMJJCMPPEDI, ref int PHKIHNGFFMD, ref int DKEAKCEHBDF, out string LGLIMEGBHON)
	{
		LGLIMEGBHON = string.Empty;
		KIGIFPPMDJM dataById = LKPKEOCIFAI.BFMCMPGPCLP.GetDataById(FMJJCMPPEDI.MPNPDDJICHI);
		if (FMJJCMPPEDI.CBLHHMLLKCE != 0 && dataById.PCMFFPODNGE != 0 && !GJOEOFEFONM(FMJJCMPPEDI, ref PHKIHNGFFMD, ref DKEAKCEHBDF, ref LGLIMEGBHON))
		{
			PHKIHNGFFMD = dataById.PEMGFIPJFAB;
			LGLIMEGBHON = dataById.EFGPFIDHMIO;
			DKEAKCEHBDF = AOLHCJJKHBA(dataById.EFGPFIDHMIO);
		}
		if (dataById.PCMFFPODNGE == 0)
		{
			PHKIHNGFFMD = dataById.PEMGFIPJFAB;
			LGLIMEGBHON = dataById.EFGPFIDHMIO;
			DKEAKCEHBDF = AOLHCJJKHBA(dataById.EFGPFIDHMIO);
		}
		if (FMJJCMPPEDI.DEGIHLKPONG != 0)
		{
			JHDNJDBOACP(FMJJCMPPEDI.DEGIHLKPONG, ref DKEAKCEHBDF);
			NPDIIIAMGPJ(FMJJCMPPEDI.DEGIHLKPONG, ref PHKIHNGFFMD);
		}
	}

	public static void JHDNJDBOACP(int AIGHFDINNGE, ref int DKEAKCEHBDF)
	{
		HAIINOBKBPL dataById = LKPKEOCIFAI.PNHEJAMCOPJ.GetDataById(AIGHFDINNGE);
		if (dataById == null)
		{
			return;
		}
		switch ((NLNJACFDBGE)dataById.GHCMAEKBNDB)
		{
		case NLNJACFDBGE.Replace:
			DKEAKCEHBDF = AOLHCJJKHBA(dataById.FECMPFGFLHA);
			break;
		case NLNJACFDBGE.Add:
		{
			foreach (int item in dataById.EOKLMPJCMEM())
			{
				DKEAKCEHBDF |= 1 << item;
			}
			break;
		}
		case NLNJACFDBGE.Reduce:
		{
			foreach (int item2 in dataById.EOKLMPJCMEM())
			{
				DKEAKCEHBDF &= ~(1 << item2);
			}
			break;
		}
		}
	}

	public static void NPDIIIAMGPJ(int AIGHFDINNGE, ref int PHKIHNGFFMD)
	{
		if (PHKIHNGFFMD < 0)
		{
			return;
		}
		HAIINOBKBPL dataById = LKPKEOCIFAI.PNHEJAMCOPJ.GetDataById(AIGHFDINNGE);
		if (dataById == null)
		{
			return;
		}
		switch ((PKHDDMFJKJF)dataById.MJMCIDBFHGH)
		{
		case PKHDDMFJKJF.Replace:
		{
			int num3 = dataById.ADFONLDBDIM();
			PHKIHNGFFMD = num3;
			break;
		}
		case PKHDDMFJKJF.Adjust:
		{
			int num = dataById.ADFONLDBDIM();
			int num2 = Math.Abs(num);
			if (num < 0)
			{
				PHKIHNGFFMD &= num2;
			}
			else if (dataById.ADFONLDBDIM() > 0)
			{
				PHKIHNGFFMD |= num2;
			}
			break;
		}
		}
	}
}
