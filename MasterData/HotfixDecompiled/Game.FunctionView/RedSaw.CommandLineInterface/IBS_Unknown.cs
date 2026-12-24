namespace RedSaw.CommandLineInterface
{
	internal class IBS_Unknown : InputBehaviourState
	{
		private int count;

		public IBS_Unknown(InputBehaviourStateMachine stateMachine)
			: base(stateMachine, (byte)(0) != 0)
		{
			count = ExprUtility.Multiply((-1691519837), (0));
		}

		public override InputBehaviourState StepForward(char c)
		{
			count += 1;
			return this;
		}

		public override bool StepBackward()
		{
			return (count = ExprUtility.Subtract((count), (1))) < 0;
		}

		public override string ToString()
		{
			return "<Unknown>";
		}
	}
}
