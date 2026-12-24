namespace VGame.Battle.Function
{
	public class ParryStateActionHandler : AFSMActionTaskHandler<ParryStateAction>
	{
		protected override void OnExecute(ParryStateAction task)
		{
			int num;
			if (TraceRt.On)
			{
				num = 7;
				goto IL_000c;
			}
			goto IL_0445;
			IL_0445:
			num = 3;
			goto IL_000c;
			IL_000c:
			ParryStateAction parryStateAction6 = default;
			int num7 = default;
			ParryStateAction parryStateAction3 = default;
			int num4 = default;
			int num6 = default;
			ParryStateAction parryStateAction5 = default;
			ParryStateAction parryStateAction11 = default;
			int num12 = default;
			ParryStateAction parryStateAction13 = default;
			int num14 = default;
			int num10 = default;
			ParryStateAction parryStateAction9 = default;
			ParryStateAction parryStateAction17 = default;
			int num18 = default;
			Unit unit = default;
			int value = default;
			HurtComponent hurtComponent = default;
			cfg.action.EActionType actionType = default;
			CVKeySkill cVKeySkill = default;
			ParryStateAction parryStateAction2 = default;
			int num3 = default;
			ParryStateAction parryStateAction15 = default;
			int num16 = default;
			while (true)
			{
				ParryStateAction parryStateAction4;
				int num5;
				ParryStateAction parryStateAction18;
				int num19;
				ParryStateAction parryStateAction8;
				int num9;
				ParryStateAction parryStateAction12;
				int num13;
				ParryStateAction parryStateAction7;
				int num8;
				ParryStateAction parryStateAction16;
				int num17;
				ParryStateAction parryStateAction14;
				int num15;
				ParryStateAction parryStateAction10;
				int num11;
				ParryStateAction parryStateAction;
				int num2;
				switch (num)
				{
				case 2:
					parryStateAction6.SubSkillCfg = (byte)num7 != 0;
					goto IL_02db;
				case 16:
					parryStateAction3.JumpText = (JumpTextType)num4;
					parryStateAction4 = task;
					num5 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (TraceRt.On)
					{
						num6 = num5;
						parryStateAction5 = parryStateAction4;
						num = 22;
						continue;
					}
					goto IL_04fe;
				case 0:
					parryStateAction11.InputKey = (EInputKey)num12;
					parryStateAction18 = task;
					num19 = 1;
					if (TraceRt.On)
					{
						num4 = num19;
						parryStateAction3 = parryStateAction18;
						num = 12;
						continue;
					}
					goto IL_04de;
				case 26:
					parryStateAction13.InputKey = (EInputKey)num14;
					parryStateAction8 = task;
					num9 = 6;
					if (TraceRt.On)
					{
						num10 = num9;
						parryStateAction9 = parryStateAction8;
						num = 25;
						continue;
					}
					goto IL_053e;
				case 17:
					parryStateAction12 = task;
					num13 = 34;
					if (TraceRt.On)
					{
						num14 = num13;
						parryStateAction13 = parryStateAction12;
						num = 24;
						continue;
					}
					goto IL_051e;
				case 25:
					parryStateAction8 = parryStateAction9;
					num9 = TraceRt.WI((num10), (340923984));
					goto IL_053e;
				case 14:
					parryStateAction17.JumpText = (JumpTextType)num18;
					parryStateAction7 = task;
					num8 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (TraceRt.On)
					{
						num7 = num8;
						parryStateAction6 = parryStateAction7;
						num = 27;
						continue;
					}
					goto IL_05be;
				case 11:
					((ETTask)(HurtSystem.CastSkill((ActionTask)(task), (Unit)(unit), (value), (CSubSkillParam)(((HurtComponent)(hurtComponent)).AttackInfo.curSkillParam)))).Coroutine();
					return;
				case 3:
					unit = ((Task)(task)).Agent<Unit>();
					hurtComponent = ((Entity)(unit)).GetComponent<HurtComponent>();
					actionType = task.ActionType;
					num = ((actionType == (cfg.action.EActionType)(10)) ? 5 : 28);
					continue;
				case 12:
					parryStateAction18 = parryStateAction3;
					num19 = TraceRt.WI((num4), (ExprUtility.Xor((-412619791), (-281196145))));
					goto IL_04de;
				case 15:
					if (((CVKeySkill)(cVKeySkill)).SkillMap.TryGetValue(task.InputKey, out value))
					{
						num = 11;
						continue;
					}
					return;
				case 9:
					parryStateAction2.InputKey = (EInputKey)num3;
					parryStateAction16 = task;
					num17 = ExprUtility.Add((2018297415), (-2018297411));
					if (TraceRt.On)
					{
						num18 = num17;
						parryStateAction17 = parryStateAction16;
						num = 8;
						continue;
					}
					goto IL_059e;
				case 22:
					parryStateAction4 = parryStateAction5;
					num5 = TraceRt.WI((num6), (ExprUtility.Multiply((1496564763), (1326880163))));
					goto IL_04fe;
				case 6:
					parryStateAction14 = parryStateAction15;
					num15 = TraceRt.WI((num16), (19488361));
					goto IL_055e;
				case 13:
					parryStateAction10 = parryStateAction11;
					num11 = TraceRt.WI((num12), (272533749));
					goto IL_04be;
				case 19:
					num = ((actionType != (cfg.action.EActionType)23) ? 18 : 21);
					continue;
				case 18:
					Log.Error((string)(ZString.Concat((string)("Action Type 必须是 Parry | SwordPlay | CrushHurt"))));
					return;
				case 8:
					parryStateAction16 = parryStateAction17;
					num17 = TraceRt.WI((num18), (57433147));
					goto IL_059e;
				case 10:
					parryStateAction15.SubSkillCfg = (byte)num16 != 0;
					goto IL_02db;
				case 20:
					parryStateAction5.SubSkillCfg = (byte)num6 != 0;
					goto IL_02db;
				case 23:
					((AFSMActionTaskHandler<ParryStateAction>)(this)).OnExecute((ParryStateAction)(task));
					cVKeySkill = ((TbVKeySkill)(((Tables)(CfgManager.tables)).TbVKeySkill)).GetOrDefault((((Unit)(unit)).ConfigId));
					((PhysicsComponent)(((Entity)(unit)).GetComponent<PhysicsComponent>())).Stop();
					if (cVKeySkill != null)
					{
						num = 15;
						continue;
					}
					return;
				case 4:
					parryStateAction9.JumpText = (JumpTextType)num10;
					parryStateAction14 = task;
					num15 = ExprUtility.Multiply((-1691519837), (0));
					if (TraceRt.On)
					{
						num16 = num15;
						parryStateAction15 = parryStateAction14;
						num = 6;
						continue;
					}
					goto IL_055e;
				case 24:
					parryStateAction12 = parryStateAction13;
					num13 = TraceRt.WI((num14), (392694505));
					goto IL_051e;
				case 27:
					parryStateAction7 = parryStateAction6;
					num8 = TraceRt.WI((num7), (267609326));
					goto IL_05be;
				case 5:
					parryStateAction10 = task;
					num11 = 26;
					if (TraceRt.On)
					{
						num12 = num11;
						parryStateAction11 = parryStateAction10;
						num = 13;
						continue;
					}
					goto IL_04be;
				case 28:
					num = ((actionType != (cfg.action.EActionType)(21)) ? 19 : 17);
					continue;
				case 21:
					parryStateAction = task;
					num2 = 36;
					if (TraceRt.On)
					{
						num3 = num2;
						parryStateAction2 = parryStateAction;
						num = 1;
						continue;
					}
					goto IL_057e;
				case 1:
					{
						parryStateAction = parryStateAction2;
						num2 = TraceRt.WI((num3), (80156328));
						goto IL_057e;
					}
					IL_057e:
					num3 = num2;
					parryStateAction2 = parryStateAction;
					num = 9;
					continue;
					IL_05be:
					num7 = num8;
					parryStateAction6 = parryStateAction7;
					num = 2;
					continue;
					IL_02db:
					num = 23;
					continue;
					IL_051e:
					num14 = num13;
					parryStateAction13 = parryStateAction12;
					num = 26;
					continue;
					IL_04fe:
					num6 = num5;
					parryStateAction5 = parryStateAction4;
					num = 20;
					continue;
					IL_04be:
					num12 = num11;
					parryStateAction11 = parryStateAction10;
					num = 0;
					continue;
					IL_055e:
					num16 = num15;
					parryStateAction15 = parryStateAction14;
					num = 10;
					continue;
					IL_053e:
					num10 = num9;
					parryStateAction9 = parryStateAction8;
					num = 4;
					continue;
					IL_059e:
					num18 = num17;
					parryStateAction17 = parryStateAction16;
					num = 14;
					continue;
					IL_04de:
					num4 = num19;
					parryStateAction3 = parryStateAction18;
					num = 16;
					continue;
				}
				break;
			}
			TraceRt.E0((305054154));
			goto IL_0445;
		}

		protected override void OnStop(ParryStateAction task, bool interrupted)
		{
			((AFSMActionTaskHandler<ParryStateAction>)(this)).OnStop((ParryStateAction)(task), ((interrupted ? ((byte)1) : ((byte)0))) != 0);
		}
	}
}
