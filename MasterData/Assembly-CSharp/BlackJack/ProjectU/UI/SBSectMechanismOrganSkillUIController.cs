using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class SBSectMechanismOrganSkillUIController : SBSectSkillUIController
{
	protected override void OnBindFiledsCompleted()
	{
		m_skillPanelCtrl = GameObjectUtility.AddControllerToGameObject<SBSectMechanismOrganPanelUIController>(m_panelObj);
		GameObject gameObject = GameObjectInstanteUtil.Instantiate(m_panelObj, m_panelRoot.transform);
		m_extraPanelCtrl = GameObjectUtility.AddControllerToGameObject<SBSectMechanismOrganPanelUIController>(gameObject);
		gameObject.SetActiveSafely(_1: false);
		m_skillPanelCtrl.EventOnContentLinkTextClick += OnContentLinkTextClick;
	}

	public void UpdateLockTip(bool _1, int _1)
	{
		if (m_skillPanelCtrl is SBSectMechanismOrganPanelUIController)
		{
			(m_skillPanelCtrl as SBSectMechanismOrganPanelUIController).UpdateLockTip(_1, _1);
		}
	}
}
