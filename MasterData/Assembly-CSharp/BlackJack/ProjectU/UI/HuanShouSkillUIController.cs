using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class HuanShouSkillUIController : SBSectSkillUIController
{
	protected override void OnBindFiledsCompleted()
	{
		m_skillPanelCtrl = GameObjectUtility.AddControllerToGameObject<HuanShouSkillPanelUIController>(m_panelObj);
		GameObject gameObject = GameObjectInstanteUtil.Instantiate(m_panelObj, m_panelRoot.transform);
		m_extraPanelCtrl = GameObjectUtility.AddControllerToGameObject<HuanShouSkillPanelUIController>(gameObject);
		gameObject.SetActiveSafely(_1: false);
		m_skillPanelCtrl.EventOnContentLinkTextClick += OnContentLinkTextClick;
	}

	public void UpdateCostInfo(int _1, SkillTypeEnum _1, bool _1)
	{
		if (m_skillPanelCtrl is HuanShouSkillPanelUIController)
		{
			(m_skillPanelCtrl as HuanShouSkillPanelUIController).UpdateCostInfo(_1, _1, _1);
		}
	}
}
