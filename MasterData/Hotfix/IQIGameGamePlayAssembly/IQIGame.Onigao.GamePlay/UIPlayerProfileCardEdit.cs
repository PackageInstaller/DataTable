using System;
using System.Collections.Generic;
using CfgTable;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GameAOT;
using NetProtocol.Client;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIPlayerProfileCardEdit : UIBaseWindow
{
	protected class UIB_UIPlayerProfileCardEdit
	{
		public RectTransform panel_PrefabRoot { get; protected set; }

		public GameObject profileCardMould { get; protected set; }

		public ExText text_Name { get; protected set; }

		public ExButton button_Use { get; protected set; }

		public GameObject tag_Using { get; protected set; }

		public GameObject tag_Lock { get; protected set; }

		public ExButton button_HideSkinList { get; protected set; }

		public GameObject panel_SkinList { get; protected set; }

		public ExButton button_Close { get; protected set; }

		public ExText text_Lock { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<RectTransform>("panel_PrefabRoot", out var value);
			panel_PrefabRoot = value;
			__binding.TryGetVariableValue<GameObject>("profileCardMould", out var value2);
			profileCardMould = value2;
			__binding.TryGetVariableValue<ExText>("text_Name", out var value3);
			text_Name = value3;
			__binding.TryGetVariableValue<ExButton>("button_Use", out var value4);
			button_Use = value4;
			__binding.TryGetVariableValue<GameObject>("tag_Using", out var value5);
			tag_Using = value5;
			__binding.TryGetVariableValue<GameObject>("tag_Lock", out var value6);
			tag_Lock = value6;
			__binding.TryGetVariableValue<ExButton>("button_HideSkinList", out var value7);
			button_HideSkinList = value7;
			__binding.TryGetVariableValue<GameObject>("panel_SkinList", out var value8);
			panel_SkinList = value8;
			__binding.TryGetVariableValue<ExButton>("button_Close", out var value9);
			button_Close = value9;
			__binding.TryGetVariableValue<ExText>("text_Lock", out var value10);
			text_Lock = value10;
		}
	}

	private static UICreateConfig _createConfig = new UICreateConfig
	{
		prefabName = "UIPlayerProfileCardEdit",
		layer = EUILayer.Normal
	};

	private int _currentProfileCardCid;

	private UIN_PlayerProfileCardInfo _playerProfileCardInfo;

	private ListScrollAdapter<UIN_PlayerProfileEditCard> _cardList;

	private readonly List<int> _visibleCards = new List<int>();

	private bool _isShowList;

	private bool _isSettingProfileCardTheme;

	public override IUICreateConfig createConfig => _createConfig;

	protected UIB_UIPlayerProfileCardEdit ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIPlayerProfileCardEdit();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		_cardList = InitListScroll<UIN_PlayerProfileEditCard>(ui.profileCardMould, OnRefreshCardItem);
		_cardList.InitSelector(UnitSelectType.ByExToggle, OnSelectCardItem);
	}

	protected override void OnShow(UIBaseData data)
	{
		_isShowList = false;
		_currentProfileCardCid = Singleton<PlayerProfileModule>.Instance.GetCurrentProfileCardTheme();
		RefreshView();
	}

	protected override void OnHide()
	{
	}

	protected override void AddUGUIListener()
	{
		ui.button_Use.AddClickEvent(OnClickUse);
		ui.button_Close.AddClickEvent(OnClickClose);
		ui.button_HideSkinList.AddClickEvent(OnClickHideSkinList);
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
	}

	private void RefreshView()
	{
		RefreshPanelNode();
		_visibleCards.Clear();
		foreach (CfgPlayerProfileCard data in TableCenter.playerProfileCard.DataList)
		{
			if (data.IsShow)
			{
				_visibleCards.Add(data.Id);
			}
		}
		_visibleCards.Sort(CustomSort);
		int selectIndex = 0;
		if (_currentProfileCardCid > 0)
		{
			selectIndex = ((_visibleCards.IndexOf(_currentProfileCardCid) != -1) ? _visibleCards.IndexOf(_currentProfileCardCid) : 0);
		}
		_cardList.RefillCells(_visibleCards.Count, selectIndex);
	}

	private int CustomSort(int a, int b)
	{
		bool flag = Singleton<PlayerProfileModule>.Instance.CheckProfileCardThemeIsUnlock(a);
		bool flag2 = Singleton<PlayerProfileModule>.Instance.CheckProfileCardThemeIsUnlock(b);
		if (flag != flag2)
		{
			if (!flag)
			{
				return 1;
			}
			return -1;
		}
		return TableCenter.playerProfileCard.Get(a).Sort.CompareTo(TableCenter.playerProfileCard.Get(b).Sort);
	}

	private void OnRefreshCardItem(UIN_PlayerProfileEditCard item, int index)
	{
		item.Show(_visibleCards.get_Item(index));
	}

	private void OnSelectCardItem(int index, UIN_PlayerProfileEditCard node, bool isOn)
	{
		if (isOn)
		{
			_currentProfileCardCid = _visibleCards.get_Item(index);
			RefreshSelectedCard();
		}
	}

	private void RefreshSelectedCard()
	{
		CfgPlayerProfileCard cfgPlayerProfileCard = TableCenter.playerProfileCard.Get(_currentProfileCardCid);
		ui.text_Name.text = cfgPlayerProfileCard.Name;
		ui.text_Lock.text = cfgPlayerProfileCard.LockDesc;
		bool flag = Singleton<PlayerProfileModule>.Instance.CheckProfileCardThemeIsUnlock(_currentProfileCardCid);
		int currentProfileCardTheme = Singleton<PlayerProfileModule>.Instance.GetCurrentProfileCardTheme();
		ui.tag_Lock.SetActive(!flag);
		ui.tag_Using.SetActive(_currentProfileCardCid == currentProfileCardTheme);
		ui.button_Use.SetActive((!_isSettingProfileCardTheme & flag) && _currentProfileCardCid != currentProfileCardTheme);
		LoadCardPreview(cfgPlayerProfileCard).Forget();
	}

	private void OnClickHideSkinList()
	{
		_isShowList = false;
		RefreshPanelNode();
	}

	private void RefreshPanelNode()
	{
		ui.panel_SkinList.SetActive(_isShowList);
		ui.button_HideSkinList.SetActive(_isShowList);
	}

	private void OnClickUse()
	{
		if (!_isSettingProfileCardTheme)
		{
			SetProfileCardTheme().Forget();
		}
	}

	private async UniTask SetProfileCardTheme()
	{
		if (_isSettingProfileCardTheme)
		{
			return;
		}
		int requestProfileCardCid = _currentProfileCardCid;
		if (requestProfileCardCid <= 0)
		{
			return;
		}
		_isSettingProfileCardTheme = true;
		ui.button_Use.SetActive(isActive: false);
		try
		{
			CNetPlayer.SetProfileCardThemeResultData setProfileCardThemeResultData = await PlayerModule.NetCore.CS_setProfileCardTheme(requestProfileCardCid);
			if (!setProfileCardThemeResultData.IsCanceled && setProfileCardThemeResultData.IsSuccess)
			{
				Singleton<PlayerProfileModule>.Instance.UpdateCurrentProfileCardTheme(requestProfileCardCid);
			}
		}
		finally
		{
			_isSettingProfileCardTheme = false;
			if (!isDisposed && isActive)
			{
				RefreshSelectedCard();
				_cardList.RefreshCells();
			}
		}
	}

	private void OnClickClose()
	{
		Close();
	}

	private async UniTaskVoid LoadCardPreview(CfgPlayerProfileCard card)
	{
		_playerProfileCardInfo?.Hide();
		try
		{
			_playerProfileCardInfo = await InitChildNodeAsync<UIN_PlayerProfileCardInfo>(card.Prefab_fullPath, ui.panel_PrefabRoot);
			_playerProfileCardInfo?.Show(GameDataCenter.PlayerData, DressUp);
		}
		catch (OperationCanceledException)
		{
		}
		catch (Exception e)
		{
			LogGame.LogException(e);
		}
	}

	private void DressUp()
	{
		_isShowList = true;
		RefreshPanelNode();
	}
}
