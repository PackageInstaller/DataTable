using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class PlayerCardBadgeChangeUIController : UIControllerBase
{
	public enum ButtonType
	{
		None,
		Equip,
		Replace,
		TakeOff
	}

	public Action<PlayerCardBadgeChangeItemUIController> EventOnItemClicked;

	public Action EventOnEquipButtonClicked;

	public BusinessCard m_businessCard;

	private GameObjectPool<PlayerCardBadgeChangeItemUIController> m_itemPool = new GameObjectPool<PlayerCardBadgeChangeItemUIController>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_badgePanelUIState;

	[AutoBind("./SelectBadgePanel/RightGroup/CloseButton2", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_badgeCloseButton;

	[AutoBind("./SelectBadgePanel/RightGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_rightGroup;

	[AutoBind("./SelectBadgePanel/RightGroup/Detail/TitleGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_badgeTitleText;

	[AutoBind("./SelectBadgePanel/RightGroup/Detail/Badge/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public RectTransform m_badgeIconImage;

	[AutoBind("./SelectBadgePanel/RightGroup/Detail/DescriptionText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_badgeDescriptionText;

	[AutoBind("./SelectBadgePanel/RightGroup/Detail/AccessDetailGroup/AccessText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_badgeAccessText;

	[AutoBind("./SelectBadgePanel/RightGroup/Detail/NotGetText", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_badgeNotGotObj;

	[AutoBind("./SelectBadgePanel/RightGroup/Detail/DateTextGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_badgeGotObj;

	[AutoBind("./SelectBadgePanel/RightGroup/Detail/DateTextGroup/DateText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_badgeGotDateText;

	[AutoBind("./SelectBadgePanel/RightGroup/Detail/ReplaceButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_replaceButton;

	[AutoBind("./SelectBadgePanel/RightGroup/Detail/EquipedButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_equipedButton;

	[AutoBind("./SelectBadgePanel/RightGroup/Detail/TakeOffButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_takeOffButton;

	[AutoBind("./SelectBadgePanel/RightGroup/Detail/EquipedButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_badgeEquipedButtonUIState;

	[AutoBind("./SelectBadgePanel/LeftGroup/ScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_scrollView;

	[AutoBind("./SelectBadgePanel/LeftGroup/ScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_content;

	[AutoBind("./SelectBadgePanel/LeftGroup/ScrollView/Viewport/Content/Badge1", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_badgeItem;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_itemPool.Setup(m_badgeItem, m_content);
		m_badgeItem.SetActive(value: false);
		SetButtonClickListener("m_replaceButton", OnEquipButtonClicked);
		SetButtonClickListener("m_equipedButton", OnEquipButtonClicked);
		SetButtonClickListener("m_takeOffButton", OnEquipButtonClicked);
	}

	public UIProcess GetShowOrCloseUIProcess(bool _1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_badgePanelUIState, _1 ? "Show" : "Close", false, true));
	}

	public bool IsPlaneOpen()
	{
		return m_badgePanelUIState.CheckCurrentUIState("Show");
	}

	public PlayerCardBadgeChangeItemUIController UpdateView(BusinessCard _1, int _1)
	{
		PlayerCardBadgeChangeItemUIController result = null;
		m_itemPool.Deactive();
		m_businessCard = _1;
		List<ConfigDataBadgeInfo> list = new List<ConfigDataBadgeInfo>();
		foreach (KeyValuePair<int, ConfigDataBadgeInfo> item in ConfigDataLoader.Instance.GetAllConfigDataBadgeInfo())
		{
			if (!item.Value.IsHide)
			{
				list.Add(item.Value);
			}
		}
		IDictionary<int, DateTime> unlockedList = GameStaticVar.gamePlayer._0024QjD();
		list.Sort((ConfigDataBadgeInfo configDataBadgeInfo, ConfigDataBadgeInfo configDataBadgeInfo2) =>
		{
			if (unlockedList.ContainsKey(configDataBadgeInfo.ID) == unlockedList.ContainsKey(configDataBadgeInfo2.ID))
			{
				return configDataBadgeInfo.SortID - configDataBadgeInfo2.SortID;
			}
			return (!unlockedList.ContainsKey(configDataBadgeInfo.ID)) ? 1 : (-1);
		});
		foreach (ConfigDataBadgeInfo item2 in list)
		{
			bool _2 = false;
			PlayerCardBadgeChangeItemUIController playerCardBadgeChangeItemUIController = m_itemPool.Allocate(out _2);
			if (_2)
			{
				playerCardBadgeChangeItemUIController.SetButtonClickListener("m_button", OnItemClicked);
			}
			playerCardBadgeChangeItemUIController.UpdateView(item2, unlockedList.ContainsKey(item2.ID));
			playerCardBadgeChangeItemUIController.SetEquiped(_1: false);
			playerCardBadgeChangeItemUIController.SetSelected(_1: false);
			if (_1.CardInfo.EquipBadges.get_Item(_1).Key == item2.ID)
			{
				result = playerCardBadgeChangeItemUIController;
			}
		}
		UpdateEquipItemState(_1.CardInfo.EquipBadges);
		return result;
	}

	public void UpdateBadgeInfo(PlayerCardBadgeChangeItemUIController _1, int _1)
	{
		if (_1 != null)
		{
			m_rightGroup.SetToUIStateExtra("Normal");
			m_badgeTitleText.text = ConfigDataUtils._0024MGb(_1.BadgeInfo.NameStrKey);
			m_badgeDescriptionText.text = ConfigDataUtils._0024MGb(_1.BadgeInfo.DescStrKey);
			m_badgeAccessText.text = ConfigDataUtils._0024MGb(_1.BadgeInfo.SourceStrKey);
			UIUtility.SetPlayerBadge(m_badgeIconImage, _1.BadgeInfo.ID);
			if (GameStaticVar.gamePlayer._0024QjD().ContainsKey(_1.BadgeInfo.ID))
			{
				m_badgeNotGotObj.SetActiveSafely(_1: false);
				m_badgeGotObj.SetActiveSafely(_1: true);
				m_badgeGotDateText.text = UIUtility.DateTimeToString(GameStaticVar.gamePlayer._0024QjD().get_Item(_1.BadgeInfo.ID));
				if (GameStaticVar.gamePlayer._0024GyD().EquipBadges.get_Item(_1).Key == _1.BadgeInfo.ID)
				{
					UpdateButton(ButtonType.TakeOff);
				}
				else if (!GameStaticVar.gamePlayer._0024GyD().EquipBadges.Exists((KeyValuePair<int, DateTime> keyValuePair) => keyValuePair.Key == _1.BadgeInfo.ID))
				{
					UpdateButton(ButtonType.Equip);
				}
				else
				{
					UpdateButton(ButtonType.Replace);
				}
			}
			else
			{
				m_badgeNotGotObj.SetActiveSafely(_1: true);
				m_badgeGotObj.SetActiveSafely(_1: false);
				UpdateButton(ButtonType.None);
			}
		}
		else
		{
			m_rightGroup.SetToUIStateExtra("None");
		}
	}

	public void UpdateEquipItemState(List<KeyValuePair<int, DateTime>> _1)
	{
		foreach (PlayerCardBadgeChangeItemUIController item in m_itemPool.GetList())
		{
			item.SetEquiped(_1.Exists((KeyValuePair<int, DateTime> keyValuePair) => keyValuePair.Key == item.BadgeInfo.ID));
		}
	}

	private void OnItemClicked(UIControllerBase _1)
	{
		PlayerCardBadgeChangeItemUIController playerCardBadgeChangeItemUIController = _1 as PlayerCardBadgeChangeItemUIController;
		if (playerCardBadgeChangeItemUIController != null && EventOnItemClicked != null)
		{
			EventOnItemClicked(playerCardBadgeChangeItemUIController);
		}
	}

	private void OnEquipButtonClicked(UIControllerBase _1)
	{
		if (EventOnEquipButtonClicked != null)
		{
			EventOnEquipButtonClicked();
		}
	}

	private void UpdateButton(ButtonType _1)
	{
		switch (_1)
		{
		case ButtonType.None:
			m_replaceButton.SetActiveSafely(_1: false);
			m_equipedButton.SetActiveSafely(_1: false);
			m_takeOffButton.SetActiveSafely(_1: false);
			break;
		case ButtonType.Equip:
			m_replaceButton.SetActiveSafely(_1: false);
			m_equipedButton.SetActiveSafely(_1: true);
			m_takeOffButton.SetActiveSafely(_1: false);
			break;
		case ButtonType.TakeOff:
			m_replaceButton.SetActiveSafely(_1: false);
			m_equipedButton.SetActiveSafely(_1: false);
			m_takeOffButton.SetActiveSafely(_1: true);
			break;
		case ButtonType.Replace:
			m_replaceButton.SetActiveSafely(_1: true);
			m_equipedButton.SetActiveSafely(_1: false);
			m_takeOffButton.SetActiveSafely(_1: false);
			break;
		}
	}
}
