using Lens.Gameplay.Modules.BigWorld.CanvasCore;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;

namespace Lens.Gameplay.Modules.BigWorld.FlowCanvas.Macros;

[DoNotList]
[Icon("MacroIn", false, "")]
[Description("Defines the Input ports of the Macro.\nTo quickly create ports, you can also Drag&Drop a connection on top of this node!")]
[ProtectedSingleton]
public class MacroInputNode : FlowNode
{
	public override Alignment2x2 iconAlignment => Alignment2x2.Default;

	private Macro macro => graph as Macro;

	protected override void RegisterPorts()
	{
		if (macro == null || macro.inputDefinitions == null)
		{
			return;
		}
		for (int i = 0; i < macro.inputDefinitions.Count; i++)
		{
			DynamicParameterDefinition def = macro.inputDefinitions.get_Item(i);
			if (def.type == typeof(Flow))
			{
				macro.entryActionMap.set_Item(def.ID, (FlowHandler)AddFlowOutput(def.name, def.ID).Call);
				continue;
			}
			AddValueOutput(def.name, def.type, () => macro.entryFunctionMap.get_Item(def.ID)(), def.ID);
		}
	}
}
