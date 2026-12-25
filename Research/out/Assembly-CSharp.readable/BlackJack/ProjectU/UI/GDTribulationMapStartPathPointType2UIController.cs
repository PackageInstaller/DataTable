using System;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class GDTribulationMapStartPathPointType2UIController : GDTribulationMapPathPointUIController
{
	public event Action EventOnStartButtonClick;

	public override void Init(int p1, JianghuStoryMapPathPointParam p2, GameObject p3, Vector3 p4)
	{
		base.Init(p1, p2, p3, p4);
	}

	protected override void UpdatePathPointState()
	{
		gameObject.SetActiveSafely(p2: true);
		m_pathStateCtrl.SetToUIStateExtra("None");
		m_signStateCtrl.SetToUIStateExtra("None");
	}

	protected override void OnButtonClick()
	{
		if (EventOnStartButtonClick != null)
		{
			EventOnStartButtonClick();
		}
	}
}
