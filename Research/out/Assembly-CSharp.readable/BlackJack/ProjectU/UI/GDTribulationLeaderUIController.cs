using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class GDTribulationLeaderUIController : UIControllerBase
{
	private readonly GameObjectPool<GDTribulationLeaderListItemUIController> m_leaderItemPool = new GameObjectPool<GDTribulationLeaderListItemUIController>();

	private readonly List<GDTribulationLeaderSkillItemUIController> m_skillItemCtrls = new List<GDTribulationLeaderSkillItemUIController>();

	private int m_entryId;

	private int m_currentLeaderId;

	private int m_selectedLeaderId;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateCtrl;

	[AutoBind("./BlackImage", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_closeButton;

	[AutoBind("./DescWindow", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_windowStateCtrl;

	[AutoBind("./DescWindow/Buttone", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_changeButton;

	[AutoBind("./DescWindow/Buttone", AutoBindAttribute.InitState.NotInit, false)]
	public UIGraphicGrayComponent m_changeButtonGray;

	[AutoBind("./Detail/ScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_leaderContent;

	[AutoBind("./Detail/ScrollView/Viewport/Content/Item", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_leaderItemTemplate;

	[AutoBind("./DescWindow/Item1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_skillItem1;

	[AutoBind("./DescWindow/Item2", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_skillItem2;

	public event Action<int> EventOnLeaderClick;

	public void UpdatePanel(int p1, List<int> p2, int p3, int p4)
	{
		m_entryId = p1;
		m_currentLeaderId = p3;
		m_selectedLeaderId = p4;
		UpdateLeaderList(p2);
		UpdateSelectedLeader();
		bool grayState = !GameStaticVar.gamePlayer._0024GVD(m_entryId, m_selectedLeaderId, out var _);
		m_changeButtonGray.SetGrayState(grayState);
	}

	public UIProcess CreateShowPanelState(bool p1)
	{
		if (m_mainStateCtrl == null)
		{
			return null;
		}
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_mainStateCtrl, p1 ? "Show" : "Close", p3: false, p4: true);
		UIPlayingEffectInfo uIPlayingEffectInfo2 = new UIPlayingEffectInfo(m_windowStateCtrl, p1 ? "Show" : "Close", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, uIPlayingEffectInfo, uIPlayingEffectInfo2);
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		if (m_leaderItemTemplate != null)
		{
			m_leaderItemTemplate.SetActiveSafely(p2: false);
			m_leaderItemPool.Setup(m_leaderItemTemplate, (m_leaderContent != null) ? m_leaderContent : gameObject);
		}
		m_skillItemCtrls.Clear();
		GDTribulationLeaderSkillItemUIController item = GameObjectUtility.AddControllerToGameObject<GDTribulationLeaderSkillItemUIController>(m_skillItem1);
		GDTribulationLeaderSkillItemUIController item2 = GameObjectUtility.AddControllerToGameObject<GDTribulationLeaderSkillItemUIController>(m_skillItem2);
		m_skillItemCtrls.Add(item);
		m_skillItemCtrls.Add(item2);
	}

	private void UpdateLeaderList(List<int> p1)
	{
		if (p1 == null || m_leaderItemTemplate == null)
		{
			m_leaderItemPool.DeactiveFrom(0);
			return;
		}
		for (int i = 0; i < p1.Count; i++)
		{
			GDTribulationLeaderListItemUIController gDTribulationLeaderListItemUIController = m_leaderItemPool.Refresh(i, out var _, m_leaderContent);
			if (!(gDTribulationLeaderListItemUIController == null))
			{
				gDTribulationLeaderListItemUIController.EventOnClick = OnLeaderItemClick;
				gDTribulationLeaderListItemUIController.UpdateItem(m_entryId, p1.get_Item(i), p1.get_Item(i) == m_selectedLeaderId, p1.get_Item(i) == m_currentLeaderId);
			}
		}
		m_leaderItemPool.DeactiveFrom(p1.Count);
	}

	private void UpdateSelectedLeader()
	{
		ConfigDataGDTribulationLeaderInfo configDataGDTribulationLeaderInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationLeaderInfo(m_selectedLeaderId);
		int p = ((configDataGDTribulationLeaderInfo != null && configDataGDTribulationLeaderInfo.CharId > 0) ? configDataGDTribulationLeaderInfo.CharId : m_selectedLeaderId);
		ConfigDataLoader.Instance.GetConfigDataCharacterInfo(p);
		UpdateSkillList(configDataGDTribulationLeaderInfo);
	}

	private void UpdateSkillList(ConfigDataGDTribulationLeaderInfo p1)
	{
		for (int i = 0; i < p1.SkillIds.Count && i < m_skillItemCtrls.Count; i++)
		{
			m_skillItemCtrls.get_Item(i).UpdateItem(p1.SkillIds.get_Item(i));
		}
		for (int j = p1.SkillIds.Count; j < m_skillItemCtrls.Count; j++)
		{
			m_skillItemCtrls.get_Item(j).UpdateItem(0);
		}
	}

	private void OnLeaderItemClick(int p1)
	{
		EventOnLeaderClick?.Invoke(p1);
	}
}
