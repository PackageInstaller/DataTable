using UnityEngine;

public class EBCJIPKAPGO
{
	public enum FKLBLEGNADL
	{
		eTwentyFive,
		eLow,
		eFortyFive,
		eHigh,
		eNinety,
		eOneHundredAndTwenty
	}

	private static FKLBLEGNADL MPPBPHOBDFO = FKLBLEGNADL.eLow;

	private static int KNDMNFFCKND = 30;

	private static float NKFFICLADJC = 1f / 30f;

	private static ushort JGCEDHMCJEE = 60;

	private static float OKIPOAKMELK = 0f;

	public static float KCDABGKEOAL => (float)KNDMNFFCKND / (float)(int)JGCEDHMCJEE;

	public static float AJHAGJIKEKM => (float)(int)JGCEDHMCJEE / (float)KNDMNFFCKND;

	public static int OIGNLOMJACA()
	{
		return KNDMNFFCKND;
	}

	public static void IBGNBHBLIOP()
	{
		if (KNDMNFFCKND > 30 && OKIPOAKMELK < Time.fixedTime)
		{
			GICFJADFNHE(30);
		}
	}

	public static void CDBMPCFCPOC(FKLBLEGNADL GDOKHMHOCKH, bool ACJEJGGOAJF = false)
	{
		if (MPPBPHOBDFO != GDOKHMHOCKH || ACJEJGGOAJF)
		{
			MPPBPHOBDFO = GDOKHMHOCKH;
			switch (MPPBPHOBDFO)
			{
			case FKLBLEGNADL.eTwentyFive:
				GICFJADFNHE(25);
				break;
			case FKLBLEGNADL.eLow:
				GICFJADFNHE(30);
				break;
			case FKLBLEGNADL.eFortyFive:
				GICFJADFNHE(45);
				break;
			case FKLBLEGNADL.eHigh:
				GICFJADFNHE(60);
				break;
			case FKLBLEGNADL.eNinety:
				GICFJADFNHE(90);
				break;
			case FKLBLEGNADL.eOneHundredAndTwenty:
				GICFJADFNHE(120);
				break;
			}
		}
	}

	public EBCJIPKAPGO()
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

	public static float HIBKDNCJMMC(int PMPFKPHJBBP)
	{
		return (float)PMPFKPHJBBP / (float)OIGNLOMJACA();
	}

	private static void GICFJADFNHE(int DJINCACAAPC)
	{
		KNDMNFFCKND = DJINCACAAPC;
		NKFFICLADJC = 1f / (float)KNDMNFFCKND;
	}

	public static void NAFICIOGPPL(bool ECACABAAFDJ)
	{
		if (GameSettingConfig.CheckHasAttribute("unlockVideoFrameRate") && GameSettingConfig.GetInt("unlockVideoFrameRate") == 0)
		{
			return;
		}
		if (ECACABAAFDJ)
		{
			if (KNDMNFFCKND < 60)
			{
				GICFJADFNHE(60);
			}
			Application.targetFrameRate = OIGNLOMJACA();
		}
		else
		{
			CDBMPCFCPOC(MPPBPHOBDFO, ACJEJGGOAJF: true);
			Application.targetFrameRate = OIGNLOMJACA();
		}
	}

	public static float HLBOKFABCKD()
	{
		return NKFFICLADJC;
	}

	public static int OFEBOBIAHIM(int JFDBEBMJNEE)
	{
		return JFDBEBMJNEE switch
		{
			0 => 25, 
			1 => 30, 
			2 => 45, 
			3 => 60, 
			4 => 90, 
			5 => 120, 
			_ => -1, 
		};
	}
}
