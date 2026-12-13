using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Other;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class DelegateActorSelectUIController : UIControllerBase
{
	public Action<int, IList<int>, bool> actionOnOnHandleDispatch;

	public Action<int, List<int>> actionOnOnSelectChange;

	public Func<int, bool, int> funcOnCalcActorConditionFit;

	public Action actionOnFilterClick;

	[AutoBind("./HeroListPanel", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_actorListRoot;

	[AutoBind("./LeaderGroup/HeroItem", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_leaderSlotRoot;

	[AutoBind("./TeamGroup", AutoBindAttribute.InitState.NotInit, false)]
	private GameObjectPool m_memberPool;

	[AutoBind("./ButtonGroup/TeamButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_dispatchBtn;

	[AutoBind("./ButtonGroup/TeamButton", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_dispatchBtnStateCtrl;

	[AutoBind("./ButtonGroup/TeamButton/State", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_dispatchBtnStateCtrl2;

	[AutoBind("./Share", AutoBindAttribute.InitState.NotInit, false)]
	private CommonStateToggleUIController m_shareToggle;

	[AutoBind("./TeamGroup/CoTip", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_coTipObj;

	[AutoBind("./LeaderGroup/CoTip2", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_coTipObj2;

	[AutoBind("./ButtonGroup/TeamButton/ProgressBar", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_progressBarObj;

	[AutoBind("./HeroListPanel/FilterButton", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_filterButton;

	[AutoBind("./HeroListPanel/FilterButton", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_filterBtnState;

	[AutoBind("./HeroListPanel/EmptyDesc", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_actorEmptyGo;

	private const int m_leaderIndex = 0;

	private bool m_conditionState;

	private List<DelegateActorSlotUIController> m_slotList = new List<DelegateActorSlotUIController>();

	private DelegateActorSlotUIController m_leaderCtrl;

	private DelegateActorListUIController m_listCtrl;

	private DelegateProgressBarUIController m_progressBarCtrl;

	private ConfigDataDelegateMissionInfo m_missionConfig;

	private int m_leaderId;

	private List<int> m_memberIdList = new List<int>();

	private bool m_canShare;

	public int leaderId => m_leaderId;

	public List<int> memberIdList => m_memberIdList;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_listCtrl = GameObjectUtility.AddControllerToGameObject<DelegateActorListUIController>(m_actorListRoot);
		m_listCtrl.actionOnHandleActorClick = OnHandleActorClick;
		m_listCtrl.funcOnCalcActorConditionFit = OnCalcActorConditionFit;
		DelegateActorSlotUIController leaderCtrl = GameObjectUtility.AddControllerToGameObject<DelegateActorSlotUIController>(m_leaderSlotRoot);
		m_leaderCtrl = leaderCtrl;
		m_leaderCtrl.AddClickCbToIcon(ActorSlotClickCb);
		m_shareToggle.Initlize();
		m_shareToggle.SetToggle(true, false);
		m_shareToggle.SetActiveSafely(_1: false);
		m_memberPool.Init(OnMemberItemInit);
		m_dispatchBtn.onClick.AddListener(OnDispatchBtnClicked);
		m_progressBarCtrl = GameObjectUtility.AddControllerToGameObject<DelegateProgressBarUIController>(m_progressBarObj);
		m_filterButton.OnClick.AddListener(OnFilterBtnClick);
	}

	private void OnMemberItemInit(GameObjectPool.PoolObjHolder _1)
	{
		DelegateActorSlotUIController delegateActorSlotUIController = GameObjectUtility.AddControllerToGameObject<DelegateActorSlotUIController>(_1.obj);
		delegateActorSlotUIController.AddClickCbToIcon(ActorSlotClickCb);
		_1.AddComponent(delegateActorSlotUIController);
	}

	private void ActorSlotClickCb(int _1)
	{
		OnHandleActorClick(_1, _1: true);
	}

	private void OnDispatchBtnClicked()
	{
		CollectSelections();
		if (m_leaderId <= 0)
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_DelegateNoLeader);
			return;
		}
		if (!m_conditionState)
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_DelegateNotReach);
			return;
		}
		List<int> list = new List<int>(m_memberIdList) { leaderId };
		int num = GameStaticVar.gamePlayer._0024AlD(m_missionConfig, list);
		foreach (int item in list)
		{
			ConfigDataCharacterBaseInfo configDataCharacterBaseInfo = ConfigDataLoader.Instance.GetConfigDataCharacterBaseInfo(item);
			int num2 = GameStaticVar.gamePlayer._0024MOd(configDataCharacterBaseInfo.FragmentItem_ID, ItemType.ItemType_CharacterFragment);
			if (num > 0 && num2 + num > 180)
			{
				MessageBox.Show(StringTableId.StringTableId_DelegateFragmentOverstepTip, DoDispatch, null);
				return;
			}
		}
		DoDispatch();
	}

	private void DoDispatch()
	{
		if (actionOnOnHandleDispatch != null)
		{
			actionOnOnHandleDispatch(leaderId, m_memberIdList, m_canShare && m_shareToggle.isOn);
		}
	}

	private void OnHandleActorClick(int _1, bool _1)
	{
		bool flag = false;
		foreach (DelegateActorSlotUIController slot in m_slotList)
		{
			if (_1)
			{
				if (!slot.isEmpty && slot.actorId == _1)
				{
					slot.SetEmpty();
					flag = true;
					break;
				}
			}
			else if (!slot.isCooperate && slot.isEmpty)
			{
				slot.SetActor(_1);
				flag = true;
				break;
			}
		}
		if (flag)
		{
			m_listCtrl.SelectActor(_1, !_1);
			CollectSelections();
			if (actionOnOnSelectChange != null)
			{
				actionOnOnSelectChange(m_leaderId, m_memberIdList);
			}
		}
	}

	private int OnCalcActorConditionFit(int _1, bool _1)
	{
		if (funcOnCalcActorConditionFit != null)
		{
			return funcOnCalcActorConditionFit(_1, _1);
		}
		return 0;
	}

	public void UpdateView(int _1, List<int> _1, List<int> _1, bool _1)
	{
		m_missionConfig = ConfigDataLoader.Instance.GetConfigDataDelegateMissionInfo(_1);
		m_memberPool.ReleaseAll();
		m_slotList.Clear();
		m_slotList.Add(m_leaderCtrl);
		m_coTipObj.SetActiveSafely(DelegateUIUtility.IsMissionAssist(m_missionConfig));
		m_coTipObj2.SetActiveSafely(DelegateUIUtility.IsMissionActorPiece(m_missionConfig));
		for (int i = 0; i < m_missionConfig.CharacterCountLimit - 1; i++)
		{
			DelegateActorSlotUIController delegateActorSlotUIController = m_memberPool.FetchComponent<DelegateActorSlotUIController>();
			delegateActorSlotUIController.SetCooperateSlot(_1: false);
			m_slotList.Add(delegateActorSlotUIController);
		}
		if (DelegateUIUtility.IsMissionAssist(m_missionConfig))
		{
			DelegateActorSlotUIController delegateActorSlotUIController2 = m_memberPool.FetchComponent<DelegateActorSlotUIController>();
			delegateActorSlotUIController2.SetCooperateSlot(_1: true);
			m_slotList.Add(delegateActorSlotUIController2);
		}
		UpdateActorListView(_1, _1, _1, _1);
		CollectSelections();
		UpdateDispatchBtnState();
		if (actionOnOnSelectChange != null)
		{
			actionOnOnSelectChange(m_leaderId, m_memberIdList);
		}
		m_canShare = GameStaticVar.gamePlayer._0024OKD(_1, out var _);
		m_shareToggle.SetActiveSafely(m_canShare && m_missionConfig.Type != DelegateType.DelegateType_Assist);
		m_progressBarCtrl.UpdateView();
	}

	public void UpdateActorListView(int _1, List<int> _1, List<int> _1, bool _1)
	{
		m_listCtrl.UpdateView(_1, _1, _1);
		for (int i = 0; i < m_slotList.Count; i++)
		{
			if (!_1.IsNullOrEmpty() && i < _1.Count)
			{
				m_slotList.get_Item(i).SetActor(_1.GetValueSafely(i, 0));
			}
			else
			{
				m_slotList.get_Item(i).SetEmpty();
			}
		}
		m_filterBtnState.SetToUIStateExtra(_1 ? "Orange" : "Blue");
		m_actorEmptyGo.SetActiveSafely(_1.IsNullOrEmpty());
	}

	public void SetConditionState(bool _1)
	{
		m_conditionState = _1;
		UpdateDispatchBtnState();
	}

	private void UpdateDispatchBtnState()
	{
		bool flag = m_leaderId > 0;
		if (m_conditionState & flag)
		{
			m_dispatchBtnStateCtrl.SetToUIStateExtra("Normal");
		}
		else
		{
			m_dispatchBtnStateCtrl.SetToUIStateExtra("Grey");
		}
		if (DelegateUIUtility.GetStashMissionSlotCount() > 0 && DelegateUIUtility.GetProcessingMissionCount(_1: true) >= GameStaticVar.gamePlayer._0024EKD() && m_missionConfig != null && !DelegateUIUtility.IsMissionAssist(m_missionConfig))
		{
			m_dispatchBtnStateCtrl2.SetToUIStateExtra("Join");
		}
		else
		{
			m_dispatchBtnStateCtrl2.SetToUIStateExtra("Normal");
		}
	}

	private void CollectSelections()
	{
		m_memberIdList.Clear();
		m_leaderId = 0;
		for (int i = 0; i < m_slotList.Count; i++)
		{
			DelegateActorSlotUIController delegateActorSlotUIController = m_slotList.get_Item(i);
			if (i == 0)
			{
				m_leaderId = delegateActorSlotUIController.actorId;
			}
			else if (!delegateActorSlotUIController.isEmpty)
			{
				m_memberIdList.Add(delegateActorSlotUIController.actorId);
			}
		}
	}

	private void OnFilterBtnClick()
	{
		if (actionOnFilterClick != null)
		{
			actionOnFilterClick();
		}
	}
}
