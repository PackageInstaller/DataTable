namespace RedSaw.CommandLineInterface
{
	internal class IBS_Variable : InputBehaviourStateWithInput
	{
		public IBS_Variable(InputBehaviourStateMachine stateMachine, string input = "")
			: base(stateMachine, input, (byte)(0) != 0)
		{
		}

		public override InputBehaviourState StepForward(char c)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 6:
					num = ((c != (46)) ? 10 : 4);
					break;
				case 3:
					if (c == 95)
					{
						goto IL_0129;
					}
					num = 0;
					break;
				case 4:
					return ((InputBehaviourState)(this)).VariableMember((string)(((InputBehaviourStateWithInput)(this)).CurrentInput));
				case 7:
					((InputBehaviourStateWithInput)(this)).CurrentInput = (string)(((InputBehaviourStateWithInput)(this)).CurrentInput + c);
					return this;
				case 2:
					((InputBehaviourStateWithInput)(this)).CurrentInput = (string)(((InputBehaviourStateWithInput)(this)).CurrentInput + c);
					return this;
				case 5:
					if (!char.IsLetter(c))
					{
						num = 3;
						break;
					}
					goto IL_0129;
				case 8:
					if (!char.IsLetterOrDigit(c))
					{
						num = 9;
						break;
					}
					goto IL_0053;
				default:
					num = ((((InputBehaviourStateWithInput)(this)).CurrentInput.Length != 0) ? 8 : 5);
					break;
				case 9:
					if (c != 95)
					{
						num = 6;
						break;
					}
					goto IL_0053;
				case 0:
					return ((InputBehaviourState)(this)).Unknown();
				case 10:
					{
						return ((InputBehaviourState)(this)).Unknown();
					}
					IL_0129:
					num = 2;
					break;
					IL_0053:
					num = 7;
					break;
				}
			}
		}

		public override bool StepBackward()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					return (byte)(1) != 0;
				default:
					num = ((((InputBehaviourStateWithInput)(this)).CurrentInput.Length != 0) ? 2 : 1);
					break;
				case 2:
				{
					string text = ((InputBehaviourStateWithInput)(this)).CurrentInput;
					((InputBehaviourStateWithInput)(this)).CurrentInput = (string)(text.Substring(ExprUtility.Multiply((-1691519837), (0)), text.Length - ExprUtility.Xor((-2097817526), (-2097817525))));
					return (byte)(0) != 0;
				}
				}
			}
		}

		public override SuggestionQuery GetSuggestion()
		{
			return new SuggestionQuery((SuggestionType)(1), ((InputBehaviourStateWithInput)(this)).CurrentInput);
		}

		public override string ToString()
		{
			return "<Variable: " + ((InputBehaviourStateWithInput)(this)).CurrentInput + ">";
		}
	}
}
