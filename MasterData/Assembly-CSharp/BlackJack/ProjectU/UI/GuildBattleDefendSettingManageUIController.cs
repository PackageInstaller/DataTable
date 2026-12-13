using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class GuildBattleDefendSettingManageUIController : GuildBattleDefendSettingBaseUIController
{
	private GuildBattleDefendSettingItemUIController m_exchangeItemCtrl1;

	private GuildBattleDefendSettingItemUIController m_exchangeItemCtrl2;

	[AutoBind("./Detail/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backButton;

	[AutoBind("./Detail/ArrangeButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_orderButton;

	[AutoBind("./Detail/CenterScrollView/Viewport/ChangeContent", AutoBindAttribute.InitState.NotInit, false)]
	public RectTransform m_exChangeContent;

	[AutoBind("./Detail/CenterScrollView/Viewport/ChangeContent", AutoBindAttribute.InitState.NotInit, false)]
	public GuildBattleManageExchangeUIController m_exchangeCtrl;

	[AutoBind("./Detail/CenterScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_centerScrollView;

	public event Action<bool, int> EventOnSwapButtonClick;

	public event Action EventOnExchangeAniEndClick;

	public event Action<int> EventOnCancelButtonClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_exchangeItemCtrl1 = UnityEngine.Object.Instantiate(m_itemObj, m_exChangeContent.transform).GetComponent<GuildBattleDefendSettingItemUIController>();
		m_exchangeItemCtrl2 = UnityEngine.Object.Instantiate(m_itemObj, m_exChangeContent.transform).GetComponent<GuildBattleDefendSettingItemUIController>();
		m_exchangeItemCtrl1.Init();
		m_exchangeItemCtrl2.Init();
		m_exChangeContent.SetActiveSafely(_1: false);
	}

	public override UIProcess GetShowOrCloseUIProcess(bool _1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_centerScrollView, _1 ? "Show" : "Close"));
	}

	public void ExchangeItem(int _1)
	{
		if (_1 >= m_formationInfoList.Count - 1)
		{
			return;
		}
		RectTransform content = m_scrollRect.content;
		m_exChangeContent.sizeDelta = content.sizeDelta;
		m_exChangeContent.anchoredPosition = content.anchoredPosition;
		GuildBattleDefendSettingItemUIController[] componentsInChildren = content.GetComponentsInChildren<GuildBattleDefendSettingItemUIController>();
		GuildBattleDefendSettingItemUIController guildBattleDefendSettingItemUIController = null;
		GuildBattleDefendSettingItemUIController guildBattleDefendSettingItemUIController2 = null;
		GuildBattleDefendSettingItemUIController[] array = componentsInChildren;
		foreach (GuildBattleDefendSettingItemUIController guildBattleDefendSettingItemUIController3 in array)
		{
			if (guildBattleDefendSettingItemUIController3.Index == _1)
			{
				guildBattleDefendSettingItemUIController = guildBattleDefendSettingItemUIController3;
			}
			else if (guildBattleDefendSettingItemUIController3.Index == _1 + 1)
			{
				guildBattleDefendSettingItemUIController2 = guildBattleDefendSettingItemUIController3;
			}
		}
		if (guildBattleDefendSettingItemUIController2 == null && guildBattleDefendSettingItemUIController == null)
		{
			return;
		}
		m_exchangeItemCtrl1.m_scrollItemCtrl.ItemIndex = _1 + 1;
		m_exchangeItemCtrl2.m_scrollItemCtrl.ItemIndex = _1;
		OnRewardItemFill(m_exchangeItemCtrl1);
		OnRewardItemFill(m_exchangeItemCtrl2);
		float spacing = content.GetComponent<VerticalLayoutGroup>().spacing;
		Vector2 vector = ((guildBattleDefendSettingItemUIController != null) ? guildBattleDefendSettingItemUIController.gameObject.GetComponent<RectTransform>().anchoredPosition : Vector2.zero);
		Vector2 vector2 = ((guildBattleDefendSettingItemUIController2 != null) ? guildBattleDefendSettingItemUIController2.gameObject.GetComponent<RectTransform>().anchoredPosition : Vector2.zero);
		if (guildBattleDefendSettingItemUIController == null)
		{
			vector = vector2 + new Vector2(0f, guildBattleDefendSettingItemUIController2.gameObject.GetComponent<RectTransform>().rect.height + spacing);
		}
		else if (guildBattleDefendSettingItemUIController2 == null)
		{
			vector2 = vector - new Vector2(0f, guildBattleDefendSettingItemUIController.gameObject.GetComponent<RectTransform>().rect.height + spacing);
		}
		RectTransform component = m_exchangeItemCtrl1.gameObject.GetComponent<RectTransform>();
		RectTransform component2 = m_exchangeItemCtrl2.gameObject.GetComponent<RectTransform>();
		component.anchoredPosition = vector;
		component2.anchoredPosition = vector2;
		m_exChangeContent.SetActiveSafely(_1: true);
		guildBattleDefendSettingItemUIController.HideItem();
		guildBattleDefendSettingItemUIController2.HideItem();
		m_exchangeCtrl.ExchangeItem(component, component2, spacing, () =>
		{
			m_exChangeContent.SetActiveSafely(_1: false);
			if (EventOnExchangeAniEndClick != null)
			{
				EventOnExchangeAniEndClick();
			}
		});
	}

	protected override void OnPoolObjectCreated(string _1, GameObject _1)
	{
		if (!("GuildBattleDefendSettingItem" != _1))
		{
			GuildBattleDefendSettingItemUIController component = _1.GetComponent<GuildBattleDefendSettingItemUIController>();
			component.Init();
			component.RegisterItemNeedFillEvent(OnRewardItemFill);
			component.EventOnSwapButtonClick += OnSwapButtonClick;
			component.EventOnSelectButtonClick += OnSelectButtonClick;
			component.EventOnCancelButtonClick += OnCancelButtonClick;
		}
	}

	private new void OnRewardItemFill(UIControllerBase _1)
	{
		GuildBattleDefendSettingItemUIController guildBattleDefendSettingItemUIController = _1 as GuildBattleDefendSettingItemUIController;
		if (!(guildBattleDefendSettingItemUIController == null) && m_formationInfoList.Count > guildBattleDefendSettingItemUIController.Index)
		{
			guildBattleDefendSettingItemUIController.UpdateItem(m_formationInfoList.get_Item(guildBattleDefendSettingItemUIController.Index), GuildBattleUtil.CanEditDefFormation(), m_selectIndex == guildBattleDefendSettingItemUIController.Index, true, true);
		}
	}

	protected override int GetStartIndex()
	{
		for (int i = 0; i < m_formationInfoList.Count; i++)
		{
			if (m_formationInfoList.get_Item(i) != null)
			{
				m_selectIndex = i;
				return i;
			}
		}
		m_selectIndex = 0;
		return 0;
	}

	private void OnSwapButtonClick(bool _1, int _1)
	{
		if (EventOnSwapButtonClick != null)
		{
			EventOnSwapButtonClick(_1, _1);
		}
	}

	private void OnCancelButtonClick(int _1)
	{
		if (EventOnCancelButtonClick != null)
		{
			EventOnCancelButtonClick(_1);
		}
	}
}
