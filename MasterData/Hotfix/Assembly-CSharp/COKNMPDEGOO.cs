using LogEngine;
using UnityEngine;
using UnityEngine.UI;

public class COKNMPDEGOO : LNPJOBLDDJF
{
	public COKNMPDEGOO()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		checked
		{
			_ = /*Error near IL_0003: Stack underflow*/* /*Error near IL_0003: Stack underflow*/;
			/*Error near IL_0003: Unknown opcode: 0xFC*/;
		}
	}

	public override void BMEONLINMNA(MaskableGraphic IMBCFDACICP, Object MHKLKGLANFF)
	{
		if (!(IMBCFDACICP is Text text))
		{
			LoggerHelper.Error($"类型错误 type = {IMBCFDACICP.GetType()}  Need Text");
		}
		else if (!(MHKLKGLANFF is Font font))
		{
			LoggerHelper.Error($"类型错误 font type = {MHKLKGLANFF.GetType()}  Need Font");
		}
		else
		{
			text.font = font;
		}
	}

	public override bool IOHHOHOIOKO(MaskableGraphic IMBCFDACICP)
	{
		if (!Application.isPlaying)
		{
			return false;
		}
		if (!LNPJOBLDDJF.INDDMBILHMG.FCINAFGKPBI(out var OBNMBOEEIEP))
		{
			return false;
		}
		if (null == IMBCFDACICP)
		{
			return false;
		}
		if (!(IMBCFDACICP is Text { font: var font } text))
		{
			LoggerHelper.Error($"类型错误 type = {IMBCFDACICP.GetType()}  Need Text");
			return false;
		}
		string fFEGMLGELLA = font?.name;
		if (LNPJOBLDDJF.INDDMBILHMG.AGHHHKJLHOB(fFEGMLGELLA))
		{
			return false;
		}
		if (!OBNMBOEEIEP.KILFFBEDJAC(ABAIDPCHJDJ.IGPHNBGIHAL.Text, fFEGMLGELLA, out var LJOKKHADJFE))
		{
			return false;
		}
		IgnoreFontReplace.GLDMKEPPGAJ(text);
		Font font2 = LNPJOBLDDJF.DNBGJJIALIF<Font>(LJOKKHADJFE);
		if (font2 == null)
		{
			LoggerHelper.Error("找不到字体:" + LJOKKHADJFE + "！");
			return false;
		}
		BMEONLINMNA(text, font2);
		return true;
	}
}
