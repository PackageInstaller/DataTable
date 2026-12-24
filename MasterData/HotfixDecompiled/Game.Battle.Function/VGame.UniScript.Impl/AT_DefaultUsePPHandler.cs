namespace VGame.UniScript.Impl
{
	public class AT_DefaultUsePPHandler : ASimpleTaskHandler<AT_DefaultUsePP>
	{
		protected override void OnExecute(AT_DefaultUsePP task)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_002b;
			IL_002b:
			num = 2;
			goto IL_0008;
			IL_0008:
			TeamEntity teamEntity2 = default;
			Unit unit = default;
			TeamEntity teamEntity3 = default;
			Entity entity = default;
			while (true)
			{
				TeamEntity teamEntity;
				object obj;
				switch (num)
				{
				case 3:
					((TeamEntity)(teamEntity2)).DefaultUsePP((Unit)(unit), ((task.bOverride ? ((byte)1) : ((byte)0))) != 0, (task.overrideNum));
					return;
				case 5:
					teamEntity3 = ((Entity)(entity)).GetRelativeEntity((((byte)(1))) != 0, (((byte)(0))) != 0) as TeamEntity;
					if (teamEntity3 != null)
					{
						num = 0;
						continue;
					}
					return;
				case 0:
					teamEntity = teamEntity3;
					obj = entity as Unit;
					if (obj == null)
					{
						unit = (Unit)obj;
						teamEntity2 = teamEntity;
						num = 4;
						continue;
					}
					goto IL_0125;
				case 2:
					entity = ((Task)(task)).Agent<Entity>();
					if (entity != null)
					{
						num = 5;
						continue;
					}
					return;
				case 4:
					{
						teamEntity = teamEntity2;
						obj = ((Entity)(entity)).GetRelativeEntity((((byte)(0))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0) as Unit;
						goto IL_0125;
					}
					IL_0125:
					unit = (Unit)obj;
					teamEntity2 = teamEntity;
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((88026213));
			goto IL_002b;
		}
	}
}
