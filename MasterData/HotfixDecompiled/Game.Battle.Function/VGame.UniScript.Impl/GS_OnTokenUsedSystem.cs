namespace VGame.UniScript.Impl
{
	public static class GS_OnTokenUsedSystem
	{
		public static void OnTokenCommon(this GS_OnTokenUsed self, Evt_TokenCommon argv)
		{
			int num;
			if (TraceRt.On)
			{
				num = 7;
				goto IL_000b;
			}
			goto IL_0060;
			IL_0060:
			num = 3;
			goto IL_000b;
			IL_000b:
			GS_OnTokenUsed gS_OnTokenUsed2 = default;
			Unit unit2 = default;
			int num2 = default;
			GS_OnTokenUsed gS_OnTokenUsed3 = default;
			while (true)
			{
				GS_OnTokenUsed gS_OnTokenUsed4;
				int num3;
				GS_OnTokenUsed gS_OnTokenUsed;
				Unit unit;
				switch (num)
				{
				case 8:
					gS_OnTokenUsed2.lastOwner = unit2;
					gS_OnTokenUsed4 = self;
					num3 = argv.Num;
					if (TraceRt.On)
					{
						num2 = num3;
						gS_OnTokenUsed3 = gS_OnTokenUsed4;
						num = 2;
						continue;
					}
					goto IL_01b1;
				case 1:
					gS_OnTokenUsed = self;
					unit = argv.Owner;
					if (TraceRt.On)
					{
						unit2 = unit;
						gS_OnTokenUsed2 = gS_OnTokenUsed;
						num = 5;
						continue;
					}
					goto IL_0195;
				case 2:
					gS_OnTokenUsed4 = gS_OnTokenUsed3;
					num3 = TraceRt.WI((num2), (ExprUtility.Add((878357910), (-751633737))));
					goto IL_01b1;
				case 5:
					gS_OnTokenUsed = gS_OnTokenUsed2;
					unit = unit2;
					TraceRt.WO((unit), (ExprUtility.Xor((-1367550902), (-1139560373))));
					goto IL_0195;
				case 6:
					gS_OnTokenUsed3.lastNum = num2;
					num = ((argv.Num <= 0) ? 9 : 0);
					continue;
				case 3:
					if (argv.Type != ((ValueInput<ETokenType>)(self.tokenType)).value)
					{
						return;
					}
					num = 4;
					continue;
				case 0:
					((FlowOutput)(self.enable)).Call((default));
					return;
				case 4:
					if (argv.pSkill == null)
					{
						return;
					}
					num = 1;
					continue;
				case 9:
					{
						((FlowOutput)(self.disable)).Call((default));
						return;
					}
					IL_01b1:
					num2 = num3;
					gS_OnTokenUsed3 = gS_OnTokenUsed4;
					num = 6;
					continue;
					IL_0195:
					unit2 = unit;
					gS_OnTokenUsed2 = gS_OnTokenUsed;
					num = 8;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Add((-124140486), (259572503))));
			goto IL_0060;
		}
	}
}
