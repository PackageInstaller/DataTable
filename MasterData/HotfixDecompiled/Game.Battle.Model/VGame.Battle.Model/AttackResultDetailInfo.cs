namespace VGame.Battle.Model
{
	public class AttackResultDetailInfo
	{
		public bool bChangeDef;

		public List<Unit> ChangeDefUnits = new List<Unit>();

		public cfg.skill.EAttackResult AttackResult;

		public List<cfg.Perform.EActionTag> ActionTag = new List<cfg.Perform.EActionTag>();

		public void Clear()
		{
			int num;
			if (TraceRt.On)
			{
				num = 6;
				goto IL_000b;
			}
			goto IL_00b7;
			IL_00b7:
			num = 5;
			goto IL_000b;
			IL_000b:
			int num2 = default;
			AttackResultDetailInfo attackResultDetailInfo = default;
			AttackResultDetailInfo attackResultDetailInfo2 = default;
			int num3 = default;
			List<Unit> list4 = default;
			List<cfg.Perform.EActionTag> list = default;
			while (true)
			{
				AttackResultDetailInfo attackResultDetailInfo4;
				int num5;
				AttackResultDetailInfo attackResultDetailInfo3;
				int num4;
				List<cfg.Perform.EActionTag> list2;
				List<Unit> list3;
				switch (num)
				{
				case 5:
					attackResultDetailInfo4 = this;
					num5 = 0;
					if (TraceRt.On)
					{
						num2 = num5;
						attackResultDetailInfo = attackResultDetailInfo4;
						num = 2;
						continue;
					}
					goto IL_0178;
				case 9:
					attackResultDetailInfo3 = attackResultDetailInfo2;
					num4 = TraceRt.WI((num3), (54285584));
					goto IL_01ac;
				case 7:
					list4.Clear();
					attackResultDetailInfo3 = this;
					num4 = 0;
					if (TraceRt.On)
					{
						num3 = num4;
						attackResultDetailInfo2 = attackResultDetailInfo3;
						num = 9;
						continue;
					}
					goto IL_01ac;
				case 1:
					attackResultDetailInfo2.AttackResult = (cfg.skill.EAttackResult)num3;
					list2 = ActionTag;
					if (TraceRt.On)
					{
						list = list2;
						num = 4;
						continue;
					}
					goto IL_01c8;
				case 2:
					attackResultDetailInfo4 = attackResultDetailInfo;
					num5 = TraceRt.WI((num2), (101026127));
					goto IL_0178;
				case 0:
					list3 = list4;
					TraceRt.WS((81799757));
					goto IL_0191;
				case 8:
					attackResultDetailInfo.bChangeDef = (byte)num2 != 0;
					list3 = ChangeDefUnits;
					if (TraceRt.On)
					{
						list4 = list3;
						num = 0;
						continue;
					}
					goto IL_0191;
				case 4:
					list2 = list;
					TraceRt.WS((ExprUtility.Xor((-321866060), (-406963825))));
					goto IL_01c8;
				case 3:
					{
						list.Clear();
						return;
					}
					IL_01ac:
					num3 = num4;
					attackResultDetailInfo2 = attackResultDetailInfo3;
					num = 1;
					continue;
					IL_0191:
					list4 = list3;
					num = 7;
					continue;
					IL_01c8:
					list = list2;
					num = 3;
					continue;
					IL_0178:
					num2 = num5;
					attackResultDetailInfo = attackResultDetailInfo4;
					num = 8;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Xor((2116138852), (1655018991))));
			goto IL_00b7;
		}
	}
}
