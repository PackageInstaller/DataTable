using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_SettingOther : UIBaseNode
{
	protected class UIB_UIN_SettingOther
	{
		public ExButton btnClaimExchangeGift { get; protected set; }

		public ExButton btnUserProtocol { get; protected set; }

		public ExButton btnPrivateProtocol { get; protected set; }

		public ExButton btnForum { get; protected set; }

		public ExButton btnCustomService { get; protected set; }

		public ExButton btnClearCache { get; protected set; }

		public ExButton btnRepairAssets { get; protected set; }

		public ExButton button_Exchange { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExButton>("btnClaimExchangeGift", out var value);
			btnClaimExchangeGift = value;
			__binding.TryGetVariableValue<ExButton>("btnUserProtocol", out var value2);
			btnUserProtocol = value2;
			__binding.TryGetVariableValue<ExButton>("btnPrivateProtocol", out var value3);
			btnPrivateProtocol = value3;
			__binding.TryGetVariableValue<ExButton>("btnForum", out var value4);
			btnForum = value4;
			__binding.TryGetVariableValue<ExButton>("btnCustomService", out var value5);
			btnCustomService = value5;
			__binding.TryGetVariableValue<ExButton>("btnClearCache", out var value6);
			btnClearCache = value6;
			__binding.TryGetVariableValue<ExButton>("btnRepairAssets", out var value7);
			btnRepairAssets = value7;
			__binding.TryGetVariableValue<ExButton>("button_Exchange", out var value8);
			button_Exchange = value8;
		}
	}

	protected UIB_UIN_SettingOther ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_SettingOther();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
	}

	protected override void AddUGUIListener()
	{
		ui.btnUserProtocol.onClick.AddListener(OnBtnUserProtocol);
		ui.btnPrivateProtocol.onClick.AddListener(OnBtnPrivateProtocol);
		ui.button_Exchange.onClick.AddListener(OnBtnExchange);
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
	}

	private void OnBtnPrivateProtocol()
	{
		Application.OpenURL(APIUISettings.PrivateProtocolURL);
	}

	private void OnBtnUserProtocol()
	{
		Application.OpenURL(APIUISettings.UserProtocolURL);
	}

	private void OnBtnExchange()
	{
		OpenUI<UIExchangeCode>();
	}
}
