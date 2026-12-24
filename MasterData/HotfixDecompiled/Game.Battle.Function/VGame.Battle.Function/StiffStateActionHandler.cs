namespace VGame.Battle.Function
{
	public class StiffStateActionHandler : AFSMActionTaskHandler<StiffStateAction>
	{
		protected override void OnExecute(StiffStateAction task)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0009;
			}
			goto IL_0081;
			IL_0081:
			num = 3;
			goto IL_0009;
			IL_0009:
			CVKeySkill cVKeySkill = default;
			int value = default;
			Unit unit = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (((CVKeySkill)(cVKeySkill)).SkillMap.TryGetValue((EInputKey)(25), out value))
					{
						num = 2;
						continue;
					}
					return;
				case 3:
					((AFSMActionTaskHandler<StiffStateAction>)(this)).OnExecute((StiffStateAction)(task));
					unit = ((Task)(task)).Agent<Unit>();
					cVKeySkill = ((TbVKeySkill)(((Tables)(CfgManager.tables)).TbVKeySkill)).GetOrDefault((((Unit)(unit)).ConfigId));
					((PhysicsComponent)(((Entity)(unit)).GetComponent<PhysicsComponent>())).Stop();
					if (cVKeySkill != null)
					{
						num = 0;
						continue;
					}
					return;
				case 2:
				{
					Unit attacker = ((HurtComponent)(((Entity)(unit)).GetComponent<HurtComponent>())).AttackInfo.Attacker;
					HurtSystem.HurtMoveAndFreeze((ActionTask)(task), (Unit)(attacker), (Unit)(unit), (value));
					return;
				}
				}
				break;
			}
			TraceRt.E0((ExprUtility.Xor((727654393), (850302143))));
			goto IL_0081;
		}
	}
}
