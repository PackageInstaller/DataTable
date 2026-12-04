using CSnap.Gameplay;
using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class HUDTeamateNumberItemView : HUDBaseItemView
{
	[SerializeField]
	public Image img_numberBG;

	[SerializeField]
	public UITextMeshPro txt_number;

	public void SetNumberIndexAutoColor(int index, float alpha = 1f)
	{
		txt_number.SetText(IntToStringCache.ToStringCached(index + 1));
		index %= UIUtils.s_ARY_UI_PLAYER_COLOR.Length;
		if (ColorUtility.TryParseHtmlString(UIUtils.s_ARY_UI_PLAYER_COLOR[index], out var color))
		{
			color.a = alpha;
			img_numberBG.color = color;
		}
	}

	public void SetNumberIndexWithColor(int index, Color color)
	{
		txt_number.SetText(IntToStringCache.ToStringCached(index + 1));
		img_numberBG.color = color;
	}

	public void SetNumberIndexWithColor(int index, string color, float alpha = 1f)
	{
		txt_number.SetText(IntToStringCache.ToStringCached(index + 1));
		Color color2 = UIUtils.StringToColor(color);
		color2.a = alpha;
		img_numberBG.color = color2;
	}
}
