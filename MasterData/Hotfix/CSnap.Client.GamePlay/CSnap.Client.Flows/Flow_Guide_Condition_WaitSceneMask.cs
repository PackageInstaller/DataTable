using FlowCanvas;
using ParadoxNotion.Design;

namespace CSnap.Client.Flows;

[Name("引导等待场景Loading完毕", 0)]
[Category("客户端/引导条件")]
[Color("4a86e8")]
public class Flow_Guide_Condition_WaitSceneMask : Flow_Guide_Condition_Base
{
	protected new FlowInput mInput;

	protected new FlowOutput mOutput;

	public override string name => "引导等待场景Loading完毕;\n 这个需要放在role创建之后，因为场景mask最后一步是等待role创建";

	protected override void InitMessageListener()
	{
		Log("[WaitSceneMask] 触发遮罩监听");
		Signals.Get<LoadingPanelSignal>().AddListener(SceneMaskClose);
	}

	protected override void ClearMessageListener()
	{
		Log("[WaitSceneMask] 取消触发遮罩监听");
		Signals.Get<LoadingPanelSignal>().RemoveListener(SceneMaskClose);
	}

	public void SceneMaskClose(float value, bool close)
	{
		Log($"[WaitSceneMask] 等待遮罩关闭 value:{value} close:{close}");
		if (close)
		{
			Signals.Get<LoadingPanelSignal>().RemoveListener(SceneMaskClose);
			OnSuccess();
		}
	}
}
