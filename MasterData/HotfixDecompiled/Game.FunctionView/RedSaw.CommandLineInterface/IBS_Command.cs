namespace RedSaw.CommandLineInterface
{
	internal class IBS_Command : InputBehaviourStateWithInput
	{
		public IBS_Command(InputBehaviourStateMachine stateMachine, char firstChar, bool shouldCollapse = false, bool afterAssign = false)
			: base(stateMachine, firstChar.ToString(), afterAssign)
		{
			((InputBehaviourStateWithInput)(this)).CurrentInput = (string)(firstChar.ToString());
			((InputBehaviourState)(this)).ShouldCollapse = ((shouldCollapse ? ((byte)1) : ((byte)0))) != 0;
		}

		public override InputBehaviourState StepForward(char c)
		{
			int num = 3;
			while (true)
			{
				switch (num)
				{
				case 1:
					return ((InputBehaviourState)(this)).Wait();
				case 7:
					if (char.IsLetterOrDigit(c))
					{
						goto IL_009d;
					}
					num = 5;
					break;
				default:
					num = ((!Lexer.IsWhiteSpace((char)((c)))) ? 6 : 1);
					break;
				case 6:
					num = ((c != (46)) ? 2 : 4);
					break;
				case 4:
					return ((InputBehaviourState)(this)).CommandMember((string)(((InputBehaviourStateWithInput)(this)).CurrentInput));
				case 2:
					if (c != 95)
					{
						num = 7;
						break;
					}
					goto IL_009d;
				case 0:
					((InputBehaviourStateWithInput)(this)).CurrentInput = (string)(((InputBehaviourStateWithInput)(this)).CurrentInput + c);
					return this;
				case 5:
					{
						return ((InputBehaviourState)(this)).Unknown();
					}
					IL_009d:
					num = 0;
					break;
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
				case 0:
					return (byte)(1) != 0;
				default:
					num = ((((InputBehaviourStateWithInput)(this)).CurrentInput.Length == 0) ? 0 : 2);
					break;
				case 2:
				{
					string text = ((InputBehaviourStateWithInput)(this)).CurrentInput;
					((InputBehaviourStateWithInput)(this)).CurrentInput = (string)(text.Substring(ExprUtility.Multiply((-1691519837), (0)), ExprUtility.Subtract((text.Length), (ExprUtility.Xor((-2097817526), (-2097817525))))));
					return (byte)(0) != 0;
				}
				}
			}
		}

		public override SuggestionQuery GetSuggestion()
		{
			return new SuggestionQuery((SuggestionType)3, ((InputBehaviourStateWithInput)(this)).CurrentInput);
		}

		public override string ToString()
		{
			return "<Command: " + ((InputBehaviourStateWithInput)(this)).CurrentInput + ">";
		}
	}
}
