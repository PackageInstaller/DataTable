namespace VGame.Battle.Function
{
	public class PerformHurtStateActionHandler : AFSMActionTaskHandler<PerformHurtStateAction>
	{
		protected unsafe override void OnExecute(PerformHurtStateAction task)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0009;
			}
			goto IL_00e9;
			IL_00e9:
			num = 2;
			goto IL_0009;
			IL_0009:
			ESkillBindType eSkillBindType = default;
			CSubSkill subSkillConfigClone = default;
			int num2 = default;
			int num3 = default;
			int value = default;
			CSkillBind cSkillBind = default;
			Unit unit = default;
			HurtComponent hurtComponent = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					Log.Error((string)("未找到此角色的绑定受击配置"));
					((ActionTask)(task)).EndAction();
					return;
				case 5:
					eSkillBindType = ((CSubSkill)(subSkillConfigClone)).SkillTag;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					num = ((!CSubSkill.IsBindingIdType((ESkillBindType)((int)eSkillBindType), out *(int*)((UIntPtr)(&num3)))) ? 8 : 7);
					continue;
				case 4:
					num2 = value;
					goto IL_01b4;
				case 7:
					num2 = num3;
					goto IL_01b4;
				case 8:
					num = ((!((CSkillBind)(cSkillBind)).SkillMap.TryGetValue(eSkillBindType, out value)) ? 3 : 4);
					continue;
				case 2:
					((AFSMActionTaskHandler<PerformHurtStateAction>)(this)).OnExecute((PerformHurtStateAction)(task));
					unit = ((Task)(task)).Agent<Unit>();
					hurtComponent = ((Entity)(unit)).GetComponent<HurtComponent>();
					subSkillConfigClone = ((HurtComponent)(hurtComponent)).AttackInfo.SubSkillConfigClone;
					cSkillBind = ((TbSkillBind)(((Tables)(CfgManager.tables)).TbSkillBind)).GetOrDefault((((Unit)(unit)).ConfigId));
					((PhysicsComponent)(((Entity)(unit)).GetComponent<PhysicsComponent>())).Stop();
					num = ((cSkillBind != null) ? 5 : 6);
					continue;
				case 3:
					Log.Error((string)("绑定受击未配置"));
					((ActionTask)(task)).EndAction();
					return;
				case 0:
					{
						((ETTask)(HurtSystem.CastSkill((ActionTask)(task), (Unit)(unit), (num2), (CSubSkillParam)(((HurtComponent)(hurtComponent)).AttackInfo.curSkillParam)))).Coroutine();
						return;
					}
					IL_01b4:
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E0((391928750));
			goto IL_00e9;
		}

		protected override void OnStop(PerformHurtStateAction task, bool interrupted)
		{
			((AFSMActionTaskHandler<PerformHurtStateAction>)(this)).OnStop((PerformHurtStateAction)(task), ((interrupted ? ((byte)1) : ((byte)0))) != 0);
		}
	}
}
