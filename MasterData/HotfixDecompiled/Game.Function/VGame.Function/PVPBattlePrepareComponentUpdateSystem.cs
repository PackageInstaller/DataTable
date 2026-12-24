namespace VGame.Function
{
	[FriendOf(typeof(PVPBattlePrepareComponent))]
	[FriendOf(typeof(PVPArenaComponent))]
	public class PVPBattlePrepareComponentUpdateSystem : UpdateSystem<PVPBattlePrepareComponent>
	{
		protected override void Update(PVPBattlePrepareComponent self)
		{
			int num = 13;
			object obj4 = default;
			int num4 = default;
			PVPArenaComponent pVPArenaComponent = default;
			object obj2 = default;
			long num8 = default;
			object obj7 = default;
			int num10 = default;
			int num9 = default;
			object obj6 = default;
			int num7 = default;
			while (true)
			{
				object obj3;
				int num3;
				int num5;
				object obj;
				int num2;
				switch (num)
				{
				case 3:
					obj3 = obj4;
					num3 = num4;
					num5 = -1;
					goto IL_0243;
				case 5:
					((PVPBattlePrepareComponent)(self)).TryEnterBattleWhenReady();
					return;
				case 10:
					pVPArenaComponent = ((Entity)(self)).GetParentOfType<PVPArenaComponent>();
					if (pVPArenaComponent == null)
					{
						obj2 = "[PVPPrepare] 倒计时结束但网络未恢复，取消进战斗 mode={0} phase={1}";
						num = 6;
					}
					else
					{
						obj2 = "[PVPPrepare] 倒计时结束但网络未恢复，取消进战斗 mode={0} phase={1}";
						num = 14;
					}
					break;
				case 14:
					obj = obj2;
					num2 = (int)((PVPArenaComponent)(pVPArenaComponent)).GameMode;
					goto IL_0216;
				case 0:
					((PVPBattlePrepareComponent)(self)).RoomStartRunning = (((byte)(0))) != 0;
					Log.LogInfo((string)("[PVPResume][Prepare] CountdownEnd now={0} end={1} overMs={2}"), (num8), (((PVPBattlePrepareComponent)(self)).RoomStartEndTime), (num8 - ((PVPBattlePrepareComponent)(self)).RoomStartEndTime));
					num = ((!((PVPBattlePrepareComponent)(self)).IsZoneConnected()) ? 10 : 4);
					break;
				case 6:
					obj = obj2;
					num2 = 0;
					goto IL_0216;
				case 8:
					((PVPBattlePrepareComponent)(self)).OnWaitFightDataTimeout();
					return;
				case 11:
					Log.LogWarning((string)(obj7), (EPVPGameMode)(num10), (num9));
					return;
				default:
					num8 = ((TimeInfo)(Singleton<TimeInfo>.Instance)).ClientNow();
					num = ((!((PVPBattlePrepareComponent)(self)).RoomStartRunning) ? 12 : 9);
					break;
				case 9:
					if (num8 >= ((PVPBattlePrepareComponent)(self)).RoomStartEndTime)
					{
						num = 0;
						break;
					}
					return;
				case 4:
					((PVPBattlePrepareComponent)(self)).TryEnterBattleWhenReady();
					return;
				case 2:
					num = ((num8 >= ((PVPBattlePrepareComponent)(self)).WaitFightDataDeadline) ? 8 : 5);
					break;
				case 7:
				{
					object obj5 = obj6;
					int num6 = num7;
					if (pVPArenaComponent == null)
					{
						num4 = num6;
						obj4 = obj5;
						num = 3;
					}
					else
					{
						num4 = num6;
						obj4 = obj5;
						num = 1;
					}
					break;
				}
				case 1:
					obj3 = obj4;
					num3 = num4;
					num5 = (int)pVPArenaComponent.CurrentPhase;
					goto IL_0243;
				case 12:
					{
						if (((PVPBattlePrepareComponent)(self)).WaitForFightData)
						{
							num = 2;
							break;
						}
						return;
					}
					IL_0243:
					num9 = num5;
					num10 = num3;
					obj7 = obj3;
					num = 11;
					break;
					IL_0216:
					num7 = num2;
					obj6 = obj;
					num = 7;
					break;
				}
			}
		}
	}
}
