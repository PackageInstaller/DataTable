namespace VGame.Battle.Function
{
	public class DodgeStateActionHandler : AFSMActionTaskHandler<DodgeStateAction>
	{
		protected override void OnExecute(DodgeStateAction task)
		{
			int num;
			if (TraceRt.On)
			{
				num = 4;
				goto IL_000c;
			}
			goto IL_0038;
			IL_0038:
			num = 7;
			goto IL_000c;
			IL_000c:
			ref Evt_PointEvent reference3 = default;
			TeamEntity teamEntity = default;
			Unit unit = default;
			Evt_PointEvent evt_PointEvent = default;
			CVKeySkill cVKeySkill = default;
			int value = default;
			HurtComponent hurtComponent = default;
			ref Evt_PointEvent reference = default;
			int teamId = default;
			while (true)
			{
				ref Evt_PointEvent reference2;
				int num2;
				switch (num)
				{
				case 0:
					reference2 = ref reference3;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_020d;
				case 2:
					teamEntity = ((Entity)(unit)).GetRelativeEntity((((byte)(1))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0) as TeamEntity;
					evt_PointEvent = new Evt_PointEvent
					{
						Unit = unit,
						Team = teamEntity,
						UnitId = ((Unit)(unit)).LogicId
					};
					if (teamEntity == null)
					{
						reference3 = ref evt_PointEvent;
						num = 0;
					}
					else
					{
						reference3 = ref evt_PointEvent;
						num = 3;
					}
					continue;
				case 1:
					if (((CVKeySkill)(cVKeySkill)).SkillMap.TryGetValue((EInputKey)(0x663CB294 ^ 1715253903), out value))
					{
						num = 5;
						continue;
					}
					goto IL_005c;
				case 5:
					((ETTask)(HurtSystem.CastSkill((ActionTask)(task), (Unit)(unit), (value), (CSubSkillParam)(((HurtComponent)(hurtComponent)).AttackInfo.curSkillParam)))).Coroutine();
					goto IL_005c;
				case 7:
					((AFSMActionTaskHandler<DodgeStateAction>)(this)).OnExecute((DodgeStateAction)(task));
					unit = ((Task)(task)).Agent<Unit>();
					hurtComponent = ((Entity)(unit)).GetComponent<HurtComponent>();
					((PhysicsComponent)(((Entity)(unit)).GetComponent<PhysicsComponent>())).Stop();
					cVKeySkill = ((TbVKeySkill)(((Tables)(CfgManager.tables)).TbVKeySkill)).GetOrDefault((((Unit)(unit)).ConfigId));
					if (cVKeySkill != null)
					{
						num = 1;
						continue;
					}
					goto IL_005c;
				case 3:
					reference2 = ref reference3;
					num2 = ((TeamEntity)(teamEntity)).TeamId;
					goto IL_020d;
				case 6:
					{
						reference.TeamId = teamId;
						evt_PointEvent.EventID = BPDef.DodgeID;
						evt_PointEvent.IsTeam = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
						Evt_PointEvent evt_PointEvent2 = evt_PointEvent;
						((EventSystem)(Singleton<EventSystem>.Instance)).Publish((Scene)(((Entity)(unit)).DomainScene()), (evt_PointEvent2));
						((Entity)(unit)).FireBattlePoint((evt_PointEvent2));
						return;
					}
					IL_020d:
					teamId = num2;
					reference = ref reference2;
					num = 6;
					continue;
					IL_005c:
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Multiply((-402789079), (329936166))));
			goto IL_0038;
		}
	}
}
