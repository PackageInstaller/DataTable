namespace VGame.UniScript.Impl
{
	public class AT_SetNumericHandler : ASimpleTaskHandler<AT_SetNumeric>
	{
		protected override void OnExecute(AT_SetNumeric task)
		{
			int num;
			if (TraceRt.On)
			{
				num = 7;
				goto IL_000b;
			}
			goto IL_0085;
			IL_0085:
			num = 0;
			goto IL_000b;
			IL_000b:
			Unit unit5 = default;
			Unit unit3 = default;
			NumericComponent numericComponent = default;
			Unit unit2 = default;
			while (true)
			{
				Unit unit4;
				switch (num)
				{
				case 6:
					return;
				case 4:
					unit4 = BattleUtil.GetEnemyTarget((Unit)(unit5));
					goto IL_00b8;
				case 3:
				{
					NumericComponent numericComponent2 = ((Entity)(unit3)).GetComponent<NumericComponent>();
					if (numericComponent2 == null)
					{
						numericComponent = numericComponent2;
						num = 6;
					}
					else
					{
						numericComponent = numericComponent2;
						num = 2;
					}
					continue;
				}
				case 0:
					unit5 = ((Task)(task)).Agent<Unit>();
					if (task.setEnemy)
					{
						num = 4;
						continue;
					}
					unit4 = unit5;
					goto IL_00b8;
				case 1:
					return;
				case 5:
				{
					Unit unit = unit2;
					if (unit == null)
					{
						unit3 = unit;
						num = 1;
					}
					else
					{
						unit3 = unit;
						num = 3;
					}
					continue;
				}
				case 2:
					{
						((NumericComponent)(numericComponent)).Set((ENumericId)((int)task.numericId), (task.value));
						return;
					}
					IL_00b8:
					unit2 = unit4;
					num = 5;
					continue;
				}
				break;
			}
			TraceRt.E0((295695059));
			goto IL_0085;
		}
	}
}
