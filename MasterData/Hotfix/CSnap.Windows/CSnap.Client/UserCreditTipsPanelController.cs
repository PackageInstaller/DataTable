using System;
using CSnap.Core;
using CSnap.UIFramework;
using Model;
using ProtoObject;
using cfg.common;

namespace CSnap.Client;

public class UserCreditTipsPanelController : APanelController
{
	private MonoUserCreditTipsPanelController monoData;

	private ReputationBase _curData;

	protected override void OnOpen()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoUserCreditTipsPanelController>();
		}
		Signals.Get<CreditMessageBoxSignal>().AddListener(RefreshUI);
	}

	protected override void OnClose()
	{
		Signals.Get<CreditMessageBoxSignal>().RemoveListener(RefreshUI);
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
	}

	public void RefreshUI(ReputationBase data)
	{
		if (data == null)
		{
			CloseUI();
		}
		_curData = data;
		CreditBehaviorEvent creditBehaviorEvent = PbConfigManager.GetTables().TbCreditBehaviorEvent.Get(data.Id);
		string language = LocalizationManager.Instance.GetLanguage(33494uL);
		string language2 = LocalizationManager.Instance.GetLanguage((ulong)creditBehaviorEvent.DescId);
		monoData.txtContent.text = string.Format(language, ConvertTimestampToDateTime(data.EffectiveTime).ToString("yyyy/MM/dd"), language2, creditBehaviorEvent.Delta, "");
	}

	private void OnBtnBgClick()
	{
	}

	private void OnBtnCancelClick()
	{
		CloseUI();
		ModelFacade4Lobby.GetModel<ModelReputation>().Req_AppealRecord(_curData.Guid);
	}

	private void OnBtnCommonClick()
	{
		CloseUI();
		UIUserInfoParamData uIUserInfoParamData = new UIUserInfoParamData();
		if (_curData.SettlementGuid != 0)
		{
			uIUserInfoParamData.tabIndex = 1;
		}
		else
		{
			uIUserInfoParamData.tabIndex = 4;
		}
		if (MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen("UserInfoWindowController"))
		{
			Signals.Get<UserInfoWindowRefresh>().Dispatch(uIUserInfoParamData);
		}
		else
		{
			MonoSingleton<UIViewManager>.Instance.OpenScreen("UserInfoWindowController", uIUserInfoParamData);
		}
	}

	private void OnBtnConfirmClick()
	{
		CloseUI();
	}

	public static DateTime ConvertTimestampToDateTime(long timestamp)
	{
		return new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc).AddMilliseconds(timestamp);
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoUserCreditTipsPanelController>();
		}
	}

	protected override void AddListeners()
	{
		monoData.btnBg.onClick.AddListener(OnBtnBgClick);
		monoData.btnCancel.onClick.AddListener(OnBtnCancelClick);
		monoData.btnCommon.onClick.AddListener(OnBtnCommonClick);
		monoData.btnConfirm.onClick.AddListener(OnBtnConfirmClick);
	}

	protected override void RemoveListeners()
	{
		monoData.btnBg.onClick.RemoveListener(OnBtnBgClick);
		monoData.btnCancel.onClick.RemoveListener(OnBtnCancelClick);
		monoData.btnCommon.onClick.RemoveListener(OnBtnCommonClick);
		monoData.btnConfirm.onClick.RemoveListener(OnBtnConfirmClick);
	}
}
