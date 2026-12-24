namespace RedSaw.CommandLineInterface
{
	internal class IBS_String : InputBehaviourStateWithInput
	{
		private readonly char quote;

		public IBS_String(InputBehaviourStateMachine stateMachine, char quote, string input = "")
			: base(stateMachine, input, (byte)(0) != 0)
		{
			this.quote = quote;
		}

		public override InputBehaviourState StepForward(char c)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((c != quote) ? 2 : 1);
					break;
				case 1:
					return ((InputBehaviourState)(this)).Wait();
				case 2:
					((InputBehaviourStateWithInput)(this)).CurrentInput = (string)(((InputBehaviourStateWithInput)(this)).CurrentInput + c);
					return this;
				}
			}
		}

		public override bool StepBackward()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((((InputBehaviourStateWithInput)(this)).CurrentInput.Length != 0) ? 2 : 0);
					break;
				case 0:
					return (byte)(1) != 0;
				case 2:
				{
					string text = ((InputBehaviourStateWithInput)(this)).CurrentInput;
					((InputBehaviourStateWithInput)(this)).CurrentInput = (string)(text.Substring(0, ExprUtility.Subtract((text.Length), (ExprUtility.Xor((-2097817526), (-2097817525))))));
					return (byte)(0) != 0;
				}
				}
			}
		}

		public override string ToString()
		{
			return "<String: " + ((InputBehaviourStateWithInput)(this)).CurrentInput + ">";
		}
	}
}
