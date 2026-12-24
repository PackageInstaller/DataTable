namespace VGame.Function
{
	[Event(SceneType.Client)]
	public class PVPAbortBackToLobbyHandler : AEvent<Evt_RequestBackToLobby>
	{
		protected override void Run(Scene scene, Evt_RequestBackToLobby evt)
		{
			int num = 4;
			PVPArenaComponent pVPArenaComponent = default;
			object obj2 = default;
			PVPInviteComponent pVPInviteComponent2 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 2:
					pVPArenaComponent = (PVPArenaComponent)obj2;
					if (pVPArenaComponent != null)
					{
						num = 7;
						break;
					}
					goto IL_0064;
				case 0:
					((PVPInviteComponent)(pVPInviteComponent2)).QuitRoomOnAbort();
					goto case 1;
				case 6:
					((PVPArenaComponent)(pVPArenaComponent)).ExitArena();
					goto IL_0064;
				case 5:
					obj = ((Entity)(scene)).PVPArenaComp();
					goto IL_00b6;
				case 1:
					num = 6;
					break;
				default:
					if (evt.skipPvpCleanup)
					{
						obj = null;
						goto IL_00b6;
					}
					num = 5;
					break;
				case 7:
				{
					((PVPArenaComponent)(pVPArenaComponent)).TryReportAbandonedBattle();
					PVPInviteComponent pVPInviteComponent = ((Entity)(pVPArenaComponent)).GetComponent<PVPInviteComponent>();
					if (pVPInviteComponent == null)
					{
						pVPInviteComponent2 = pVPInviteComponent;
						num = 1;
					}
					else
					{
						pVPInviteComponent2 = pVPInviteComponent;
						num = 0;
					}
					break;
				}
				case 3:
					{
						((ETTask)(SceneChangeHelper.GotoLobbyAsync((Scene)(scene), (ESystemDomainType)(1), (string)(""), (Func<ETTask>)(null)))).Coroutine();
						return;
					}
					IL_0064:
					num = 3;
					break;
					IL_00b6:
					obj2 = obj;
					num = 2;
					break;
				}
			}
		}
	}
}
