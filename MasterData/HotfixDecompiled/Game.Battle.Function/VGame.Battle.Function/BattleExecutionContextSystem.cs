namespace VGame.Battle.Function
{
	[FriendOf(typeof(BattlePlayerComponent))]
	public static class BattleExecutionContextSystem
	{
		public static void InitializeExecutionContext(this BattlePlayerComponent player)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0038;
			IL_0038:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
				((BattlePlayerComponent)(player)).InitializeExecutionContextWithLegacy((BattleLegacyService)(ExprUtility.Multiply((272333977), (-1625637673))));
				return;
			}
			TraceRt.E0((ExprUtility.Xor((960559276), (829134655))));
			goto IL_0038;
		}

		public unsafe static void InitializeExecutionContextWithLegacy(this BattlePlayerComponent player, BattleLegacyService enabledLegacyServices)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_000c;
			}
			goto IL_004d;
			IL_004d:
			num = 2;
			goto IL_000c;
			IL_000c:
			BattleComponent battleComponent2 = default;
			object obj = default;
			BattleExecutionContext battleExecutionContext2 = default;
			Tables tables3 = default;
			BattleLogicTimerService battleLogicTimerService = default;
			BattleExecutionContext battleExecutionContext = default;
			BattlePlayerComponent battlePlayerComponent = default;
			Tables tables2 = default;
			int recordedEndFrame = default;
			while (true)
			{
				object obj2;
				BattlePlayerComponent battlePlayerComponent2;
				BattleExecutionContext battleExecutionContext3;
				Tables tables;
				switch (num)
				{
				case 7:
					obj2 = ((BattleComponent)(battleComponent2)).Engine;
					goto IL_01ce;
				case 5:
				{
					EngineRuntime engine = (EngineRuntime)obj;
					EngineBattleRandomService engineBattleRandomService = new EngineBattleRandomService(battleExecutionContext2, engine);
					LegacyBattleLogService legacyBattleLogService = new LegacyBattleLogService(battleExecutionContext2);
					((BattleExecutionContext)(battleExecutionContext2)).Prepare((tables3), (IBattleTimerService)(battleLogicTimerService), (IBattleRandomService)(engineBattleRandomService), (IBattleLogService)(legacyBattleLogService), (BattleLegacyService)((int)enabledLegacyServices));
					((IBattleWorkerBridge)(BattleThreadHostGate.Bridge)).AttachWorld((BattleExecutionContext)(battleExecutionContext2), (Scene)(((Entity)(player)).DomainScene()));
					battlePlayerComponent2 = player;
					battleExecutionContext3 = battleExecutionContext2;
					if (TraceRt.On)
					{
						battleExecutionContext = battleExecutionContext3;
						battlePlayerComponent = battlePlayerComponent2;
						num = 4;
						continue;
					}
					goto IL_01ec;
				}
				case 8:
				{
					tables3 = tables2;
					BattleProtocolRuntime protocol = ((BattlePlayerComponent)(player)).Protocol;
					FP fixedDeltaTime_Orignal = EngineTime.fixedDeltaTime_Orignal;
					battleExecutionContext2 = new BattleExecutionContext(protocol, ((FP*)((nint)(&fixedDeltaTime_Orignal)))->RawValue)
					{
						RecordedEndFrame = recordedEndFrame
					};
					battleLogicTimerService = new BattleLogicTimerService(battleExecutionContext2);
					BattleComponent battleComponent = ((Entity)(((Entity)(player)).DomainScene())).GetComponent<BattleComponent>();
					if (battleComponent == null)
					{
						battleComponent2 = battleComponent;
						num = 6;
					}
					else
					{
						battleComponent2 = battleComponent;
						num = 7;
					}
					continue;
				}
				case 4:
					battlePlayerComponent2 = battlePlayerComponent;
					battleExecutionContext3 = battleExecutionContext;
					TraceRt.WO((battleExecutionContext3), (506777597));
					goto IL_01ec;
				case 3:
					tables = CfgManager.tables;
					goto IL_01a4;
				case 6:
					obj2 = null;
					goto IL_01ce;
				case 2:
					recordedEndFrame = ((BattlePlayerComponent)(player)).RecordedEndFrame;
					((BattlePlayerComponent)(player)).DisposeExecutionContext();
					tables = CfgManager.LoadedTables;
					if (tables == null)
					{
						tables2 = tables;
						num = 3;
						continue;
					}
					goto IL_01a4;
				case 1:
					{
						battlePlayerComponent.ExecutionContext = battleExecutionContext;
						BattleExecutionContextSystem.RegisterLegacyEventBridges((BattlePlayerComponent)(player), (BattleExecutionContext)(battleExecutionContext2));
						return;
					}
					IL_01ce:
					obj = obj2;
					num = 5;
					continue;
					IL_01a4:
					tables2 = tables;
					num = 8;
					continue;
					IL_01ec:
					battleExecutionContext = battleExecutionContext3;
					battlePlayerComponent = battlePlayerComponent2;
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((99469345));
			goto IL_004d;
		}

		public static void DisposeExecutionContext(this BattlePlayerComponent player)
		{
			int num;
			if (TraceRt.On)
			{
				num = 4;
				goto IL_0008;
			}
			goto IL_00bf;
			IL_00bf:
			num = 1;
			goto IL_0008;
			IL_0008:
			BattleExecutionContext executionContext = default;
			object obj = default;
			BattlePlayerComponent battlePlayerComponent = default;
			while (true)
			{
				BattlePlayerComponent battlePlayerComponent2;
				object obj2;
				switch (num)
				{
				case 2:
					((IBattleWorkerBridge)(BattleThreadHostGate.Bridge)).ReleaseContext((BattleExecutionContext)(executionContext));
					((BattleExecutionContext)(executionContext)).Dispose();
					battlePlayerComponent2 = player;
					obj2 = null;
					if (TraceRt.On)
					{
						obj = obj2;
						battlePlayerComponent = battlePlayerComponent2;
						num = 0;
						continue;
					}
					goto IL_00d7;
				case 1:
					executionContext = player.ExecutionContext;
					if (executionContext != null)
					{
						num = 2;
						continue;
					}
					return;
				case 0:
					battlePlayerComponent2 = battlePlayerComponent;
					obj2 = obj;
					TraceRt.WO((obj2), (ExprUtility.Multiply((-895973741), (-968706192))));
					goto IL_00d7;
				case 3:
					{
						battlePlayerComponent.ExecutionContext = (BattleExecutionContext)obj;
						return;
					}
					IL_00d7:
					obj = obj2;
					battlePlayerComponent = battlePlayerComponent2;
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Add((-665065913), (889469373))));
			goto IL_00bf;
		}

		public static void SubscribeLogicEvent<T>(this BattleExecutionContext context, Action<T> callback, int priority = int.MinValue, bool insertFront = false)
		{
			if (TraceRt.On)
			{
				TraceRt.E2((ExprUtility.Xor((-231748440), (-399535737))), (priority), (insertFront ? 1 : 0));
			}
			if (context != null && callback != null)
			{
				((BattleExecutionContext)(context)).Events.Subscribe(callback, priority, insertFront);
			}
		}

		public static BattleExecutionContext BattleContext(this Entity entity)
		{
			if (entity == null)
			{
				return null;
			}
			int num = 2;
			Scene scene = default;
			BattlePlayerComponent battlePlayerComponent = default;
			while (true)
			{
				switch (num)
				{
				default:
				{
					Scene scene2 = ((Entity)(entity)).DomainScene();
					if (scene2 == null)
					{
						scene = scene2;
						num = 3;
					}
					else
					{
						scene = scene2;
						num = 0;
					}
					break;
				}
				case 1:
					return null;
				case 3:
					return null;
				case 0:
				{
					BattlePlayerComponent battlePlayerComponent2 = ((Entity)(scene)).GetComponent<BattlePlayerComponent>();
					if (battlePlayerComponent2 == null)
					{
						battlePlayerComponent = battlePlayerComponent2;
						num = 1;
					}
					else
					{
						battlePlayerComponent = battlePlayerComponent2;
						num = 4;
					}
					break;
				}
				case 4:
					return ((BattlePlayerComponent)(battlePlayerComponent)).Context;
				}
			}
		}

		internal static bool TryRunExclusiveLogicFromMain(this BattleExecutionContext context, string operation, System.Action action, bool readOnly = false)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_0008;
			}
			goto IL_0052;
			IL_0052:
			num = 1;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 1:
					num = ((context != null && action != null) ? 2 : 0);
					continue;
				case 2:
					return ((IBattleWorkerBridge)(BattleThreadHostGate.Bridge)).RunExclusiveLogic((BattleExecutionContext)(context), (string)(operation), (System.Action)(action), ((readOnly ? ((byte)1) : ((byte)0))) != 0);
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
				break;
			}
			TraceRt.E1((ExprUtility.Multiply((-37453933), (1467456624))), (readOnly ? 1 : 0));
			goto IL_0052;
		}

		public static BattleExecutionContext BattleContext(this Node node)
		{
			int num;
			if (node != null)
			{
				num = 2;
				goto IL_0008;
			}
			object obj = null;
			goto IL_0047;
			IL_0008:
			object obj4 = default;
			object obj2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return null;
				case 3:
				{
					object obj3 = obj4;
					if (obj3 == null)
					{
						obj2 = obj3;
						num = 0;
					}
					else
					{
						obj2 = obj3;
						num = 1;
					}
					continue;
				}
				case 1:
					return ((Entity)(obj2)).BattleContext();
				}
				break;
			}
			obj = ((Node)(node)).GraphAgent<Entity>();
			goto IL_0047;
			IL_0047:
			obj4 = obj;
			num = 3;
			goto IL_0008;
		}

		public static IBattleTimerService BattleTimer(this Node node)
		{
			int num = 1;
			IBattleTimerService battleTimerService;
			object obj = default;
			BattleExecutionContext battleExecutionContext3 = default;
			object obj4 = default;
			BattleExecutionContext battleExecutionContext2 = default;
			while (true)
			{
				object obj2;
				object obj3;
				switch (num)
				{
				case 6:
					obj2 = null;
					goto IL_00e0;
				case 2:
					battleTimerService = (IBattleTimerService)obj;
					if (battleTimerService == null)
					{
						num = 4;
						continue;
					}
					goto IL_008e;
				case 5:
					obj3 = null;
					goto IL_00ba;
				default:
				{
					BattleExecutionContext battleExecutionContext4 = ((Node)(node)).BattleContext();
					if (battleExecutionContext4 == null)
					{
						battleExecutionContext3 = battleExecutionContext4;
						num = 5;
					}
					else
					{
						battleExecutionContext3 = battleExecutionContext4;
						num = 7;
					}
					continue;
				}
				case 0:
					battleTimerService = (IBattleTimerService)obj4;
					goto IL_008e;
				case 7:
					obj3 = ((BattleExecutionContext)(battleExecutionContext3)).Timer;
					goto IL_00ba;
				case 3:
					obj2 = ((BattleExecutionContext)(battleExecutionContext2)).Timer;
					goto IL_00e0;
				case 4:
					{
						BattleExecutionContext battleExecutionContext = BattleExecutionContext.Current;
						if (battleExecutionContext == null)
						{
							battleExecutionContext2 = battleExecutionContext;
							num = 6;
						}
						else
						{
							battleExecutionContext2 = battleExecutionContext;
							num = 3;
						}
						continue;
					}
					IL_008e:
					if (battleTimerService == null)
					{
						battleTimerService = UnboundBattleTimerService.Instance;
					}
					break;
					IL_00e0:
					obj4 = obj2;
					num = 0;
					continue;
					IL_00ba:
					obj = obj3;
					num = 2;
					continue;
				}
				break;
			}
			return battleTimerService;
		}

		public static IBattleTimerService BattleTimer(this Entity entity)
		{
			int num = 2;
			object obj4 = default;
			BattleExecutionContext battleExecutionContext3 = default;
			BattleExecutionContext battleExecutionContext2 = default;
			object obj3 = default;
			while (true)
			{
				IBattleTimerService battleTimerService;
				object obj2;
				object obj;
				switch (num)
				{
				case 1:
					battleTimerService = (IBattleTimerService)obj4;
					goto IL_0072;
				case 4:
					obj2 = null;
					goto IL_00ba;
				case 0:
					obj = null;
					break;
				default:
				{
					BattleExecutionContext battleExecutionContext4 = ((Entity)(entity)).BattleContext();
					if (battleExecutionContext4 == null)
					{
						battleExecutionContext3 = battleExecutionContext4;
						num = 4;
					}
					else
					{
						battleExecutionContext3 = battleExecutionContext4;
						num = 7;
					}
					continue;
				}
				case 5:
					obj = ((BattleExecutionContext)(battleExecutionContext2)).Timer;
					break;
				case 6:
					battleTimerService = (IBattleTimerService)obj3;
					if (battleTimerService == null)
					{
						num = 3;
						continue;
					}
					goto IL_0072;
				case 7:
					obj2 = ((BattleExecutionContext)(battleExecutionContext3)).Timer;
					goto IL_00ba;
				case 3:
					{
						BattleExecutionContext battleExecutionContext = BattleExecutionContext.Current;
						if (battleExecutionContext == null)
						{
							battleExecutionContext2 = battleExecutionContext;
							num = 0;
						}
						else
						{
							battleExecutionContext2 = battleExecutionContext;
							num = 5;
						}
						continue;
					}
					IL_00ba:
					obj3 = obj2;
					num = 6;
					continue;
					IL_0072:
					if (battleTimerService == null)
					{
						battleTimerService = UnboundBattleTimerService.Instance;
					}
					return battleTimerService;
				}
				obj4 = obj;
				num = 1;
			}
		}

		public static IBattleRandomService BattleRandom(this Entity entity)
		{
			int num;
			if (TraceRt.On)
			{
				num = 12;
				goto IL_0008;
			}
			goto IL_0148;
			IL_0148:
			num = 1;
			goto IL_0008;
			IL_0008:
			object obj9 = default;
			Scene scene = default;
			object obj3 = default;
			BattleExecutionContext battleExecutionContext = default;
			BattleComponent battleComponent2 = default;
			object obj4 = default;
			BattleExecutionContext battleExecutionContext2 = default;
			object obj7 = default;
			object context = default;
			object engine = default;
			while (true)
			{
				BattleExecutionContext battleExecutionContext3;
				object obj5;
				object obj6;
				object obj;
				switch (num)
				{
				case 3:
				{
					object obj8 = obj9;
					Scene scene2 = ((Entity)(entity)).DomainScene();
					if (scene2 == null)
					{
						scene = scene2;
						obj3 = obj8;
						num = 5;
					}
					else
					{
						scene = scene2;
						obj3 = obj8;
						num = 2;
					}
					continue;
				}
				case 10:
					return ((BattleExecutionContext)(battleExecutionContext)).Random;
				case 6:
					if (entity == null)
					{
						obj9 = null;
						num = 9;
					}
					else
					{
						obj9 = null;
						num = 3;
					}
					continue;
				case 2:
				{
					object obj2 = obj3;
					BattleComponent battleComponent = ((Entity)(scene)).GetComponent<BattleComponent>();
					if (battleComponent == null)
					{
						battleComponent2 = battleComponent;
						obj4 = obj2;
						num = 4;
					}
					else
					{
						battleComponent2 = battleComponent;
						obj4 = obj2;
						num = 0;
					}
					continue;
				}
				case 14:
					battleExecutionContext3 = BattleExecutionContext.Current;
					goto IL_017c;
				case 4:
					obj5 = obj4;
					obj6 = null;
					goto IL_01ea;
				case 5:
					obj5 = obj3;
					obj6 = null;
					goto IL_01ea;
				case 11:
					obj = ((BattleExecutionContext)(battleExecutionContext)).Random;
					goto IL_0188;
				case 1:
					battleExecutionContext3 = ((Entity)(entity)).BattleContext();
					if (battleExecutionContext3 == null)
					{
						battleExecutionContext2 = battleExecutionContext3;
						num = 14;
						continue;
					}
					goto IL_017c;
				case 9:
					obj5 = obj9;
					obj6 = null;
					goto IL_01ea;
				case 7:
					num = ((obj7 != null) ? 10 : 6);
					continue;
				case 0:
					obj5 = obj4;
					obj6 = ((BattleComponent)(battleComponent2)).Engine;
					goto IL_01ea;
				case 13:
					battleExecutionContext = battleExecutionContext2;
					if (battleExecutionContext != null)
					{
						num = 11;
						continue;
					}
					obj = null;
					goto IL_0188;
				case 8:
					{
						return new EngineBattleRandomService((BattleExecutionContext)context, (EngineRuntime)engine);
					}
					IL_017c:
					battleExecutionContext2 = battleExecutionContext3;
					num = 13;
					continue;
					IL_0188:
					obj7 = obj;
					num = 7;
					continue;
					IL_01ea:
					engine = obj6;
					context = obj5;
					num = 8;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Xor((856665170), (591559163))));
			goto IL_0148;
		}

		public static IBattleRandomService BattleRandom(this Node node)
		{
			int num;
			if (TraceRt.On)
			{
				num = 11;
				goto IL_000b;
			}
			goto IL_009a;
			IL_009a:
			num = 2;
			goto IL_000b;
			IL_000b:
			BattleExecutionContext battleExecutionContext = default;
			object obj7 = default;
			object obj5 = default;
			BattleExecutionContext battleExecutionContext3 = default;
			object obj9 = default;
			object context = default;
			object engine = default;
			Graph graph = default;
			object obj = default;
			while (true)
			{
				object obj3;
				object obj2;
				object obj6;
				IBattleRandomService battleRandomService;
				object obj4;
				switch (num)
				{
				case 2:
				{
					BattleExecutionContext battleExecutionContext2 = ((Node)(node)).BattleContext();
					if (battleExecutionContext2 == null)
					{
						battleExecutionContext = battleExecutionContext2;
						num = 12;
					}
					else
					{
						battleExecutionContext = battleExecutionContext2;
						num = 8;
					}
					continue;
				}
				case 4:
					obj3 = obj7;
					obj2 = null;
					goto IL_01ef;
				case 0:
					obj3 = obj5;
					obj2 = null;
					goto IL_01ef;
				case 5:
					obj6 = null;
					goto IL_01aa;
				case 14:
				{
					BattleExecutionContext battleExecutionContext4 = BattleExecutionContext.Current;
					if (battleExecutionContext4 == null)
					{
						battleExecutionContext3 = battleExecutionContext4;
						num = 5;
					}
					else
					{
						battleExecutionContext3 = battleExecutionContext4;
						num = 1;
					}
					continue;
				}
				case 6:
					battleRandomService = (IBattleRandomService)obj9;
					goto IL_00b8;
				case 12:
					obj4 = null;
					goto IL_0184;
				case 1:
					obj6 = ((BattleExecutionContext)(battleExecutionContext3)).Random;
					goto IL_01aa;
				case 7:
					battleRandomService = new EngineBattleRandomService((BattleExecutionContext)context, (EngineRuntime)engine);
					goto IL_01fe;
				case 10:
				{
					object obj8 = obj5;
					Graph graph2 = ((Node)(node)).graph;
					if (graph2 == null)
					{
						graph = graph2;
						obj7 = obj8;
						num = 4;
					}
					else
					{
						graph = graph2;
						obj7 = obj8;
						num = 13;
					}
					continue;
				}
				case 13:
					obj3 = obj7;
					obj2 = ((Graph)(graph)).engine;
					goto IL_01ef;
				case 3:
					if (node == null)
					{
						obj5 = null;
						num = 0;
					}
					else
					{
						obj5 = null;
						num = 10;
					}
					continue;
				case 8:
					obj4 = ((BattleExecutionContext)(battleExecutionContext)).Random;
					goto IL_0184;
				case 9:
					{
						battleRandomService = (IBattleRandomService)obj;
						if (battleRandomService == null)
						{
							num = 14;
							continue;
						}
						goto IL_00b8;
					}
					IL_01ef:
					engine = obj2;
					context = obj3;
					num = 7;
					continue;
					IL_01aa:
					obj9 = obj6;
					num = 6;
					continue;
					IL_0184:
					obj = obj4;
					num = 9;
					continue;
					IL_00b8:
					if (battleRandomService == null)
					{
						num = 3;
						continue;
					}
					goto IL_01fe;
					IL_01fe:
					return battleRandomService;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Xor((-968966929), (-869431933))));
			goto IL_009a;
		}

		public static IBattleRandomService BattleRandom(this ITaskSystem taskSystem)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_007f;
			IL_007f:
			num = 14;
			goto IL_0008;
			IL_0008:
			object obj5 = default;
			BattleExecutionContext battleExecutionContext4 = default;
			object context = default;
			object engine = default;
			object obj9 = default;
			BattleExecutionContext battleExecutionContext2 = default;
			object obj3 = default;
			object obj4 = default;
			while (true)
			{
				object obj2;
				object obj;
				object obj7;
				object obj8;
				IBattleRandomService battleRandomService;
				object obj6;
				switch (num)
				{
				case 13:
					if (taskSystem == null)
					{
						obj5 = null;
						num = 0;
					}
					else
					{
						obj5 = null;
						num = 4;
					}
					continue;
				case 7:
					obj2 = ((ITaskSystem)(taskSystem)).agent;
					goto IL_0162;
				case 2:
					obj = ((BattleExecutionContext)(battleExecutionContext4)).Random;
					goto IL_0186;
				case 14:
					if (taskSystem != null)
					{
						num = 7;
						continue;
					}
					obj2 = null;
					goto IL_0162;
				case 4:
					obj7 = obj5;
					obj8 = ((ITaskSystem)(taskSystem)).engine;
					goto IL_01d4;
				case 8:
					battleRandomService = new EngineBattleRandomService((BattleExecutionContext)context, (EngineRuntime)engine);
					goto IL_01e3;
				case 5:
					battleRandomService = (IBattleRandomService)obj9;
					if (battleRandomService == null)
					{
						num = 3;
						continue;
					}
					goto IL_00df;
				case 10:
					obj6 = ((BattleExecutionContext)(battleExecutionContext2)).Random;
					goto IL_01ad;
				case 0:
					obj7 = obj5;
					obj8 = null;
					goto IL_01d4;
				case 6:
					obj6 = null;
					goto IL_01ad;
				case 11:
				{
					BattleExecutionContext battleExecutionContext3 = ((Entity)(obj3 as Entity)).BattleContext();
					if (battleExecutionContext3 == null)
					{
						battleExecutionContext4 = battleExecutionContext3;
						num = 9;
					}
					else
					{
						battleExecutionContext4 = battleExecutionContext3;
						num = 2;
					}
					continue;
				}
				case 12:
					battleRandomService = (IBattleRandomService)obj4;
					goto IL_00df;
				case 3:
				{
					BattleExecutionContext battleExecutionContext = BattleExecutionContext.Current;
					if (battleExecutionContext == null)
					{
						battleExecutionContext2 = battleExecutionContext;
						num = 6;
					}
					else
					{
						battleExecutionContext2 = battleExecutionContext;
						num = 10;
					}
					continue;
				}
				case 9:
					{
						obj = null;
						goto IL_0186;
					}
					IL_0162:
					obj3 = obj2;
					num = 11;
					continue;
					IL_01ad:
					obj4 = obj6;
					num = 12;
					continue;
					IL_0186:
					obj9 = obj;
					num = 5;
					continue;
					IL_00df:
					if (battleRandomService == null)
					{
						num = 13;
						continue;
					}
					goto IL_01e3;
					IL_01e3:
					return battleRandomService;
					IL_01d4:
					engine = obj8;
					context = obj7;
					num = 8;
					continue;
				}
				break;
			}
			TraceRt.E0((60974955));
			goto IL_007f;
		}

		public static Tables BattleTables(this Entity entity)
		{
			int num;
			if (TraceRt.On)
			{
				num = 4;
				goto IL_0008;
			}
			goto IL_00d3;
			IL_00d3:
			num = 3;
			goto IL_0008;
			IL_0008:
			BattleExecutionContext battleExecutionContext3 = default;
			object obj2 = default;
			BattleExecutionContext battleExecutionContext2 = default;
			while (true)
			{
				object obj;
				BattleExecutionContext battleExecutionContext;
				switch (num)
				{
				case 2:
					obj = ((BattleConfigSnapshot)(((BattleExecutionContext)(battleExecutionContext3)).Config)).Tables;
					goto IL_0155;
				case 9:
					if (((BattleConfigSnapshot)(((BattleExecutionContext)(battleExecutionContext3)).Config)).Frozen)
					{
						num = 8;
						continue;
					}
					goto IL_0079;
				case 6:
					if (obj2 is Tables result)
					{
						return result;
					}
					if (battleExecutionContext3 != null)
					{
						num = 9;
						continue;
					}
					goto IL_0079;
				case 7:
					battleExecutionContext3 = battleExecutionContext2;
					if (battleExecutionContext3 != null)
					{
						num = 2;
						continue;
					}
					obj = null;
					goto IL_0155;
				case 5:
					((BattleExecutionContext)(battleExecutionContext3)).RecordLegacyAccess((BattleLegacyService)(8));
					goto IL_00a4;
				case 3:
					battleExecutionContext = ((Entity)(entity)).BattleContext();
					if (battleExecutionContext == null)
					{
						battleExecutionContext2 = battleExecutionContext;
						num = 1;
						continue;
					}
					goto IL_0149;
				case 1:
					battleExecutionContext = BattleExecutionContext.Current;
					goto IL_0149;
				case 8:
					throw new InvalidOperationException("Frozen battle config snapshot is unavailable.");
				case 0:
					{
						return CfgManager.tables;
					}
					IL_00a4:
					num = 0;
					continue;
					IL_0149:
					battleExecutionContext2 = battleExecutionContext;
					num = 7;
					continue;
					IL_0155:
					obj2 = obj;
					num = 6;
					continue;
					IL_0079:
					if (battleExecutionContext3 != null)
					{
						num = 5;
						continue;
					}
					goto IL_00a4;
				}
				break;
			}
			TraceRt.E0((0x61CA2F9 ^ 388506303));
			goto IL_00d3;
		}

		public static FP BattleMainFixedTime(this Entity entity)
		{
			int num = 2;
			BattleExecutionContext battleExecutionContext2 = default;
			BattleExecutionContext battleExecutionContext = default;
			while (true)
			{
				BattleExecutionContext battleExecutionContext3;
				switch (num)
				{
				default:
					battleExecutionContext3 = ((Entity)(entity)).BattleContext();
					if (battleExecutionContext3 == null)
					{
						battleExecutionContext2 = battleExecutionContext3;
						num = 3;
						break;
					}
					goto IL_0086;
				case 3:
					battleExecutionContext3 = BattleExecutionContext.Current;
					goto IL_0086;
				case 1:
					return FP.FromRaw((((BattleMainClock)(((BattleClock)(((BattleExecutionContext)(battleExecutionContext)).Clock)).Main)).SourceFixedTimeRaw));
				case 0:
					{
						battleExecutionContext = battleExecutionContext2;
						if (battleExecutionContext != null)
						{
							num = 1;
							break;
						}
						return ET.Game.FixedTime;
					}
					IL_0086:
					battleExecutionContext2 = battleExecutionContext3;
					num = 0;
					break;
				}
			}
		}

		public static FP BattleMainFixedTime(this Node node)
		{
			int num;
			if (node != null)
			{
				num = 1;
				goto IL_0008;
			}
			object obj = null;
			goto IL_0035;
			IL_0008:
			object obj2 = default;
			switch (num)
			{
			case 0:
				return ((Entity)(obj2)).BattleMainFixedTime();
			}
			obj = ((Node)(node)).GraphAgent<Entity>();
			goto IL_0035;
			IL_0035:
			obj2 = obj;
			num = 0;
			goto IL_0008;
		}

		public static FP BattleMainFixedTime(this ITaskSystem taskSystem)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_0008;
			}
			goto IL_0066;
			IL_0066:
			num = 0;
			goto IL_0008;
			IL_0008:
			object obj = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 0:
					if (taskSystem == null)
					{
						obj2 = null;
						goto IL_006e;
					}
					num = 1;
					continue;
				case 1:
					obj2 = ((ITaskSystem)(taskSystem)).agent;
					goto IL_006e;
				case 2:
					{
						return ((Entity)(obj as Entity)).BattleMainFixedTime();
					}
					IL_006e:
					obj = obj2;
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.E0((337535361));
			goto IL_0066;
		}

		public static FP BattleFixedDeltaTime(this Entity entity)
		{
			int num = 2;
			BattleExecutionContext battleExecutionContext3 = default;
			BattleExecutionContext battleExecutionContext2 = default;
			while (true)
			{
				BattleExecutionContext battleExecutionContext;
				switch (num)
				{
				case 0:
					battleExecutionContext = BattleExecutionContext.Current;
					goto IL_0095;
				case 4:
					return FP.FromRaw((((BattleLogicClock)(((BattleClock)(((BattleExecutionContext)(battleExecutionContext3)).Clock)).Logic)).OriginalFixedDeltaRaw));
				case 3:
					battleExecutionContext3 = battleExecutionContext2;
					num = ((battleExecutionContext3 == null) ? 1 : 4);
					break;
				default:
					battleExecutionContext = ((Entity)(entity)).BattleContext();
					if (battleExecutionContext == null)
					{
						battleExecutionContext2 = battleExecutionContext;
						num = 0;
						break;
					}
					goto IL_0095;
				case 1:
					{
						return EngineTime.fixedDeltaTime;
					}
					IL_0095:
					battleExecutionContext2 = battleExecutionContext;
					num = 3;
					break;
				}
			}
		}

		public static FP BattleTimeScale(this Entity entity)
		{
			int num = 3;
			BattleExecutionContext battleExecutionContext = default;
			BattleExecutionContext battleExecutionContext3 = default;
			while (true)
			{
				BattleExecutionContext battleExecutionContext2;
				switch (num)
				{
				case 4:
					battleExecutionContext = battleExecutionContext3;
					num = ((battleExecutionContext != null) ? 1 : 2);
					break;
				case 0:
					battleExecutionContext2 = BattleExecutionContext.Current;
					goto IL_0073;
				default:
					battleExecutionContext2 = ((Entity)(entity)).BattleContext();
					if (battleExecutionContext2 == null)
					{
						battleExecutionContext3 = battleExecutionContext2;
						num = 0;
						break;
					}
					goto IL_0073;
				case 2:
					return EngineTime.timeScale;
				case 1:
					{
						return FP.FromRaw((((BattleLogicClock)(((BattleClock)(((BattleExecutionContext)(battleExecutionContext)).Clock)).Logic)).TimeScaleRaw));
					}
					IL_0073:
					battleExecutionContext3 = battleExecutionContext2;
					num = 4;
					break;
				}
			}
		}

		public static FP BattleOriginalFixedDeltaTime(this Entity entity)
		{
			int num = 0;
			BattleExecutionContext battleExecutionContext = default;
			BattleExecutionContext battleExecutionContext2 = default;
			while (true)
			{
				BattleExecutionContext battleExecutionContext3;
				switch (num)
				{
				case 3:
					return FP.FromRaw((((BattleLogicClock)(((BattleClock)(((BattleExecutionContext)(battleExecutionContext)).Clock)).Logic)).OriginalFixedDeltaRaw));
				default:
					battleExecutionContext3 = ((Entity)(entity)).BattleContext();
					if (battleExecutionContext3 == null)
					{
						battleExecutionContext2 = battleExecutionContext3;
						num = 1;
						break;
					}
					goto IL_0086;
				case 1:
					battleExecutionContext3 = BattleExecutionContext.Current;
					goto IL_0086;
				case 2:
					{
						battleExecutionContext = battleExecutionContext2;
						if (battleExecutionContext != null)
						{
							num = 3;
							break;
						}
						return EngineTime.fixedDeltaTime_Orignal;
					}
					IL_0086:
					battleExecutionContext2 = battleExecutionContext3;
					num = 2;
					break;
				}
			}
		}

		public static void AssertLogicDomain(this Entity entity, string operation)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0036;
			IL_0036:
			num = 1;
			goto IL_0008;
			IL_0008:
			BattleExecutionContext battleExecutionContext3 = default;
			BattleExecutionContext battleExecutionContext = default;
			while (true)
			{
				BattleExecutionContext battleExecutionContext4;
				switch (num)
				{
				case 4:
					battleExecutionContext4 = BattleExecutionContext.Current;
					goto IL_008c;
				case 1:
					battleExecutionContext4 = ((Entity)(entity)).BattleContext();
					if (battleExecutionContext4 == null)
					{
						battleExecutionContext3 = battleExecutionContext4;
						num = 4;
						continue;
					}
					goto IL_008c;
				case 2:
				{
					BattleExecutionContext battleExecutionContext2 = battleExecutionContext3;
					if (battleExecutionContext2 == null)
					{
						battleExecutionContext = battleExecutionContext2;
						num = 5;
					}
					else
					{
						battleExecutionContext = battleExecutionContext2;
						num = 3;
					}
					continue;
				}
				case 5:
					return;
				case 3:
					{
						((BattleThreadGuard)(((BattleExecutionContext)(battleExecutionContext)).ThreadGuard)).AssertLogicDomain((string)(operation));
						return;
					}
					IL_008c:
					battleExecutionContext3 = battleExecutionContext4;
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.E0((48663239));
			goto IL_0036;
		}

		public static bool IsRecordReplay(this Entity entity)
		{
			int num = ((entity != null) ? 5 : 1);
			BattlePlayerComponent battlePlayerComponent = default;
			object obj3 = default;
			Entity entity2 = default;
			object obj = default;
			while (true)
			{
				object obj4;
				object obj2;
				switch (num)
				{
				case 6:
					battlePlayerComponent = (BattlePlayerComponent)obj3;
					if (battlePlayerComponent == null)
					{
						obj4 = null;
						goto IL_011e;
					}
					num = 8;
					break;
				case 2:
					return ((BattleStateComponent)(((BattlePlayerComponent)(battlePlayerComponent)).BattleStateComp)).IsRecordMode;
				case 7:
					obj2 = ((Entity)(entity2)).GetComponent<BattlePlayerComponent>();
					goto IL_0112;
				case 4:
				{
					Entity entity3 = ((Entity)(entity)).Domain;
					if (entity3 == null)
					{
						entity2 = entity3;
						num = 3;
					}
					else
					{
						entity2 = entity3;
						num = 7;
					}
					break;
				}
				case 5:
					obj2 = entity as BattlePlayerComponent;
					if (obj2 == null)
					{
						obj3 = obj2;
						num = 4;
						break;
					}
					goto IL_0112;
				case 8:
					obj4 = ((BattlePlayerComponent)(battlePlayerComponent)).BattleStateComp;
					goto IL_011e;
				case 3:
					obj2 = null;
					goto IL_0112;
				case 0:
					num = ((obj == null) ? 9 : 2);
					break;
				default:
					return (byte)(0) != 0;
				case 9:
					{
						return (byte)(0) != 0;
					}
					IL_0112:
					obj3 = obj2;
					num = 6;
					break;
					IL_011e:
					obj = obj4;
					num = 0;
					break;
				}
			}
		}

		public static bool IsBattlePaused(this Entity entity)
		{
			int num = 0;
			BattleExecutionContext battleExecutionContext3 = default;
			BattleExecutionContext battleExecutionContext2 = default;
			while (true)
			{
				BattleExecutionContext battleExecutionContext;
				switch (num)
				{
				default:
					battleExecutionContext = ((Entity)(entity)).BattleContext();
					if (battleExecutionContext == null)
					{
						battleExecutionContext3 = battleExecutionContext;
						num = 4;
						break;
					}
					goto IL_0074;
				case 2:
					battleExecutionContext2 = battleExecutionContext3;
					num = ((battleExecutionContext2 == null) ? 3 : 1);
					break;
				case 1:
					return ((BattleExecutionContext)(battleExecutionContext2)).IsPaused;
				case 4:
					battleExecutionContext = BattleExecutionContext.Current;
					goto IL_0074;
				case 3:
					{
						return (byte)(0) != 0;
					}
					IL_0074:
					battleExecutionContext3 = battleExecutionContext;
					num = 2;
					break;
				}
			}
		}

		public static void SetBattlePaused(this Entity entity, bool paused)
		{
			int num = 4;
			BattleExecutionContext battleExecutionContext3 = default;
			BattleExecutionContext battleExecutionContext = default;
			while (true)
			{
				BattleExecutionContext battleExecutionContext4;
				switch (num)
				{
				case 0:
					battleExecutionContext4 = BattleExecutionContext.Current;
					goto IL_005a;
				default:
					battleExecutionContext4 = ((Entity)(entity)).BattleContext();
					if (battleExecutionContext4 == null)
					{
						battleExecutionContext3 = battleExecutionContext4;
						num = 0;
						break;
					}
					goto IL_005a;
				case 2:
					return;
				case 3:
				{
					BattleExecutionContext battleExecutionContext2 = battleExecutionContext3;
					if (battleExecutionContext2 == null)
					{
						battleExecutionContext = battleExecutionContext2;
						num = 2;
					}
					else
					{
						battleExecutionContext = battleExecutionContext2;
						num = 1;
					}
					break;
				}
				case 1:
					{
						((BattleExecutionContext)(battleExecutionContext)).SetPaused(((paused ? ((byte)1) : ((byte)0))) != 0);
						return;
					}
					IL_005a:
					battleExecutionContext3 = battleExecutionContext4;
					num = 3;
					break;
				}
			}
		}

		private static void RegisterLegacyEventBridges(BattlePlayerComponent player, BattleExecutionContext context)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0018;
			IL_0018:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
				((BattleEventBus)(((BattleExecutionContext)(context)).Events)).Subscribe((Action<Evt_TLTickFinish>)((Action<Evt_TLTickFinish>)((Evt_TLTickFinish battleEvent) =>
				{
					int num2;
					if (TraceRt.On)
					{
						num2 = 3;
						goto IL_000b;
					}
					goto IL_0085;
					IL_0085:
					num2 = 4;
					goto IL_000b;
					IL_000b:
					Unit unit = default;
					EventDispatcherComponent eventDispatcherComponent = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							return;
						case 4:
						{
							((BattleExecutionContext)(context)).RecordLegacyAccess((BattleLegacyService)(ExprUtility.Xor((-2097817526), (-2097817525))));
							Unit unit2 = battleEvent.unit;
							if (unit2 == null)
							{
								unit = unit2;
								num2 = 2;
							}
							else
							{
								unit = unit2;
								num2 = 0;
							}
							continue;
						}
						case 0:
						{
							EventDispatcherComponent eventDispatcherComponent2 = ((Entity)(unit)).GetComponent<EventDispatcherComponent>();
							if (eventDispatcherComponent2 == null)
							{
								eventDispatcherComponent = eventDispatcherComponent2;
								num2 = 5;
							}
							else
							{
								eventDispatcherComponent = eventDispatcherComponent2;
								num2 = 1;
							}
							continue;
						}
						case 5:
							return;
						case 1:
							((EventDispatcher)(((EventDispatcherComponent)(eventDispatcherComponent)).Dispatcher)).FireLogicEvent((battleEvent));
							return;
						}
						break;
					}
					TraceRt.E0((453040948));
					goto IL_0085;
				})), (-2147483648), (((byte)(0))) != 0);
				return;
			}
			TraceRt.E0((369512144));
			goto IL_0018;
		}
	}
}
