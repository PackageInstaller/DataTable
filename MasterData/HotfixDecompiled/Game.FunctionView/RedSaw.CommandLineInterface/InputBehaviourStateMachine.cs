namespace RedSaw.CommandLineInterface
{
	internal class InputBehaviourStateMachine
	{
		public readonly Stack<InputBehaviourState> stateStack;

		private readonly Func<string, System.Type> getVariableType;

		private readonly Func<string, System.Type> getCallableType;

		private InputBehaviourState currentState;

		public string CurrentStatus
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (currentState == null)
						{
							return "<No State>";
						}
						break;
					case 0:
						return currentState.ToString();
					}
					num = 0;
				}
			}
		}

		public SuggestionQuery CurrentSuggestionQuery => ((InputBehaviourState)(currentState)).GetSuggestion();

		public InputBehaviourStateMachine(Func<string, System.Type> getVariableType, Func<string, System.Type> getCallableType)
		{
			this.getVariableType = getVariableType;
			this.getCallableType = getCallableType;
			stateStack = new Stack<InputBehaviourState>();
			currentState = new IBS_Ready(this);
		}

		public InputBehaviourState TryGetVariableMemberState(string variableName)
		{
			int num = 0;
			System.Type type2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return new IBS_Unknown(this);
				case 1:
					return new IBS_Member(this, type2);
				}
				type2 = getVariableType(variableName);
				num = ((type2 == null) ? 2 : 1);
			}
		}

		public InputBehaviourState TryGetCallableMemberState(string callableName)
		{
			int num = 0;
			System.Type type2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return new IBS_Unknown(this);
				case 1:
					return new IBS_Member(this, type2);
				}
				type2 = getCallableType(callableName);
				num = ((type2 == null) ? 2 : 1);
			}
		}

		public void StepForward(char c)
		{
			int num = 0;
			InputBehaviourState inputBehaviourState = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					if (((InputBehaviourState)(inputBehaviourState)).ShouldCollapse)
					{
						num = 2;
						continue;
					}
					goto IL_003d;
				case 1:
					stateStack.Push(currentState);
					currentState = inputBehaviourState;
					return;
				case 2:
					{
						stateStack.Pop();
						goto IL_003d;
					}
					IL_003d:
					num = 1;
					continue;
				}
				inputBehaviourState = ((InputBehaviourState)(currentState)).StepForward((char)((c)));
				if (inputBehaviourState != currentState)
				{
					num = 3;
					continue;
				}
				return;
			}
		}

		public void StepBackward()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (((InputBehaviourState)(currentState)).StepBackward())
					{
						break;
					}
					return;
				case 0:
					currentState = stateStack.Pop();
					return;
				}
				num = 0;
			}
		}

		public void Reset()
		{
			stateStack.Clear();
			currentState = new IBS_Ready(this);
		}

		public void Reset(string input)
		{
			int num = 0;
			int num2 = default;
			string text = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (num2 >= text.Length)
					{
						return;
					}
					num = 2;
					continue;
				case 2:
				{
					char c = text[num2];
					((InputBehaviourStateMachine)(this)).StepForward((char)((c)));
					num2 = ExprUtility.Add((num2), (1));
					break;
				}
				default:
					((InputBehaviourStateMachine)(this)).Reset();
					text = input;
					num2 = 0;
					break;
				}
				num = 1;
			}
		}
	}
}
