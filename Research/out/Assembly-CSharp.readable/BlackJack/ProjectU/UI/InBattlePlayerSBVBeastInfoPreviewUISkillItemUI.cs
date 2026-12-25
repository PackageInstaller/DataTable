using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class InBattlePlayerSBVBeastInfoPreviewUISkillItemUI : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_icon;

	[AutoBind("./NumGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_text;

	[AutoBind("./NumGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_numGroup;

	public void Refresh(int p1)
	{
		try
		{
			if (SBSectMechanismUIUtil.GetSkillType(p1) == SkillTypeEnum.PositiveSkill)
			{
				ConfigDataSkillInfo configDataSkillInfo = ConfigDataLoader.Instance.GetConfigDataSkillInfo(p1);
				if (configDataSkillInfo == null)
				{
					this.SetActiveSafely(p2: false);
					return;
				}
				this.SetActiveSafely(p2: true);
				m_icon.sprite = AssetUtility.GetSprite(configDataSkillInfo.Icon);
				SetCostActionPointUI(p1);
			}
			else
			{
				ConfigDataPassiveSkillInfo configDataPassiveSkillInfo = ConfigDataLoader.Instance.GetConfigDataPassiveSkillInfo(p1);
				if (configDataPassiveSkillInfo == null)
				{
					this.SetActiveSafely(p2: false);
					return;
				}
				this.SetActiveSafely(p2: true);
				m_icon.sprite = AssetUtility.GetSprite(configDataPassiveSkillInfo.Icon);
				SetCostActionPointUI(p1);
			}
		}
		catch (Exception ex)
		{
			Debug.LogError(ex);
		}
	}

	private void SetCostActionPointUI(int p1)
	{
		int num = 0;
		num = ConfigDataLoader.Instance.GetConfigDataHuanShouSkillInfo(p1)?.SkillActionPoint ?? 0;
		if (num == 0)
		{
			m_numGroup.SetActiveSafely(p2: false);
			return;
		}
		m_numGroup.SetActiveSafely(p2: true);
		m_text.text = num.ToString();
	}
}
