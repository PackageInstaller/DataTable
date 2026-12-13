using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using DG.Tweening;
using MarchingBytes;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SouShenCardGroupSelectUIController : UIControllerBase
{
	public Action<List<int>> EventOnSwitchItem;

	public Action<int> EventOnDelGroup;

	public Action<int> EventOnGetExportCode;

	public Action<int> EventOnSelectGroup;

	private List<SouShenCardGroupInfo> m_groupLst = new List<SouShenCardGroupInfo>();

	private List<int> m_groupIds = new List<int>();

	private Tweener m_tween1;

	private Tweener m_tween2;

	private int m_selectGroupId;

	private SouShenCardGroupEditButtonGroupController m_editPanelCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateCtrl;

	[AutoBind("./Detail", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_contentCtrl;

	[AutoBind("./Detail/EditPopup", AutoBindAttribute.InitState.Inactive, false)]
	public Transform m_editTrans;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_closeBtn;

	[AutoBind("./Detail/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backBtn;

	[AutoBind("./Detail/ButtonGroup/ReplicateButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_importNewBtn;

	[AutoBind("./Detail/ButtonGroup/CustomizeButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_newBtn;

	[AutoBind("./Prefab/ItemPrefab", AutoBindAttribute.InitState.Inactive, false)]
	public Transform m_groupPrefab;

	[AutoBind("./Detail/GroupingScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public SouShenCardGroupSelectLoopRect m_groupScroll;

	[AutoBind("./Detail/GroupingScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public EasyObjectPool m_groupPool;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_editPanelCtrl = GameObjectUtility.AddControllerToGameObject<SouShenCardGroupEditButtonGroupController>(m_editTrans.gameObject);
		m_editPanelCtrl.EventOnEdit1BtnClick = OnMoveUpBtnClick;
		m_editPanelCtrl.EventOnEdit2BtnClick = OnMoveDownBtnClick;
		m_editPanelCtrl.EventOnEdit3BtnClick = OnCopyCodeBtnClick;
		m_editPanelCtrl.EventOnEdit4BtnClick = OnDelBtnClick;
		m_editPanelCtrl.EventOnCloseBtnClick = OnEditPanelClose;
		m_groupPool.CreatePools();
		m_groupPool.EventOnPoolObjectCreated += OnGroupPoolObjectCreated;
		m_groupScroll.PreLoadLength = m_groupPrefab.GetComponent<LayoutElement>().preferredHeight + 2f;
	}

	public UIProcess GetShowOrCloseUIProcess(bool _1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateCtrl, _1 ? "Show" : "Close", false, true));
	}

	public void UpdatePanelInfo(bool _1, bool _1 = false)
	{
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext)
		{
			m_groupLst.Clear();
			m_groupLst.AddRange(projectUPlayerContext.GamePlayer._0024AEe());
			m_groupLst.Sort((SouShenCardGroupInfo souShenCardGroupInfo, SouShenCardGroupInfo souShenCardGroupInfo2) => souShenCardGroupInfo.SortId - souShenCardGroupInfo2.SortId);
			UpdatePanelView(_1, _1);
		}
	}

	private void UpdatePanelView(bool _1, bool _1 = false)
	{
		m_groupScroll.totalCount = m_groupLst.Count;
		if (_1)
		{
			int num = ((m_groupLst.Count > 0) ? (m_groupLst.Count - 1) : 0);
			m_groupScroll.RefillCells(num);
			m_groupScroll.verticalNormalizedPosition = 0f;
		}
		else
		{
			float verticalNormalizedPosition = m_groupScroll.verticalNormalizedPosition;
			int num2 = ((!_1) ? m_groupScroll.StartItemIndex : 0);
			num2 = ((m_groupLst.Count > num2) ? num2 : 0);
			m_groupScroll.RefillCells(num2, _1);
			if (!_1)
			{
				m_groupScroll.verticalNormalizedPosition = verticalNormalizedPosition;
			}
		}
		m_contentCtrl.SetToUIStateExtra((m_groupLst.Count > 0) ? "Normal" : "Empty");
	}

	private void OnGroupPoolObjectCreated(string _1, GameObject _1)
	{
		SouShenCardGroupSelectItemUIController souShenCardGroupSelectItemUIController = GameObjectUtility.AddControllerToGameObject<SouShenCardGroupSelectItemUIController>(_1);
		souShenCardGroupSelectItemUIController.Init(souShenCardGroupSelectItemUIController);
		souShenCardGroupSelectItemUIController.EventOnUIItemNeedFill = (Action<UIControllerBase>)Delegate.Combine(souShenCardGroupSelectItemUIController.EventOnUIItemNeedFill, new Action<UIControllerBase>(OnItemNeedFill));
		souShenCardGroupSelectItemUIController.EventOnUIItemClick = (Action<UIControllerBase>)Delegate.Combine(souShenCardGroupSelectItemUIController.EventOnUIItemClick, new Action<UIControllerBase>(OnItemClick));
		souShenCardGroupSelectItemUIController.EventOnUIItemEditClick = OnItemEditClick;
	}

	private void OnItemNeedFill(UIControllerBase _1)
	{
		SouShenCardGroupSelectItemUIController souShenCardGroupSelectItemUIController = _1 as SouShenCardGroupSelectItemUIController;
		souShenCardGroupSelectItemUIController.UpdateView(m_groupLst.get_Item(souShenCardGroupSelectItemUIController.ItemIndex));
	}

	private void OnItemClick(UIControllerBase _1)
	{
		SouShenCardGroupSelectItemUIController souShenCardGroupSelectItemUIController = _1 as SouShenCardGroupSelectItemUIController;
		if (EventOnSelectGroup != null)
		{
			EventOnSelectGroup(souShenCardGroupSelectItemUIController.GroupId);
		}
	}

	private void OnItemEditClick(UIControllerBase _1)
	{
		SouShenCardGroupSelectItemUIController souShenCardGroupSelectItemUIController = _1 as SouShenCardGroupSelectItemUIController;
		m_selectGroupId = souShenCardGroupSelectItemUIController.GroupId;
		m_editPanelCtrl.ShowAllButton();
		if (souShenCardGroupSelectItemUIController.ItemIndex == 0)
		{
			m_editPanelCtrl.HideButton(0);
		}
		if (souShenCardGroupSelectItemUIController.ItemIndex == m_groupLst.Count - 1)
		{
			m_editPanelCtrl.HideButton(1);
		}
		Vector3 vector = m_editTrans.worldToLocalMatrix.MultiplyPoint3x4(_1.transform.position);
		m_editPanelCtrl.Show(new Vector2(vector.x - 470f, vector.y + 200f));
	}

	private void OnEditPanelClose()
	{
		m_selectGroupId = 0;
	}

	private void OnMoveUpBtnClick()
	{
		int selectGroupId = m_selectGroupId;
		m_editPanelCtrl.Close();
		MoveItem(selectGroupId, _1: true);
	}

	private void OnMoveDownBtnClick()
	{
		int selectGroupId = m_selectGroupId;
		m_editPanelCtrl.Close();
		MoveItem(selectGroupId, _1: false);
	}

	private void OnDelBtnClick()
	{
		int selectGroupId = m_selectGroupId;
		m_editPanelCtrl.Close();
		if (EventOnDelGroup != null)
		{
			EventOnDelGroup(selectGroupId);
		}
	}

	private void OnCopyCodeBtnClick()
	{
		int selectGroupId = m_selectGroupId;
		m_editPanelCtrl.Close();
		if (EventOnGetExportCode != null)
		{
			EventOnGetExportCode(selectGroupId);
		}
	}

	private void MoveItem(int _1, bool _1)
	{
		int num = -1;
		SouShenCardGroupInfo souShenCardGroupInfo = null;
		for (int i = 0; i < m_groupLst.Count; i++)
		{
			if (_1 == m_groupLst.get_Item(i).GroupId)
			{
				num = i;
				souShenCardGroupInfo = m_groupLst.get_Item(i);
				break;
			}
		}
		if (num < 0 || ((num == 0) & _1) || (num == m_groupLst.Count - 1 && !_1) || IsMovingItem())
		{
			return;
		}
		int index = (_1 ? (num - 1) : (num + 1));
		SouShenCardGroupInfo souShenCardGroupInfo2 = m_groupLst.get_Item(index);
		SouShenCardGroupSelectItemUIController switchItem = null;
		SouShenCardGroupSelectItemUIController switchToItem = null;
		for (int j = 0; j < m_groupScroll.content.childCount; j++)
		{
			SouShenCardGroupSelectItemUIController component = m_groupScroll.content.GetChild(j).GetComponent<SouShenCardGroupSelectItemUIController>();
			if (null == switchItem)
			{
				switchItem = ((null != component && component.GroupId == souShenCardGroupInfo.GroupId) ? component : null);
			}
			if (null == switchToItem)
			{
				switchToItem = ((null != component && component.GroupId == souShenCardGroupInfo2.GroupId) ? component : null);
			}
		}
		if (null != switchItem && null != switchToItem)
		{
			Vector3 pos1 = switchItem.transform.localPosition;
			Vector3 pos2 = switchToItem.transform.localPosition;
			m_groupScroll.enabled = false;
			m_groupScroll.content.GetComponent<ContentSizeFitter>().enabled = false;
			m_groupScroll.content.GetComponent<VerticalLayoutGroup>().enabled = false;
			m_tween1 = DOTween.To(() => pos1, (Vector3 localPosition) =>
			{
				switchItem.transform.localPosition = localPosition;
			}, pos2, 0.2f);
			m_tween2 = DOTween.To(() => pos2, (Vector3 localPosition) =>
			{
				switchToItem.transform.localPosition = localPosition;
			}, pos1, 0.2f).OnComplete(() =>
			{
				MoveItemTweenEnd();
			});
		}
		m_groupLst.set_Item(num, souShenCardGroupInfo2);
		m_groupLst.set_Item(index, souShenCardGroupInfo);
		m_groupIds.Clear();
		for (int num2 = 0; num2 < m_groupLst.Count; num2++)
		{
			m_groupIds.Add(m_groupLst.get_Item(num2).GroupId);
		}
		if (EventOnSwitchItem != null)
		{
			EventOnSwitchItem(m_groupIds);
		}
	}

	private void MoveItemTweenEnd()
	{
		if (m_tween1 != null)
		{
			m_tween1.Kill();
		}
		if (m_tween2 != null)
		{
			m_tween2.Kill();
		}
		m_tween1 = (m_tween2 = null);
		m_groupScroll.content.GetComponent<ContentSizeFitter>().enabled = true;
		m_groupScroll.content.GetComponent<VerticalLayoutGroup>().enabled = true;
		m_groupScroll.enabled = true;
		UpdatePanelView(false, false);
	}

	private bool IsMovingItem()
	{
		if (m_tween1 == null || !m_tween1.IsActive())
		{
			if (m_tween2 != null)
			{
				return m_tween2.IsActive();
			}
			return false;
		}
		return true;
	}
}
