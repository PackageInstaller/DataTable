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

	private void OnItemInit(GameObjectPool.PoolObjHolder p1)
	{
		RewardItemWithTagUIController rewardItemWithTagUIController = GameObjectUtility.AddControllerToGameObject<RewardItemWithTagUIController>(p1.obj);
		rewardItemWithTagUIController.Init();
		rewardItemWithTagUIController.ItemCtrl.RegisterDefaultItemClick();
		p1.AddComponent(rewardItemWithTagUIController);
	}

	public void Show(BattleResultDataCollection p1, ItemGetApproachData p2, bool p3, int p4 = 1, bool p5 = false, bool p6 = true)
	{
		m_approachData = p2;
		m_energyRoot.SetActiveSafely(p2: false);
		SetBtnsState(p1: false);
		GamePlayer gamePlayer = (PlayerContextBase.GetInstance() as ProjectUPlayerContext).GamePlayer as GamePlayer;
		m_levelText.text = gamePlayer._0024wjD().ToString();
		m_expText.text = LevelExpUtility.GetDifferenceTotalExp(LevelExpUtility.EExpType.Player, gamePlayer._0024wjD(), gamePlayer._0024xjD(), p1.prePlayerLevel, p1.prePlayerExp).ToString();
		m_moneyText.SetTextSafely((gamePlayer._0024ckD(CurrencyType.CurrencyType_Gold) - p1.preMoneyCount).ToString());
		m_fillImage.fillAmount = (float)gamePlayer._0024xjD() / (float)gamePlayer._0024XjD();
		m_pool.ReleaseAll();
		m_poolSweep.ReleaseAll();
		m_itemList.Clear();
		bool flag = m_approachData != null;
		UpdateBatchSweepState(p4, p5, p6, flag, p3);
		if (flag)
		{
			SortByApproachData(p1.normalRewardList, p2);
			SortByApproachData(p1.dailyRewardList, p2);
			SortByApproachData(p1.newbeeRewardList, p2);
			SortByApproachData(p1.blessRewardList, p2);
			m_approachCtrl.UpdateView(m_approachData);
		}
		m_itemList.AddRange(p1.normalRewardList);
		m_itemList.AddRange(p1.dailyRewardList);
		m_itemList.AddRange(p1.newbeeRewardList);
		m_itemList.AddRange(p1.blessRewardList);
		for (int i = 0; i < m_itemList.Count; i++)
		{
			RewardItemWithTagUIController rewardItemWithTagUIController = (flag ? m_poolSweep.FetchComponent<RewardItemWithTagUIController>() : m_pool.FetchComponent<RewardItemWithTagUIController>());
			string p7 = ((flag && m_itemList.get_Item(i).m_itemId == m_approachData.NeedItemId) ? $"<color=#C59E65FF>{m_itemList.get_Item(i).m_count}</color>" : m_itemList.get_Item(i).m_count.ToString());
			rewardItemWithTagUIController.SetItemInfo(m_itemList.get_Item(i));
			RewardItemWithTagUIController.ERewardState rewardState = RewardItemWithTagUIController.ERewardState.None;
			if (p1.newbeeRewardList.Contains(m_itemList.get_Item(i)))
			{
				rewardState = RewardItemWithTagUIController.ERewardState.Newbee;
			}
			else if (p1.dailyRewardList.Contains(m_itemList.get_Item(i)))
			{
				rewardState = RewardItemWithTagUIController.ERewardState.Daily;
			}
			else if (p1.blessRewardList.Contains(m_itemList.get_Item(i)))
			{
				rewardState = RewardItemWithTagUIController.ERewardState.Bless;
			}
			rewardItemWithTagUIController.SetRewardState(rewardState);
			rewardItemWithTagUIController.ItemCtrl.SetItemCountStr(p7);
		}
		string empty = string.Empty;
		if (flag)
		{
			empty = (p3 ? "Show2" : "Show2_2");
		}
		else
		{
			empty = (p3 ? "ShowSweep" : "ShowSweep2");
		}
		m_mainStateCtrl.SetToUIStateExtra(empty, p2: false, p3: true, (bool flag2) =>
		{
			SetBtnsState(p1: true);
			m_energyRoot.SetActiveSafely(!p6);
		});
	}

	public void UpdateEnergyCost(int p1)
	{
		NeedEnergy = p1;
		int num = GameStaticVar.gamePlayer._0024AJD();
		if (num >= p1)
		{
			m_energyText.SetTextSafely($"{num}/{p1}");
		}
		else
		{
			m_energyText.SetTextSafely($"<color=red>{num}</color>/{p1}");
		}
	}

	public void ClosePanel(Action p1)
	{
		OnCancelButtonClickedImp(p1);
	}

	private void SortByApproachData(List<BagItem> p1, ItemGetApproachData p2)
	{
		BagItem bagItem = p1.Find((BagItem bagItem2) => bagItem2.m_itemId == p2.NeedItemId && bagItem2.m_type == p2.NeedItemType);
		if (bagItem != null)
		{
			p1.Remove(bagItem);
			p1.Insert(0, bagItem);
		}
	}

	private void SetBtnsState(bool p1)
	{
		if (m_againBtn != null)
		{
			m_againBtn.interactable = p1;
		}
		if (m_cancelBtn != null)
		{
			m_cancelBtn.interactable = p1;
		}
		if (m_cancelBtn2 != null)
		{
			m_cancelBtn2.interactable = p1;
		}
	}

	private void UpdateBatchSweepState(int p1, bool p2, bool p3, bool p4, bool p5)
	{
		m_approachCtrl.SetActiveSafely(p4);
		m_middleGroupState.SetActiveSafely(!p4);
		if (!p4)
		{
			m_middleGroupState.SetToUIStateExtra((!p3 & p2) ? "Small" : "Big");
		}
		m_expTitleState.SetToUIStateExtra((!p3 & p2) ? "Text2" : "Text1", p2: true);
		m_rewardTitleState.SetToUIStateExtra((!p3 & p2) ? "Text2" : "Text1", p2: true);
		m_rewardDetailBtn.SetActiveSafely(!p3 & p2);
		m_countSliderRoot.SetActiveSafely(!p3);
		int p6 = Math.Max(1, p1);
		int p7 = (p5 ? 1 : Math.Min(p1, m_countSliderCtrl.SweepCount));
		m_countSliderCtrl.UpdateSliderInfo(p7, p6);
		OnSweepCountChange(m_countSliderCtrl.SweepCount);
	}

	private void OnSweepCountChange(int p1)
	{
		if (actionOnSweepCountChange != null)
		{
			actionOnSweepCountChange(p1);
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

	private void OnCancelButtonClickedImp(Action p1 = null)
	{
		SetBtnsState(p1: false);
		m_mainStateCtrl.SetToUIStateExtra("Close", p2: false, p3: true, (bool obj) =>
		{
			SetBtnsState(p1: true);
			if (actionOnCloseStateEnd != null)
			{
				actionOnCloseStateEnd(obj);
			}
			if (p1 != null)
			{
				p1();
			}
		});
	}

	private void OnEnergyRootClick()
	{
		int num = GameStaticVar.gamePlayer._0024AJD();
		BuyEnergyUITask.StartUITask(Math.Max(1, NeedEnergy - num), p2: true);
	}
}
