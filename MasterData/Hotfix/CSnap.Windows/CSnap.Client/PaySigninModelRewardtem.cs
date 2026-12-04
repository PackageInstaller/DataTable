using System.Collections.Generic;
using CSnap.Core;
using Model;
using cfg.common;

namespace CSnap.Client;

public class PaySigninModelRewardtem : ActivityMouldBase
{
	private MonoPaySigninModelRewardtem monoData;

	private ModelActivitySign _modelActivitySign;

	private uint _timerId;

	private List<int> _signList;

	private int _rechargeid;

	protected override void OnMouldInit()
	{
		base.OnMouldInit();
		if (monoData == null)
		{
			monoData = GetComponent<MonoPaySigninModelRewardtem>();
		}
		if (_modelActivitySign == null)
		{
			_modelActivitySign = ModelFacade4Lobby.GetModel<ModelActivitySign>();
		}
		if (_modelActivity == null)
		{
			_modelActivity = ModelFacade4Lobby.GetModel<ModelActivity>();
		}
		if (_timerId != 0)
		{
			MonoSingleton<TimerManager>.Instance.RemoveTimer(_timerId);
			_timerId = 0u;
		}
		RefreshUI();
		monoData.btnActivate.onClick.AddListener(OnBtnActivateClick);
		Signals.Get<ActivitySignDataRefreshSignal>().AddListener(RefreshUI);
	}

	protected override void OnMouldDispose()
	{
		base.OnMouldDispose();
		Signals.Get<ActivitySignDataRefreshSignal>().RemoveListener(RefreshUI);
		monoData.btnActivate.onClick.RemoveListener(OnBtnActivateClick);
	}

	public void RefreshUI()
	{
		monoData.listRewardCont.Clear();
		_modelActivity.GetActTableInfo(_actId);
		if (!_modelActivitySign.TryGetSignTBInfo(_actId, out _signList))
		{
			return;
		}
		for (int i = 0; i < _signList.Count; i++)
		{
			SignIn signIn = PbConfigManager.GetTables().TbSignIn.Get(_signList.get_Item(i));
			if (signIn.Type != 1)
			{
				monoData.transRewardSeven.GetChild(0).GetComponent<PaySignInRewardSevenItem>().SetData(signIn);
			}
			else
			{
				monoData.listRewardCont.AddListItem().GetComponent<PaySignInRewardItem>().SetData(signIn);
			}
			_rechargeid = signIn.RechargeId;
		}
		if (_rechargeid != 0)
		{
			RefreshBtn(_rechargeid);
		}
	}

	public void RefreshBtn(int rechargeid)
	{
		Recharge recharge = PbConfigManager.GetTables().TbRecharge.Get(rechargeid);
		monoData.txtActivate.text = UIUtils.GetLocalCurrencySymbol() + recharge.PayPriceUs;
		if (string.IsNullOrEmpty(recharge.DiscountDisplay.ToString()))
		{
			monoData.txtRebate.text = "500%";
		}
		else
		{
			monoData.txtRebate.text = $"{recharge.DiscountDisplay}%";
		}
		monoData.btnActivate.gameObject.SetActive(!_modelActivitySign.GetSignIsRecharge(_actId));
		monoData.goGetHint.SetActive(!_modelActivitySign.GetSignIsRecharge(_actId));
	}

	public override void __RefreshUI()
	{
		RefreshUI();
	}

	private void OnBtnActivateClick()
	{
		ModelFacade4All.GetModel<ModelPay>().Pay(_rechargeid);
	}
}
