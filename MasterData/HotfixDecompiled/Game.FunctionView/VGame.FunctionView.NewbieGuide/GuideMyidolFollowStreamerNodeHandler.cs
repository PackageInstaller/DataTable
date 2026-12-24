namespace VGame.FunctionView.NewbieGuide
{
	public class GuideMyidolFollowStreamerNodeHandler : AGuideBoolCondNodeHandler<GuideMyidolFollowStreamerNode>
	{
		protected override bool Evaluate(GuideMyidolFollowStreamerNode node)
		{
			int num = 3;
			MyIdolComponent myIdolComponent = default;
			object obj = default;
			Scene scene2 = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 0:
					return ((((MyIdolComponent)(myIdolComponent)).GetFollowIdols().Count < node.FollowStreamerCount) ? 1 : 0) == 0;
				default:
					num = ((node.FollowStreamerCount < 0) ? 2 : 4);
					break;
				case 2:
					return (byte)(0) != 0;
				case 7:
					obj2 = null;
					goto IL_00ea;
				case 1:
					myIdolComponent = (MyIdolComponent)obj;
					num = ((myIdolComponent != null) ? 0 : 6);
					break;
				case 5:
					obj2 = ((Entity)(scene2)).MyIdolComp();
					goto IL_00ea;
				case 4:
				{
					Scene scene = ((Node)(node)).ClientScene();
					if (scene == null)
					{
						scene2 = scene;
						num = 7;
					}
					else
					{
						scene2 = scene;
						num = 5;
					}
					break;
				}
				case 6:
					{
						return (byte)(0) != 0;
					}
					IL_00ea:
					obj = obj2;
					num = 1;
					break;
				}
			}
		}
	}
}
