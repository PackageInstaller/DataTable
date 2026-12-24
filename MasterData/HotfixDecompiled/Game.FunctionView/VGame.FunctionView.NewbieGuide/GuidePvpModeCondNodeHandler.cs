namespace VGame.FunctionView.NewbieGuide
{
	public class GuidePvpModeCondNodeHandler : AGuideBoolCondNodeHandler<GuidePvpModeCondNode>
	{
		protected override bool Evaluate(GuidePvpModeCondNode node)
		{
			int num = 9;
			Scene scene2 = default;
			PVPArenaComponent pVPArenaComponent = default;
			PVPInviteComponent pVPInviteComponent = default;
			object obj = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				default:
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
				case 8:
				{
					PVPInviteComponent pVPInviteComponent2 = ((PVPArenaComponent)(pVPArenaComponent)).InviteComp();
					if (pVPInviteComponent2 == null)
					{
						pVPInviteComponent = pVPInviteComponent2;
						num = 0;
					}
					else
					{
						pVPInviteComponent = pVPInviteComponent2;
						num = 2;
					}
					break;
				}
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 6:
					if (((PVPArenaComponent)(pVPArenaComponent)).GameMode != node.RequiredMode)
					{
						goto IL_0050;
					}
					num = 3;
					break;
				case 7:
					obj2 = null;
					goto IL_0125;
				case 5:
					obj2 = ((Entity)(scene2)).PVPArenaComp();
					goto IL_0125;
				case 4:
					pVPArenaComponent = (PVPArenaComponent)obj;
					if (pVPArenaComponent != null)
					{
						num = 6;
						break;
					}
					goto IL_0050;
				case 10:
					return (byte)(1) != 0;
				case 3:
					num = ((!node.RequireOwner) ? 10 : 8);
					break;
				case 1:
					return (byte)(0) != 0;
				case 2:
					{
						return ((PVPInviteComponent)(pVPInviteComponent)).IsOwner;
					}
					IL_0125:
					obj = obj2;
					num = 4;
					break;
					IL_0050:
					num = 1;
					break;
				}
			}
		}
	}
}
