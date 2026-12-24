namespace VGame.Battle.Model
{
	public static class BattleHostInstall
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<bool> <>9__1_0;

			public static Func<bool> <>9__1_1;

			public static Func<bool> <>9__1_2;

			public static Func<Entity, System.Action, bool> <>9__1_3;

			internal bool <Init>b__1_0()
			{
				return BattleThreadHost.IsLogicBorrowedByCurrentThread;
			}

			internal bool <Init>b__1_1()
			{
				return BattleThreadHost.HasActiveBattleWorker;
			}

			internal bool <Init>b__1_2()
			{
				return BattleThreadHost.IsLogicOwnedByOtherThread;
			}

			internal bool <Init>b__1_3(Entity owner, System.Action action)
			{
				int num = 1;
				BattleWorkerBridge battleWorkerBridge3 = default;
				BattleWorkerBridge battleWorkerBridge = default;
				object obj = default;
				while (true)
				{
					BattleWorkerBridge battleWorkerBridge2;
					object obj2;
					switch (num)
					{
					case 0:
						battleWorkerBridge2 = battleWorkerBridge3;
						obj2 = ((Entity)(owner)).BattleContext();
						goto IL_0054;
					case 3:
						battleWorkerBridge2 = battleWorkerBridge3;
						obj2 = null;
						goto IL_0054;
					case 2:
						{
							return ((BattleWorkerBridge)(battleWorkerBridge)).PostDebugAction((BattleExecutionContext)(obj), (System.Action)(action), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
						}
						IL_0054:
						obj = obj2;
						battleWorkerBridge = battleWorkerBridge2;
						num = 2;
						continue;
					}
					BattleWorkerBridge instance = BattleWorkerBridge.Instance;
					if (owner == null)
					{
						battleWorkerBridge3 = instance;
						num = 3;
					}
					else
					{
						battleWorkerBridge3 = instance;
						num = 0;
					}
				}
			}
		}

		public static void Install()
		{
			BattleHostInstall.Init();
			Application.quitting -= (System.Action)(new System.Action(BattleThreadHost.ShutdownAllActiveHosts));
			Application.quitting += (System.Action)(new System.Action(BattleThreadHost.ShutdownAllActiveHosts));
		}

		private static void Init()
		{
			int num = 0;
			Func<bool> func4 = default;
			Func<System.Action, bool> func6 = default;
			BattleSessionHost battleSessionHost2 = default;
			BattleWorkerBridge battleWorkerBridge2 = default;
			Func<bool> func14 = default;
			Func<bool> func10 = default;
			Func<bool> func13 = default;
			Func<bool> func = default;
			Func<Entity, System.Action, bool> func2 = default;
			while (true)
			{
				Func<bool> func12;
				Func<bool> func8;
				Func<bool> func9;
				Func<Entity, System.Action, bool> func11;
				Func<bool> func3;
				Func<System.Action, bool> func5;
				BattleSessionHost battleSessionHost;
				BattleWorkerBridge battleWorkerBridge;
				Func<bool> func7;
				switch (num)
				{
				case 4:
					BattleThreadHostGate.Install((Func<bool>)(func4), (Func<System.Action, bool>)(func6), (IBattleSessionHost)(battleSessionHost2), (IBattleWorkerBridge)(battleWorkerBridge2), (Func<bool>)(func14));
					func12 = <>c.<>9__1_2;
					if (func12 == null)
					{
						func10 = func12;
						num = 7;
						break;
					}
					goto IL_0169;
				case 7:
					func12 = (<>c.<>9__1_2 = () => BattleThreadHost.IsLogicOwnedByOtherThread);
					goto IL_0169;
				default:
					func8 = <>c.<>9__1_0;
					if (func8 == null)
					{
						func13 = func8;
						num = 8;
						break;
					}
					goto IL_012a;
				case 1:
					func9 = func;
					func11 = (<>c.<>9__1_3 = (Entity owner, System.Action action) =>
					{
						int num2 = 1;
						BattleWorkerBridge battleWorkerBridge4 = default;
						BattleWorkerBridge battleWorkerBridge3 = default;
						object obj = default;
						while (true)
						{
							BattleWorkerBridge battleWorkerBridge5;
							object obj2;
							switch (num2)
							{
							case 0:
								battleWorkerBridge5 = battleWorkerBridge4;
								obj2 = ((Entity)(owner)).BattleContext();
								goto IL_0054;
							case 3:
								battleWorkerBridge5 = battleWorkerBridge4;
								obj2 = null;
								goto IL_0054;
							default:
							{
								BattleWorkerBridge instance = BattleWorkerBridge.Instance;
								if (owner == null)
								{
									battleWorkerBridge4 = instance;
									num2 = 3;
								}
								else
								{
									battleWorkerBridge4 = instance;
									num2 = 0;
								}
								break;
							}
							case 2:
								{
									return ((BattleWorkerBridge)(battleWorkerBridge3)).PostDebugAction((BattleExecutionContext)(obj), (System.Action)(action), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
								}
								IL_0054:
								obj = obj2;
								battleWorkerBridge3 = battleWorkerBridge5;
								num2 = 2;
								break;
							}
						}
					});
					goto IL_0185;
				case 6:
					func3 = func13;
					func5 = BattleThreadHost.TryParkWorkersAndRun;
					battleSessionHost = BattleSessionHost.Instance;
					battleWorkerBridge = BattleWorkerBridge.Instance;
					func7 = <>c.<>9__1_1;
					if (func7 == null)
					{
						func14 = func7;
						battleWorkerBridge2 = battleWorkerBridge;
						battleSessionHost2 = battleSessionHost;
						func6 = func5;
						func4 = func3;
						num = 2;
						break;
					}
					goto IL_0149;
				case 5:
					func9 = func10;
					func11 = <>c.<>9__1_3;
					if (func11 == null)
					{
						func2 = func11;
						func = func9;
						num = 1;
						break;
					}
					goto IL_0185;
				case 8:
					func8 = (<>c.<>9__1_0 = () => BattleThreadHost.IsLogicBorrowedByCurrentThread);
					goto IL_012a;
				case 2:
					func3 = func4;
					func5 = func6;
					battleSessionHost = battleSessionHost2;
					battleWorkerBridge = battleWorkerBridge2;
					func7 = (<>c.<>9__1_1 = () => BattleThreadHost.HasActiveBattleWorker);
					goto IL_0149;
				case 3:
					{
						LogicListenerGate.Install((Func<bool>)(func), (Func<Entity, System.Action, bool>)(func2));
						return;
					}
					IL_0149:
					func14 = func7;
					battleWorkerBridge2 = battleWorkerBridge;
					battleSessionHost2 = battleSessionHost;
					func6 = func5;
					func4 = func3;
					num = 4;
					break;
					IL_0185:
					func2 = func11;
					func = func9;
					num = 3;
					break;
					IL_0169:
					func10 = func12;
					num = 5;
					break;
					IL_012a:
					func13 = func8;
					num = 6;
					break;
				}
			}
		}
	}
}
