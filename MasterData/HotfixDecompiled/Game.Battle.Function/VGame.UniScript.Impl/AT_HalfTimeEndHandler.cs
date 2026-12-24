namespace VGame.UniScript.Impl
{
	public class AT_HalfTimeEndHandler : ASimpleTaskHandler<AT_HalfTimeEnd>
	{
		protected override void OnExecute(AT_HalfTimeEnd task)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_000b;
			}
			goto IL_00d0;
			IL_00d0:
			num = 0;
			goto IL_000b;
			IL_000b:
			BattleScriptComponent battleScriptComponent = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					((BattleComponent)(((Entity)(((Entity)(battleScriptComponent)).Domain)).GetComponent<BattleComponent>())).Resume();
					((BattleScriptComponent)(battleScriptComponent)).TryStartNextRoundFromHalfTime();
					return;
				case 0:
					battleScriptComponent = ((Entity)(((Entity)(((Task)(task)).Agent<Unit>())).CurrentScene())).GetComponent<BattleScriptComponent>();
					((DecisionContext)(((BattleScriptComponent)(battleScriptComponent)).DecisionCtx)).SetHalfEnd();
					num = ((((BattleScriptComponent)(battleScriptComponent)).DecisionCtx.battleState != EBattleState.Fighting) ? 2 : 1);
					continue;
				case 2:
					((BattleComponent)(((Entity)(((Entity)(battleScriptComponent)).Domain)).GetComponent<BattleComponent>())).Pause();
					return;
				}
				break;
			}
			TraceRt.E0((239436247));
			goto IL_00d0;
		}
	}
}
