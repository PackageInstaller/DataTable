using System;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Lens.Gameplay.Modules.BigWorld.FlowNodes;

[Name("组合成3C枚举List", 0)]
[Category("WorldNodes/Variables/ValueChange")]
[Description("输出一个枚举List<T>")]
public class ValueToEnumType<T> : FlowNode where T : Enum
{
	protected ValueOutput<T> m_outStateParams;

	protected override void RegisterPorts()
	{
		GetChangeValue();
		m_outStateParams = AddValueOutput("Target", GetChangeValue);
	}

	public virtual T GetChangeValue()
	{
		return default;
	}
}
