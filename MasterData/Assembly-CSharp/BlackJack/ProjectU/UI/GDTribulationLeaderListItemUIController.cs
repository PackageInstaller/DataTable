using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class GDTribulationLeaderListItemUIController : UIControllerBase
{
	public Action<int> EventOnClick;

	private int m_leaderId;

	private List<GDTribulationLeaderSkillItemUIController> m_skillItemCtrls = new List<GDTribulationLeaderSkillItemUIController>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_button;

	[AutoBind("./SelectImage", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_selectObj;

	[AutoBind("./RedMark", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_redMark;

	[AutoBind("./Tag", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_currLeaderObj;

	[AutoBind("./IconMask/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_iconImage;

	[AutoBind("./Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameText;

	[AutoBind("./WatchButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_watchButton;

	[AutoBind("./SkillGroup/SkillItem1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_skillItem1;

	[AutoBind("./SkillGroup/SkillItem2", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_skillItem2;

	public void UpdateItem(int p1, int p2, bool p3, bool p4)
	{
		m_leaderId = p2;
		ConfigDataGDTribulationLeaderInfo configDataGDTribulationLeaderInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationLeaderInfo(p2);
		int num = ((configDataGDTribulationLeaderInfo != null && configDataGDTribulationLeaderInfo.CharId > 0) ? configDataGDTribulationLeaderInfo.CharId : p2);
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(num);
		m_nameText.SetTextSafely((configDataCharacterInfo != null) ? configDataCharacterInfo.Name : string.Empty);
		if (m_iconImage != null)
		{
			m_iconImage.sprite = ((num > 0) ? UIUtility.GetHeadIconWithSkin(num, p2: false) : null);
		}
		m_selectObj.SetActiveSafely(p3);
		m_currLeaderObj.SetActiveSafely(p4);
		m_redMark.SetActiveSafely(GDTribulationLeaderUtil.HasNewUnlockSkillMark(p1, p2));
		UpdateSkillList(configDataGDTribulationLeaderInfo);
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		SetButtonClickListener("m_button", (UIControllerBase p1) =>
		{
			OnButtonClick();
		});
		GDTribulationLeaderSkillItemUIController item = GameObjectUtility.AddControllerToGameObject<GDTribulationLeaderSkillItemUIController>(m_skillItem1);
		GDTribulationLeaderSkillItemUIController item2 = GameObjectUtility.AddControllerToGameObject<GDTribulationLeaderSkillItemUIController>(m_skillItem2);
		m_skillItemCtrls.Add(item);
		m_skillItemCtrls.Add(item2);
	}

	private void UpdateSkillList(ConfigDataGDTribulationLeaderInfo p1)
	{
		for (int i = 0; i < p1.SkillIds.Count && i < m_skillItemCtrls.Count; i++)
		{
			m_skillItemCtrls.get_Item(i).UpdateItem(p1.SkillIds.get_Item(i));
		}
		for (int j = p1.SkillIds.Count; j < m_skillItemCtrls.Count; j++)
		{
			m_skillItemCtrls.get_Item(j).UpdateItem(0);
		}
	}

	private void OnButtonClick()
	{
		EventOnClick?.Invoke(m_leaderId);
	}
}
