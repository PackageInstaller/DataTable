namespace VGame.UniScript.Impl
{
	public class AT_InsertPerformHandler : ASimpleTaskHandler<AT_InsertPerform>
	{
		protected override void OnExecute(AT_InsertPerform task)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_0031;
			IL_0031:
			num = 3;
			goto IL_0008;
			IL_0008:
			BattleScriptComponent battleScriptComponent = default;
			Entity entity = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					((BattleScriptComponent)(battleScriptComponent)).AddPerform((Unit)(((TeamEntity)(((BattleScriptComponent)(battleScriptComponent)).GetOtherTeam((Unit)(entity as Unit)))).GetCurMainMember()), (EPerformType)((int)task.type));
					return;
				case 3:
					entity = ((Task)(task)).Agent<Entity>();
					battleScriptComponent = ((Entity)(((Entity)(entity)).Domain)).GetComponent<BattleScriptComponent>();
					num = (task.bAttacker ? 1 : 0);
					continue;
				case 1:
					((BattleScriptComponent)(battleScriptComponent)).AddPerform((Unit)(entity as Unit), (EPerformType)((int)task.type));
					return;
				}
				break;
			}
			TraceRt.E0((303660691));
			goto IL_0031;
		}
	}
}
