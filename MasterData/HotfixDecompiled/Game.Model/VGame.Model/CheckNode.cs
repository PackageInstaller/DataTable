namespace VGame.Model
{
	[Color("001F54", "eed9a7")]
	[ViewScript]
	public abstract class CheckNode : TriggerNode
	{
		[NonSerialized]
		public FlowOutput TrueOutput;

		[NonSerialized]
		public FlowOutput FalseOutput;

		[NonSerialized]
		public FlowOutput ElseOutput;
	}
}
