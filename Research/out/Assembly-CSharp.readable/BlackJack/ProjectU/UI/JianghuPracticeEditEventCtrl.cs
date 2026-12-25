using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.CommonDefine.CommonDefine;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class JianghuPracticeEditEventCtrl : UIControllerBase
{
	public List<int> m_prevActorList = new List<int>();

	public bool isChanged;

	private JianghuPracticeEditEventHeroGroupCtrl m_heroGroupCtrl;

	private CliqueChallengeEventInfo m_eventInfo;

	private ConfigDataCliqueChallengeEventInfo m_eventCfg;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_state;

	[AutoBind("./SwitchState", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_switchState;

	[AutoBind("./Scroll View/Viewport/Content/DescText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_descText;

	[AutoBind("./NameText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_nameText;

	[AutoBind("./FailureTag", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_failureTag;

	[AutoBind("./CompletedTag", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_completedTag;

	[AutoBind("./CompletedTag", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_completedTagState;

	[AutoBind("./HeroGroup", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_heroGroup;

	[AutoBind("./CoverImage0", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_blackCover;

	[AutoBind("./DiscardButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_discardButton;

	[AutoBind("./SaveButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_saveButton;

	[AutoBind("./ChangeButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_changeButton;

	public event Action<JianghuPracticeEditEventCtrl> EventOnChangeHeroConfigClick;

	public event Action<JianghuPracticeEditEventCtrl> EventOnCancelEdit;

	public event Action<int, List<int>, JianghuPracticeEditEventCtrl> EventOnSaveEdit;

	public event Func<EventEditState> EventOnGetCurEditState;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_heroGroupCtrl = GameObjectUtility.AddControllerToGameObject<JianghuPracticeEditEventHeroGroupCtrl>(m_heroGroup);
		m_heroGroupCtrl.EventOnGetCurEditState += OnGetCurEditState;
		m_discardButton.onClick.AddListener(() =>
		{
			if (EventOnCancelEdit != null)
			{
				EventOnCancelEdit(this);
			}
		});
		m_saveButton.onClick.AddListener(() =>
		{
			if (EventOnSaveEdit != null)
			{
				EventOnSaveEdit(m_eventCfg.ID, m_heroGroupCtrl.GetCurActorIdGroup(), this);
			}
		});
		m_changeButton.onClick.AddListener(() =>
		{
			if (EventOnGetCurEditState != null && EventOnGetCurEditState() == EventEditState.ChangeButtonClicked)
			{
				Debug.Log("One event still during editing");
			}
			else
			{
				if (EventOnChangeHeroConfigClick != null)
				{
					EventOnChangeHeroConfigClick(this);
				}
				isChanged = true;
				m_prevActorList = m_heroGroupCtrl.GetCurActorIdGroup();
			}
		});
	}

	public void InitView(CliqueChallengeEventInfo p1)
	{
		m_eventInfo = p1;
		m_eventCfg = ConfigDataLoader.Instance.GetConfigDataCliqueChallengeEventInfo(p1.LevelId);
		ConfigDataBattleAssistInfo configDataBattleAssistInfo = ConfigDataLoader.Instance.GetConfigDataBattleAssistInfo(m_eventCfg.BattleAssistId);
		m_descText.text = ConfigDataUtils._0024Shb(configDataBattleAssistInfo.AssistDescStrKey);
		m_nameText.text = ConfigDataUtils._0024Shb(m_eventCfg.NameStrKey);
		SwitchEventState(m_eventCfg.CliqueEventType);
		SwitchButtonState(EventEditState.Enter);
		m_heroGroupCtrl.InitSlots(p1.CharIds, m_eventCfg.FormationCount);
		m_failureTag.SetActiveSafely(m_eventCfg.CliqueEventType == CliqueChallengeEventType.CliqueChallengeEventType_Debuff && p1.IsComplete);
		m_completedTag.SetActiveSafely(p1.IsComplete);
		SetBlackCover(p1: false);
	}

	public void RefreshDynamicPart(EventEditState p1, List<int> p2, CliqueChallengeEventInfo p3)
	{
		SwitchButtonState(p1);
		m_heroGroupCtrl.InitSlots(p2, m_eventCfg.FormationCount);
		m_failureTag.SetActiveSafely(m_eventCfg.CliqueEventType == CliqueChallengeEventType.CliqueChallengeEventType_Debuff && p3.IsComplete);
		m_completedTag.SetActiveSafely(p3.IsComplete);
	}

	public void RevertEventGroupStatus(EventEditState p1)
	{
		RefreshDynamicPart(p1, m_prevActorList, m_eventInfo);
	}

	public void RevertEventGroupStatusToOriginalEvent(EventEditState p1)
	{
		CliqueChallengeEventInfo eventInfo = Singleton<JianghuPracticeDataModel>.Instance.GetEventInfo(m_eventCfg.ID);
		RefreshDynamicPart(p1, eventInfo.CharIds, eventInfo);
	}

	public void UpdateLoadStatus(EventEditState p1)
	{
		m_heroGroupCtrl.UpdateLoadStatus(p1 == EventEditState.ChangeButtonClicked);
	}

	public void SwitchButtonState(EventEditState p1)
	{
		Debug.Log(m_eventInfo.LevelId);
		switch (p1)
		{
		case EventEditState.Enter:
			m_state.SetToUIStateExtra("OffClick1");
			break;
		case EventEditState.Editing:
			m_state.SetToUIStateExtra("OffClick");
			break;
		case EventEditState.ChangeButtonClicked:
			m_state.SetToUIStateExtra("OnClick");
			break;
		}
	}

	public void SwitchEventState(CliqueChallengeEventType p1)
	{
		switch (p1)
		{
		case CliqueChallengeEventType.CliqueChallengeEventType_Buff:
			m_switchState.SetToUIStateExtra("Buff1");
			break;
		case CliqueChallengeEventType.CliqueChallengeEventType_Debuff:
			m_switchState.SetToUIStateExtra("Debuff");
			break;
		case CliqueChallengeEventType.CliqueChallengeEventType_Special:
			m_switchState.SetToUIStateExtra("Buff");
			break;
		}
	}

	public void SetBlackCover(bool p1)
	{
		m_blackCover.SetActiveSafely(p1);
		if (m_completedTag.IsActive())
		{
			m_completedTagState.SetToUIStateExtra(p1 ? "Gray" : "Normal");
		}
	}

	public ConfigDataCliqueChallengeEventInfo GetCurCfg()
	{
		return m_eventCfg;
	}

	public JianghuPracticeEditEventHeroGroupCtrl GetHeroGroupCtrl()
	{
		return m_heroGroupCtrl;
	}

	private EventEditState OnGetCurEditState()
	{
		if (EventOnGetCurEditState != null)
		{
			return EventOnGetCurEditState();
		}
		return EventEditState.Enter;
	}
}
