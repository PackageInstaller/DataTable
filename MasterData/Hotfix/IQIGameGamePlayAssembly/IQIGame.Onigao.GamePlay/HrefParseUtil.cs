using System.Text.RegularExpressions;
using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public static class HrefParseUtil
{
	public static string parseText = "<href type=\"{0}\" param=\"{1}\">{2}</href>";

	public static string ParseHref(string href, ExText exHrefText)
	{
		MatchCollection matchCollection = new Regex("\\$\\$(\\d+)\\$\\$").Matches(href);
		string text = href;
		foreach (Match item in matchCollection)
		{
			if (!item.Success || !int.TryParse(item.Groups.get_Item(1).Value.Trim(), out var result))
			{
				continue;
			}
			CfgTerminology cfgTerminology = TableCenter.terminology.Get(result);
			if (cfgTerminology != null)
			{
				string newValue = string.Format(parseText, 2, result, cfgTerminology.Name);
				text = text.Replace(item.Value, newValue);
				if (exHrefText.isActiveAndEnabled)
				{
					Singleton<TerminologyArchiveModule>.Instance.TryOpenTerminology(result);
				}
			}
		}
		return text;
	}

	public static void ClickHrefText(ExText exHrefText, int type, string param, Vector2 screenPosition)
	{
		if (type != 1 && type == 2 && int.TryParse(param, out var result))
		{
			ManagerCenter.UI.ShowWindow<UITerminologyTip>(UD_TerminologyTip.Create(result, screenPosition));
		}
	}
}
