using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Guide;
using BlackJack.ProjectU.Other;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class GuideGMUIController : UIControllerBase
{
	private enum EState
	{
		Group,
		Step
	}

	[AutoBind("./TitleText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_titleText;

	[AutoBind("./ScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	private GameObjectPool m_groupItemPool;

	[AutoBind("./ReturnBtn", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_returnBtn;

	[AutoBind("./BottomRightBtnGroup/CompleteCurBtn", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_completeCurBtn;

	[AutoBind("./BottomRightBtnGroup/CompleteAllBtn", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_completeAllBtn;

	[AutoBind("./BottomRightBtnGroup/LockAllBtn", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_lockAllBtn;

	[AutoBind("./BottomLeftBtnGroup/LockBtn", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_lockBtn;

	[AutoBind("./BottomLeftBtnGroup/UnlockBtn", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_unlockBtn;

	[AutoBind("./BottomLeftBtnGroup/CompleteBtn", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_completeBtn;

	[AutoBind("./BottomLeftBtnGroup/StartBtn", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_startBtn;

	[AutoBind("./BottomLeftBtnGroup/ActionBtn", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_actionBtn;

	[AutoBind("./BottomLeftBtnGroup/DetailBtn", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_detailBtn;

	[AutoBind("./BottomLeftBtnGroup/ResetBtn", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_resetBtn;

	[AutoBind("./BottomLeftBtnGroup/UnsafeBtn", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_unsafeBtn;

	public Action actionOnReturnBtnClicked;

	public Action actionOnCompleteCurBtnClicked;

	public Action actionOnCompleteAllBtnClicked;

	public Action actionOnLockAllBtnClicked;

	public Action<GuideGroupInfo> actionOnLockBtnClicked;

	public Action<GuideGroupInfo> actionOnUnlockBtnClicked;

	public Action<GuideGroupInfo> actionOnCompleteBtnClicked;

	public Action<GuideGroupInfo> actionOnStartBtnClicked;

	public Action<GuideGroupInfo> actionOnResetBtnClicked;

	public Action<GuideGroupInfo> actionOnUnsafeBtnClicked;

	public Action<GuideGroupInfo, GuideStepInfo> actionOnActionBtnClicked;

	private List<GuideGMItemUIController> m_itemCtrlList = new List<GuideGMItemUIController>();

	private GuideGroupInfo m_selectedGroupInfo;

	private GuideStepInfo m_selectedStepInfo;

	private EState m_state;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_returnBtn.onClick.AddListener(OnReturnBtnClicked);
		m_completeCurBtn.onClick.AddListener(OnCompleteCurBtnClicked);
		m_completeAllBtn.onClick.AddListener(OnCompleteAllBtnClicked);
		m_lockAllBtn.onClick.AddListener(OnLockAllBtnClicked);
		m_lockBtn.onClick.AddListener(OnLockBtnClicked);
		m_unlockBtn.onClick.AddListener(OnUnlockBtnClicked);
		m_completeBtn.onClick.AddListener(OnCompleteBtnClicked);
		m_startBtn.onClick.AddListener(OnStartBtnClicked);
		m_actionBtn.onClick.AddListener(OnActionBtnClicked);
		m_detailBtn.onClick.AddListener(OnDetailBtnClicked);
		m_resetBtn.onClick.AddListener(OnResetBtnClicked);
		m_unsafeBtn.onClick.AddListener(OnUnsafeBtnClicked);
		m_groupItemPool.Init(OnGroupItemInit);
	}

	private void OnGroupItemInit(GameObjectPool.PoolObjHolder p1)
	{
		GuideGMItemUIController guideGMItemUIController = GameObjectUtility.AddControllerToGameObject<GuideGMItemUIController>(p1.obj);
		guideGMItemUIController.actionOnClicked = (Action<GuideGMItemUIController>)Delegate.Combine(guideGMItemUIController.actionOnClicked, new Action<GuideGMItemUIController>(OnItemClicked));
		p1.AddComponent(guideGMItemUIController);
	}

	private void OnItemClicked(GuideGMItemUIController p1)
	{
		if (m_state == EState.Group)
		{
			GuideGMItemUIController selectedCtrlByGroupInfo = GetSelectedCtrlByGroupInfo();
			if (selectedCtrlByGroupInfo != null)
			{
				selectedCtrlByGroupInfo.SetHighlight(p1: false);
			}
			m_selectedGroupInfo = p1.groupInfo;
		}
		else if (m_state == EState.Step)
		{
			GuideGMItemUIController selectedCtrlByStepInfo = GetSelectedCtrlByStepInfo();
			if (selectedCtrlByStepInfo != null)
			{
				selectedCtrlByStepInfo.SetHighlight(p1: false);
			}
			m_selectedStepInfo = p1.stepInfo;
		}
		p1.SetHighlight(p1: true);
		UpdateBtnGroup();
	}

	private void OnReturnBtnClicked()
	{
		if (m_state == EState.Group)
		{
			if (actionOnReturnBtnClicked != null)
			{
				actionOnReturnBtnClicked();
			}
		}
		else if (m_state == EState.Step)
		{
			UpdateGroupState();
		}
	}

	private void OnCompleteCurBtnClicked()
	{
		if (actionOnCompleteCurBtnClicked != null)
		{
			actionOnCompleteCurBtnClicked();
		}
	}

	private void OnCompleteAllBtnClicked()
	{
		if (actionOnCompleteAllBtnClicked != null)
		{
			actionOnCompleteAllBtnClicked();
		}
	}

	private void OnLockAllBtnClicked()
	{
		if (actionOnLockAllBtnClicked != null)
		{
			actionOnLockAllBtnClicked();
		}
	}

	private void OnLockBtnClicked()
	{
		if (actionOnLockBtnClicked != null)
		{
			actionOnLockBtnClicked(m_selectedGroupInfo);
		}
	}

	private void OnUnlockBtnClicked()
	{
		if (actionOnUnlockBtnClicked != null)
		{
			actionOnUnlockBtnClicked(m_selectedGroupInfo);
		}
	}

	private void OnCompleteBtnClicked()
	{
		if (actionOnCompleteBtnClicked != null)
		{
			actionOnCompleteBtnClicked(m_selectedGroupInfo);
		}
	}

	private void OnStartBtnClicked()
	{
		if (actionOnStartBtnClicked != null)
		{
			actionOnStartBtnClicked(m_selectedGroupInfo);
		}
	}

	private void OnActionBtnClicked()
	{
		if (actionOnActionBtnClicked != null)
		{
			actionOnActionBtnClicked(m_selectedGroupInfo, m_selectedStepInfo);
		}
	}

	private void OnResetBtnClicked()
	{
		if (actionOnResetBtnClicked != null)
		{
			actionOnResetBtnClicked(m_selectedGroupInfo);
		}
	}

	private void OnUnsafeBtnClicked()
	{
		if (actionOnUnsafeBtnClicked != null)
		{
			actionOnUnsafeBtnClicked(m_selectedGroupInfo);
		}
	}

	private void OnDetailBtnClicked()
	{
		m_state = EState.Step;
		UpdateStepState();
	}

	public void UpdateGroupState()
	{
		m_state = EState.Group;
		m_itemCtrlList.Clear();
		m_groupItemPool.ReleaseAll();
		foreach (GuideGroupInfo guideGroup in Singleton<GuideManager>.Instance.guideGroupList)
		{
			if (guideGroup.needShowInGmUi)
			{
				GuideGMItemUIController guideGMItemUIController = m_groupItemPool.FetchComponent<GuideGMItemUIController>();
				guideGMItemUIController.SetHighlight(p1: false);
				guideGMItemUIController.SetInfo(guideGroup);
				m_itemCtrlList.Add(guideGMItemUIController);
				if (m_selectedGroupInfo == null)
				{
					m_selectedGroupInfo = guideGroup;
				}
			}
		}
		GuideGMItemUIController selectedCtrlByGroupInfo = GetSelectedCtrlByGroupInfo();
		if (selectedCtrlByGroupInfo != null)
		{
			selectedCtrlByGroupInfo.SetHighlight(p1: true);
		}
		UpdateBtnGroup();
	}

	public void UpdateStepState()
	{
		m_itemCtrlList.Clear();
		m_groupItemPool.ReleaseAll();
		foreach (GuideStepInfo step in m_selectedGroupInfo.stepList)
		{
			GuideGMItemUIController guideGMItemUIController = m_groupItemPool.FetchComponent<GuideGMItemUIController>();
			guideGMItemUIController.SetHighlight(p1: false);
			guideGMItemUIController.SetInfo(step);
			m_itemCtrlList.Add(guideGMItemUIController);
		}
		if (m_selectedStepInfo == null)
		{
			m_selectedStepInfo = m_selectedGroupInfo.firstStep;
		}
		GuideGMItemUIController selectedCtrlByStepInfo = GetSelectedCtrlByStepInfo();
		if (selectedCtrlByStepInfo == null)
		{
			m_selectedStepInfo = m_selectedGroupInfo.firstStep;
		}
		selectedCtrlByStepInfo = GetSelectedCtrlByStepInfo();
		if (selectedCtrlByStepInfo != null)
		{
			selectedCtrlByStepInfo.SetHighlight(p1: true);
		}
		UpdateBtnGroup();
	}

	private GuideGMItemUIController GetSelectedCtrlByGroupInfo()
	{
		foreach (GuideGMItemUIController itemCtrl in m_itemCtrlList)
		{
			if (itemCtrl.groupInfo == m_selectedGroupInfo)
			{
				return itemCtrl;
			}
		}
		return null;
	}

	private GuideGMItemUIController GetSelectedCtrlByStepInfo()
	{
		foreach (GuideGMItemUIController itemCtrl in m_itemCtrlList)
		{
			if (itemCtrl.stepInfo == m_selectedStepInfo)
			{
				return itemCtrl;
			}
		}
		return null;
	}

	private void UpdateBtnGroup()
	{
		if (m_state == EState.Group)
		{
			GuideGMItemUIController selectedCtrlByGroupInfo = GetSelectedCtrlByGroupInfo();
			m_actionBtn.SetActiveSafely(p2: false);
			m_detailBtn.SetActiveSafely(p2: true);
			m_unsafeBtn.SetActiveSafely(p2: true);
			switch (selectedCtrlByGroupInfo.state)
			{
			case GuideGMItemUIController.EState.Normal:
				m_startBtn.SetActiveSafely(p2: true);
				m_completeBtn.SetActiveSafely(p2: true);
				m_lockBtn.SetActiveSafely(p2: true);
				m_unlockBtn.SetActiveSafely(p2: false);
				m_resetBtn.SetActiveSafely(p2: false);
				break;
			case GuideGMItemUIController.EState.Lock:
				m_startBtn.SetActiveSafely(p2: true);
				m_completeBtn.SetActiveSafely(p2: false);
				m_lockBtn.SetActiveSafely(p2: false);
				m_unlockBtn.SetActiveSafely(p2: true);
				m_resetBtn.SetActiveSafely(p2: false);
				break;
			case GuideGMItemUIController.EState.Complete:
				m_startBtn.SetActiveSafely(p2: true);
				m_completeBtn.SetActiveSafely(p2: false);
				m_lockBtn.SetActiveSafely(p2: false);
				m_unlockBtn.SetActiveSafely(p2: false);
				m_resetBtn.SetActiveSafely(p2: true);
				break;
			case GuideGMItemUIController.EState.Running:
				m_startBtn.SetActiveSafely(p2: false);
				m_completeBtn.SetActiveSafely(p2: true);
				m_lockBtn.SetActiveSafely(p2: true);
				m_unlockBtn.SetActiveSafely(p2: false);
				m_resetBtn.SetActiveSafely(p2: false);
				break;
			}
		}
		else if (m_state == EState.Step)
		{
			m_actionBtn.SetActiveSafely(p2: true);
			m_detailBtn.SetActiveSafely(p2: false);
			m_startBtn.SetActiveSafely(p2: false);
			m_lockBtn.SetActiveSafely(p2: false);
			m_unlockBtn.SetActiveSafely(p2: false);
			m_completeBtn.SetActiveSafely(p2: false);
			m_resetBtn.SetActiveSafely(p2: false);
			m_unsafeBtn.SetActiveSafely(p2: false);
		}
	}
}
