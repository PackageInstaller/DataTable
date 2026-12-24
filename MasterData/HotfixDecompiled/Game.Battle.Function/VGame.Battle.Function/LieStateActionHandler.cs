namespace VGame.Battle.Function
{
	public class LieStateActionHandler : AFSMActionTaskHandler<LieStateAction>
	{
		protected override void OnExecute(LieStateAction task)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_000c;
			}
			goto IL_012c;
			IL_012c:
			num = 3;
			goto IL_000c;
			IL_000c:
			Unit unit = default;
			int value = default;
			CSubSkillParam curSkillParam = default;
			CVKeySkill cVKeySkill = default;
			while (true)
			{
				switch (num)
				{
				case 5:
				{
					HurtComponent hurtComponent = ((Entity)(unit)).GetComponent<HurtComponent>();
					((ETTask)(HurtSystem.CastSkill((ActionTask)(task), (Unit)(unit), (value), (CSubSkillParam)(((HurtComponent)(hurtComponent)).AttackInfo.curSkillParam)))).Coroutine();
					curSkillParam = ((HurtComponent)(hurtComponent)).AttackInfo.curSkillParam;
					num = ((curSkillParam == null) ? 1 : 4);
					continue;
				}
				case 4:
					((UnitTimeComponent)(((Entity)(unit)).GetComponent<UnitTimeComponent>())).Freeze((((CSubSkillParam)(curSkillParam)).HurtFreezeFrames));
					return;
				case 1:
					Log.Error((string)(ZString.Format((string)("subskillParam == null but LieStateAction {0}"), (((Graph)(((Task)(task)).rootGraph)).graphId))));
					return;
				case 0:
					if (((CVKeySkill)(cVKeySkill)).SkillMap.TryGetValue((EInputKey)(31), out value))
					{
						num = 5;
						continue;
					}
					return;
				case 3:
					((AFSMActionTaskHandler<LieStateAction>)(this)).OnExecute((LieStateAction)(task));
					unit = ((Task)(task)).Agent<Unit>();
					cVKeySkill = ((TbVKeySkill)(((Tables)(CfgManager.tables)).TbVKeySkill)).GetOrDefault((((Unit)(unit)).ConfigId));
					((PhysicsComponent)(((Entity)(unit)).GetComponent<PhysicsComponent>())).Stop();
					if (cVKeySkill != null)
					{
						num = 0;
						continue;
					}
					return;
				}
				break;
			}
			TraceRt.E0((0x6CDF29D5 ^ 1695773207));
			goto IL_012c;
		}
	}
}
