namespace VGame.Model
{
	[NodeGroup("Story")]
	public abstract class TriggerNode : AGlobalScriptBase, INodeIndex
	{
		[NonSerialized]
		public FlowInput input;

		[NonSerialized]
		public FlowOutput output;

		public static bool ShowNodeIndexInInspector
		{
			get
			{
				return NodeIndexUtil.ShowNodeIndexInInspector;
			}
			set
			{
				bool showNodeIndexInInspector = value;
				TraceRt.ViewDirect((400914069));
				NodeIndexUtil.ShowNodeIndexInInspector = showNodeIndexInInspector;
			}
		}
	}
}
