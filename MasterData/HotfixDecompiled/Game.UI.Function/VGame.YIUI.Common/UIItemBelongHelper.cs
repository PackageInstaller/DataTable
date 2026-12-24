namespace VGame.YIUI.Common
{
	public static class UIItemBelongHelper
	{
		public static bool IsOpposite(BattleSkillItemBelong belong)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					return belong == (BattleSkillItemBelong)(4);
				case 2:
					return (byte)(1) != 0;
				}
				num = ((belong != (BattleSkillItemBelong)3) ? 1 : 2);
			}
		}

		public static BattleSkillItemBelong DetermineBattleSkillItemBelong(int logicId)
		{
			Scene scene = ((Scene)(YIUIComponent.ClientScene)).CurrentScene();
			TraceRt.ViewEnter((ExprUtility.Xor((-870971210), (-997265189))));
			BattleWorldSnapshot battleWorldSnapshot = BattleWorldView.Read((Scene)(scene));
			TraceRt.ViewExit();
			return UIItemBelongHelper.DetermineBattleSkillItemBelong((BattleWorldSnapshot)(battleWorldSnapshot), (logicId));
		}

		public static BattleSkillItemBelong DetermineBattleSkillItemBelong(BattleWorldSnapshot snapshot, int logicId)
		{
			if (snapshot == null || logicId == 0)
			{
				return (BattleSkillItemBelong)5;
			}
			int num = 2;
			ref BattleWorldUnit reference = default;
			int num5 = default;
			int num2 = default;
			int num3 = default;
			while (true)
			{
				int num4;
				switch (num)
				{
				case 1:
					reference = ref ((BattleWorldSnapshot)(snapshot)).UnitAt((num5));
					if (reference.TeamId != 0)
					{
						num4 = reference.TeamId;
						goto IL_00ee;
					}
					num = 5;
					break;
				default:
					num5 = ((BattleWorldSnapshot)(snapshot)).UnitIndexOf((logicId));
					if (num5 < ExprUtility.Multiply((-1691519837), (0)))
					{
						return (BattleSkillItemBelong)5;
					}
					num = 1;
					break;
				case 5:
					num4 = reference.Group;
					goto IL_00ee;
				case 0:
					num2 = num3;
					if (((BattleWorldSnapshot)(snapshot)).TeamIndexOf((num2)) < 0)
					{
						num = 3;
						break;
					}
					goto IL_00ca;
				case 3:
					num2 = 0;
					goto IL_00ca;
				case 4:
					{
						return UIItemBelongHelper.DetermineBattleSkillItemBelong((BattleWorldSnapshot)(snapshot), (logicId), (num2), (((BattleWorldSnapshot)(snapshot)).MyTeamId));
					}
					IL_00ee:
					num3 = num4;
					num = 0;
					break;
					IL_00ca:
					num = 4;
					break;
				}
			}
		}

		public static BattleSkillItemBelong DetermineBattleSkillItemBelong(BattleWorldSnapshot snapshot, int logicId, int teamId, int myTeamId)
		{
			if (snapshot != null && logicId != 0)
			{
				int num = 5;
				int num4 = default;
				int num2 = default;
				while (true)
				{
					int num3;
					switch (num)
					{
					case 4:
						num3 = 0;
						goto IL_0113;
					case 1:
						return (BattleSkillItemBelong)ExprUtility.Xor((-2097817526), (-2097817525));
					case 3:
						num3 = ((((BattleWorldSnapshot)(snapshot)).UnitAt((num4)).MemberIndex == ExprUtility.Multiply((-1691519837), (0))) ? 1 : 0);
						goto IL_0113;
					default:
						num4 = ((BattleWorldSnapshot)(snapshot)).UnitIndexOf((logicId));
						num = ((num4 >= ExprUtility.Multiply((-1691519837), (0))) ? 3 : 4);
						break;
					case 2:
						return (BattleSkillItemBelong)(4);
					case 0:
						{
							bool flag = (byte)num2 != 0;
							if (teamId == myTeamId)
							{
								if (!flag)
								{
									return (BattleSkillItemBelong)2;
								}
								num = 1;
							}
							else
							{
								if (flag)
								{
									return (BattleSkillItemBelong)3;
								}
								num = 2;
							}
							break;
						}
						IL_0113:
						num2 = num3;
						num = 0;
						break;
					}
				}
			}
			return (BattleSkillItemBelong)5;
		}
	}
}
