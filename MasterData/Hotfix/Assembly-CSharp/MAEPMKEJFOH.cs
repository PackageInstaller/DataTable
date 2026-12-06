using System;
using GF.DarKov.AVG;

internal static class MAEPMKEJFOH
{
	public static bool DPDOMOFBFAB(DarKovAVGScenario NMLOGDNDIPP, out string PGJKIKKCAPJ)
	{
		if (NMLOGDNDIPP?.pages == null || NMLOGDNDIPP.pages.Count == 0)
		{
			PGJKIKKCAPJ = "局外 AVG 没有可播放页面。";
			return false;
		}
		foreach (DarKovAVGPage page in NMLOGDNDIPP.pages)
		{
			if (page == null)
			{
				continue;
			}
			if (KHHJLJGONBG.IGLGGMJCDCJ(page.dialogue?.uiFormat))
			{
				PGJKIKKCAPJ = "局外 AVG 不支持 HUD 小窗旁白，pageId=" + page.pageId;
				return false;
			}
			if (page.commands == null)
			{
				continue;
			}
			foreach (DarKovAVGCommandData command in page.commands)
			{
				if (command != null && string.Equals(command.commandId, "SetUIFormat", StringComparison.OrdinalIgnoreCase))
				{
					string text = command.Get("Arg1");
					if (!string.IsNullOrWhiteSpace(text) && !string.Equals(text.Trim(), "AVGWindow", StringComparison.OrdinalIgnoreCase) && !KHHJLJGONBG.IKBACHHINGG(text))
					{
						PGJKIKKCAPJ = "局外 AVG 不支持此界面格式，pageId=" + page.pageId + ", format=" + text;
						return false;
					}
				}
			}
		}
		PGJKIKKCAPJ = string.Empty;
		return true;
	}
}
