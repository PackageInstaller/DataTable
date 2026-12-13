using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Guild.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class GuildMisssionUIController : UIControllerBase
{
	private PlayerCurrencyUIController m_currencyCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CanvasGroup m_canvasGroup;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backButton;

	[AutoBind("./PlayerCurrency", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_playerCurrency;

	[AutoBind("./PanelList/NoneGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_noneGroup;

	[AutoBind("./PanelList/ListScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_scrollview;

	[AutoBind("./PanelList/MissionItemPrefab", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_scrollprefab;

	public event Action EventOnCloseBtnClick;

	public event Action<int> EventOnGetRewardBtnClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_backButton.onClick.AddListener(OnBackBtnClick);
		GameObjectUtility.AddControllerToGameObject<GuildMissionItemUIController>(m_scrollprefab.gameObject).gameObject.GetOrAddComponent<ScrollItemBaseUIController>();
		m_currencyCtrl = GameObjectUtility.AddControllerToGameObject<PlayerCurrencyUIController>(m_playerCurrency);
		m_currencyCtrl.InitCurrencyInfo(ShowCurrencyType.Gold, ShowCurrencyType.Crystal, ShowCurrencyType.Energy);
	}

	public override void Clear()
	{
		m_currencyCtrl.Clear();
		base.Clear();
	}

	public void SetBelongUITask(UITaskBase _1)
	{
		m_currencyCtrl.m_belongTask = _1;
	}

	public void ShowTaskInfo(List<ILBGuildProcessingMissionBase> _1, bool _1 = true, Action<bool> _1 = null)
	{
		if (_1)
		{
			m_stateCtrl.SetToUIStateExtra("Show", _1: false, _1: true, _1);
		}
		GuildUIUtil.SetCanvasGroupState(m_canvasGroup, true, true);
		m_currencyCtrl.UpdatePlayerResource();
		int num = _1?.Count ?? 0;
		GuildMissionItemUIController guildMissionItemUIController = null;
		m_noneGroup.SetActiveSafely(num == 0);
		GameObjectUtility.SetGameObjectChildrenActiveCount(m_scrollview.content.gameObject, num);
		for (int i = 0; i < num; i++)
		{
			if (m_scrollview.content.childCount > i)
			{
				guildMissionItemUIController = m_scrollview.content.GetChild(i).GetComponent<GuildMissionItemUIController>();
			}
			else
			{
				Transform transform = GameObjectInstanteUtil.Instantiate(m_scrollprefab, m_scrollview.content);
				transform.SetActiveSafely(_1: true);
				guildMissionItemUIController = transform.GetComponent<GuildMissionItemUIController>();
				guildMissionItemUIController.Init();
				guildMissionItemUIController.RegisterItemClickEvent(OnMissionGetRewardBtnClick);
			}
			guildMissionItemUIController.UpdateView(_1.get_Item(i));
		}
	}

	public void Close()
	{
		GuildUIUtil.SetCanvasGroupState(m_canvasGroup, false, true);
	}

	private void OnBackBtnClick()
	{
		if (EventOnCloseBtnClick != null)
		{
			EventOnCloseBtnClick();
		}
	}

	private void OnMissionGetRewardBtnClick(int _1)
	{
		if (EventOnGetRewardBtnClick != null)
		{
			EventOnGetRewardBtnClick(_1);
		}
	}
}
