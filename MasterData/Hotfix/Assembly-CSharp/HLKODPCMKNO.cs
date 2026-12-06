using System;
using CommonFrameWork;
using UnityEngine;

public static class HLKODPCMKNO
{
	public enum ODHLDKPDPJO
	{
		Normal = 1,
		Hard
	}

	public enum NFGFNIEFFNF
	{
		UnFinish,
		Receive,
		Finish
	}

	public enum NEBNAFLFPGN
	{
		Top = 1,
		Right,
		Bottom,
		Left
	}

	public static int OGJEJOEIJCB = 3;

	public static Color BICOACGHEEA = OGHFECDKBND.JPDCCPKBBJJ("F0AF14");

	public static Color CAHJPKEACMP = OGHFECDKBND.JPDCCPKBBJJ("EFEFEF");

	public static uint DDAFKJLJKMB = 0u;

	public static uint AEPIIPEOENK = 0u;

	public static void ONHNBHAEBMH(uint PAPNJOHELJJ)
	{
		if (AEPIIPEOENK == 0)
		{
			return;
		}
		CNIHEGJDDHA dataById = LKPKEOCIFAI.JFCAOAOGKMG.GetDataById(AEPIIPEOENK);
		if (dataById == null || dataById.AKLDKDNDKIP != PAPNJOHELJJ || dataById.FJMIGGHJDHN.Count <= 0)
		{
			return;
		}
		bool flag = dataById.FGHFNPGKKFM();
		uint num = 0u;
		for (int i = 0; i < dataById.FJMIGGHJDHN.Count; i++)
		{
			CNIHEGJDDHA dataById2 = LKPKEOCIFAI.JFCAOAOGKMG.GetDataById(dataById.FJMIGGHJDHN[i]);
			if (flag == dataById2.FGHFNPGKKFM())
			{
				if (num != 0)
				{
					num = 0u;
					break;
				}
				num = dataById2.IHCHOJFOAAJ;
			}
		}
		if (num != 0)
		{
			AEPIIPEOENK = num;
		}
	}

	public static string EEILEACOMKN()
	{
		System.Random random = new System.Random();
		int num = random.Next(1000, 9999);
		int num2 = random.Next(100, 999);
		int num3 = random.Next(100, 999);
		return num + "-" + num2 + "-" + num3;
	}

	public static void CCBBBNMKEPO(uint JBNLGMDCFFI)
	{
		if (DDAFKJLJKMB != JBNLGMDCFFI)
		{
			AEPIIPEOENK = 0u;
		}
		DDAFKJLJKMB = JBNLGMDCFFI;
		Console.WriteLine("UIChapterGlobal.RecordChapterId: " + JBNLGMDCFFI);
		if (JBNLGMDCFFI != 0)
		{
			Singleton<ANLAMDLLMCM>.Instance.PHOHLNFNHDP(JBNLGMDCFFI);
		}
	}

	public static string IKGGLHFGFJJ()
	{
		System.Random random = new System.Random();
		int num = random.Next(100, 999);
		int num2 = random.Next(100, 999);
		int num3 = random.Next(100, 999);
		return "D" + num + "-" + num2 + "-" + num3;
	}

	public unsafe static uint CEHILHCMMIH()
	{
		_ = *(double*)(nint)/*Error near IL_0001: Stack underflow*/;
		/*Error near IL_0001: Unknown opcode: 0xAE*/;
	}

	public static uint CANNPAJBCGI()
	{
		if (DDAFKJLJKMB == 0)
		{
			return Singleton<ANLAMDLLMCM>.Instance.GFOELIEJPID();
		}
		return DDAFKJLJKMB;
	}

	public static bool FGHFNPGKKFM(KJLNNGMJNCK DDHMLAPKBMJ)
	{
		//IL_0003: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0008: Stack underflow*/ < 3)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000a: Stack underflow*/ > /*Error near IL_000a: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_000a: Unknown opcode: 0xCC*/;
	}

	public static string FLMHMHGLJCN(int? INBEPFFJIJG)
	{
		if (INBEPFFJIJG.HasValue)
		{
			if (!(INBEPFFJIJG < 10))
			{
				return INBEPFFJIJG.ToString();
			}
			return "0" + INBEPFFJIJG;
		}
		return null;
	}

	public static int FABGEBBEBHI(int JBNLGMDCFFI)
	{
		if (JBNLGMDCFFI >= 100)
		{
			return JBNLGMDCFFI - 100;
		}
		return JBNLGMDCFFI;
	}
}
