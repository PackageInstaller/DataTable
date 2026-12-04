using System.Collections.Generic;
using System.Linq;
using CSnap.Gameplay;
using CSnap.UIFramework;
using Model;
using ProtoObject;
using cfg.common;

namespace CSnap.Client;

public class LimitedOneDayActivityNewPanelController : APanelController
{
	private MonoLimitedOneDayActivityNewPanelController monoData;

	private ModelActivitySign _modelActivitySign;

	private ModelActivity _modelActivity;

	private ModelShop _modelShop;

	private ModelItem _modelItem;

	private int _activityId;

	private long endTime;

	private int _rechargeid;

	private ACTIVITY_STATE _state;

	private List<ThreeDaysRewardNewItem> _rewardItems = new List<ThreeDaysRewardNewItem>();

	protected override void OnOpen()
	{
		if (_modelActivitySign == null)
		{
			_modelActivitySign = ModelFacade4Lobby.GetModel<ModelActivitySign>();
		}
		if (_modelActivity == null)
		{
			_modelActivity = ModelFacade4Lobby.GetModel<ModelActivity>();
		}
		if (_modelShop == null)
		{
			_modelShop = ModelFacade4Lobby.GetModel<ModelShop>();
		}
		if (_modelItem == null)
		{
			_modelItem = ModelFacade4All.GetModel<ModelItem>();
		}
		if (_rewardItems.Count == 0)
		{
			_rewardItems.Add(monoData.goRewardItemDay1.gameObject.GetComponent<ThreeDaysRewardNewItem>());
			_rewardItems.Add(monoData.goRewardItemDay2.gameObject.GetComponent<ThreeDaysRewardNewItem>());
			_rewardItems.Add(monoData.goRewardItemDay3.gameObject.GetComponent<ThreeDaysRewardNewItem>());
		}
		if (Data != null)
		{
			ActivityParamData activityParamData = Data as ActivityParamData;
			_activityId = activityParamData.actId;
			_modelActivity.Req_LookActivityRedPoint(activityParamData.actId);
		}
		if (_modelActivitySign.TryGetSignTBInfo(_activityId, out var info) && info.Count != 0)
		{
			int key = info.First();
			SignIn signIn = PbConfigManager.GetTables().TbSignIn.Get(key);
			_rechargeid = signIn.RechargeId;
			Signals.Get<ActivitySignDataRefreshSignal>().AddListener(RefreshGiftBoxStatus);
			Signals.Get<UpdateActivityStatusSignal>().AddListener(RefreshBtnState);
		}
	}

	protected override void OnReset()
	{
		InitLanguageText();
		InitComItem();
		RefreshGiftBoxStatus();
	}

	protected override void OnClose()
	{
		Signals.Get<ActivitySignDataRefreshSignal>().RemoveListener(RefreshGiftBoxStatus);
		Signals.Get<UpdateActivityStatusSignal>().RemoveListener(RefreshBtnState);
	}

	private void RefreshGiftBoxStatus()
	{
		RefreshBtnState();
		RefreshDiscount();
		RefreshSignInReward();
	}

	private void RefreshBtnState(int actId = 0)
	{
		_state = _modelActivity.GetActState(_activityId);
		if (_state == ACTIVITY_STATE.Running)
		{
			monoData.goBuy.SetActive(value: false);
			monoData.btnBought.gameObject.SetActive(value: true);
			monoData.btnBought.interactable = false;
		}
	}

	private void RefreshDiscount()
	{
		Recharge recharge = PbConfigManager.GetTables().TbRecharge.Get(_rechargeid);
		string localCurrencySymbol = UIUtils.GetLocalCurrencySymbol();
		monoData.txtGoBuy.SetText(localCurrencySymbol + " " + recharge.PayPriceUs);
		if (string.IsNullOrEmpty(recharge.OriginalPriceUs))
		{
			int num = int.Parse(recharge.DiscountDisplay);
			float num2 = float.Parse(recharge.PayPriceUs);
			monoData.txtOriginalPrice.SetText(localCurrencySymbol + " " + (float)num * num2 / 100f);
		}
		else
		{
			monoData.txtOriginalPrice.SetText(localCurrencySymbol + " " + recharge.OriginalPriceUs);
		}
		monoData.txtRebate.text = UIUtils.GetLanguageText(110130);
		monoData.txtRebateNum.text = recharge.DiscountDisplay + "%";
	}

	private void InitLanguageText()
	{
		UIUtils.SetActive(monoData.imgTitleEN.gameObject, flag: true);
		if (!_modelActivitySign.TryGetSignTBInfo(_activityId, out var info))
		{
			return;
		}
		int num = 2;
		int num2 = 0;
		for (int i = 0; i < info.Count; i++)
		{
			foreach (KeyValuePair<int, int> reward in PbConfigManager.GetTables().TbSignIn.Get(info.get_Item(i)).Rewards)
			{
				if (reward.Key == num)
				{
					num2 += reward.Value;
				}
			}
		}
		string languageText = UIUtils.GetLanguageText(8253);
		monoData.txtRebateTitle.text = string.Format(languageText, "<color=#B7FF3F>X" + IntToStringCache.ToStringCached(num2) + "</color>");
	}

	private void InitComItem()
	{
		if (_modelActivitySign.TryGetSignTBInfo(_activityId, out var info))
		{
			for (int i = 0; i < info.Count && _rewardItems.Count >= i + 1; i++)
			{
				int num = info.get_Item(i);
				Dictionary<int, int> rewards = PbConfigManager.GetTables().TbSignIn.Get(num).Rewards;
				_rewardItems.get_Item(i).InitItemList(rewards, num);
			}
		}
	}

	private void RefreshSignInReward()
	{
		switch (_state)
		{
		case ACTIVITY_STATE.NotStart:
		{
			for (int j = 0; j < _rewardItems.Count; j++)
			{
				_rewardItems.get_Item(j).UpdateRewardStatus(ThreeDaysRewardItemStatus.NotRecharge);
			}
			break;
		}
		case ACTIVITY_STATE.Running:
		{
			for (int i = 0; i < _rewardItems.Count; i++)
			{
				_rewardItems.get_Item(i).RefreshSignInReward();
			}
			break;
		}
		}
	}

	private void OnRefreshTime()
	{
	}

	private void OnBtnBgClick()
	{
	}

	private void OnBtnCloseClick()
	{
		CloseUI();
	}

	private void OnBtnGoBuyClick()
	{
		ModelFacade4All.GetModel<ModelPay>().Pay(_rechargeid);
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoLimitedOneDayActivityNewPanelController>();
		}
	}

	protected override void AddListeners()
	{
		monoData.btnClose.onClick.AddListener(OnBtnCloseClick);
		monoData.btnGoBuy.onClick.AddListener(OnBtnGoBuyClick);
		monoData.btnSimpleclose.onClick.AddListener(OnBtnCloseClick);
	}

	protected override void RemoveListeners()
	{
		monoData.btnClose.onClick.RemoveListener(OnBtnCloseClick);
		monoData.btnGoBuy.onClick.RemoveListener(OnBtnGoBuyClick);
		monoData.btnSimpleclose.onClick.RemoveListener(OnBtnCloseClick);
	}
}
