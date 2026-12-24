namespace VGame.YIUI.CultivationDaySettlement
{
	[FriendOf(typeof(YIUI_CultivationDaySettlementComponent))]
	public static class YIUI_CultivationDaySettlementComponentSystem
	{
		public static bool HasTeamDataChange(this YIUI_CultivationDaySettlementComponent self)
		{
			int num = 3;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((self.fansGrowth != 0) ? 1 : 2);
					break;
				case 6:
					if (self.reflectionCards != null)
					{
						num = 7;
						break;
					}
					goto IL_002e;
				case 5:
					return (byte)(1) != 0;
				case 2:
					num = ((self.ptGrowth != 0) ? 5 : 6);
					break;
				case 1:
					return (byte)(1) != 0;
				case 7:
					if (self.reflectionCards.Count != 0)
					{
						num = 0;
						break;
					}
					goto IL_002e;
				case 0:
					return (byte)(1) != 0;
				case 4:
					{
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
					IL_002e:
					num = 4;
					break;
				}
			}
		}
	}
}
