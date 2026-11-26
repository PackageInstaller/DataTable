using Azur.Gameplay.WorldPlayable;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur.Interface;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("覆写玩法子对象行为树参数", 0)]
[Color("87ebc1")]
[Category("世界/玩法流程")]
[Description("通过tag或玩法子对象id获取子对象，向对应实体覆写一个int行为树参数。参数名和值支持黑板绑定，连接输入端口时优先使用流入值；tag模式只处理第一个匹配对象。")]
public class OverridePlayableObjBevTreeParamNode : BasePlayableObjNode
{
	[Name("行为树参数名", 0)]
	public BBParameter<string> paramName = new BBParameter<string>();

	[Name("int参数值", 0)]
	public BBParameter<int> intValue = new BBParameter<int>();

	private FlowOutput m_FlowOutput;

	protected override void RegisterPorts()
	{
		base.RegisterPorts();
		AddFlowInput("In", OnInput);
		m_FlowOutput = AddFlowOutput("Out");
	}

	private void OnInput(Flow flow)
	{
		OverrideIntParam();
		flow.Call(m_FlowOutput);
	}

	private void OverrideIntParam()
	{
		string text = paramName?.value;
		if (string.IsNullOrEmpty(text))
		{
			return;
		}
		IPlayableObject playableObject = GetPlayableObject();
		if (playableObject == null || !playableObject.TryGetWorldEntity(out var entityHandle) || entityHandle?.entity == null)
		{
			return;
		}
		int value = intValue?.value ?? 0;
		OverrideParamsData overrideParamsData = ClassManager.Get<OverrideParamsData>();
		try
		{
			overrideParamsData.intOverrideParamDict.set_Item(text, value);
			entityHandle.entity.Transmit(ETransmitType.OverrideBevTreeParams, overrideParamsData);
		}
		finally
		{
			ClassManager.Free(overrideParamsData);
		}
	}
}
