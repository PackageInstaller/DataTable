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

	public void RefreshUI(int _1)
	{
		try
		{
			if (SBSectMechanismUIUtil.GetSkillType(_1) == SkillTypeEnum.PositiveSkill)
			{
				ConfigDataSkillInfo configDataSkillInfo = ConfigDataLoader.Instance.GetConfigDataSkillInfo(_1);
				if (configDataSkillInfo == null)
				{
					m_mainUIState.SetToUIStateExtra("Empty", true);
					return;
				}
				m_mainUIState.SetToUIStateExtra("Skill", true);
				m_icon.sprite = AssetUtility.GetSprite(configDataSkillInfo.Icon);
			}
			else
			{
				ConfigDataPassiveSkillInfo configDataPassiveSkillInfo = ConfigDataLoader.Instance.GetConfigDataPassiveSkillInfo(_1);
				if (configDataPassiveSkillInfo == null)
				{
					m_mainUIState.SetToUIStateExtra("Empty", true);
					return;
				}
				m_mainUIState.SetToUIStateExtra("Passive", true);
				m_icon.sprite = AssetUtility.GetSprite(configDataPassiveSkillInfo.Icon);
			}
		}
		catch (Exception ex)
		{
			Debug.LogError(ex);
		}
	}
}
