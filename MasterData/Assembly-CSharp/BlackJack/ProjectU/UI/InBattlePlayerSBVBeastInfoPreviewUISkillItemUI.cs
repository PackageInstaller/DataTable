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

	public void Refresh(int _1)
	{
		try
		{
			if (SBSectMechanismUIUtil.GetSkillType(_1) == SkillTypeEnum.PositiveSkill)
			{
				ConfigDataSkillInfo configDataSkillInfo = ConfigDataLoader.Instance.GetConfigDataSkillInfo(_1);
				if (configDataSkillInfo == null)
				{
					this.SetActiveSafely(_1: false);
					return;
				}
				this.SetActiveSafely(_1: true);
				m_icon.sprite = AssetUtility.GetSprite(configDataSkillInfo.Icon);
				SetCostActionPointUI(_1);
			}
			else
			{
				ConfigDataPassiveSkillInfo configDataPassiveSkillInfo = ConfigDataLoader.Instance.GetConfigDataPassiveSkillInfo(_1);
				if (configDataPassiveSkillInfo == null)
				{
					this.SetActiveSafely(_1: false);
					return;
				}
				this.SetActiveSafely(_1: true);
				m_icon.sprite = AssetUtility.GetSprite(configDataPassiveSkillInfo.Icon);
				SetCostActionPointUI(_1);
			}
		}
		catch (Exception ex)
		{
			Debug.LogError(ex);
		}
	}

	private void SetCostActionPointUI(int _1)
	{
		int num = 0;
		num = ConfigDataLoader.Instance.GetConfigDataHuanShouSkillInfo(_1)?.SkillActionPoint ?? 0;
		if (num == 0)
		{
			m_numGroup.SetActiveSafely(_1: false);
			return;
		}
		m_numGroup.SetActiveSafely(_1: true);
		m_text.text = num.ToString();
	}
}
