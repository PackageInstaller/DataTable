namespace VGame.UniScript.Impl
{
	public class CT_CheckExecutantHandler : AConditionTaskHandler<CT_CheckExecutant>
	{
		protected override bool OnCheck(CT_CheckExecutant task)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_000b;
			}
			goto IL_00b7;
			IL_00b7:
			num = 0;
			goto IL_000b;
			IL_000b:
			Entity entity = default;
			while (true)
			{
				switch (num)
				{
				case 3:
				{
					TeamEntity teamEntity = ((Entity)(entity)).GetRelativeEntity((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (((byte)(0))) != 0) as TeamEntity;
					BattleScriptComponent battleScriptComponent = ((Entity)(((Entity)(entity)).Domain)).GetComponent<BattleScriptComponent>();
					return ((BattleScriptComponent)(battleScriptComponent)).GetCurExecutant() == ((BattleScriptComponent)(battleScriptComponent)).GetTeamIdx((TeamEntity)(teamEntity));
				}
				case 0:
					entity = ((Task)(task)).Agent<Entity>();
					num = ((entity == null) ? 1 : 3);
					continue;
				case 1:
					return (byte)(0) != 0;
				}
				break;
			}
			TraceRt.E0((56499372));
			goto IL_00b7;
		}
	}
}
