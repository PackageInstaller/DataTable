namespace VGame.UniScript.Impl
{
	public class GS_BreakSubSkillConfigHandler : AFlowNodeHandler<GS_BreakSubSkillConfig>
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass0_0
		{
			public GS_BreakSubSkillConfig flowNode;

			internal List<int> <RegisterPorts>b__0()
			{
				int num;
				if (TraceRt.On)
				{
					num = 1;
					goto IL_0008;
				}
				goto IL_0020;
				IL_0020:
				num = 0;
				goto IL_0008;
				IL_0008:
				switch (num)
				{
				case 0:
					return ((CSubSkill)(((ValueInput<CSubSkill>)(flowNode.subskillConfig)).value)).ChangeDefTypes;
				}
				TraceRt.E0((144229354));
				goto IL_0020;
			}

			internal List<EDodgeType> <RegisterPorts>b__1()
			{
				int num;
				if (TraceRt.On)
				{
					num = 1;
					goto IL_0008;
				}
				goto IL_0040;
				IL_0040:
				num = 0;
				goto IL_0008;
				IL_0008:
				switch (num)
				{
				case 0:
					return ((CSubSkill)(((ValueInput<CSubSkill>)(flowNode.subskillConfig)).value)).DodgeTypes;
				}
				TraceRt.E0((ExprUtility.Xor((1198461494), (1280392411))));
				goto IL_0040;
			}

			internal EAttackType <RegisterPorts>b__2()
			{
				int num;
				if (TraceRt.On)
				{
					num = 1;
					goto IL_0008;
				}
				goto IL_0029;
				IL_0029:
				num = 0;
				goto IL_0008;
				IL_0008:
				switch (num)
				{
				case 0:
					return ((CSubSkillParam)(((CSubSkill)(((ValueInput<CSubSkill>)(flowNode.subskillConfig)).value)).Param0)).AttackType;
				}
				TraceRt.E0((536290576));
				goto IL_0029;
			}

			internal EAttackDirType <RegisterPorts>b__3()
			{
				int num;
				if (TraceRt.On)
				{
					num = 1;
					goto IL_0008;
				}
				goto IL_0040;
				IL_0040:
				num = 0;
				goto IL_0008;
				IL_0008:
				switch (num)
				{
				case 0:
					return ((CSubSkillParam)(((CSubSkill)(((ValueInput<CSubSkill>)(flowNode.subskillConfig)).value)).Param0)).AttackDir;
				}
				TraceRt.E0((ExprUtility.Xor((1098937514), (1236086987))));
				goto IL_0040;
			}

			internal FP <RegisterPorts>b__4()
			{
				int num;
				if (TraceRt.On)
				{
					num = 0;
					goto IL_0008;
				}
				goto IL_0049;
				IL_0049:
				num = 1;
				goto IL_0008;
				IL_0008:
				switch (num)
				{
				case 1:
					return ((CSubSkillParam)(((CSubSkill)(((ValueInput<CSubSkill>)(flowNode.subskillConfig)).value)).Param0)).PowerXz;
				}
				TraceRt.E0((ExprUtility.Xor((-1638332073), (-2033836509))));
				goto IL_0049;
			}

			internal FP <RegisterPorts>b__5()
			{
				int num;
				if (TraceRt.On)
				{
					num = 1;
					goto IL_0008;
				}
				goto IL_0029;
				IL_0029:
				num = 0;
				goto IL_0008;
				IL_0008:
				switch (num)
				{
				case 0:
					return ((CSubSkillParam)(((CSubSkill)(((ValueInput<CSubSkill>)(flowNode.subskillConfig)).value)).Param0)).PowerY;
				}
				TraceRt.E0((ExprUtility.Multiply((-1883238045), (1414244627))));
				goto IL_0029;
			}

			internal int <RegisterPorts>b__6()
			{
				int num;
				if (TraceRt.On)
				{
					num = 0;
					goto IL_0008;
				}
				goto IL_003a;
				IL_003a:
				num = 1;
				goto IL_0008;
				IL_0008:
				switch (num)
				{
				case 1:
					return ((CSubSkillParam)(((CSubSkill)(((ValueInput<CSubSkill>)(flowNode.subskillConfig)).value)).Param0)).AttackFreezeFrames;
				}
				TraceRt.E0((349354272));
				goto IL_003a;
			}

			internal int <RegisterPorts>b__7()
			{
				int num;
				if (TraceRt.On)
				{
					num = 1;
					goto IL_0008;
				}
				goto IL_0029;
				IL_0029:
				num = 0;
				goto IL_0008;
				IL_0008:
				switch (num)
				{
				case 0:
					return ((CSubSkillParam)(((CSubSkill)(((ValueInput<CSubSkill>)(flowNode.subskillConfig)).value)).Param0)).HurtFreezeFrames;
				}
				TraceRt.E0((0x43BB895E ^ 1136546443));
				goto IL_0029;
			}

			internal FP <RegisterPorts>b__8()
			{
				int num;
				if (TraceRt.On)
				{
					num = 0;
					goto IL_0008;
				}
				goto IL_0049;
				IL_0049:
				num = 1;
				goto IL_0008;
				IL_0008:
				switch (num)
				{
				case 1:
					return ((CSubSkillParam)(((CSubSkill)(((ValueInput<CSubSkill>)(flowNode.subskillConfig)).value)).Param0)).DefenderFrictionAcceleration;
				}
				TraceRt.E0((ExprUtility.Multiply((-1079862167), (2034880151))));
				goto IL_0049;
			}

			internal EAttackType <RegisterPorts>b__9()
			{
				int num;
				if (TraceRt.On)
				{
					num = 0;
					goto IL_0008;
				}
				goto IL_003a;
				IL_003a:
				num = 1;
				goto IL_0008;
				IL_0008:
				switch (num)
				{
				case 1:
					return ((CSubSkillParam)(((CSubSkill)(((ValueInput<CSubSkill>)(flowNode.subskillConfig)).value)).Param1)).AttackType;
				}
				TraceRt.E0((163626015));
				goto IL_003a;
			}

			internal EAttackDirType <RegisterPorts>b__10()
			{
				int num;
				if (TraceRt.On)
				{
					num = 1;
					goto IL_0008;
				}
				goto IL_0020;
				IL_0020:
				num = 0;
				goto IL_0008;
				IL_0008:
				switch (num)
				{
				case 0:
					return ((CSubSkillParam)(((CSubSkill)(((ValueInput<CSubSkill>)(flowNode.subskillConfig)).value)).Param1)).AttackDir;
				}
				TraceRt.E0((25605870));
				goto IL_0020;
			}

			internal FP <RegisterPorts>b__11()
			{
				int num;
				if (TraceRt.On)
				{
					num = 0;
					goto IL_0008;
				}
				goto IL_003a;
				IL_003a:
				num = 1;
				goto IL_0008;
				IL_0008:
				switch (num)
				{
				case 1:
					return ((CSubSkillParam)(((CSubSkill)(((ValueInput<CSubSkill>)(flowNode.subskillConfig)).value)).Param1)).PowerXz;
				}
				TraceRt.E0((403748627));
				goto IL_003a;
			}

			internal FP <RegisterPorts>b__12()
			{
				int num;
				if (TraceRt.On)
				{
					num = 1;
					goto IL_0008;
				}
				goto IL_0020;
				IL_0020:
				num = 0;
				goto IL_0008;
				IL_0008:
				switch (num)
				{
				case 0:
					return ((CSubSkillParam)(((CSubSkill)(((ValueInput<CSubSkill>)(flowNode.subskillConfig)).value)).Param1)).PowerY;
				}
				TraceRt.E0((335718750));
				goto IL_0020;
			}

			internal int <RegisterPorts>b__13()
			{
				int num;
				if (TraceRt.On)
				{
					num = 0;
					goto IL_0008;
				}
				goto IL_0040;
				IL_0040:
				num = 1;
				goto IL_0008;
				IL_0008:
				switch (num)
				{
				case 1:
					return ((CSubSkillParam)(((CSubSkill)(((ValueInput<CSubSkill>)(flowNode.subskillConfig)).value)).Param1)).AttackFreezeFrames;
				}
				TraceRt.E0((188899512));
				goto IL_0040;
			}

			internal int <RegisterPorts>b__14()
			{
				int num;
				if (TraceRt.On)
				{
					num = 1;
					goto IL_0008;
				}
				goto IL_0031;
				IL_0031:
				num = 0;
				goto IL_0008;
				IL_0008:
				switch (num)
				{
				case 0:
					return ((CSubSkillParam)(((CSubSkill)(((ValueInput<CSubSkill>)(flowNode.subskillConfig)).value)).Param1)).HurtFreezeFrames;
				}
				TraceRt.E0((371577229));
				goto IL_0031;
			}

			internal FP <RegisterPorts>b__15()
			{
				int num;
				if (TraceRt.On)
				{
					num = 0;
					goto IL_0008;
				}
				goto IL_0040;
				IL_0040:
				num = 1;
				goto IL_0008;
				IL_0008:
				switch (num)
				{
				case 1:
					return ((CSubSkillParam)(((CSubSkill)(((ValueInput<CSubSkill>)(flowNode.subskillConfig)).value)).Param1)).DefenderFrictionAcceleration;
				}
				TraceRt.E0((449908334));
				goto IL_0040;
			}

			internal EAttackType <RegisterPorts>b__16()
			{
				int num;
				if (TraceRt.On)
				{
					num = 0;
					goto IL_0008;
				}
				goto IL_0029;
				IL_0029:
				num = 1;
				goto IL_0008;
				IL_0008:
				switch (num)
				{
				case 1:
					return ((CSubSkillParam)(((CSubSkill)(((ValueInput<CSubSkill>)(flowNode.subskillConfig)).value)).Param2)).AttackType;
				}
				TraceRt.E0((352024190));
				goto IL_0029;
			}

			internal EAttackDirType <RegisterPorts>b__17()
			{
				int num;
				if (TraceRt.On)
				{
					num = 0;
					goto IL_0008;
				}
				goto IL_0021;
				IL_0021:
				num = 1;
				goto IL_0008;
				IL_0008:
				switch (num)
				{
				case 1:
					return ((CSubSkillParam)(((CSubSkill)(((ValueInput<CSubSkill>)(flowNode.subskillConfig)).value)).Param2)).AttackDir;
				}
				TraceRt.E0((510884271));
				goto IL_0021;
			}

			internal FP <RegisterPorts>b__18()
			{
				int num;
				if (TraceRt.On)
				{
					num = 1;
					goto IL_0008;
				}
				goto IL_0029;
				IL_0029:
				num = 0;
				goto IL_0008;
				IL_0008:
				switch (num)
				{
				case 0:
					return ((CSubSkillParam)(((CSubSkill)(((ValueInput<CSubSkill>)(flowNode.subskillConfig)).value)).Param2)).PowerXz;
				}
				TraceRt.E0((5258842));
				goto IL_0029;
			}

			internal FP <RegisterPorts>b__19()
			{
				int num;
				if (TraceRt.On)
				{
					num = 0;
					goto IL_0008;
				}
				goto IL_003a;
				IL_003a:
				num = 1;
				goto IL_0008;
				IL_0008:
				switch (num)
				{
				case 1:
					return ((CSubSkillParam)(((CSubSkill)(((ValueInput<CSubSkill>)(flowNode.subskillConfig)).value)).Param2)).PowerY;
				}
				TraceRt.E0((288128895));
				goto IL_003a;
			}

			internal int <RegisterPorts>b__20()
			{
				int num;
				if (TraceRt.On)
				{
					num = 0;
					goto IL_0008;
				}
				goto IL_0040;
				IL_0040:
				num = 1;
				goto IL_0008;
				IL_0008:
				switch (num)
				{
				case 1:
					return ((CSubSkillParam)(((CSubSkill)(((ValueInput<CSubSkill>)(flowNode.subskillConfig)).value)).Param2)).AttackFreezeFrames;
				}
				TraceRt.E0((326802277));
				goto IL_0040;
			}

			internal int <RegisterPorts>b__21()
			{
				int num;
				if (TraceRt.On)
				{
					num = 1;
					goto IL_0008;
				}
				goto IL_0020;
				IL_0020:
				num = 0;
				goto IL_0008;
				IL_0008:
				switch (num)
				{
				case 0:
					return ((CSubSkillParam)(((CSubSkill)(((ValueInput<CSubSkill>)(flowNode.subskillConfig)).value)).Param2)).HurtFreezeFrames;
				}
				TraceRt.E0((159690032));
				goto IL_0020;
			}

			internal FP <RegisterPorts>b__22()
			{
				int num;
				if (TraceRt.On)
				{
					num = 0;
					goto IL_0008;
				}
				goto IL_003a;
				IL_003a:
				num = 1;
				goto IL_0008;
				IL_0008:
				switch (num)
				{
				case 1:
					return ((CSubSkillParam)(((CSubSkill)(((ValueInput<CSubSkill>)(flowNode.subskillConfig)).value)).Param2)).DefenderFrictionAcceleration;
				}
				TraceRt.E0((284269382));
				goto IL_003a;
			}
		}

		public override void RegisterPorts(GS_BreakSubSkillConfig flowNode)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_0008;
			}
			goto IL_008d;
			IL_008d:
			num = 0;
			goto IL_0008;
			IL_0008:
			<>c__DisplayClass0_0 obj = default;
			ValueInput<CSubSkill> valueInput = default;
			GS_BreakSubSkillConfig gS_BreakSubSkillConfig = default;
			while (true)
			{
				GS_BreakSubSkillConfig gS_BreakSubSkillConfig2;
				ValueInput<CSubSkill> valueInput2;
				switch (num)
				{
				case 0:
					obj = new <>c__DisplayClass0_0();
					obj.flowNode = flowNode;
					gS_BreakSubSkillConfig2 = obj.flowNode;
					valueInput2 = ((FlowNode)(obj.flowNode)).AddValueInput<CSubSkill>((string)("子技能配置"), (string)("subskill"));
					if (TraceRt.On)
					{
						valueInput = valueInput2;
						gS_BreakSubSkillConfig = gS_BreakSubSkillConfig2;
						num = 2;
						continue;
					}
					goto IL_00a5;
				case 2:
					gS_BreakSubSkillConfig2 = gS_BreakSubSkillConfig;
					valueInput2 = valueInput;
					TraceRt.WO((valueInput2), (31700568));
					goto IL_00a5;
				case 1:
					{
						gS_BreakSubSkillConfig.subskillConfig = valueInput;
						((FlowNode)(obj.flowNode)).AddValueOutput((string)("换人防御列表"), (ValueHandler<List<int>>)(new ValueHandler<List<int>>(obj.<RegisterPorts>b__0)), (string)(""));
						((FlowNode)(obj.flowNode)).AddValueOutput((string)("闪避类型列表"), (ValueHandler<List<EDodgeType>>)(new ValueHandler<List<EDodgeType>>(obj.<RegisterPorts>b__1)), (string)(""));
						((FlowNode)(obj.flowNode)).AddValueOutput((string)("攻击类型0"), (ValueHandler<EAttackType>)(new ValueHandler<EAttackType>(obj.<RegisterPorts>b__2)), (string)(""));
						((FlowNode)(obj.flowNode)).AddValueOutput((string)("攻击方向0"), (ValueHandler<EAttackDirType>)(new ValueHandler<EAttackDirType>(obj.<RegisterPorts>b__3)), (string)(""));
						((FlowNode)(obj.flowNode)).AddValueOutput((string)("水平打击速度0"), (ValueHandler<FP>)(new ValueHandler<FP>(obj.<RegisterPorts>b__4)), (string)(""));
						((FlowNode)(obj.flowNode)).AddValueOutput((string)("竖直打击速度0"), (ValueHandler<FP>)(new ValueHandler<FP>(obj.<RegisterPorts>b__5)), (string)(""));
						((FlowNode)(obj.flowNode)).AddValueOutput((string)("攻击冻结帧0"), (ValueHandler<int>)(new ValueHandler<int>(obj.<RegisterPorts>b__6)), (string)(""));
						((FlowNode)(obj.flowNode)).AddValueOutput((string)("受击冻结帧0"), (ValueHandler<int>)(new ValueHandler<int>(obj.<RegisterPorts>b__7)), (string)(""));
						((FlowNode)(obj.flowNode)).AddValueOutput((string)("摩擦力加速度0"), (ValueHandler<FP>)(new ValueHandler<FP>(obj.<RegisterPorts>b__8)), (string)(""));
						((FlowNode)(obj.flowNode)).AddValueOutput((string)("攻击类型1"), (ValueHandler<EAttackType>)(new ValueHandler<EAttackType>(obj.<RegisterPorts>b__9)), (string)(""));
						((FlowNode)(obj.flowNode)).AddValueOutput((string)("攻击方向1"), (ValueHandler<EAttackDirType>)(new ValueHandler<EAttackDirType>(obj.<RegisterPorts>b__10)), (string)(""));
						((FlowNode)(obj.flowNode)).AddValueOutput((string)("水平打击速度1"), (ValueHandler<FP>)(new ValueHandler<FP>(obj.<RegisterPorts>b__11)), (string)(""));
						((FlowNode)(obj.flowNode)).AddValueOutput((string)("竖直打击速度1"), (ValueHandler<FP>)(new ValueHandler<FP>(obj.<RegisterPorts>b__12)), (string)(""));
						((FlowNode)(obj.flowNode)).AddValueOutput((string)("攻击冻结帧1"), (ValueHandler<int>)(new ValueHandler<int>(obj.<RegisterPorts>b__13)), (string)(""));
						((FlowNode)(obj.flowNode)).AddValueOutput((string)("受击冻结帧1"), (ValueHandler<int>)(new ValueHandler<int>(obj.<RegisterPorts>b__14)), (string)(""));
						((FlowNode)(obj.flowNode)).AddValueOutput((string)("摩擦力加速度1"), (ValueHandler<FP>)(new ValueHandler<FP>(obj.<RegisterPorts>b__15)), (string)(""));
						((FlowNode)(obj.flowNode)).AddValueOutput((string)("攻击类型2"), (ValueHandler<EAttackType>)(new ValueHandler<EAttackType>(obj.<RegisterPorts>b__16)), (string)(""));
						((FlowNode)(obj.flowNode)).AddValueOutput((string)("攻击方向2"), (ValueHandler<EAttackDirType>)(new ValueHandler<EAttackDirType>(obj.<RegisterPorts>b__17)), (string)(""));
						((FlowNode)(obj.flowNode)).AddValueOutput((string)("水平打击速度2"), (ValueHandler<FP>)(new ValueHandler<FP>(obj.<RegisterPorts>b__18)), (string)(""));
						((FlowNode)(obj.flowNode)).AddValueOutput((string)("竖直打击速度2"), (ValueHandler<FP>)(new ValueHandler<FP>(obj.<RegisterPorts>b__19)), (string)(""));
						((FlowNode)(obj.flowNode)).AddValueOutput((string)("攻击冻结帧2"), (ValueHandler<int>)(new ValueHandler<int>(obj.<RegisterPorts>b__20)), (string)(""));
						((FlowNode)(obj.flowNode)).AddValueOutput((string)("受击冻结帧2"), (ValueHandler<int>)(new ValueHandler<int>(obj.<RegisterPorts>b__21)), (string)(""));
						((FlowNode)(obj.flowNode)).AddValueOutput((string)("摩擦力加速度2"), (ValueHandler<FP>)(new ValueHandler<FP>(obj.<RegisterPorts>b__22)), (string)(""));
						return;
					}
					IL_00a5:
					valueInput = valueInput2;
					gS_BreakSubSkillConfig = gS_BreakSubSkillConfig2;
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((418077858));
			goto IL_008d;
		}
	}
}
