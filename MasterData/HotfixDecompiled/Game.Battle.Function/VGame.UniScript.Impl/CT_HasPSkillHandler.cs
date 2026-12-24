namespace VGame.UniScript.Impl
{
	public class CT_HasPSkillHandler : AConditionTaskHandler<CT_HasPSkill>
	{
		protected override bool OnCheck(CT_HasPSkill task)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_0008;
			}
			goto IL_0048;
			IL_0048:
			num = 0;
			goto IL_0008;
			IL_0008:
			Unit unit2 = default;
			object obj = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 4:
					obj2 = ((Entity)(unit2)).TryGetFirstPassiveSkill((task.pSkillId));
					goto IL_0092;
				case 1:
					obj2 = null;
					goto IL_0092;
				case 0:
				{
					Unit unit = ((Task)(task)).Agent<Unit>();
					if (unit == null)
					{
						unit2 = unit;
						num = 1;
					}
					else
					{
						unit2 = unit;
						num = 4;
					}
					continue;
				}
				case 2:
					{
						return obj != null;
					}
					IL_0092:
					obj = obj2;
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.E0((95032896));
			goto IL_0048;
		}
	}
}
