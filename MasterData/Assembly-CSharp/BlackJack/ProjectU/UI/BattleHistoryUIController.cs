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
		m_recordPrefab.SetActiveSafely(_1: false);
	}

	public override void Clear()
	{
		base.Clear();
		EventOnReplayRecord = null;
		m_recordDatas = null;
	}

	public UIProcess GetUIProcess(bool _1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_rootStateCtrl, _1 ? "Show" : "Close", false, true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, uIPlayingEffectInfo);
	}

	public void RefreshView(List<BattleHistoryUITask.RecordUIData> _1, bool _1)
	{
		m_recordDatas = _1;
		RefreshListView(_1);
	}

	private void RefreshListView(bool _1)
	{
		m_scrollRect.totalCount = ((m_recordDatas != null) ? m_recordDatas.Count : 0);
		m_scrollRect.RefillCells((!_1) ? m_scrollRect.StartItemIndex : 0, _1);
		m_emptyGroup.SetActiveSafely(m_recordDatas == null || m_recordDatas.Count < 1);
	}

	private void OnRecordItemCreate(string _1, GameObject _1)
	{
		BattleHistoryListItemUIController battleHistoryListItemUIController = GameObjectUtility.AddControllerToGameObject<BattleHistoryListItemUIController>(_1);
		battleHistoryListItemUIController.EventOnItemUpdate += OnRecordItemUpdate;
		battleHistoryListItemUIController.EventOnItemClick += OnRecordItemClick;
		battleHistoryListItemUIController.EventOnReplayBtnClick += OnRecordReplayClick;
	}

	private void OnRecordItemUpdate(BattleHistoryListItemUIController _1)
	{
		if ((bool)_1)
		{
			_1.RefreshView(m_recordDatas.GetValueSafely(_1.ItemIndex));
		}
	}

	private void OnRecordItemClick(BattleHistoryListItemUIController _1)
	{
		_ = _1 == null;
	}

	private void OnRecordReplayClick(BattleHistoryListItemUIController _1)
	{
		if (!(_1 == null) && _1.Data != null)
		{
			PassLevelRecordSummaryInfo info = _1.Data.info;
			if (EventOnReplayRecord != null)
			{
				EventOnReplayRecord(info);
			}
		}
	}
}
