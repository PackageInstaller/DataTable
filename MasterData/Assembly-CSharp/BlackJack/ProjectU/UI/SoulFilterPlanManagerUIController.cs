using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using MarchingBytes;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SoulFilterPlanManagerUIController : UIControllerBase
{
	private ENSoulFilterPlanManageUITaskView m_view;

	private SoulFilterPlanUIData m_editData;

	private int m_curSelectPlanIdx = -1;

	private SoulFilterPlanManagerDataUIController m_planDataCtrl;

	private SoulFilterPlanRenameUIController m_renameCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateCtrl;

	[AutoBind("./Detail", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelStateCtrl;

	[AutoBind("./Detail/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_closeBtn;

	[AutoBind("./Detail/RightGroup/ExplainButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_hintBtn;

	[AutoBind("./Detail/LeftGroup/ContentGroup/PlanManagement/Selected", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_createNewBtn;

	[AutoBind("./Detail/LeftGroup/ContentGroup/CancelButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_cancelBtn;

	[AutoBind("./Detail/LeftGroup/ContentGroup/SharePlanButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_shareBtn;

	[AutoBind("./Detail/LeftGroup/ContentGroup/AddNewPlanButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_addNewBtn;

	[AutoBind("./Detail/LeftGroup/ContentGroup/NoneGroup", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_noneGroup;

	[AutoBind("./Detail/RightGroup/RedButtonL", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_redLeftBtn;

	[AutoBind("./Detail/RightGroup/RedButtonL", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_redLeftBtnCtrl;

	[AutoBind("./Detail/RightGroup/EditPlanButtonR", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_rightBtn;

	[AutoBind("./Detail/RightGroup/EditPlanButtonR", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_rightBtnCtrl;

	[AutoBind("./Detail/RightGroup/MiddleButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_middleBtn;

	[AutoBind("./Detail/RightGroup/TopGroup/EditName/EditButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_editNameBtn;

	[AutoBind("./Detail/RightGroup/TopGroup/EditName/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_planName;

	[AutoBind("./Detail/LeftGroup/ContentGroup/PlanManagement/PlanScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public EasyObjectPool m_planItemPool;

	[AutoBind("./Detail/LeftGroup/ContentGroup/PlanManagement/PlanScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public LoopVerticalScrollRect m_planScrollView;

	[AutoBind("./Detail/LeftGroup/ContentGroup/PlanManagement/PlanScrollView/PlanGroup", AutoBindAttribute.InitState.Inactive, false)]
	public Transform m_planItemPrefab;

	[AutoBind("./Detail/RightGroup", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_rightRootPrefab;

	public event Action<SoulFilterPlanUIData, string> EventOnNewPlan;

	public event Action<SoulFilterPlanUIData, int, string> EventOnModifyPlan;

	public event Action<string, int> EventOnRenamePlan;

	public event Action<int> EventOnDeletePlan;

	public event Action EventOnClose;

	public event Action<ConfigDataSoulSuitInfo, List<SoulItemInfo>> EventOnWatchSoulGetApproach;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_planItemPool.CreatePools();
		m_planItemPool.EventOnPoolObjectCreated += OnPlanItemPoolObjectCreate;
		m_planDataCtrl = GameObjectUtility.AddControllerToGameObject<SoulFilterPlanManagerDataUIController>(m_rightRootPrefab.gameObject);
		SoulFilterPlanManagerDataUIController planDataCtrl = m_planDataCtrl;
		planDataCtrl.EventOnWatchSoulGetApproach = (Action<ConfigDataSoulSuitInfo, List<SoulItemInfo>>)Delegate.Combine(planDataCtrl.EventOnWatchSoulGetApproach, new Action<ConfigDataSoulSuitInfo, List<SoulItemInfo>>(OnDataCtrlWatchSoulGetApproach));
		m_createNewBtn.OnClick.AddListener(SendCreateNewReq);
		m_addNewBtn.OnClick.AddListener(OnAddNewBtnClick);
		m_cancelBtn.OnClick.AddListener(OnCancelBtnClick);
		m_redLeftBtn.OnClick.AddListener(OnRightLeftBtnClick);
		m_rightBtn.OnClick.AddListener(OnRightRightBtnClick);
		m_editNameBtn.OnClick.AddListener(OnEditNameBtnClick);
		m_closeBtn.OnClick.AddListener(OnCloseBtnClick);
	}

	public UIProcess GetShowOrCloseUIProcess(bool p1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateCtrl, p1 ? "Show" : "Close", p3: false, p4: true));
	}

	public void UpdatePanelInfo(ENSoulFilterPlanManageUITaskView p1, SoulFilterPlanUIData p2, int p3)
	{
		m_view = ENSoulFilterPlanManageUITaskView.none;
		m_editData = p2;
		m_curSelectPlanIdx = p3;
		ChangePanelByView(p1);
		UpdateLeftScrollView(p1: true);
		m_planDataCtrl.CloseTongHunCtrl();
	}

	public void RefreshFilterContent()
	{
		m_planDataCtrl.RefreshTongHunCtrlContent();
	}

	public void UpdatePanelInfo(ENSoulFilterPlanManageUITaskView p1)
	{
		ChangePanelByView(p1);
		UpdateLeftScrollView(p1: false);
	}

	public void UpdatePanelInfo(ENSoulFilterPlanManageUITaskView p1, int p2)
	{
		m_curSelectPlanIdx = p2;
		UpdatePanelInfo(p1);
	}

	private void UpdateData(int p1)
	{
		m_curSelectPlanIdx = p1;
		if (m_editData == null)
		{
			m_editData = new SoulFilterPlanUIData();
		}
		if (m_view != ENSoulFilterPlanManageUITaskView.createPlan && m_view != ENSoulFilterPlanManageUITaskView.savePlan)
		{
			IEnumerable<SoulFilterPlanInfo> enumerable = ((GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext) ? projectUPlayerContext.GamePlayer._0024vdD() : null);
			int num = ((enumerable != null) ? enumerable.Count() : 0);
			SoulFilterPlanInfo soulFilterPlanInfo = ((p1 >= 0 && p1 < num) ? enumerable.ElementAt(p1) : null);
			SetEditPlanName(soulFilterPlanInfo.GetNameEx());
			Dictionary<uint, byte> filterValues = soulFilterPlanInfo?.FilterInfos;
			List<int> soulTypeIds = soulFilterPlanInfo?.NameIds;
			m_editData.SetFilterValues(filterValues);
			m_editData.SetSoulTypeIds(soulTypeIds);
		}
	}

	private void UpdateLeftScrollView(bool p1)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return;
		}
		int num = projectUPlayerContext.GamePlayer._0024vdD().Count();
		m_planScrollView.totalCount = num;
		if (p1)
		{
			int p2 = Mathf.Clamp(m_curSelectPlanIdx - 4, 0, (num - 4 > 0) ? (num - 4) : 0);
			m_planScrollView.RefillCells(p2);
			m_planScrollView.normalizedPosition = Vector2.one;
		}
		else
		{
			int value = m_planScrollView.StartItemIndex;
			Vector2 normalizedPosition = m_planScrollView.normalizedPosition;
			float height = m_planItemPool.poolInfo[0].prefab.GetComponent<RectTransform>().rect.height;
			float height2 = m_planScrollView.GetComponent<RectTransform>().rect.height;
			if (m_planScrollView.content.rect.height > height2)
			{
				int num2 = m_planScrollView.StartItemIndex;
				for (int i = 0; i < m_planScrollView.content.childCount; i++)
				{
					RectTransform component = m_planScrollView.content.GetChild(i).GetComponent<RectTransform>();
					float num3 = component.anchoredPosition.y + m_planScrollView.content.anchoredPosition.y;
					if (num3 > 0f && num3 < height)
					{
						num2 = component.GetComponent<ScrollItemBaseUIController>().ItemIndex;
						break;
					}
				}
				int num4 = Mathf.FloorToInt(height2 / height);
				int num5 = num2 + num4;
				if (m_curSelectPlanIdx < num2)
				{
					value = m_curSelectPlanIdx;
					normalizedPosition = Vector2.one;
				}
				if (m_curSelectPlanIdx >= num5)
				{
					value = m_curSelectPlanIdx - num4;
					normalizedPosition = Vector2.zero;
				}
			}
			value = Mathf.Clamp(value, 0, (num > 0) ? (num - 1) : 0);
			m_planScrollView.RefillCells(value, p2: false);
			m_planScrollView.normalizedPosition = normalizedPosition;
		}
		m_noneGroup.SetActiveSafely(num <= 0);
	}

	private void ChangePanelByView(ENSoulFilterPlanManageUITaskView p1)
	{
		ENSoulFilterPlanManageUITaskView view = m_view;
		m_view = p1;
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return;
		}
		int num = projectUPlayerContext.GamePlayer._0024vdD().Count();
		m_redLeftBtnCtrl.SetToUIStateExtra((p1 == ENSoulFilterPlanManageUITaskView.plans) ? "Delete" : "Cancel");
		m_rightBtnCtrl.SetToUIStateExtra((p1 == ENSoulFilterPlanManageUITaskView.plans) ? "Edit" : "Save");
		int num2 = m_curSelectPlanIdx;
		if (p1 == ENSoulFilterPlanManageUITaskView.plans)
		{
			if (view == ENSoulFilterPlanManageUITaskView.createPlan)
			{
				num2 = num - 1;
			}
			if (view == ENSoulFilterPlanManageUITaskView.savePlan && num2 < 0)
			{
				num2 = num - 1;
			}
			if (num2 < 0 && num > 0)
			{
				num2 = 0;
			}
			if (num2 >= num)
			{
				num2 = num - 1;
			}
		}
		if (p1 == ENSoulFilterPlanManageUITaskView.createPlan || p1 == ENSoulFilterPlanManageUITaskView.savePlan)
		{
			num2 = -1;
		}
		if ((p1 == ENSoulFilterPlanManageUITaskView.createPlan || p1 == ENSoulFilterPlanManageUITaskView.savePlan) && view != p1)
		{
			m_planName.text = ((SoulFilterPlanInfo)null).GetNameEx();
		}
		UpdateData(num2);
		string p2 = "plans";
		if (p1 == ENSoulFilterPlanManageUITaskView.createPlan)
		{
			p2 = "createPlan";
		}
		if (p1 == ENSoulFilterPlanManageUITaskView.modifyPlan)
		{
			p2 = "modifyPlan";
		}
		if (p1 == ENSoulFilterPlanManageUITaskView.savePlan)
		{
			p2 = "savePlan";
		}
		m_panelStateCtrl.SetToUIStateExtra(p2);
		if (m_redLeftBtn.IsActive())
		{
			m_redLeftBtn.SetActiveSafely(num > 0);
		}
		if (m_rightBtn.IsActive())
		{
			m_rightBtn.SetActiveSafely(num > 0);
		}
		if (m_shareBtn.IsActive())
		{
			m_shareBtn.SetActiveSafely(num > 0);
		}
		UpdateLeftSimpleItemState(m_curSelectPlanIdx);
		UpdateRightFilterData();
	}

	private void UpdateLeftSimpleItemState(int p1)
	{
		UpdatePlanSimpleItemSelectState(p1);
		UpdatePlanSimpleInterable(p1);
	}

	private void UpdateRightFilterData()
	{
		bool p = m_view == ENSoulFilterPlanManageUITaskView.modifyPlan || m_view == ENSoulFilterPlanManageUITaskView.createPlan;
		m_planDataCtrl.UpdateView(m_editData, null, p);
		m_planDataCtrl.SetAutoMaskInteractable(m_view != ENSoulFilterPlanManageUITaskView.plans);
	}

	private void OnPlanItemPoolObjectCreate(string p1, GameObject p2)
	{
		SoulFilterPlanSimpleItemUIController soulFilterPlanSimpleItemUIController = GameObjectUtility.AddControllerToGameObject<SoulFilterPlanSimpleItemUIController>(p2);
		soulFilterPlanSimpleItemUIController.Init(soulFilterPlanSimpleItemUIController);
		soulFilterPlanSimpleItemUIController.EventOnUIItemClick = (Action<UIControllerBase>)Delegate.Combine(soulFilterPlanSimpleItemUIController.EventOnUIItemClick, new Action<UIControllerBase>(OnPlanSimpleItemClick));
		soulFilterPlanSimpleItemUIController.EventOnUIItemNeedFill = (Action<UIControllerBase>)Delegate.Combine(soulFilterPlanSimpleItemUIController.EventOnUIItemNeedFill, new Action<UIControllerBase>(OnPlanSimpleItemFill));
	}

	private void OnPlanSimpleItemClick(UIControllerBase p1)
	{
		SoulFilterPlanSimpleItemUIController soulFilterPlanSimpleItemUIController = p1 as SoulFilterPlanSimpleItemUIController;
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return;
		}
		SoulFilterPlanInfo p2 = projectUPlayerContext.GamePlayer._0024vdD().ElementAt(soulFilterPlanSimpleItemUIController.ItemIndex);
		if (m_view == ENSoulFilterPlanManageUITaskView.savePlan)
		{
			int idx = soulFilterPlanSimpleItemUIController.ItemIndex;
			UpdatePlanSimpleItemSelectState(idx);
			MessageBox.Show(string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_SoulFilterPlanTip1), p2.GetNameEx()), () =>
			{
				if (EventOnModifyPlan != null)
				{
					EventOnModifyPlan(m_editData, idx, m_planName.text);
				}
			}, null, MessageBoxType.Normal, p5: true);
		}
		else
		{
			m_curSelectPlanIdx = soulFilterPlanSimpleItemUIController.ItemIndex;
			ChangePanelByView(m_view);
		}
	}

	private void OnPlanSimpleItemFill(UIControllerBase p1)
	{
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext)
		{
			IEnumerable<SoulFilterPlanInfo> source = projectUPlayerContext.GamePlayer._0024vdD();
			SoulFilterPlanSimpleItemUIController soulFilterPlanSimpleItemUIController = p1 as SoulFilterPlanSimpleItemUIController;
			soulFilterPlanSimpleItemUIController.UpdateView(source.ElementAt(soulFilterPlanSimpleItemUIController.ItemIndex));
			soulFilterPlanSimpleItemUIController.UpdateMSelectState(soulFilterPlanSimpleItemUIController.ItemIndex == m_curSelectPlanIdx);
			soulFilterPlanSimpleItemUIController.UpdateGrayState(!GetLeftSimpleItemInterable(soulFilterPlanSimpleItemUIController.ItemIndex, m_curSelectPlanIdx));
		}
	}

	private void UpdatePlanSimpleItemSelectState(int p1)
	{
		int childCount = m_planScrollView.content.transform.childCount;
		for (int i = 0; i < childCount; i++)
		{
			SoulFilterPlanSimpleItemUIController component = m_planScrollView.content.GetChild(i).GetComponent<SoulFilterPlanSimpleItemUIController>();
			component.UpdateMSelectState(component.ItemIndex == p1);
		}
	}

	private void UpdatePlanSimpleInterable(int p1)
	{
		int childCount = m_planScrollView.content.transform.childCount;
		for (int i = 0; i < childCount; i++)
		{
			SoulFilterPlanSimpleItemUIController component = m_planScrollView.content.GetChild(i).GetComponent<SoulFilterPlanSimpleItemUIController>();
			bool leftSimpleItemInterable = GetLeftSimpleItemInterable(component.ItemIndex, p1);
			component.UpdateGrayState(!leftSimpleItemInterable);
		}
	}

	private bool GetLeftSimpleItemInterable(int p1, int p2)
	{
		if (p1 == p2)
		{
			return m_view != ENSoulFilterPlanManageUITaskView.createPlan;
		}
		if (m_view != ENSoulFilterPlanManageUITaskView.plans)
		{
			return m_view == ENSoulFilterPlanManageUITaskView.savePlan;
		}
		return true;
	}

	private void SendCreateNewReq()
	{
		if (EventOnNewPlan != null)
		{
			EventOnNewPlan(m_editData, m_planName.text);
		}
	}

	private void OnAddNewBtnClick()
	{
		if (!SoulFilterPlanFilterUIUtil.IsSoulFilterPlanFull(1))
		{
			m_editData = null;
			ChangePanelByView(ENSoulFilterPlanManageUITaskView.createPlan);
		}
	}

	private void OnCancelBtnClick()
	{
		ChangePanelByView(ENSoulFilterPlanManageUITaskView.plans);
	}

	private void OnCloseBtnClick()
	{
		if (m_view == ENSoulFilterPlanManageUITaskView.savePlan || m_view == ENSoulFilterPlanManageUITaskView.plans)
		{
			if (EventOnClose != null)
			{
				EventOnClose();
			}
		}
		else
		{
			ChangePanelByView(ENSoulFilterPlanManageUITaskView.plans);
		}
	}

	private void OnRightLeftBtnClick()
	{
		if (m_view != ENSoulFilterPlanManageUITaskView.plans)
		{
			ChangePanelByView(ENSoulFilterPlanManageUITaskView.plans);
		}
		else
		{
			if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
			{
				return;
			}
			SoulFilterPlanInfo p = projectUPlayerContext.GamePlayer._0024vdD().ElementAt(m_curSelectPlanIdx);
			if (MessageBox.NeedConfirm(ENMessageBoxConfirmMask.SoulFilterPlanDel))
			{
				MessageBox.Show(string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_SoulFilterPlanTip4), p.GetNameEx()), () =>
				{
					if (EventOnDeletePlan != null)
					{
						EventOnDeletePlan(m_curSelectPlanIdx);
					}
				}, null, (bool flag) =>
				{
					MessageBox.SetConfirmMask(ENMessageBoxConfirmMask.SoulFilterPlanDel, !flag);
				}, ConfigDataUtils._0024thb(StringTableId.StringTableId_InnerNotHint));
			}
			else if (EventOnDeletePlan != null)
			{
				EventOnDeletePlan(m_curSelectPlanIdx);
			}
		}
	}

	private void OnRightRightBtnClick()
	{
		if (m_view != ENSoulFilterPlanManageUITaskView.plans)
		{
			if (EventOnModifyPlan != null)
			{
				EventOnModifyPlan(m_editData, m_curSelectPlanIdx, m_planName.text);
			}
		}
		else
		{
			ChangePanelByView(ENSoulFilterPlanManageUITaskView.modifyPlan);
		}
	}

	private void OnEditNameBtnClick()
	{
		if (null == m_renameCtrl)
		{
			GameObject p = GameObjectUtility.CloneGameObject(AssetUtility.GetAsset<GameObject>("Assets/GameProject/RuntimeAssets/UI/UIPrefab/HeroPrefab_ABS/SoulStoneNameUIPrefab.prefab"), transform);
			m_renameCtrl = GameObjectUtility.AddControllerToGameObject<SoulFilterPlanRenameUIController>(p);
			m_renameCtrl.EventOnConfirm += OnRenameConfirm;
		}
		m_renameCtrl.ShowOrCloseEffect(p1: true);
		m_renameCtrl.UpdatePanelInfo(m_planName.text);
	}

	private void OnRenameConfirm(string p1)
	{
		SetEditPlanName(p1);
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } && m_view == ENSoulFilterPlanManageUITaskView.modifyPlan && EventOnRenamePlan != null)
		{
			EventOnRenamePlan(p1, m_curSelectPlanIdx);
		}
	}

	private void SetEditPlanName(string p1)
	{
		m_planName.text = p1;
	}

	private void OnDataCtrlWatchSoulGetApproach(ConfigDataSoulSuitInfo p1, List<SoulItemInfo> p2)
	{
		if (EventOnWatchSoulGetApproach != null)
		{
			EventOnWatchSoulGetApproach(p1, p2);
		}
	}
}
