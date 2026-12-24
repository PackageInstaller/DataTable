namespace VGame.Battle.Function
{
	public class BreakDefenseStateActionHandler : AFSMActionTaskHandler<BreakDefenseStateAction>
	{
		protected override void OnExecute(BreakDefenseStateAction task)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_000c;
			}
			goto IL_00a9;
			IL_00a9:
			num = 0;
			goto IL_000c;
			IL_000c:
			CVKeySkill cVKeySkill = default;
			int value = default;
			Unit unit = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (((CVKeySkill)(cVKeySkill)).SkillMap.TryGetValue((EInputKey)28, out value))
					{
						num = 3;
						continue;
					}
					return;
				case 3:
				{
					Unit attacker = ((HurtComponent)(((Entity)(unit)).GetComponent<HurtComponent>())).AttackInfo.Attacker;
					HurtSystem.HurtMoveAndFreeze((ActionTask)(task), (Unit)(attacker), (Unit)(unit), (value));
					return;
				}
				case 0:
					((AFSMActionTaskHandler<BreakDefenseStateAction>)(this)).OnExecute((BreakDefenseStateAction)(task));
					unit = ((Task)(task)).Agent<Unit>();
					cVKeySkill = ((TbVKeySkill)(((Tables)(CfgManager.tables)).TbVKeySkill)).GetOrDefault((((Unit)(unit)).ConfigId));
					((PhysicsComponent)(((Entity)(unit)).GetComponent<PhysicsComponent>())).StopWithoutBehit();
					if (cVKeySkill != null)
					{
						num = 2;
						continue;
					}
					return;
				}
				break;
			}
			TraceRt.E0((529202884));
			goto IL_00a9;
		}
	}
}
