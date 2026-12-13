using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class HotSpringSpectrumItemUICtrl : UIControllerBase
{
	public Action<HotSpringSpectrumItemUICtrl> EventOnClick;

	public ShowRewardListInfo m_info;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_state;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_btn;

	[AutoBind("./ItemIcon", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_itemIcon;

	[AutoBind("./Num", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_num;

	[AutoBind("./Gotton", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_gotton;

	[AutoBind("./LevelValueText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_levelValueText;

	[AutoBind("./NameText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_nameText;

	public void ShowItem(ShowRewardListInfo _1)
	{
		m_info = _1;
		ShowInternal();
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_btn.onClick.AddListener(OnClick);
	}

	private void ShowInternal()
	{
		if (m_info.m_showItems.Count > 0)
		{
			m_itemIcon.sprite = AssetUtility.GetSprite(m_info.m_showItems.get_Item(0).ItemConfig.ItemIcon);
			m_num.text = m_info.m_showItems.get_Item(0).m_count.ToString();
		}
		m_gotton.SetActive(m_info.m_isReceive);
		m_nameText.text = m_info.m_title;
		m_levelValueText.text = m_info.m_level.ToString();
		ILBSpringFestivalOperationalBase festivalInfo = FestivalUtility.GetFestivalInfo();
		bool flag = FestivalSpUtils.CanReceiveReward(out var _);
		if ((m_info.m_level == festivalInfo._0024sje()) & flag)
		{
			m_state.SetToUIStateExtra("CanGet");
		}
		else if (festivalInfo._0024sje() > m_info.m_level)
		{
			m_state.SetToUIStateExtra("Gotten");
		}
		else
		{
			m_state.SetToUIStateExtra("Normal");
		}
	}

	private void OnClick()
	{
		if (EventOnClick != null)
		{
			EventOnClick(this);
		}
	}
}
