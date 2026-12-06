using Framework.Helper;
using GameLogic.Data;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using GameLogic.UI;
using UnityEngine;

public class UIComponent_ElementReactionDetail : MonoBehaviour
{
	public UI2DSprite sprite_element1;

	public UI2DSprite sprite_element2;

	public UITexture sprite_elementReaction;

	public UILabel label_desc;

	public UIWidget widget;

	public void InitData(GameData_AttributeDetails data, Buddy buddy)
	{
		if (data != null)
		{
			GLMisc.SetText(label_desc, GLMisc.ReplaceSpace(data.Desc));
			GLMisc.SetUI2DSprite(sprite_element1, MonoSingleton<UIAtlasMgr>.Get().CompBuddy.GetSprite("element" + data.IconReaction1));
			Color elementColor = CommonColor.GetElementColor(data.IconReaction1);
			GLMisc.SetColor(sprite_element1, elementColor);
			GLMisc.SetUI2DSprite(sprite_element2, MonoSingleton<UIAtlasMgr>.Get().CompBuddy.GetSprite("element" + data.IconReaction2));
			Color elementColor2 = CommonColor.GetElementColor(data.IconReaction2);
			GLMisc.SetColor(sprite_element2, elementColor2);
			GLMisc.SetUITexture(sprite_elementReaction, GLMisc.LoadUITexture(data.IconReaction3, "BuffText"));
			int lines = GetLines(label_desc.trueTypeFont, data.Desc);
			widget.height = 234 + (lines - 1) * (label_desc.fontSize + label_desc.spacingY);
		}
	}

	private int GetLines(Font font, string str)
	{
		string[] array = str.Split("^^");
		int num = 0;
		for (int i = 0; i < array.Length; i++)
		{
			int stringWidthByFont = GLMisc.GetStringWidthByFont(font, array[i], label_desc.fontSize);
			if (stringWidthByFont > 866)
			{
				num += Mathf.CeilToInt((float)stringWidthByFont / 866f);
			}
		}
		return num;
	}
}
