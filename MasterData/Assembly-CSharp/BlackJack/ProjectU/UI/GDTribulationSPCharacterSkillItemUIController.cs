using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class GDTribulationSPCharacterSkillItemUIController : UIControllerBase
{
	private int m_skillId;

	private SkillTypeEnum m_skillType;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_button;

	[AutoBind("./SkillIconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_image;

	[AutoBind("./CostGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_costGroup;

	[AutoBind("./Currency", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_spRoot;

	[AutoBind("./Currency/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_spCoutText;

	[AutoBind("./Got", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_gotRoot;

	[AutoBind("./Currency", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_spBuyButton;

	[AutoBind("./Currency/Icon", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_spImage;

	public event Action<int, SkillTypeEnum> EventOnSkillButtonClick;

	public event Action<int, SkillTypeEnum> EventOnBuyButtonClick;

	public void UpdateItem(int p1, int p2, SkillTypeEnum p3, bool p4, int p5)
	{
		m_skillType = p3;
		m_skillId = p2;
		SkillUIInfo skillUIInfo = new SkillUIInfo(p2, p3);
		m_image.sprite = AssetUtility.GetSprite(skillUIInfo.m_icon);
		m_spImage.sprite = GDTribulationMainUtil.GetSpItemSprite(p1);
		int num = 0;
		foreach (GameObject child in m_costGroup.GetChildren())
		{
			child.SetActiveSafely(num < skillUIInfo.m_skillCost);
			num++;
		}
		if (p4)
		{
			m_spRoot.SetActiveSafely(p2: false);
			m_gotRoot.SetActiveSafely(p2: true);
		}
		else
		{
			m_spRoot.SetActiveSafely(p2: true);
			m_gotRoot.SetActiveSafely(p2: false);
			m_spCoutText.SetTextSafely(p5);
		}
	}

	public void Init()
	{
		m_button.onClick.RemoveListener(OnButtonClick);
		m_button.onClick.AddListener(OnButtonClick);
		m_spBuyButton.onClick.RemoveListener(OnBuyButtonClick);
		m_spBuyButton.onClick.AddListener(OnBuyButtonClick);
	}

	private void OnButtonClick()
	{
		if (EventOnSkillButtonClick != null)
		{
			EventOnSkillButtonClick(m_skillId, m_skillType);
		}
	}

	private void OnBuyButtonClick()
	{
		if (EventOnBuyButtonClick != null)
		{
			EventOnBuyButtonClick(m_skillId, m_skillType);
		}
	}
}
