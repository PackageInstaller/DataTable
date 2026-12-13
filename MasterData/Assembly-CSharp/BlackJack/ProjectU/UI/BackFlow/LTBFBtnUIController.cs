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

	public void BindPanelInfo(LTBFPanelBaseUIController _1, ConfigDataBackFlowActivity _1)
	{
		m_ltbfPanelCtrl = _1;
		BackFlowInfo = _1;
		if (_1 != null)
		{
			m_redComp?._0024hpb(0, _1.ID);
			m_redComp?._0024Fpb();
		}
	}

	public void SetToggleOn(ConfigDataBackFlowActivity _1, bool _1 = false)
	{
		m_ltbfPanelCtrl.UpdatePanel(_1, _1);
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
