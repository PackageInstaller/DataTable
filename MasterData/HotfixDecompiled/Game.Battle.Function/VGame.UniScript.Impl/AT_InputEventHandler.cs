namespace VGame.UniScript.Impl
{
	public class AT_InputEventHandler : ASimpleTaskHandler<AT_InputEvent>
	{
		protected override void OnExecute(AT_InputEvent task)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0091;
			IL_0091:
			num = 0;
			goto IL_0008;
			IL_0008:
			BattleScriptComponent battleScriptComponent = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					battleScriptComponent = ((Entity)(((Entity)(((Task)(task)).Agent<Entity>())).Domain)).GetComponent<BattleScriptComponent>();
					if (battleScriptComponent != null)
					{
						goto IL_0086;
					}
					return;
				case 2:
					((BattleScriptComponent)(battleScriptComponent)).AddInputEvent((string)(task.eventStr));
					return;
				}
				break;
				IL_0086:
				num = 2;
			}
			TraceRt.E0((ExprUtility.Add((2097365258), (-1797056585))));
			goto IL_0091;
		}
	}
}
