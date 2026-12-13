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
		GameObject gameObject = GameObjectInstanteUtil.Instantiate(m_panelObj, m_panelRoot.transform);
		m_extraPanelCtrl = GameObjectUtility.AddControllerToGameObject<SBSectSkillPanelUIController>(gameObject);
		gameObject.SetActiveSafely(_1: false);
		m_skillPanelCtrl.EventOnContentLinkTextClick += OnContentLinkTextClick;
	}

	public UIProcess GetShowOrCloseUIProcess(bool _1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateCtrl, _1 ? "Show" : "Close", false, true));
	}

	public void UpdatePanel(int _1, SkillTypeEnum _1, int _1)
	{
		m_skillPanelCtrl.SetActiveSafely(_1: false);
		m_extraPanelCtrl.SetActiveSafely(_1: false);
		if (_1 != 0)
		{
			m_skillPanelCtrl.UpdateSkillPanel(_1, _1);
			m_skillPanelCtrl.SetActiveSafely(_1: true);
		}
		if (_1 != 0)
		{
			m_extraPanelCtrl.UpdateBuffPanel(_1);
			m_extraPanelCtrl.SetActiveSafely(_1: true);
		}
	}

	public void ShowSubSkillPanel(int _1, SkillTypeEnum _1)
	{
		m_extraPanelCtrl.SetActiveSafely(_1: true);
		m_extraPanelCtrl.UpdateSkillPanel(_1, _1);
	}

	public void ShowSubBuffPanel(int _1)
	{
		m_extraPanelCtrl.SetActiveSafely(_1: true);
		m_extraPanelCtrl.UpdateBuffPanel(_1);
	}

	protected void OnContentLinkTextClick(string _1, string _1)
	{
		if (EventOnContentLinkTextClick != null)
		{
			EventOnContentLinkTextClick(_1, _1);
		}
	}
}
