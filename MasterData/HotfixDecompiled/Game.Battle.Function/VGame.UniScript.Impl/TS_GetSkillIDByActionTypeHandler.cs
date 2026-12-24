namespace VGame.UniScript.Impl
{
	public class TS_GetSkillIDByActionTypeHandler : AFlowNodeHandler<TS_GetSkillIDByActionType>
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass0_0
		{
			public TS_GetSkillIDByActionType flowNode;

			internal int <RegisterPorts>b__0()
			{
				int num;
				if (TraceRt.On)
				{
					num = 7;
					goto IL_000c;
				}
				goto IL_00d2;
				IL_00d2:
				num = 4;
				goto IL_000c;
				IL_000c:
				CBattleItem cBattleItem = default;
				Unit unit = default;
				CCharacter cCharacter = default;
				CUnit cUnit = default;
				while (true)
				{
					switch (num)
					{
					case 1:
						return 0;
					case 0:
					{
						if (((CBaseCharacter)(cBattleItem)).ActionMap.TryGetValue(((ValueInput<cfg.action.EActionType>)(flowNode.actionType)).value, out var value2))
						{
							return value2;
						}
						num = 6;
						continue;
					}
					case 6:
						return ExprUtility.Multiply((-1691519837), (0));
					case 4:
						unit = ((ATargetScriptBase)(flowNode)).Owner<Unit>();
						if (unit != null)
						{
							num = 2;
							continue;
						}
						goto IL_003c;
					case 5:
					{
						if (((CBaseCharacter)(cCharacter)).ActionMap.TryGetValue(((ValueInput<cfg.action.EActionType>)(flowNode.actionType)).value, out var value))
						{
							return value;
						}
						num = 1;
						continue;
					}
					case 2:
						cUnit = ((TbCharacter)(((Tables)(CfgManager.tables)).TbCharacter)).GetOrDefault((((Unit)(unit)).ConfigId));
						cCharacter = cUnit as CCharacter;
						num = ((cCharacter != null) ? 5 : 3);
						continue;
					case 3:
						cBattleItem = cUnit as CBattleItem;
						if (cBattleItem != null)
						{
							num = 0;
							continue;
						}
						goto IL_003c;
					case 8:
						{
							return 0;
						}
						IL_003c:
						num = 8;
						continue;
					}
					break;
				}
				TraceRt.E0((136318583));
				goto IL_00d2;
			}
		}

		public override void RegisterPorts(TS_GetSkillIDByActionType flowNode)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_0008;
			}
			goto IL_0071;
			IL_0071:
			num = 0;
			goto IL_0008;
			IL_0008:
			<>c__DisplayClass0_0 obj = default;
			ValueInput<cfg.action.EActionType> valueInput = default;
			TS_GetSkillIDByActionType tS_GetSkillIDByActionType = default;
			while (true)
			{
				TS_GetSkillIDByActionType tS_GetSkillIDByActionType2;
				ValueInput<cfg.action.EActionType> valueInput2;
				switch (num)
				{
				case 0:
					obj = new <>c__DisplayClass0_0();
					obj.flowNode = flowNode;
					tS_GetSkillIDByActionType2 = obj.flowNode;
					valueInput2 = ((FlowNode)(obj.flowNode)).AddValueInput<cfg.action.EActionType>((string)("角色Action"), (string)("actionType"));
					if (TraceRt.On)
					{
						valueInput = valueInput2;
						tS_GetSkillIDByActionType = tS_GetSkillIDByActionType2;
						num = 1;
						continue;
					}
					goto IL_00a5;
				case 1:
					tS_GetSkillIDByActionType2 = tS_GetSkillIDByActionType;
					valueInput2 = valueInput;
					TraceRt.WO((valueInput2), (97283124));
					goto IL_00a5;
				case 2:
					{
						tS_GetSkillIDByActionType.actionType = valueInput;
						((FlowNode)(obj.flowNode)).AddValueOutput((string)("技能ID"), (ValueHandler<int>)(new ValueHandler<int>(obj.<RegisterPorts>b__0)), (string)(""));
						return;
					}
					IL_00a5:
					valueInput = valueInput2;
					tS_GetSkillIDByActionType = tS_GetSkillIDByActionType2;
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.E0((491547864));
			goto IL_0071;
		}
	}
}
