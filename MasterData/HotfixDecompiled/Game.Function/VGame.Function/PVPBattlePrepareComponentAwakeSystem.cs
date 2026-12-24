namespace VGame.Function
{
	[FriendOf(typeof(PVPBattlePrepareComponent))]
	[FriendOf(typeof(PVPArenaComponent))]
	public class PVPBattlePrepareComponentAwakeSystem : AwakeSystem<PVPBattlePrepareComponent>
	{
		protected override void Awake(PVPBattlePrepareComponent self)
		{
			int num = 3;
			PVPArenaComponent pVPArenaComponent = default;
			int num7 = default;
			int num5 = default;
			object obj3 = default;
			object obj = default;
			int num2 = default;
			int num3 = default;
			while (true)
			{
				int num8;
				object obj2;
				int num4;
				int num6;
				switch (num)
				{
				case 2:
					num8 = (int)((PVPArenaComponent)(pVPArenaComponent)).GameMode;
					goto IL_00f1;
				case 1:
					num8 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00f1;
				case 5:
				{
					EPVPGameMode ePVPGameMode = (EPVPGameMode)num7;
					((PVPBattlePrepareComponent)(self)).RoomStartRunning = (((byte)(1))) != 0;
					((PVPBattlePrepareComponent)(self)).RoomStartEndTime = (ExprUtility.Add((((TimeInfo)(Singleton<TimeInfo>.Instance)).ClientNow()), (10000)));
					if (pVPArenaComponent == null)
					{
						num5 = (int)ePVPGameMode;
						obj3 = "[PVPResume][Prepare] Awake mode={0} phase={1} startSec={2} now={3} end={4}";
						num = 0;
					}
					else
					{
						num5 = (int)ePVPGameMode;
						obj3 = "[PVPResume][Prepare] Awake mode={0} phase={1} startSec={2} now={3} end={4}";
						num = 4;
					}
					break;
				}
				case 0:
					obj2 = obj3;
					num4 = num5;
					num6 = -1;
					goto IL_011b;
				default:
					pVPArenaComponent = ((Entity)(self)).GetParentOfType<PVPArenaComponent>();
					num = ((pVPArenaComponent != null) ? 2 : 1);
					break;
				case 4:
					obj2 = obj3;
					num4 = num5;
					num6 = (int)pVPArenaComponent.CurrentPhase;
					goto IL_011b;
				case 6:
					{
						Log.LogInfo((string)(obj), (EPVPGameMode)(num2), (num3), (10), (((TimeInfo)(Singleton<TimeInfo>.Instance)).ClientNow()), (((PVPBattlePrepareComponent)(self)).RoomStartEndTime));
						return;
					}
					IL_00f1:
					num7 = num8;
					num = 5;
					break;
					IL_011b:
					num3 = num6;
					num2 = num4;
					obj = obj2;
					num = 6;
					break;
				}
			}
		}
	}
}
