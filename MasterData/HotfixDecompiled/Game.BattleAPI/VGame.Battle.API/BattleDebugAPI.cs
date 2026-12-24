namespace VGame.Battle.API
{
	internal static class BattleDebugAPI
	{
		public static bool Post(Entity battleEntity, System.Action action, bool commitOnExit = false)
		{
			int num;
			if (battleEntity != null)
			{
				num = 0;
				goto IL_0008;
			}
			object obj = null;
			goto IL_0035;
			IL_0008:
			object obj2 = default;
			switch (num)
			{
			case 1:
				return BattleDebugAPI.Post((BattleExecutionContext)(obj2), (System.Action)(action), ((commitOnExit ? ((byte)1) : ((byte)0))) != 0);
			}
			obj = ((Entity)(battleEntity)).BattleContext();
			goto IL_0035;
			IL_0035:
			obj2 = obj;
			num = 1;
			goto IL_0008;
		}

		public static bool Post(BattleExecutionContext context, System.Action action, bool commitOnExit = false)
		{
			switch ((action != null) ? ((context != null) ? 0 : 1) : 2)
			{
			default:
				return (byte)(0) != 0;
			case 1:
				action();
				return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
			case 0:
				return ((BattleWorkerBridge)(BattleWorkerBridge.Instance)).PostDebugAction((BattleExecutionContext)(context), (System.Action)(action), ((commitOnExit ? ((byte)1) : ((byte)0))) != 0);
			}
		}

		public static void RegisterLogicFrameEnd(Action<Scene, int> listener)
		{
			BattleWorkerBoundary.RegisterDebugFrameEnd((Action<Scene, int>)(listener));
		}

		public static void UnregisterLogicFrameEnd(Action<Scene, int> listener)
		{
			BattleWorkerBoundary.UnregisterDebugFrameEnd((Action<Scene, int>)(listener));
		}

		internal static void NotifyLogicFrameEnd(Scene scene, int frame)
		{
			BattleWorkerBoundary.NotifyDebugFrameEnd((Scene)(scene), (frame));
		}

		public static bool RunDirect(Entity battleEntity, string operation, System.Action action, bool commitOnExit = false)
		{
			int num;
			if (battleEntity != null)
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
				return BattleDebugAPI.RunDirect((BattleExecutionContext)(obj2), (string)(operation), (System.Action)(action), ((commitOnExit ? ((byte)1) : ((byte)0))) != 0);
			}
			obj = ((Entity)(battleEntity)).BattleContext();
			goto IL_0035;
			IL_0035:
			obj2 = obj;
			num = 0;
			goto IL_0008;
		}

		public static bool RunDirect(BattleExecutionContext context, string operation, System.Action action, bool commitOnExit = false)
		{
			switch ((action == null) ? 0 : ((context != null) ? 1 : 2))
			{
			default:
				return (byte)(0) != 0;
			case 2:
				action();
				return (byte)(1) != 0;
			case 1:
				return ((BattleWorkerBridge)(BattleWorkerBridge.Instance)).RunDirectLogic((BattleExecutionContext)(context), (string)(operation), (System.Action)(action), ((commitOnExit ? ((byte)1) : ((byte)0))) != 0);
			}
		}

		public static bool Run(Entity battleEntity, string operation, System.Action action)
		{
			object obj;
			if (battleEntity == null)
			{
				obj = null;
				goto IL_0035;
			}
			int num = 1;
			goto IL_0008;
			IL_0008:
			object obj2 = default;
			switch (num)
			{
			case 0:
				return BattleDebugAPI.Run((BattleExecutionContext)(obj2), (string)(operation), (System.Action)(action));
			}
			obj = ((Entity)(battleEntity)).BattleContext();
			goto IL_0035;
			IL_0035:
			obj2 = obj;
			num = 0;
			goto IL_0008;
		}

		public static bool Run(BattleExecutionContext context, string operation, System.Action action)
		{
			return BattleDebugAPI.Execute((BattleExecutionContext)(context), (string)(operation), (System.Action)(action), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
		}

		public static bool Read(Entity battleEntity, string operation, System.Action action)
		{
			int num;
			if (battleEntity != null)
			{
				num = 0;
				goto IL_0008;
			}
			object obj = null;
			goto IL_0035;
			IL_0008:
			object obj2 = default;
			switch (num)
			{
			case 1:
				return BattleDebugAPI.Read((BattleExecutionContext)(obj2), (string)(operation), (System.Action)(action));
			}
			obj = ((Entity)(battleEntity)).BattleContext();
			goto IL_0035;
			IL_0035:
			obj2 = obj;
			num = 1;
			goto IL_0008;
		}

		public static bool Read(BattleExecutionContext context, string operation, System.Action action)
		{
			return BattleDebugAPI.Execute((BattleExecutionContext)(context), (string)(operation), (System.Action)(action), (((byte)(1))) != 0);
		}

		private static bool Execute(BattleExecutionContext context, string operation, System.Action action, bool readOnly)
		{
			switch ((action == null) ? 2 : ((context != null) ? 1 : 0))
			{
			default:
				return (byte)(0) != 0;
			case 0:
				action();
				return (byte)(1) != 0;
			case 1:
				return ((BattleExecutionContext)(context)).TryRunExclusiveLogicFromMain((string)(operation), (System.Action)(action), ((readOnly ? ((byte)1) : ((byte)0))) != 0);
			}
		}

		public unsafe static Unit GetUnit(Entity battleEntity, int logicId)
		{
			int num;
			if (battleEntity != null)
			{
				num = 3;
				goto IL_0009;
			}
			object obj = null;
			goto IL_0084;
			IL_0009:
			Scene scene2 = default;
			UnitComponent unitComponent = default;
			object obj3 = default;
			Unit unit = default;
			object result = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					obj = null;
					break;
				case 4:
					obj = ((Entity)(scene2)).GetComponent<UnitComponent>();
					break;
				case 0:
					unitComponent = (UnitComponent)obj3;
					if (unitComponent == null)
					{
						return null;
					}
					num = 1;
					continue;
				default:
				{
					Scene scene = ((Entity)(battleEntity)).DomainScene();
					if (scene == null)
					{
						scene2 = scene;
						num = 2;
					}
					else
					{
						scene2 = scene;
						num = 4;
					}
					continue;
				}
				case 1:
				{
					BattleCallContext.ContextScope contextScope = BattleCallContext.Push((EBattleCallContext)(((byte)(1))));
					try
					{
						num = 0;
						while (true)
						{
							object obj2;
							switch (num)
							{
							case 2:
								if (((Entity)(unit)).IsDisposed)
								{
									goto IL_00d3;
								}
								obj2 = unit;
								goto IL_0109;
							default:
								((DeterministicDictionary<int, Unit>)(((UnitComponent)(unitComponent)).AllUnits)).TryGetValue((logicId), out *(Unit*)((UIntPtr)(&unit)));
								if (unit != null)
								{
									num = 2;
									break;
								}
								goto IL_00d3;
							case 1:
								{
									return (Unit)result;
								}
								IL_00d3:
								obj2 = null;
								goto IL_0109;
								IL_0109:
								result = obj2;
								num = 1;
								break;
							}
						}
					}
					finally
					{
						switch (0)
						{
						default:
							((IDisposable)contextScope/*cast due to constrained. prefix*/).Dispose();
							break;
						}
					}
				}
				}
				break;
			}
			goto IL_0084;
			IL_0084:
			obj3 = obj;
			num = 0;
			goto IL_0009;
		}

		public unsafe static void GetAllUnits(Entity battleEntity, List<Unit> results)
		{
			int num;
			if (battleEntity != null)
			{
				num = 1;
				goto IL_0009;
			}
			object obj = null;
			goto IL_0083;
			IL_0009:
			UnitComponent unitComponent = default;
			object obj2 = default;
			Scene scene = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					obj = null;
					break;
				case 3:
					unitComponent = (UnitComponent)obj2;
					if (unitComponent == null)
					{
						return;
					}
					num = 0;
					continue;
				default:
				{
					Scene scene2 = ((Entity)(battleEntity)).DomainScene();
					if (scene2 == null)
					{
						scene = scene2;
						num = 2;
					}
					else
					{
						scene = scene2;
						num = 4;
					}
					continue;
				}
				case 4:
					obj = ((Entity)(scene)).GetComponent<UnitComponent>();
					break;
				case 0:
				{
					BattleCallContext.ContextScope contextScope = BattleCallContext.Push((EBattleCallContext)(((byte)(1))));
					try
					{
						switch (0)
						{
						default:
						{
							DeterministicDictionary<int, Unit>.ValueEnumerator enumerator = ((DeterministicDictionary<int, Unit>)(((UnitComponent)(unitComponent)).AllUnits)).Values.GetEnumerator();
							try
							{
								while (true)
								{
									num = 1;
									while (true)
									{
										switch (num)
										{
										case 1:
											if (((DeterministicDictionary<int, Unit>.ValueEnumerator*)((nint)(&enumerator)))->MoveNext())
											{
												num = 0;
												continue;
											}
											return;
										}
										break;
									}
									Unit item = ((DeterministicDictionary<int, Unit>.ValueEnumerator*)((nint)(&enumerator)))->Current;
									results.Add(item);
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
					}
					finally
					{
						switch (0)
						{
						default:
							((IDisposable)contextScope/*cast due to constrained. prefix*/).Dispose();
							break;
						}
					}
				}
				}
				break;
			}
			goto IL_0083;
			IL_0083:
			obj2 = obj;
			num = 3;
			goto IL_0009;
		}

		public static string Name(Unit unit)
		{
			switch (0)
			{
			default:
			{
				BattleCallContext.ContextScope contextScope = BattleCallContext.Push((EBattleCallContext)(((byte)(1))));
				try
				{
					return 0 switch
					{
						_ => ((Unit)(unit)).Name(), 
					};
				}
				finally
				{
					switch (0)
					{
					default:
						((IDisposable)contextScope/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
			}
			}
		}

		public static bool IsMainMember(Unit unit)
		{
			switch (0)
			{
			default:
			{
				BattleCallContext.ContextScope contextScope = BattleCallContext.Push((EBattleCallContext)(((byte)(1))));
				try
				{
					int num = 2;
					TeamEntity teamEntity = default;
					object obj = default;
					while (true)
					{
						object obj2;
						switch (num)
						{
						case 0:
							obj2 = null;
							goto IL_009f;
						case 1:
							obj2 = ((TeamEntity)(teamEntity)).GetCurMainMember();
							goto IL_009f;
						case 3:
							{
								return obj == unit;
							}
							IL_009f:
							obj = obj2;
							num = 3;
							continue;
						}
						TeamEntity teamEntity2 = ((TeamComponent)(((Entity)(((Entity)(unit)).Domain)).GetComponent<TeamComponent>())).GetTeamByUnit((Unit)(unit));
						if (teamEntity2 == null)
						{
							teamEntity = teamEntity2;
							num = 0;
						}
						else
						{
							teamEntity = teamEntity2;
							num = 1;
						}
					}
				}
				finally
				{
					switch (0)
					{
					default:
						((IDisposable)contextScope/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
			}
			}
		}
	}
}
