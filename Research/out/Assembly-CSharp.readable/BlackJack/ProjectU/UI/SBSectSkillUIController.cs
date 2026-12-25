using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class SBSectSkillUIController : UIControllerBase
{
	protected SBSectSkillPanelUIController m_skillPanelCtrl;

	protected SBSectSkillPanelUIController m_extraPanelCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateCtrl;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backBGButton;

	[AutoBind("./Detail", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_panelRoot;

	[AutoBind("./Detail/BuffDescPanel", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_panelObj;

	public event Action<string, string> EventOnContentLinkTextClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_skillPanelCtrl = GameObjectUtility.AddControllerToGameObject<SBSectSkillPanelUIController>(m_panelObj);
		GameObject p = GameObjectInstanteUtil.Instantiate(m_panelObj, m_panelRoot.transform);
		m_extraPanelCtrl = GameObjectUtility.AddControllerToGameObject<SBSectSkillPanelUIController>(p);
		p.SetActiveSafely(p2: false);
		m_skillPanelCtrl.EventOnContentLinkTextClick += OnContentLinkTextClick;
	}

	public UIProcess GetShowOrCloseUIProcess(bool p1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateCtrl, p1 ? "Show" : "Close", p3: false, p4: true));
	}

	public void UpdatePanel(int p1, SkillTypeEnum p2, int p3)
	{
		m_skillPanelCtrl.SetActiveSafely(p2: false);
		m_extraPanelCtrl.SetActiveSafely(p2: false);
		if (p1 != 0)
		{
			m_skillPanelCtrl.UpdateSkillPanel(p1, p2);
			m_skillPanelCtrl.SetActiveSafely(p2: true);
		}
		if (p3 != 0)
		{
			m_extraPanelCtrl.UpdateBuffPanel(p3);
			m_extraPanelCtrl.SetActiveSafely(p2: true);
		}
	}

	public void ShowSubSkillPanel(int p1, SkillTypeEnum p2)
	{
		m_extraPanelCtrl.SetActiveSafely(p2: true);
		m_extraPanelCtrl.UpdateSkillPanel(p1, p2);
	}

	public void ShowSubBuffPanel(int p1)
	{
		m_extraPanelCtrl.SetActiveSafely(p2: true);
		m_extraPanelCtrl.UpdateBuffPanel(p1);
	}

	protected void OnContentLinkTextClick(string p1, string p2)
	{
		if (EventOnContentLinkTextClick != null)
		{
			EventOnContentLinkTextClick(p1, p2);
		}
	}
}
