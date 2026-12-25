using System;
using System.Collections.Generic;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class NewRiftEventTipUIController : NewEventTipUIController
{
	private Action m_onEnd;

	protected List<string> m_newRiftEvents = new List<string>();

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		transform.Find("ShowEndButton").GetComponent<Button>().onClick.AddListener(OnCloseBtnClick);
	}

	public void ShowRiftNewEvent(List<string> p1, Action p2 = null)
	{
		if (p1 != null && p1.Count >= 1)
		{
			m_newRiftEvents.AddRange(p1);
			ShowRiftNewEventImp(p2);
		}
	}

	protected void ShowRiftNewEventImp(Action p1 = null)
	{
		m_onEnd = p1;
		if (m_newRiftEvents.Count < 1)
		{
			m_panelStateCtrl.SetActiveSafely(p2: false);
			if (p1 != null)
			{
				p1();
			}
			return;
		}
		string text = m_newRiftEvents.get_Item(m_newRiftEvents.Count - 1);
		m_newRiftEvents.RemoveAt(m_newRiftEvents.Count - 1);
		m_titleText.text = text;
		m_panelStateCtrl.SetToUIStateExtra("Show", p2: false, p3: true, (bool flag) =>
		{
			ShowRiftNewEventImp(p1);
		});
	}

	private void OnCloseBtnClick()
	{
		if (m_panelStateCtrl.CheckCurrentUIStatePlaying())
		{
			m_panelStateCtrl.StopStateChanging(p1: true);
		}
		else
		{
			ShowRiftNewEventImp(m_onEnd);
		}
	}
}
