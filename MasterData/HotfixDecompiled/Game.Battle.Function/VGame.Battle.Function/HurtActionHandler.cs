namespace VGame.Battle.Function
{
	public class HurtActionHandler : AFSMActionTaskHandler<HurtAction>
	{
		private readonly FP FloatHeight = FP.Half;

		protected override void OnExecute(HurtAction task)
		{
			int num;
			if (TraceRt.On)
			{
				num = 5;
				goto IL_000b;
			}
			goto IL_019c;
			IL_019c:
			num = 2;
			goto IL_000b;
			IL_000b:
			Unit unit = default;
			CSubSkillParam curSkillParam = default;
			int num3 = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 1:
					((FSMComponent)(((Entity)(unit)).GetComponent<FSMComponent>())).TryManualCondition((EInputKey)(0x23965891 ^ 597055631));
					goto IL_0164;
				case 2:
				{
					((AFSMActionTaskHandler<HurtAction>)(this)).OnExecute((HurtAction)(task));
					unit = ((Task)(task)).Agent<Unit>();
					HurtComponent hurtComponent = ((Entity)(unit)).GetComponent<HurtComponent>();
					((PhysicsComponent)(((Entity)(unit)).GetComponent<PhysicsComponent>())).Stop();
					curSkillParam = ((HurtComponent)(hurtComponent)).AttackInfo.curSkillParam;
					if (curSkillParam == null)
					{
						num = 8;
						continue;
					}
					goto IL_0083;
				}
				case 0:
					num = ((num3 == 0) ? 3 : 1);
					continue;
				case 3:
					((FSMComponent)(((Entity)(unit)).GetComponent<FSMComponent>())).TryManualCondition((EInputKey)(25));
					goto IL_0164;
				case 7:
					if ((((CSubSkillParam)(curSkillParam)).PowerY) > ((0)))
					{
						num = 4;
						continue;
					}
					goto IL_01f0;
				case 6:
					num2 = ((((Unit)(unit)).Position.y) >= (FloatHeight) ? 1 : 0);
					goto IL_01fb;
				case 4:
					num2 = 1;
					goto IL_01fb;
				case 8:
					Log.Error((string)(ZString.Format((string)("subskillParam == null but HurtAction {0}"), (((Graph)(((Task)(task)).rootGraph)).graphId))));
					goto IL_0083;
				case 9:
					{
						((ActionTask)(task)).EndAction();
						return;
					}
					IL_01fb:
					num3 = num2;
					num = 0;
					continue;
					IL_0083:
					if (curSkillParam != null)
					{
						num = 7;
						continue;
					}
					goto IL_01f0;
					IL_0164:
					num = 9;
					continue;
					IL_01f0:
					num = 6;
					continue;
				}
				break;
			}
			TraceRt.E0((30970446));
			goto IL_019c;
		}
	}
}
