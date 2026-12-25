using System.Collections.Generic;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class CTriditionalStyleStoryLevelGroupHudItemUIController : CTriditionalStyleStoryLevelHudItemUIController
{
	private string m_groupName;

	private List<GameObject> m_childHudRootList = new List<GameObject>();

	public void UpdateItem(string p1, List<GameObject> p2, Camera p3)
	{
		m_sceneCamera = p3;
		m_childHudRootList.Clear();
		m_childHudRootList.AddRange(p2);
		m_groupName = p1;
		m_nameText.SetTextSafely(m_groupName);
		if (m_stateCtrl != null)
		{
			m_stateCtrl.SetToUIStateExtra("Show", p2: true, p3: false);
		}
	}

	public override void ShowOrHideItem(int p1)
	{
		m_stateCtrl.SetToUIStateExtra((p1 == 0) ? "Show" : "Hide", p2: false, p3: false);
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
