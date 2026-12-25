using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class OPATJianghuChallengePanelUIController : UIControllerBase
{
	private OPATJianghuChallengePanelItemUIController m_story1Ctrl;

	private OPATJianghuChallengePanelItemUIController m_story2Ctrl;

	[AutoBind("./UpGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_story1Root;

	[AutoBind("./DownGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_story2Root;

	public event Action EventOnGotoButtonClick;

	public event Action EventOnRefreshRedPoint;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_story1Ctrl = GameObjectUtility.AddControllerToGameObject<OPATJianghuChallengePanelItemUIController>(m_story1Root);
		m_story2Ctrl = GameObjectUtility.AddControllerToGameObject<OPATJianghuChallengePanelItemUIController>(m_story2Root);
		m_story1Ctrl.EventOnGotoButtonClick += OnGotoButtonClick;
		m_story1Ctrl.EventOnRefreshRedPoint += OnRedPointRefresh;
		m_story2Ctrl.EventOnGotoButtonClick += OnGotoButtonClick;
		m_story2Ctrl.EventOnRefreshRedPoint += OnRedPointRefresh;
	}

	public void UpdatePanel(ILBOperationalActivityBase p1)
	{
		List<ConfigDataCliqueChallengeSMatchChallengeInfo> list = GameStaticVar.gamePlayer._0024SPD();
		if (list.Count > 0)
		{
			m_story1Ctrl.UpdateItem((int)list.get_Item(0).ChallengeCliqueType, list.get_Item(0), p1);
		}
		else
		{
			m_story1Ctrl.UpdateItem(0, null, null);
		}
		if (list.Count > 1)
		{
			m_story2Ctrl.UpdateItem((int)list.get_Item(1).ChallengeCliqueType, list.get_Item(1), p1);
		}
		else
		{
			m_story2Ctrl.UpdateItem(0, null, null);
		}
	}

	private void OnGotoButtonClick()
	{
		if (EventOnGotoButtonClick != null)
		{
			EventOnGotoButtonClick();
		}
	}

	private void OnRedPointRefresh()
	{
		if (EventOnRefreshRedPoint != null)
		{
			EventOnRefreshRedPoint();
		}
	}
}
