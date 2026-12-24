namespace VGame.FunctionView.NewbieGuide
{
	public class GuideScheduleCondNodeHandler : AGuideBoolCondNodeHandler<GuideScheduleCondNode>
	{
		protected override bool Evaluate(GuideScheduleCondNode node)
		{
			int num = 3;
			Scene scene = default;
			CultivationComponent cultivationComponent = default;
			object obj2 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 9:
					return (byte)(0) != 0;
				case 1:
					if (node.ScheduleStages.Count > 0)
					{
						num = 2;
						continue;
					}
					goto IL_0139;
				case 8:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 12:
					obj = ((Entity)(scene)).CultivationComp();
					goto IL_01cd;
				case 4:
					if (node.ScheduleIds.Count > ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 6;
						continue;
					}
					goto IL_0192;
				case 6:
					if (!node.ScheduleIds.Contains(((CultivationComponent)(cultivationComponent)).GetScheduleID()))
					{
						num = 8;
						continue;
					}
					goto IL_0192;
				case 11:
					if (node.ScheduleIds != null)
					{
						num = 4;
						continue;
					}
					goto IL_0192;
				case 10:
					return (byte)(0) != 0;
				case 5:
					cultivationComponent = (CultivationComponent)obj2;
					num = ((cultivationComponent != null) ? 11 : 9);
					continue;
				case 2:
					if (!node.ScheduleStages.Contains((int)((CultivationComponent)(cultivationComponent)).GetScheduleStage()))
					{
						num = 10;
						continue;
					}
					goto IL_0139;
				case 0:
					obj = null;
					goto IL_01cd;
				case 7:
					if (node.ScheduleStages != null)
					{
						num = 1;
						continue;
					}
					goto IL_0139;
				case 13:
					{
						return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					}
					IL_01cd:
					obj2 = obj;
					num = 5;
					continue;
					IL_0139:
					num = 13;
					continue;
					IL_0192:
					num = 7;
					continue;
				}
				Scene scene2 = ((Node)(node)).ClientScene();
				if (scene2 == null)
				{
					scene = scene2;
					num = 0;
				}
				else
				{
					scene = scene2;
					num = 12;
				}
			}
		}
	}
}
