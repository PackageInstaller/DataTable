namespace VGame.Battle.Function.UniScript
{
	public static class BattleConditionEvaluator
	{
		public static bool EvaulteConditionTaskList(IUniAgent agent, List<CConditionTask> conditionList)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0018;
			IL_0018:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
				return TaskExtension.EvaulteConditionTaskList((IUniAgent)(agent), (List<CConditionTask>)(conditionList), (Func<IUniAgent, CConditionTask, bool>)(new Func<IUniAgent, CConditionTask, bool>(ShouldEvaluateCondition)));
			}
			TraceRt.E0((355181488));
			goto IL_0018;
		}

		public static bool EvaulteConditionTaskList(Unit owner, List<ConditionTask> conditionList, IBlackboard blackboard, ConditionList.ConditionsCheckMode checkMode)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0021;
			IL_0021:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				return TaskExtension.EvaulteConditionTaskList((Unit)(owner), (List<ConditionTask>)(conditionList), (IBlackboard)(blackboard), (ConditionList.ConditionsCheckMode)((int)checkMode), (Func<IUniAgent, ConditionTask, bool>)(new Func<IUniAgent, ConditionTask, bool>(ShouldEvaluateCondition)));
			}
			TraceRt.E0((222063321));
			goto IL_0021;
		}

		private static bool ShouldEvaluateCondition(IUniAgent agent, CConditionTask condition)
		{
			return BattleConditionEvaluator.ShouldEvaluateCondition((IUniAgent)(agent), (Type)(condition.GetType()));
		}

		private static bool ShouldEvaluateCondition(IUniAgent agent, ConditionTask condition)
		{
			return BattleConditionEvaluator.ShouldEvaluateCondition((IUniAgent)(agent), (Type)(condition.GetType()));
		}

		private static bool ShouldEvaluateCondition(IUniAgent agent, Type conditionType)
		{
			int num = 6;
			BattleScriptComponent battleScriptComponent = default;
			Entity entity = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					battleScriptComponent = ((Entity)(((Entity)(entity)).CurrentScene())).GetComponent<BattleScriptComponent>();
					num = ((battleScriptComponent == null) ? 5 : 4);
					break;
				case 4:
					return ((BattleScriptComponent)(battleScriptComponent)).BInBattle;
				default:
					num = ((!conditionType.IsDefined(typeof(IgnoreOutBattle), (byte)(1) != 0)) ? 2 : 3);
					break;
				case 1:
					return (byte)(1) != 0;
				case 3:
					entity = agent as Entity;
					num = ((entity != null) ? 0 : 1);
					break;
				case 2:
					return (byte)(1) != 0;
				case 5:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}
	}
}
