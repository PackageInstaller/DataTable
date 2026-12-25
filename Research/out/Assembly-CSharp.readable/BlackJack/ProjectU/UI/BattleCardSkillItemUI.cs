using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BattleCardSkillItemUI : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainUIState;

	[AutoBind("./Icon", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_icon;

	public void RefreshUI(int p1)
	{
		try
		{
			if (SBSectMechanismUIUtil.GetSkillType(p1) == SkillTypeEnum.PositiveSkill)
			{
				ConfigDataSkillInfo configDataSkillInfo = ConfigDataLoader.Instance.GetConfigDataSkillInfo(p1);
				if (configDataSkillInfo == null)
				{
					m_mainUIState.SetToUIStateExtra("Empty", p2: true);
					return;
				}
				m_mainUIState.SetToUIStateExtra("Skill", p2: true);
				m_icon.sprite = AssetUtility.GetSprite(configDataSkillInfo.Icon);
			}
			else
			{
				ConfigDataPassiveSkillInfo configDataPassiveSkillInfo = ConfigDataLoader.Instance.GetConfigDataPassiveSkillInfo(p1);
				if (configDataPassiveSkillInfo == null)
				{
					m_mainUIState.SetToUIStateExtra("Empty", p2: true);
					return;
				}
				m_mainUIState.SetToUIStateExtra("Passive", p2: true);
				m_icon.sprite = AssetUtility.GetSprite(configDataPassiveSkillInfo.Icon);
			}
		}
		catch (Exception ex)
		{
			Debug.LogError(ex);
		}
	}
}
