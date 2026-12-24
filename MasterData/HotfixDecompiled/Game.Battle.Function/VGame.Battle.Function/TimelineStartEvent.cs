namespace VGame.Battle.Function
{
	[Event(SceneType.Current)]
	public class TimelineStartEvent : AEvent<Evt_TimelineStart>
	{
		protected override void Run(Scene scene, Evt_TimelineStart args)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0020;
			IL_0020:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
				TimelineStartEvent.ApplyLogic((args));
				return;
			}
			TraceRt.E0((417312833));
			goto IL_0020;
		}

		public static void ApplyLogic(Evt_TimelineStart args)
		{
			int num;
			if (TraceRt.On)
			{
				num = 5;
				goto IL_000b;
			}
			goto IL_01c8;
			IL_01c8:
			num = 2;
			goto IL_000b;
			IL_000b:
			BattleScriptComponent battleScriptComponent = default;
			Unit unit = default;
			AttackComponent attackComponent = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					battleScriptComponent = ((Entity)(((Entity)(unit)).Domain)).GetComponent<BattleScriptComponent>();
					if (battleScriptComponent != null)
					{
						num = 3;
						continue;
					}
					goto IL_017c;
				case 8:
					((SkillComponent)(((Entity)(unit)).GetComponent<SkillComponent>())).ClearAbortInput();
					((ColliderComponent)(((Entity)(unit)).GetComponent<ColliderComponent>())).Clear();
					return;
				case 3:
					((BattleScriptComponent)(battleScriptComponent)).ClearTLState((Unit)(unit));
					goto IL_017c;
				case 1:
					num = 8;
					continue;
				case 7:
					if (((Unit)(unit)).Type != (EEntityType)(4))
					{
						num = 4;
						continue;
					}
					return;
				case 2:
					unit = args.Unit;
					((SkillComponent)(((Entity)(unit)).GetComponent<SkillComponent>())).PoseDirection = (EPoseDirection)(ExprUtility.Multiply((-1691519837), (0)));
					num = ((((Unit)(unit)).Type != (EEntityType)3) ? 0 : 9);
					continue;
				case 9:
					((PuppetOwnerComponent)(((Entity)(((Unit)(unit)).RootUnit)).GetComponent<PuppetOwnerComponent>())).ClearPuppetState((Unit)(unit));
					goto IL_017c;
				case 4:
				{
					AttackComponent attackComponent2 = ((Entity)(unit)).GetComponent<AttackComponent>();
					if (attackComponent2 == null)
					{
						attackComponent = attackComponent2;
						num = 1;
					}
					else
					{
						attackComponent = attackComponent2;
						num = 6;
					}
					continue;
				}
				case 6:
					{
						((AttackComponent)(attackComponent)).SetPrCorrection((args.Timeline.Id));
						goto case 1;
					}
					IL_017c:
					num = 7;
					continue;
				}
				break;
			}
			TraceRt.E0((303401035));
			goto IL_01c8;
		}
	}
}
