namespace VGame.Battle.Model
{
	public static class BattleTraceNumericOwner
	{
		[LogTrackIgnore]
		public static long Key(Entity owner)
		{
			int num = 4;
			Unit unit = default;
			TeamEntity teamEntity = default;
			while (true)
			{
				switch (num)
				{
				default:
					unit = owner as Unit;
					if (unit != null)
					{
						num = 3;
						break;
					}
					goto IL_00b1;
				case 3:
					if (((Unit)(unit)).LogicId != 0)
					{
						num = 0;
						break;
					}
					goto IL_00b1;
				case 0:
					return ExprUtility.Or((-1777630766 ^ -9010057660333325870L), ((uint)((Unit)(unit)).LogicId));
				case 2:
					return 0 | (uint)((TeamEntity)(teamEntity)).TeamId;
				case 5:
					teamEntity = owner as TeamEntity;
					num = ((teamEntity != null) ? 2 : 1);
					break;
				case 1:
					{
						return 0;
					}
					IL_00b1:
					num = 5;
					break;
				}
			}
		}
	}
}
