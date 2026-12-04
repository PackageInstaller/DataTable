using System;
using System.Collections.Generic;
using CfgTable;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GameAOT;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_PlayerProfileSettingInfo : UIBaseNode
{
	protected class UIB_UIN_PlayerProfileSettingInfo
	{
		public ExButton button_Setting { get; protected set; }

		public GameObject playerHead { get; protected set; }

		public ExButton btnPlayerHead { get; protected set; }

		public GameObject playerInfo { get; protected set; }

		public ExButton btnPlayerName { get; protected set; }

		public RectTransform heroSkinNode { get; protected set; }

		public GameObject profileHeroPos { get; protected set; }

		public ExButton button_Card { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExButton>("button_Setting", out var value);
			button_Setting = value;
			__binding.TryGetVariableValue<GameObject>("playerHead", out var value2);
			playerHead = value2;
			__binding.TryGetVariableValue<ExButton>("btnPlayerHead", out var value3);
			btnPlayerHead = value3;
			__binding.TryGetVariableValue<GameObject>("playerInfo", out var value4);
			playerInfo = value4;
			__binding.TryGetVariableValue<ExButton>("btnPlayerName", out var value5);
			btnPlayerName = value5;
			__binding.TryGetVariableValue<RectTransform>("heroSkinNode", out var value6);
			heroSkinNode = value6;
			__binding.TryGetVariableValue<GameObject>("profileHeroPos", out var value7);
			profileHeroPos = value7;
			__binding.TryGetVariableValue<ExButton>("button_Card", out var value8);
			button_Card = value8;
		}
	}

	private UIN_PlayerProfileSettingPlayerInfo _playerInfo;

	private UIN_CommonPlayerHead _playerHead;

	private UIEntityViewHelper _heroSkinHelper;

	private ListScrollAdapter<UIN_PlayerProfileHeroPos> _heroPositionAdapter;

	private Action _openPlayerProfileEditHerosAction;

	private Dictionary<int, int> _showHeroPos = new Dictionary<int, int>();

	private UIMsgDispatcher currMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected UIB_UIN_PlayerProfileSettingInfo ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_PlayerProfileSettingInfo();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		_playerInfo = InitChildNode<UIN_PlayerProfileSettingPlayerInfo>(ui.playerInfo, showFollowParent: true);
		_playerHead = InitChildNode<UIN_CommonPlayerHead>(ui.playerHead, showFollowParent: true);
		_heroPositionAdapter = InitListScroll<UIN_PlayerProfileHeroPos>(ui.profileHeroPos, OnProfileHeroPosChanged);
		_heroPositionAdapter.InitSelectDispatcher(OnClickProfileHeroPos);
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
		_openPlayerProfileEditHerosAction = null;
		ClearHeroSkin();
	}

	protected override void AddUGUIListener()
	{
		ui.button_Setting.AddClickEvent(OnClickSetting);
		ui.btnPlayerHead.AddClickEvent(OnClickPlayerHead);
		ui.btnPlayerName.AddClickEvent(OnClickPlayerName);
		ui.button_Card.AddClickEvent(OnClickBtnCard);
	}

	protected override void AddMsgListeners()
	{
		currMsgDispatcher.AddListener<Dictionary<int, int>>(MsgEventType.PreviewPlayerProfileHerosSetting, OnPreviewPlayerProfileHeros);
	}

	protected override void OnDispose()
	{
		ClearHeroSkin();
	}

	public void Show(Action openPlayerProfileEditHerosAction)
	{
		Show();
		_openPlayerProfileEditHerosAction = openPlayerProfileEditHerosAction;
		InitShowHerosData();
		RefreshView();
	}

	private void OnPreviewPlayerProfileHeros(Dictionary<int, int> previewSettingHeros)
	{
		_showHeroPos = previewSettingHeros;
		_heroPositionAdapter.RefillCells(3);
		RefreshHeroSkin();
	}

	private void InitShowHerosData()
	{
		_showHeroPos.Clear();
		for (int i = 1; i <= 3; i++)
		{
			_showHeroPos.set_Item(i, (GameDataCenter.PlayerData.profileShowHeroes.TryGetValue(i, out var value) && value > 0) ? value : 0);
		}
	}

	public void RefreshView()
	{
		_playerInfo?.Refresh();
		_playerHead?.RefreshCurPlayer();
		_heroPositionAdapter.RefillCells(3);
		RefreshHeroSkin();
	}

	private void OnProfileHeroPosChanged(UIN_PlayerProfileHeroPos cell, int index)
	{
		int key = index + 1;
		HeroData heroData = null;
		if (_showHeroPos.TryGetValue(key, out var value) && value > 0)
		{
			GameDataCenter.PlayerData.hero.FindHeroDataByCid(value, out heroData);
		}
		cell.Show(heroData);
	}

	private void OnClickProfileHeroPos(int cellIndex, UIN_PlayerProfileHeroPos cell, bool isOn)
	{
		_openPlayerProfileEditHerosAction?.Invoke();
	}

	private void RefreshHeroSkin()
	{
		int value = 0;
		_showHeroPos.TryGetValue(1, out value);
		if (value <= 0 || !GameDataCenter.PlayerData.hero.FindHeroDataByCid(value, out var heroData) || heroData == null)
		{
			ClearHeroSkin();
			ui.heroSkinNode.gameObject.SetActive(value: false);
			return;
		}
		CfgSkin cfgSkin = TableCenter.skin.Get(heroData.cfgData.DefaultSkin);
		ui.heroSkinNode.gameObject.SetActive(value: true);
		if (_heroSkinHelper == null)
		{
			_heroSkinHelper = UIEntityViewHelper.NewFromPool();
		}
		_heroSkinHelper.ShowModel(cfgSkin.MiniL2D_fullPath, ui.heroSkinNode);
	}

	private void ClearHeroSkin()
	{
		_heroSkinHelper?.Put2Pool();
		_heroSkinHelper = null;
	}

	private void OnClickSetting()
	{
		OpenUI<UISetting>();
	}

	private void OnClickPlayerHead()
	{
		OpenUI<UIHeadSetting>();
	}

	private void OnClickPlayerName()
	{
		ChangeName().Forget();
	}

	private void OnClickBtnCard()
	{
		OpenUI<UIPlayerProfileCardEdit>();
	}

	private async UniTaskVoid ChangeName()
	{
		await OpenUIAsync<UIPlayerNameSetting>();
		UIPlayerNameSetting interactTaskUI = ManagerCenter.UI.GetInteractTaskUI<UIPlayerNameSetting>();
		if (interactTaskUI != null)
		{
			IQIGame.Onigao.Game.UIInteractResult<string> uIInteractResult = await interactTaskUI.AwaitOperation();
			if (uIInteractResult.type == IQIGame.Onigao.Game.UIInteractResultType.Success)
			{
				_playerInfo.SetNameText(uIInteractResult.value);
			}
		}
	}
}
