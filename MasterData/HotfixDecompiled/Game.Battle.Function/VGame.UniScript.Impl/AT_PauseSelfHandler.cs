namespace VGame.UniScript.Impl
{
	public class AT_PauseSelfHandler : ASimpleTaskHandler<AT_PauseSelf>
	{
		protected override void OnExecute(AT_PauseSelf task)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_001c;
			IL_001c:
			num = 1;
			goto IL_0008;
			IL_0008:
			Unit unit = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					unit = ((Task)(task)).Agent<Unit>();
					if (unit == ((Unit)(unit)).RootUnit)
					{
						goto IL_002c;
					}
					return;
				case 2:
					((TeamEntity)(((TeamComponent)(((Entity)(((Entity)(unit)).Domain)).GetComponent<TeamComponent>())).GetTeamByUnit((Unit)(unit)))).ChangeSkill_PauseSelf((Unit)(unit), ((task.bForce ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
				break;
				IL_002c:
				num = 2;
			}
			TraceRt.E0((267142383));
			goto IL_001c;
		}
	}
}
