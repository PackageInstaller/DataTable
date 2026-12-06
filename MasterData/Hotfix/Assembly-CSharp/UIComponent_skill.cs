using Framework.Helper;
using GameLogic.Data;
using GameLogic.GameModules.CharacterModule;
using GameLogic.Helper;
using GameLogic.UI;
using UnityEngine;

public class UIComponent_skill : MonoBehaviour
{
	[Header("技能图标")]
	public UI2DSprite uiSprite_skillIcon;

	[Header("技能名字")]
	public UILabel uiLabel_skillName;

	[Header("技能等级")]
	public UILabel uiLabel_skillLevel;

	public UILabel uiLabel_skillLevelText;

	[Header("技能按钮")]
	public BoxCollider colliderBtn;

	public void SetSkillData(Skill skill)
	{
		if (skill != null && skill.Data != null)
		{
			GameData_Skill data = skill.Data;
			DataMisc.GetSkillLevels(data.ID);
			uiSprite_skillIcon.sprite2D = MonoSingleton<UIAtlasMgr>.Get().Skill.GetSprite(data.icon);
			if (skill.AwakenLevelUp > 0)
			{
				GLMisc.SetColor(uiLabel_skillLevel, CommonColor.C_D0FF95);
				GLMisc.SetColor(uiLabel_skillLevelText, CommonColor.C_D0FF95);
			}
			else
			{
				GLMisc.SetColor(uiLabel_skillLevel, Color.white);
				GLMisc.SetColor(uiLabel_skillLevelText, Color.white);
			}
			GLMisc.SetText(uiLabel_skillLevel, skill.RawLevelWithAwake.ToString());
			GLMisc.SetText(uiLabel_skillName, GLMisc.GetSkillTypeText(data.showType));
		}
	}
}
