namespace RedSaw.CommandLineInterface
{
	internal abstract class InputBehaviourState
	{
		protected readonly InputBehaviourStateMachine stateMachine;

		public bool ShouldCollapse { get; protected set; }

		public bool AfterAssign { get; protected set; }

		public InputBehaviourState(InputBehaviourStateMachine stateMachine, bool afterAssign = false)
		{
			this.stateMachine = stateMachine;
			((InputBehaviourState)(this)).AfterAssign = ((afterAssign ? ((byte)1) : ((byte)0))) != 0;
		}

		public abstract InputBehaviourState StepForward(char c);

		public abstract bool StepBackward();

		public virtual SuggestionQuery GetSuggestion()
		{
			return SuggestionQuery.None;
		}

		protected IBS_Wait Wait()
		{
			return new IBS_Wait(stateMachine);
		}

		protected IBS_Unknown Unknown()
		{
			return new IBS_Unknown(stateMachine);
		}

		protected IBS_Variable Variable()
		{
			return new IBS_Variable(stateMachine);
		}

		protected InputBehaviourState VariableMember(string typeName)
		{
			return ((InputBehaviourStateMachine)(stateMachine)).TryGetVariableMemberState((string)(typeName));
		}

		protected InputBehaviourState CommandMember(string commandName)
		{
			return ((InputBehaviourStateMachine)(stateMachine)).TryGetCallableMemberState((string)(commandName));
		}

		protected InputBehaviourState Member(System.Type type, string name)
		{
			int num = 1;
			MemberTypes memberType = default;
			MemberInfo memberInfo = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num = ((memberType != (MemberTypes)16) ? 6 : 2);
					break;
				default:
					memberInfo = ((System.Type)(type)).GetDefaultMember((string)(name));
					num = ((memberInfo == null) ? 4 : 5);
					break;
				case 2:
					return new IBS_Member(stateMachine, ((PropertyInfo)memberInfo).PropertyType);
				case 5:
					memberType = memberInfo.MemberType;
					num = ((memberType != (MemberTypes)(4)) ? 3 : 0);
					break;
				case 0:
					return new IBS_Member(stateMachine, ((FieldInfo)memberInfo).FieldType);
				case 4:
					return new IBS_Unknown(stateMachine);
				case 6:
					return new IBS_Unknown(stateMachine);
				}
			}
		}

		protected IBS_Command Callable(char firstChar, bool shouldCollapse = false, bool afterAssign = false)
		{
			return new IBS_Command(stateMachine, firstChar, shouldCollapse, afterAssign);
		}

		public override string ToString()
		{
			return "<State>";
		}
	}
}
