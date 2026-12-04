using System;
using CfgTable;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GameAOT;
using NetProtocol.POD;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIPlayerProfileCardDisplay : UIBaseWindow
{
	protected class UIB_UIPlayerProfileCardDisplay
	{
		public RectTransform panel_PrefabRoot { get; protected set; }

		public ExButton button_Close { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<RectTransform>("panel_PrefabRoot", out var value);
			panel_PrefabRoot = value;
			__binding.TryGetVariableValue<ExButton>("button_Close", out var value2);
			button_Close = value2;
		}
	}

	private static UICreateConfig _createConfig = new UICreateConfig
	{
		prefabName = "UIPlayerProfileCardDisplay",
		layer = EUILayer.Normal
	};

	private UIN_PlayerProfileCardInfo _playerProfileCardInfo;

	private PlayerProfilePOD _playerProfileShowData;

	private SChatPOD _chatPOD;

	public override IUICreateConfig createConfig => _createConfig;

	protected UIB_UIPlayerProfileCardDisplay ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIPlayerProfileCardDisplay();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
	}

	protected override void OnShow(UIBaseData data)
	{
		if (data is UD_PlayerProfileCardDisplay uD_PlayerProfileCardDisplay)
		{
			_playerProfileShowData = uD_PlayerProfileCardDisplay.playerProfileShow;
			_chatPOD = uD_PlayerProfileCardDisplay.chatPod;
		}
		if (_playerProfileShowData != null)
		{
			int key = ((_playerProfileShowData.currProfileCardTheme > 0) ? _playerProfileShowData.currProfileCardTheme : 1001);
			CfgPlayerProfileCard card = TableCenter.playerProfileCard.Get(key);
			LoadCardPreview(card).Forget();
		}
	}

	protected override void OnHide()
	{
	}

	protected override void AddUGUIListener()
	{
		ui.button_Close.AddClickEvent(OnBtnClose);
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
	}

	private async UniTaskVoid LoadCardPreview(CfgPlayerProfileCard card)
	{
		_playerProfileCardInfo?.Hide();
		try
		{
			_playerProfileCardInfo = await InitChildNodeAsync<UIN_PlayerProfileCardInfo>(card.Prefab_fullPath, ui.panel_PrefabRoot);
			_playerProfileCardInfo?.Show(_playerProfileShowData, _chatPOD);
		}
		catch (OperationCanceledException)
		{
		}
		catch (Exception e)
		{
			LogGame.LogException(e);
		}
	}

	private void OnBtnClose()
	{
		Close();
	}
}
