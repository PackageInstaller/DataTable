using Framework.Data;
using Framework.Helper;
using GameLogic.Data;
using GameLogic.UI;
using UnityEngine;

public class SimpleSkillNode : MonoBehaviour
{
	public UILabel uiLabel_skillName;

	public UI2DSprite uiSprite_skillIcon;

	public UILabel uiLabel_skillDes;

	public void RefreshData(int skillId)
	{
		GameData_Skill data = Singleton<DataHub>.Get().GetData<GameData_Skill>(skillId);
		uiLabel_skillName.text = data.name;
		uiLabel_skillDes.text = data.desc;
		uiSprite_skillIcon.sprite2D = MonoSingleton<UIAtlasMgr>.Get().Skill.GetSprite(data.icon);
	}
}
