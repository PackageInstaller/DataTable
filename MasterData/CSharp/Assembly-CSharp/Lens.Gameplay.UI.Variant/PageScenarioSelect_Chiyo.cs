using Azur.Gameplay;
using Azur.Gameplay.Core.Play;
using UnityEngine;

namespace Lens.Gameplay.UI.Variant;

[CSPage("pageScenarioSelect_Chiyo")]
public class PageScenarioSelect_Chiyo : PageScenarioSelect
{
	protected const string RIGHT_PANEL_ANIM = "right_panel_animation";

	protected const string BUFF_TIP_ANIM = "buff_tip_animation";

	protected Animation m_rightPanelAnim;

	protected Animation m_buffTipAnim;

	protected new const string TOP_BAR_ROOT = "rect_topBarRoot";

	protected new RectTransform m_topBarRoot;

	protected int m_rightPanelAnimCBHandle;

	protected int m_buffTipPanelAnimCBHandle;

	public override Transform topBarRoot
	{
		get
		{
			if (!(m_topBarRoot != null))
			{
				return gameObject.transform;
			}
			return m_topBarRoot.transform;
		}
	}

	protected override void BindModules()
	{
		BindModule<ModuleScenarioSelectCell_Chiyo>();
	}

	public override void BindComponent()
	{
		base.BindComponent();
		m_topBarRoot = bind.GetComponent<RectTransform>("rect_topBarRoot");
		m_rightPanelAnim = bind.GetComponent<Animation>("right_panel_animation");
		m_buffTipAnim = bind.GetComponent<Animation>("buff_tip_animation");
	}

	protected override void UnfoldPanel()
	{
		m_rightPanelAnim?.Stop();
		if (m_rightPanelAnimCBHandle != 0)
		{
			TimerMgr.instance.Stop(m_rightPanelAnimCBHandle);
			m_rightPanelAnimCBHandle = 0;
		}
		base.UnfoldPanel();
		m_rightPanelAnim?.Play("anim_SelectRightPanel_show");
	}

	protected override void PlayRightPanelFoldAnim()
	{
		if (m_rightPanelAnimCBHandle == 0)
		{
			m_rightPanelAnim?.Stop();
			m_rightPanelAnim?.Play("anim_SelectRightPanel_close");
			m_rightPanelAnimCBHandle = TimerMgr.instance.Once((float _) =>
			{
				m_goRight.Value = false;
				m_rightPanelAnimCBHandle = 0;
			}, 0.2f);
		}
	}

	protected override void ShowBuffTip()
	{
		m_buffTipAnim?.Stop();
		if (m_buffTipPanelAnimCBHandle != 0)
		{
			TimerMgr.instance.Stop(m_buffTipPanelAnimCBHandle);
			m_buffTipPanelAnimCBHandle = 0;
		}
		base.ShowBuffTip();
		m_buffTipAnim?.Play("anim_ModuleScenarioHeroBuffTip_show");
	}

	protected override void PlayBuffTipCloseAnim()
	{
		if (m_buffTipPanelAnimCBHandle == 0)
		{
			m_buffTipAnim?.Stop();
			m_buffTipAnim?.Play("anim_ModuleScenarioHeroBuffTip_close");
			m_buffTipPanelAnimCBHandle = TimerMgr.instance.Once((float _) =>
			{
				m_goBuff.Value = false;
				m_buffTipPanelAnimCBHandle = 0;
			}, 0.2f);
		}
	}
}
