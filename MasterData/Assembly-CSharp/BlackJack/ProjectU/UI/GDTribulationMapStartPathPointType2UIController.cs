using System;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class GDTribulationMapStartPathPointType2UIController : GDTribulationMapPathPointUIController
{
	public event Action EventOnStartButtonClick;

	public override void Init(int _1, JianghuStoryMapPathPointParam _1, GameObject _1, Vector3 _1)
	{
		base.Init(_1, _1, _1, _1);
	}

	protected override void UpdatePathPointState()
	{
		gameObject.SetActiveSafely(_1: true);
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
