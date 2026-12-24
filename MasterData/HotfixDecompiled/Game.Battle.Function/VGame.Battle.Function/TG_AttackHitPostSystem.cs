namespace VGame.Battle.Function
{
	public static class TG_AttackHitPostSystem
	{
		public static void OnFireEvent(this TG_AttackHitPost self, Evt_AttackHitPost argv)
		{
			int num;
			if (TraceRt.On)
			{
				num = 6;
				goto IL_000b;
			}
			goto IL_00af;
			IL_00af:
			num = 1;
			goto IL_000b;
			IL_000b:
			TG_AttackHitPost tG_AttackHitPost3 = default;
			Unit unit2 = default;
			TG_AttackHitPost tG_AttackHitPost4 = default;
			Unit unit3 = default;
			TG_AttackHitPost tG_AttackHitPost = default;
			int num2 = default;
			while (true)
			{
				TG_AttackHitPost tG_AttackHitPost2;
				Unit unit;
				TG_AttackHitPost tG_AttackHitPost5;
				Unit unit4;
				TG_AttackHitPost tG_AttackHitPost6;
				int num3;
				switch (num)
				{
				case 5:
					tG_AttackHitPost2 = tG_AttackHitPost3;
					unit = unit2;
					TraceRt.WO((unit), (378080494));
					goto IL_010b;
				case 2:
					tG_AttackHitPost5 = tG_AttackHitPost4;
					unit4 = unit3;
					TraceRt.WO((unit4), (284670022));
					goto IL_0127;
				case 4:
					tG_AttackHitPost6 = tG_AttackHitPost;
					num3 = TraceRt.WI((num2), (ExprUtility.Add((-1179639280), (1401723943))));
					goto IL_0145;
				case 3:
					tG_AttackHitPost3.Attacker = unit2;
					tG_AttackHitPost5 = self;
					unit4 = argv.Defender;
					if (TraceRt.On)
					{
						unit3 = unit4;
						tG_AttackHitPost4 = tG_AttackHitPost5;
						num = 2;
						continue;
					}
					goto IL_0127;
				case 0:
					tG_AttackHitPost4.Defender = unit3;
					tG_AttackHitPost6 = self;
					num3 = (int)argv.AttackResult;
					if (TraceRt.On)
					{
						num2 = num3;
						tG_AttackHitPost = tG_AttackHitPost6;
						num = 4;
						continue;
					}
					goto IL_0145;
				case 1:
					tG_AttackHitPost2 = self;
					unit = argv.Attacker;
					if (TraceRt.On)
					{
						unit2 = unit;
						tG_AttackHitPost3 = tG_AttackHitPost2;
						num = 5;
						continue;
					}
					goto IL_010b;
				case 7:
					{
						tG_AttackHitPost.AttackResult = (EAttackResult)num2;
						((FlowOutput)(self.exec)).Call((default));
						return;
					}
					IL_0127:
					unit3 = unit4;
					tG_AttackHitPost4 = tG_AttackHitPost5;
					num = 0;
					continue;
					IL_010b:
					unit2 = unit;
					tG_AttackHitPost3 = tG_AttackHitPost2;
					num = 3;
					continue;
					IL_0145:
					num2 = num3;
					tG_AttackHitPost = tG_AttackHitPost6;
					num = 7;
					continue;
				}
				break;
			}
			TraceRt.E0((137652025));
			goto IL_00af;
		}
	}
}
