using System.Collections.Generic;
using CSnap.Core;
using Model;
using cfg.common;

namespace CSnap.Client;

public class PaySignInPanelController : ActivityPanelBase
{
	private MonoPaySignInPanelController monoData;

	private ModelActivitySign _modelActivitySign;

	private new int _actId;

	private uint _timerId;

	private List<int> _signList;

	private int _rechargeid;

	protected override void OnOpen()
	{
		base.OnOpen();
		if (monoData == null)
		{
			monoData = GetComponent<MonoPaySignInPanelController>();
		}
		if (_modelActivitySign == null)
		{
			_modelActivitySign = ModelFacade4Lobby.GetModel<ModelActivitySign>();
		}
		if (_modelActivity == null)
		{
			_modelActivity = ModelFacade4Lobby.GetModel<ModelActivity>();
		}
		if (Data != null)
		{
			ActivityParamData activityParamData = (ActivityParamData)Data;
			_actId = activityParamData.actId;
		}
		if (_timerId != 0)
		{
			MonoSingleton<TimerManager>.Instance.RemoveTimer(_timerId);
			_timerId = 0u;
		}
		_timerId = MonoSingleton<TimerManager>.Instance.AddTimer(RefreshTimeTxt, 0f, -1, 1f);
		RefreshUI();
		Signals.Get<ActivitySignDataRefreshSignal>().AddListener(RefreshUI);
	}

	protected override void OnClose()
	{
		base.OnClose();
		Signals.Get<ActivitySignDataRefreshSignal>().RemoveListener(RefreshUI);
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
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
				monoData.sevenItem.SetData(signIn);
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

	public void RefreshTimeTxt()
	{
		monoData.txtEndTime.SetText(_modelActivity.GetActRemainingTimeStr(_actId));
	}

	private void OnBtnCheckClick()
	{
		_modelActivity.ShowActivityHintWindow(_actId);
	}

	private void OnBtnActivateClick()
	{
		ModelFacade4All.GetModel<ModelPay>().Pay(_rechargeid);
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoPaySignInPanelController>();
		}
	}

	protected override void AddListeners()
	{
		monoData.btnCheck.onClick.AddListener(OnBtnCheckClick);
		monoData.btnActivate.onClick.AddListener(OnBtnActivateClick);
	}

	protected override void RemoveListeners()
	{
		monoData.btnCheck.onClick.RemoveListener(OnBtnCheckClick);
		monoData.btnActivate.onClick.RemoveListener(OnBtnActivateClick);
	}

	protected override void __RefreshId(int id)
	{
	}
}
