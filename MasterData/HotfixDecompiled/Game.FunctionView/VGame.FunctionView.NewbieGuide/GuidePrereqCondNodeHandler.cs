namespace VGame.FunctionView.NewbieGuide
{
	public class GuidePrereqCondNodeHandler : AGuideBoolCondNodeHandler<GuidePrereqCondNode>
	{
		protected override bool Evaluate(GuidePrereqCondNode node)
		{
			int num = 6;
			NewbieGuideComponent newbieGuideComponent = default;
			Scene scene2 = default;
			object obj2 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 2:
					return ((NewbieGuideComponent)(newbieGuideComponent)).GetNewbieGuideComplete((node.PrereqGuideId));
				case 3:
				{
					Scene scene = ((Node)(node)).ClientScene();
					if (scene == null)
					{
						scene2 = scene;
						num = 4;
					}
					else
					{
						scene2 = scene;
						num = 5;
					}
					break;
				}
				case 7:
					newbieGuideComponent = (NewbieGuideComponent)obj2;
					num = ((newbieGuideComponent == null) ? 0 : 2);
					break;
				case 5:
					obj = ((Entity)(scene2)).GetComponent<NewbieGuideComponent>();
					goto IL_00d6;
				case 4:
					obj = null;
					goto IL_00d6;
				default:
					num = ((node.PrereqGuideId <= ExprUtility.Multiply((-1691519837), (0))) ? 1 : 3);
					break;
				case 1:
					return (byte)(0) != 0;
				case 0:
					{
						return (byte)(0) != 0;
					}
					IL_00d6:
					obj2 = obj;
					num = 7;
					break;
				}
			}
		}
	}
}
