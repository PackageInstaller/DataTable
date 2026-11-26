using Azur.Gameplay.UI;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("切换UI状态", 0)]
[Category("世界/通用/UI")]
[Description("根据UI的名称，进行界面的开启与关闭")]
public class ChangeUIState : WorldFlowNode
{
	public enum EChangeUIOperationType
	{
		Open,
		Close,
		Show,
		Hide
	}

	public EChangeUIOperationType operationType;

	public bool needAnim = true;

	private FlowOutput m_Out;

	private FlowOutput m_callBack;

	private ValueInput<string> m_uiName;

	private Flow m_flow;

	protected override void RegisterPorts()
	{
		AddFlowInput("In", OnInput);
		m_Out = AddFlowOutput("Out");
		m_callBack = AddFlowOutput("CallBack");
		m_uiName = AddValueInput<string>("UI Name");
	}

	private void OnInput(Flow f)
	{
		UIOperate();
		m_Out.Call(f);
	}

	private void UIOperate()
	{
		string text = m_uiName?.value;
		if (!string.IsNullOrEmpty(text))
		{
			switch (operationType)
			{
			case EChangeUIOperationType.Open:
				UIManager.Open(text, null, OnBoolActionCb);
				break;
			case EChangeUIOperationType.Close:
				UIManager.Close(text, null, OnActionCb);
				break;
			case EChangeUIOperationType.Show:
				UIManager.ShowOrHide(text, showOrHide: true, needAnim);
				OnActionCb();
				break;
			case EChangeUIOperationType.Hide:
				UIManager.ShowOrHide(text, showOrHide: false, needAnim);
				OnActionCb();
				break;
			}
		}
	}

	private void OnBoolActionCb(bool succeed)
	{
		if (succeed)
		{
			m_callBack.Call(m_flow);
		}
	}

	private void OnActionCb()
	{
		m_callBack.Call(m_flow);
	}
}
