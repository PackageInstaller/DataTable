using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.PlayerContext;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Client;
using BlackJack.ProjectU.Other;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SweepResultUIController : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateCtrl;

	[AutoBind("./Detail/LayoutGroup/TeamExpGroup/ProgressGroup/ProgressBar", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_fillImage;

	[AutoBind("./Detail/LayoutGroup/TeamExpGroup/ExpValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_expText;

	[AutoBind("./Detail/LayoutGroup/TeamExpGroup/LevelTitleText/LevelValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_levelText;

	[AutoBind("./Detail/LayoutGroup/MoneyGroup/MoneyValueText", AutoBindAttribute.InitState.NotInit, true)]
	public Text m_moneyText;

	[AutoBind("./Detail/LayoutGroup/SweepAndButtonGroup/ButtonGroup/AgainButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_againBtn;

	[AutoBind("./Detail/LayoutGroup/SweepAndButtonGroup/ButtonGroup/CancelButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_cancelBtn;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_cancelBtn2;

	[AutoBind("./Detail/LayoutGroup/MiddleGroup1", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_middleGroupState;

	[AutoBind("./Detail/LayoutGroup/MiddleGroup1/ItemGroupScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObjectPool m_pool;

	[AutoBind("./Detail/LayoutGroup/MiddleGroup2", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_approachGameobject;

	[AutoBind("./Detail/LayoutGroup/MiddleGroup2/ItemGroupScrollView2/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObjectPool m_poolSweep;

	[AutoBind("./Detail/LayoutGroup/TeamExpGroup/ItemRewardTitleGroup1", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_expTitleState;

	[AutoBind("./Detail/LayoutGroup/TeamExpGroup/ItemRewardTitleGroup2", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_rewardTitleState;

	[AutoBind("./Detail/LayoutGroup/TeamExpGroup/ItemRewardTitleGroup2/ExplainButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_rewardDetailBtn;

	[AutoBind("./Detail/LayoutGroup/SweepAndButtonGroup/ContinuousSweepGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_countSliderRoot;

	[AutoBind("./Detail/PhysicalGroup", AutoBindAttribute.InitState.NotInit, true)]
	public ButtonEx m_energyRoot;

	[AutoBind("./Detail/PhysicalGroup/ValueText", AutoBindAttribute.InitState.NotInit, true)]
	public Text m_energyText;

	[AutoBind("./Detail/Image", AutoBindAttribute.InitState.NotInit, true)]
	public ButtonEx m_closeBtn;

	private const string SingleSweepStateName = "Text1";

	private const string MultiSweepStateName = "Text2";

	private const int MinSweepCountShow = 1;

	public Action<bool> actionOnCloseStateEnd;

	public Action<int> actionOnAgainBtnClicked;

	public Action actionOnRewardDetailBtnClicked;

	public Action<int> actionOnSweepCountChange;

	private List<BagItem> m_itemList = new List<BagItem>();

	private SweepResultApproachController m_approachCtrl;

	private ItemGetApproachData m_approachData;

	private SweepCountSliderCtrl m_countSliderCtrl;

	public int NeedEnergy { get; private set; }

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_againBtn.onClick.AddListener(OnAgainBtnClicked);
		m_cancelBtn.onClick.AddListener(OnCancelBtnClicked);
		m_cancelBtn2.onClick.AddListener(OnCancelBtnClicked);
		m_pool.Init(AssetUtility.GetAsset<GameObject>(ConstDefine.m_rewardItemWithTagResPath), OnItemInit, null, null);
		m_poolSweep.Init(AssetUtility.GetAsset<GameObject>(ConstDefine.m_rewardItemWithTagResPath), OnItemInit, null, null);
		m_approachCtrl = GameObjectUtility.AddControllerToGameObject<SweepResultApproachController>(m_approachGameobject);
		m_countSliderCtrl = GameObjectUtility.AddControllerToGameObject<SweepCountSliderCtrl>(m_countSliderRoot);
		m_countSliderCtrl.ActionOnSweepCountChange = OnSweepCountChange;
		m_rewardDetailBtn.AddClickListener(OnRewardDetailBtnClick);
		m_closeBtn.AddClickListener(OnCancelBtnClicked);
		m_energyRoot.AddClickListener(OnEnergyRootClick);
	}

	private void OnItemInit(GameObjectPool.PoolObjHolder _1)
	{
		RewardItemWithTagUIController rewardItemWithTagUIController = GameObjectUtility.AddControllerToGameObject<RewardItemWithTagUIController>(_1.obj);
		rewardItemWithTagUIController.Init();
		rewardItemWithTagUIController.ItemCtrl.RegisterDefaultItemClick();
		_1.AddComponent(rewardItemWithTagUIController);
	}

	public void Show(BattleResultDataCollection _1, ItemGetApproachData _1, bool _1, int _1 = 1, bool _1 = false, bool _1 = true)
	{
		m_approachData = _1;
		m_energyRoot.SetActiveSafely(_1: false);
		SetBtnsState(_1: false);
		GamePlayer gamePlayer = (PlayerContextBase.GetInstance() as ProjectUPlayerContext).GamePlayer as GamePlayer;
		m_levelText.text = gamePlayer._0024VdD().ToString();
		m_expText.text = LevelExpUtility.GetDifferenceTotalExp(LevelExpUtility.EExpType.Player, gamePlayer._0024VdD(), gamePlayer._0024WdD(), _1.prePlayerLevel, _1.prePlayerExp).ToString();
		m_moneyText.SetTextSafely((gamePlayer._0024BeD(CurrencyType.CurrencyType_Gold) - _1.preMoneyCount).ToString());
		m_fillImage.fillAmount = (float)gamePlayer._0024WdD() / (float)gamePlayer._0024xdD();
		m_pool.ReleaseAll();
		m_poolSweep.ReleaseAll();
		m_itemList.Clear();
		bool flag = m_approachData != null;
		UpdateBatchSweepState(_1, _1, _1, flag, _1);
		if (flag)
		{
			SortByApproachData(_1.normalRewardList, _1);
			SortByApproachData(_1.dailyRewardList, _1);
			SortByApproachData(_1.newbeeRewardList, _1);
			SortByApproachData(_1.blessRewardList, _1);
			m_approachCtrl.UpdateView(m_approachData);
		}
		m_itemList.AddRange(_1.normalRewardList);
		m_itemList.AddRange(_1.dailyRewardList);
		m_itemList.AddRange(_1.newbeeRewardList);
		m_itemList.AddRange(_1.blessRewardList);
		for (int i = 0; i < m_itemList.Count; i++)
		{
			RewardItemWithTagUIController rewardItemWithTagUIController = (flag ? m_poolSweep.FetchComponent<RewardItemWithTagUIController>() : m_pool.FetchComponent<RewardItemWithTagUIController>());
			string text = ((flag && m_itemList.get_Item(i).m_itemId == m_approachData.NeedItemId) ? $"<color=#C59E65FF>{m_itemList.get_Item(i).m_count}</color>" : m_itemList.get_Item(i).m_count.ToString());
			rewardItemWithTagUIController.SetItemInfo(m_itemList.get_Item(i));
			RewardItemWithTagUIController.ERewardState rewardState = RewardItemWithTagUIController.ERewardState.None;
			if (_1.newbeeRewardList.Contains(m_itemList.get_Item(i)))
			{
				rewardState = RewardItemWithTagUIController.ERewardState.Newbee;
			}
			else if (_1.dailyRewardList.Contains(m_itemList.get_Item(i)))
			{
				rewardState = RewardItemWithTagUIController.ERewardState.Daily;
			}
			else if (_1.blessRewardList.Contains(m_itemList.get_Item(i)))
			{
				rewardState = RewardItemWithTagUIController.ERewardState.Bless;
			}
			rewardItemWithTagUIController.SetRewardState(rewardState);
			rewardItemWithTagUIController.ItemCtrl.SetItemCountStr(text);
		}
		string empty = string.Empty;
		if (flag)
		{
			empty = (_1 ? "Show2" : "Show2_2");
		}
		else
		{
			empty = (_1 ? "ShowSweep" : "ShowSweep2");
		}
		m_mainStateCtrl.SetToUIStateExtra(empty, _1: false, _1: true, delegate
		{
			SetBtnsState(_1: true);
			m_energyRoot.SetActiveSafely(!_1);
		});
	}

	public void UpdateEnergyCost(int _1)
	{
		NeedEnergy = _1;
		int num = GameStaticVar.gamePlayer._0024aDD();
		if (num >= _1)
		{
			m_energyText.SetTextSafely($"{num}/{_1}");
		}
		else
		{
			m_energyText.SetTextSafely($"<color=red>{num}</color>/{_1}");
		}
	}

	public void ClosePanel(Action _1)
	{
		OnCancelButtonClickedImp(_1);
	}

	private void SortByApproachData(List<BagItem> _1, ItemGetApproachData _1)
	{
		BagItem bagItem = _1.Find((BagItem bagItem2) => bagItem2.m_itemId == _1.NeedItemId && bagItem2.m_type == _1.NeedItemType);
		if (bagItem != null)
		{
			_1.Remove(bagItem);
			_1.Insert(0, bagItem);
		}
	}

	private void SetBtnsState(bool _1)
	{
		if (m_againBtn != null)
		{
			m_againBtn.interactable = _1;
		}
		if (m_cancelBtn != null)
		{
			m_cancelBtn.interactable = _1;
		}
		if (m_cancelBtn2 != null)
		{
			m_cancelBtn2.interactable = _1;
		}
	}

	private void UpdateBatchSweepState(int _1, bool _1, bool _1, bool _1, bool _1)
	{
		m_approachCtrl.SetActiveSafely(_1);
		m_middleGroupState.SetActiveSafely(!_1);
		if (!_1)
		{
			m_middleGroupState.SetToUIStateExtra((!_1 & _1) ? "Small" : "Big");
		}
		m_expTitleState.SetToUIStateExtra((!_1 & _1) ? "Text2" : "Text1", true);
		m_rewardTitleState.SetToUIStateExtra((!_1 & _1) ? "Text2" : "Text1", true);
		m_rewardDetailBtn.SetActiveSafely(!_1 & _1);
		m_countSliderRoot.SetActiveSafely(!_1);
		int num = Math.Max(1, _1);
		int num2 = (_1 ? 1 : Math.Min(_1, m_countSliderCtrl.SweepCount));
		m_countSliderCtrl.UpdateSliderInfo(num2, num);
		OnSweepCountChange(m_countSliderCtrl.SweepCount);
	}

	private void OnSweepCountChange(int _1)
	{
		if (actionOnSweepCountChange != null)
		{
			actionOnSweepCountChange(_1);
		}
	}

	private void OnRewardDetailBtnClick()
	{
		if (actionOnRewardDetailBtnClicked != null)
		{
			actionOnRewardDetailBtnClicked();
		}
	}

	private void OnAgainBtnClicked()
	{
		if (actionOnAgainBtnClicked != null)
		{
			int obj = ((!m_countSliderCtrl) ? 1 : m_countSliderCtrl.SweepCount);
			actionOnAgainBtnClicked(obj);
		}
	}

	private void OnCancelBtnClicked()
	{
		OnCancelButtonClickedImp();
	}

	private void OnCancelButtonClickedImp(Action _1 = null)
	{
		SetBtnsState(_1: false);
		m_mainStateCtrl.SetToUIStateExtra("Close", _1: false, _1: true, (bool obj) =>
		{
			SetBtnsState(_1: true);
			if (actionOnCloseStateEnd != null)
			{
				actionOnCloseStateEnd(obj);
			}
			if (_1 != null)
			{
				_1();
			}
		});
	}

	private void OnEnergyRootClick()
	{
		int num = GameStaticVar.gamePlayer._0024aDD();
		BuyEnergyUITask.StartUITask(Math.Max(1, NeedEnergy - num), _1: true);
	}
}
