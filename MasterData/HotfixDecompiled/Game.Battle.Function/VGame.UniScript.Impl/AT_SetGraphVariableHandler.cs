namespace VGame.UniScript.Impl
{
	public class AT_SetGraphVariableHandler<T> : ASimpleTaskHandler<AT_SetGraphVariable<T>>
	{
		protected override void OnExecute(AT_SetGraphVariable<T> task)
		{
			if (TraceRt.On)
			{
				TraceRt.E0((346356383));
			}
			((SkillComponent)(((Entity)(((Task)(task)).Agent<Unit>())).GetComponent<SkillComponent>())).CurrentSkill.AddVariable(task.variableName, task.variableValue);
		}
	}
}
