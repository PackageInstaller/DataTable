namespace VGame.Battle.Function
{
	[Event(SceneType.Current)]
	public class PauseUnitLogicEvent_Member : AEvent<Evt_PauseUnitLogic>
	{
		protected override void Run(Scene scene, Evt_PauseUnitLogic argv)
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
				PauseUnitLogicEvent_Member.Apply((Unit)(argv.unit));
				return;
			}
			TraceRt.E0((508006856));
			goto IL_0020;
		}

		public static void Apply(Unit unit)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0087;
			IL_0087:
			num = 4;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 2:
					((EventDispatcherComponent)(((Entity)(unit)).GetComponent<EventDispatcherComponent>())).RegisterLogicEvent((Action<Evt_TLTickFinish>)(new Action<Evt_TLTickFinish>(AfterTickFinish)), (((byte)(0))) != 0);
					return;
				case 3:
					num = ((!((TimelineComponent)(((Entity)(unit)).GetComponent<TimelineComponent>())).bInTick) ? 5 : 2);
					continue;
				case 1:
					if (((Entity)(unit)).IsDisposed)
					{
						return;
					}
					num = 3;
					continue;
				case 4:
					if (unit == null)
					{
						return;
					}
					num = 1;
					continue;
				case 5:
					PauseUnitLogicEvent_Member.ExecutePause((Unit)(unit));
					return;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Add((1110519710), (-855873673))));
			goto IL_0087;
		}

		public static void AfterTickFinish(Evt_TLTickFinish argv)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_003a;
			IL_003a:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				((EventDispatcherComponent)(((Entity)(argv.unit)).GetComponent<EventDispatcherComponent>())).UnRegisterLogicEvent((Action<Evt_TLTickFinish>)(new Action<Evt_TLTickFinish>(AfterTickFinish)));
				PauseUnitLogicEvent_Member.Apply((Unit)(argv.unit));
				return;
			}
			TraceRt.E0((526269442));
			goto IL_003a;
		}

		private unsafe static void ExecutePause(Unit unit)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_000b;
			}
			goto IL_00b6;
			IL_00b6:
			num = 21;
			goto IL_000b;
			IL_000b:
			SkillComponent skillComponent2 = default;
			SimpleMoveComponent simpleMoveComponent = default;
			BattleScriptComponent battleScriptComponent = default;
			PhysicsComponent physicsComponent = default;
			VirtualInputComponent virtualInputComponent = default;
			AttackComponent attackComponent2 = default;
			FSMComponent fSMComponent = default;
			object obj = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 4:
					((SkillComponent)(skillComponent2)).ReInit();
					goto case 12;
				case 17:
					((SimpleMoveComponent)(simpleMoveComponent)).ReInit();
					goto case 19;
				case 12:
					num = 1;
					continue;
				case 6:
				{
					SkillComponent skillComponent = ((Entity)(unit)).GetComponent<SkillComponent>();
					if (skillComponent == null)
					{
						skillComponent2 = skillComponent;
						num = 12;
					}
					else
					{
						skillComponent2 = skillComponent;
						num = 4;
					}
					continue;
				}
				case 8:
					if (((BattleScriptComponent)(battleScriptComponent)).IsRealStartBattle())
					{
						num = 10;
						continue;
					}
					return;
				case 20:
					num = 7;
					continue;
				case 15:
					((PhysicsComponent)(physicsComponent)).Stop();
					goto case 14;
				case 5:
					num = 16;
					continue;
				case 21:
				{
					((Unit)(unit)).SetBattlePause((((byte)(1))) != 0, (EPauseFlag)(0));
					VirtualInputComponent virtualInputComponent2 = ((Entity)(unit)).GetComponent<VirtualInputComponent>();
					if (virtualInputComponent2 == null)
					{
						virtualInputComponent = virtualInputComponent2;
						num = 20;
					}
					else
					{
						virtualInputComponent = virtualInputComponent2;
						num = 18;
					}
					continue;
				}
				case 9:
					((AttackComponent)(attackComponent2)).ReInit();
					goto case 5;
				case 22:
				{
					SimpleMoveComponent simpleMoveComponent2 = ((Entity)(unit)).GetComponent<SimpleMoveComponent>();
					if (simpleMoveComponent2 == null)
					{
						simpleMoveComponent = simpleMoveComponent2;
						num = 19;
					}
					else
					{
						simpleMoveComponent = simpleMoveComponent2;
						num = 17;
					}
					continue;
				}
				case 2:
					obj2 = ((FSMComponent)(fSMComponent)).Fsm;
					goto IL_0301;
				case 16:
				{
					PhysicsComponent physicsComponent2 = ((Entity)(unit)).GetComponent<PhysicsComponent>();
					if (physicsComponent2 == null)
					{
						physicsComponent = physicsComponent2;
						num = 14;
					}
					else
					{
						physicsComponent = physicsComponent2;
						num = 15;
					}
					continue;
				}
				case 14:
					num = 6;
					continue;
				case 1:
					((UnitTimeComponent)(((Entity)(unit)).GetComponent<UnitTimeComponent>())).ClearFreeze();
					BattleUtil.ForceTickFrame((Unit)(unit));
					battleScriptComponent = ((Entity)(((Entity)(unit)).CurrentScene())).GetComponent<BattleScriptComponent>();
					if (battleScriptComponent != null)
					{
						num = 8;
						continue;
					}
					return;
				case 13:
					((FSMComponent)(fSMComponent)).RestartFSM();
					goto IL_0278;
				case 19:
					num = 0;
					continue;
				case 10:
				{
					EventSystem eventSystem = Singleton<EventSystem>.Instance;
					Scene scene = ((Entity)(unit)).DomainScene();
					Evt_UnitApplyState evt_UnitApplyState = new Evt_UnitApplyState
					{
						UnitId = ((Unit)(unit)).LogicId
					};
					((EventSystem)(eventSystem)).PublishPresentation((Scene)(scene), in *(Evt_UnitApplyState*)((UIntPtr)(&evt_UnitApplyState)));
					return;
				}
				case 7:
					fSMComponent = ((Entity)(unit)).GetComponent<FSMComponent>();
					if (fSMComponent == null)
					{
						obj2 = null;
						goto IL_0301;
					}
					num = 2;
					continue;
				case 18:
					((VirtualInputComponent)(virtualInputComponent)).Clear();
					goto case 20;
				case 0:
				{
					AttackComponent attackComponent = ((Entity)(unit)).GetComponent<AttackComponent>();
					if (attackComponent == null)
					{
						attackComponent2 = attackComponent;
						num = 5;
					}
					else
					{
						attackComponent2 = attackComponent;
						num = 9;
					}
					continue;
				}
				case 11:
					{
						if (obj != null)
						{
							num = 13;
							continue;
						}
						goto IL_0278;
					}
					IL_0278:
					num = 22;
					continue;
					IL_0301:
					obj = obj2;
					num = 11;
					continue;
				}
				break;
			}
			TraceRt.E0((98099602));
			goto IL_00b6;
		}
	}
}
