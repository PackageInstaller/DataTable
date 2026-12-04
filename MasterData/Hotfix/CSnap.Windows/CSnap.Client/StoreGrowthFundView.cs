using System.Collections.Generic;
using System.Linq;
using Model;
using ProtoObject;
using cfg.common;

namespace CSnap.Client;

public class StoreGrowthFundView : StoreViewBase
{
	private MonoStoreGrowthFundView _monoData;

	private ModelTask _modelTask;

	private int _growthFundRechargeId = 9;

	private int _actId;

	private const string FundBgPath = "Assets/GameRes/UI/Lobby/Image/Image2048/Store/Icon_Shop_Growth.png";

	private List<int> _growthFundList = new List<int>();

	private bool _isAutoReceive;

	protected override void SetWindowBg()
	{
		Signals.Get<ChangeStoreWindowBgSignal>().Dispatch(StoreWindowBgState.CustomBg, "Assets/GameRes/UI/Lobby/Image/Image2048/Store/Icon_Shop_Growth.png");
	}

	protected override void OnViewInit()
	{
		if (_monoData == null)
		{
			_monoData = GetComponent<MonoStoreGrowthFundView>();
		}
		if (_modelTask == null)
		{
			_modelTask = ModelFacade4Lobby.GetModel<ModelTask>();
		}
		Signals.Get<UpdateTaskEndSignal>().AddListener(OnUpdateTaskEndSignal);
		_monoData.btnBuy.onClick.AddListener(OnBuyGrowthFundClick);
		_monoData.btnInfo.onClick.AddListener(OnInfoClick);
	}

	protected override void OnViewDispose()
	{
		Signals.Get<UpdateTaskEndSignal>().RemoveListener(OnUpdateTaskEndSignal);
		_monoData.btnBuy.onClick.RemoveListener(OnBuyGrowthFundClick);
		_monoData.btnInfo.onClick.RemoveListener(OnInfoClick);
	}

	protected override void OnRefreshUI()
	{
		_isAutoReceive = false;
		TbRecharge tbRecharge = PbConfigManager.GetTables().TbRecharge;
		_monoData.txtFundRate.text = tbRecharge.Get(_growthFundRechargeId).DiscountDisplay.ToString() + "%";
		ShopList shopList = PbConfigManager.GetTables().TbShopList.Get(ShopId);
		if (shopList.ActivityId == 0)
		{
			return;
		}
		_actId = shopList.ActivityId;
		_growthFundList = _modelTask.GetTaskListByActId(_actId);
		int num = 0;
		for (int i = 0; i < _growthFundList.Count; i++)
		{
			if (!_modelTask.TryGetTaskTBInfo(_growthFundList.get_Item(i), out var taskUIInfo))
			{
				continue;
			}
			foreach (KeyValuePair<int, int> reward in taskUIInfo.rewards)
			{
				if (reward.Key == 2)
				{
					num += reward.Value;
				}
			}
		}
		LocalizationManager.Instance.TryGetLanguage(8246uL, out var value);
		value = string.Format(value, num.ToString());
		_monoData.txtSubTitle.SetText(value);
		int scrollTo = 0;
		for (int j = 0; j < _growthFundList.Count; j++)
		{
			if (_modelTask.TryGetTaskInfo(_growthFundList.get_Item(j), out var taskinfo) && taskinfo.state == ACTIVITY_TASK_STATE.AtsComplete)
			{
				scrollTo = j;
				break;
			}
		}
		_monoData.scrollLevelReward.UpdateScrollView(_growthFundList);
		_monoData.scrollLevelReward.SetScrollTo(scrollTo);
		InitGrowthFundState();
	}

	private void InitGrowthFundState()
	{
		int num = _growthFundList.FirstOrDefault();
		if (num < 1 || !_modelTask.TryGetTaskInfo(num, out var taskinfo))
		{
			return;
		}
		if (taskinfo.state == ACTIVITY_TASK_STATE.AtsDoing)
		{
			TbRecharge tbRecharge = PbConfigManager.GetTables().TbRecharge;
			string payPriceUs = tbRecharge.Get(_growthFundRechargeId).PayPriceUs;
			_monoData.txtEnter.text = UIUtils.GetLocalCurrencySymbol() + payPriceUs;
			_monoData.txtDiscount.text = UIUtils.GetLocalCurrencySymbol() + tbRecharge.Get(_growthFundRechargeId).OriginalPriceUs;
			UIUtils.SetActive(_monoData.txtDiscount.gameObject, flag: true);
			UIUtils.SetActive(_monoData.btnBuy.gameObject, flag: true);
			return;
		}
		bool flag = false;
		for (int i = 0; i < _growthFundList.Count; i++)
		{
			if (_modelTask.TryGetTaskInfo(_growthFundList.get_Item(i), out var taskinfo2) && taskinfo2.state == ACTIVITY_TASK_STATE.AtsComplete)
			{
				flag = true;
				break;
			}
		}
		UIUtils.SetActive(_monoData.txtDiscount.gameObject, flag: false);
		UIUtils.SetActive(_monoData.btnBuy.gameObject, flag);
		_monoData.txtEnter.text = UIUtils.GetLanguageText(348);
		if (_isAutoReceive)
		{
			_isAutoReceive = false;
			OnBuyGrowthFundClick();
		}
	}

	private void OnBuyGrowthFundClick()
	{
		int num = _growthFundList.FirstOrDefault();
		if (num < 1 || !_modelTask.TryGetTaskInfo(num, out var taskinfo))
		{
			return;
		}
		if (taskinfo.state == ACTIVITY_TASK_STATE.AtsDoing)
		{
			_isAutoReceive = true;
			ModelFacade4All.GetModel<ModelPay>().Pay(_growthFundRechargeId);
			return;
		}
		List<int> taskGroupListByActId = _modelTask.GetTaskGroupListByActId(_actId);
		if (taskGroupListByActId.Count > 0)
		{
			_modelTask.Req_GetActivityTaskRewardByGroupIdList(taskGroupListByActId.First());
		}
	}

	private void OnInfoClick()
	{
		ModelFacade4Lobby.GetModel<ModelActivity>().ShowActivityHintWindow(_actId);
	}

	private void OnUpdateTaskEndSignal()
	{
		InitGrowthFundState();
	}
}
