using System;
using CSnap.Core;
using CSnap.Setting;
using CSnap.UIFramework;
using Model;
using ProtoObject;
using cfg.common;

namespace CSnap.Client;

public class ViolationNoticePopPanelController : APanelController
{
	private MonoViolationNoticePopPanelController monoData;

	private ReputationBase _curData;

	protected override void OnOpen()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoViolationNoticePopPanelController>();
		}
		Signals.Get<CreditMessageBoxSignal>().AddListener(RefreshUI);
		monoData.btnAppeal.gameObject.SetActive(value: false);
		if (Data != null)
		{
			ReputationParamData reputationParamData = (ReputationParamData)Data;
			RefreshUI(reputationParamData.data);
		}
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
		monoData.scrollContent.transform.GetChild(0).GetChild(0).GetComponent<UITextMeshPro>()
			.text = string.Format(language, ConvertTimestampToDateTime(data.EffectiveTime).ToString("yyyy/MM/dd"), language2, -(creditBehaviorEvent.Delta / 100), "");
	}

	private void OnBtnBgClick()
	{
	}

	private void OnBtnAppealClick()
	{
		CloseEvent();
		ModelFacade4Lobby.GetModel<ModelReputation>().Req_AppealRecord(_curData.Guid);
		if (!RuntimeSetting<GameSetting>.inst.EnterLocalDS)
		{
			MonoSingleton<ChannelSDKManager>.Instance.ClearCustomerServiceMsg();
			MonoSingleton<ChannelSDKManager>.Instance.OpenCustomerService();
		}
	}

	private void OnBtnDetailsClick()
	{
		CloseEvent();
		UIUserInfoParamData uIUserInfoParamData = new UIUserInfoParamData();
		if (_curData.SettlementGuid != 0)
		{
			ModelPerformanceHistory model = ModelFacade4Lobby.GetModel<ModelPerformanceHistory>();
			ModelPlayer model2 = ModelFacade4All.GetModel<ModelPlayer>();
			if (model != null)
			{
				uint userId = model2.UserData.userId;
				model.CS_QuerySettlementDetail(userId, _curData.SettlementGuid);
			}
		}
		else
		{
			uIUserInfoParamData.tabIndex = 4;
			if (MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen("UserInfoWindowController"))
			{
				Signals.Get<UserInfoWindowRefresh>().Dispatch(uIUserInfoParamData);
			}
			else
			{
				MonoSingleton<UIViewManager>.Instance.OpenScreen("UserInfoWindowController", uIUserInfoParamData);
			}
		}
	}

	private void OnBtnKnowClick()
	{
		CloseEvent();
	}

	private void CloseEvent()
	{
		CloseUI();
		ModelFacade4Lobby.GetModel<ModelReputation>().Req_LookAppealRecord(_curData.Guid);
		ModelFacade4Lobby.GetModel<ModelReputation>().CheckShowTips();
	}

	public static DateTime ConvertTimestampToDateTime(long timestamp)
	{
		return new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc).AddMilliseconds(timestamp);
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoViolationNoticePopPanelController>();
		}
	}

	protected override void AddListeners()
	{
		monoData.btnBg.onClick.AddListener(OnBtnBgClick);
		monoData.btnAppeal.onClick.AddListener(OnBtnAppealClick);
		monoData.btnDetails.onClick.AddListener(OnBtnDetailsClick);
		monoData.btnKnow.onClick.AddListener(OnBtnKnowClick);
	}

	protected override void RemoveListeners()
	{
		monoData.btnBg.onClick.RemoveListener(OnBtnBgClick);
		monoData.btnAppeal.onClick.RemoveListener(OnBtnAppealClick);
		monoData.btnDetails.onClick.RemoveListener(OnBtnDetailsClick);
		monoData.btnKnow.onClick.RemoveListener(OnBtnKnowClick);
	}
}
