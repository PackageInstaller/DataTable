using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.UI.BackFlow;

public class LTBFPanelBaseUIController : UIControllerBase
{
	private BackFlowType m_backFlowType;

	private ConfigDataBackFlowActivity m_backFlowInfo;

	public virtual BackFlowType AttachedBackFlowType => m_backFlowType;

	public ConfigDataBackFlowActivity BackFlowInfo => m_backFlowInfo;

	public virtual void UpdatePanel(ConfigDataBackFlowActivity _1, bool _1)
	{
		m_backFlowInfo = _1;
		OperateBackFlowUtil.SetRedPoint(_1);
	}

	public virtual void SetBackFlowType(BackFlowType _1)
	{
		m_backFlowType = _1;
	}
}
