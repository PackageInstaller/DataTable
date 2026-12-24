namespace VGame.UniScript.Impl
{
	public class CT_CompareGraphVariableHandler<T> : AConditionTaskHandler<CT_CompareGraphVariable<T>> where T : IEquatable<T>, IComparable<T>
	{
		protected override bool OnCheck(CT_CompareGraphVariable<T> task)
		{
			if (TraceRt.On)
			{
				TraceRt.E0((148256334));
			}
			Unit unit = ((Task)(task)).Agent<Unit>();
			if (unit != null)
			{
				Variable<T> variable = ((Graph)(((SkillComponent)(((Entity)(unit)).GetComponent<SkillComponent>())).CurrentSkill)).blackboard.GetVariable<T>(task.variableName);
				if (variable != null)
				{
					return task.cmpType switch
					{
						ENumericCmpType.Equal => variable.value.Equals(task.value), 
						ENumericCmpType.Greater => variable.value.CompareTo(task.value) > 0, 
						ENumericCmpType.Less => variable.value.CompareTo(task.value) < ExprUtility.Multiply((-1691519837), (0)), 
						_ => (byte)(0) != 0, 
					};
				}
			}
			return (byte)(0) != 0;
		}
	}
}
