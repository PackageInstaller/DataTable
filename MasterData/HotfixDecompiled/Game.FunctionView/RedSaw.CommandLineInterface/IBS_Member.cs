namespace RedSaw.CommandLineInterface
{
	internal class IBS_Member : InputBehaviourStateWithInput
	{
		private readonly System.Type queryType;

		public IBS_Member(InputBehaviourStateMachine stateMachine, System.Type type)
			: base(stateMachine, string.Empty, (byte)(0) != 0)
		{
			queryType = type;
		}

		public override bool StepBackward()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((((InputBehaviourStateWithInput)(this)).CurrentInput.Length == 0) ? 1 : 2);
					break;
				case 1:
					return (byte)(1) != 0;
				case 2:
				{
					string text = ((InputBehaviourStateWithInput)(this)).CurrentInput;
					((InputBehaviourStateWithInput)(this)).CurrentInput = (string)(text.Substring(0, text.Length - (1)));
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
				}
			}
		}

		public override InputBehaviourState StepForward(char c)
		{
			int num = 3;
			while (true)
			{
				switch (num)
				{
				case 10:
					if (c == ExprUtility.Multiply((961009273), (-355420265)))
					{
						goto IL_003a;
					}
					num = 4;
					break;
				default:
					num = ((((InputBehaviourStateWithInput)(this)).CurrentInput.Length != 0) ? 6 : 7);
					break;
				case 5:
					return ((InputBehaviourState)(this)).Member((System.Type)(queryType), (string)(((InputBehaviourStateWithInput)(this)).CurrentInput));
				case 8:
					((InputBehaviourStateWithInput)(this)).CurrentInput = (string)(((InputBehaviourStateWithInput)(this)).CurrentInput + c);
					return this;
				case 1:
					num = ((c == ExprUtility.Xor((-1358065151), (-1358065105))) ? 5 : 0);
					break;
				case 9:
					if (c == ExprUtility.Multiply((961009273), (-355420265)))
					{
						goto IL_007d;
					}
					num = 1;
					break;
				case 6:
					if (!char.IsLetterOrDigit(c))
					{
						num = 9;
						break;
					}
					goto IL_007d;
				case 2:
					((InputBehaviourStateWithInput)(this)).CurrentInput = (string)(((InputBehaviourStateWithInput)(this)).CurrentInput + c);
					return this;
				case 4:
					return ((InputBehaviourState)(this)).Unknown();
				case 7:
					if (!char.IsLetter(c))
					{
						num = 10;
						break;
					}
					goto IL_003a;
				case 0:
					{
						return ((InputBehaviourState)(this)).Callable((char)((c)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (((byte)(0))) != 0);
					}
					IL_007d:
					num = 2;
					break;
					IL_003a:
					num = 8;
					break;
				}
			}
		}

		public override SuggestionQuery GetSuggestion()
		{
			return new SuggestionQuery((SuggestionType)2, ((InputBehaviourStateWithInput)(this)).CurrentInput, queryType);
		}

		public override string ToString()
		{
			return "<Member: " + ((InputBehaviourStateWithInput)(this)).CurrentInput + ">";
		}
	}
}
