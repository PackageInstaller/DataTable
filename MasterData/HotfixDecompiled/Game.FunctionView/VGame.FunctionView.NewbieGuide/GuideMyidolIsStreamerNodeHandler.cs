namespace VGame.FunctionView.NewbieGuide
{
	public class GuideMyidolIsStreamerNodeHandler : AGuideBoolCondNodeHandler<GuideMyidolIsStreamerNode>
	{
		protected override bool Evaluate(GuideMyidolIsStreamerNode node)
		{
			int num = 4;
			PlayerComponent playerComponent = default;
			object obj2 = default;
			Scene scene = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 2:
					playerComponent = (PlayerComponent)obj2;
					num = ((playerComponent == null) ? 1 : 3);
					continue;
				case 0:
					obj = ((Entity)(scene)).PlayerComp();
					goto IL_009b;
				case 1:
					Log.Error((string)("[新手引导] GuideMyidolIsStreamerNodeHandler: PlayerComponent 不存在"));
					return (byte)(0) != 0;
				case 5:
					obj = null;
					goto IL_009b;
				case 3:
					{
						bool flag = ((PlayerComponent)(playerComponent)).IsStreamerAccount();
						Log.Info((string)(ZString.Format((string)("[新手引导] 主播账号判断节点：isStreamer:{0}"), ((flag ? ((byte)1) : ((byte)0))) != 0)));
						return flag;
					}
					IL_009b:
					obj2 = obj;
					num = 2;
					continue;
				}
				Scene scene2 = ((Node)(node)).ClientScene();
				if (scene2 == null)
				{
					scene = scene2;
					num = 5;
				}
				else
				{
					scene = scene2;
					num = 0;
				}
			}
		}
	}
}
