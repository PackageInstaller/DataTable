namespace VGame.Battle.Function
{
	[LogTrackIgnore]
	[FriendOf(typeof(LogicComponent))]
	public static class LogicComponentSystem
	{
		[EntitySystem]
		public class VGame_Battle_Model_LogicComponent_AwakeSystem : AwakeSystem<LogicComponent>
		{
			protected override void Awake(LogicComponent self)
			{
				LogicComponentSystem.Awake((LogicComponent)(self));
			}
		}

		[EntitySystem]
		public class VGame_Battle_Model_LogicComponent_FixedUpdateSystem : FixedUpdateSystem<LogicComponent>
		{
			protected override void FixedUpdate(LogicComponent self)
			{
				LogicComponentSystem.FixedUpdate((LogicComponent)(self));
			}
		}

		[EntitySystem]
		public class VGame_Battle_Model_LogicComponent_LateFixedUpdateSystem : LateFixedUpdateSystem<LogicComponent>
		{
			protected override void LateFixedUpdate(LogicComponent self)
			{
				LogicComponentSystem.LateFixedUpdate((LogicComponent)(self));
			}
		}

		[EntitySystem]
		public class VGame_Battle_Model_LogicComponent_UpdateSystem : UpdateSystem<LogicComponent>
		{
			protected override void Update(LogicComponent self)
			{
				LogicComponentSystem.Update((LogicComponent)(self));
			}
		}

		[EntitySystem]
		public class VGame_Battle_Model_LogicComponent_LateUpdateSystem : LateUpdateSystem<LogicComponent>
		{
			protected override void LateUpdate(LogicComponent self)
			{
				LogicComponentSystem.LateUpdate((LogicComponent)(self));
			}
		}

		[EntitySystem]
		private static void Awake(this LogicComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_0008;
			}
			goto IL_0053;
			IL_0053:
			num = 0;
			goto IL_0008;
			IL_0008:
			EventDispatcherComponent eventDispatcherComponent = default;
			LogicComponent logicComponent = default;
			while (true)
			{
				LogicComponent logicComponent2;
				EventDispatcherComponent eventDispatcherComponent2;
				switch (num)
				{
				case 0:
					logicComponent2 = self;
					eventDispatcherComponent2 = ((Entity)(self)).RootDispatcher();
					if (TraceRt.On)
					{
						eventDispatcherComponent = eventDispatcherComponent2;
						logicComponent = logicComponent2;
						num = 1;
						continue;
					}
					goto IL_0084;
				case 1:
					logicComponent2 = logicComponent;
					eventDispatcherComponent2 = eventDispatcherComponent;
					TraceRt.WO((eventDispatcherComponent2), (532058519));
					goto IL_0084;
				case 2:
					{
						logicComponent.dispatcherComp = eventDispatcherComponent;
						return;
					}
					IL_0084:
					eventDispatcherComponent = eventDispatcherComponent2;
					logicComponent = logicComponent2;
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.E0((520297720));
			goto IL_0053;
		}

		[EntitySystem]
		private static void FixedUpdate(this LogicComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_001c;
			IL_001c:
			num = 0;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 0:
					LogicComponentSystem.RecordBattleMainFixedPulse((LogicComponent)(self));
					if (!LogicComponentSystem.IsWorkerDrivingBattleLogic((LogicComponent)(self)))
					{
						goto IL_005a;
					}
					return;
				case 1:
					((EventSystem)(Singleton<EventSystem>.Instance)).Publish((Scene)(((Entity)(self)).ClientScene()), (default));
					return;
				}
				break;
				IL_005a:
				num = 1;
			}
			TraceRt.E0((362558792));
			goto IL_001c;
		}

		private static bool IsWorkerDrivingBattleLogic(LogicComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 7;
				goto IL_0008;
			}
			goto IL_0055;
			IL_0055:
			num = 5;
			goto IL_0008;
			IL_0008:
			BattlePlayerComponent battlePlayerComponent = default;
			object obj4 = default;
			IBattleWorkerBridge battleWorkerBridge3 = default;
			Scene scene2 = default;
			IBattleWorkerBridge battleWorkerBridge = default;
			object obj = default;
			while (true)
			{
				IBattleWorkerBridge battleWorkerBridge2;
				object obj3;
				object obj2;
				switch (num)
				{
				case 4:
				{
					battlePlayerComponent = (BattlePlayerComponent)obj4;
					IBattleWorkerBridge battleWorkerBridge4 = BattleThreadHostGate.Bridge;
					if (battlePlayerComponent == null)
					{
						battleWorkerBridge3 = battleWorkerBridge4;
						num = 2;
					}
					else
					{
						battleWorkerBridge3 = battleWorkerBridge4;
						num = 6;
					}
					continue;
				}
				case 6:
					battleWorkerBridge2 = battleWorkerBridge3;
					obj3 = ((BattlePlayerComponent)(battlePlayerComponent)).Context;
					goto IL_00e6;
				case 1:
					obj2 = ((Entity)(scene2)).GetComponent<BattlePlayerComponent>();
					goto IL_00c0;
				case 5:
				{
					Scene scene = ((Entity)(self)).CurrentScene();
					if (scene == null)
					{
						scene2 = scene;
						num = 0;
					}
					else
					{
						scene2 = scene;
						num = 1;
					}
					continue;
				}
				case 2:
					battleWorkerBridge2 = battleWorkerBridge3;
					obj3 = null;
					goto IL_00e6;
				case 0:
					obj2 = null;
					goto IL_00c0;
				case 3:
					{
						return ((IBattleWorkerBridge)(battleWorkerBridge)).TicksOnWorkerThread((BattleExecutionContext)(obj));
					}
					IL_00e6:
					obj = obj3;
					battleWorkerBridge = battleWorkerBridge2;
					num = 3;
					continue;
					IL_00c0:
					obj4 = obj2;
					num = 4;
					continue;
				}
				break;
			}
			TraceRt.E0((305079894));
			goto IL_0055;
		}

		private unsafe static void RecordBattleMainFixedPulse(LogicComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 7;
				goto IL_0008;
			}
			goto IL_00ae;
			IL_00ae:
			num = 3;
			goto IL_0008;
			IL_0008:
			BattleExecutionContext battleExecutionContext2 = default;
			BattlePlayerComponent battlePlayerComponent2 = default;
			Scene scene = default;
			object obj2 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 5:
					if (!((BattleExecutionContext)(battleExecutionContext2)).CanEnterLogicScope)
					{
						return;
					}
					num = 1;
					continue;
				case 2:
					obj = ((BattlePlayerComponent)(battlePlayerComponent2)).Context;
					goto IL_00fb;
				case 8:
					obj = null;
					goto IL_00fb;
				case 3:
				{
					Scene scene2 = ((Entity)(self)).CurrentScene();
					if (scene2 == null)
					{
						scene = scene2;
						num = 4;
					}
					else
					{
						scene = scene2;
						num = 6;
					}
					continue;
				}
				case 6:
				{
					BattlePlayerComponent battlePlayerComponent = ((Entity)(scene)).GetComponent<BattlePlayerComponent>();
					if (battlePlayerComponent == null)
					{
						battlePlayerComponent2 = battlePlayerComponent;
						num = 8;
					}
					else
					{
						battlePlayerComponent2 = battlePlayerComponent;
						num = 2;
					}
					continue;
				}
				case 0:
					battleExecutionContext2 = (BattleExecutionContext)obj2;
					if (battleExecutionContext2 == null)
					{
						return;
					}
					num = 5;
					continue;
				case 4:
					obj = null;
					goto IL_00fb;
				case 1:
					{
						BattleExecutionContext battleExecutionContext = battleExecutionContext2;
						long num2 = ET.Game.FixedFrames;
						long num3 = ((FP*)((nint)Unsafe.AsPointer(ref ET.Game.FixedTime)))->RawValue;
						FP fixedDeltaTime_Orignal = EngineTime.fixedDeltaTime_Orignal;
						((BattleExecutionContext)(battleExecutionContext)).RecordMainFixedPulse((num2), (num3), (((FP*)((nint)(&fixedDeltaTime_Orignal)))->RawValue));
						return;
					}
					IL_00fb:
					obj2 = obj;
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E0((504838446));
			goto IL_00ae;
		}

		[EntitySystem]
		private static void LateFixedUpdate(this LogicComponent self)
		{
			((EventSystem)(Singleton<EventSystem>.Instance)).Publish((Scene)(((Entity)(self)).ClientScene()), (default));
		}

		[LogTrackIgnore]
		[EntitySystem]
		private static void Update(this LogicComponent self)
		{
			int num = 2;
			EventDispatcherComponent eventDispatcherComponent = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					((EventDispatcherComponent)(eventDispatcherComponent)).FireEvent((default));
					goto case 0;
				case 0:
					num = 1;
					continue;
				case 1:
					((EventSystem)(Singleton<EventSystem>.Instance)).Publish((Scene)(((Entity)(self)).ClientScene()), (default));
					return;
				}
				EventDispatcherComponent dispatcherComp = self.dispatcherComp;
				if (dispatcherComp == null)
				{
					eventDispatcherComponent = dispatcherComp;
					num = 0;
				}
				else
				{
					eventDispatcherComponent = dispatcherComp;
					num = 3;
				}
			}
		}

		[LogTrackIgnore]
		[EntitySystem]
		private static void LateUpdate(this LogicComponent self)
		{
			int num = 4;
			Scene scene4 = default;
			Scene scene2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					((EventDispatcherComponent)(((Entity)(scene4)).GetComponent<EventDispatcherComponent>())).FireEvent((default));
					goto case 2;
				case 5:
					((EventDispatcherComponent)(((Entity)(scene2)).GetComponent<EventDispatcherComponent>())).FireEvent((default));
					goto case 6;
				case 2:
					num = 3;
					break;
				case 0:
				{
					Scene scene3 = ((Entity)(self)).CurrentScene();
					if (scene3 == null)
					{
						scene4 = scene3;
						num = 2;
					}
					else
					{
						scene4 = scene3;
						num = 1;
					}
					break;
				}
				default:
				{
					Scene scene = ((Entity)(self)).CurrentScene();
					if (scene == null)
					{
						scene2 = scene;
						num = 6;
					}
					else
					{
						scene2 = scene;
						num = 5;
					}
					break;
				}
				case 6:
					num = 0;
					break;
				case 3:
					((EventSystem)(Singleton<EventSystem>.Instance)).Publish((Scene)(((Entity)(self)).ClientScene()), (default));
					return;
				}
			}
		}
	}
}
