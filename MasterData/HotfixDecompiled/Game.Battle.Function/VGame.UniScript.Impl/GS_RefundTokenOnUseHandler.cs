namespace VGame.UniScript.Impl
{
	public class GS_RefundTokenOnUseHandler : AFlowNodeHandler<GS_RefundTokenOnUse>
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass0_0
		{
			public GS_RefundTokenOnUse self;

			internal Unit <RegisterPorts>b__0()
			{
				return self.lastOwner;
			}

			internal int <RegisterPorts>b__1()
			{
				return self.lastRefundNum;
			}
		}

		public override void RegisterPorts(GS_RefundTokenOnUse self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 6;
				goto IL_000b;
			}
			goto IL_0121;
			IL_0121:
			num = 8;
			goto IL_000b;
			IL_000b:
			GS_RefundTokenOnUse gS_RefundTokenOnUse6 = default;
			ValueInput<FP> valueInput4 = default;
			GS_RefundTokenOnUse gS_RefundTokenOnUse4 = default;
			ValueInput<ETokenType> valueInput2 = default;
			<>c__DisplayClass0_0 obj = default;
			GS_RefundTokenOnUse gS_RefundTokenOnUse = default;
			FlowOutput flowOutput = default;
			ValueInput<FP> valueInput = default;
			GS_RefundTokenOnUse gS_RefundTokenOnUse2 = default;
			while (true)
			{
				GS_RefundTokenOnUse gS_RefundTokenOnUse5;
				ValueInput<FP> valueInput3;
				GS_RefundTokenOnUse gS_RefundTokenOnUse8;
				ValueInput<ETokenType> valueInput6;
				GS_RefundTokenOnUse gS_RefundTokenOnUse3;
				FlowOutput flowOutput2;
				GS_RefundTokenOnUse gS_RefundTokenOnUse7;
				ValueInput<FP> valueInput5;
				switch (num)
				{
				case 4:
					gS_RefundTokenOnUse5 = gS_RefundTokenOnUse6;
					valueInput3 = valueInput4;
					TraceRt.WO((valueInput3), (0x7810839B ^ 1768062595));
					goto IL_026d;
				case 0:
					gS_RefundTokenOnUse4.tokenType = valueInput2;
					gS_RefundTokenOnUse5 = obj.self;
					valueInput3 = ((FlowNode)(obj.self)).AddValueInput<FP>((string)("概率"), (string)("RandNum"));
					if (TraceRt.On)
					{
						valueInput4 = valueInput3;
						gS_RefundTokenOnUse6 = gS_RefundTokenOnUse5;
						num = 4;
						continue;
					}
					goto IL_026d;
				case 8:
					obj = new <>c__DisplayClass0_0();
					obj.self = self;
					gS_RefundTokenOnUse8 = obj.self;
					valueInput6 = ((FlowNode)(obj.self)).AddValueInput<ETokenType>((string)("Token类型"), (string)("Type"));
					if (TraceRt.On)
					{
						valueInput2 = valueInput6;
						gS_RefundTokenOnUse4 = gS_RefundTokenOnUse8;
						num = 1;
						continue;
					}
					goto IL_0251;
				case 1:
					gS_RefundTokenOnUse8 = gS_RefundTokenOnUse4;
					valueInput6 = valueInput2;
					TraceRt.WO((valueInput6), (214641919));
					goto IL_0251;
				case 7:
					gS_RefundTokenOnUse3 = gS_RefundTokenOnUse;
					flowOutput2 = flowOutput;
					TraceRt.WO((flowOutput2), (487571323));
					goto IL_02a9;
				case 5:
					gS_RefundTokenOnUse6.randNum = valueInput4;
					((ValueInput)(obj.self.randNum)).defaultValue = (FP.One);
					((ValueInput)(obj.self.randNum)).serializedValue = (FP.One);
					gS_RefundTokenOnUse7 = obj.self;
					valueInput5 = ((FlowNode)(obj.self)).AddValueInput<FP>((string)("回复系数"), (string)("RefundRatio"));
					if (TraceRt.On)
					{
						valueInput = valueInput5;
						gS_RefundTokenOnUse2 = gS_RefundTokenOnUse7;
						num = 9;
						continue;
					}
					goto IL_028b;
				case 9:
					gS_RefundTokenOnUse7 = gS_RefundTokenOnUse2;
					valueInput5 = valueInput;
					TraceRt.WO((valueInput5), (83993810));
					goto IL_028b;
				case 2:
					gS_RefundTokenOnUse2.refundRatio = valueInput;
					((ValueInput)(obj.self.refundRatio)).defaultValue = (FP.One);
					((ValueInput)(obj.self.refundRatio)).serializedValue = (FP.One);
					gS_RefundTokenOnUse3 = obj.self;
					flowOutput2 = ((FlowNode)(obj.self)).AddFlowOutput((string)("回复成功"), (string)("Refunded"));
					if (TraceRt.On)
					{
						flowOutput = flowOutput2;
						gS_RefundTokenOnUse = gS_RefundTokenOnUse3;
						num = 7;
						continue;
					}
					goto IL_02a9;
				case 3:
					{
						gS_RefundTokenOnUse.refunded = flowOutput;
						((FlowNode)(obj.self)).AddValueOutput((string)("回复目标"), (string)("Owner"), (ValueHandler<Unit>)(new ValueHandler<Unit>(obj.<RegisterPorts>b__0)));
						((FlowNode)(obj.self)).AddValueOutput((string)("回复数量"), (string)("Num"), (ValueHandler<int>)(new ValueHandler<int>(obj.<RegisterPorts>b__1)));
						return;
					}
					IL_026d:
					valueInput4 = valueInput3;
					gS_RefundTokenOnUse6 = gS_RefundTokenOnUse5;
					num = 5;
					continue;
					IL_028b:
					valueInput = valueInput5;
					gS_RefundTokenOnUse2 = gS_RefundTokenOnUse7;
					num = 2;
					continue;
					IL_02a9:
					flowOutput = flowOutput2;
					gS_RefundTokenOnUse = gS_RefundTokenOnUse3;
					num = 3;
					continue;
					IL_0251:
					valueInput2 = valueInput6;
					gS_RefundTokenOnUse4 = gS_RefundTokenOnUse8;
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Xor((-1345436279), (-1206430465))));
			goto IL_0121;
		}

		public override void OnPostGraphStarted(GS_RefundTokenOnUse self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_0038;
			IL_0038:
			num = 4;
			goto IL_0008;
			IL_0008:
			VGame.Battle.Model.BuffGraph buffGraph = default;
			PassiveSkillInstance passiveSkillInstance = default;
			object obj = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 0:
					obj2 = buffGraph.buff.ownerSkill;
					goto IL_00de;
				case 4:
				{
					VGame.Battle.Model.BuffGraph obj3 = ((Node)(self)).rootGraph as VGame.Battle.Model.BuffGraph;
					if (obj3 == null)
					{
						buffGraph = obj3;
						num = 1;
					}
					else
					{
						buffGraph = obj3;
						num = 0;
					}
					continue;
				}
				case 1:
					obj2 = null;
					goto IL_00de;
				case 3:
					((EventDispatcherComponent)(((Entity)(passiveSkillInstance)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_TokenCommon>)(new Action<Evt_TokenCommon>(self.OnTokenCommon)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					return;
				case 5:
					{
						passiveSkillInstance = (PassiveSkillInstance)obj;
						if (passiveSkillInstance != null)
						{
							num = 3;
							continue;
						}
						return;
					}
					IL_00de:
					obj = obj2;
					num = 5;
					continue;
				}
				break;
			}
			TraceRt.E0((440819989));
			goto IL_0038;
		}

		public override void OnGraphStoped(GS_RefundTokenOnUse self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 5;
				goto IL_000b;
			}
			goto IL_0079;
			IL_0079:
			num = 3;
			goto IL_000b;
			IL_000b:
			VGame.Battle.Model.BuffGraph buffGraph = default;
			PassiveSkillInstance passiveSkillInstance = default;
			object obj = default;
			while (true)
			{
				object obj3;
				switch (num)
				{
				case 3:
				{
					VGame.Battle.Model.BuffGraph obj2 = ((Node)(self)).rootGraph as VGame.Battle.Model.BuffGraph;
					if (obj2 == null)
					{
						buffGraph = obj2;
						num = 0;
					}
					else
					{
						buffGraph = obj2;
						num = 2;
					}
					continue;
				}
				case 4:
					((EventDispatcherComponent)(((Entity)(passiveSkillInstance)).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_TokenCommon>)(new Action<Evt_TokenCommon>(self.OnTokenCommon)));
					return;
				case 2:
					obj3 = buffGraph.buff.ownerSkill;
					goto IL_00d6;
				case 0:
					obj3 = null;
					goto IL_00d6;
				case 1:
					{
						passiveSkillInstance = (PassiveSkillInstance)obj;
						if (passiveSkillInstance != null)
						{
							num = 4;
							continue;
						}
						return;
					}
					IL_00d6:
					obj = obj3;
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((15572575));
			goto IL_0079;
		}
	}
}
