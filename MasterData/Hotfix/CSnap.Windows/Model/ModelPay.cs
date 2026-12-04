#define LOG_PUBLISH
using System.Collections.Generic;
using System.Linq;
using CSnap.Client;
using CSnap.Core;
using Google.Protobuf;
using Newtonsoft.Json;
using ProtoCsmsg;
using cfg.common;

namespace Model;

public class ModelPay : ModelBase
{
	private List<int> _rechargeRebateList = new List<int>();

	protected override void Ctor()
	{
		BindServerMessage(typeof(SC_SdkPayCheck), _realPaymentBehavior);
		BindServerMessage(typeof(SC_RechargeRebate), On_SC_RechargeRebate);
		BindServerMessage(typeof(SC_RechargeSuccess), On_SC_RechargeSuccess);
		Signals.Get<RefreshStoreRechargeRebateSignal>().AddListener(RefreshRebate);
	}

	protected override void Dtor()
	{
		UnbindServerMessage(typeof(SC_SdkPayCheck), _realPaymentBehavior);
		UnbindServerMessage(typeof(SC_RechargeRebate), On_SC_RechargeRebate);
		UnbindServerMessage(typeof(SC_RechargeSuccess), On_SC_RechargeSuccess);
		Signals.Get<RefreshStoreRechargeRebateSignal>().RemoveListener(RefreshRebate);
	}

	public void Pay(int payId)
	{
		if (MonoSingleton<ChannelSDKManager>.Instance.GetIsGuest())
		{
			LocalizationManager.Instance.TryGetLanguage(166709uL, out var value);
			MonoSingleton<UIViewManager>.Instance.ShowMessageBox(value, "", 0, () =>
			{
				MonoSingleton<ChannelSDKManager>.Instance.OpenUserZone();
			}, null, null, null, "", 166710);
		}
		else
		{
			Req_SdkPayCheck(payId);
		}
	}

	public bool CheckRechargeRebate(int id)
	{
		return _rechargeRebateList.Contains(id);
	}

	private void RefreshRebate()
	{
		Req_RechargeRebate();
	}

	private void _realPaymentBehavior(IMessage iMsg)
	{
		SC_SdkPayCheck sC_SdkPayCheck = (SC_SdkPayCheck)iMsg;
		if (sC_SdkPayCheck.ErrorCode != 0)
		{
			MonoSingleton<UIViewManager>.Instance.ShowErrorTips(sC_SdkPayCheck.ErrorCode);
			return;
		}
		Recharge recharge = PbConfigManager.GetTables().TbRecharge.Get(sC_SdkPayCheck.RechargeId);
		ModelPlayer model = ModelFacade4All.GetModel<ModelPlayer>();
		string value = "default";
		string value2 = "default";
		if (recharge.ProductName.HasValue)
		{
			LocalizationManager.Instance.TryGetLanguage((ulong)recharge.ProductName.Value, out value);
		}
		if (recharge.ProductDesc.HasValue)
		{
			LocalizationManager.Instance.TryGetLanguage((ulong)recharge.ProductDesc.Value, out value2);
		}
		string text = null;
		MicaSDKHelper.MicaPayData micaPayData = new MicaSDKHelper.MicaPayData
		{
			GAME_USER_ROLE_NAME = model.RoleName,
			GAME_USER_ID = model.RoleId.ToString()
		};
		int payPrice = recharge.PayPrice;
		micaPayData.AMOUNT = payPrice.ToString();
		micaPayData.PRODUCT_ID = recharge.ProductId;
		micaPayData.PRODUCT_NAME = value;
		micaPayData.PRODUCT_DESC = value2;
		payPrice = recharge.GamePrice;
		micaPayData.VIRTUAL_QUANTITY = payPrice.ToString();
		micaPayData.EXTRA = model.RoleId.ToString();
		text = JsonConvert.SerializeObject(micaPayData);
		CSnapLogInstance.Publish("[Pay] payParam: " + text);
		if (text != null)
		{
			MonoSingleton<ChannelSDKManager>.Instance.Pay(text);
		}
		else
		{
			CSnapLogInstance.Error("[Pay] payParam Error");
		}
	}

	public void Req_SdkPayCheck(int rechargeId)
	{
		CS_SdkPayCheck cS_SdkPayCheck = GenericPool<CS_SdkPayCheck>.Get();
		cS_SdkPayCheck.RechargeId = rechargeId;
		NetManager.Instance.Send(cS_SdkPayCheck);
		GenericPool<CS_SdkPayCheck>.Release(cS_SdkPayCheck, collectionCheck: false);
	}

	public void Req_RechargeRebate()
	{
		CS_RechargeRebate cS_RechargeRebate = GenericPool<CS_RechargeRebate>.Get();
		NetManager.Instance.Send(cS_RechargeRebate);
		GenericPool<CS_RechargeRebate>.Release(cS_RechargeRebate, collectionCheck: false);
	}

	private void On_SC_RechargeRebate(IMessage iMsg)
	{
		if (iMsg is SC_RechargeRebate sC_RechargeRebate)
		{
			_rechargeRebateList = sC_RechargeRebate.PaidRechargeIds.ToList();
		}
		Signals.Get<RefreshStoreRechargeRebateUISignal>().Dispatch();
	}

	private void On_SC_RechargeSuccess(IMessage iMsg)
	{
		if (iMsg is SC_RechargeSuccess sC_RechargeSuccess)
		{
			if (!sC_RechargeSuccess.AdvertisingParams.TryGetValue("transaction_id", out var value))
			{
				value = "unknown";
			}
			MonoSingleton<DataAnalyticsManager>.Instance.TAEvent_Purchase(sC_RechargeSuccess.RechargeId, sC_RechargeSuccess.FirstRecharge, value);
		}
		Signals.Get<RefreshStoreRechargeRebateUISignal>().Dispatch();
	}

	protected override void OnReset()
	{
	}
}
