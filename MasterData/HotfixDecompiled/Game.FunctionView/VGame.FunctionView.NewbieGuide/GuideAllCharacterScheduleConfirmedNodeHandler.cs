namespace VGame.FunctionView.NewbieGuide
{
	public class GuideAllCharacterScheduleConfirmedNodeHandler : AGuideBoolCondNodeHandler<GuideAllCharacterScheduleConfirmedNode>
	{
		protected override bool Evaluate(GuideAllCharacterScheduleConfirmedNode node)
		{
			int num = 0;
			CultivationScheduleComponent cultivationScheduleComponent = default;
			object obj2 = default;
			Scene scene = default;
			CultivationComponent cultivationComponent2 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 2:
					cultivationScheduleComponent = (CultivationScheduleComponent)obj2;
					num = ((cultivationScheduleComponent == null) ? 6 : 4);
					break;
				default:
				{
					Scene scene2 = ((Node)(node)).ClientScene();
					if (scene2 == null)
					{
						scene = scene2;
						num = 1;
					}
					else
					{
						scene = scene2;
						num = 5;
					}
					break;
				}
				case 3:
					obj = ((CultivationComponent)(cultivationComponent2)).ScheduleComp();
					goto IL_00d7;
				case 5:
				{
					CultivationComponent cultivationComponent = ((Entity)(scene)).CultivationComp();
					if (cultivationComponent == null)
					{
						cultivationComponent2 = cultivationComponent;
						num = 7;
					}
					else
					{
						cultivationComponent2 = cultivationComponent;
						num = 3;
					}
					break;
				}
				case 1:
					obj = null;
					goto IL_00d7;
				case 7:
					obj = null;
					goto IL_00d7;
				case 6:
					Log.Error((string)("[新手引导] GuideAllCharacterScheduleConfirmedNodeHandler: CultivationScheduleComponent 不存在"));
					return (byte)(0) != 0;
				case 4:
					{
						bool flag = ((CultivationScheduleComponent)(cultivationScheduleComponent)).IsAllCharacterScheduleConfirmed();
						Log.Info((string)(ZString.Format((string)("[新手引导] 全部角色已确认安排节点：allConfirmed:{0}"), ((flag ? ((byte)1) : ((byte)0))) != 0)));
						return flag;
					}
					IL_00d7:
					obj2 = obj;
					num = 2;
					break;
				}
			}
		}
	}
}
