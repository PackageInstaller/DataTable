using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Lens.Gameplay.Modules.BigWorld.FlowCanvas.Nodes;

[Name("Sub Flow", 0)]
[DropReferenceType(typeof(FlowScript))]
[Icon("FS", false, "")]
public class FlowNestedFlow : FlowNestedBase<FlowScript>
{
}
