namespace VGame.FunctionView
{
	[Event(SceneType.Client)]
	public class EnterPVEEvent : AAsyncEvent<Evt_EnterPVE>
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass0_0
		{
			public Scene scene;

			public BattleTestSession caseSession;

			public Evt_EnterPVE args;

			internal ETTask <Run>b__1()
			{
				return BattleAPI.WaitCatchUpFrames((Scene)(((Scene)(scene)).CurrentScene()));
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass0_1
		{
			public EngineRuntime engine;

			public <>c__DisplayClass0_0 CS$<>8__locals1;

			internal ETTask <Run>b__0()
			{
				Scene scene2 = default;
								goto __obf_state_98_default;
				__obf_state_98_1:
					{
						BattleTestSession battleTestSession = CS$<>8__locals1.caseSession;
						Scene scene8 = scene2;
						TraceRt.ViewEnter((ExprUtility.Add((385378273), (-366503891))));
						bool flag = ((BattleTestSession)(battleTestSession)).Claim((Scene)(scene8));
						TraceRt.ViewExit();
						if (flag)
						{
							goto IL_0060;
						}
						goto IL_00c4;
					}
				__obf_state_98_2:
					if (CS$<>8__locals1.caseSession == BattleTestSession.Current)
					{
						goto __obf_state_98_1;
					}
					goto IL_00c4;
				__obf_state_98_default:
					scene2 = ((Scene)(CS$<>8__locals1.scene)).CurrentScene();
					if (CS$<>8__locals1.caseSession != null)
					{
						goto __obf_state_98_2;
					}
					goto IL_0060;
				__obf_state_98_3:
					{
						Scene scene = scene2;
						EngineRuntime engineRuntime = engine;
						TraceRt.ViewEnter((ExprUtility.Add((1946774989), (-1560215475))));
						BattleAPI.BootPveCore((Scene)(scene), (EngineRuntime)(engineRuntime));
						TraceRt.ViewExit();
						Scene scene3 = scene2;
						int num2 = 0;
						TraceRt.ViewEnter((524455268));
						((Entity)(scene3)).AddComponent<BattleScriptViewComponent>((((byte)num2)) != 0);
						TraceRt.ViewExit();
						Scene scene4 = scene2;
						EPreBattleType preBattleType = CS$<>8__locals1.args.preBattleType;
						TraceRt.ViewEnter((525463603));
						BattleAPI.SetPreBattleType((Scene)(scene4), (EPreBattleType)((int)preBattleType));
						TraceRt.ViewExit();
						Scene scene5 = scene2;
						int num3 = 0;
						TraceRt.ViewEnter((282002155));
						((Entity)(scene5)).AddComponent<BattleVoiceControlComponent>((((byte)num3)) != 0);
						TraceRt.ViewExit();
						Scene scene6 = scene2;
						int num4 = 0;
						TraceRt.ViewEnter((159711352));
						((Entity)(scene6)).AddComponent<BattleSettleComponent>((((byte)num4)) != 0);
						TraceRt.ViewExit();
						Scene scene7 = scene2;
						int num5 = ExprUtility.Xor((-2097817526), (-2097817525));
						TraceRt.ViewEnter((ExprUtility.Add((1283603113), (-853802771))));
						BattleAPI.BootPvePlayer((Scene)(scene7), (num5));
						TraceRt.ViewExit();
						return null;
					}
				IL_00c4:
					return null;
				IL_0060:
					goto __obf_state_98_3;


			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <Run>d__0 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Scene scene;

			public Evt_EnterPVE args;

			private <>c__DisplayClass0_1 <>8__1;

			private <>c__DisplayClass0_0 <>8__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					if (num != 0)
					{
						switch (0)
						{
						}
						<>8__2 = new <>c__DisplayClass0_0();
						<>8__2.scene = this.scene;
						<>8__2.args = args;
						<>8__2.caseSession = BattleTestSession.Current;
					}
					try
					{
						int num2 = ((num == 0) ? 4 : 0);
						ETTask eTTask2 = default;
						while (true)
						{
							switch (num2)
							{
							case 5:
								if (<>8__1.CS$<>8__locals1.caseSession.CancelRequested)
								{
									break;
								}
								goto IL_0323;
							case 1:
								num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
								<>u__1 = eTTask2;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask2)), ref this);
								return;
							case 4:
								eTTask2 = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0317;
							case 2:
								((ETTask)(eTTask2)).GetResult();
								if (<>8__1.CS$<>8__locals1.caseSession != null)
								{
									num2 = 5;
									continue;
								}
								goto IL_0323;
							default:
							{
								<>8__1 = new <>c__DisplayClass0_1();
								<>8__1.CS$<>8__locals1 = <>8__2;
								BattleEntryData battleEntryData = PVEBattleEntryHelper.PrepareBattleState((Scene)(<>8__1.CS$<>8__locals1.scene), (<>8__1.CS$<>8__locals1.args.sceneId), (<>8__1.CS$<>8__locals1.args.seed), (string)(<>8__1.CS$<>8__locals1.args.fakeSptName), ((<>8__1.CS$<>8__locals1.args.bCloseAnimStream ? ((byte)1) : ((byte)0))) != 0, ((<>8__1.CS$<>8__locals1.args.IsReconnect ? ((byte)1) : ((byte)0))) != 0, (((<>8__1.CS$<>8__locals1.caseSession != null) ? ((byte)1) : ((byte)0))) != 0);
								<>c__DisplayClass0_1 obj = <>8__1;
								int seed = <>8__1.CS$<>8__locals1.args.seed;
								TraceRt.ViewEnter((ExprUtility.Xor((-1220845224), (-1293306009))));
								EngineRuntime engine = new EngineRuntime(seed);
								TraceRt.ViewExit();
								obj.engine = engine;
								Scene scene = <>8__1.CS$<>8__locals1.scene;
								Func<ETTask> func = () =>
								{
									Scene scene3 = default;
																		goto __obf_state_99_default;
									__obf_state_99_1:
										{
											BattleTestSession battleTestSession4 = <>8__1.CS$<>8__locals1.caseSession;
											Scene scene9 = scene3;
											TraceRt.ViewEnter((ExprUtility.Add((385378273), (-366503891))));
											bool flag = ((BattleTestSession)(battleTestSession4)).Claim((Scene)(scene9));
											TraceRt.ViewExit();
											if (flag)
											{
												goto IL_0060;
											}
											goto IL_00c4;
										}
									__obf_state_99_2:
										if (<>8__1.CS$<>8__locals1.caseSession == BattleTestSession.Current)
										{
											goto __obf_state_99_1;
										}
										goto IL_00c4;
									__obf_state_99_default:
										scene3 = ((Scene)(<>8__1.CS$<>8__locals1.scene)).CurrentScene();
										if (<>8__1.CS$<>8__locals1.caseSession != null)
										{
											goto __obf_state_99_2;
										}
										goto IL_0060;
									__obf_state_99_3:
										{
											Scene scene2 = scene3;
											EngineRuntime engineRuntime = <>8__1.engine;
											TraceRt.ViewEnter((ExprUtility.Add((1946774989), (-1560215475))));
											BattleAPI.BootPveCore((Scene)(scene2), (EngineRuntime)(engineRuntime));
											TraceRt.ViewExit();
											Scene scene4 = scene3;
											int num5 = 0;
											TraceRt.ViewEnter((524455268));
											((Entity)(scene4)).AddComponent<BattleScriptViewComponent>((((byte)num5)) != 0);
											TraceRt.ViewExit();
											Scene scene5 = scene3;
											EPreBattleType preBattleType = <>8__1.CS$<>8__locals1.args.preBattleType;
											TraceRt.ViewEnter((525463603));
											BattleAPI.SetPreBattleType((Scene)(scene5), (EPreBattleType)((int)preBattleType));
											TraceRt.ViewExit();
											Scene scene6 = scene3;
											int num6 = 0;
											TraceRt.ViewEnter((282002155));
											((Entity)(scene6)).AddComponent<BattleVoiceControlComponent>((((byte)num6)) != 0);
											TraceRt.ViewExit();
											Scene scene7 = scene3;
											int num7 = 0;
											TraceRt.ViewEnter((159711352));
											((Entity)(scene7)).AddComponent<BattleSettleComponent>((((byte)num7)) != 0);
											TraceRt.ViewExit();
											Scene scene8 = scene3;
											int num8 = ExprUtility.Xor((-2097817526), (-2097817525));
											TraceRt.ViewEnter((ExprUtility.Add((1283603113), (-853802771))));
											BattleAPI.BootPvePlayer((Scene)(scene8), (num8));
											TraceRt.ViewExit();
											return (ETTask)null;
										}
									IL_00c4:
										return (ETTask)null;
									IL_0060:
										goto __obf_state_99_3;


								};
								Func<ETTask> func2 = () => BattleAPI.WaitCatchUpFrames((Scene)(((Scene)(<>8__1.CS$<>8__locals1.scene)).CurrentScene()));
								int num3 = 0;
								TraceRt.ViewEnter((18656436));
								ETTask eTTask = SceneChangeHelper.GotoBattleAsync((Scene)(scene), (BattleEntryData)(battleEntryData), (Func<ETTask>)(func), (Func<ETTask>)(func2), (string)(""), (EBattleLoadMode)(num3));
								TraceRt.ViewExit();
								eTTask2 = ((ETTask)(eTTask)).GetAwaiter();
								if (!((ETTask)(eTTask2)).IsCompleted)
								{
									num2 = 1;
									continue;
								}
								goto IL_0317;
							}
							case 3:
								{
									PVEBattleEntryHelper.PostEnterBattle((Scene)(<>8__1.CS$<>8__locals1.scene), (((<>8__1.CS$<>8__locals1.caseSession == null) ? ((byte)1) : ((byte)0))) != 0);
									<>8__1 = null;
									break;
								}
								IL_0323:
								num2 = 3;
								continue;
								IL_0317:
								num2 = 2;
								continue;
							}
							break;
						}
					}
					catch (Exception ex)
					{
						int num2 = 0;
						Exception ex3 = default;
						BattleTestSession battleTestSession2 = default;
						while (true)
						{
							switch (num2)
							{
							default:
							{
								ex3 = ex;
								BattleTestSession battleTestSession3 = <>8__2.caseSession;
								if (battleTestSession3 == null)
								{
									battleTestSession2 = battleTestSession3;
									num2 = 2;
								}
								else
								{
									battleTestSession2 = battleTestSession3;
									num2 = 1;
								}
								continue;
							}
							case 1:
							{
								BattleTestSession battleTestSession = battleTestSession2;
								Exception ex2 = ex3;
								TraceRt.ViewEnter((437387992));
								((BattleTestSession)(battleTestSession)).Fault((Exception)(ex2));
								TraceRt.ViewExit();
								break;
							}
							case 2:
								break;
							}
							break;
						}
						throw;
					}
					finally
					{
						int num2 = 2;
						while (true)
						{
							switch (num2)
							{
							case 0:
								if (<>8__2.caseSession != null)
								{
									num2 = 1;
									continue;
								}
								break;
							default:
								if (num < 0)
								{
									num2 = 0;
									continue;
								}
								break;
							case 1:
								<>8__2.caseSession.LoadComplete = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
								break;
							}
							break;
						}
					}
				}
				catch (Exception ex4)
				{
					switch (0)
					{
					}
					Exception ex5 = ex4;
					<>1__state = -2;
					<>8__2 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex5));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				<>8__2 = null;
				((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult();
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[AsyncStateMachine(typeof(<Run>d__0))]
		protected unsafe override ETTask Run(Scene scene, Evt_EnterPVE args)
		{
			<Run>d__0 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.scene = scene;
			obj.args = args;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(EnterPVEEvent.<Run>d__0*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
