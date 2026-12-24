namespace VGame.UniScript.Impl
{
	public class AT_OpEndHandler : ASimpleTaskHandler<AT_OpEnd>
	{
		protected override void OnExecute(AT_OpEnd task)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_006e;
			IL_006e:
			num = 2;
			goto IL_0008;
			IL_0008:
			BattleScriptComponent battleScriptComponent = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					((BattleScriptComponent)(battleScriptComponent)).OpEnd((EOpStage)((int)task.Stage));
					return;
				case 2:
					battleScriptComponent = ((Entity)(((Entity)(((Task)(task)).Agent<Unit>())).Domain)).GetComponent<BattleScriptComponent>();
					if (battleScriptComponent != null)
					{
						goto IL_0076;
					}
					return;
				}
				break;
				IL_0076:
				num = 0;
			}
			TraceRt.E0((429782871));
			goto IL_006e;
		}
	}
}
