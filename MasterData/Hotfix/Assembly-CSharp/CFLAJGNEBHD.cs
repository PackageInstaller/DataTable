using System;
using CommonFrameWork;
using UnityEngine;

public class CFLAJGNEBHD
{
	private static string ALEDFINLLDB = "Assets/CpuGrade/Platform/" + MAFEKCAGODC() + "/SceneProfile";

	public CFLAJGNEBHD()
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

	public static LFHLGGOPKEC DHAHANAGPJP()
	{
		if (Application.platform == RuntimePlatform.WindowsPlayer || Application.platform == RuntimePlatform.WindowsEditor)
		{
			return LFHLGGOPKEC.ePC;
		}
		return LFHLGGOPKEC.eMobile;
	}

	public static MDAJHMOKBBG DOAKJGDNHGF(OPAIOHOAACK FHDLBDNJBBA)
	{
		DevicesGrading.GLLLEKDMIHA gLLLEKDMIHA = OIIIGEAILBJ();
		MDAJHMOKBBG result = MDAJHMOKBBG.Low;
		switch (gLLLEKDMIHA)
		{
		case DevicesGrading.GLLLEKDMIHA.Low:
			result = MDAJHMOKBBG.Low;
			break;
		case DevicesGrading.GLLLEKDMIHA.Medium:
			result = MDAJHMOKBBG.Medium;
			break;
		case DevicesGrading.GLLLEKDMIHA.High:
			result = MDAJHMOKBBG.High;
			break;
		}
		return result;
	}

	private static DevicesGrading.GLLLEKDMIHA OIIIGEAILBJ()
	{
		_ = 3;
		/*Error near IL_0001: Unknown opcode: 0xAD*/;
	}

	private static string MAFEKCAGODC()
	{
		if (Application.platform == RuntimePlatform.WindowsPlayer || Application.platform == RuntimePlatform.WindowsEditor)
		{
			return "PC";
		}
		if (Application.platform == RuntimePlatform.IPhonePlayer || Application.platform == RuntimePlatform.Switch || Application.platform == RuntimePlatform.Android)
		{
			return "Mobile";
		}
		if (Application.platform == RuntimePlatform.PS5)
		{
			return "PS5";
		}
		throw new Exception("");
	}

	public static GraphicsProfile KJDGOKHGKCC(OPAIOHOAACK FHDLBDNJBBA)
	{
		DevicesGrading.GLLLEKDMIHA gLLLEKDMIHA = OIIIGEAILBJ();
		string text = $"GraphicsProfile_{gLLLEKDMIHA}.asset";
		string lJOKKHADJFE = $"{ALEDFINLLDB}/{FHDLBDNJBBA}/{text}";
		if (!Singleton<AHLDGDCHIPA>.Instance.AJNDINDCNLL(lJOKKHADJFE))
		{
			lJOKKHADJFE = ALEDFINLLDB + "/DefaultScene/" + text;
		}
		return Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<GraphicsProfile>(lJOKKHADJFE);
	}
}
