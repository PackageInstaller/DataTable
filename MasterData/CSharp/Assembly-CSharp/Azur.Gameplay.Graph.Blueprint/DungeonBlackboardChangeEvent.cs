using Azur.Gameplay.Core;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("副本接收黑板事件", 0)]
[Category("世界/副本")]
[Description("副本接收黑板事件")]
public class DungeonBlackboardChangeEvent : OnAzurGraphEvent
{
	protected override void OnSendCallback(VarList varList)
	{
		if (varList != null)
		{
			string varName = varList.GetString(0);
			switch (varList.GetVarType(1))
			{
			case VarType.Bool:
				graph.blackboard.SetVariableValue(varName, varList.GetBool(1));
				break;
			case VarType.Int32:
				graph.blackboard.SetVariableValue(varName, varList.GetInt(1));
				break;
			case VarType.Float:
				graph.blackboard.SetVariableValue(varName, varList.GetFloat(1));
				break;
			}
		}
	}
}
