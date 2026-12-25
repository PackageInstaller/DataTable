using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI.BackFlow;

public class LTBFBtnUIController : UIControllerBase
{
	public Action<LTBFPanelBaseUIController> ActionOnLTBFPanelBtnClick;

	private LTBFPanelBaseUIController m_ltbfPanelCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_toggleBtn;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_btnSelectState;

	[AutoBind("./RedPoint", AutoBindAttribute.InitState.NotInit, false)]
	public RedPointComponent m_redComp;

	public ConfigDataBackFlowActivity BackFlowInfo { get; private set; }

	public bool IsSubTab => ParentTaBtn != null;

	public LTBFBtnUIController ParentTaBtn { get; set; }

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_toggleBtn.AddClickListener(OnToggleBtnClick);
	}

	public void BindPanelInfo(LTBFPanelBaseUIController p1, ConfigDataBackFlowActivity p2)
	{
		m_ltbfPanelCtrl = p1;
		BackFlowInfo = p2;
		if (p2 != null)
		{
			m_redComp?._0024OPb(0, p2.ID);
			m_redComp?._0024nPb();
		}
	}

	public void SetToggleOn(ConfigDataBackFlowActivity p1, bool p2 = false)
	{
		m_ltbfPanelCtrl.UpdatePanel(p1, p2);
		m_btnSelectState.SetToUIStateExtra("Select");
	}

	public void SetToggleOn()
	{
		m_btnSelectState.SetToUIStateExtra("Select");
	}

	public void SetToggleOff()
	{
		m_btnSelectState.SetToUIStateExtra("Unselect");
	}

	private void OnToggleBtnClick()
	{
		if (ActionOnLTBFPanelBtnClick != null)
		{
			ActionOnLTBFPanelBtnClick(m_ltbfPanelCtrl);
		}
	}
}
