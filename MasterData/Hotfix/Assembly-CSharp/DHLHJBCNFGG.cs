using System;
using CommonFrameWork;
using UnityEngine;

public class DHLHJBCNFGG
{
	private static float IHNODHHPBGF;

	private static int LEBLNKIAIOG;

	private const int BAMOJJLAPBJ = 30;

	private const int KBLJEPAGGNM = 11;

	private const string KLIOKBLLDOB = "_LAST_OPRATE_DATE";

	private static bool MBDPCMCCMPP;

	private static bool GBKMOEBCKDC;

	private static bool IMDDBDKJNND()
	{
		if (!DKPKAKAEJLO.IMEHFOJFKKB.MEODGJKHBEL())
		{
			NKPCJIMOOLG.NHADPLDNKPF($"   CheckIsNextDay   GetTimestamp  {DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD()}");
			return false;
		}
		GBKMOEBCKDC = true;
		ulong uID = Singleton<AccountNetCmdHandler>.Instance.GetUID();
		DateTime dateTime = DKPKAKAEJLO.ODOGCFLNIEM(DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD());
		if (dateTime < AGADJCHGKEK())
		{
			dateTime = dateTime.AddDays(-1.0);
		}
		string value = dateTime.ToString("yyyy-MM-dd");
		if (!PlayerPrefs.HasKey(uID + "_LAST_OPRATE_DATE"))
		{
			PlayerPrefs.SetString(uID + "_LAST_OPRATE_DATE", value);
			return false;
		}
		if (!PlayerPrefs.GetString(uID + "_LAST_OPRATE_DATE").Equals(value))
		{
			PlayerPrefs.SetString(uID + "_LAST_OPRATE_DATE", value);
			return true;
		}
		return false;
	}

	private static void FJHOJFJFDKG()
	{
		if (MBDPCMCCMPP && IMDDBDKJNND() && GBKMOEBCKDC)
		{
			Singleton<PAHMPADHKFO>.Instance.LBNBOAMOMMO(KBLPNDEHMNA: true);
		}
	}

	public static void NLADDKDIPKN()
	{
		if (Input.anyKeyDown)
		{
			IHNODHHPBGF = Time.time;
		}
		LEBLNKIAIOG++;
		if (LEBLNKIAIOG != 30)
		{
			return;
		}
		LEBLNKIAIOG = 0;
		FJHOJFJFDKG();
		if (LKPKEOCIFAI.HJEOEEHIBHG == null || !Singleton<PAHMPADHKFO>.Instance.BACDOINBNCC || !(Time.time - IHNODHHPBGF > (float)LKPKEOCIFAI.HJEOEEHIBHG.DKHIEHGFIOM))
		{
			return;
		}
		DateTime dateTime = DKPKAKAEJLO.ODOGCFLNIEM(DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD());
		DateTime dateTime2 = AGADJCHGKEK();
		TimeSpan timeSpan = dateTime - dateTime2;
		if (!((double)Time.time > timeSpan.TotalSeconds))
		{
			return;
		}
		IHNODHHPBGF = Time.time;
		if (Singleton<FBMILMFLJFI>.Instance.IILJAEKLDOK() || Singleton<FBMILMFLJFI>.Instance.GJFPFPPEKKF())
		{
			return;
		}
		Singleton<PAHMPADHKFO>.Instance.LBNBOAMOMMO(KBLPNDEHMNA: false);
		MessageBox.FJCKNDEFDKB(HOMJKCMHFCE.OEFJKLGKDEC(208), HOMJKCMHFCE.OEFJKLGKDEC(901054), null, (object param) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Invalid comparison between Unknown and Obj
			if (/*Error near IL_0007: Stack underflow*/ > (/*Error near IL_0002: Stack underflow*/ & 3))
			{
				/*Error: Invalid branch target*/;
			}
			if ((object)/*Error near IL_000a: Stack underflow*/ != ((object[])/*Error near IL_0008: Stack underflow*/)[/*Error near IL_0008: Stack underflow*/])
			{
				/*Error: Invalid branch target*/;
			}
			_ = 6;
			/*Error: End of method reached without returning.*/;
		}, KOOODOBOGBA.OFPKOLFGBEM.SystemInfo);
	}

	public static void GCOIBHGFMOC()
	{
		MBDPCMCCMPP = false;
		GBKMOEBCKDC = false;
	}

	public static void GCHGHJONMIB()
	{
		GBKMOEBCKDC = false;
		IMDDBDKJNND();
		MBDPCMCCMPP = true;
		Singleton<PAHMPADHKFO>.Instance.LBNBOAMOMMO(KBLPNDEHMNA: false);
	}

	private static DateTime AGADJCHGKEK()
	{
		DateTime result = DKPKAKAEJLO.ODOGCFLNIEM(DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD());
		COLCDHCDNKK dataById = LKPKEOCIFAI.NMFNAFAPICH.GetDataById(11L, ignoreEmpty: true);
		if (dataById == null)
		{
			return result;
		}
		string[] array = dataById.JAEAJPOPOIN.Split(FOLNGIKNDAM.JCPGMGCIBNJ);
		return new DateTime(result.Year, result.Month, result.Day, int.Parse(array[0]), int.Parse(array[1]), 0);
	}

	public DHLHJBCNFGG()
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
}
