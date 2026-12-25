using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using MarchingBytes;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BattleHistoryUIController : UIControllerBase
{
	private List<BattleHistoryUITask.RecordUIData> m_recordDatas;

	[AutoBind(".", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_rootStateCtrl;

	[AutoBind(".", AutoBindAttribute.InitState.NotInit, false)]
	public CanvasGroup m_rootCanvasGroup;

	[AutoBind("./Root/Detail/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_closeBtn;

	[AutoBind("./Root/Detail/NoRecordGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_emptyGroup;

	[AutoBind("./Root/Detail/ScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public LoopVerticalScrollRect m_scrollRect;

	[AutoBind("./Root/Detail/ScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public EasyObjectPool m_objPool;

	[AutoBind("./Root/Detail/ScrollView/Viewport/Content/Item1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_recordPrefab;

	public event Action<PassLevelRecordSummaryInfo> EventOnReplayRecord;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_objPool.EventOnPoolObjectCreated += OnRecordItemCreate;
		m_objPool.CreatePools();
		m_recordPrefab.SetActiveSafely(p2: false);
	}

	public override void Clear()
	{
		base.Clear();
		EventOnReplayRecord = null;
		m_recordDatas = null;
	}

	public UIProcess GetUIProcess(bool p1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_rootStateCtrl, p1 ? "Show" : "Close", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, uIPlayingEffectInfo);
	}

	public void RefreshView(List<BattleHistoryUITask.RecordUIData> p1, bool p2)
	{
		m_recordDatas = p1;
		RefreshListView(p2);
	}

	private void RefreshListView(bool p1)
	{
		m_scrollRect.totalCount = ((m_recordDatas != null) ? m_recordDatas.Count : 0);
		m_scrollRect.RefillCells((!p1) ? m_scrollRect.StartItemIndex : 0, p1);
		m_emptyGroup.SetActiveSafely(m_recordDatas == null || m_recordDatas.Count < 1);
	}

	private void OnRecordItemCreate(string p1, GameObject p2)
	{
		BattleHistoryListItemUIController battleHistoryListItemUIController = GameObjectUtility.AddControllerToGameObject<BattleHistoryListItemUIController>(p2);
		battleHistoryListItemUIController.EventOnItemUpdate += OnRecordItemUpdate;
		battleHistoryListItemUIController.EventOnItemClick += OnRecordItemClick;
		battleHistoryListItemUIController.EventOnReplayBtnClick += OnRecordReplayClick;
	}

	private void OnRecordItemUpdate(BattleHistoryListItemUIController p1)
	{
		if ((bool)p1)
		{
			p1.RefreshView(m_recordDatas.GetValueSafely(p1.ItemIndex));
		}
	}

	private void OnRecordItemClick(BattleHistoryListItemUIController p1)
	{
		_ = p1 == null;
	}

	private void OnRecordReplayClick(BattleHistoryListItemUIController p1)
	{
		if (!(p1 == null) && p1.Data != null)
		{
			PassLevelRecordSummaryInfo info = p1.Data.info;
			if (EventOnReplayRecord != null)
			{
				EventOnReplayRecord(info);
			}
		}
	}
}
