namespace VGame.YIUI.BattleTeamEditor
{
	public static class BattleTeamEditorPvp
	{
		public static bool IsPvpBattle()
		{
			int num = 2;
			BattleStateComponent battleStateComponent = default;
			PVPArenaComponent pVPArenaComponent2 = default;
			int num3 = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 5:
					num2 = (((BattleStateComponent)(battleStateComponent)).IsPvp() ? 1 : 0);
					goto IL_00d9;
				case 3:
					return ((PVPArenaComponent)(pVPArenaComponent2)).IsPVPBattle();
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
				{
					BattleStateComponent battleStateComponent2 = BattleAPI.GetCurrentBattleState((Scene)(YIUIComponent.ClientScene));
					if (battleStateComponent2 == null)
					{
						battleStateComponent = battleStateComponent2;
						num = 1;
					}
					else
					{
						battleStateComponent = battleStateComponent2;
						num = 5;
					}
					break;
				}
				case 6:
				{
					PVPArenaComponent pVPArenaComponent = ((Entity)(YIUIComponent.ClientScene)).PVPArenaComp();
					if (pVPArenaComponent == null)
					{
						pVPArenaComponent2 = pVPArenaComponent;
						num = 0;
					}
					else
					{
						pVPArenaComponent2 = pVPArenaComponent;
						num = 3;
					}
					break;
				}
				case 7:
					num = ((num3 != 0) ? 4 : 6);
					break;
				case 1:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00d9;
				case 4:
					{
						return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					}
					IL_00d9:
					num3 = num2;
					num = 7;
					break;
				}
			}
		}
	}
}
