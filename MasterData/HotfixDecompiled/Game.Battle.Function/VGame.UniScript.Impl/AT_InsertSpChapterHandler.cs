namespace VGame.UniScript.Impl
{
	public class AT_InsertSpChapterHandler : ASimpleTaskHandler<AT_InsertSpChapter>
	{
		protected override void OnExecute(AT_InsertSpChapter task)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_0055;
			IL_0055:
			num = 0;
			goto IL_0008;
			IL_0008:
			Entity entity = default;
			BattleScriptComponent battleScriptComponent = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					entity = ((Task)(task)).Agent<Entity>();
					battleScriptComponent = ((Entity)(((Entity)(entity)).Domain)).GetComponent<BattleScriptComponent>();
					num = (task.bAttacker ? 1 : 3);
					continue;
				case 3:
					((BattleScriptComponent)(battleScriptComponent)).AddSpChapterTrigger((Unit)(((TeamEntity)(((BattleScriptComponent)(battleScriptComponent)).GetOtherTeam((Unit)(entity as Unit)))).GetCurMainMember()), (task.spChapterID));
					return;
				case 1:
					((BattleScriptComponent)(battleScriptComponent)).AddSpChapterTrigger((Unit)(entity as Unit), (task.spChapterID));
					return;
				}
				break;
			}
			TraceRt.E0((347894743));
			goto IL_0055;
		}
	}
}
