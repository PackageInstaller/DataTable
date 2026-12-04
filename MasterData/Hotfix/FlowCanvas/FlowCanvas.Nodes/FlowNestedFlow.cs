using NodeCanvas.Framework;
using ParadoxNotion.Design;

namespace FlowCanvas.Nodes;

[Name("Sub Flow", 0)]
[DropReferenceType(typeof(FlowScript))]
[Icon("FS", false, "")]
public class FlowNestedFlow : FlowNestedBase<FlowScript>
{
}
