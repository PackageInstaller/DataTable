namespace VGame.YIUI
{
	public abstract class CultivationCommonMatchSettlementStage : CultivationScheduleStage
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <EnterPreprocess>d__4 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CultivationCommonMatchSettlementStage <>4__this;

			public CultivationStageSwitchContext context;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivationCommonMatchSettlementStage cultivationCommonMatchSettlementStage = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 4 : 6);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 6:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01c3;
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0193;
						case 8:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							((ETTask)(eTTask)).GetResult();
							eTTask = ((ETTask)(((CultivationCommonMatchSettlementStage)(cultivationCommonMatchSettlementStage)).<>n__1((context)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_0193;
						case 0:
							eTTask = ((ETTask)(((CultivationCommonMatchSettlementStage)(cultivationCommonMatchSettlementStage)).OnEnterPreprocess((context)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 8;
								continue;
							}
							goto IL_01c3;
						case 7:
							num2 = (cultivationCommonMatchSettlementStage.MatchSettled ? 5 : 0);
							continue;
						default:
							num2 = ((num == (1)) ? 3 : 7);
							continue;
						case 5:
							((CultivationComponent)(((CultivationScheduleStage)(cultivationCommonMatchSettlementStage)).Owner)).TransferToNextStage((cfg.Cultivation.EScheduleStageType)((int)((CultivationScheduleStage)(cultivationCommonMatchSettlementStage)).StageType));
							break;
						case 2:
							num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 9:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_01c3:
							num2 = 1;
							continue;
							IL_0193:
							num2 = 9;
							continue;
						}
						break;
					}
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception ex2 = ex;
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnEnterPreprocess>d__8 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CultivationCommonMatchSettlementStage <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivationCommonMatchSettlementStage cultivationCommonMatchSettlementStage = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 2 : 4);
					ETTask eTTask = default;
					EventDispatcherComponent eventDispatcherComponent2 = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
						{
							((ETTask)(eTTask)).GetResult();
							EventDispatcherComponent eventDispatcherComponent = ((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>();
							if (eventDispatcherComponent == null)
							{
								eventDispatcherComponent2 = eventDispatcherComponent;
								num2 = 5;
							}
							else
							{
								eventDispatcherComponent2 = eventDispatcherComponent;
								num2 = 3;
							}
							continue;
						}
						case 3:
							((EventDispatcherComponent)(eventDispatcherComponent2)).Dispatch((new Evt_BattleFinish
							{
								BattleId = cultivationCommonMatchSettlementStage.ViewData.SettleData.DungeonID,
								IsWin = ((BattleSettleData)(cultivationCommonMatchSettlementStage.ViewData.SettleData)).IsWin
							}));
							break;
						case 4:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0174;
						case 0:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							eTTask = ((ETTask)(BattleSettleUtils.OpenBattleSettlementPanel((cultivationCommonMatchSettlementStage.ViewData)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_0174;
						case 5:
							break;
							IL_0174:
							num2 = 1;
							continue;
						}
						break;
					}
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception ex2 = ex;
					<>1__state = -2;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <Prepare>d__3 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public CultivationCommonMatchSettlementStage <>4__this;

			public CultivationStageSwitchContext context;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivationCommonMatchSettlementStage cultivationCommonMatchSettlementStage = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num == 0) ? 5 : 3);
					ETTask<BattleSettleData> eTTask2 = default;
					ETTask<bool> eTTask = default;
					BattleSettleData battleSettleData = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
							return;
						case 8:
							flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
							break;
						case 4:
							cultivationCommonMatchSettlementStage.MatchSettled = ((CultivationCommonMatchSettlementStage)(cultivationCommonMatchSettlementStage)).IsMatchSettled();
							num2 = (cultivationCommonMatchSettlementStage.MatchSettled ? 8 : 2);
							continue;
						case 7:
							Log.LogError((string)("[Cultivation] 请求结算数据失败，无法进入结算阶段"));
							flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							break;
						case 0:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_013f;
						case 6:
							((CultivationCommonMatchSettlementStage)(cultivationCommonMatchSettlementStage)).OnPrepare((BattleSettleData)(battleSettleData));
							eTTask = ((ETTask<bool>)(((CultivationCommonMatchSettlementStage)(cultivationCommonMatchSettlementStage)).<>n__0((context)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 10;
								continue;
							}
							goto IL_013f;
						case 11:
							battleSettleData = ((ETTask<BattleSettleData>)(eTTask2)).GetResult();
							num2 = ((battleSettleData != null) ? 6 : 7);
							continue;
						default:
							num2 = ((num == ExprUtility.Xor((-2097817526), (-2097817525))) ? 0 : 4);
							continue;
						case 10:
							num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 5:
							eTTask2 = (ETTask<BattleSettleData>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01f8;
						case 2:
							eTTask2 = ((ETTask<BattleSettleData>)(((CultivationCommonMatchSettlementStage)(cultivationCommonMatchSettlementStage)).RequestSettleData())).GetAwaiter();
							if (!((ETTask<BattleSettleData>)(eTTask2)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_01f8;
						case 9:
							{
								flag = ((ETTask<bool>)(eTTask)).GetResult();
								break;
							}
							IL_01f8:
							num2 = 11;
							continue;
							IL_013f:
							num2 = 9;
							continue;
						}
						break;
					}
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception ex2 = ex;
					<>1__state = -2;
					((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult(((flag ? ((byte)1) : ((byte)0))) != 0);
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <RequestSettleData>d__6 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<BattleSettleData> <>t__builder;

			public CultivationCommonMatchSettlementStage <>4__this;

			private DungeonComponent <dungeon>5__2;

			private uint <battleId>5__3;

			private BattleSettleData <localSettle>5__4;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivationCommonMatchSettlementStage cultivationCommonMatchSettlementStage = <>4__this;
				BattleSettleData battleSettleData;
				try
				{
					int num2 = ((num == 0) ? 0 : 14);
					Scene scene2 = default;
					ref <RequestSettleData>d__6 reference = default;
					ref <RequestSettleData>d__6 reference6 = default;
					BattleSettleComponent battleSettleComponent2 = default;
					ETTask<BattleSettleInfo> eTTask = default;
					BattleSettleInfo battleSettleInfo3 = default;
					ref <RequestSettleData>d__6 reference4 = default;
					Scene scene3 = default;
					BattleSettleInfo battleSettleInfo5 = default;
					ref <RequestSettleData>d__6 reference2 = default;
					object obj3 = default;
					BattleSettleData battleSettleData2 = default;
					BattleSettleInfo battleSettleInfo = default;
					object obj = default;
					while (true)
					{
						ref <RequestSettleData>d__6 reference3;
						object obj4;
						BattleSettleInfo battleSettleInfo4;
						BattleSettleInfo battleSettleInfo2;
						object obj2;
						switch (num2)
						{
						default:
						{
							<dungeon>5__2 = ((Entity)(((CultivationScheduleStage)(cultivationCommonMatchSettlementStage)).Owner)).DungeonComp();
							<battleId>5__3 = ((DungeonComponent)(<dungeon>5__2)).GetDungeonBattleID();
							Scene scene = ((Entity)(((CultivationScheduleStage)(cultivationCommonMatchSettlementStage)).Owner)).ClientScene();
							if (scene == null)
							{
								scene2 = scene;
								reference = ref this;
								num2 = 9;
							}
							else
							{
								scene2 = scene;
								reference = ref this;
								num2 = 12;
							}
							continue;
						}
						case 3:
							reference3 = ref reference6;
							obj4 = ((BattleSettleComponent)(battleSettleComponent2)).GetBattleSettleData();
							goto IL_0385;
						case 20:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<BattleSettleData>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 4:
							battleSettleInfo4 = battleSettleInfo3;
							if (<battleId>5__3 != ((DungeonComponent)(<dungeon>5__2)).GetDungeonBattleID())
							{
								goto IL_03a3;
							}
							battleSettleInfo3 = battleSettleInfo4;
							num2 = 2;
							continue;
						case 19:
						{
							ref <RequestSettleData>d__6 reference5 = ref reference4;
							BattleSettleComponent battleSettleComponent = ((Entity)(scene3)).GetComponent<BattleSettleComponent>();
							if (battleSettleComponent == null)
							{
								battleSettleComponent2 = battleSettleComponent;
								reference6 = ref reference5;
								num2 = 15;
							}
							else
							{
								battleSettleComponent2 = battleSettleComponent;
								reference6 = ref reference5;
								num2 = 3;
							}
							continue;
						}
						case 18:
							reference3 = ref reference4;
							obj4 = null;
							goto IL_0385;
						case 7:
							battleSettleInfo5 = ((ETTask<BattleSettleInfo>)(eTTask)).GetResult();
							num2 = ((battleSettleInfo5 != null) ? 1 : 5);
							continue;
						case 12:
						{
							ref <RequestSettleData>d__6 reference7 = ref reference;
							Scene scene4 = ((Scene)(scene2)).CurrentScene();
							if (scene4 == null)
							{
								scene3 = scene4;
								reference4 = ref reference7;
								num2 = 18;
							}
							else
							{
								scene3 = scene4;
								reference4 = ref reference7;
								num2 = 19;
							}
							continue;
						}
						case 15:
							reference3 = ref reference6;
							obj4 = null;
							goto IL_0385;
						case 2:
							battleSettleInfo2 = battleSettleInfo3;
							obj2 = <localSettle>5__4;
							goto IL_03bf;
						case 9:
							reference3 = ref reference;
							obj4 = null;
							goto IL_0385;
						case 10:
							num2 = ((((Entity)(((CultivationScheduleStage)(cultivationCommonMatchSettlementStage)).Owner)).ClientScene() == null) ? 8 : 13);
							continue;
						case 0:
							eTTask = (ETTask<BattleSettleInfo>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_02ad;
						case 5:
							battleSettleData = null;
							break;
						case 1:
							battleSettleInfo4 = battleSettleInfo5;
							if (<battleId>5__3 != 0)
							{
								battleSettleInfo3 = battleSettleInfo4;
								num2 = 4;
								continue;
							}
							goto IL_03a3;
						case 17:
							reference2.<localSettle>5__4 = (BattleSettleData)obj3;
							eTTask = ((ETTask<BattleSettleInfo>)(((DungeonComponent)(<dungeon>5__2)).RequestFightPveSettleInfo())).GetAwaiter();
							if (!((ETTask<BattleSettleInfo>)(eTTask)).IsCompleted)
							{
								num2 = 20;
								continue;
							}
							goto IL_02ad;
						case 16:
							battleSettleInfo2 = battleSettleInfo3;
							obj2 = null;
							goto IL_03bf;
						case 11:
							battleSettleData2 = BattleSettleUtils.ConvertSettleDataFromServer((BattleSettleInfo)(battleSettleInfo), (BattleSettleData)(obj));
							num2 = ((battleSettleData2 != null) ? 10 : 6);
							continue;
						case 6:
							Log.LogError((string)("[Cultivation] RequestSettleData 养成战斗结算数据转换失败"));
							battleSettleData = null;
							break;
						case 8:
							Log.LogError((string)("[Cultivation] RequestSettleData 客户端场景为空"));
							battleSettleData = null;
							break;
						case 13:
							{
								battleSettleData = battleSettleData2;
								break;
							}
							IL_02ad:
							num2 = 7;
							continue;
							IL_0385:
							obj3 = obj4;
							reference2 = ref reference3;
							num2 = 17;
							continue;
							IL_03bf:
							obj = obj2;
							battleSettleInfo = battleSettleInfo2;
							num2 = 11;
							continue;
							IL_03a3:
							battleSettleInfo3 = battleSettleInfo4;
							num2 = 16;
							continue;
						}
						break;
					}
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception ex2 = ex;
					<>1__state = -2;
					<dungeon>5__2 = null;
					<localSettle>5__4 = null;
					((ETAsyncTaskMethodBuilder<BattleSettleData>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				<dungeon>5__2 = null;
				<localSettle>5__4 = null;
				((ETAsyncTaskMethodBuilder<BattleSettleData>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult((BattleSettleData)(battleSettleData));
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<BattleSettleData>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		protected bool MatchSettled;

		protected BattleSettlementData ViewData;

		public sealed override void GatherResources(List<string> lstRes)
		{
			int num = 0;
			CBattleSettle cBattleSettle = default;
			int vTypeID = default;
			CCharacter cCharacter = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (MatchSettled)
					{
						return;
					}
					break;
				case 1:
				{
					((CultivationScheduleStage)(this)).GatherResources((List<string>)(lstRes));
					List<CharacterSettleData>.Enumerator enumerator = ViewData.SettleData.Characters.GetEnumerator();
					try
					{
						while (true)
						{
							switch (0)
							{
							}
							if (!enumerator.MoveNext())
							{
								return;
							}
							num = 1;
							while (true)
							{
								switch (num)
								{
								case 0:
									cBattleSettle = ((TbBattleSettle)(((Tables)(CfgManager.tables)).TbBattleSettle)).GetOrDefault((vTypeID));
									if (cBattleSettle != null)
									{
										num = 2;
										continue;
									}
									break;
								case 3:
									lstRes.Add(((CUnit)(cCharacter)).Prefab);
									goto IL_00c6;
								default:
									vTypeID = enumerator.Current.vTypeID;
									cCharacter = ((TbCharacter)(((Tables)(CfgManager.tables)).TbCharacter)).GetCharacterById((vTypeID));
									if (cCharacter != null)
									{
										num = 3;
										continue;
									}
									goto IL_00c6;
								case 2:
									{
										List<string>.Enumerator enumerator2 = ((CBattleSettle)(cBattleSettle)).AnimList.GetEnumerator();
										try
										{
											while (true)
											{
												IL_0164:
												num = 1;
												while (true)
												{
													switch (num)
													{
													case 1:
														if (!enumerator2.MoveNext())
														{
															goto end_IL_012a;
														}
														num = 0;
														continue;
													}
													string current = enumerator2.Current;
													lstRes.Add(current);
													goto IL_0164;
													continue;
													end_IL_012a:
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
												((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
												break;
											}
										}
										break;
									}
									IL_00c6:
									num = 0;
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
				num = 1;
			}
		}

		[AsyncStateMachine(typeof(<Prepare>d__3))]
		public unsafe sealed override ETTask<bool> Prepare(CultivationStageSwitchContext context)
		{
			<Prepare>d__3 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.context = context;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<EnterPreprocess>d__4))]
		public unsafe sealed override ETTask EnterPreprocess(CultivationStageSwitchContext context)
		{
			<EnterPreprocess>d__4 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.context = context;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private bool IsMatchSettled()
		{
			int num = 2;
			CultivationArchiveComponent cultivationArchiveComponent = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)(0) != 0;
				case 1:
					return (uint)((CultivationArchiveComponent)(cultivationArchiveComponent)).GetMatchResultInScheduleHistory((((CultivationComponent)(((CultivationScheduleStage)(this)).Owner)).GetScheduleID())) > (uint)(0);
				}
				cultivationArchiveComponent = ((CultivationComponent)(((CultivationScheduleStage)(this)).Owner)).ArchiveComp();
				num = ((cultivationArchiveComponent != null) ? 1 : 0);
			}
		}

		[AsyncStateMachine(typeof(<RequestSettleData>d__6))]
		private unsafe ETTask<BattleSettleData> RequestSettleData()
		{
			<RequestSettleData>d__6 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<BattleSettleData>.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<BattleSettleData>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<BattleSettleData>*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected abstract void OnPrepare(BattleSettleData settleData);

		[AsyncStateMachine(typeof(<OnEnterPreprocess>d__8))]
		protected unsafe virtual ETTask OnEnterPreprocess(CultivationStageSwitchContext context)
		{
			<OnEnterPreprocess>d__8 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public override ETTask ExitPostprocess(CultivationStageSwitchContext context)
		{
			BattleSettleUtils.CloseAllSettlementPanel();
			return ((CultivationScheduleStage)(this)).ExitPostprocess((context));
		}
	}
}
