namespace VGame.UniScript.Impl
{
	public class AT_InputKeyToSelfTeamHandler : ASimpleTaskHandler<AT_InputKeyToSelfTeam>
	{
		protected override void OnExecute(AT_InputKeyToSelfTeam task)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_000b;
			}
			goto IL_002f;
			IL_002f:
			num = 1;
			goto IL_000b;
			IL_000b:
			BattleScriptComponent battleScriptComponent = default;
			TeamEntity teamEntity = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					((BattleScriptComponent)(battleScriptComponent)).KeyInput((EInputKey)((int)task.vKey), (((byte)(1))) != 0, (TeamEntity)(teamEntity), (((byte)(1))) != 0, (((byte)(0))) != 0);
					return;
				case 1:
				{
					Unit unit = ((Task)(task)).Agent<Unit>();
					battleScriptComponent = ((Entity)(((Entity)(unit)).CurrentScene())).GetComponent<BattleScriptComponent>();
					teamEntity = ((BattleScriptComponent)(battleScriptComponent)).GetTeam((Unit)(unit));
					if (teamEntity != null)
					{
						goto IL_001f;
					}
					return;
				}
				}
				break;
				IL_001f:
				num = 0;
			}
			TraceRt.E0((401740783));
			goto IL_002f;
		}
	}
}
