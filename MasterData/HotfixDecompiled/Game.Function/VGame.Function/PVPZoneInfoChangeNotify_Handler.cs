namespace VGame.Function
{
	[Event(SceneType.Client)]
	public class PVPZoneInfoChangeNotify_Handler : AEvent<Evt_ZoneInfoChangeNotify>
	{
		protected override void Run(Scene scene, Evt_ZoneInfoChangeNotify args)
		{
			int num = 0;
			PVPArenaComponent pVPArenaComponent = default;
			object obj3 = default;
			object obj = default;
			while (true)
			{
				object obj4;
				switch (num)
				{
				case 4:
					obj4 = null;
					goto IL_006b;
				default:
				{
					PVPArenaComponent pVPArenaComponent2 = ((Entity)(scene)).PVPArenaComp();
					if (pVPArenaComponent2 == null)
					{
						pVPArenaComponent = pVPArenaComponent2;
						num = 4;
					}
					else
					{
						pVPArenaComponent = pVPArenaComponent2;
						num = 2;
					}
					break;
				}
				case 2:
					obj4 = ((PVPArenaComponent)(pVPArenaComponent)).InviteComp();
					goto IL_006b;
				case 3:
					return;
				case 1:
				{
					object obj2 = obj3;
					if (obj2 == null)
					{
						obj = obj2;
						num = 3;
					}
					else
					{
						obj = obj2;
						num = 5;
					}
					break;
				}
				case 5:
					{
						((PVPInviteComponent)(obj)).HandleRoomNotify((ZoneRoomInfoMsg)(args.zoneRoomInfoMsg));
						return;
					}
					IL_006b:
					obj3 = obj4;
					num = 1;
					break;
				}
			}
		}
	}
}
