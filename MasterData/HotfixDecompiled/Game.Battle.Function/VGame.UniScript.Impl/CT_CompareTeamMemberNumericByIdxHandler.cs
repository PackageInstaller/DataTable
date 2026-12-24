namespace VGame.UniScript.Impl
{
	public class CT_CompareTeamMemberNumericByIdxHandler : AConditionTaskHandler<CT_CompareTeamMemberNumericByIdx>
	{
		protected override bool OnCheck(CT_CompareTeamMemberNumericByIdx task)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_000b;
			}
			goto IL_00f6;
			IL_00f6:
			num = 0;
			goto IL_000b;
			IL_000b:
			Unit unit = default;
			Entity entity = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					return (byte)(0) != 0;
				case 4:
					unit = ((TeamEntity)(((Entity)(entity)).GetRelativeEntity((((byte)(1))) != 0, ((task.IsEnemy ? ((byte)1) : ((byte)0))) != 0) as TeamEntity)).GetMemberByIdx((task.Idx));
					num = ((unit != null) ? 3 : 5);
					continue;
				case 0:
					entity = ((Task)(task)).Agent<Entity>();
					num = ((entity != null) ? 4 : 1);
					continue;
				case 3:
					return BattleUtil.NumericCheck((NumericComponent)(((Entity)(unit)).GetComponent<NumericComponent>()), (ENumericId)((int)task.Nid), (task.Value), (ENumericCmpType)((int)task.CmpType));
				case 1:
					return (byte)(0) != 0;
				}
				break;
			}
			TraceRt.E0((449681898));
			goto IL_00f6;
		}
	}
}
