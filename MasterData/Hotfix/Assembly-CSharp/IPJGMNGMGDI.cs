using System.Text;
using System.Threading.Tasks;
using LogEngine;
using UnityEngine;

public class IPJGMNGMGDI : PKNKEAANPII
{
	private static string JKLJMPBDFKA = string.Empty;

	private void FKFBFKENHAL(EEDPOPNBKBD BLBAOLKJKLI)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("GmDarkzoneMarch");
		stringBuilder.Append($"@{BLBAOLKJKLI.ILPFBONJBCK}");
		stringBuilder.Append($"@{BLBAOLKJKLI.DBOHNGAAECE}");
		stringBuilder.Append($"@{BLBAOLKJKLI.OBABGIKACIM}");
		stringBuilder.Append($"@{BLBAOLKJKLI.LHIPDFJONPK}");
		stringBuilder.Append($"@{(int)BLBAOLKJKLI.PAPJDGEPNMB}");
		stringBuilder.Append("@[");
		uint[] pJBBFJBCHIC = BLBAOLKJKLI.PJBBFJBCHIC;
		if (pJBBFJBCHIC == null || pJBBFJBCHIC.Length == 0)
		{
			LoggerHelper.Error("DebugRequire 缺乏编队配置");
			return;
		}
		for (int i = 0; i < pJBBFJBCHIC.Length; i++)
		{
			if (i == 0)
			{
				stringBuilder.Append($"{pJBBFJBCHIC[i]}");
			}
			else
			{
				stringBuilder.Append($",{pJBBFJBCHIC[i]}");
			}
		}
		stringBuilder.Append("]");
		JKLJMPBDFKA = stringBuilder.ToString();
		ECNFMICNNBG.CGOLMBEAJIA(new global::NFAFDIIFOCP<HGLGKEONNKK>(new HGLGKEONNKK
		{
			BJCJGFONDCH = stringBuilder.ToString()
		}, COGIFCPCMAD));
	}

	protected override async Task<JBPOEBBEHFG> FCGGHFDONJD()
	{
		EEDPOPNBKBD oGCBNKODAJE = LBAGFFMFJLC.OGCBNKODAJE;
		DMAIBPDOCDD.DBHMFICPLEC.FPIOIHDBDNE.HHMAJHLPDKB(JDHFEOIGKOI.DevTestMode);
		FKFBFKENHAL(oGCBNKODAJE);
		if ((await CNOMHCCAMCC<GBMPANHBHBE>(AFKDMDMGOAJ.MsgScDarkZoneMarch)).Item2 != ADACNNHIHMJ.Success)
		{
			return JBPOEBBEHFG.Failed;
		}
		return JBPOEBBEHFG.Success;
	}

	private static void COGIFCPCMAD(int IKNIIJBFJOC)
	{
		if (IKNIIJBFJOC != -1000001)
		{
			Debug.LogError("<color=red>GM命令失败!!!</color>");
			PDOCNHDPILG.DLPJCGHFIBL("执行GM命令失败！");
		}
		else
		{
			PDOCNHDPILG.DLPJCGHFIBL("执行" + JKLJMPBDFKA + "命令！");
		}
	}
}
