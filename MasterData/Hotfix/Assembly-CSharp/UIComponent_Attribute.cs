using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using UnityEngine;

public class UIComponent_Attribute : MonoBehaviour
{
	public UI2DSprite sprite_Icon;

	public UILabel label_name;

	public UILabel label_value;

	public Transform trans_tips;

	private CharacterAttribKey _key;

	public void SetAttribute(CharacterAttribKey key, int value, int bonusValue = 0)
	{
		_key = key;
		GLMisc.SetText(label_name, GLMisc.GetAttributeKeyText((int)key));
		GLMisc.SetText(label_value, GLMisc.GetAttributeValueText((int)key, value));
		GLMisc.SetActive(trans_tips, GLMisc.CheckAttributeShowTips((int)key));
		if (bonusValue > 0)
		{
			string attributeValueText = GLMisc.GetAttributeValueText((int)key, value);
			string attributeValueText2 = GLMisc.GetAttributeValueText((int)key, bonusValue);
			GLMisc.SetText(label_value, attributeValueText + " + " + CommonColor.WColor(attributeValueText2, "76C477"));
		}
		else
		{
			GLMisc.SetText(label_value, GLMisc.GetAttributeValueText((int)key, value));
		}
	}

	public void CallBack_ClickAttrTips()
	{
		CommonUI.ShowAttributeDescription((int)_key);
	}
}
