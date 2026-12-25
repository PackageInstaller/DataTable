using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class CaveRaidEventSelectUIController : UIControllerBase
{
	public enum EState
	{
		Show,
		Close
	}

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_mainStateCtrl;

	[AutoBind("./Root/Button1", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_button1Obj;

	[AutoBind("./Root/Button2", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_button2Obj;

	[AutoBind("./Root/Button3", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_button3Obj;

	[AutoBind("./Box", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_boxStateCtrl;

	[AutoBind("./Root", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_rootStateCtrl;

	public Action<int> actionOnEventSelectBtnClicked;

	private List<CaveRaidEventSelectButtonUIController> m_btnList = new List<CaveRaidEventSelectButtonUIController>();

	private bool m_canClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		InitBtn(m_button1Obj);
		InitBtn(m_button2Obj);
		InitBtn(m_button3Obj);
	}

	public void UpdateView(CaveRaidEventNodeInfo p1)
	{
		m_canClick = true;
		for (int i = 0; i < m_btnList.Count; i++)
		{
			if (i < p1.info.EventInfos.Count)
			{
				m_btnList.get_Item(i).SetActiveSafely(p2: true);
				m_btnList.get_Item(i).UpdateView(i, p1.info.EventInfos.get_Item(i));
			}
			else
			{
				m_btnList.get_Item(i).SetActiveSafely(p2: false);
			}
		}
		this.SetActiveSafely(p2: true);
		PlayShow();
	}

	public void PlayShow()
	{
		m_mainStateCtrl.SetToUIStateExtra("Show");
		m_boxStateCtrl.SetToUIStateExtra("Show");
		m_rootStateCtrl.SetToUIStateExtra("Show");
	}

	public void PlayClose(Action p1)
	{
		m_canClick = false;
		m_boxStateCtrl.SetToUIStateExtra("Close");
		m_rootStateCtrl.SetToUIStateExtra("Close", p2: false, p3: true, (bool flag) =>
		{
			if (p1 != null)
			{
				p1();
			}
		});
	}

	private void InitBtn(GameObject p1)
	{
		CaveRaidEventSelectButtonUIController caveRaidEventSelectButtonUIController = GameObjectUtility.AddControllerToGameObject<CaveRaidEventSelectButtonUIController>(p1);
		caveRaidEventSelectButtonUIController.actionOnClicked = OnEventSelectBtnClicked;
		m_btnList.Add(caveRaidEventSelectButtonUIController);
	}

	private void OnEventSelectBtnClicked(int p1)
	{
		if (m_canClick && actionOnEventSelectBtnClicked != null)
		{
			actionOnEventSelectBtnClicked(p1);
		}
	}
}
