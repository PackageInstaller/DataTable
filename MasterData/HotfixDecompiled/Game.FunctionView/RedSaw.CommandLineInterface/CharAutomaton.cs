namespace RedSaw.CommandLineInterface
{
	public class CharAutomaton
	{
		private readonly InputBehaviourStateMachine stateMachine;

		private string lastInput = string.Empty;

		public string CurrentStatus => ((InputBehaviourStateMachine)(stateMachine)).CurrentStatus;

		public CharAutomaton(Func<string, System.Type> getVariableType, Func<string, System.Type> getCallableType)
		{
			stateMachine = new InputBehaviourStateMachine(getVariableType, getCallableType);
		}

		public SuggestionQuery Input(string newInput)
		{
			int num;
			if (newInput != null)
			{
				num = 5;
				goto IL_000c;
			}
			goto IL_0092;
			IL_0092:
			num = 12;
			goto IL_000c;
			IL_000c:
			string text = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num = ((newInput == lastInput) ? 15 : 0);
					continue;
				case 20:
					((CharAutomaton)(this)).Rehandle((string)(newInput));
					return ((InputBehaviourStateMachine)(stateMachine)).CurrentSuggestionQuery;
				case 13:
				{
					char c = text[num2];
					((InputBehaviourStateMachine)(stateMachine)).StepForward((char)((c)));
					num2 += 1;
					goto IL_02f0;
				}
				case 9:
				{
					string text2 = newInput;
					int length = lastInput.Length;
					text = text2.Substring(length, text2.Length - length);
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_02f0;
				}
				case 11:
					num = ((num2 >= text.Length) ? 2 : 13);
					continue;
				case 15:
					return ((InputBehaviourStateMachine)(stateMachine)).CurrentSuggestionQuery;
				case 14:
					lastInput = newInput;
					return ((InputBehaviourStateMachine)(stateMachine)).CurrentSuggestionQuery;
				case 12:
					((InputBehaviourStateMachine)(stateMachine)).Reset();
					lastInput = string.Empty;
					return SuggestionQuery.None;
				case 1:
					((CharAutomaton)(this)).Rehandle((string)(newInput));
					return ((InputBehaviourStateMachine)(stateMachine)).CurrentSuggestionQuery;
				case 17:
					num = ((newInput.Length >= lastInput.Length) ? 8 : 4);
					continue;
				case 19:
					num = ((newInput.Length > lastInput.Length) ? 18 : 17);
					continue;
				case 7:
				{
					string text2 = lastInput;
					int length = newInput.Length;
					text = text2.Substring(length, text2.Length - length);
					num2 = 0;
					goto IL_033c;
				}
				case 18:
					num = ((!newInput.StartsWith(lastInput)) ? 1 : 9);
					continue;
				case 10:
					num = ((newInput.Length == lastInput.Length) ? 3 : 19);
					continue;
				case 0:
					((CharAutomaton)(this)).Rehandle((string)(newInput));
					return ((InputBehaviourStateMachine)(stateMachine)).CurrentSuggestionQuery;
				case 2:
					lastInput = newInput;
					return ((InputBehaviourStateMachine)(stateMachine)).CurrentSuggestionQuery;
				case 16:
					_ = text[num2];
					((InputBehaviourStateMachine)(stateMachine)).StepBackward();
					num2 += 1;
					goto IL_033c;
				case 6:
					num = ((num2 >= text.Length) ? 14 : 16);
					continue;
				case 4:
					num = ((!lastInput.StartsWith(newInput)) ? 20 : 7);
					continue;
				case 8:
					{
						return ((InputBehaviourStateMachine)(stateMachine)).CurrentSuggestionQuery;
					}
					IL_02f0:
					num = 11;
					continue;
					IL_033c:
					num = 6;
					continue;
				}
				if (newInput.Length == 0)
				{
					break;
				}
				num = 10;
			}
			goto IL_0092;
		}

		private void Rehandle(string input)
		{
			lastInput = input;
			((InputBehaviourStateMachine)(stateMachine)).Reset((string)(input));
		}
	}
}
