namespace RedSaw.CommandLineInterface
{
	internal class IBS_Wait : InputBehaviourStateWithInput
	{
		public IBS_Wait(InputBehaviourStateMachine stateMachine, string input = "")
			: base(stateMachine, input, (byte)(0) != 0)
		{
		}

		public override InputBehaviourState StepForward(char c)
		{
			int num = 12;
			while (true)
			{
				switch (num)
				{
				case 7:
					if (c == 95)
					{
						goto IL_012d;
					}
					num = 11;
					break;
				case 1:
					return new IBS_String(stateMachine, c);
				case 0:
					return ((InputBehaviourState)(this)).Callable((char)((c)), (((byte)(1))) != 0, ((((InputBehaviourState)(this)).AfterAssign ? ((byte)1) : ((byte)0))) != 0);
				case 3:
					return ((InputBehaviourState)(this)).Wait();
				default:
					if (c != 34)
					{
						num = 10;
						break;
					}
					goto IL_0150;
				case 8:
					if (!char.IsLetter(c))
					{
						num = 7;
						break;
					}
					goto IL_012d;
				case 4:
					num = (Lexer.IsWhiteSpace((char)((c))) ? 5 : 9);
					break;
				case 9:
					num = ((c == (61)) ? 3 : 8);
					break;
				case 5:
					return ((InputBehaviourState)(this)).Wait();
				case 6:
					num = ((c != 64) ? 4 : 2);
					break;
				case 2:
					return ((InputBehaviourState)(this)).Variable();
				case 10:
					if (c != 39)
					{
						num = 6;
						break;
					}
					goto IL_0150;
				case 11:
					{
						return ((InputBehaviourState)(this)).Unknown();
					}
					IL_012d:
					num = 0;
					break;
					IL_0150:
					num = 1;
					break;
				}
			}
		}

		public override bool StepBackward()
		{
			return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
		}

		public override string ToString()
		{
			return "<Wait>";
		}
	}
}
