using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;

public sealed class JFPFONJLHJH : LOBAECJLGKH
{
	private const string MBOEFIDMBCL = "GF.DarKov.LevelFlow.Opening";

	private const char PBOOLGJKGPJ = ';';

	private static string OBDOLOMNOHH()
	{
		return "GF.DarKov.LevelFlow.Opening." + LNIFLHGGDKK() + ".Index";
	}

	public bool IFCHGHOONKM(uint MOFINOEMDNB, uint DHIALHLNLFH)
	{
		return PlayerPrefs.GetInt(MDMDEEPPIJM(MOFINOEMDNB, DHIALHLNLFH), 0) == 1;
	}

	private static string LNIFLHGGDKK()
	{
		AccountNetCmdHandler accountNetCmdHandler = Singleton<AccountNetCmdHandler>.Instance;
		if (accountNetCmdHandler == null)
		{
			return "0";
		}
		return accountNetCmdHandler.EEKPIJAHOFK.ToString();
	}

	public JFPFONJLHJH()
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

	public void KGMHJINBNED()
	{
		string key = OBDOLOMNOHH();
		string text = PlayerPrefs.GetString(key, string.Empty);
		if (!string.IsNullOrEmpty(text))
		{
			string[] array = text.Split(';');
			for (int i = 0; i < array.Length; i++)
			{
				if (!string.IsNullOrEmpty(array[i]))
				{
					PlayerPrefs.DeleteKey(array[i]);
				}
			}
		}
		PlayerPrefs.DeleteKey(key);
		PlayerPrefs.Save();
	}

	private static void NODFFEHIKBE(string JJHIEGJDPCP)
	{
		string key = OBDOLOMNOHH();
		string text = PlayerPrefs.GetString(key, string.Empty);
		if (string.IsNullOrEmpty(text))
		{
			PlayerPrefs.SetString(key, JJHIEGJDPCP);
		}
		else if (!new List<string>(text.Split(';')).Contains(JJHIEGJDPCP))
		{
			PlayerPrefs.SetString(key, text + ";" + JJHIEGJDPCP);
		}
	}

	private static string MDMDEEPPIJM(uint MOFINOEMDNB, uint DHIALHLNLFH)
	{
		return string.Format("{0}.{1}.{2}.{3}", "GF.DarKov.LevelFlow.Opening", LNIFLHGGDKK(), MOFINOEMDNB, DHIALHLNLFH);
	}

	public void HLHCCPFOKEO(uint MOFINOEMDNB, uint DHIALHLNLFH)
	{
		string text = MDMDEEPPIJM(MOFINOEMDNB, DHIALHLNLFH);
		if (PlayerPrefs.GetInt(text, 0) != 1)
		{
			PlayerPrefs.SetInt(text, 1);
			NODFFEHIKBE(text);
			PlayerPrefs.Save();
		}
	}
}
