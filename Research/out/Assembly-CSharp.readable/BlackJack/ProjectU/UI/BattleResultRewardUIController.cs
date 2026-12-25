using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Other;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BattleResultRewardUIController : BattleResultProcessUIController
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_mainStateCtrl;

	[AutoBind("./RewardPanel/ItemGroup/ItemScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	private GameObjectPool m_itemPool;

	[AutoBind("./RewardPanel/ItemGroup/ItemScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	private GridLayoutGroup m_gridComponent;

	[AutoBind("./RewardPanel/ItemGroup/ItemScrollView/Viewport/PointList", AutoBindAttribute.InitState.NotInit, false)]
	private GameObjectPool m_dotPool;

	[AutoBind("./RewardPanel/ItemGroup/SmallItemGroup", AutoBindAttribute.InitState.NotInit, false)]
	private GridLayoutGroup m_smallGridComponent;

	[AutoBind("./RewardPanel/ItemGroup/SmallItemGroup", AutoBindAttribute.InitState.NotInit, false)]
	private GameObjectPool m_smallItemPool;

	[AutoBind("./RewardPanel/ItemGroup", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_gridStateCtrl;

	[AutoBind("./ClickButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_continueBtn;

	[AutoBind("./ContinueBattleGroup", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_continueBattleGroup;

	public Action actionOnAgainBtnClicked;

	private List<BattleResultRewardItemUIController> m_rewardCtrlList = new List<BattleResultRewardItemUIController>();

	private BattleResultContinueBattleUIController m_continueCtrl;

	private bool m_canClick;

	private string m_showStateName;

	private bool m_canStart;

	private const int m_smallCount = 5;

	public override bool canStart => m_canStart;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_itemPool.Init(OnItemInit);
		m_smallItemPool.Init(OnItemInit);
		m_dotPool.Init();
		m_continueBtn.onClick.AddListener(OnContinueBtnClicked);
		m_continueCtrl = GameObjectUtility.AddControllerToGameObject<BattleResultContinueBattleUIController>(m_continueBattleGroup);
		m_continueCtrl.actionOnContinue = OnContinue;
		gameObject.SetActive(value: false);
	}

	private void OnContinue()
	{
		if (m_canClick)
		{
			m_canClick = false;
			if (actionOnAgainBtnClicked != null)
			{
				actionOnAgainBtnClicked();
			}
		}
	}

	private void OnContinueBtnClicked()
	{
		Debug.Log("[ResultReward]OnContinueBtnClicked m_canClick = " + m_canClick);
		if (m_canClick)
		{
			m_canClick = false;
			m_continueBtn.SetActiveSafely(p2: false);
			PlayClose(() =>
			{
				Debug.Log("[ResultReward]End");
				End();
			});
		}
	}

	private void OnItemInit(GameObjectPool.PoolObjHolder p1)
	{
		BattleResultRewardItemUIController p2 = GameObjectUtility.AddControllerToGameObject<BattleResultRewardItemUIController>(p1.obj);
		p1.AddComponent(p2);
	}

	protected override void OnStartProcess()
	{
		gameObject.SetActive(value: true);
		AudioPlayUtility.PlaySoundIndependently("Play_ui_combat_itemgain_01");
		m_mainStateCtrl.SetToUIStateExtra(m_showStateName, p2: false, p3: true, (bool p1) =>
		{
			Debug.Log("[ResultReward]OnStartProcess m_canClick = true");
			m_canClick = true;
		});
		m_continueCtrl.SetActiveSafely(BattleHelper._0024tvb());
	}

	public void UpdateView(BattleResultDataCollection p1)
	{
		m_itemPool.ReleaseAll();
		m_smallItemPool.ReleaseAll();
		m_dotPool.ReleaseAll();
		m_rewardCtrlList.Clear();
		if (p1.dailyRewardList.Count > 0)
		{
			m_showStateName = "ShowDaily";
		}
		else if (p1.isWinBefore)
		{
			m_showStateName = "ShowNormal";
		}
		else
		{
			m_showStateName = "ShowFirst";
		}
		int num = 0;
		num += p1.normalRewardList.Count;
		num += p1.dailyRewardList.Count;
		num += p1.teamRewardList.Count;
		num += p1.achieveRewardList.Count;
		num += p1.buddhaHighRewardList.Count;
		num += p1.treasureRewardList.Count;
		num += p1.newbeeRewardList.Count;
		m_canStart = num > 0 && p1.needShowReward;
		if (m_canStart)
		{
			GetPoolSizeStateName(num, out var p2, out var p3, out var p4, out var p5);
			m_gridStateCtrl.SetToUIStateExtra(p5);
			int num2 = p3 * (p4 + 1);
			int p6 = 0;
			AddItemList(p1.normalRewardList, p2, RewardItemWithTagUIController.ERewardState.None, p4, ref p6);
			AddItemList(p1.dailyRewardList, p2, RewardItemWithTagUIController.ERewardState.None, p4, ref p6);
			AddItemList(p1.teamRewardList, p2, RewardItemWithTagUIController.ERewardState.Team, p4, ref p6);
			AddItemList(p1.buddhaHighRewardList, p2, RewardItemWithTagUIController.ERewardState.BuddhaHigh, p4, ref p6);
			AddItemList(p1.achieveRewardList, p2, RewardItemWithTagUIController.ERewardState.Achieve, p4, ref p6);
			AddItemList(p1.treasureRewardList, p2, RewardItemWithTagUIController.ERewardState.Treasure, p4, ref p6);
			AddItemList(p1.newbeeRewardList, p2, RewardItemWithTagUIController.ERewardState.Newbee, p4, ref p6);
			for (int i = 0; i < num2; i++)
			{
				m_dotPool.Fetch();
			}
		}
	}

	public void PlayClose(Action p1)
	{
		CommonUITask.Instance.HideItemDescView();
		m_mainStateCtrl.SetToUIStateExtra("Close", p2: false, p3: true, (bool flag) =>
		{
			if (p1 != null)
			{
				p1();
			}
		});
	}

	public void ResetState()
	{
		m_canClick = true;
		m_continueCtrl.ResetState();
	}

	private void AddItemList(List<BagItem> p1, GameObjectPool p2, RewardItemWithTagUIController.ERewardState p3, int p4, ref int p5)
	{
		for (int i = 0; i < p1.Count; i++)
		{
			BattleResultRewardItemUIController battleResultRewardItemUIController = p2.FetchComponent<BattleResultRewardItemUIController>();
			battleResultRewardItemUIController.SetItem(p1.get_Item(i));
			battleResultRewardItemUIController.SetRewardState(p3);
			battleResultRewardItemUIController.ShowListUpState(IsUpOnShowItem(p4, p5));
			m_rewardCtrlList.Add(battleResultRewardItemUIController);
			p5++;
		}
	}

	private void GetPoolSizeStateName(int p1, out GameObjectPool p2, out int p3, out int p4, out string p5)
	{
		if (p1 <= 5)
		{
			p2 = m_smallItemPool;
			p4 = 5;
			p3 = 1;
			p5 = "Small";
		}
		else
		{
			p2 = m_itemPool;
			p4 = m_gridComponent.constraintCount;
			p3 = Mathf.Max(Mathf.CeilToInt((float)p1 / (float)p4), 2);
			p5 = "Normal";
		}
	}

	private bool IsUpOnShowItem(int p1, int p2)
	{
		return p2 % p1 % 2 == 0;
	}
}
