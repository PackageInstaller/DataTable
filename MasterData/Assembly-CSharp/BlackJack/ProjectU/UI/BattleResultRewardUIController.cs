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
			m_continueBtn.SetActiveSafely(_1: false);
			PlayClose(() =>
			{
				Debug.Log("[ResultReward]End");
				End();
			});
		}
	}

	private void OnItemInit(GameObjectPool.PoolObjHolder _1)
	{
		BattleResultRewardItemUIController battleResultRewardItemUIController = GameObjectUtility.AddControllerToGameObject<BattleResultRewardItemUIController>(_1.obj);
		_1.AddComponent(battleResultRewardItemUIController);
	}

	protected override void OnStartProcess()
	{
		gameObject.SetActive(value: true);
		AudioPlayUtility.PlaySoundIndependently("Play_ui_combat_itemgain_01");
		m_mainStateCtrl.SetToUIStateExtra(m_showStateName, _1: false, _1: true, delegate
		{
			Debug.Log("[ResultReward]OnStartProcess m_canClick = true");
			m_canClick = true;
		});
		m_continueCtrl.SetActiveSafely(BattleHelper._0024hUb());
	}

	public void UpdateView(BattleResultDataCollection _1)
	{
		m_itemPool.ReleaseAll();
		m_smallItemPool.ReleaseAll();
		m_dotPool.ReleaseAll();
		m_rewardCtrlList.Clear();
		if (_1.dailyRewardList.Count > 0)
		{
			m_showStateName = "ShowDaily";
		}
		else if (_1.isWinBefore)
		{
			m_showStateName = "ShowNormal";
		}
		else
		{
			m_showStateName = "ShowFirst";
		}
		int num = 0;
		num += _1.normalRewardList.Count;
		num += _1.dailyRewardList.Count;
		num += _1.teamRewardList.Count;
		num += _1.achieveRewardList.Count;
		num += _1.buddhaHighRewardList.Count;
		num += _1.treasureRewardList.Count;
		num += _1.newbeeRewardList.Count;
		m_canStart = num > 0 && _1.needShowReward;
		if (m_canStart)
		{
			GetPoolSizeStateName(num, out var _2, out var _3, out var _4, out var _5);
			m_gridStateCtrl.SetToUIStateExtra(_5);
			int num2 = _3 * (_4 + 1);
			int _6 = 0;
			AddItemList(_1.normalRewardList, _2, RewardItemWithTagUIController.ERewardState.None, _4, ref _6);
			AddItemList(_1.dailyRewardList, _2, RewardItemWithTagUIController.ERewardState.None, _4, ref _6);
			AddItemList(_1.teamRewardList, _2, RewardItemWithTagUIController.ERewardState.Team, _4, ref _6);
			AddItemList(_1.buddhaHighRewardList, _2, RewardItemWithTagUIController.ERewardState.BuddhaHigh, _4, ref _6);
			AddItemList(_1.achieveRewardList, _2, RewardItemWithTagUIController.ERewardState.Achieve, _4, ref _6);
			AddItemList(_1.treasureRewardList, _2, RewardItemWithTagUIController.ERewardState.Treasure, _4, ref _6);
			AddItemList(_1.newbeeRewardList, _2, RewardItemWithTagUIController.ERewardState.Newbee, _4, ref _6);
			for (int i = 0; i < num2; i++)
			{
				m_dotPool.Fetch();
			}
		}
	}

	public void PlayClose(Action _1)
	{
		CommonUITask.Instance.HideItemDescView();
		m_mainStateCtrl.SetToUIStateExtra("Close", _1: false, _1: true, delegate
		{
			if (_1 != null)
			{
				_1();
			}
		});
	}

	public void ResetState()
	{
		m_canClick = true;
		m_continueCtrl.ResetState();
	}

	private void AddItemList(List<BagItem> _1, GameObjectPool _1, RewardItemWithTagUIController.ERewardState _1, int _1, ref int _1)
	{
		for (int i = 0; i < _1.Count; i++)
		{
			BattleResultRewardItemUIController battleResultRewardItemUIController = _1.FetchComponent<BattleResultRewardItemUIController>();
			battleResultRewardItemUIController.SetItem(_1.get_Item(i));
			battleResultRewardItemUIController.SetRewardState(_1);
			battleResultRewardItemUIController.ShowListUpState(IsUpOnShowItem(_1, _1));
			m_rewardCtrlList.Add(battleResultRewardItemUIController);
			_1++;
		}
	}

	private void GetPoolSizeStateName(int _1, out GameObjectPool _1, out int _1, out int _1, out string _1)
	{
		if (_1 <= 5)
		{
			_1 = m_smallItemPool;
			_1 = 5;
			_1 = 1;
			_1 = "Small";
		}
		else
		{
			_1 = m_itemPool;
			_1 = m_gridComponent.constraintCount;
			_1 = Mathf.Max(Mathf.CeilToInt((float)_1 / (float)_1), 2);
			_1 = "Normal";
		}
	}

	private bool IsUpOnShowItem(int _1, int _1)
	{
		return _1 % _1 % 2 == 0;
	}
}
