using System.Collections.Generic;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class CTriditionalStyleStoryLevelGroupHudItemUIController : CTriditionalStyleStoryLevelHudItemUIController
{
	private string m_groupName;

	private List<GameObject> m_childHudRootList = new List<GameObject>();

	public void UpdateItem(string _1, List<GameObject> _1, Camera _1)
	{
		m_sceneCamera = _1;
		m_childHudRootList.Clear();
		m_childHudRootList.AddRange(_1);
		m_groupName = _1;
		m_nameText.SetTextSafely(m_groupName);
		if (m_stateCtrl != null)
		{
			m_stateCtrl.SetToUIStateExtra("Show", true, false);
		}
	}

	public override void ShowOrHideItem(int _1)
	{
		m_stateCtrl.SetToUIStateExtra((_1 == 0) ? "Show" : "Hide", false, false);
	}

	protected override void AdjustPos()
	{
		if (!(m_sceneCamera != null) || m_childHudRootList.Count == 0)
		{
			return;
		}
		Vector3 zero = Vector3.zero;
		foreach (GameObject childHudRoot in m_childHudRootList)
		{
			Vector3 position = childHudRoot.transform.position;
			zero += position;
		}
		zero /= (float)m_childHudRootList.Count;
		CTriditionalStyleStoryUIUtil.AdjustUIPosByHud(m_sceneCamera, gameObject, zero);
	}
}
