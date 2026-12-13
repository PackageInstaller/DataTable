using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class CampDiaryStoryItemUIController : UIControllerBase
{
	private bool m_isSelect;

	private ConfigDataCampDiaryScenarioGroup m_scenarioGroupConf;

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

	[AutoBind("./RedPointGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_redPointGroup;

	[AutoBind("./RedPointGroup/Chapter", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_chapter;

	[AutoBind("./RedPointGroup/Story", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_story;

	public bool IsSelect => m_isSelect;

	public bool IsOpen { get; set; }

	public ConfigDataCampDiaryScenarioGroup ScenarioGroupConf => m_scenarioGroupConf;

	public event Action<CampDiaryStoryItemUIController> EventOnClock;

	public void ShowScenarioGroupView(ConfigDataCampDiaryScenarioGroup _1)
	{
		m_scenarioGroupConf = _1;
		IsOpen = CampDiaryUtils.IsScenarioGroupOpen(_1.ID);
		UpdateGroupItem();
	}

	public void UpdateGroupItem()
	{
		IsOpen = CampDiaryUtils.IsScenarioGroupOpen(m_scenarioGroupConf.ID);
		m_nameText.text = ConfigDataUtils._0024kGb(m_scenarioGroupConf.NameStrKey);
		m_infoTitleText.text = "";
		bool flag = CampDiaryUtils.IsScenarioGroupComplete(m_scenarioGroupConf.ID);
		if (!IsOpen)
		{
			m_panelState.SetToUIStateExtra("Unknow");
		}
		else
		{
			m_panelState.SetToUIStateExtra((flag && m_scenarioGroupConf.CompleteEventGroup) ? "Finish" : "Normal");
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
		m_chapter.SetActiveSafely(_1: false);
		m_story.SetActiveSafely(_1: true);
		RedPointComponent component = m_story.GetComponent<RedPointComponent>();
		if ((bool)component)
		{
			component._0024dpb(0, m_scenarioGroupConf.ID.ToString());
			component._0024cpb();
		}
	}

	private void OnDetailClick()
	{
		if (!IsOpen)
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_CampDiaryTip2);
		}
		else if (EventOnClock != null)
		{
			EventOnClock(this);
		}
	}
}
