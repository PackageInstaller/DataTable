using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class SBSectMechanismOrganSkillUIController : SBSectSkillUIController
{
	protected override void OnBindFiledsCompleted()
	{
		m_skillPanelCtrl = GameObjectUtility.AddControllerToGameObject<SBSectMechanismOrganPanelUIController>(m_panelObj);
		GameObject p = GameObjectInstanteUtil.Instantiate(m_panelObj, m_panelRoot.transform);
		m_extraPanelCtrl = GameObjectUtility.AddControllerToGameObject<SBSectMechanismOrganPanelUIController>(p);
		p.SetActiveSafely(p2: false);
		m_skillPanelCtrl.EventOnContentLinkTextClick += OnContentLinkTextClick;
	}

	public void UpdateLockTip(bool p1, int p2)
	{
		if (m_skillPanelCtrl is SBSectMechanismOrganPanelUIController)
		{
			(m_skillPanelCtrl as SBSectMechanismOrganPanelUIController).UpdateLockTip(p1, p2);
		}
	}
}
