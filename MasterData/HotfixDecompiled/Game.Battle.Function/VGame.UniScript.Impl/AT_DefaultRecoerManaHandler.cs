namespace VGame.UniScript.Impl
{
	public class AT_DefaultRecoerManaHandler : ASimpleTaskHandler<AT_DefaultRecoerMana>
	{
		protected override void OnExecute(AT_DefaultRecoerMana task)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_000b;
			}
			goto IL_0081;
			IL_0081:
			num = 5;
			goto IL_000b;
			IL_000b:
			TeamEntity teamEntity = default;
			Unit unit = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					((TeamEntity)(teamEntity)).DefaultRecoverMana((Unit)(unit), (((byte)(0))) != 0);
					return;
				case 5:
					unit = ((Task)(task)).Agent<Unit>();
					if (unit != null)
					{
						num = 2;
						continue;
					}
					return;
				case 1:
					((Unit)(unit)).RecoverMana((task.overrideNum));
					return;
				case 4:
					num = (task.bOverride ? 1 : 3);
					continue;
				case 2:
					teamEntity = ((Entity)(unit)).GetRelativeEntity((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (((byte)(0))) != 0) as TeamEntity;
					if (teamEntity != null)
					{
						num = 4;
						continue;
					}
					return;
				}
				break;
			}
			TraceRt.E0((3333251));
			goto IL_0081;
		}
	}
}
