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

	public void UpdatePanel(int _1, List<int> _1, int _1, int _1)
	{
		m_entryId = _1;
		m_currentLeaderId = _1;
		m_selectedLeaderId = _1;
		UpdateLeaderList(_1);
		UpdateSelectedLeader();
		bool grayState = !GameStaticVar.gamePlayer._0024OpD(m_entryId, m_selectedLeaderId, out var _);
		m_changeButtonGray.SetGrayState(grayState);
	}

	public UIProcess CreateShowPanelState(bool _1)
	{
		if (m_mainStateCtrl == null)
		{
			return null;
		}
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_mainStateCtrl, _1 ? "Show" : "Close", false, true);
		UIPlayingEffectInfo uIPlayingEffectInfo2 = new UIPlayingEffectInfo(m_windowStateCtrl, _1 ? "Show" : "Close", false, true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, uIPlayingEffectInfo, uIPlayingEffectInfo2);
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		if (m_leaderItemTemplate != null)
		{
			m_leaderItemTemplate.SetActiveSafely(_1: false);
			m_leaderItemPool.Setup(m_leaderItemTemplate, (m_leaderContent != null) ? m_leaderContent : gameObject);
		}
		m_skillItemCtrls.Clear();
		GDTribulationLeaderSkillItemUIController item = GameObjectUtility.AddControllerToGameObject<GDTribulationLeaderSkillItemUIController>(m_skillItem1);
		GDTribulationLeaderSkillItemUIController item2 = GameObjectUtility.AddControllerToGameObject<GDTribulationLeaderSkillItemUIController>(m_skillItem2);
		m_skillItemCtrls.Add(item);
		m_skillItemCtrls.Add(item2);
	}

	private void UpdateLeaderList(List<int> _1)
	{
		if (_1 == null || m_leaderItemTemplate == null)
		{
			m_leaderItemPool.DeactiveFrom(0);
			return;
		}
		for (int i = 0; i < _1.Count; i++)
		{
			GDTribulationLeaderListItemUIController gDTribulationLeaderListItemUIController = m_leaderItemPool.Refresh(i, out var _, m_leaderContent);
			if (!(gDTribulationLeaderListItemUIController == null))
			{
				gDTribulationLeaderListItemUIController.EventOnClick = OnLeaderItemClick;
				gDTribulationLeaderListItemUIController.UpdateItem(m_entryId, _1.get_Item(i), _1.get_Item(i) == m_selectedLeaderId, _1.get_Item(i) == m_currentLeaderId);
			}
		}
		m_leaderItemPool.DeactiveFrom(_1.Count);
	}

	private void UpdateSelectedLeader()
	{
		ConfigDataGDTribulationLeaderInfo configDataGDTribulationLeaderInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationLeaderInfo(m_selectedLeaderId);
		int num = ((configDataGDTribulationLeaderInfo != null && configDataGDTribulationLeaderInfo.CharId > 0) ? configDataGDTribulationLeaderInfo.CharId : m_selectedLeaderId);
		ConfigDataLoader.Instance.GetConfigDataCharacterInfo(num);
		UpdateSkillList(configDataGDTribulationLeaderInfo);
	}

	private void UpdateSkillList(ConfigDataGDTribulationLeaderInfo _1)
	{
		for (int i = 0; i < _1.SkillIds.Count && i < m_skillItemCtrls.Count; i++)
		{
			m_skillItemCtrls.get_Item(i).UpdateItem(_1.SkillIds.get_Item(i));
		}
		for (int j = _1.SkillIds.Count; j < m_skillItemCtrls.Count; j++)
		{
			m_skillItemCtrls.get_Item(j).UpdateItem(0);
		}
	}

	private void OnLeaderItemClick(int _1)
	{
		EventOnLeaderClick?.Invoke(_1);
	}
}
