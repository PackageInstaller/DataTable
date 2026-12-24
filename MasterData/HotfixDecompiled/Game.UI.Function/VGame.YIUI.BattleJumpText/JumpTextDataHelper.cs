namespace VGame.YIUI.BattleJumpText
{
	public class JumpTextDataHelper
	{
		public static BuffSource GetBuffSource(EPSkillSourceType type, int group, BattleWorldSnapshot snapshot)
		{
			int num = 2;
			bool flag = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (type != (EPSkillSourceType)9)
					{
						if (snapshot != null)
						{
							num = 8;
							break;
						}
						goto IL_0063;
					}
					return (BuffSource)5;
				case 4:
					if (type != (EPSkillSourceType)(1))
					{
						num = 7;
						break;
					}
					goto IL_006b;
				case 3:
					return (BuffSource)(1);
				case 5:
					return (BuffSource)(4);
				case 6:
					flag = ((BattleWorldSnapshot)(snapshot)).MyTeamId == group;
					if (type == (EPSkillSourceType)(10))
					{
						if (flag)
						{
							return (BuffSource)3;
						}
						num = 5;
					}
					else
					{
						num = 4;
					}
					break;
				case 8:
					if (((BattleWorldSnapshot)(snapshot)).MyTeamId != 0)
					{
						num = 6;
						break;
					}
					goto IL_0063;
				case 7:
					if (type != (EPSkillSourceType)3)
					{
						num = 1;
						break;
					}
					goto IL_006b;
				case 0:
					return (BuffSource)(0);
				case 1:
					{
						return (BuffSource)(0);
					}
					IL_006b:
					if (flag)
					{
						num = 3;
						break;
					}
					return (BuffSource)2;
					IL_0063:
					num = 0;
					break;
				}
			}
		}
	}
}
