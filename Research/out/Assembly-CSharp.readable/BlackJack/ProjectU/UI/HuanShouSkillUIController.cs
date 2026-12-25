using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class HuanShouSkillUIController : SBSectSkillUIController
{
	protected override void OnBindFiledsCompleted()
	{
		m_skillPanelCtrl = GameObjectUtility.AddControllerToGameObject<HuanShouSkillPanelUIController>(m_panelObj);
		GameObject p = GameObjectInstanteUtil.Instantiate(m_panelObj, m_panelRoot.transform);
		m_extraPanelCtrl = GameObjectUtility.AddControllerToGameObject<HuanShouSkillPanelUIController>(p);
		p.SetActiveSafely(p2: false);
		m_skillPanelCtrl.EventOnContentLinkTextClick += OnContentLinkTextClick;
	}

	public void UpdateCostInfo(int p1, SkillTypeEnum p2, bool p3)
	{
		if (m_skillPanelCtrl is HuanShouSkillPanelUIController)
		{
			(m_skillPanelCtrl as HuanShouSkillPanelUIController).UpdateCostInfo(p1, p2, p3);
		}
	}
}
