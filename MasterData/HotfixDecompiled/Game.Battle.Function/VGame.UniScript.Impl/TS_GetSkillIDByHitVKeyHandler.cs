namespace VGame.UniScript.Impl
{
	public class TS_GetSkillIDByHitVKeyHandler : AFlowNodeHandler<TS_GetSkillIDByHitVKey>
	{
		public unsafe override void RegisterPorts(TS_GetSkillIDByHitVKey flowNode)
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
				((FlowNode)(flowNode)).AddValueOutput((string)("技能ID"), (ValueHandler<int>)((ValueHandler<int>)(() =>
				{
					int num2;
					if (TraceRt.On)
					{
						num2 = 0;
						goto IL_000c;
					}
					goto IL_0537;
					IL_0537:
					num2 = 18;
					goto IL_000c;
					IL_000c:
					VirtualInputComponent virtualInputComponent = default;
					EInputKey eInputKey = default;
					SInputValue sInputValue = default;
					bool flag = default;
					CBonusScene cBonusScene = default;
					TeamEntity teamEntity = default;
					CChangeAtkSkillInfo cChangeAtkSkillInfo = default;
					SInputValue sInputValue2 = default;
					Unit unit = default;
					int num4 = default;
					FSMComponent fSMComponent = default;
					CVKeyTemplate cVKeyTemplate = default;
					CVKeySkill cVKeySkill = default;
					int num3 = default;
					while (true)
					{
						switch (num2)
						{
						case 12:
							if (((VirtualInputComponent)(virtualInputComponent)).TryGetInputValue((EInputKey)((int)eInputKey), out *(SInputValue*)((UIntPtr)(&sInputValue))))
							{
								num2 = 8;
								continue;
							}
							goto IL_01ab;
						case 26:
							flag = (byte)(1) != 0;
							goto IL_0120;
						case 28:
							cBonusScene = ((TbBonusScene)(((Tables)(CfgManager.tables)).TbBonusScene)).GetOrDefault((((TeamEntity)(teamEntity)).BonusSceneId));
							if (cBonusScene != null)
							{
								num2 = 2;
								continue;
							}
							goto IL_049b;
						case 24:
							num2 = ((eInputKey == (EInputKey)(20)) ? 19 : 21);
							continue;
						case 21:
							if (((CChangeAtkSkillInfo)(cChangeAtkSkillInfo)).OldSkillID != 0)
							{
								num2 = 27;
								continue;
							}
							goto IL_03ee;
						case 17:
							if (((VirtualInputComponent)(virtualInputComponent)).TryGetInputValue((EInputKey)(18), out *(SInputValue*)((UIntPtr)(&sInputValue2))))
							{
								num2 = 3;
								continue;
							}
							goto IL_0120;
						case 18:
							unit = ((ATargetScriptBase)(flowNode)).Owner<Unit>();
							if (unit != null)
							{
								num2 = 15;
								continue;
							}
							goto IL_0286;
						case 23:
							num4 = ((Unit)(unit)).ConfigId;
							goto IL_048f;
						case 25:
							return 0;
						case 20:
							flag = (byte)(1) != 0;
							goto IL_0120;
						case 9:
							if (eInputKey != (EInputKey)(20))
							{
								num2 = 30;
								continue;
							}
							goto IL_058f;
						case 5:
							if (((FSMComponent)(fSMComponent)).HasManualCondition((EInputKey)((int)eInputKey)))
							{
								goto IL_00d0;
							}
							goto IL_0120;
						case 15:
							virtualInputComponent = ((Entity)(unit)).GetComponent<VirtualInputComponent>();
							fSMComponent = ((Entity)(unit)).GetComponent<FSMComponent>();
							cVKeyTemplate = ((TbVKeyTemplate)(((Tables)(CfgManager.tables)).TbVKeyTemplate)).GetOrDefault((flowNode.templateID));
							if (cVKeyTemplate != null)
							{
								num2 = 29;
								continue;
							}
							goto IL_0286;
						case 7:
							teamEntity = ((TeamComponent)(((Entity)(((Entity)(unit)).CurrentScene())).GetComponent<TeamComponent>())).GetTeamByUnit((Unit)(unit));
							num2 = ((!flag) ? 10 : 9);
							continue;
						case 13:
							cChangeAtkSkillInfo = ((TbChangeAtkSkillInfo)(((Tables)(CfgManager.tables)).TbChangeAtkSkillInfo)).Get((num4), (((CChangeSkill)(((TeamEntity)(teamEntity)).changeSkill)).Id));
							if (cChangeAtkSkillInfo != null)
							{
								num2 = 24;
								continue;
							}
							goto IL_03ee;
						case 19:
							if (((CChangeAtkSkillInfo)(cChangeAtkSkillInfo)).NewSkillID != 0)
							{
								num2 = 1;
								continue;
							}
							goto IL_03ee;
						case 31:
							cVKeySkill = ((TbVKeySkill)(((Tables)(CfgManager.tables)).TbVKeySkill)).GetOrDefault((((Unit)(unit)).ConfigId));
							if (cVKeySkill != null)
							{
								num2 = 11;
								continue;
							}
							goto IL_049b;
						case 2:
							return ((CBonusScene)(cBonusScene)).SkillID;
						case 3:
							if ((((TSVector*)((nint)(&sInputValue2.Vector3Value)))->sqrMagnitude) > (FP.EN4))
							{
								num2 = 20;
								continue;
							}
							goto IL_0120;
						case 4:
							eInputKey = ((CVKeyTemplate)(cVKeyTemplate)).VkeyElements[num3];
							flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							num2 = ((eInputKey != (EInputKey)18) ? 12 : 17);
							continue;
						case 6:
							if (eInputKey == (EInputKey)ExprUtility.Multiply((-1468429859), (1466438143)))
							{
								num2 = 28;
								continue;
							}
							goto IL_0257;
						case 8:
							if (sInputValue.BoolValue)
							{
								goto IL_00d0;
							}
							goto IL_01ab;
						case 14:
							return 0;
						case 1:
							return ((CChangeAtkSkillInfo)(cChangeAtkSkillInfo)).NewSkillID;
						case 16:
							if (num3 < ((CVKeyTemplate)(cVKeyTemplate)).VkeyElements.Length)
							{
								num2 = 4;
								continue;
							}
							goto IL_0286;
						case 29:
							num3 = 0;
							goto IL_027a;
						case 22:
							num4 = ExprUtility.Multiply((-1691519837), (0));
							goto IL_048f;
						case 30:
							if (eInputKey != (EInputKey)(22))
							{
								num2 = 6;
								continue;
							}
							goto IL_058f;
						case 27:
							return ((CChangeAtkSkillInfo)(cChangeAtkSkillInfo)).OldSkillID;
						case 11:
						{
							if (((CVKeySkill)(cVKeySkill)).SkillMap.TryGetValue(eInputKey, out var value))
							{
								return value;
							}
							num2 = 25;
							continue;
						}
						case 10:
							num3 += 1;
							goto IL_027a;
						case 32:
							{
								return 0;
							}
							IL_048f:
							num2 = 13;
							continue;
							IL_027a:
							num2 = 16;
							continue;
							IL_0286:
							num2 = 32;
							continue;
							IL_01ab:
							num2 = 5;
							continue;
							IL_049b:
							num2 = 14;
							continue;
							IL_03ee:
							if (num4 != 0)
							{
								num2 = 22;
								continue;
							}
							goto IL_0257;
							IL_0257:
							num2 = 31;
							continue;
							IL_0120:
							num2 = 7;
							continue;
							IL_00d0:
							num2 = 26;
							continue;
							IL_058f:
							num2 = 23;
							continue;
						}
						break;
					}
					TraceRt.E0((156535568));
					goto IL_0537;
				})), (string)(""));
				return;
			}
			TraceRt.E0((432060134));
			goto IL_0021;
		}
	}
}
