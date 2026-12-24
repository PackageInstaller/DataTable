namespace VGame.Function
{
	[Event(SceneType.Client)]
	public class Evt_RedDotPushedHandler : AEvent<Evt_RedDotPushed>
	{
		protected unsafe override void Run(Scene scene, Evt_RedDotPushed a)
		{
			int num = 0;
			List<int> list = default;
			int num2 = default;
			ActivityCenterComponent activityCenterComponent = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					ActivityCenterComponentSystem.StashPushedRedDots((List<int>)(list), (num2));
					return;
				case 3:
					activityCenterComponent = ((Entity)(scene)).ActivityCenterComp();
					num = ((activityCenterComponent != null) ? 1 : 2);
					continue;
				case 1:
					((ActivityCenterComponent)(activityCenterComponent)).ApplyPushedRedDots((List<int>)(list), (num2));
					return;
				}
				if (Evt_RedDotPushedHandler.TryGetActRedDot((List<ZoneRedPoint>)(a.RedPoints), out *(List<int>*)((UIntPtr)(&list)), out *(int*)((UIntPtr)(&num2))))
				{
					num = 3;
					continue;
				}
				return;
			}
		}

		private static bool TryGetActRedDot(List<ZoneRedPoint> redPoints, out List<int> actIds, out int flag)
		{
			int num = 11;
			int num2 = default;
			bool result = default;
			ZoneRedPoint zoneRedPoint = default;
			while (true)
			{
				switch (num)
				{
				case 7:
					return (byte)(0) != 0;
				case 8:
					if (num2 < redPoints.Count)
					{
						num = 2;
						break;
					}
					return result;
				case 5:
					result = (byte)(1) != 0;
					flag = ((ZoneRedPoint)(zoneRedPoint)).RedFlag;
					if (((ZoneRedPoint)(zoneRedPoint)).RedSysList != null)
					{
						num = 9;
						break;
					}
					goto IL_0062;
				default:
					actIds = null;
					flag = 0;
					num = ((redPoints == null) ? 7 : 4);
					break;
				case 6:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_011b;
				case 4:
					result = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_011b;
				case 10:
					if (((ZoneRedPoint)(zoneRedPoint)).RedPointId == 51)
					{
						num = 5;
						break;
					}
					goto IL_0062;
				case 9:
					if (((RepeatedField<int>)(((ZoneRedPoint)(zoneRedPoint)).RedSysList)).Count > 0)
					{
						num = 1;
						break;
					}
					goto IL_0062;
				case 1:
					if (actIds == null)
					{
						num = 0;
						break;
					}
					goto IL_00d9;
				case 2:
					zoneRedPoint = redPoints[num2];
					if (zoneRedPoint != null)
					{
						num = 10;
						break;
					}
					goto IL_0062;
				case 0:
					actIds = new List<int>(((RepeatedField<int>)(((ZoneRedPoint)(zoneRedPoint)).RedSysList)).Count);
					goto IL_00d9;
				case 3:
					{
						actIds.AddRange(((ZoneRedPoint)(zoneRedPoint)).RedSysList);
						goto IL_0062;
					}
					IL_0062:
					num = 6;
					break;
					IL_00d9:
					num = 3;
					break;
					IL_011b:
					num = 8;
					break;
				}
			}
		}
	}
}
