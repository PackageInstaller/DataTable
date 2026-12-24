namespace VGame.UniScript.Impl
{
	public class AT_FireFsmEventHandler : ASimpleTaskHandler<AT_FireFsmEvent>
	{
		protected override void OnExecute(AT_FireFsmEvent task)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_002f;
			IL_002f:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
				((FSMComponent)(((Entity)(((Entity)(((Task)(task)).Agent<Entity>())).GetRelativeEntity((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, ((task.isEnemyEvent ? ((byte)1) : ((byte)0))) != 0))).GetComponent<FSMComponent>())).TryManualCondition((EInputKey)((int)FSMComponent.GetKeyByStr((string)(task.eventName))));
				return;
			}
			TraceRt.E0((184264537));
			goto IL_002f;
		}
	}
}
