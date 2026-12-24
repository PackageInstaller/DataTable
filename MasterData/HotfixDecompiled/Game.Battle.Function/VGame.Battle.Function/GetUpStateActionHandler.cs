namespace VGame.Battle.Function
{
	public class GetUpStateActionHandler : AFSMActionTaskHandler<GetUpStateAction>
	{
		protected override void OnExecute(GetUpStateAction task)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_000c;
			}
			goto IL_011c;
			IL_011c:
			num = 2;
			goto IL_000c;
			IL_000c:
			Unit unit = default;
			CVKeySkill cVKeySkill = default;
			int value = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					((AFSMActionTaskHandler<GetUpStateAction>)(this)).OnExecute((GetUpStateAction)(task));
					unit = ((Task)(task)).Agent<Unit>();
					cVKeySkill = ((TbVKeySkill)(((Tables)(CfgManager.tables)).TbVKeySkill)).GetOrDefault((((Unit)(unit)).ConfigId));
					((PhysicsComponent)(((Entity)(unit)).GetComponent<PhysicsComponent>())).Stop();
					if (cVKeySkill != null)
					{
						num = 1;
						continue;
					}
					return;
				case 0:
				{
					HurtComponent hurtComponent = ((Entity)(unit)).GetComponent<HurtComponent>();
					((ETTask)(HurtSystem.CastSkill((ActionTask)(task), (Unit)(unit), (value), (CSubSkillParam)(((HurtComponent)(hurtComponent)).AttackInfo.curSkillParam)))).Coroutine();
					return;
				}
				case 1:
					if (((CVKeySkill)(cVKeySkill)).SkillMap.TryGetValue((EInputKey)32, out value))
					{
						num = 0;
						continue;
					}
					return;
				}
				break;
			}
			TraceRt.E0((447494510));
			goto IL_011c;
		}
	}
}
