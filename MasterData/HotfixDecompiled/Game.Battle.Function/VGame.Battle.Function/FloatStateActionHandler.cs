namespace VGame.Battle.Function
{
	public class FloatStateActionHandler : AFSMActionTaskHandler<FloatStateAction>
	{
		protected override void OnExecute(FloatStateAction task)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_0009;
			}
			goto IL_003d;
			IL_003d:
			num = 1;
			goto IL_0009;
			IL_0009:
			Unit unit = default;
			int value = default;
			CVKeySkill cVKeySkill = default;
			while (true)
			{
				switch (num)
				{
				case 0:
				{
					Unit attacker = ((HurtComponent)(((Entity)(unit)).GetComponent<HurtComponent>())).AttackInfo.Attacker;
					HurtSystem.HurtMoveAndFreeze((ActionTask)(task), (Unit)(attacker), (Unit)(unit), (value));
					return;
				}
				case 2:
					if (((CVKeySkill)(cVKeySkill)).SkillMap.TryGetValue((EInputKey)(0x23965891 ^ 597055631), out value))
					{
						num = 0;
						continue;
					}
					return;
				case 1:
					((AFSMActionTaskHandler<FloatStateAction>)(this)).OnExecute((FloatStateAction)(task));
					unit = ((Task)(task)).Agent<Unit>();
					cVKeySkill = ((TbVKeySkill)(((Tables)(CfgManager.tables)).TbVKeySkill)).GetOrDefault((((Unit)(unit)).ConfigId));
					((PhysicsComponent)(((Entity)(unit)).GetComponent<PhysicsComponent>())).Stop();
					if (cVKeySkill != null)
					{
						num = 2;
						continue;
					}
					return;
				}
				break;
			}
			TraceRt.E0((420855674));
			goto IL_003d;
		}
	}
}
