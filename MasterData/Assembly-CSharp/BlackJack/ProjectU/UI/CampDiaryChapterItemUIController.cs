using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class CampDiaryChapterItemUIController : UIControllerBase
{
	private bool m_isSelect;

	private ConfigDataWayPointChapterInfo m_chapterConf;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelState;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_panelBtn;

	[AutoBind("./DetailGroup/NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameText;

	[AutoBind("./DetailGroup/PreludeText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_infoTitleText;

	[AutoBind("./DetailGroup/Direction", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_directionCtrl;

	[AutoBind("./DetailGroup/LabelGroup/MainImage/MainNumText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_mainNumText;

	[AutoBind("./DetailGroup/LabelGroup/BranchImage/BranchNumText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_branchNumText;

	[AutoBind("./DetailGroup/LabelGroup/BranchImage", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_branchObj;

	[AutoBind("./RedPointGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_redPointGroup;

	[AutoBind("./RedPointGroup/Chapter", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_chapter;

	[AutoBind("./RedPointGroup/Story", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_story;

	public bool IsSelect => m_isSelect;

	public ConfigDataWayPointChapterInfo ChapterConf => m_chapterConf;

	public bool IsOpen { get; set; }

	public bool IsComplete { get; set; }

	private ProjectUPlayerContext m_playerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	public event Action<CampDiaryChapterItemUIController> EventOnClock;

	public void ShowView(ConfigDataWayPointChapterInfo _1)
	{
		m_chapterConf = _1;
		IsOpen = m_playerContext.GamePlayer._0024cLD(_1.ID);
		IsComplete = m_playerContext.GamePlayer._0024CLD(_1.ID);
		m_nameText.text = ConfigDataUtils._0024MGb(_1.DescStrKey);
		m_infoTitleText.text = ConfigDataUtils._0024MGb(_1.NameStrKey);
		if (!IsOpen)
		{
			m_panelState.SetToUIStateExtra("Unknow");
		}
		else if (IsComplete)
		{
			m_panelState.SetToUIStateExtra("Finish");
		}
		else
		{
			m_panelState.SetToUIStateExtra(IsOpen ? "MainBranch" : "Normal", true);
			m_branchObj.SetActiveSafely(_1: false);
			List<ConfigDataWayPointEventInfo> events = _1.Events;
			List<ConfigDataWayPointEventInfo> list = events.FindAll((ConfigDataWayPointEventInfo configDataWayPointEventInfo) => configDataWayPointEventInfo.EventType == WayPointEventType.WayPointEventType_Master);
			List<ConfigDataWayPointEventInfo> list2 = list.FindAll((ConfigDataWayPointEventInfo configDataWayPointEventInfo) => m_playerContext.GamePlayer._0024dWD(configDataWayPointEventInfo.ID));
			List<ConfigDataWayPointEventInfo> list3 = events.FindAll((ConfigDataWayPointEventInfo configDataWayPointEventInfo) => configDataWayPointEventInfo.EventType == WayPointEventType.WayPointEventType_Branch);
			List<ConfigDataWayPointEventInfo> list4 = list3.FindAll((ConfigDataWayPointEventInfo configDataWayPointEventInfo) => m_playerContext.GamePlayer._0024dWD(configDataWayPointEventInfo.ID));
			m_mainNumText.text = list2.Count + "/" + list.Count;
			m_branchNumText.text = list4.Count + "/" + list3.Count;
		}
		UpdateRedPoint();
	}

	public void SetSelect(bool _1)
	{
		if (IsOpen)
		{
			m_isSelect = _1;
			m_directionCtrl.SetToUIStateExtra(m_isSelect ? "Right" : "Left");
		}
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_panelBtn.onClick.AddListener(OnDetailClick);
	}

	private void UpdateRedPoint()
	{
		m_redPointGroup.SetActiveSafely(_1: true);
		m_chapter.SetActiveSafely(_1: true);
		m_story.SetActiveSafely(_1: false);
		RedPointComponent component = m_chapter.GetComponent<RedPointComponent>();
		if ((bool)component)
		{
			component._0024Gpb(0, m_chapterConf.ID.ToString());
			component._0024Fpb();
		}
	}

	private void OnDetailClick()
	{
		if (!IsOpen)
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_CampDiaryTip1);
		}
		else if (EventOnClock != null)
		{
			EventOnClock(this);
		}
	}
}
