using System.Text.RegularExpressions;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.UI;

public class UIComponent_CatalogArea : UIComponentBase
{
	private static readonly string TEXTURE_BG_PATH = "Catalog/Area";

	public UILabel uiLabel_contextPre;

	public UILabel uiLabel_contextNext;

	public GameObject uiObj_contextNext;

	public UITexture uiTexture_area;

	public override void Reset()
	{
	}

	public void RefreshData(string pic, string content)
	{
		uiTexture_area.mainTexture = GLMisc.LoadUITexture(pic, TEXTURE_BG_PATH);
		NGUIText.WrapText(content, out var finalText);
		Regex.Match(finalText, "");
		uiLabel_contextPre.text = content;
		GLMisc.SetActive(uiObj_contextNext, in_enable: false);
	}
}
