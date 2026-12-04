using System;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GameAOT;
using NetProtocol.Client;

namespace IQIGame.Onigao.GamePlay;

public class UIExchangeCode : UIBaseWindow
{
	protected class UIB_UIExchangeCode
	{
		public ExInputField inputField { get; protected set; }

		public ExButton btnClose { get; protected set; }

		public ExButton btnConfirm { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExInputField>("inputField", out var value);
			inputField = value;
			__binding.TryGetVariableValue<ExButton>("btnClose", out var value2);
			btnClose = value2;
			__binding.TryGetVariableValue<ExButton>("btnConfirm", out var value3);
			btnConfirm = value3;
		}
	}

	private static UICreateConfig _createConfig = new UICreateConfig
	{
		prefabName = "UIExchangeCode",
		layer = EUILayer.Middle
	};

	private bool _useGiftCodeRequest;

	public override IUICreateConfig createConfig => _createConfig;

	protected UIB_UIExchangeCode ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIExchangeCode();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		ui.btnConfirm.durationNextClickTime = 1f;
	}

	protected override void OnShow(UIBaseData data)
	{
	}

	protected override void OnHide()
	{
	}

	protected override UIBaseData OnGetLeaveData()
	{
		return null;
	}

	protected override void AddUGUIListener()
	{
		ui.btnClose.AddClickEvent(Close);
		ui.btnConfirm.AddClickEvent(OnClickBtnConfirm);
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
	}

	private void OnClickBtnConfirm()
	{
		if (!_useGiftCodeRequest)
		{
			SendExchange().Forget();
		}
	}

	private async UniTaskVoid SendExchange()
	{
		string text = ui.inputField.text;
		if (string.IsNullOrEmpty(text))
		{
			return;
		}
		try
		{
			_useGiftCodeRequest = true;
			CNetPlayer.UseGiftCodeResultData useGiftCodeResultData = await PlayerModule.NetCore.CS_useGiftCode(text);
			if (useGiftCodeResultData.IsSuccess)
			{
				Close();
			}
			else if (useGiftCodeResultData.code == 110010)
			{
				NoticeModule.ShowNoticeNoCall(20192);
			}
			else if (useGiftCodeResultData.code == 10010)
			{
				NoticeModule.ShowNoticeNoCall(20193);
			}
		}
		catch (Exception)
		{
		}
		finally
		{
			_useGiftCodeRequest = false;
		}
	}
}
