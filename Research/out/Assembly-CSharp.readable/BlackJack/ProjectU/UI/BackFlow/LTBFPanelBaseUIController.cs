using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.UI.BackFlow;

public class LTBFPanelBaseUIController : UIControllerBase
{
	private BackFlowType m_backFlowType;

	private ConfigDataBackFlowActivity m_backFlowInfo;

	public virtual BackFlowType AttachedBackFlowType => m_backFlowType;

	public ConfigDataBackFlowActivity BackFlowInfo => m_backFlowInfo;

	public virtual void UpdatePanel(ConfigDataBackFlowActivity p1, bool p2)
	{
		m_backFlowInfo = p1;
		OperateBackFlowUtil.SetRedPoint(p1);
	}

	public virtual void SetBackFlowType(BackFlowType p1)
	{
		m_backFlowType = p1;
	}
}
