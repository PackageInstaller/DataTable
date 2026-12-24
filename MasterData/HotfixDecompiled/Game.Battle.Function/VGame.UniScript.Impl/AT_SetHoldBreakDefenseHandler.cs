namespace VGame.UniScript.Impl
{
	public class AT_SetHoldBreakDefenseHandler : ASimpleTaskHandler<AT_SetHoldBreakDefense>
	{
		protected override void OnExecute(AT_SetHoldBreakDefense task)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0066;
			IL_0066:
			num = 0;
			goto IL_0008;
			IL_0008:
			TeamEntity teamEntity = default;
			Unit unit = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					((TeamEntity)(teamEntity)).SetHoldBreakDefense(((task.bValue ? ((byte)1) : ((byte)0))) != 0, ((task.bSettlement ? ((byte)1) : ((byte)0))) != 0, (Unit)(unit));
					return;
				case 0:
					unit = ((Task)(task)).Agent<Unit>();
					teamEntity = ((Entity)(((Unit)(unit)).RootUnit)).GetRelativeEntity((((byte)(1))) != 0, ((task.bEnemy ? ((byte)1) : ((byte)0))) != 0) as TeamEntity;
					if (teamEntity != null)
					{
						goto IL_005e;
					}
					return;
				}
				break;
				IL_005e:
				num = 2;
			}
			TraceRt.E0((0x51A7DC20 ^ 1077248199));
			goto IL_0066;
		}
	}
}
