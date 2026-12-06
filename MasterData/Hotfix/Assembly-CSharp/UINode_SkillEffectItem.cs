using GameLogic.Data;
using GameLogic.Helper;
using UnityEngine;

public class UINode_SkillEffectItem : MonoBehaviour
{
	public UI2DSprite sprite_point;

	public UILabel label_skillEffect;

	public void RefreshData(GameData_CharacterAwaken characterAwaken, int awakenLevel)
	{
		if (characterAwaken != null)
		{
			if (awakenLevel >= characterAwaken.level)
			{
				GLMisc.SetText(label_skillEffect, characterAwaken.description);
				GLMisc.SetColor(sprite_point, Color.white);
			}
			else
			{
				GLMisc.SetText(label_skillEffect, "[929292]" + characterAwaken.description + "[-]");
				GLMisc.SetColor(sprite_point, CommonColor.C_929292);
			}
		}
	}
}
