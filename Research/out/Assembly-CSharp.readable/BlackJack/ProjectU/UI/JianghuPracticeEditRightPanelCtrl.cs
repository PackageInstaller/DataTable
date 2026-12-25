using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.CommonDefine.CommonDefine;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class JianghuPracticeEditRightPanelCtrl : UIControllerBase
{
	private static readonly int s_numPerPageLimit = 5;

	private static readonly string s_pageTextFormat = "<size=58>{0}</size>/{1}";

	private int m_pageIndex;

	private int m_maxPageNum;

	private EventEditState m_editState;

	private int m_curSelectedEventId;

	private GameObjectPool<JianghuPracticeEditEventCtrl> m_eventPool = new GameObjectPool<JianghuPracticeEditEventCtrl>();

	private List<CliqueChallengeEventInfo> m_eventInfoCache;

	private CliqueChallengeCliqueType m_cliqueChallengeType;

	private JianghuPracticeDataModel m_model;

	private Dictionary<int, bool> m_dictEventIdToIsChanged;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_state;

	[AutoBind("./ListPanel/EditValueText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_editValueText;

	[AutoBind("./ListPanel/PageText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_pageText;

	[AutoBind("./ListPanel/PageLeftButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_pageLeftButton;

	[AutoBind("./ListPanel/PageRightButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_pageRightButton;

	[AutoBind("./ListPanel/SaveButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_saveAllButton;

	[AutoBind("./ListPanel/DiscardButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_discardAllButton;

	[AutoBind("./ListPanel/EditButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_editButton;

	[AutoBind("./ListPanel/EventGroup", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_eventRoot;

	[AutoBind("./ListPanel/EventGroup/EventItem", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_eventTemplate;

	public event Action<List<JianghuEventParamInfo>> EventOnSaveAllEditing;

	public event Action<int, List<int>, List<int>> EventOnSaveOneEventEdit;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_eventPool.Setup(m_eventTemplate, m_eventRoot);
		m_eventTemplate.SetActiveSafely(p2: false);
		m_pageLeftButton.onClick.AddListener(() =>
		{
			if (m_pageIndex > 0)
			{
				m_pageIndex--;
				RefreshView(m_eventInfoCache, m_cliqueChallengeType, m_model);
			}
		});
		m_pageRightButton.onClick.AddListener(() =>
		{
			if (m_pageIndex <= m_maxPageNum)
			{
				m_pageIndex++;
				RefreshView(m_eventInfoCache, m_cliqueChallengeType, m_model);
			}
		});
		m_editButton.onClick.AddListener(() =>
		{
			if (m_model.GetCouldEditCount() <= 0)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_EventNotEnoughEditTimes);
				return;
			}
			m_state.SetToUIStateExtra("Edit");
			m_editState = EventEditState.Editing;
			foreach (JianghuPracticeEditEventCtrl item in m_eventPool.GetList())
			{
				item.SwitchButtonState(m_editState);
			}
		});
		m_saveAllButton.onClick.AddListener(() =>
		{
			if (m_editState != EventEditState.ChangeButtonClicked)
			{
				if (IsAllChangedEventHeroIdsSameAsBeforeEdit())
				{
					MessageBox.Show(StringTableId.StringTableId_JianghuEventSameHeroSelectionAfterEdit, () =>
					{
						if (EventOnSaveAllEditing != null)
						{
							EventOnSaveAllEditing(GetAllChangedEvent());
						}
					}, () =>
					{
					});
				}
				else
				{
					MessageBox.Show(StringTableId.StringTableId_EventSaveChangeConfirm, () =>
					{
						if (EventOnSaveAllEditing != null)
						{
							EventOnSaveAllEditing(GetAllChangedEvent());
						}
					}, () =>
					{
					});
				}
			}
		});
		m_discardAllButton.onClick.AddListener(() =>
		{
			if (m_editState != EventEditState.ChangeButtonClicked)
			{
				MessageBox.Show(StringTableId.StringTableId_EventWontSaveChangeConfirm, () =>
				{
					SetToNormalState();
					m_editState = EventEditState.Enter;
					foreach (JianghuPracticeEditEventCtrl item2 in m_eventPool.GetList())
					{
						item2.RevertEventGroupStatusToOriginalEvent(m_editState);
					}
				}, () =>
				{
				});
			}
		});
	}

	public void SetToNormalState(bool p1 = false)
	{
		m_state.SetToUIStateExtra("Normal", p1);
	}

	public void RefreshView(List<CliqueChallengeEventInfo> p1, CliqueChallengeCliqueType p2, JianghuPracticeDataModel p3)
	{
		m_eventInfoCache = p1;
		m_dictEventIdToIsChanged = new Dictionary<int, bool>();
		foreach (CliqueChallengeEventInfo item in m_eventInfoCache)
		{
			m_dictEventIdToIsChanged.set_Item(item.LevelId, false);
		}
		m_editState = EventEditState.Enter;
		m_cliqueChallengeType = p2;
		m_model = p3;
		SetToNormalState(p1: true);
		if (p1.Count <= s_numPerPageLimit)
		{
			m_pageText.SetActiveSafely(p2: false);
			m_pageLeftButton.SetActiveSafely(p2: false);
			m_pageRightButton.SetActiveSafely(p2: false);
		}
		m_eventPool.Destroy();
		for (int i = m_pageIndex * s_numPerPageLimit; i < (m_pageIndex + 1) * s_numPerPageLimit; i++)
		{
			if (i >= 0 && i < p1.Count)
			{
				JianghuPracticeEditEventCtrl jianghuPracticeEditEventCtrl = m_eventPool.Allocate(out var p4);
				if (p4)
				{
					jianghuPracticeEditEventCtrl.EventOnCancelEdit += OnCancelEditClicked;
					jianghuPracticeEditEventCtrl.EventOnChangeHeroConfigClick += OnChangeHeroConfig;
					jianghuPracticeEditEventCtrl.EventOnSaveEdit += OnSaveEditClicked;
					jianghuPracticeEditEventCtrl.EventOnGetCurEditState += GetCurEditState;
				}
				jianghuPracticeEditEventCtrl.InitView(p1.get_Item(i));
			}
		}
		string format = ConfigDataUtils._0024thb(StringTableId.StringTableId_EventEditableNumFormat);
		m_editValueText.text = string.Format(format, p3.GetCouldEditCount(), p3.GetMaxEditCount());
		m_maxPageNum = (int)Mathf.Ceil(m_eventInfoCache.Count / s_numPerPageLimit);
		m_pageText.text = string.Format(s_pageTextFormat, m_pageIndex, m_maxPageNum);
	}

	public void RefreshSingleEvent(int p1, List<int> p2, bool p3)
	{
		ConfigDataCliqueChallengeEventInfo configDataCliqueChallengeEventInfo = ConfigDataLoader.Instance.GetConfigDataCliqueChallengeEventInfo(p1);
		CliqueChallengeEventInfo cliqueChallengeEventInfo = new CliqueChallengeEventInfo();
		cliqueChallengeEventInfo.CliqueType = configDataCliqueChallengeEventInfo.CliqueType;
		cliqueChallengeEventInfo.LevelId = configDataCliqueChallengeEventInfo.ID;
		cliqueChallengeEventInfo.IsComplete = p3;
		cliqueChallengeEventInfo.CharIds = p2;
		foreach (JianghuPracticeEditEventCtrl item in m_eventPool.GetList())
		{
			if (item.GetCurCfg().ID == p1)
			{
				item.RefreshDynamicPart(EventEditState.Editing, cliqueChallengeEventInfo.CharIds, cliqueChallengeEventInfo);
			}
		}
	}

	private void OnSaveEditClicked(int p1, List<int> p2, JianghuPracticeEditEventCtrl p3)
	{
		if (m_dictEventIdToIsChanged.ContainsKey(p1))
		{
			m_dictEventIdToIsChanged.set_Item(p1, true);
		}
		m_editState = EventEditState.Editing;
		p3.UpdateLoadStatus(m_editState);
		foreach (JianghuPracticeEditEventCtrl item in m_eventPool.GetList())
		{
			item.SetBlackCover(p1: false);
		}
		CliqueChallengeEventInfo cliqueChallengeEventInfo = m_eventInfoCache.Find((CliqueChallengeEventInfo cliqueChallengeEventInfo2) => cliqueChallengeEventInfo2.LevelId == p1);
		cliqueChallengeEventInfo.CharIds = p2;
		cliqueChallengeEventInfo.IsComplete = m_model.CanEventComplete(p1, p2, out var _);
		if (EventOnSaveOneEventEdit != null)
		{
			EventOnSaveOneEventEdit(p1, p2, p3.m_prevActorList);
		}
		Singleton<EventManager>.Instance._0024bOb(EventID.JianghuPracticeRightPanelEventCancelClicked);
	}

	private void OnChangeHeroConfig(JianghuPracticeEditEventCtrl p1)
	{
		m_editState = EventEditState.ChangeButtonClicked;
		p1.SwitchButtonState(m_editState);
		p1.UpdateLoadStatus(m_editState);
		foreach (JianghuPracticeEditEventCtrl item in m_eventPool.GetList())
		{
			if (item.GetCurCfg().ID != p1.GetCurCfg().ID)
			{
				item.SetBlackCover(p1: true);
			}
		}
		Singleton<EventManager>.Instance._0024COb(EventID.JianghuPracticeRightPanelEventChangeClicked, p1.GetCurCfg(), p1.GetHeroGroupCtrl(), m_eventInfoCache);
	}

	private void OnCancelEditClicked(JianghuPracticeEditEventCtrl p1)
	{
		m_editState = EventEditState.Editing;
		p1.UpdateLoadStatus(m_editState);
		p1.RevertEventGroupStatus(m_editState);
		foreach (JianghuPracticeEditEventCtrl item in m_eventPool.GetList())
		{
			item.SetBlackCover(p1: false);
		}
		Singleton<EventManager>.Instance._0024bOb(EventID.JianghuPracticeRightPanelEventCancelClicked);
	}

	public int GetCurSelectedEventId()
	{
		return m_curSelectedEventId;
	}

	public List<JianghuEventParamInfo> GetAllChangedEvent()
	{
		List<JianghuEventParamInfo> list = new List<JianghuEventParamInfo>();
		foreach (KeyValuePair<int, bool> pair in m_dictEventIdToIsChanged)
		{
			if (pair.Value)
			{
				CliqueChallengeEventInfo cliqueChallengeEventInfo = m_eventInfoCache.Find((CliqueChallengeEventInfo p1) => p1.LevelId == pair.Key);
				JianghuEventParamInfo jianghuEventParamInfo = new JianghuEventParamInfo();
				jianghuEventParamInfo.eventId = pair.Key;
				jianghuEventParamInfo.charIds = cliqueChallengeEventInfo.CharIds;
				list.Add(jianghuEventParamInfo);
			}
		}
		return list;
	}

	public EventEditState GetCurEditState()
	{
		return m_editState;
	}

	public bool IsAllChangedEventHeroIdsSameAsBeforeEdit()
	{
		List<JianghuPracticeEditEventCtrl> list = m_eventPool.GetList();
		bool flag = false;
		foreach (JianghuPracticeEditEventCtrl item in list)
		{
			ConfigDataCliqueChallengeEventInfo curCfg = item.GetCurCfg();
			CliqueChallengeEventInfo eventInfo = m_model.GetEventInfo(curCfg.ID);
			if (eventInfo != null && item.isChanged)
			{
				flag = true;
				List<int> list2 = new List<int>(eventInfo.CharIds);
				list2.Sort();
				List<int> curActorIdGroup = item.GetHeroGroupCtrl().GetCurActorIdGroup();
				curActorIdGroup.Sort();
				if (!list2.SequenceEqual(curActorIdGroup))
				{
					return false;
				}
			}
		}
		if (!flag)
		{
			return false;
		}
		return true;
	}
}
