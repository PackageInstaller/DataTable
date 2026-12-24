namespace RedSaw.CommandLineInterface
{
	internal class IBS_Ready : InputBehaviourStateWithInput
	{
		public IBS_Ready(InputBehaviourStateMachine stateMachine)
			: base(stateMachine, "", (byte)ExprUtility.Multiply((-1691519837), (0)) != 0)
		{
		}

		public override InputBehaviourState StepForward(char c)
		{
			int num = 3;
			while (true)
			{
				switch (num)
				{
				case 10:
					return ((InputBehaviourState)(this)).Callable((char)((c)), (((byte)(0))) != 0, (((byte)(0))) != 0);
				case 12:
					num = ((c != 64) ? 2 : 13);
					break;
				case 4:
					if (c != ExprUtility.Multiply((961009273), (-355420265)))
					{
						num = 8;
						break;
					}
					goto IL_0099;
				case 2:
					if (c != ExprUtility.Multiply((961009273), (-355420265)))
					{
						goto IL_0049;
					}
					num = 1;
					break;
				case 1:
					return ((InputBehaviourState)(this)).Callable((char)((c)), (((byte)(1))) != 0, ((((InputBehaviourState)(this)).AfterAssign ? ((byte)1) : ((byte)0))) != 0);
				case 9:
					return new IBS_String(stateMachine, c);
				case 13:
					return ((InputBehaviourState)(this)).Variable();
				case 8:
					if (!char.IsLetter(c))
					{
						num = 0;
						break;
					}
					goto IL_0099;
				case 11:
					return ((InputBehaviourState)(this)).Wait();
				case 7:
					num = ((!Lexer.IsWhiteSpace((char)((c)))) ? 4 : 11);
					break;
				default:
					num = (((uint)c <= (uint)(39)) ? 6 : 12);
					break;
				case 6:
					if (c != 34)
					{
						num = 5;
						break;
					}
					goto IL_00e7;
				case 5:
					if (c != 39)
					{
						goto IL_0049;
					}
					goto IL_00e7;
				case 0:
					{
						return ((InputBehaviourState)(this)).Unknown();
					}
					IL_00e7:
					num = 9;
					break;
					IL_0049:
					num = 7;
					break;
					IL_0099:
					num = 10;
					break;
				}
			}
		}

		public override bool StepBackward()
		{
			return (byte)(0) != 0;
		}

		public override string ToString()
		{
			return "<Ready>";
		}
	}
}
