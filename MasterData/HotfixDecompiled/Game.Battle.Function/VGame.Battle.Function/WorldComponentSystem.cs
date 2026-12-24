namespace VGame.Battle.Function
{
	[FriendOf(typeof(WorldComponent))]
	public static class WorldComponentSystem
	{
		[EntitySystem]
		public class VGame_Battle_Model_WorldComponent_AwakeSystem : AwakeSystem<WorldComponent>
		{
			protected override void Awake(WorldComponent self)
			{
				WorldComponentSystem.Awake((WorldComponent)(self));
			}
		}

		[EntitySystem]
		public class VGame_Battle_Model_WorldComponent_DestroySystem : DestroySystem<WorldComponent>
		{
			protected override void Destroy(WorldComponent self)
			{
				WorldComponentSystem.Destroy((WorldComponent)(self));
			}
		}

		public static int MaxShowcaseTickPerFrame = 2;

		[EntitySystem]
		private static void Awake(this WorldComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0032;
			IL_0032:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				((EventDispatcherComponent)(((Entity)(((Entity)(self)).CurrentScene())).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_PreLateUpdate>)(new Action<Evt_PreLateUpdate>(self.PreLateUpdate)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
				return;
			}
			TraceRt.E0((31762044));
			goto IL_0032;
		}

		[EntitySystem]
		private static void Destroy(this WorldComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_00c7;
			IL_00c7:
			num = 4;
			goto IL_0008;
			IL_0008:
			WorldComponent worldComponent3 = default;
			long num4 = default;
			WorldComponent worldComponent4 = default;
			FP fP = default;
			int num2 = default;
			WorldComponent worldComponent = default;
			while (true)
			{
				WorldComponent worldComponent2;
				long num3;
				WorldComponent worldComponent5;
				FP fP2;
				WorldComponent worldComponent6;
				int num5;
				switch (num)
				{
				case 6:
					worldComponent2 = worldComponent3;
					num3 = TraceRt.WL((num4), (816439519 ^ 0x3F80A863));
					goto IL_016b;
				case 1:
					worldComponent5 = worldComponent4;
					fP2 = __TraceHelpers.W_FP((fP), (ExprUtility.Add((1391359835), (-1175935875))));
					goto IL_0186;
				case 2:
					worldComponent4.PendingWorldFrames = fP;
					worldComponent6 = self;
					num5 = ExprUtility.Multiply((-1691519837), (0));
					if (TraceRt.On)
					{
						num2 = num5;
						worldComponent = worldComponent6;
						num = 5;
						continue;
					}
					goto IL_01a3;
				case 5:
					worldComponent6 = worldComponent;
					num5 = TraceRt.WI((num2), (244591914));
					goto IL_01a3;
				case 7:
					worldComponent3.TickCount = num4;
					worldComponent5 = self;
					fP2 = FP.Zero;
					if (TraceRt.On)
					{
						fP = fP2;
						worldComponent4 = worldComponent5;
						num = 1;
						continue;
					}
					goto IL_0186;
				case 4:
					((WorldComponent)(self)).UnregisterMainThreadFixedUpdateTick();
					((EventDispatcherComponent)(((Entity)(((Entity)(self)).CurrentScene())).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_PreLateUpdate>)(new Action<Evt_PreLateUpdate>(self.PreLateUpdate)));
					worldComponent2 = self;
					num3 = 0;
					if (TraceRt.On)
					{
						num4 = num3;
						worldComponent3 = worldComponent2;
						num = 6;
						continue;
					}
					goto IL_016b;
				case 3:
					{
						worldComponent.ShowcaseTickInFrame = num2;
						return;
					}
					IL_0186:
					fP = fP2;
					worldComponent4 = worldComponent5;
					num = 2;
					continue;
					IL_016b:
					num4 = num3;
					worldComponent3 = worldComponent2;
					num = 7;
					continue;
					IL_01a3:
					num2 = num5;
					worldComponent = worldComponent6;
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Multiply((2083955481), (-1713821481))));
			goto IL_00c7;
		}

		public static void UnregisterMainThreadFixedUpdateTick(this WorldComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_002f;
			IL_002f:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
			{
				EventDispatcherComponent eventDispatcherComponent = ((Entity)(self)).RootDispatcher();
				((EventDispatcherComponent)(eventDispatcherComponent)).UnRegisterEvent<Evt_FixedUpdate>((System.Action)(new System.Action(self.EnterFrame)));
				((EventDispatcherComponent)(eventDispatcherComponent)).UnRegisterEvent<Evt_FixedUpdate>((System.Action)(new System.Action(self.EnterFrameShowcase)));
				return;
			}
			}
			TraceRt.E0((413610576));
			goto IL_002f;
		}

		public static void ResetForBattleStart(this WorldComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_006d;
			IL_006d:
			num = 4;
			goto IL_0008;
			IL_0008:
			WorldComponent worldComponent = default;
			FP fP = default;
			long num2 = default;
			WorldComponent worldComponent2 = default;
			while (true)
			{
				WorldComponent worldComponent3;
				FP fP2;
				WorldComponent worldComponent4;
				long num3;
				switch (num)
				{
				case 3:
					worldComponent3 = worldComponent;
					fP2 = __TraceHelpers.W_FP((fP), (123386784));
					goto IL_00e0;
				case 4:
					worldComponent4 = self;
					num3 = ExprUtility.Multiply((-1691519837), (0));
					if (TraceRt.On)
					{
						num2 = num3;
						worldComponent2 = worldComponent4;
						num = 1;
						continue;
					}
					goto IL_00c5;
				case 1:
					worldComponent4 = worldComponent2;
					num3 = TraceRt.WL((num2), (356408678));
					goto IL_00c5;
				case 0:
					worldComponent2.TickCount = num2;
					worldComponent3 = self;
					fP2 = FP.Zero;
					if (TraceRt.On)
					{
						fP = fP2;
						worldComponent = worldComponent3;
						num = 3;
						continue;
					}
					goto IL_00e0;
				case 5:
					{
						worldComponent.PendingWorldFrames = fP;
						return;
					}
					IL_00e0:
					fP = fP2;
					worldComponent = worldComponent3;
					num = 5;
					continue;
					IL_00c5:
					num2 = num3;
					worldComponent2 = worldComponent4;
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E0((236043717));
			goto IL_006d;
		}

		public unsafe static void EnterFrame(this WorldComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 8;
				goto IL_000c;
			}
			goto IL_04ce;
			IL_04ce:
			num = 27;
			goto IL_000c;
			IL_000c:
			EventDispatcherComponent eventDispatcherComponent2 = default;
			FP fP5 = default;
			BattlePlayerComponent battlePlayerComponent2 = default;
			TimeScaleComponent timeScaleComponent2 = default;
			BattleExecutionContext battleExecutionContext = default;
			object obj = default;
			BattleLogicClock battleLogicClock = default;
			FP fP2 = default;
			WorldComponent worldComponent2 = default;
			UnitComponent unitComponent = default;
			TeamComponent teamComponent = default;
			FP fP4 = default;
			bool flag = default;
			FP fP7 = default;
			int num2 = default;
			int num3 = default;
			WorldComponent worldComponent3 = default;
			FP fP3 = default;
			int recordedEndFrame = default;
			while (true)
			{
				object obj2;
				WorldComponent worldComponent;
				FP fP;
				FP fP8;
				WorldComponent worldComponent4;
				FP fP6;
				switch (num)
				{
				case 11:
					((EventDispatcherComponent)(eventDispatcherComponent2)).FireEvent((new Evt_OnFixedUpdateTimeScaleFresh
					{
						FixedDelta = fP5
					}));
					goto case 7;
				case 27:
				{
					BattlePlayerComponent battlePlayerComponent = ((Entity)(((Entity)(self)).Domain)).GetComponent<BattlePlayerComponent>();
					if (battlePlayerComponent == null)
					{
						battlePlayerComponent2 = battlePlayerComponent;
						num = 0;
					}
					else
					{
						battlePlayerComponent2 = battlePlayerComponent;
						num = 10;
					}
					continue;
				}
				case 21:
				{
					TimeScaleComponent timeScaleComponent = ((Entity)(((Entity)(self)).Domain)).GetComponent<TimeScaleComponent>();
					if (timeScaleComponent == null)
					{
						timeScaleComponent2 = timeScaleComponent;
						num = 15;
					}
					else
					{
						timeScaleComponent2 = timeScaleComponent;
						num = 17;
					}
					continue;
				}
				case 28:
					battleExecutionContext = (BattleExecutionContext)obj;
					if (battleExecutionContext != null)
					{
						num = 19;
						continue;
					}
					goto IL_04c3;
				case 4:
					if (!((BattleThreadGuard)(((BattleExecutionContext)(battleExecutionContext)).ThreadGuard)).IsLogicThread)
					{
						num = 2;
						continue;
					}
					goto IL_04c3;
				case 15:
					num = ((battleExecutionContext != null) ? 20 : 9);
					continue;
				case 10:
					obj2 = ((BattlePlayerComponent)(battlePlayerComponent2)).Context;
					goto IL_051e;
				case 2:
					if (!BattleThreadHostGate.IsLogicBorrowedByCurrentThread)
					{
						return;
					}
					goto IL_04c3;
				case 3:
					battleLogicClock = ((BattleClock)(((BattleExecutionContext)(battleExecutionContext)).Clock)).Logic;
					worldComponent = self;
					fP = (worldComponent.PendingWorldFrames) + (FP.FromRaw((((BattleLogicClock)(battleLogicClock)).TimeScaleRaw)));
					if (TraceRt.On)
					{
						fP2 = fP;
						worldComponent2 = worldComponent;
						num = 22;
						continue;
					}
					goto IL_0582;
				case 19:
					if (((BattleExecutionContext)(battleExecutionContext)).WorkerThreadActive)
					{
						num = 4;
						continue;
					}
					goto IL_04c3;
				case 18:
					unitComponent = ((Entity)(((Entity)(self)).Domain)).GetComponent<UnitComponent>();
					teamComponent = ((Entity)(((Entity)(self)).Domain)).GetComponent<TeamComponent>();
					if (unitComponent != null && teamComponent != null)
					{
						num = 21;
						continue;
					}
					return;
				case 17:
					((TimeScaleComponent)(timeScaleComponent2)).EnterFrame();
					goto case 15;
				case 9:
					fP8 = EngineTime.fixedDeltaTime;
					goto IL_0548;
				case 0:
					obj2 = null;
					goto IL_051e;
				case 20:
					fP8 = FP.FromRaw((((BattleLogicClock)(((BattleClock)(((BattleExecutionContext)(battleExecutionContext)).Clock)).Logic)).CurrentFixedDeltaRaw));
					goto IL_0548;
				case 23:
					if (!((BattleExecutionContext)(battleExecutionContext)).IsPaused)
					{
						goto IL_008c;
					}
					return;
				case 12:
					WorldComponentSystem.StepWorld((WorldComponent)(self), (UnitComponent)(unitComponent), (TeamComponent)(teamComponent), (fP4));
					if (!flag)
					{
						num = 23;
						continue;
					}
					goto IL_008c;
				case 16:
					((BattleThreadGuard)(((BattleExecutionContext)(battleExecutionContext)).ThreadGuard)).AssertLogicDomain((string)("WorldComponent.EnterFrame"));
					goto IL_0300;
				case 1:
				{
					fP5 = fP7;
					EventDispatcherComponent eventDispatcherComponent = ((Entity)(((Entity)(self)).ClientScene())).GetComponent<EventDispatcherComponent>();
					if (eventDispatcherComponent == null)
					{
						eventDispatcherComponent2 = eventDispatcherComponent;
						num = 7;
					}
					else
					{
						eventDispatcherComponent2 = eventDispatcherComponent;
						num = 11;
					}
					continue;
				}
				case 14:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0098;
				case 25:
					if (num2 >= num3)
					{
						return;
					}
					num = 12;
					continue;
				case 7:
					num = ((battleExecutionContext == null) ? 6 : 3);
					continue;
				case 24:
					worldComponent4 = worldComponent3;
					fP6 = __TraceHelpers.W_FP((fP3), (424414467));
					goto IL_05a2;
				case 26:
					if (battleExecutionContext.RecordedEndFrame == recordedEndFrame)
					{
						num = 14;
						continue;
					}
					return;
				case 5:
					worldComponent2.PendingWorldFrames = fP2;
					num3 = ((FP*)((nint)Unsafe.AsPointer(ref self.PendingWorldFrames)))->AsInt();
					worldComponent4 = self;
					fP6 = (worldComponent4.PendingWorldFrames) - ((num3));
					if (TraceRt.On)
					{
						fP3 = fP6;
						worldComponent3 = worldComponent4;
						num = 24;
						continue;
					}
					goto IL_05a2;
				case 6:
					WorldComponentSystem.StepWorld((WorldComponent)(self), (UnitComponent)(unitComponent), (TeamComponent)(teamComponent), (fP5));
					return;
				case 13:
					worldComponent3.PendingWorldFrames = fP3;
					fP4 = FP.FromRaw((((BattleLogicClock)(battleLogicClock)).OriginalFixedDeltaRaw));
					flag = ((BattleExecutionContext)(battleExecutionContext)).IsPaused;
					recordedEndFrame = battleExecutionContext.RecordedEndFrame;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0098;
				case 22:
					{
						worldComponent = worldComponent2;
						fP = __TraceHelpers.W_FP((fP2), (ExprUtility.Xor((-1765277634), (-1818506869))));
						goto IL_0582;
					}
					IL_051e:
					obj = obj2;
					num = 28;
					continue;
					IL_05a2:
					fP3 = fP6;
					worldComponent3 = worldComponent4;
					num = 13;
					continue;
					IL_0300:
					num = 18;
					continue;
					IL_0098:
					num = 25;
					continue;
					IL_008c:
					num = 26;
					continue;
					IL_0548:
					fP7 = fP8;
					num = 1;
					continue;
					IL_04c3:
					if (battleExecutionContext != null)
					{
						num = 16;
						continue;
					}
					goto IL_0300;
					IL_0582:
					fP2 = fP;
					worldComponent2 = worldComponent;
					num = 5;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Multiply((602766383), (1790579732))));
			goto IL_04ce;
		}

		private unsafe static void StepWorld(this WorldComponent self, UnitComponent unitComponent, TeamComponent teams, FP deltaTime)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0009;
			}
			goto IL_001a;
			IL_001a:
			num = 0;
			goto IL_0009;
			IL_0009:
			switch (num)
			{
			case 0:
			{
				((TeamComponent)(teams)).UpdateLastDistanceAndCenter();
				List<Unit> list = ((UnitComponent)(unitComponent)).GetActiveUnits();
				List<Unit>.Enumerator enumerator = list.GetEnumerator();
				try
				{
					Unit current = default;
					while (true)
					{
						IL_011b:
						num = 0;
						while (true)
						{
							switch (num)
							{
							default:
								current = enumerator.Current;
								if (((Unit)(current)).FreezeFrames > ExprUtility.Multiply((-1691519837), (0)))
								{
									num = 2;
									continue;
								}
								break;
							case 0:
								if (enumerator.MoveNext())
								{
									num = 1;
									continue;
								}
								goto end_IL_008a;
							case 2:
							{
								Unit unit = current;
								int num2 = ((Unit)(unit)).FreezeFrames;
								((Unit)(unit)).FreezeFrames = (ExprUtility.Subtract((num2), (1)));
								break;
							}
							}
							goto IL_011b;
							continue;
							end_IL_008a:
							break;
						}
						break;
					}
				}
				finally
				{
					switch (0)
					{
					default:
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
				switch (0)
				{
				default:
				{
					((TeamComponent)(teams)).UpdateInput((deltaTime));
					List<Unit> list2 = default;
					PooledObject<List<Unit>> pooledObject = ListPool<Unit>.Get(out *(List<Unit>*)((UIntPtr)(&list2)));
					try
					{
						switch (0)
						{
						default:
						{
							List<Unit> list3 = default;
							PooledObject<List<Unit>> pooledObject2 = ListPool<Unit>.Get(out *(List<Unit>*)((UIntPtr)(&list3)));
							try
							{
								num = 2;
								BattleComponent battleComponent = default;
								WorldComponent worldComponent = default;
								long num3 = default;
								BattleComponent battleComponent2 = default;
								while (true)
								{
									WorldComponent worldComponent2;
									long num4;
									switch (num)
									{
									case 1:
									{
										BattleComponent battleComponent3 = ((Entity)(((Entity)(self)).Domain)).GetComponent<BattleComponent>();
										if (battleComponent3 == null)
										{
											battleComponent = battleComponent3;
											num = 7;
										}
										else
										{
											battleComponent = battleComponent3;
											num = 4;
										}
										continue;
									}
									case 7:
										num = 3;
										continue;
									case 5:
										worldComponent2 = worldComponent;
										num4 = TraceRt.WL((num3), (156527692));
										goto IL_0325;
									case 3:
										worldComponent2 = self;
										num4 = worldComponent2.TickCount + (1);
										if (TraceRt.On)
										{
											num3 = num4;
											worldComponent = worldComponent2;
											num = 5;
											continue;
										}
										goto IL_0325;
									case 0:
										((BattleComponent)(battleComponent2)).EnterFrame2((deltaTime), (List<Unit>)(list));
										goto case 6;
									case 6:
										num = 1;
										continue;
									case 4:
										((BattleComponent)(battleComponent)).LateEnterFrame((deltaTime), (List<Unit>)(list));
										goto case 7;
									case 8:
										{
											worldComponent.TickCount = num3;
											return;
										}
										IL_0325:
										num3 = num4;
										worldComponent = worldComponent2;
										num = 8;
										continue;
									}
									WorldComponentSystem.GetUnits((WorldComponent)(self), (List<Unit>)(list), (List<Unit>)(list2), (List<Unit>)(list3));
									WorldComponentSystem.Tick((WorldComponent)(self), (List<Unit>)(list2), (deltaTime));
									WorldComponentSystem.Tick((WorldComponent)(self), (List<Unit>)(list3), (deltaTime));
									BattleComponent battleComponent4 = ((Entity)(((Entity)(self)).Domain)).GetComponent<BattleComponent>();
									if (battleComponent4 == null)
									{
										battleComponent2 = battleComponent4;
										num = 6;
									}
									else
									{
										battleComponent2 = battleComponent4;
										num = 0;
									}
								}
							}
							finally
							{
								switch (0)
								{
								default:
									((IDisposable)pooledObject2/*cast due to constrained. prefix*/).Dispose();
									break;
								}
							}
						}
						}
					}
					finally
					{
						switch (0)
						{
						default:
							((IDisposable)pooledObject/*cast due to constrained. prefix*/).Dispose();
							break;
						}
					}
				}
				}
			}
			}
			int num5 = 171352547;
			long serializedValue = deltaTime._serializedValue;
			TraceRt.E1((num5), ((int)(serializedValue ^ ExprUtility.ShiftRight((serializedValue), (32)))));
			goto IL_001a;
		}

		public unsafe static void EnterFrameShowcase(this WorldComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_000c;
			}
			goto IL_00a4;
			IL_00a4:
			num = 8;
			goto IL_000c;
			IL_000c:
			WorldComponent worldComponent4 = default;
			int num6 = default;
			UnitComponent unitComponent = default;
			Unit current = default;
			FP fP = default;
			EventDispatcherComponent eventDispatcherComponent2 = default;
			TimeScaleComponent timeScaleComponent2 = default;
			List<Unit> list2 = default;
			List<Unit> list3 = default;
			long num3 = default;
			WorldComponent worldComponent = default;
			while (true)
			{
				WorldComponent worldComponent3;
				int num5;
				switch (num)
				{
				case 8:
					if (EngineRuntime.Pause)
					{
						return;
					}
					num = 3;
					continue;
				case 2:
					worldComponent3 = worldComponent4;
					num5 = TraceRt.WI((num6), (39014663));
					goto IL_015f;
				case 4:
					if (self.ShowcaseTickInFrame >= MaxShowcaseTickPerFrame)
					{
						return;
					}
					num = 0;
					continue;
				case 6:
					worldComponent4.ShowcaseTickInFrame = num6;
					goto IL_006a;
				case 0:
					worldComponent3 = self;
					num5 = ExprUtility.Add((worldComponent3.ShowcaseTickInFrame), (1));
					if (TraceRt.On)
					{
						num6 = num5;
						worldComponent4 = worldComponent3;
						num = 2;
						continue;
					}
					goto IL_015f;
				case 7:
					unitComponent = ((Entity)(((Entity)(self)).Domain)).GetComponent<UnitComponent>();
					if (unitComponent == null)
					{
						return;
					}
					num = 5;
					continue;
				case 3:
					if (MaxShowcaseTickPerFrame > 0)
					{
						num = 4;
						continue;
					}
					goto IL_006a;
				case 5:
					{
						List<Unit> list = ((UnitComponent)(unitComponent)).GetActiveUnits();
						List<Unit>.Enumerator enumerator = list.GetEnumerator();
						try
						{
							while (true)
							{
								IL_0202:
								num = 2;
								while (true)
								{
									switch (num)
									{
									case 1:
									{
										Unit unit = current;
										int num2 = ((Unit)(unit)).FreezeFrames;
										((Unit)(unit)).FreezeFrames = (num2 - (1));
										break;
									}
									default:
										current = enumerator.Current;
										if (((Unit)(current)).FreezeFrames > 0)
										{
											num = 1;
											continue;
										}
										break;
									case 2:
										if (enumerator.MoveNext())
										{
											num = 0;
											continue;
										}
										goto end_IL_018c;
									}
									goto IL_0202;
									continue;
									end_IL_018c:
									break;
								}
								break;
							}
						}
						finally
						{
							switch (0)
							{
							default:
								((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
								break;
							}
						}
						num = 3;
						while (true)
						{
							switch (num)
							{
							case 5:
							{
								fP = EngineTime.fixedDeltaTime;
								EventDispatcherComponent eventDispatcherComponent = ((Entity)(((Entity)(self)).ClientScene())).GetComponent<EventDispatcherComponent>();
								if (eventDispatcherComponent == null)
								{
									eventDispatcherComponent2 = eventDispatcherComponent;
									num = 6;
								}
								else
								{
									eventDispatcherComponent2 = eventDispatcherComponent;
									num = 0;
								}
								break;
							}
							case 4:
								((TimeScaleComponent)(timeScaleComponent2)).EnterFrame();
								goto case 1;
							case 0:
								((EventDispatcherComponent)(eventDispatcherComponent2)).FireEvent((new Evt_OnFixedUpdateTimeScaleFresh
								{
									FixedDelta = fP
								}));
								goto case 6;
							case 6:
								num = 2;
								break;
							default:
							{
								TimeScaleComponent timeScaleComponent = ((Entity)(((Entity)(self)).Domain)).GetComponent<TimeScaleComponent>();
								if (timeScaleComponent == null)
								{
									timeScaleComponent2 = timeScaleComponent;
									num = 1;
								}
								else
								{
									timeScaleComponent2 = timeScaleComponent;
									num = 4;
								}
								break;
							}
							case 1:
								num = 5;
								break;
							case 2:
							{
								PooledObject<List<Unit>> pooledObject = ListPool<Unit>.Get(out *(List<Unit>*)((UIntPtr)(&list2)));
								try
								{
									switch (0)
									{
									default:
									{
										PooledObject<List<Unit>> pooledObject2 = ListPool<Unit>.Get(out *(List<Unit>*)((UIntPtr)(&list3)));
										try
										{
											num = 0;
											while (true)
											{
												WorldComponent worldComponent2;
												long num4;
												switch (num)
												{
												default:
													WorldComponentSystem.GetUnits((WorldComponent)(self), (List<Unit>)(list), (List<Unit>)(list2), (List<Unit>)(list3));
													WorldComponentSystem.Tick((WorldComponent)(self), (List<Unit>)(list2), (fP));
													WorldComponentSystem.Tick((WorldComponent)(self), (List<Unit>)(list3), (fP));
													worldComponent2 = self;
													num4 = ExprUtility.Add((worldComponent2.TickCount), (1));
													if (TraceRt.On)
													{
														num3 = num4;
														worldComponent = worldComponent2;
														num = 1;
														break;
													}
													goto IL_0428;
												case 1:
													worldComponent2 = worldComponent;
													num4 = TraceRt.WL((num3), (405215358));
													goto IL_0428;
												case 2:
													{
														worldComponent.TickCount = num3;
														return;
													}
													IL_0428:
													num3 = num4;
													worldComponent = worldComponent2;
													num = 2;
													break;
												}
											}
										}
										finally
										{
											switch (0)
											{
											default:
												((IDisposable)pooledObject2/*cast due to constrained. prefix*/).Dispose();
												break;
											}
										}
									}
									}
								}
								finally
								{
									switch (0)
									{
									default:
										((IDisposable)pooledObject/*cast due to constrained. prefix*/).Dispose();
										break;
									}
								}
							}
							}
						}
					}
					IL_006a:
					num = 7;
					continue;
					IL_015f:
					num6 = num5;
					worldComponent4 = worldComponent3;
					num = 6;
					continue;
				}
				break;
			}
			TraceRt.E0((529407823));
			goto IL_00a4;
		}

		public static long GetTickCount(this WorldComponent self)
		{
			return self.TickCount;
		}

		private static void Tick(this WorldComponent self, List<Unit> activeUnits, FP deltaTime)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0009;
			}
			goto IL_001a;
			IL_001a:
			num = 0;
			goto IL_0009;
			IL_0009:
			switch (num)
			{
			case 0:
			{
				List<Unit>.Enumerator enumerator = activeUnits.GetEnumerator();
				try
				{
					while (true)
					{
						IL_00ae:
						num = 0;
						while (true)
						{
							switch (num)
							{
							case 0:
								if (enumerator.MoveNext())
								{
									num = 1;
									continue;
								}
								goto end_IL_006c;
							}
							((TimelineComponent)(((Entity)(enumerator.Current)).GetComponent<TimelineComponent>())).TriggerExitActions();
							goto IL_00ae;
							continue;
							end_IL_006c:
							break;
						}
						break;
					}
				}
				finally
				{
					switch (0)
					{
					default:
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
				switch (0)
				{
				default:
				{
					enumerator = activeUnits.GetEnumerator();
					try
					{
						Unit current = default;
						FSMComponent fSMComponent = default;
						int num5 = default;
						int num3 = default;
						VirtualInputComponent virtualInputComponent2 = default;
						VirtualInputComponent virtualInputComponent = default;
						int num11 = default;
						int num8 = default;
						EventDispatcherComponent eventDispatcherComponent = default;
						int num6 = default;
						while (true)
						{
							IL_0209:
							num = 8;
							while (true)
							{
								int num4;
								int num9;
								int num2;
								switch (num)
								{
								default:
								{
									current = enumerator.Current;
									FSMComponent fSMComponent2 = ((Entity)(current)).GetComponent<FSMComponent>();
									if (fSMComponent2 == null)
									{
										fSMComponent = fSMComponent2;
										num = 4;
									}
									else
									{
										fSMComponent = fSMComponent2;
										num = 9;
									}
									continue;
								}
								case 16:
									num4 = num5;
									goto IL_0327;
								case 8:
									if (!enumerator.MoveNext())
									{
										goto end_IL_0116;
									}
									num = 11;
									continue;
								case 4:
									num = 5;
									continue;
								case 1:
									num9 = ExprUtility.Multiply((-1691519837), (0));
									goto IL_02f9;
								case 15:
									num2 = num3;
									((VirtualInputComponent)(virtualInputComponent2)).ClearInputValues();
									goto IL_0355;
								case 5:
									num = ((((Entity)(current)).GetComponent<TimelineComponent>() == null) ? 1 : 6);
									continue;
								case 6:
									num9 = (((TimelineComponent)(((Entity)(current)).GetComponent<TimelineComponent>())).IsTimelineActive() ? 1 : 0);
									goto IL_02f9;
								case 10:
									break;
								case 12:
								{
									VirtualInputComponent virtualInputComponent4 = ((Entity)(current)).GetComponent<VirtualInputComponent>();
									if (virtualInputComponent4 == null)
									{
										virtualInputComponent = virtualInputComponent4;
										num = 10;
									}
									else
									{
										virtualInputComponent = virtualInputComponent4;
										num = 13;
									}
									continue;
								}
								case 14:
								{
									int num10 = num11;
									VirtualInputComponent virtualInputComponent3 = ((Entity)(current)).GetComponent<VirtualInputComponent>();
									if (virtualInputComponent3 == null)
									{
										virtualInputComponent2 = virtualInputComponent3;
										num3 = num10;
										num = 3;
									}
									else
									{
										virtualInputComponent2 = virtualInputComponent3;
										num3 = num10;
										num = 15;
									}
									continue;
								}
								case 2:
								{
									int num7 = num8;
									EventDispatcherComponent eventDispatcherComponent2 = ((Entity)(current)).GetComponent<EventDispatcherComponent>();
									if (eventDispatcherComponent2 == null)
									{
										eventDispatcherComponent = eventDispatcherComponent2;
										num5 = num7;
										num = 16;
									}
									else
									{
										eventDispatcherComponent = eventDispatcherComponent2;
										num5 = num7;
										num = 7;
									}
									continue;
								}
								case 0:
									if (num6 != 0)
									{
										num = 12;
										continue;
									}
									break;
								case 7:
									num4 = num5;
									((EventDispatcherComponent)(eventDispatcherComponent)).FireEvent((default));
									goto IL_0327;
								case 9:
									((FSMComponent)(fSMComponent)).EnterFrame((deltaTime));
									goto case 4;
								case 3:
									num2 = num3;
									goto IL_0355;
								case 13:
									{
										((VirtualInputComponent)(virtualInputComponent)).ClearTapInputValues();
										break;
									}
									IL_0355:
									num6 = num2;
									num = 0;
									continue;
									IL_02f9:
									num8 = num9;
									num = 2;
									continue;
									IL_0327:
									num11 = num4;
									num = 14;
									continue;
								}
								goto IL_0209;
								continue;
								end_IL_0116:
								break;
							}
							break;
						}
					}
					finally
					{
						switch (0)
						{
						default:
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
							break;
						}
					}
					num = 2;
					BattleComponent battleComponent3 = default;
					SimpleMoveComponent simpleMoveComponent = default;
					PhysicsComponent physicsComponent2 = default;
					Unit current2 = default;
					VirtualInputComponent virtualInputComponent5 = default;
					MotionAccumulateComponent motionAccumulateComponent = default;
					BattleComponent battleComponent = default;
					while (true)
					{
						switch (num)
						{
						case 0:
							((BattleComponent)(battleComponent3)).PreEnterFrame((deltaTime), (List<Unit>)(activeUnits));
							goto case 1;
						default:
						{
							BattleComponent battleComponent4 = ((Entity)(((Entity)(self)).Domain)).GetComponent<BattleComponent>();
							if (battleComponent4 == null)
							{
								battleComponent3 = battleComponent4;
								num = 1;
							}
							else
							{
								battleComponent3 = battleComponent4;
								num = 0;
							}
							break;
						}
						case 1:
							num = 3;
							break;
						case 3:
							enumerator = activeUnits.GetEnumerator();
							try
							{
								while (true)
								{
									IL_04a7:
									num = 9;
									while (true)
									{
										switch (num)
										{
										case 5:
											((SimpleMoveComponent)(simpleMoveComponent)).EnterFrame((deltaTime));
											goto case 10;
										case 12:
											break;
										case 7:
											((PhysicsComponent)(physicsComponent2)).EnterFrame((deltaTime));
											goto case 8;
										case 8:
											num = 2;
											continue;
										case 0:
											num = 13;
											continue;
										case 11:
										{
											VirtualInputComponent virtualInputComponent6 = ((Entity)(current2)).GetComponent<VirtualInputComponent>();
											if (virtualInputComponent6 == null)
											{
												virtualInputComponent5 = virtualInputComponent6;
												num = 12;
											}
											else
											{
												virtualInputComponent5 = virtualInputComponent6;
												num = 6;
											}
											continue;
										}
										case 9:
											if (enumerator.MoveNext())
											{
												num = 3;
												continue;
											}
											goto end_IL_0436;
										default:
											current2 = enumerator.Current;
											if (!((Unit)(current2)).Freeze)
											{
												num = 4;
												continue;
											}
											break;
										case 2:
										{
											SimpleMoveComponent simpleMoveComponent2 = ((Entity)(current2)).GetComponent<SimpleMoveComponent>();
											if (simpleMoveComponent2 == null)
											{
												simpleMoveComponent = simpleMoveComponent2;
												num = 10;
											}
											else
											{
												simpleMoveComponent = simpleMoveComponent2;
												num = 5;
											}
											continue;
										}
										case 4:
										{
											MotionAccumulateComponent motionAccumulateComponent2 = ((Entity)(current2)).GetComponent<MotionAccumulateComponent>();
											if (motionAccumulateComponent2 == null)
											{
												motionAccumulateComponent = motionAccumulateComponent2;
												num = 0;
											}
											else
											{
												motionAccumulateComponent = motionAccumulateComponent2;
												num = 1;
											}
											continue;
										}
										case 6:
											((VirtualInputComponent)(virtualInputComponent5)).MarkTemporaryInput();
											break;
										case 13:
										{
											PhysicsComponent physicsComponent = ((Entity)(current2)).GetComponent<PhysicsComponent>();
											if (physicsComponent == null)
											{
												physicsComponent2 = physicsComponent;
												num = 8;
											}
											else
											{
												physicsComponent2 = physicsComponent;
												num = 7;
											}
											continue;
										}
										case 10:
											num = 11;
											continue;
										case 1:
											((MotionAccumulateComponent)(motionAccumulateComponent)).EnterFrame((deltaTime));
											goto case 0;
										}
										goto IL_04a7;
										continue;
										end_IL_0436:
										break;
									}
									break;
								}
							}
							finally
							{
								switch (0)
								{
								default:
									((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
									break;
								}
							}
							num = 0;
							while (true)
							{
								switch (num)
								{
								case 2:
									return;
								case 1:
									((BattleComponent)(battleComponent)).EnterFrame1((deltaTime), (List<Unit>)(activeUnits));
									return;
								}
								BattleComponent battleComponent2 = ((Entity)(((Entity)(self)).Domain)).GetComponent<BattleComponent>();
								if (battleComponent2 == null)
								{
									battleComponent = battleComponent2;
									num = 2;
								}
								else
								{
									battleComponent = battleComponent2;
									num = 1;
								}
							}
						}
					}
				}
				}
			}
			}
			int num12 = 53459982;
			long serializedValue = deltaTime._serializedValue;
			TraceRt.E1((num12), ((int)(serializedValue ^ (serializedValue >> 32))));
			goto IL_001a;
		}

		[LogTrackIgnore]
		public static void PreLateUpdate(this WorldComponent self, Evt_PreLateUpdate argv)
		{
			self.ShowcaseTickInFrame = 0;
		}

		private static void GetUnits(this WorldComponent self, List<Unit> activeUnits, List<Unit> activeUnits1, List<Unit> activeUnits2)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_003e;
			IL_003e:
			num = 1;
			goto IL_0008;
			IL_0008:
			Unit current = default;
			Unit unit4 = default;
			List<Unit> list4 = default;
			List<Unit> list2 = default;
			Unit unit2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (((Entity)(((Entity)(self)).Domain)).GetComponent<UnitComponent>() != null)
					{
						goto IL_0036;
					}
					return;
				case 0:
				{
					List<Unit>.Enumerator enumerator = activeUnits.GetEnumerator();
					try
					{
						while (true)
						{
							num = 6;
							while (true)
							{
								List<Unit> list3;
								Unit unit3;
								List<Unit> list;
								Unit unit;
								switch (num)
								{
								case 7:
									list3 = activeUnits1;
									unit3 = current;
									if (TraceRt.On)
									{
										unit4 = unit3;
										list4 = list3;
										num = 3;
										continue;
									}
									goto IL_0172;
								case 3:
									list3 = list4;
									unit3 = unit4;
									TraceRt.WS((136572069));
									goto IL_0172;
								case 0:
									list2.Add(unit2);
									break;
								case 6:
									if (enumerator.MoveNext())
									{
										num = 1;
										continue;
									}
									return;
								case 5:
									list = activeUnits2;
									unit = current;
									if (TraceRt.On)
									{
										unit2 = unit;
										list2 = list;
										num = 2;
										continue;
									}
									goto IL_018f;
								case 4:
									list4.Add(unit4);
									break;
								default:
									current = enumerator.Current;
									num = ((((Unit)(current)).Type != (EEntityType)3) ? 7 : 5);
									continue;
								case 2:
									{
										list = list2;
										unit = unit2;
										TraceRt.WS((22810008));
										goto IL_018f;
									}
									IL_018f:
									unit2 = unit;
									list2 = list;
									num = 0;
									continue;
									IL_0172:
									unit4 = unit3;
									list4 = list3;
									num = 4;
									continue;
								}
								break;
							}
						}
					}
					finally
					{
						switch (0)
						{
						default:
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
							break;
						}
					}
				}
				}
				break;
				IL_0036:
				num = 0;
			}
			TraceRt.E0((0x3137ABF2 ^ 851399355));
			goto IL_003e;
		}
	}
}
