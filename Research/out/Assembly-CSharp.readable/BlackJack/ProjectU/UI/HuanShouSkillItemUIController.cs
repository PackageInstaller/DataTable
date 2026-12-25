using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class HuanShouSkillItemUIController : UIControllerBase
{
	public int m_skillId;

	public SkillTypeEnum m_skillTypeEnum;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btn;

	[AutoBind("./IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_iconImage;

	[AutoBind("./NumGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_text;

	[AutoBind("./NumGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_numGroup;

	public event Action<int, SkillTypeEnum> EventOnSkill;

	public void ShowSkill(int p1, SkillTypeEnum p2)
	{
		m_skillId = p1;
		m_skillTypeEnum = p2;
		ShowInternal();
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_btn.onClick.AddListener(OnClick);
	}

	private void ShowInternal()
	{
		SkillUIInfo skillUIInfo = new SkillUIInfo(m_skillId, m_skillTypeEnum);
		if (!string.IsNullOrEmpty(skillUIInfo.m_icon))
		{
			m_iconImage.sprite = AssetUtility.GetSprite(skillUIInfo.m_icon);
		}
		m_text.text = skillUIInfo.m_skillCost.ToString();
		m_numGroup.SetActiveSafely(skillUIInfo.m_skillCost > 0);
	}

	private void OnClick()
	{
		if (EventOnSkill != null)
		{
			EventOnSkill(m_skillId, m_skillTypeEnum);
		}
	}
}
