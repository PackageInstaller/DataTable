using Lens.Gameplay.Modules.BigWorld.CanvasCore;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;

namespace Lens.Gameplay.Modules.BigWorld.FlowCanvas.Macros;

[DoNotList]
[Icon("MacroOut", false, "")]
[Description("Defines the Output ports of the Macro.\nTo quickly create ports, you can also Drag&Drop a connection on top of this node!")]
[ProtectedSingleton]
public class MacroOutputNode : FlowNode
{
	public override Alignment2x2 iconAlignment => Alignment2x2.Default;

	private Macro macro => graph as Macro;

	protected override void RegisterPorts()
	{
		if (macro == null || macro.outputDefinitions == null)
		{
			return;
		}
		for (int i = 0; i < macro.outputDefinitions.Count; i++)
		{
			DynamicParameterDefinition def = macro.outputDefinitions.get_Item(i);
			if (def.type == typeof(Flow))
			{
				AddFlowInput(def.name, (Flow f) =>
				{
					macro.exitActionMap.get_Item(def.ID)(f);
				}, def.ID);
			}
			else
			{
				macro.exitFunctionMap.set_Item(def.ID, (ValueHandlerObject)AddValueInput(def.name, def.type, def.ID).GetObjectValue);
			}
		}
	}
}
