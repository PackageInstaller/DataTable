namespace VGame.UniScript.Impl
{
	public class CT_CompareTeamMemberNumericByVTypeHandler : AConditionTaskHandler<CT_CompareTeamMemberNumericByVType>
	{
		protected override bool OnCheck(CT_CompareTeamMemberNumericByVType task)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_000b;
			}
			goto IL_005b;
			IL_005b:
			num = 1;
			goto IL_000b;
			IL_000b:
			Unit unit = default;
			Entity entity = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					return BattleUtil.NumericCheck((NumericComponent)(((Entity)(unit)).GetComponent<NumericComponent>()), (ENumericId)((int)task.Nid), (task.Value), (ENumericCmpType)((int)task.CmpType));
				case 3:
					return (byte)(0) != 0;
				case 2:
					unit = ((TeamEntity)(((Entity)(entity)).GetRelativeEntity((((byte)(1))) != 0, ((task.IsEnemy ? ((byte)1) : ((byte)0))) != 0) as TeamEntity)).GetMemberByConfID((task.VTypeID));
					num = ((unit == null) ? 3 : 5);
					continue;
				case 1:
					entity = ((Task)(task)).Agent<Entity>();
					num = ((entity != null) ? 2 : 4);
					continue;
				case 4:
					return (byte)(0) != 0;
				}
				break;
			}
			TraceRt.E0((123337814));
			goto IL_005b;
		}
	}
}
