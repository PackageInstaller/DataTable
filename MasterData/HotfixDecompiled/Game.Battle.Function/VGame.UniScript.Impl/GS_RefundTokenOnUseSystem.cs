namespace VGame.UniScript.Impl
{
	public static class GS_RefundTokenOnUseSystem
	{
		public unsafe static void OnTokenCommon(this GS_RefundTokenOnUse self, Evt_TokenCommon argv)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_000c;
			}
			goto IL_0206;
			IL_0206:
			num = 7;
			goto IL_000c;
			IL_000c:
			Unit unit = default;
			GS_RefundTokenOnUse gS_RefundTokenOnUse2 = default;
			int num3 = default;
			VGame.Battle.Model.BuffGraph buffGraph = default;
			int num2 = default;
			GS_RefundTokenOnUse gS_RefundTokenOnUse = default;
			PassiveSkillInstance passiveSkillInstance = default;
			object obj = default;
			BuffViewComponent buffViewComponent = default;
			while (true)
			{
				GS_RefundTokenOnUse gS_RefundTokenOnUse3;
				Unit unit2;
				object obj2;
				GS_RefundTokenOnUse gS_RefundTokenOnUse4;
				int num4;
				switch (num)
				{
				case 10:
					gS_RefundTokenOnUse3 = self;
					unit2 = argv.Owner;
					if (TraceRt.On)
					{
						unit = unit2;
						gS_RefundTokenOnUse2 = gS_RefundTokenOnUse3;
						num = 14;
						continue;
					}
					goto IL_02ea;
				case 6:
				{
					FP fP = ((ExprUtility.Negate((argv.Num)))) * (((ValueInput<FP>)(self.refundRatio)).value);
					num3 = ((FP*)((nint)(&fP)))->AsInt();
					if (num3 <= ExprUtility.Multiply((-1691519837), (0)))
					{
						return;
					}
					num = 15;
					continue;
				}
				case 11:
					obj2 = buffGraph.buff.ownerSkill;
					goto IL_02cc;
				case 4:
					if (argv.pSkill == null)
					{
						return;
					}
					num = 5;
					continue;
				case 5:
					if (argv.Num < 0)
					{
						num = 3;
						continue;
					}
					return;
				case 3:
					if (argv.Owner == null)
					{
						return;
					}
					num = 0;
					continue;
				case 14:
					gS_RefundTokenOnUse3 = gS_RefundTokenOnUse2;
					unit2 = unit;
					TraceRt.WO((unit2), (209256793));
					goto IL_02ea;
				case 9:
					gS_RefundTokenOnUse2.lastOwner = unit;
					gS_RefundTokenOnUse4 = self;
					num4 = num3;
					if (TraceRt.On)
					{
						num2 = num4;
						gS_RefundTokenOnUse = gS_RefundTokenOnUse4;
						num = 8;
						continue;
					}
					goto IL_030a;
				case 8:
					gS_RefundTokenOnUse4 = gS_RefundTokenOnUse;
					num4 = TraceRt.WI((num2), (272568765));
					goto IL_030a;
				case 0:
					buffGraph = ((Node)(self)).rootGraph as VGame.Battle.Model.BuffGraph;
					if (buffGraph != null)
					{
						num = 11;
						continue;
					}
					obj2 = null;
					goto IL_02cc;
				case 7:
					if (argv.Type != ((ValueInput<ETokenType>)(self.tokenType)).value)
					{
						return;
					}
					num = 4;
					continue;
				case 1:
					passiveSkillInstance = (PassiveSkillInstance)obj;
					if (passiveSkillInstance != null)
					{
						num = 12;
						continue;
					}
					return;
				case 15:
					buffViewComponent = ((Entity)(argv.Owner)).GetComponent<BuffViewComponent>();
					if (buffViewComponent != null)
					{
						num = 10;
						continue;
					}
					return;
				case 12:
				{
					Entity entity = ((PassiveSkillInstance)(passiveSkillInstance)).GetOwner();
					if (!NumericComponentSystem.GetSkillRandResult((buffGraph.buff.buffConfigId), (buffGraph.buff.level), (ExprUtility.Multiply((-1691519837), (0))), (((ValueInput<FP>)(self.randNum)).value), (Entity)(entity), (string)(BattleTestSession.RandomSite((Node)(self)))))
					{
						return;
					}
					num = 6;
					continue;
				}
				case 13:
					{
						gS_RefundTokenOnUse.lastRefundNum = num2;
						Log.Info((string)(ZString.Format((string)("[Token回复]type={0} 消耗={1} 回复={2} ratio={3}"), (ETokenType)((int)argv.Type), (-argv.Num), (num3), (((ValueInput<FP>)(self.refundRatio)).value))));
						((BuffViewComponent)(buffViewComponent)).ModifyToken((ETokenType)((int)argv.Type), (num3), (PassiveSkillInstance)(passiveSkillInstance));
						((FlowOutput)(self.refunded)).Call((default));
						return;
					}
					IL_02ea:
					unit = unit2;
					gS_RefundTokenOnUse2 = gS_RefundTokenOnUse3;
					num = 9;
					continue;
					IL_02cc:
					obj = obj2;
					num = 1;
					continue;
					IL_030a:
					num2 = num4;
					gS_RefundTokenOnUse = gS_RefundTokenOnUse4;
					num = 13;
					continue;
				}
				break;
			}
			TraceRt.E0((0x1CC6FD88 ^ 502570119));
			goto IL_0206;
		}
	}
}
