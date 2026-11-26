using System;
using System.Collections.Generic;
using System.Text;
using Azur.Gameplay;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Azur.Gameplay.World.Proxy;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI.Util;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Lens.Gameplay.UI;

public class ChallengeTargetModule : UIModule
{
	private const string DefaultRetryTitleKey = "ui_worldgame_riderunner_retry_title";

	private const string DefaultRetryContentKey = "ui_worldgame_riderunner_retry_desc";

	private Animation m_Animation;

	private LList m_CounterList;

	private Transform m_CounterTitleLine;

	private LList m_TempList;

	private Transform m_TempTrans;

	private Transform m_CounterTrans;

	private Transform m_ResetBtnTrans;

	private Transform m_restartBgKeyTrans;

	private LTextMeshProUGUI m_restartShortcutKey;

	private LButton m_ResetBtn;

	private Action m_ResetHandle;

	private Action m_RestartHandle;

	private string m_RetryTitleKey;

	private string m_RetryContentKey;

	private int m_RestartGuideId;

	private Transform m_RestartGuideTrans;

	private LButton m_RestartGuideBtn;

	private bool m_HasRegisteredResetKey;

	private List<ChallengeItem> m_ShowChallengeItemList = new List<ChallengeItem>();

	private readonly Dictionary<int, EChallengeStatus> m_ChallengeItemStatusDict = new Dictionary<int, EChallengeStatus>();

	private readonly HashSet<int> m_TerminalTransitionItemIds = new HashSet<int>();

	private readonly HashSet<int> m_CurrentChallengeItemIds = new HashSet<int>();

	private readonly List<int> m_StaleChallengeItemIds = new List<int>();

	private RectTransform m_TargetBg;

	private bool m_MainTargetAnimationEnabled;

	private int m_LastSwitchAudioFrame = -1;

	public new EUIStatus status { get; set; }

	public override void Destroy()
	{
		status = EUIStatus.None;
		m_Animation = null;
		m_CounterList.onAddHandler = null;
		m_CounterList = null;
		m_CounterTitleLine = null;
		m_TempList.onAddHandler = null;
		m_TempList = null;
		m_ResetHandle = null;
		m_RestartHandle = null;
		m_RetryTitleKey = null;
		m_RetryContentKey = null;
		m_ResetBtn = null;
		m_ResetBtnTrans = null;
		m_restartBgKeyTrans = null;
		m_restartShortcutKey = null;
		m_RestartGuideTrans = null;
		m_RestartGuideBtn = null;
		m_TargetBg = null;
		m_RestartGuideId = 0;
		m_ShowChallengeItemList.Clear();
		m_ChallengeItemStatusDict.Clear();
		m_TerminalTransitionItemIds.Clear();
		m_CurrentChallengeItemIds.Clear();
		m_StaleChallengeItemIds.Clear();
		UnregisterResetKey();
		base.Destroy();
	}

	public override void OnClose()
	{
		DetachContext();
		InputManager.RemoveKeyListener(EInputKeyType.EMainRestartGuide, OnClickRestartGuideShortCut);
		base.OnClose();
	}

	public override void Created()
	{
		m_Animation = bind.GetComponent<Animation>("animation");
		m_CounterList = bind.GetComponent<LList>("counterList");
		m_CounterTitleLine = bind.GetComponent<Transform>("counterTitleLine");
		m_TempList = bind.GetComponent<LList>("timeLimitList");
		m_TempTrans = bind.GetComponent<Transform>("timeLimit");
		m_ResetBtnTrans = bind.GetComponent<Transform>("m_ResetBtnTrans");
		m_restartBgKeyTrans = bind.GetComponent<Transform>("restartBgKeyTrans");
		m_ResetBtn = bind.GetComponent<LButton>("resetBtn");
		m_ResetBtn.onClick.RemoveListener(OnClickReset);
		m_ResetBtn.onClick.AddListener(OnClickReset);
		m_RestartGuideTrans = bind.GetComponent<Transform>("m_restartGuideTrans");
		m_RestartGuideBtn = bind.GetComponent<LButton>("restartGuideBtn");
		m_TargetBg = bind.GetComponent<RectTransform>("TargetBg");
		RefreshTargetBgVisible();
		m_restartShortcutKey = bind.GetComponent<LTextMeshProUGUI>("restartShortCutKey");
		m_RestartGuideBtn.onClick.RemoveListener(OnClickRestartGuide);
		m_RestartGuideBtn.onClick.AddListener(OnClickRestartGuide);
		m_CounterList.onAddHandler = OnCounterCreateFresh;
		m_TempList.onAddHandler = OnTimeLimitCellCreateFresh;
		InputManager.AddKeyListener(EInputKeyType.EMainRestartGuide, OnClickRestartGuideShortCut);
	}

	public override void OnPreOpen()
	{
	}

	public override void OnShow()
	{
		gameObject.SetActive(value: true);
		RefreshTargetBgVisible();
		m_Animation.CrossFade(ChallengeConst.ChallengeTargetModuleAnimIn);
		if (m_ResetHandle != null)
		{
			if (!m_ResetBtnTrans.gameObject.activeSelf)
			{
				m_ResetBtnTrans.gameObject.SetActive(value: true);
			}
		}
		else if (m_ResetBtnTrans.gameObject.activeSelf)
		{
			m_ResetBtnTrans.gameObject.SetActive(value: false);
		}
		RefreshResetKeyVisible();
		RefreshRestartGuideShow();
		InputAction action = InputManager.GetAction("MainInput/MainRestartGuide");
		if (action != null)
		{
			m_restartShortcutKey.text = InputManager.GetActionName(action);
		}
	}

	public override void OnHide()
	{
		m_Animation.CrossFade(ChallengeConst.ChallengeTargetModuleAnimOut);
		if (m_ResetBtnTrans.gameObject.activeSelf)
		{
			m_ResetBtnTrans.gameObject.SetActive(value: false);
		}
		m_RestartGuideTrans.gameObject.SetActive(value: false);
	}

	public void DetachContext()
	{
		m_ResetHandle = null;
		m_RestartHandle = null;
		m_RetryTitleKey = null;
		m_RetryContentKey = null;
		m_ShowChallengeItemList.Clear();
		m_ChallengeItemStatusDict.Clear();
		m_TerminalTransitionItemIds.Clear();
		m_CurrentChallengeItemIds.Clear();
		m_StaleChallengeItemIds.Clear();
		UnregisterResetKey();
		m_CounterList.totalCount = 0;
		m_CounterList.ReloadData();
		m_TempList.totalCount = 0;
		m_TempList.ReloadData();
		if (m_ResetBtnTrans != null)
		{
			m_ResetBtnTrans.gameObject.SetActive(value: false);
		}
	}

	public void OnMainPageClose()
	{
	}

	public void RefreshRestartGuideId(int restartGuideId)
	{
		m_RestartGuideId = restartGuideId;
		RefreshRestartGuideShow();
	}

	private void RefreshTargetBgVisible()
	{
		if (!(m_TargetBg == null))
		{
			EWorldType valueOrDefault = (AzurWorld.proxyCenter?.curProxy?.proxyType).GetValueOrDefault();
			m_TargetBg.gameObject.SetActive(valueOrDefault == EWorldType.Dungeon || valueOrDefault == EWorldType.Abyss || valueOrDefault == EWorldType.MultiDungeon);
		}
	}

	public void SetMainTargetAnimationEnabled(bool enabled)
	{
		m_MainTargetAnimationEnabled = enabled;
	}

	private void RefreshRestartGuideShow()
	{
		m_RestartGuideTrans.gameObject.SetActive(m_RestartGuideId > 0);
	}

	public void OnTargetRefresh(IReadOnlyList<ChallengeItem> newItems, Action resetHandle, Action restartHandle = null, string retryTitleKey = null, string retryContentKey = null)
	{
		if (newItems == null || newItems.Count == 0)
		{
			m_ShowChallengeItemList.Clear();
			m_CounterList.totalCount = 0;
			m_CounterList.ReloadData();
			m_TempList.totalCount = 0;
			m_TempList.ReloadData();
			m_ResetHandle = null;
			m_RestartHandle = null;
			m_RetryTitleKey = null;
			m_RetryContentKey = null;
			m_ChallengeItemStatusDict.Clear();
			m_TerminalTransitionItemIds.Clear();
			m_CurrentChallengeItemIds.Clear();
			m_StaleChallengeItemIds.Clear();
			UnregisterResetKey();
			if (gameObject.activeSelf)
			{
				gameObject.SetActive(value: false);
			}
			return;
		}
		if (!gameObject.activeSelf)
		{
			gameObject.SetActive(value: true);
		}
		m_ShowChallengeItemList.Clear();
		m_ShowChallengeItemList.AddRange(newItems);
		RefreshChallengeItemStatus(newItems);
		List<ChallengeItem> list = AzurCollectionPool<List<ChallengeItem>, ChallengeItem>.Get();
		List<ChallengeItem> list2 = AzurCollectionPool<List<ChallengeItem>, ChallengeItem>.Get();
		for (int i = 0; i < newItems.Count; i++)
		{
			if (newItems.get_Item(i).itemGroup == EItemGroup.Main)
			{
				list.Add(newItems.get_Item(i));
			}
			if (newItems.get_Item(i).itemGroup == EItemGroup.Subordinate)
			{
				list2.Add(newItems.get_Item(i));
			}
		}
		OnMainTargetRefresh(list, list2.Count > 0);
		OnSubItemRefresh(list2);
		list.Clear();
		AzurCollectionPool<List<ChallengeItem>, ChallengeItem>.Release(list);
		list2.Clear();
		AzurCollectionPool<List<ChallengeItem>, ChallengeItem>.Release(list2);
		m_ResetHandle = resetHandle;
		m_RestartHandle = restartHandle;
		m_RetryTitleKey = retryTitleKey;
		m_RetryContentKey = retryContentKey;
		if (m_ResetBtnTrans != null)
		{
			m_ResetBtnTrans.gameObject.SetActive(m_ResetHandle != null);
		}
		if (m_ResetHandle != null && AzurWorld.ChallengeMgr != null && AzurWorld.ChallengeMgr.ShowResetKeyP)
		{
			RegisterResetKey();
		}
		else
		{
			UnregisterResetKey();
		}
	}

	public void OnMainTargetRefresh(List<ChallengeItem> newItems, bool hasSubItem)
	{
		m_CounterList.totalCount = newItems.Count;
		m_CounterList.ReloadData(isReload: false, hideOldItemsBeforeReload: false);
		if (m_CounterTitleLine.gameObject.activeSelf)
		{
			if (newItems.Count == 0 || !hasSubItem)
			{
				m_CounterTitleLine.gameObject.SetActive(value: false);
			}
		}
		else if ((newItems.Count > 0) & hasSubItem)
		{
			m_CounterTitleLine.gameObject.SetActive(value: true);
		}
	}

	public void OnSubItemRefresh(List<ChallengeItem> newItems)
	{
		int totalCount = m_TempList.totalCount;
		m_TempList.totalCount = newItems.Count;
		if (totalCount == 0 && newItems.Count > 0)
		{
			m_TempTrans.gameObject.SetActive(value: true);
		}
		else if (totalCount > 0 && newItems.Count == 0)
		{
			m_TempTrans.gameObject.SetActive(value: false);
		}
		m_TempList.ReloadData(isReload: false, hideOldItemsBeforeReload: false);
	}

	private void OnCounterCreateFresh(GameObject go, int index, bool isAnim)
	{
		List<ChallengeItem> showChallengeItemList = m_ShowChallengeItemList;
		List<ChallengeItem> list = AzurCollectionPool<List<ChallengeItem>, ChallengeItem>.Get();
		for (int i = 0; i < showChallengeItemList.Count; i++)
		{
			if (showChallengeItemList.get_Item(i).itemGroup == EItemGroup.Main)
			{
				list.Add(showChallengeItemList.get_Item(i));
			}
		}
		if (list.get_Item(index) != null)
		{
			ShowChallengeItemInSingleTextCell(go, list.get_Item(index));
		}
		list.Clear();
		AzurCollectionPool<List<ChallengeItem>, ChallengeItem>.Release(list);
	}

	private void ShowChallengeItemInSingleTextCell(GameObject go, ChallengeItem item)
	{
		ChallengeTargetCell component = go.GetComponent<ChallengeTargetCell>();
		if (component.ShouldDeferBinding(item.Id))
		{
			if (item.itemGroup == EItemGroup.Main)
			{
				component.RequestBindingAfterTerminalAnimation(ReloadCounterList);
			}
			else
			{
				component.RequestBindingAfterTerminalAnimation(ReloadTempList);
			}
			return;
		}
		StringBuilder singleTextBuilder = item.singleTextBuilder;
		bool flag;
		if (singleTextBuilder != null)
		{
			flag = component.BindContent(item.Id, singleTextBuilder);
			component.Text.SetText(singleTextBuilder);
		}
		else
		{
			flag = component.BindContent(item.Id, item.singleTextContent);
			component.Text.text = item.singleTextContent;
		}
		component.Text.color = component.textColors[1];
		if (item.IsComplete())
		{
			if ((item.itemGroup != EItemGroup.Main || m_MainTargetAnimationEnabled) && ConsumeTerminalTransition(item.Id))
			{
				component.PlayTerminalAnimation(item.Id, (item.itemGroup == EItemGroup.Main) ? ChallengeConst.MainItemCompleteAnim : ChallengeConst.ItemCompleteAnim);
			}
			component.TabGroup.SelectItemById(3);
			if (item.itemGroup == EItemGroup.Subordinate)
			{
				component.Text.color = component.textColors[0];
			}
			return;
		}
		if (item.IsFail())
		{
			if (ConsumeTerminalTransition(item.Id))
			{
				component.PlayTerminalAnimation(item.Id, ChallengeConst.ItemFailAnim);
			}
			component.TabGroup.SelectItemById(2);
			if (item.itemGroup == EItemGroup.Subordinate)
			{
				component.Text.color = component.textColors[2];
			}
			return;
		}
		component.TabGroup.SelectItemById(1);
		if (flag && (item.itemGroup != EItemGroup.Main || m_MainTargetAnimationEnabled))
		{
			component.Animation.Play((item.itemGroup == EItemGroup.Main) ? ChallengeConst.MainItemRefreshAnim : ChallengeConst.ItemRefreshAnim);
			if (m_LastSwitchAudioFrame != Time.frameCount)
			{
				m_LastSwitchAudioFrame = Time.frameCount;
				GameAudioManager.PlaySound(ChallengeConst.ChallengeTargetSwitchAudio);
			}
		}
	}

	private void RefreshChallengeItemStatus(IReadOnlyList<ChallengeItem> items)
	{
		m_CurrentChallengeItemIds.Clear();
		for (int i = 0; i < items.Count; i++)
		{
			ChallengeItem challengeItem = items.get_Item(i);
			int id = challengeItem.Id;
			EChallengeStatus challengeStatus = GetChallengeStatus(challengeItem);
			m_CurrentChallengeItemIds.Add(id);
			if (m_ChallengeItemStatusDict.TryGetValue(id, out var value) && value != challengeStatus && (challengeStatus == EChallengeStatus.Success || challengeStatus == EChallengeStatus.Fail))
			{
				m_TerminalTransitionItemIds.Add(id);
			}
			m_ChallengeItemStatusDict.set_Item(id, challengeStatus);
		}
		m_StaleChallengeItemIds.Clear();
		foreach (KeyValuePair<int, EChallengeStatus> item in m_ChallengeItemStatusDict)
		{
			if (!m_CurrentChallengeItemIds.Contains(item.Key))
			{
				m_StaleChallengeItemIds.Add(item.Key);
			}
		}
		for (int j = 0; j < m_StaleChallengeItemIds.Count; j++)
		{
			int num = m_StaleChallengeItemIds.get_Item(j);
			m_ChallengeItemStatusDict.Remove(num);
			m_TerminalTransitionItemIds.Remove(num);
		}
	}

	private static EChallengeStatus GetChallengeStatus(ChallengeItem item)
	{
		if (item.IsComplete())
		{
			return EChallengeStatus.Success;
		}
		if (!item.IsFail())
		{
			return EChallengeStatus.Running;
		}
		return EChallengeStatus.Fail;
	}

	private bool ConsumeTerminalTransition(int itemId)
	{
		return m_TerminalTransitionItemIds.Remove(itemId);
	}

	private void ReloadCounterList()
	{
		if (m_CounterList != null)
		{
			m_CounterList.ReloadData(isReload: false, hideOldItemsBeforeReload: false);
		}
	}

	private void ReloadTempList()
	{
		if (m_TempList != null)
		{
			m_TempList.ReloadData(isReload: false, hideOldItemsBeforeReload: false);
		}
	}

	private void OnTimeLimitCellCreateFresh(GameObject go, int index, bool isAnim)
	{
		List<ChallengeItem> showChallengeItemList = m_ShowChallengeItemList;
		List<ChallengeItem> list = AzurCollectionPool<List<ChallengeItem>, ChallengeItem>.Get();
		for (int i = 0; i < showChallengeItemList.Count; i++)
		{
			if (showChallengeItemList.get_Item(i).itemGroup == EItemGroup.Subordinate)
			{
				list.Add(showChallengeItemList.get_Item(i));
			}
		}
		if (list.get_Item(index) != null)
		{
			ShowChallengeItemInSingleTextCell(go, list.get_Item(index));
		}
		list.Clear();
		AzurCollectionPool<List<ChallengeItem>, ChallengeItem>.Release(list);
	}

	private void OnClickReset()
	{
		if (m_ResetHandle != null || m_RestartHandle != null)
		{
			PageCommonTipParams pageCommonTipParams = ClassManager.Get<PageCommonTipParams>();
			string key = (string.IsNullOrEmpty(m_RetryTitleKey) ? "ui_worldgame_riderunner_retry_title" : m_RetryTitleKey);
			string key2 = (string.IsNullOrEmpty(m_RetryContentKey) ? "ui_worldgame_riderunner_retry_desc" : m_RetryContentKey);
			pageCommonTipParams.txtTitle = TDWordsTable.GetValue(key);
			pageCommonTipParams.txtContent = TDWordsTable.GetValue(key2);
			pageCommonTipParams.hideCancel = false;
			pageCommonTipParams.txtCancel = TDWordsTable.GetValue("ui_worldgame_riderunner_retry_cancel");
			if (m_ResetHandle != null && m_RestartHandle != null)
			{
				pageCommonTipParams.txtConfirm = TDWordsTable.GetValue("ui_challenge_retry_defeat_btn");
				pageCommonTipParams.confirmCallback = m_RestartHandle;
				pageCommonTipParams.txtCancel = TDWordsTable.GetValue("ui_worldgame_riderunner_retry_confirm");
				pageCommonTipParams.cancelCallback = m_ResetHandle;
				pageCommonTipParams.hideExtra = false;
				pageCommonTipParams.txtExtra = TDWordsTable.GetValue("ui_challenge_retry_btn");
				pageCommonTipParams.extraCallback = null;
			}
			else if (m_RestartHandle != null)
			{
				pageCommonTipParams.txtConfirm = TDWordsTable.GetValue("ui_challenge_retry_defeat_btn");
				pageCommonTipParams.confirmCallback = m_RestartHandle;
			}
			else
			{
				pageCommonTipParams.txtConfirm = TDWordsTable.GetValue("ui_worldgame_riderunner_retry_confirm");
				pageCommonTipParams.confirmCallback = m_ResetHandle;
			}
			GameUtil.ShowCommonTip(pageCommonTipParams);
		}
	}

	private void RegisterResetKey()
	{
		if (!m_HasRegisteredResetKey)
		{
			InputManager.AddLeftInsertKeyListener(EInputKeyType.EleftMsgKeyP, OnResetKeyPressed);
			ExternalManager.AddEvent(EExternalEventType.ControlSchemeChange, OnControlSchemeChange);
			m_HasRegisteredResetKey = true;
		}
		RefreshResetKeyVisible();
	}

	private void OnControlSchemeChange(BaseEventArgs args)
	{
		RefreshResetKeyVisible();
	}

	private void RefreshResetKeyVisible()
	{
		if (m_restartBgKeyTrans != null)
		{
			bool active = m_ResetHandle != null && AzurWorld.ChallengeMgr != null && AzurWorld.ChallengeMgr.ShowResetKeyP && !InputManager.IsEnableGamePad;
			m_restartBgKeyTrans.gameObject.SetActive(active);
		}
	}

	private void UnregisterResetKey()
	{
		if (m_HasRegisteredResetKey)
		{
			InputManager.RemoveLeftInsertKeyListener(EInputKeyType.EleftMsgKeyP, OnResetKeyPressed);
			ExternalManager.RemoveEvent(EExternalEventType.ControlSchemeChange, OnControlSchemeChange);
			m_HasRegisteredResetKey = false;
		}
		if (m_restartBgKeyTrans != null)
		{
			m_restartBgKeyTrans.gameObject.SetActive(value: false);
		}
	}

	private void OnResetKeyPressed(bool bPress)
	{
		if (bPress)
		{
			OnClickReset();
		}
	}

	private void OnClickRestartGuideShortCut(bool bPress)
	{
		OnClickRestartGuide();
	}

	private void OnClickRestartGuide()
	{
		if (m_RestartGuideId != 0 && !LuaShitManager.GuideManager.DoFunc<bool>("isGuideOnRunning"))
		{
			TriggerGuideEventArgs e = ClassManager.Get<TriggerGuideEventArgs>();
			e.guideId = m_RestartGuideId;
			ExternalManager.DispatchEvent(EExternalEventType.TriggerGuideById, e);
			ClassManager.Free(e);
		}
	}
}
