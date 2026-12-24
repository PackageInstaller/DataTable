namespace VGame.Battle.Function
{
	public class DeadActionHandler : AFSMActionTaskHandler<DeadAction>
	{
		protected override void OnExecute(DeadAction task)
		{
			int num;
			if (TraceRt.On)
			{
				num = 5;
				goto IL_0009;
			}
			goto IL_0031;
			IL_0031:
			num = 2;
			goto IL_0009;
			IL_0009:
			BlackboardComponent blackboardComponent3 = default;
			object obj3 = default;
			Unit unit = default;
			CVKeySkill cVKeySkill = default;
			int value = default;
			BlackboardComponent blackboardComponent = default;
			object obj = default;
			int num2 = default;
			while (true)
			{
				BlackboardComponent blackboardComponent2;
				object obj2;
				int num3;
				switch (num)
				{
				case 6:
					blackboardComponent2 = blackboardComponent3;
					obj2 = obj3;
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0219;
				case 2:
				{
					((AFSMActionTaskHandler<DeadAction>)(this)).OnExecute((DeadAction)(task));
					unit = ((Task)(task)).Agent<Unit>();
					FSMComponent fSMComponent = ((Entity)(unit)).GetComponent<FSMComponent>();
					int num4 = ((FSMComponent)(fSMComponent)).DeadCnt;
					((FSMComponent)(fSMComponent)).DeadCnt = (num4 + (1));
					bool flag = ((((FSMComponent)(fSMComponent)).DeadCnt > ExprUtility.Xor((-2097817526), (-2097817525))) ? 1 : 0) == 0;
					BlackboardComponent blackboardComponent4 = ((Entity)(unit)).GetComponent<BlackboardComponent>();
					if (!flag)
					{
						obj3 = "firstDead";
						blackboardComponent3 = blackboardComponent4;
						num = 6;
					}
					else
					{
						obj3 = "firstDead";
						blackboardComponent3 = blackboardComponent4;
						num = 1;
					}
					continue;
				}
				case 1:
					blackboardComponent2 = blackboardComponent3;
					obj2 = obj3;
					num3 = 1;
					goto IL_0219;
				case 4:
					if (((CVKeySkill)(cVKeySkill)).SkillMap.TryGetValue((EInputKey)(33), out value))
					{
						num = 0;
						continue;
					}
					return;
				case 3:
					((BlackboardComponent)(blackboardComponent)).SetInt((string)(obj), (num2));
					cVKeySkill = ((TbVKeySkill)(((Tables)(CfgManager.tables)).TbVKeySkill)).GetOrDefault((((Unit)(unit)).ConfigId));
					((PhysicsComponent)(((Entity)(unit)).GetComponent<PhysicsComponent>())).Stop();
					if (cVKeySkill != null)
					{
						num = 4;
						continue;
					}
					return;
				case 0:
					{
						HurtComponent hurtComponent = ((Entity)(unit)).GetComponent<HurtComponent>();
						((ETTask)(HurtSystem.CastSkill((ActionTask)(task), (Unit)(unit), (value), (CSubSkillParam)(((HurtComponent)(hurtComponent)).AttackInfo.curSkillParam)))).Coroutine();
						return;
					}
					IL_0219:
					num2 = num3;
					obj = obj2;
					blackboardComponent = blackboardComponent2;
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((174029290));
			goto IL_0031;
		}
	}
}
