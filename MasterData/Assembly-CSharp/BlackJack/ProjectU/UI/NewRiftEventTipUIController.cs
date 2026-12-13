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

	public void ShowRiftNewEvent(List<string> _1, Action _1 = null)
	{
		if (_1 != null && _1.Count >= 1)
		{
			m_newRiftEvents.AddRange(_1);
			ShowRiftNewEventImp(_1);
		}
	}

	protected void ShowRiftNewEventImp(Action _1 = null)
	{
		m_onEnd = _1;
		if (m_newRiftEvents.Count < 1)
		{
			m_panelStateCtrl.SetActiveSafely(_1: false);
			if (_1 != null)
			{
				_1();
			}
			return;
		}
		string text = m_newRiftEvents.get_Item(m_newRiftEvents.Count - 1);
		m_newRiftEvents.RemoveAt(m_newRiftEvents.Count - 1);
		m_titleText.text = text;
		m_panelStateCtrl.SetToUIStateExtra("Show", _1: false, _1: true, delegate
		{
			ShowRiftNewEventImp(_1);
		});
	}

	private void OnCloseBtnClick()
	{
		if (m_panelStateCtrl.CheckCurrentUIStatePlaying())
		{
			m_panelStateCtrl.StopStateChanging(true, true);
		}
		else
		{
			ShowRiftNewEventImp(m_onEnd);
		}
	}
}
