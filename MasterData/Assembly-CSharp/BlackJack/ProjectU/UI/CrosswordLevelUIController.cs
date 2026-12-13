using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class CrosswordLevelUIController : UIControllerBase
{
	private List<CrosswordLevelItemUIController> m_levelItemList = new List<CrosswordLevelItemUIController>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateCtrl;

	[AutoBind("./BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backButton;

	[AutoBind("./ExplainButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_descButton;

	[AutoBind("./BookGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_levelItemRoot;

	public event Action<int> EventOnLevelItemClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_levelItemList.Clear();
		foreach (GameObject child in m_levelItemRoot.GetChildren())
		{
			CrosswordLevelItemUIController crosswordLevelItemUIController = GameObjectUtility.AddControllerToGameObject<CrosswordLevelItemUIController>(child);
			crosswordLevelItemUIController.EventOnButtonClick += OnLevelItemClick;
			m_levelItemList.Add(crosswordLevelItemUIController);
		}
	}

	public UIProcess GetShowOrCloseUIProcess(bool _1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateCtrl, _1 ? "Show" : "Close", false, true));
	}

	public void UpdatePanel(List<int> _1)
	{
		for (int i = 0; i < m_levelItemList.Count; i++)
		{
			if (i < _1.Count)
			{
				m_levelItemList.get_Item(i).SetActiveSafely(_1: true);
				m_levelItemList.get_Item(i).UpdateItem(_1.get_Item(i));
			}
			else
			{
				m_levelItemList.get_Item(i).SetActiveSafely(_1: false);
			}
		}
	}

	private void OnLevelItemClick(int _1)
	{
		if (EventOnLevelItemClick != null)
		{
			EventOnLevelItemClick(_1);
		}
	}
}
