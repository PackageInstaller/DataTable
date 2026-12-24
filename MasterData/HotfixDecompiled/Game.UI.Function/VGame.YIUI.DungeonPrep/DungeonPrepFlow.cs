namespace VGame.YIUI.DungeonPrep
{
	public static class DungeonPrepFlow
	{
		private readonly struct GrandSlamStageTexts(int noneLine1, int noneLine2, int noneLine3, int metLine1, int metLine2, int metLine3, int metLine4)
		{
			public readonly int NoneLine1 = noneLine1;

			public readonly int NoneLine2 = noneLine2;

			public readonly int NoneLine3 = noneLine3;

			public readonly int MetLine1 = metLine1;

			public readonly int MetLine2 = metLine2;

			public readonly int MetLine3 = metLine3;

			public readonly int MetLine4 = metLine4;
		}

		private sealed class GrandSlamStageContent
		{
			public string Header;

			public readonly List<ConditionMetLineData> Conditions = new List<ConditionMetLineData>(2);

			public string Footer;
		}

		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Predicate<MemoryCardBriefData> <>9__35_0;

			internal bool <EvaluateGrandSlamStage>b__35_0(MemoryCardBriefData card)
			{
				return ((MemoryCardBriefData)(card)).FinalSuccess;
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass15_0
		{
			public ReflectionBagCardData card;

			internal bool <CalcChessCardsCost>b__0(cfg.Board.CChessLevel x)
			{
				return ((cfg.Board.CChessLevel)(x)).ChessLevel == card.Level - (1);
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass21_0
		{
			public int scriptID;

			internal bool <GetStoryTeam>b__0(CultivationStoryScriptDetailData x)
			{
				return ((CultivationStoryScriptDetailData)(x)).ScriptID == scriptID;
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass23_0
		{
			[StructLayout(LayoutKind.Auto)]
			private struct <<DepartAsync>b__1>d : IAsyncStateMachine
			{
				public int <>1__state;

				public ETAsyncTaskMethodBuilder <>t__builder;

				public Func<ETTask> close;

				public MessageBoxStyle style;

				public <>c__DisplayClass23_0 <>4__this;

				private object <>u__1;

				private unsafe void MoveNext()
				{
					switch (0)
					{
					}
					int num = <>1__state;
					<>c__DisplayClass23_0 obj = <>4__this;
					try
					{
						int num2 = ((num == 0) ? 1 : 2);
						ETTask eTTask = default;
						while (true)
						{
							switch (num2)
							{
							case 4:
								((ETTask)(eTTask)).GetResult();
								if (style == (MessageBoxStyle)ExprUtility.Xor((-2097817526), (-2097817525)))
								{
									num2 = 3;
									continue;
								}
								goto end_IL_0037;
							case 3:
								((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<MatchRecordPanel, MatchRecordPanelMode, int>((MatchRecordPanelMode)(0), (obj.scriptId), (EWindowOpenOption)(0)))).Coroutine();
								goto end_IL_0037;
							default:
								eTTask = ((ETTask)(close())).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 0;
									continue;
								}
								break;
							case 0:
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 1:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								break;
							}
							num2 = 4;
							continue;
							end_IL_0037:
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

			public int scriptId;

			public DungeonFlowContext context;

			public int version;

			public List<MemoryCardBriefData> recordIndex;

			[AsyncStateMachine(typeof(<<DepartAsync>b__1>d))]
			internal unsafe ETTask <DepartAsync>b__1(MessageBoxStyle style, Func<ETTask> close)
			{
				<<DepartAsync>b__1>d obj = default;
				obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
				obj.<>4__this = this;
				obj.style = style;
				obj.close = close;
				obj.<>1__state = -1;
				((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
				return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
			}

			internal void <DepartAsync>b__0(bool skipConsumePhysical)
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					default:
						if (context.DepartureVersion != version)
						{
							return;
						}
						break;
					case 1:
					{
						DungeonFlowContext dungeonFlowContext = context;
						dungeonFlowContext.DepartureVersion = ExprUtility.Add((dungeonFlowContext.DepartureVersion), (1));
						((ETTask)(DungeonPrepFlow.ContinueDepartAsync((DungeonFlowContext)(context), (scriptId), ((skipConsumePhysical ? ((byte)1) : ((byte)0))) != 0, (List<MemoryCardBriefData>)(recordIndex)))).Coroutine();
						return;
					}
					}
					num = 1;
				}
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass34_0
		{
			[StructLayout(LayoutKind.Auto)]
			private struct <<ConfirmGrandSlamStage>b__2>d : IAsyncStateMachine
			{
				public int <>1__state;

				public ETAsyncTaskMethodBuilder <>t__builder;

				public Func<ETTask> close;

				public <>c__DisplayClass34_0 <>4__this;

				public MessageBoxStyle style;

				private object <>u__1;

				private unsafe void MoveNext()
				{
					switch (0)
					{
					}
					int num = <>1__state;
					<>c__DisplayClass34_0 obj = <>4__this;
					try
					{
						int num2 = ((num != 0) ? 1 : 3);
						ETTask eTTask = default;
						while (true)
						{
							switch (num2)
							{
							case 0:
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							default:
								eTTask = ((ETTask)(close())).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 0;
									continue;
								}
								goto IL_0050;
							case 3:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0050;
							case 2:
								{
									((ETTask)(eTTask)).GetResult();
									Complete2((((style == (MessageBoxStyle)(1)) ? ((byte)1) : ((byte)0))) != 0);
									break;
								}
								IL_0050:
								num2 = 2;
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

			public bool completed;

			public ETTask<bool> tcs;

			public GrandSlamStageContent content;

			internal void <ConfirmGrandSlamStage>b__1(object ui)
			{
				int num = 1;
				List_ConditionMet list_ConditionMet = default;
				while (true)
				{
					switch (num)
					{
					default:
						list_ConditionMet = ui as List_ConditionMet;
						if (list_ConditionMet != null)
						{
							break;
						}
						return;
					case 0:
						((List_ConditionMet)(list_ConditionMet)).SetData((string)(content.Header), (IReadOnlyList<ConditionMetLineData>)(content.Conditions), (string)(content.Footer));
						return;
					}
					num = 0;
				}
			}

			[AsyncStateMachine(typeof(<<ConfirmGrandSlamStage>b__2>d))]
			internal unsafe ETTask <ConfirmGrandSlamStage>b__2(MessageBoxStyle style, Func<ETTask> close)
			{
				<<ConfirmGrandSlamStage>b__2>d obj = default;
				obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
				obj.<>4__this = this;
				obj.style = style;
				obj.close = close;
				obj.<>1__state = -1;
				((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
				return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass7_0
		{
			public int bagID;

			internal bool <BuildDungeonPrepData>b__0(ReflectionBagData x)
			{
				return x.BagID == bagID;
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass7_1
		{
			public ReflectionBagCardData saved;

			internal bool <BuildDungeonPrepData>b__1(ReflectionBagCardData x)
			{
				int num;
				if (x != null)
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
					case 1:
						return x.ChessID == saved.ChessID;
					case 0:
						return (byte)(0) != 0;
					}
					if (saved == null)
					{
						break;
					}
					num = 1;
				}
				goto IL_001c;
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <ConfirmGrandSlamStage>d__34 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public int scriptID;

			private <>c__DisplayClass34_0 <>8__1;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				bool flag;
				try
				{
					int num2 = ((num == 0) ? 10 : 3);
					ETTask eTTask2 = default;
					ScenarioComponent scenarioComponent = default;
					ETTask<bool> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 11:
							((ETTask)(eTTask2)).GetResult();
							scenarioComponent = ((Entity)(YIUIComponent.ClientScene)).ScenarioComp();
							num2 = ((scenarioComponent == null) ? 8 : 9);
							continue;
						case 7:
							eTTask2 = ((ETTask)(DungeonPrepFlow.FillMemoryCardMembers((List<MemoryCardBriefData>)(((ScenarioComponent)(scenarioComponent)).GetStartupMemoryCards())))).GetAwaiter();
							if (!((ETTask)(eTTask2)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_00f6;
						case 5:
							<>8__1 = new <>c__DisplayClass34_0();
							scenarioComponent = ((Entity)(YIUIComponent.ClientScene)).ScenarioComp();
							num2 = ((scenarioComponent == null) ? 1 : 7);
							continue;
						case 0:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
							return;
						case 8:
							flag = (byte)(0) != 0;
							break;
						default:
							num2 = ((num != (1)) ? 5 : 6);
							continue;
						case 4:
							num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 9:
						{
							List<MemoryCardBriefData> list = ((ScenarioComponent)(scenarioComponent)).GetStartupMemoryCards();
							List<IPCharacterData> list2 = ((ScenarioComponent)(scenarioComponent)).GetStartupIPCharacters();
							GrandSlamStageResult grandSlamStageResult = DungeonPrepFlow.EvaluateGrandSlamStage((scriptID), (List<MemoryCardBriefData>)(list), (List<IPCharacterData>)(list2));
							<>8__1.content = DungeonPrepFlow.BuildGrandSlamStageContent((GrandSlamStageResult)(grandSlamStageResult));
							<>8__1.tcs = ETTask<bool>.Create((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
							<>8__1.completed = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							PopupData popupData = new PopupData
							{
								PopupState = (CommonPopupState)(1),
								Style = (MessageBoxStyle)3,
								Title = YIUIL10N.GetText((ExprUtility.Xor((-506612511), (-506911761)))),
								ContentPrefabPath = "VGameUI/Common/Prefabs/Item/List_ConditionMet.prefab",
								UIType = typeof(List_ConditionMet),
								DependentItems = new List<string> { "VGameUI/Common/Prefabs/Item/Item_ConditionMet.prefab" },
								SetupUIAction = (object ui) =>
								{
									int num3 = 1;
									List_ConditionMet list_ConditionMet = default;
									while (true)
									{
										switch (num3)
										{
										default:
											list_ConditionMet = ui as List_ConditionMet;
											if (list_ConditionMet == null)
											{
												return;
											}
											break;
										case 0:
											((List_ConditionMet)(list_ConditionMet)).SetData((string)(<>8__1.content.Header), (IReadOnlyList<ConditionMetLineData>)(<>8__1.content.Conditions), (string)(<>8__1.content.Footer));
											return;
										}
										num3 = 0;
									}
								},
								OkLabel = YIUIL10N.GetText((300822)),
								CancelLabel = YIUIL10N.GetText((ExprUtility.Multiply((-758024463), (-2117550457)))),
								Callback = [AsyncStateMachine(typeof(<>c__DisplayClass34_0.<<ConfirmGrandSlamStage>b__2>d))] (MessageBoxStyle style, Func<ETTask> close) =>
								{
									<>c__DisplayClass34_0.<<ConfirmGrandSlamStage>b__2>d obj = default;
									obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
									obj.<>4__this = <>8__1;
									obj.style = style;
									obj.close = close;
									obj.<>1__state = -1;
									((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
									return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
								}
							};
							TraceRt.ViewEnter((ExprUtility.Multiply((519859301), (-1708208337))));
							UIHelper.ShowPopup((PopupData)(popupData));
							TraceRt.ViewExit();
							eTTask = ((ETTask<bool>)(<>8__1.tcs)).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_01b5;
						}
						case 6:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01b5;
						case 1:
							flag = (byte)(0) != 0;
							break;
						case 10:
							eTTask2 = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00f6;
						case 2:
							{
								flag = ((ETTask<bool>)(eTTask)).GetResult();
								break;
							}
							IL_01b5:
							num2 = 2;
							continue;
							IL_00f6:
							num2 = 11;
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
					<>8__1 = null;
					((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				<>8__1 = null;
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
		private struct <ContinueDepartAsync>d__24 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public DungeonFlowContext context;

			public int scriptId;

			public List<MemoryCardBriefData> recordIndex;

			public bool skipConsumePhysical;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = 2;
					int? num5 = default;
					ScenarioComponent scenarioComponent2 = default;
					CultivationStartupData cultivationStartupData = default;
					int num6 = default;
					ETTask<bool> eTTask2 = default;
					ScenarioComponent scenarioComponent6 = default;
					int? num11 = default;
					ScenarioComponent scenarioComponent4 = default;
					CultivationStartupData cultivationStartupData2 = default;
					ETTask eTTask = default;
					int num10 = default;
					ScenarioComponent scenarioComponent3 = default;
					int num7 = default;
					while (true)
					{
						int num3;
						int? num4;
						switch (num2)
						{
						case 0:
							num3 = 1;
							goto IL_01a5;
						case 6:
							num3 = ((((num5 == scriptId) ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0))) ? 1 : 0);
							goto IL_01a5;
						case 7:
							context.IsDeparting = (byte)(1) != 0;
							break;
						default:
							if ((uint)num > (uint)2)
							{
								num2 = 8;
								continue;
							}
							break;
						case 9:
						{
							CultivationStartupData startupData = scenarioComponent2.StartupData;
							if (startupData == null)
							{
								cultivationStartupData = startupData;
								num2 = 5;
							}
							else
							{
								cultivationStartupData = startupData;
								num2 = 4;
							}
							continue;
						}
						case 1:
							if (num6 != 0)
							{
								goto end_IL_002b;
							}
							num2 = 7;
							continue;
						case 3:
						{
							ScenarioComponent scenarioComponent = ((Entity)(YIUIComponent.ClientScene)).ScenarioComp();
							if (scenarioComponent == null)
							{
								scenarioComponent2 = scenarioComponent;
								num2 = 0;
							}
							else
							{
								scenarioComponent2 = scenarioComponent;
								num2 = 9;
							}
							continue;
						}
						case 5:
							num4 = null;
							goto IL_0197;
						case 4:
							num4 = ((CultivationStartupData)(cultivationStartupData)).ScriptID;
							goto IL_0197;
						case 8:
							{
								if (context.IsDeparting)
								{
									goto end_IL_002b;
								}
								num2 = 3;
								continue;
							}
							IL_0197:
							num5 = num4;
							num2 = 6;
							continue;
							IL_01a5:
							num6 = num3;
							num2 = 1;
							continue;
						}
						try
						{
							num2 = num switch
							{
								2 => 8, 
								0 => 11, 
								1 => 9, 
								_ => 13, 
							};
							while (true)
							{
								ScenarioComponent scenarioComponent5;
								int num8;
								int num12;
								int? num9;
								switch (num2)
								{
								case 11:
									eTTask2 = (ETTask<bool>)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_0563;
								case 12:
									scenarioComponent5 = scenarioComponent6;
									num8 = ExprUtility.Xor((-2097817526), (-2097817525));
									goto IL_0622;
								case 16:
									num12 = ((((num11 == scriptId) ? 1 : 0) == 0) ? 1 : 0);
									goto IL_05f8;
								case 20:
								{
									CultivationStartupData startupData2 = scenarioComponent4.StartupData;
									if (startupData2 == null)
									{
										cultivationStartupData2 = startupData2;
										num2 = 1;
									}
									else
									{
										cultivationStartupData2 = startupData2;
										num2 = 18;
									}
									continue;
								}
								case 14:
									num = (<>1__state = 1);
									<>u__1 = eTTask;
									((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
									return;
								case 0:
									eTTask = ((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<MatchCommissionPreviewPanel>((EWindowOpenOption)(0)))).GetAwaiter();
									if (!((ETTask)(eTTask)).IsCompleted)
									{
										num2 = 14;
										continue;
									}
									goto IL_02be;
								case 15:
									num12 = 1;
									goto IL_05f8;
								case 6:
									if (!((ETTask<bool>)(eTTask2)).GetResult())
									{
										break;
									}
									num2 = 19;
									continue;
								case 7:
								{
									ScenarioComponent scenarioComponent7 = scenarioComponent4;
									if (!skipConsumePhysical)
									{
										scenarioComponent6 = scenarioComponent7;
										num2 = 2;
									}
									else
									{
										scenarioComponent6 = scenarioComponent7;
										num2 = 12;
									}
									continue;
								}
								case 1:
									num9 = null;
									goto IL_05ea;
								case 5:
									((ETTask)(eTTask)).GetResult();
									break;
								case 19:
									scenarioComponent4 = ((Entity)(YIUIComponent.ClientScene)).ScenarioComp();
									num2 = ((scenarioComponent4 != null) ? 20 : 15);
									continue;
								default:
									eTTask2 = ((ETTask<bool>)(DungeonDepartCarryConfirm.ConfirmIfNeededAsync((scriptId), (List<MemoryCardBriefData>)(recordIndex)))).GetAwaiter();
									if (!((ETTask<bool>)(eTTask2)).IsCompleted)
									{
										num2 = 22;
										continue;
									}
									goto IL_0563;
								case 8:
									eTTask = (ETTask)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_0370;
								case 21:
									eTTask = ((ETTask)(DungeonPrepFlow.StartCultivationScript())).GetAwaiter();
									if (!((ETTask)(eTTask)).IsCompleted)
									{
										num2 = 10;
										continue;
									}
									goto IL_0370;
								case 17:
									if (num10 == 0)
									{
										num2 = 7;
										continue;
									}
									break;
								case 2:
									scenarioComponent5 = scenarioComponent6;
									num8 = 0;
									goto IL_0622;
								case 18:
									num9 = ((CultivationStartupData)(cultivationStartupData2)).ScriptID;
									goto IL_05ea;
								case 22:
									num = (<>1__state = 0);
									<>u__1 = eTTask2;
									((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
									return;
								case 4:
									((ScenarioComponent)(scenarioComponent3)).SetSkipConsumePhysical((num7));
									num2 = (((ScenarioComponent)(scenarioComponent4)).IsMatchCommission() ? 0 : 21);
									continue;
								case 10:
									num = (<>1__state = 2);
									<>u__1 = eTTask;
									((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
									return;
								case 9:
									eTTask = (ETTask)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_02be;
								case 3:
									{
										((ETTask)(eTTask)).GetResult();
										break;
									}
									IL_0622:
									num7 = num8;
									scenarioComponent3 = scenarioComponent5;
									num2 = 4;
									continue;
									IL_02be:
									num2 = 5;
									continue;
									IL_0370:
									num2 = 3;
									continue;
									IL_0563:
									num2 = 6;
									continue;
									IL_05ea:
									num11 = num9;
									num2 = 16;
									continue;
									IL_05f8:
									num10 = num12;
									num2 = 17;
									continue;
								}
								break;
							}
						}
						finally
						{
							num2 = 0;
							while (true)
							{
								switch (num2)
								{
								default:
									if (num < 0)
									{
										goto IL_0671;
									}
									break;
								case 1:
									context.IsDeparting = (byte)(0) != 0;
									break;
								}
								break;
								IL_0671:
								num2 = 1;
							}
						}
						break;
						continue;
						end_IL_002b:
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
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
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
		private struct <DepartAsync>d__23 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public DungeonFlowContext context;

			private <>c__DisplayClass23_0 <>8__1;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = 20;
					List<MemoryCardBriefData> list = default;
					ScenarioComponent scenarioComponent = default;
					int num3 = default;
					CultivationStartupData cultivationStartupData = default;
					cfg.Cultivation.CCultivationScript cCultivationScript = default;
					int num5 = default;
					int? num11 = default;
					int num9 = default;
					ETTask eTTask = default;
					MemoryCardBriefInfoResult memoryCardBriefInfoResult = default;
					<>c__DisplayClass23_0 obj4 = default;
					ETTask<MemoryCardBriefInfoResult> eTTask3 = default;
					ETTask<bool> eTTask4 = default;
					ETTask<EProtocolDuplicateChoice> eTTask2 = default;
					EProtocolDuplicateChoice eProtocolDuplicateChoice = default;
					<>c__DisplayClass23_0 obj2 = default;
					object recordIndex = default;
					ScenarioComponent scenarioComponent3 = default;
					CultivationStartupData cultivationStartupData2 = default;
					int? num15 = default;
					int num12 = default;
					while (true)
					{
						int? num6;
						int num10;
						int num4;
						switch (num2)
						{
						case 21:
							list = ((ScenarioComponent)(scenarioComponent)).GetStartupMemoryCards();
							num2 = (CultivationViewUtil.CheckMatchRecordDurability((List<MemoryCardBriefData>)(list), out num3) ? 7 : 1);
							continue;
						case 16:
							num6 = ((CultivationStartupData)(cultivationStartupData)).ScriptID;
							goto IL_0534;
						case 10:
							if (<>8__1.context.IsDeparting)
							{
								goto end_IL_002b;
							}
							num2 = 18;
							continue;
						case 14:
							if (!DungeonPrepFlow.IsMemoryCardRatingMeetDifficulty((<>8__1.scriptId), (((CultivationStartupData)(scenarioComponent.StartupData)).Difficulty), (DungeonPrepFlow.CalcMemoryCardTotalPoint((List<MemoryCardBriefData>)(list)))))
							{
								num2 = 13;
								continue;
							}
							goto IL_0178;
						case 3:
							num10 = ((((((cfg.Cultivation.CCultivationScript)(cCultivationScript)).Type == (cfg.Cultivation.EScriptType)(1)) ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0))) ? 1 : 0);
							goto IL_056c;
						default:
							if ((uint)num > (uint)ExprUtility.Add((2018297415), (-2018297411)))
							{
								num2 = 8;
								continue;
							}
							break;
						case 4:
							num4 = 1;
							goto IL_0542;
						case 6:
							if (num5 != 0)
							{
								goto IL_01f5;
							}
							num2 = 21;
							continue;
						case 2:
						{
							cfg.Cultivation.CCultivationScript cCultivationScript2 = ((cfg.Cultivation.TbCultivationScript)(((Tables)(CfgManager.tables)).TbCultivationScript)).GetOrDefault((<>8__1.scriptId));
							if (cCultivationScript2 == null)
							{
								cCultivationScript = cCultivationScript2;
								num2 = 19;
							}
							else
							{
								cCultivationScript = cCultivationScript2;
								num2 = 3;
							}
							continue;
						}
						case 18:
						{
							<>c__DisplayClass23_0 obj = <>8__1;
							DungeonFlowContext dungeonFlowContext = <>8__1.context;
							obj.version = (dungeonFlowContext.DepartureVersion = ExprUtility.Add((dungeonFlowContext.DepartureVersion), (1)));
							<>8__1.scriptId = <>8__1.context.ScriptID;
							scenarioComponent = ((Entity)(YIUIComponent.ClientScene)).ScenarioComp();
							if (<>8__1.scriptId > ExprUtility.Multiply((-1691519837), (0)))
							{
								num2 = ((scenarioComponent == null) ? 4 : 11);
								continue;
							}
							goto IL_01f5;
						}
						case 12:
							num4 = ((((num11 == <>8__1.scriptId) ? 1 : 0) == 0) ? 1 : 0);
							goto IL_0542;
						case 15:
							<>8__1.context.IsDeparting = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
							break;
						case 1:
							CultivationViewUtil.ShowMatchRecordDurabilityNotEnoughTips((num3));
							goto end_IL_002b;
						case 13:
						{
							PopupData popupData = new PopupData
							{
								PopupState = (CommonPopupState)(1),
								Title = "提示",
								Style = (MessageBoxStyle)ExprUtility.Xor((-2097817526), (-2097817525)),
								ContentText = Lang.GetText((300919), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0),
								OkLabel = "确定"
							};
							TraceRt.ViewEnter((309992315));
							UIHelper.ShowPopup((PopupData)(popupData));
							TraceRt.ViewExit();
							goto end_IL_002b;
						}
						case 5:
							Log.Warning((string)("[DungeonPrepFlow] 出发取消：启动剧本为空或已切换"));
							goto end_IL_002b;
						case 19:
							num10 = ExprUtility.Xor((-2097817526), (-2097817525));
							goto IL_056c;
						case 0:
							if (num9 != 0)
							{
								num2 = 14;
								continue;
							}
							goto IL_0178;
						case 17:
						{
							int num7 = 0;
							int num8 = ExprUtility.Multiply((-1691519837), (0));
							TraceRt.ViewEnter((536148306));
							UIHelper.ShowTips((string)("原选择的心得卡已失效或评分不足，请重新选择"), (TipsMode)(num7), (num8));
							TraceRt.ViewExit();
							goto end_IL_002b;
						}
						case 9:
							num6 = null;
							goto IL_0534;
						case 11:
						{
							CultivationStartupData startupData = scenarioComponent.StartupData;
							if (startupData == null)
							{
								cultivationStartupData = startupData;
								num2 = 9;
							}
							else
							{
								cultivationStartupData = startupData;
								num2 = 16;
							}
							continue;
						}
						case 7:
							num2 = ((DungeonPrepFlow.CalcChessCardsCost((List<ReflectionBagCardData>)(((ScenarioComponent)(scenarioComponent)).GetStartupChessBag().Item2)) > DungeonPrepFlow.CalcMemoryCardTotalPoint((List<MemoryCardBriefData>)(list))) ? 17 : 2);
							continue;
						case 8:
							{
								<>8__1 = new <>c__DisplayClass23_0();
								<>8__1.context = context;
								if (<>8__1.context == null)
								{
									goto end_IL_002b;
								}
								num2 = 10;
								continue;
							}
							IL_0542:
							num5 = num4;
							num2 = 6;
							continue;
							IL_056c:
							num9 = num10;
							num2 = 0;
							continue;
							IL_0534:
							num11 = num6;
							num2 = 12;
							continue;
							IL_0178:
							num2 = 15;
							continue;
							IL_01f5:
							num2 = 5;
							continue;
						}
						try
						{
							num2 = num switch
							{
								2 => 14, 
								3 => 10, 
								0 => 6, 
								4 => 24, 
								1 => 5, 
								_ => 17, 
							};
							while (true)
							{
								<>c__DisplayClass23_0 obj3;
								object obj5;
								bool flag;
								switch (num2)
								{
								case 23:
									num = (<>1__state = 3);
									<>u__1 = eTTask;
									((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
									return;
								case 16:
								{
									<>c__DisplayClass23_0 obj6 = <>8__1;
									if (memoryCardBriefInfoResult == null)
									{
										obj4 = obj6;
										num2 = 18;
									}
									else
									{
										obj4 = obj6;
										num2 = 19;
									}
									continue;
								}
								case 19:
									obj3 = obj4;
									obj5 = memoryCardBriefInfoResult.IndexList;
									break;
								case 21:
									if (memoryCardBriefInfoResult.TotalCount >= ((cfg.Cultivation.TbCultivationCONST)(((Tables)(CfgManager.tables)).TbCultivationCONST)).MemoryCardMaximumValue)
									{
										num2 = 26;
										continue;
									}
									goto IL_095d;
								case 6:
									eTTask3 = (ETTask<MemoryCardBriefInfoResult>)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_0877;
								case 25:
									((ETTask)(eTTask)).GetResult();
									goto end_IL_0587;
								case 2:
									if (!DungeonPrepFlow.IsTabEnterable((DungeonFlowContext)(<>8__1.context), (<>8__1.scriptId), (Item_PrgTabBase.ETabSeq)(4)))
									{
										goto end_IL_0587;
									}
									num2 = 3;
									continue;
								case 9:
									eTTask4 = ((ETTask<bool>)(DungeonPrepFlow.ConfirmGrandSlamStage((<>8__1.scriptId)))).GetAwaiter();
									if (!((ETTask<bool>)(eTTask4)).IsCompleted)
									{
										num2 = 4;
										continue;
									}
									goto IL_085f;
								case 14:
									eTTask2 = (ETTask<EProtocolDuplicateChoice>)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_08a7;
								case 22:
									num = (<>1__state = 2);
									<>u__1 = eTTask2;
									((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
									return;
								case 4:
									num = (<>1__state = 4);
									<>u__1 = eTTask4;
									((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask4, ref this);
									return;
								case 1:
									num = (<>1__state = 0);
									<>u__1 = eTTask3;
									((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask3, ref this);
									return;
								case 0:
									flag = DungeonPrepFlow.IsGrandSlamScript((<>8__1.scriptId));
									if (flag)
									{
										num2 = 9;
										continue;
									}
									goto IL_065d;
								case 24:
									eTTask4 = (ETTask<bool>)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_085f;
								case 11:
									flag = (((ETTask<bool>)(eTTask4)).GetResult() ? 1 : 0) == 0;
									goto IL_065d;
								case 13:
									num2 = ((eProtocolDuplicateChoice != (EProtocolDuplicateChoice)(1)) ? 0 : 2);
									continue;
								case 15:
									((ETTask)(eTTask)).GetResult();
									goto end_IL_0587;
								case 12:
									num = (<>1__state = 1);
									<>u__1 = eTTask;
									((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
									return;
								case 20:
									memoryCardBriefInfoResult = ((ETTask<MemoryCardBriefInfoResult>)(eTTask3)).GetResult();
									if (memoryCardBriefInfoResult != null)
									{
										num2 = 21;
										continue;
									}
									goto IL_095d;
								case 5:
									eTTask = (ETTask)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_08f9;
								default:
									eTTask3 = ((ETTask<MemoryCardBriefInfoResult>)(((MemoryCardComponent)(((Entity)(YIUIComponent.ClientScene)).MemoryCardComp())).RequestMemoryCardList((<>8__1.scriptId), (ZoneMemoryCardSortType)(1), (-1)))).GetAwaiter();
									if (!((ETTask<MemoryCardBriefInfoResult>)(eTTask3)).IsCompleted)
									{
										num2 = 1;
										continue;
									}
									goto IL_0877;
								case 3:
									eTTask = ((ETTask)(DungeonPrepFlow.OpenPrep((DungeonFlowContext)(<>8__1.context), (Item_PrgTabBase.ETabSeq)(4), (DungeonPrepNavMode)(ExprUtility.Xor((-2097817526), (-2097817525)))))).GetAwaiter();
									if (!((ETTask)(eTTask)).IsCompleted)
									{
										num2 = 23;
										continue;
									}
									goto IL_078e;
								case 26:
								{
									string text = Lang.GetText((((cfg.Cultivation.CCultivationScript)(((cfg.Cultivation.TbCultivationScript)(((Tables)(CfgManager.tables)).TbCultivationScript)).Get((<>8__1.scriptId)))).Name), (((byte)(0))) != 0);
									eTTask = ((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<PopupPanel, PopupData>((PopupData)(new PopupData
									{
										PopupState = (CommonPopupState)(1),
										Title = "提示",
										Style = (MessageBoxStyle)3,
										ContentText = ZString.Format((string)(Lang.GetText((ExprUtility.Multiply((1617310583), (-1034687220))), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0)), (string)(text)),
										CancelLabel = "取消",
										OkLabel = "前往参赛记录",
										Callback = [AsyncStateMachine(typeof(<>c__DisplayClass23_0.<<DepartAsync>b__1>d))] (MessageBoxStyle style, Func<ETTask> close) =>
										{
											<>c__DisplayClass23_0.<<DepartAsync>b__1>d obj7 = default;
											obj7.<>t__builder = ETAsyncTaskMethodBuilder.Create();
											obj7.<>4__this = <>8__1;
											obj7.style = style;
											obj7.close = close;
											obj7.<>1__state = -1;
											((ETAsyncTaskMethodBuilder*)((nint)(&obj7.<>t__builder)))->Start(ref obj7);
											return ((ETAsyncTaskMethodBuilder*)((nint)(&obj7.<>t__builder)))->Task;
										}
									}), (EWindowOpenOption)(ExprUtility.Multiply((-1691519837), (0)))))).GetAwaiter();
									if (!((ETTask)(eTTask)).IsCompleted)
									{
										num2 = 12;
										continue;
									}
									goto IL_08f9;
								}
								case 18:
									obj3 = obj4;
									obj5 = null;
									break;
								case 7:
									eProtocolDuplicateChoice = ((ETTask<EProtocolDuplicateChoice>)(eTTask2)).GetResult();
									if (eProtocolDuplicateChoice == (EProtocolDuplicateChoice)2)
									{
										goto end_IL_0587;
									}
									num2 = 13;
									continue;
								case 8:
									obj2.recordIndex = (List<MemoryCardBriefData>)recordIndex;
									eTTask2 = ((ETTask<EProtocolDuplicateChoice>)(DungeonDepartProtocolDuplicateConfirm.ConfirmIfNeededAsync((<>8__1.scriptId)))).GetAwaiter();
									if (!((ETTask<EProtocolDuplicateChoice>)(eTTask2)).IsCompleted)
									{
										num2 = 22;
										continue;
									}
									goto IL_08a7;
								case 10:
									{
										eTTask = (ETTask)<>u__1;
										<>u__1 = null;
										num = (<>1__state = -1);
										goto IL_078e;
									}
									IL_085f:
									num2 = 11;
									continue;
									IL_078e:
									num2 = 15;
									continue;
									IL_08f9:
									num2 = 25;
									continue;
									IL_0877:
									num2 = 20;
									continue;
									IL_095d:
									num2 = 16;
									continue;
									IL_065d:
									if (flag)
									{
										goto end_IL_0587;
									}
									goto IL_0dbf;
									IL_08a7:
									num2 = 7;
									continue;
								}
								recordIndex = obj5;
								obj2 = obj3;
								num2 = 8;
								continue;
								end_IL_0587:
								break;
							}
						}
						finally
						{
							num2 = 1;
							while (true)
							{
								switch (num2)
								{
								case 0:
									<>8__1.context.IsDeparting = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
									break;
								default:
									if (num < ExprUtility.Multiply((-1691519837), (0)))
									{
										num2 = 0;
										continue;
									}
									break;
								}
								break;
							}
						}
						break;
						IL_0dbf:
						num2 = 3;
						while (true)
						{
							int num13;
							int? num14;
							switch (num2)
							{
							case 1:
								num13 = ExprUtility.Xor((-2097817526), (-2097817525));
								goto IL_0e6d;
							case 6:
								num14 = null;
								goto IL_0e5f;
							case 0:
							{
								CultivationStartupData startupData2 = scenarioComponent3.StartupData;
								if (startupData2 == null)
								{
									cultivationStartupData2 = startupData2;
									num2 = 6;
								}
								else
								{
									cultivationStartupData2 = startupData2;
									num2 = 7;
								}
								continue;
							}
							case 7:
								num14 = ((CultivationStartupData)(cultivationStartupData2)).ScriptID;
								goto IL_0e5f;
							case 5:
							{
								int? num16 = num15;
								int num17 = <>8__1.scriptId;
								num13 = ((ExprUtility.And(((num16.GetValueOrDefault() == num17) ? 1 : 0), (num16.HasValue ? 1 : 0)) == 0) ? 1 : 0);
								goto IL_0e6d;
							}
							case 2:
								if (num12 == 0)
								{
									num2 = 4;
									continue;
								}
								break;
							default:
							{
								ScenarioComponent scenarioComponent2 = ((Entity)(YIUIComponent.ClientScene)).ScenarioComp();
								if (scenarioComponent2 == null)
								{
									scenarioComponent3 = scenarioComponent2;
									num2 = 1;
								}
								else
								{
									scenarioComponent3 = scenarioComponent2;
									num2 = 0;
								}
								continue;
							}
							case 4:
								{
									CultivationViewUtil.HandleCultivationScriptCost((<>8__1.scriptId), (Action<bool>)((Action<bool>)((bool skipConsumePhysical) =>
									{
										int num18 = 0;
										while (true)
										{
											switch (num18)
											{
											default:
												if (<>8__1.context.DepartureVersion != <>8__1.version)
												{
													return;
												}
												break;
											case 1:
											{
												DungeonFlowContext dungeonFlowContext2 = <>8__1.context;
												dungeonFlowContext2.DepartureVersion = ExprUtility.Add((dungeonFlowContext2.DepartureVersion), (1));
												((ETTask)(DungeonPrepFlow.ContinueDepartAsync((DungeonFlowContext)(<>8__1.context), (<>8__1.scriptId), ((skipConsumePhysical ? ((byte)1) : ((byte)0))) != 0, (List<MemoryCardBriefData>)(<>8__1.recordIndex)))).Coroutine();
												return;
											}
											}
											num18 = 1;
										}
									})), (string)("当前电量不足\n完成比赛时<color=#E5409B>无法获取结算奖励</color>\n\n仍可体验剧情、探索分支、完成部分成就"), (string)(null), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
									break;
								}
								IL_0e6d:
								num12 = num13;
								num2 = 2;
								continue;
								IL_0e5f:
								num15 = num14;
								num2 = 5;
								continue;
							}
							break;
						}
						break;
						continue;
						end_IL_002b:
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
					<>8__1 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<>8__1 = null;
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
		private struct <Enter>d__0 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public int scriptID;

			public bool isMatchCommission;

			public CommissionAgainLineup againLineup;

			public bool returnToLobbyOnBack;

			public DungeonGuideFlow guideFlow;

			private ScenarioComponent <scenario>5__2;

			private bool <filledFromCommission>5__3;

			private bool <isStory>5__4;

			private bool <hasCache>5__5;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = num switch
					{
						4 => 26, 
						5 => 17, 
						0 => 5, 
						1 => 35, 
						3 => 33, 
						2 => 11, 
						_ => 20, 
					};
					ETTask eTTask = default;
					ETTask<bool> eTTask2 = default;
					CultivationStoryScriptDetailData cultivationStoryScriptDetailData = default;
					ETTask<List<ReflectionBagData>> eTTask3 = default;
					DungeonFlowContext dungeonFlowContext = default;
					Item_PrgTabBase.ETabSeq? eTabSeq = default;
					ref <Enter>d__0 reference2 = default;
					cfg.Cultivation.CCultivationScript cCultivationScript = default;
					ref <Enter>d__0 reference3 = default;
					int num4 = default;
					List<IPCharacterData> list = default;
					while (true)
					{
						ref <Enter>d__0 reference;
						int num3;
						bool flag;
						switch (num2)
						{
						case 33:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01f3;
						case 19:
							((ETTask)(eTTask)).GetResult();
							break;
						default:
							<scenario>5__2 = ((Entity)(YIUIComponent.ClientScene)).ScenarioComp();
							eTTask2 = ((ETTask<bool>)(((ScenarioComponent)(<scenario>5__2)).ApplyEnterStartup((scriptID), ((isMatchCommission ? ((byte)1) : ((byte)0))) != 0, (CommissionAgainLineup)(againLineup)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask2)).IsCompleted)
							{
								num2 = 31;
								continue;
							}
							goto IL_047c;
						case 24:
							if (((CultivationStoryScriptDetailData)(cultivationStoryScriptDetailData)).InitAssistCards != null)
							{
								num2 = 15;
								continue;
							}
							goto IL_0949;
						case 3:
							num = (<>1__state = 1);
							<>u__1 = eTTask3;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask3, ref this);
							return;
						case 13:
							((ETTask)(eTTask)).GetResult();
							break;
						case 18:
							guideFlow = new FirstEnterGuideFlow();
							goto IL_00ed;
						case 40:
							num2 = ((!<isStory>5__4) ? 6 : 7);
							continue;
						case 1:
							((DungeonGuideFlow)(guideFlow)).OnEnter(((<hasCache>5__5 ? ((byte)1) : ((byte)0))) != 0);
							dungeonFlowContext.GuideFlow = guideFlow;
							eTabSeq = ((DungeonGuideFlow)(guideFlow)).GetOpenTab();
							if (eTabSeq.HasValue)
							{
								num2 = 38;
								continue;
							}
							goto IL_0488;
						case 22:
							if (DungeonNewbieGuide.IsFirstEnterRunning)
							{
								num2 = 18;
								continue;
							}
							goto IL_00ed;
						case 10:
							reference = ref reference2;
							num3 = ((((cfg.Cultivation.CCultivationScript)(cCultivationScript)).Type == (cfg.Cultivation.EScriptType)(1)) ? 1 : 0);
							goto IL_0997;
						case 28:
							reference3.<isStory>5__4 = (byte)num4 != 0;
							if (<isStory>5__4)
							{
								num2 = 30;
								continue;
							}
							goto IL_0949;
						case 36:
							num = (<>1__state = 5);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 15:
							((ScenarioComponent)(<scenario>5__2)).SetStartupAssistCards((List<Item_AssistCardData>)(((CultivationStoryScriptDetailData)(cultivationStoryScriptDetailData)).InitAssistCards));
							goto IL_0949;
						case 35:
							eTTask3 = (ETTask<List<ReflectionBagData>>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0605;
						case 14:
							reference = ref reference2;
							num3 = 0;
							goto IL_0997;
						case 11:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00e1;
						case 9:
						{
							bool flag2 = ((ETTask<bool>)(eTTask2)).GetResult();
							<filledFromCommission>5__3 = flag2;
							((ScenarioComponent)(<scenario>5__2)).SetMatchCommission(((isMatchCommission ? ((byte)1) : ((byte)0))) != 0);
							if (isMatchCommission)
							{
								num2 = 29;
								continue;
							}
							goto IL_01ff;
						}
						case 34:
							((ETTask)(eTTask)).GetResult();
							break;
						case 17:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_093d;
						case 6:
							eTTask = ((ETTask)(DungeonPrepFlow.OpenIntro((DungeonFlowContext)(dungeonFlowContext)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 36;
								continue;
							}
							goto IL_093d;
						case 29:
							list = ((ScenarioComponent)(<scenario>5__2)).GetStartupIPCharacters();
							if (list != null)
							{
								num2 = 12;
								continue;
							}
							goto IL_01ff;
						case 12:
							if (list.Count > TeamEntity.MaxMemberCnt)
							{
								num2 = 25;
								continue;
							}
							goto IL_01ff;
						case 27:
							eTTask = ((ETTask)(DungeonPrepFlow.OpenSummary((DungeonFlowContext)(dungeonFlowContext)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 37;
								continue;
							}
							goto IL_01f3;
						case 41:
							num = (<>1__state = 2);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 26:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_072e;
						case 39:
							if (guideFlow != null)
							{
								num2 = 0;
								continue;
							}
							goto IL_0488;
						case 23:
							cCultivationScript = ((cfg.Cultivation.TbCultivationScript)(((Tables)(CfgManager.tables)).TbCultivationScript)).GetOrDefault((scriptID));
							if (cCultivationScript == null)
							{
								reference2 = ref this;
								num2 = 14;
							}
							else
							{
								reference2 = ref this;
								num2 = 10;
							}
							continue;
						case 2:
							num = (<>1__state = 4);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 32:
						{
							List<ReflectionBagData> list2 = ((ETTask<List<ReflectionBagData>>)(eTTask3)).GetResult();
							dungeonFlowContext = new DungeonFlowContext
							{
								ScriptID = scriptID,
								IsMatchCommission = isMatchCommission,
								ReturnToLobbyOnBack = returnToLobbyOnBack,
								BagList = list2,
								Data = DungeonPrepFlow.BuildDungeonPrepData((ScenarioComponent)(<scenario>5__2), (List<ReflectionBagData>)(list2))
							};
							if (guideFlow == null)
							{
								num2 = 22;
								continue;
							}
							goto IL_00ed;
						}
						case 38:
							eTTask = ((ETTask)(DungeonPrepFlow.OpenPrep((DungeonFlowContext)(dungeonFlowContext), (Item_PrgTabBase.ETabSeq)((int)eTabSeq.Value), (DungeonPrepNavMode)(ExprUtility.Multiply((-1691519837), (0)))))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 41;
								continue;
							}
							goto IL_00e1;
						case 25:
							((ScenarioComponent)(<scenario>5__2)).SetStartupIPCharacters((List<IPCharacterData>)(list.GetRange(0, TeamEntity.MaxMemberCnt)));
							goto IL_01ff;
						case 8:
							<hasCache>5__5 = ((ScenarioComponent)(<scenario>5__2)).HasStartupCache((scriptID));
							eTTask3 = ((ETTask<List<ReflectionBagData>>)(DungeonPrepFlow.RequestChessBagListAsync())).GetAwaiter();
							if (!((ETTask<List<ReflectionBagData>>)(eTTask3)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_0605;
						case 7:
							eTTask = ((ETTask)(DungeonPrepFlow.OpenPrep((DungeonFlowContext)(dungeonFlowContext), (Item_PrgTabBase.ETabSeq)(0), (DungeonPrepNavMode)(ExprUtility.Multiply((-1691519837), (0)))))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_072e;
						case 16:
							flag = <filledFromCommission>5__3;
							if (ExprUtility.And((((isMatchCommission ? 1 : 0) == 0) ? 1 : 0), (<hasCache>5__5 ? 1 : 0)) != 0)
							{
								num2 = 4;
								continue;
							}
							goto IL_0321;
						case 4:
							flag = (byte)(1) != 0;
							goto IL_0321;
						case 31:
							num = (<>1__state = 0);
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
							return;
						case 0:
							if (((DungeonGuideFlow)(guideFlow)).IsApplicable(((<isStory>5__4 ? ((byte)1) : ((byte)0))) != 0, ((isMatchCommission ? ((byte)1) : ((byte)0))) != 0))
							{
								num2 = 1;
								continue;
							}
							goto IL_0488;
						case 37:
							num = (<>1__state = 3);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 30:
							((ScenarioComponent)(<scenario>5__2)).CleanStoryStartupData();
							cultivationStoryScriptDetailData = ((ScenarioComponent)(<scenario>5__2)).GetStoryScript((scriptID));
							if (cultivationStoryScriptDetailData != null)
							{
								num2 = 24;
								continue;
							}
							goto IL_0949;
						case 5:
							eTTask2 = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_047c;
						case 21:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0949:
							num2 = 8;
							continue;
							IL_0997:
							num4 = num3;
							reference3 = ref reference;
							num2 = 28;
							continue;
							IL_0321:
							num2 = ((!flag) ? 40 : 27);
							continue;
							IL_01f3:
							num2 = 34;
							continue;
							IL_0488:
							num2 = 16;
							continue;
							IL_047c:
							num2 = 9;
							continue;
							IL_072e:
							num2 = 13;
							continue;
							IL_00ed:
							num2 = 39;
							continue;
							IL_093d:
							num2 = 21;
							continue;
							IL_01ff:
							num2 = 23;
							continue;
							IL_00e1:
							num2 = 19;
							continue;
							IL_0605:
							num2 = 32;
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
					<scenario>5__2 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				<scenario>5__2 = null;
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
		private struct <FillMemoryCardMembers>d__43 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public List<MemoryCardBriefData> memoryCards;

			private MemoryCardComponent <memoryCardComp>5__2;

			private Dictionary<int, List<int>>.Enumerator <>7__wrap2;

			private KeyValuePair<int, List<int>> <kv>5__4;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					if (num == 0)
					{
						goto IL_029c;
					}
					int num2 = 2;
					List<int> list = default;
					MemoryCardBriefData current = default;
					List<int> value = default;
					while (true)
					{
						switch (num2)
						{
						default:
							if (memoryCards != null)
							{
								num2 = 1;
								continue;
							}
							goto end_IL_002d;
						case 1:
							if (memoryCards.Count == 0)
							{
								goto end_IL_002d;
							}
							num2 = 0;
							continue;
						case 0:
							{
								Dictionary<int, List<int>> dictionary = new Dictionary<int, List<int>>();
								List<MemoryCardBriefData>.Enumerator enumerator = memoryCards.GetEnumerator();
								try
								{
									while (true)
									{
										IL_017f:
										num2 = 4;
										while (true)
										{
											switch (num2)
											{
											case 3:
												if (list.Count > 0)
												{
													break;
												}
												goto IL_0148;
											case 5:
												list = ((MemoryCardBriefData)(current)).IpIdList;
												if (list != null)
												{
													num2 = 3;
													continue;
												}
												goto IL_0148;
											default:
												current = enumerator.Current;
												if (current != null)
												{
													num2 = 1;
													continue;
												}
												break;
											case 1:
												if (((MemoryCardBriefData)(current)).CardID > 0)
												{
													num2 = 5;
													continue;
												}
												break;
											case 4:
												if (!enumerator.MoveNext())
												{
													goto end_IL_009e;
												}
												num2 = 7;
												continue;
											case 0:
												if (!dictionary.TryGetValue(((MemoryCardBriefData)(current)).ScriptID, out value))
												{
													num2 = 6;
													continue;
												}
												goto IL_01a7;
											case 2:
												value.Add(((MemoryCardBriefData)(current)).CardID);
												break;
											case 6:
												{
													value = new List<int>();
													dictionary[((MemoryCardBriefData)(current)).ScriptID] = value;
													goto IL_01a7;
												}
												IL_01a7:
												num2 = 2;
												continue;
												IL_0148:
												num2 = 0;
												continue;
											}
											goto IL_017f;
											continue;
											end_IL_009e:
											break;
										}
										break;
									}
								}
								finally
								{
									num2 = 1;
									while (true)
									{
										switch (num2)
										{
										case 0:
											((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
											break;
										default:
											if (num < ExprUtility.Multiply((-1691519837), (0)))
											{
												num2 = 0;
												continue;
											}
											break;
										}
										break;
									}
								}
								num2 = 2;
								while (true)
								{
									switch (num2)
									{
									case 1:
										<memoryCardComp>5__2 = ((Entity)(YIUIComponent.ClientScene)).MemoryCardComp();
										if (<memoryCardComp>5__2 == null)
										{
											goto end_IL_022a;
										}
										num2 = 0;
										continue;
									default:
										if (dictionary.Count != 0)
										{
											num2 = 1;
											continue;
										}
										goto end_IL_022a;
									case 0:
										<>7__wrap2 = dictionary.GetEnumerator();
										break;
									}
									goto end_IL_002f;
									continue;
									end_IL_022a:
									break;
								}
								goto end_IL_002d;
							}
							end_IL_002f:
							break;
						}
						goto IL_029c;
						continue;
						end_IL_002d:
						break;
					}
					goto end_IL_0024;
					IL_029c:
					try
					{
						if (num != 0)
						{
							goto IL_0608;
						}
						num2 = 4;
						goto IL_02a8;
						IL_02a8:
						ETTask<List<MemoryCardBriefData>> eTTask = default;
						List<MemoryCardBriefData> list2 = default;
						while (true)
						{
							switch (num2)
							{
							case 4:
								eTTask = (ETTask<List<MemoryCardBriefData>>)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0349;
							default:
								<kv>5__4 = <>7__wrap2.Current;
								eTTask = ((ETTask<List<MemoryCardBriefData>>)(((MemoryCardComponent)(<memoryCardComp>5__2)).RequestMemoryCardDetails((<kv>5__4.Key), (IEnumerable<int>)(<kv>5__4.Value)))).GetAwaiter();
								if (!((ETTask<List<MemoryCardBriefData>>)(eTTask)).IsCompleted)
								{
									num2 = 2;
									continue;
								}
								goto IL_0349;
							case 3:
								break;
							case 2:
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 1:
								goto end_IL_02a8;
								IL_0349:
								num2 = 3;
								continue;
							}
							list2 = ((ETTask<List<MemoryCardBriefData>>)(eTTask)).GetResult();
							if (list2 != null)
							{
								num2 = 1;
								continue;
							}
							goto IL_0608;
							continue;
							end_IL_02a8:
							break;
						}
						List<MemoryCardBriefData>.Enumerator enumerator = list2.GetEnumerator();
						try
						{
							MemoryCardBriefData current3 = default;
							MemoryCardBriefData current2 = default;
							while (true)
							{
								switch (0)
								{
								default:
									if (!enumerator.MoveNext())
									{
										break;
									}
									num2 = 1;
									while (true)
									{
										switch (num2)
										{
										default:
											current3 = enumerator.Current;
											if (current3 != null)
											{
												goto IL_03ed;
											}
											break;
										case 0:
										{
											List<MemoryCardBriefData>.Enumerator enumerator2 = memoryCards.GetEnumerator();
											try
											{
												while (true)
												{
													IL_0452:
													num2 = 2;
													while (true)
													{
														switch (num2)
														{
														default:
															current2 = enumerator2.Current;
															if (current2 != null)
															{
																num2 = 3;
																continue;
															}
															break;
														case 3:
															if (((MemoryCardBriefData)(current2)).ScriptID == <kv>5__4.Key)
															{
																num2 = 0;
																continue;
															}
															break;
														case 2:
															if (enumerator2.MoveNext())
															{
																num2 = 1;
																continue;
															}
															goto end_IL_042c;
														case 4:
															((MemoryCardBriefData)(current2)).IpIdList = (List<int>)(((MemoryCardBriefData)(current3)).IpIdList);
															((MemoryCardBriefData)(current2)).FinalSuccess = ((((MemoryCardBriefData)(current3)).FinalSuccess ? ((byte)1) : ((byte)0))) != 0;
															break;
														case 0:
															if (((MemoryCardBriefData)(current2)).CardID == ((MemoryCardBriefData)(current3)).CardID)
															{
																num2 = 4;
																continue;
															}
															break;
														}
														goto IL_0452;
														continue;
														end_IL_042c:
														break;
													}
													break;
												}
											}
											finally
											{
												num2 = 1;
												while (true)
												{
													switch (num2)
													{
													case 0:
														((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
														break;
													default:
														if (num < 0)
														{
															num2 = 0;
															continue;
														}
														break;
													}
													break;
												}
											}
											break;
										}
										}
										break;
										IL_03ed:
										num2 = 0;
									}
									continue;
								}
								break;
							}
						}
						finally
						{
							num2 = 0;
							while (true)
							{
								switch (num2)
								{
								case 1:
									((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
									break;
								default:
									if (num < 0)
									{
										num2 = 1;
										continue;
									}
									break;
								}
								break;
							}
						}
						num2 = 1;
						goto IL_05d7;
						IL_0608:
						num2 = 0;
						goto IL_05d7;
						IL_05d7:
						switch (num2)
						{
						case 0:
							goto IL_05f6;
						}
						<kv>5__4 = default;
						goto IL_0608;
						IL_05f6:
						if (<>7__wrap2.MoveNext())
						{
							num2 = 0;
							goto IL_02a8;
						}
					}
					finally
					{
						num2 = 1;
						while (true)
						{
							switch (num2)
							{
							default:
								if (num < 0)
								{
									goto IL_063d;
								}
								break;
							case 0:
								((IDisposable)<>7__wrap2/*cast due to constrained. prefix*/).Dispose();
								break;
							}
							break;
							IL_063d:
							num2 = 0;
						}
					}
					switch (0)
					{
					default:
						<>7__wrap2 = default;
						break;
					}
					end_IL_0024:;
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception ex2 = ex;
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
					<memoryCardComp>5__2 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<memoryCardComp>5__2 = null;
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
		private struct <OpenIntro>d__1 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public DungeonFlowContext context;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num == 0) ? 2 : 3);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							eTTask = ((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<DungeonIntroPanel, DungeonIntroOpenParam>((DungeonIntroOpenParam)(new DungeonIntroOpenParam
							{
								Context = context
							}), (EWindowOpenOption)(ExprUtility.Multiply((-1691519837), (0)))))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_0049;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0049;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0049:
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
		private struct <OpenPrep>d__2 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Item_PrgTabBase.ETabSeq tab;

			public DungeonFlowContext context;

			public DungeonPrepNavMode navMode;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num != 0) ? 1 : 3);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0130;
						default:
							eTTask = ((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<DungeonPrepPanel, DungeonPrepOpenParam>((DungeonPrepOpenParam)(new DungeonPrepOpenParam
							{
								Mode = (DungeonPrepPanelMode)(0),
								Tab = tab,
								Context = context,
								NavMode = navMode
							}), (EWindowOpenOption)(ExprUtility.Multiply((-1691519837), (0)))))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_0130;
						case 0:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0130:
							num2 = 2;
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
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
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
		private struct <OpenSummary>d__3 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public DungeonFlowContext context;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num == 0) ? 0 : 3);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							eTTask = ((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<DungeonSummaryPanel, DungeonSummaryOpenParam>((DungeonSummaryOpenParam)(new DungeonSummaryOpenParam
							{
								Context = context
							}), (EWindowOpenOption)(0)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_00f2;
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00f2;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_00f2:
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
		private struct <RequestChessBagListAsync>d__6 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<List<ReflectionBagData>> <>t__builder;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				List<ReflectionBagData> list3;
				try
				{
					int num2 = ((num != 0) ? 14 : 3);
					ETTask<NetworkResult<ZoneChessBagInfoResp>> eTTask = default;
					ZoneChessBagInfoResp zoneChessBagInfoResp2 = default;
					ZoneChessBagInfo zoneChessBagInfo = default;
					List<ReflectionBagData> list = default;
					NetworkResult<ZoneChessBagInfoResp> networkResult = default;
					object obj2 = default;
					List<ReflectionBagData> list2 = default;
					ReflectionBagData current = default;
					ReflectionBagCardData current2 = default;
					cfg.Board.CChess cChess = default;
					while (true)
					{
						object obj;
						switch (num2)
						{
						case 6:
							obj = null;
							goto IL_02e9;
						case 3:
							eTTask = (ETTask<NetworkResult<ZoneChessBagInfoResp>>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_016b;
						case 11:
							obj = null;
							goto IL_02e9;
						case 8:
						{
							ZoneChessBagInfo zoneChessBagInfo2 = ((ZoneChessBagInfoResp)(zoneChessBagInfoResp2)).Info;
							if (zoneChessBagInfo2 == null)
							{
								zoneChessBagInfo = zoneChessBagInfo2;
								num2 = 11;
							}
							else
							{
								zoneChessBagInfo = zoneChessBagInfo2;
								num2 = 13;
							}
							continue;
						}
						case 5:
							list = ServerDataConverter.GetReflectionBagDataList((RepeatedField<ZoneChessBagBagInfo>)(((ZoneChessBagInfo)(((ZoneChessBagInfoResp)(((NetworkResult<ZoneChessBagInfoResp>*)((nint)(&networkResult)))->Data)).Info)).BagList), (5));
							num2 = ((list == null) ? 12 : 0);
							continue;
						case 4:
							networkResult = ((ETTask<NetworkResult<ZoneChessBagInfoResp>>)(eTTask)).GetResult();
							num2 = (((NetworkResult<ZoneChessBagInfoResp>*)((nint)(&networkResult)))->IsCompleteSuccess ? 10 : 9);
							continue;
						case 1:
							num2 = ((obj2 != null) ? 5 : 7);
							continue;
						case 12:
							list3 = list2;
							break;
						case 2:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<List<ReflectionBagData>>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 10:
						{
							list2 = new List<ReflectionBagData>();
							ZoneChessBagInfoResp zoneChessBagInfoResp = ((NetworkResult<ZoneChessBagInfoResp>*)((nint)(&networkResult)))->Data;
							if (zoneChessBagInfoResp == null)
							{
								zoneChessBagInfoResp2 = zoneChessBagInfoResp;
								num2 = 6;
							}
							else
							{
								zoneChessBagInfoResp2 = zoneChessBagInfoResp;
								num2 = 8;
							}
							continue;
						}
						case 7:
							Log.Error((string)("[DungeonPrepFlow] 心得卡背包回包数据为空"));
							list3 = list2;
							break;
						case 13:
							obj = ((ZoneChessBagInfo)(zoneChessBagInfo)).BagList;
							goto IL_02e9;
						default:
						{
							ZoneChessBagInfoReq zoneChessBagInfoReq = new ZoneChessBagInfoReq();
							eTTask = ((ETTask<NetworkResult<ZoneChessBagInfoResp>>)(((NetworkComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<NetworkComponent>())).SendAsync<ZoneChessBagInfoResp>(((uint)(51425281)), (IMsg)(zoneChessBagInfoReq), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (-652000555), (-1), (NetworkErrorHandle)(null), (NetworkReceiveErrorHandle)(null)))).GetAwaiter();
							if (!((ETTask<NetworkResult<ZoneChessBagInfoResp>>)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_016b;
						}
						case 9:
							Log.Error((string)("[DungeonPrepFlow] 请求心得卡背包数据失败"));
							list3 = null;
							break;
						case 0:
							{
								List<ReflectionBagData>.Enumerator enumerator = list.GetEnumerator();
								try
								{
									while (true)
									{
										IL_04f7:
										num2 = 0;
										while (true)
										{
											switch (num2)
											{
											case 0:
												if (!enumerator.MoveNext())
												{
													goto end_IL_04d8;
												}
												num2 = 1;
												while (true)
												{
													switch (num2)
													{
													default:
														current = enumerator.Current;
														if (current != null)
														{
															num2 = 0;
															continue;
														}
														break;
													case 0:
														if (current.State == 0)
														{
															num2 = 2;
															continue;
														}
														break;
													case 2:
														if (current.ChessInfoList != null)
														{
															num2 = 3;
															continue;
														}
														goto end_IL_0309;
													case 3:
													{
														List<ReflectionBagCardData>.Enumerator enumerator2 = current.ChessInfoList.GetEnumerator();
														try
														{
															while (true)
															{
																IL_0431:
																num2 = 1;
																while (true)
																{
																	switch (num2)
																	{
																	default:
																		current2 = enumerator2.Current;
																		if (current2 != null)
																		{
																			num2 = 5;
																			continue;
																		}
																		break;
																	case 0:
																		((ReflectionBagCardData)(current2)).SetData((cfg.Board.CChess)(cChess));
																		break;
																	case 3:
																		Log.Error((string)($"[DungeonPrepFlow] 找不到心得卡配置 ChessID:{current2.ChessID}"));
																		break;
																	case 4:
																		cChess = ItemHelper.GetChessCfgByItemID((current2.ChessID));
																		num2 = ((cChess != null) ? 0 : 3);
																		continue;
																	case 1:
																		if (!enumerator2.MoveNext())
																		{
																			goto end_IL_0393;
																		}
																		num2 = 2;
																		continue;
																	case 5:
																		if (current2.ChessID > 0)
																		{
																			num2 = 4;
																			continue;
																		}
																		break;
																	}
																	goto IL_0431;
																	continue;
																	end_IL_0393:
																	break;
																}
																break;
															}
														}
														finally
														{
															num2 = 1;
															while (true)
															{
																switch (num2)
																{
																default:
																	if (num < ExprUtility.Multiply((-1691519837), (0)))
																	{
																		goto IL_04af;
																	}
																	break;
																case 0:
																	((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
																	break;
																}
																break;
																IL_04af:
																num2 = 0;
															}
														}
														goto end_IL_0309;
													}
													}
													goto end_IL_04da;
													continue;
													end_IL_0309:
													break;
												}
												goto IL_0500;
											default:
												{
													list2.Add(current);
													break;
												}
												end_IL_04da:
												break;
											}
											goto IL_04f7;
											IL_0500:
											num2 = 1;
											continue;
											end_IL_04d8:
											break;
										}
										break;
									}
								}
								finally
								{
									num2 = 1;
									while (true)
									{
										switch (num2)
										{
										case 0:
											((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
											break;
										default:
											if (num < 0)
											{
												num2 = 0;
												continue;
											}
											break;
										}
										break;
									}
								}
								list3 = 0 switch
								{
									_ => list2, 
								};
								break;
							}
							IL_016b:
							num2 = 4;
							continue;
							IL_02e9:
							obj2 = obj;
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
					((ETAsyncTaskMethodBuilder<List<ReflectionBagData>>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				((ETAsyncTaskMethodBuilder<List<ReflectionBagData>>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult((List<ReflectionBagData>)(list3));
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<List<ReflectionBagData>>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <ReturnToSelectInstance>d__5 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num == 0) ? 0 : 3);
					ETTask eTTask = default;
					ScenarioComponent scenarioComponent = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							eTTask = ((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).HomePanel<SelectInstancePanel>((((byte)(1))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_0051;
						default:
							scenarioComponent = ((Entity)(YIUIComponent.ClientScene)).ScenarioComp();
							if (scenarioComponent != null)
							{
								num2 = 4;
								continue;
							}
							goto IL_0158;
						case 4:
							((ScenarioComponent)(scenarioComponent)).SetMatchCommission((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
							goto IL_0158;
						case 1:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0051;
						case 5:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0051:
							num2 = 5;
							continue;
							IL_0158:
							num2 = 2;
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
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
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
		private struct <StartCultivationScript>d__25 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num == 0) ? 6 : 4);
					ETTask<bool> eTTask3 = default;
					ScenarioComponent scenarioComponent = default;
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 8:
							eTTask3 = ((ETTask<bool>)(((ScenarioComponent)(scenarioComponent)).RequestCultivateScriptSelect())).GetAwaiter();
							if (!((ETTask<bool>)(eTTask3)).IsCompleted)
							{
								num2 = 9;
								continue;
							}
							goto IL_01bc;
						default:
							num2 = ((num == (1)) ? 1 : 10);
							continue;
						case 2:
							Log.Warning((string)("[DungeonPrepFlow] 开本取消：Scenario 组件不存在"));
							break;
						case 6:
							eTTask3 = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01bc;
						case 3:
							num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 9:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask3;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask3, ref this);
							return;
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0147;
						case 7:
							if (((ETTask<bool>)(eTTask3)).GetResult())
							{
								num2 = 0;
								continue;
							}
							break;
						case 0:
						{
							Scene clientScene = YIUIComponent.ClientScene;
							int num3 = 2;
							TraceRt.ViewEnter((ExprUtility.Multiply((1273171891), (-2088163245))));
							ETTask eTTask2 = SystemDomainChangeHelper.GotoDomainAsync((Scene)(clientScene), (ESystemDomainType)(num3), (string)(""), (default));
							TraceRt.ViewExit();
							eTTask = ((ETTask)(eTTask2)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_0147;
						}
						case 10:
							scenarioComponent = ((Entity)(YIUIComponent.ClientScene)).ScenarioComp();
							num2 = ((scenarioComponent == null) ? 2 : 8);
							continue;
						case 5:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_01bc:
							num2 = 7;
							continue;
							IL_0147:
							num2 = 5;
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
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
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

		private const int GrandSlamTextTitle = 300814;

		private const int GrandSlamTextConfirm = 300822;

		private const int GrandSlamTextCancel = 300823;

		private const int GrandSlamTextLeaderNoStage = 300826;

		private static readonly GrandSlamStageTexts SoloStageTexts = new GrandSlamStageTexts(ExprUtility.Add((-2003559544), (2003860359)), 300817, 300818, 300816, 300819, ExprUtility.Xor((360597751), (360374243)), 300821);

		private static readonly GrandSlamStageTexts TeamStageTexts = new GrandSlamStageTexts(300815, 0, ExprUtility.Multiply((-1691519837), (0)), ExprUtility.Add((-1336082605), (1336383421)), 0, ExprUtility.Multiply((-1691519837), (0)), 300821);

		[AsyncStateMachine(typeof(<Enter>d__0))]
		public unsafe static ETTask Enter(int scriptID, bool isMatchCommission, bool returnToLobbyOnBack = false, DungeonGuideFlow guideFlow = null, CommissionAgainLineup againLineup = null)
		{
			<Enter>d__0 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.scriptID = scriptID;
			obj.isMatchCommission = isMatchCommission;
			obj.returnToLobbyOnBack = returnToLobbyOnBack;
			obj.guideFlow = guideFlow;
			obj.againLineup = againLineup;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OpenIntro>d__1))]
		public unsafe static ETTask OpenIntro(DungeonFlowContext context)
		{
			<OpenIntro>d__1 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.context = context;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OpenPrep>d__2))]
		public unsafe static ETTask OpenPrep(DungeonFlowContext context, Item_PrgTabBase.ETabSeq tab, DungeonPrepNavMode navMode = DungeonPrepNavMode.Wizard)
		{
			<OpenPrep>d__2 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.context = context;
			obj.tab = tab;
			obj.navMode = navMode;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OpenSummary>d__3))]
		public unsafe static ETTask OpenSummary(DungeonFlowContext context)
		{
			<OpenSummary>d__3 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.context = context;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public static void ReturnToLobby()
		{
			ScenarioComponent scenarioComponent = default;
						goto __obf_state_652_default;
			__obf_state_652_0:
				((ScenarioComponent)(scenarioComponent)).SetMatchCommission((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
				((ScenarioComponent)(scenarioComponent)).SetStartupScript((0));
				goto IL_0022;
			__obf_state_652_default:
				scenarioComponent = ((Entity)(YIUIComponent.ClientScene)).ScenarioComp();
				if (scenarioComponent != null)
				{
					goto __obf_state_652_0;
				}
				goto IL_0022;
			__obf_state_652_2:
				{
					Scene clientScene = YIUIComponent.ClientScene;
					TraceRt.ViewEnter((477401435));
					ETTask eTTask = SystemDomainChangeHelper.GotoLobbyAsync((Scene)(clientScene), (string)(""));
					TraceRt.ViewExit();
					((ETTask)(eTTask)).Coroutine();
					return;
				}
			IL_0022:
				goto __obf_state_652_2;


		}

		[AsyncStateMachine(typeof(<ReturnToSelectInstance>d__5))]
		public unsafe static ETTask ReturnToSelectInstance()
		{
			<ReturnToSelectInstance>d__5 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<RequestChessBagListAsync>d__6))]
		public unsafe static ETTask<List<ReflectionBagData>> RequestChessBagListAsync()
		{
			<RequestChessBagListAsync>d__6 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<List<ReflectionBagData>>.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<List<ReflectionBagData>>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<List<ReflectionBagData>>*)((nint)(&obj.<>t__builder)))->Task;
		}

		public static DungeonPrepData BuildDungeonPrepData(ScenarioComponent scenario, List<ReflectionBagData> bagList)
		{
			int num = 1;
			DungeonPrepData dungeonPrepData3 = default;
			DungeonPrepData dungeonPrepData5 = default;
			List<ReflectionBagCardData> list2 = default;
			<>c__DisplayClass7_0 obj6 = default;
			CultivationStartupData cultivationStartupData = default;
			ReflectionBagData reflectionBagData = default;
			object obj4 = default;
			DungeonPrepData dungeonPrepData7 = default;
			DungeonPrepData dungeonPrepData8 = default;
			int difficulty = default;
			DungeonPrepData dungeonPrepData = default;
			ReflectionBagCardData reflectionBagCardData = default;
			List<ReflectionBagCardData> list3 = default;
			<>c__DisplayClass7_1 obj3 = default;
			object obj = default;
			while (true)
			{
				DungeonPrepData dungeonPrepData2;
				DungeonPrepData dungeonPrepData4;
				int num2;
				object obj5;
				switch (num)
				{
				case 3:
					dungeonPrepData2 = dungeonPrepData3;
					dungeonPrepData4 = dungeonPrepData5;
					num2 = 0;
					goto IL_0189;
				case 6:
					if (list2.Count <= ExprUtility.Multiply((-1691519837), (0)))
					{
						break;
					}
					if (bagList == null)
					{
						obj5 = null;
						goto IL_019b;
					}
					num = 7;
					continue;
				default:
				{
					obj6 = new <>c__DisplayClass7_0();
					DungeonPrepData dungeonPrepData9 = new DungeonPrepData
					{
						Characters = ((ScenarioComponent)(scenario)).GetStartupIPCharacters(),
						MemoryCards = ((ScenarioComponent)(scenario)).GetStartupMemoryCards(),
						AssistCards = ((ScenarioComponent)(scenario)).GetStartupAssistCards()
					};
					CultivationStartupData startupData = scenario.StartupData;
					if (startupData == null)
					{
						cultivationStartupData = startupData;
						dungeonPrepData5 = dungeonPrepData9;
						dungeonPrepData3 = dungeonPrepData9;
						num = 3;
					}
					else
					{
						cultivationStartupData = startupData;
						dungeonPrepData5 = dungeonPrepData9;
						dungeonPrepData3 = dungeonPrepData9;
						num = 2;
					}
					continue;
				}
				case 0:
					reflectionBagData = (ReflectionBagData)obj4;
					if (reflectionBagData != null)
					{
						num = 5;
						continue;
					}
					break;
				case 2:
					dungeonPrepData2 = dungeonPrepData3;
					dungeonPrepData4 = dungeonPrepData5;
					num2 = ((CultivationStartupData)(cultivationStartupData)).Difficulty;
					goto IL_0189;
				case 7:
					obj5 = bagList.Find(obj6.<BuildDungeonPrepData>b__0);
					goto IL_019b;
				case 4:
				{
					DungeonPrepData dungeonPrepData6 = dungeonPrepData7;
					dungeonPrepData8.Difficulty = difficulty;
					dungeonPrepData = dungeonPrepData6;
					(obj6.bagID, list2) = ((ScenarioComponent)(scenario)).GetStartupChessBag();
					if (list2 != null)
					{
						num = 6;
						continue;
					}
					break;
				}
				case 5:
					{
						List<ReflectionBagCardData> list = new List<ReflectionBagCardData>();
						List<ReflectionBagCardData>.Enumerator enumerator = list2.GetEnumerator();
						try
						{
							while (true)
							{
								IL_01ef:
								num = 0;
								while (true)
								{
									object obj2;
									switch (num)
									{
									case 4:
										list.Add(reflectionBagCardData);
										break;
									case 1:
										obj2 = list3.Find(obj3.<BuildDungeonPrepData>b__1);
										goto IL_027e;
									case 0:
										if (!enumerator.MoveNext())
										{
											goto end_IL_01c1;
										}
										num = 2;
										continue;
									default:
									{
										obj3 = new <>c__DisplayClass7_1();
										obj3.saved = enumerator.Current;
										List<ReflectionBagCardData> chessInfoList = reflectionBagData.ChessInfoList;
										if (chessInfoList == null)
										{
											list3 = chessInfoList;
											num = 5;
										}
										else
										{
											list3 = chessInfoList;
											num = 1;
										}
										continue;
									}
									case 5:
										obj2 = null;
										goto IL_027e;
									case 3:
										{
											reflectionBagCardData = (ReflectionBagCardData)obj;
											if (reflectionBagCardData != null)
											{
												num = 4;
												continue;
											}
											break;
										}
										IL_027e:
										obj = obj2;
										num = 3;
										continue;
									}
									goto IL_01ef;
									continue;
									end_IL_01c1:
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
						}
						dungeonPrepData.ChessBag = reflectionBagData;
						dungeonPrepData.ChessCards = list;
						break;
					}
					IL_019b:
					obj4 = obj5;
					num = 0;
					continue;
					IL_0189:
					difficulty = num2;
					dungeonPrepData8 = dungeonPrepData4;
					dungeonPrepData7 = dungeonPrepData2;
					num = 4;
					continue;
				}
				break;
			}
			return dungeonPrepData;
		}

		public static EDungeonTabAccess GetTabAccess(DungeonFlowContext context, int scriptID, Item_PrgTabBase.ETabSeq seq)
		{
			object obj = context?.GuideFlow;
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 3:
					if (!DungeonPrepFlow.IsTabModuleUnlocked((Item_PrgTabBase.ETabSeq)((int)seq)))
					{
						return (EDungeonTabAccess)2;
					}
					num = 4;
					break;
				case 5:
					return (EDungeonTabAccess)(1);
				case 6:
					if (((DungeonGuideFlow)(context.GuideFlow)).IsTabHidden((Item_PrgTabBase.ETabSeq)((int)seq)))
					{
						return (EDungeonTabAccess)2;
					}
					goto IL_00ba;
				default:
					if (obj != null)
					{
						num = 6;
						break;
					}
					goto IL_00ba;
				case 4:
					num = (DungeonPrepFlow.IsTabUnsupportedByScript((scriptID), (Item_PrgTabBase.ETabSeq)((int)seq)) ? 0 : 1);
					break;
				case 0:
					if (seq != (Item_PrgTabBase.ETabSeq)3)
					{
						num = 5;
						break;
					}
					return (EDungeonTabAccess)2;
				case 1:
					{
						return (EDungeonTabAccess)(0);
					}
					IL_00ba:
					num = 3;
					break;
				}
			}
		}

		public static bool IsTabEnterable(DungeonFlowContext context, int scriptID, Item_PrgTabBase.ETabSeq seq)
		{
			return DungeonPrepFlow.GetTabAccess((DungeonFlowContext)(context), (scriptID), (Item_PrgTabBase.ETabSeq)((int)seq)) == (EDungeonTabAccess)ExprUtility.Multiply((-1691519837), (0));
		}

		public static Item_PrgTabBase.ETabSeq FindFirstEnterableTab(DungeonFlowContext context, int scriptID)
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					num = ((num2 > 4) ? 1 : 3);
					break;
				default:
					num2 = 0;
					goto IL_0032;
				case 3:
				{
					Item_PrgTabBase.ETabSeq eTabSeq = (Item_PrgTabBase.ETabSeq)num2;
					if (!DungeonPrepFlow.IsTabEnterable((DungeonFlowContext)(context), (scriptID), (Item_PrgTabBase.ETabSeq)((int)eTabSeq)))
					{
						num = 0;
						break;
					}
					return eTabSeq;
				}
				case 0:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_0032;
				case 1:
					{
						return (Item_PrgTabBase.ETabSeq)ExprUtility.Multiply((-1691519837), (0));
					}
					IL_0032:
					num = 4;
					break;
				}
			}
		}

		private static bool IsTabModuleUnlocked(Item_PrgTabBase.ETabSeq seq)
		{
			int num = 10;
			FunctionUnlockComponent functionUnlockComponent = default;
			object obj2 = default;
			Scene scene = default;
			ESystemType eSystemType = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 5:
					obj = null;
					goto IL_0139;
				case 3:
					functionUnlockComponent = (FunctionUnlockComponent)obj2;
					num = ((functionUnlockComponent != null) ? 0 : 8);
					break;
				case 4:
				{
					Scene clientScene = YIUIComponent.ClientScene;
					if (clientScene == null)
					{
						scene = clientScene;
						num = 5;
					}
					else
					{
						scene = clientScene;
						num = 1;
					}
					break;
				}
				case 7:
					eSystemType = (ESystemType)7;
					goto IL_004d;
				case 9:
					eSystemType = (ESystemType)6;
					goto IL_004d;
				case 0:
					return ((FunctionUnlockComponent)(functionUnlockComponent)).IsSystemUnlocked((ESystemType)((int)eSystemType));
				case 1:
					obj = ((Entity)(scene)).FunctionUnlockComp();
					goto IL_0139;
				case 6:
					eSystemType = (ESystemType)ExprUtility.Add((-883016648), (883016679));
					goto IL_004d;
				default:
					num = (seq - 2) switch
					{
						Item_PrgTabBase.ETabSeq.Team => 7, 
						Item_PrgTabBase.ETabSeq.Record => 6, 
						Item_PrgTabBase.ETabSeq.Space => 9, 
						_ => 2, 
					};
					break;
				case 2:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 8:
					{
						return (byte)(1) != 0;
					}
					IL_004d:
					num = 4;
					break;
					IL_0139:
					obj2 = obj;
					num = 3;
					break;
				}
			}
		}

		private static bool IsTabUnsupportedByScript(int scriptID, Item_PrgTabBase.ETabSeq seq)
		{
			int num = 1;
			cfg.Cultivation.CCultivationScript cCultivationScript = default;
			int num3 = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 2:
					num2 = ((((cfg.Cultivation.CCultivationScript)(cCultivationScript)).Type == (cfg.Cultivation.EScriptType)(1)) ? 1 : 0);
					goto IL_00ba;
				case 0:
					return seq == (Item_PrgTabBase.ETabSeq)3;
				case 4:
					num = ((num3 != 0) ? 0 : 5);
					continue;
				case 3:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00ba;
				case 5:
					{
						return (byte)(0) != 0;
					}
					IL_00ba:
					num3 = num2;
					num = 4;
					continue;
				}
				cfg.Cultivation.CCultivationScript cCultivationScript2 = ((cfg.Cultivation.TbCultivationScript)(((Tables)(CfgManager.tables)).TbCultivationScript)).GetOrDefault((scriptID));
				if (cCultivationScript2 == null)
				{
					cCultivationScript = cCultivationScript2;
					num = 3;
				}
				else
				{
					cCultivationScript = cCultivationScript2;
					num = 2;
				}
			}
		}

		public static int CalcMemoryCardTotalPoint(DungeonPrepData data)
		{
			object obj = data?.MemoryCards;
			return 0 switch
			{
				_ => DungeonPrepFlow.CalcMemoryCardTotalPoint((List<MemoryCardBriefData>)(obj)), 
			};
		}

		public static int CalcMemoryCardTotalPoint(List<MemoryCardBriefData> cards)
		{
			int num = 1;
			int num2 = default;
			MemoryCardBriefData current = default;
			while (true)
			{
				switch (num)
				{
				default:
					num2 = 0;
					if (cards == null)
					{
						return num2;
					}
					break;
				case 0:
				{
					List<MemoryCardBriefData>.Enumerator enumerator = cards.GetEnumerator();
					try
					{
						while (true)
						{
							num = 0;
							while (true)
							{
								switch (num)
								{
								case 2:
									num2 += ((MemoryCardBriefData)(current)).Point;
									break;
								default:
									current = enumerator.Current;
									if (current != null)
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
									return num2;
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
				num = 0;
			}
		}

		public static int CalcChessCardsCost(List<ReflectionBagCardData> cards)
		{
			int num = 0;
			int num2 = default;
			int num3 = default;
			int num4 = default;
			<>c__DisplayClass15_0 obj2 = default;
			int num6 = default;
			cfg.Board.CChessLevel cChessLevel = default;
			cfg.Board.CChess cChess = default;
			List<cfg.Board.CChessLevel> list = default;
			object obj3 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (cards == null)
					{
						return num2;
					}
					break;
				case 1:
				{
					List<ReflectionBagCardData>.Enumerator enumerator = cards.GetEnumerator();
					try
					{
						while (true)
						{
							num = 11;
							while (true)
							{
								object obj;
								int num5;
								int num7;
								switch (num)
								{
								case 10:
									num2 = num3 + num4;
									break;
								case 3:
									if (obj2.card.ChessID > 0)
									{
										num = 9;
										continue;
									}
									break;
								case 1:
									obj = null;
									goto IL_0233;
								case 13:
									obj = null;
									goto IL_0233;
								case 12:
									num5 = num6;
									num7 = ((cfg.Board.CChessLevel)(cChessLevel)).EnergyCost;
									goto IL_025d;
								case 2:
								{
									List<cfg.Board.CChessLevel> list2 = ((cfg.Board.CChess)(cChess)).LevelList;
									if (list2 == null)
									{
										list = list2;
										num = 1;
									}
									else
									{
										list = list2;
										num = 8;
									}
									continue;
								}
								case 8:
									obj = list.Find(obj2.<CalcChessCardsCost>b__0);
									goto IL_0233;
								case 7:
								{
									cChessLevel = (cfg.Board.CChessLevel)obj3;
									int num8 = num2;
									if (cChessLevel == null)
									{
										num6 = num8;
										num = 6;
									}
									else
									{
										num6 = num8;
										num = 12;
									}
									continue;
								}
								default:
									obj2 = new <>c__DisplayClass15_0();
									obj2.card = enumerator.Current;
									if (obj2.card != null)
									{
										num = 3;
										continue;
									}
									break;
								case 9:
									num = ((obj2.card.Cost <= 0) ? 0 : 5);
									continue;
								case 6:
									num5 = num6;
									num7 = 0;
									goto IL_025d;
								case 0:
								{
									cfg.Board.CChess cChess2 = ItemHelper.GetChessCfgByItemID((obj2.card.ChessID));
									if (cChess2 == null)
									{
										cChess = cChess2;
										num = 13;
									}
									else
									{
										cChess = cChess2;
										num = 2;
									}
									continue;
								}
								case 5:
									num2 = ExprUtility.Add((num2), (obj2.card.Cost));
									break;
								case 11:
									{
										if (enumerator.MoveNext())
										{
											num = 4;
											continue;
										}
										return num2;
									}
									IL_025d:
									num4 = num7;
									num3 = num5;
									num = 10;
									continue;
									IL_0233:
									obj3 = obj;
									num = 7;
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

		public static int CalcMinDifficulty(int scriptID)
		{
			int num = 5;
			List<cfg.Cultivation.ScriptDifficultyItem> list = default;
			object obj2 = default;
			cfg.Cultivation.CCultivationScriptDifficulty cCultivationScriptDifficulty2 = default;
			cfg.Cultivation.ScriptDifficultyItem current = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 4:
					obj = null;
					goto IL_00c2;
				case 6:
					list = (List<cfg.Cultivation.ScriptDifficultyItem>)obj2;
					if (list != null)
					{
						num = 0;
						break;
					}
					goto IL_003e;
				case 0:
					if (list.Count != 0)
					{
						num = 2;
						break;
					}
					goto IL_003e;
				case 1:
					obj = ((cfg.Cultivation.CCultivationScriptDifficulty)(cCultivationScriptDifficulty2)).ScriptDifficultyItemList;
					goto IL_00c2;
				case 3:
					return 0;
				default:
				{
					cfg.Cultivation.CCultivationScriptDifficulty cCultivationScriptDifficulty = ((cfg.Cultivation.TbCultivationScriptDifficulty)(((Tables)(CfgManager.tables)).TbCultivationScriptDifficulty)).GetOrDefault((scriptID));
					if (cCultivationScriptDifficulty == null)
					{
						cCultivationScriptDifficulty2 = cCultivationScriptDifficulty;
						num = 4;
					}
					else
					{
						cCultivationScriptDifficulty2 = cCultivationScriptDifficulty;
						num = 1;
					}
					break;
				}
				case 2:
					{
						int num2 = ExprUtility.Multiply((1818923289), (1456587991));
						List<cfg.Cultivation.ScriptDifficultyItem>.Enumerator enumerator = list.GetEnumerator();
						try
						{
							while (true)
							{
								IL_0122:
								num = 3;
								while (true)
								{
									switch (num)
									{
									case 3:
										if (enumerator.MoveNext())
										{
											num = 0;
											continue;
										}
										goto end_IL_00f5;
									default:
										current = enumerator.Current;
										if (current != null)
										{
											num = 2;
											continue;
										}
										break;
									case 2:
										if (((cfg.Cultivation.ScriptDifficultyItem)(current)).Difficulty < num2)
										{
											num = 1;
											continue;
										}
										break;
									case 1:
										num2 = ((cfg.Cultivation.ScriptDifficultyItem)(current)).Difficulty;
										break;
									}
									goto IL_0122;
									continue;
									end_IL_00f5:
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
						num = 1;
						while (true)
						{
							switch (num)
							{
							default:
								if (num2 != 2147483647)
								{
									return num2;
								}
								break;
							case 0:
								return ExprUtility.Multiply((-1691519837), (0));
							}
							num = 0;
						}
					}
					IL_00c2:
					obj2 = obj;
					num = 6;
					break;
					IL_003e:
					num = 3;
					break;
				}
			}
		}

		public static int CalcMaxDifficultyByRating(int scriptID, int totalRating)
		{
			int num = 0;
			cfg.Cultivation.CCultivationScriptDifficulty cCultivationScriptDifficulty2 = default;
			List<cfg.Cultivation.ScriptDifficultyItem> list = default;
			object obj2 = default;
			cfg.Cultivation.ScriptDifficultyItem current = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 5:
					return 0;
				case 1:
					obj = ((cfg.Cultivation.CCultivationScriptDifficulty)(cCultivationScriptDifficulty2)).ScriptDifficultyItemList;
					goto IL_00c8;
				case 3:
					list = (List<cfg.Cultivation.ScriptDifficultyItem>)obj2;
					if (list != null)
					{
						num = 6;
						break;
					}
					goto IL_0084;
				default:
				{
					cfg.Cultivation.CCultivationScriptDifficulty cCultivationScriptDifficulty = ((cfg.Cultivation.TbCultivationScriptDifficulty)(((Tables)(CfgManager.tables)).TbCultivationScriptDifficulty)).GetOrDefault((scriptID));
					if (cCultivationScriptDifficulty == null)
					{
						cCultivationScriptDifficulty2 = cCultivationScriptDifficulty;
						num = 2;
					}
					else
					{
						cCultivationScriptDifficulty2 = cCultivationScriptDifficulty;
						num = 1;
					}
					break;
				}
				case 2:
					obj = null;
					goto IL_00c8;
				case 6:
					if (list.Count != 0)
					{
						num = 4;
						break;
					}
					goto IL_0084;
				case 4:
					{
						int num2 = 0;
						List<cfg.Cultivation.ScriptDifficultyItem>.Enumerator enumerator = list.GetEnumerator();
						try
						{
							while (true)
							{
								num = 3;
								while (true)
								{
									switch (num)
									{
									default:
										current = enumerator.Current;
										if (current != null)
										{
											num = 2;
											continue;
										}
										break;
									case 3:
										if (enumerator.MoveNext())
										{
											num = 0;
											continue;
										}
										return num2;
									case 4:
										if (((cfg.Cultivation.ScriptDifficultyItem)(current)).Difficulty > num2)
										{
											num = 1;
											continue;
										}
										break;
									case 1:
										num2 = ((cfg.Cultivation.ScriptDifficultyItem)(current)).Difficulty;
										break;
									case 2:
										if (((cfg.Cultivation.ScriptDifficultyItem)(current)).MemoryCardPointThreshold <= totalRating)
										{
											num = 4;
											continue;
										}
										break;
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
					IL_0084:
					num = 5;
					break;
					IL_00c8:
					obj2 = obj;
					num = 3;
					break;
				}
			}
		}

		private static bool IsMemoryCardRatingMeetDifficulty(int scriptID, int difficulty, int totalRating)
		{
			int num = 1;
			cfg.Cultivation.CCultivationScriptDifficulty cCultivationScriptDifficulty = default;
			List<cfg.Cultivation.ScriptDifficultyItem> list = default;
			object obj2 = default;
			cfg.Cultivation.ScriptDifficultyItem current = default;
			cfg.Cultivation.ScriptDifficultyItem scriptDifficultyItem3 = default;
			cfg.Cultivation.ScriptDifficultyItem scriptDifficultyItem5 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 3:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				default:
				{
					cfg.Cultivation.CCultivationScriptDifficulty cCultivationScriptDifficulty2 = ((cfg.Cultivation.TbCultivationScriptDifficulty)(((Tables)(CfgManager.tables)).TbCultivationScriptDifficulty)).GetOrDefault((scriptID));
					if (cCultivationScriptDifficulty2 == null)
					{
						cCultivationScriptDifficulty = cCultivationScriptDifficulty2;
						num = 6;
					}
					else
					{
						cCultivationScriptDifficulty = cCultivationScriptDifficulty2;
						num = 5;
					}
					break;
				}
				case 5:
					obj = ((cfg.Cultivation.CCultivationScriptDifficulty)(cCultivationScriptDifficulty)).ScriptDifficultyItemList;
					goto IL_00d4;
				case 0:
					list = (List<cfg.Cultivation.ScriptDifficultyItem>)obj2;
					if (list != null)
					{
						num = 2;
						break;
					}
					goto IL_007b;
				case 2:
					if (list.Count == 0)
					{
						goto IL_007b;
					}
					num = 4;
					break;
				case 6:
					obj = null;
					goto IL_00d4;
				case 4:
					{
						cfg.Cultivation.ScriptDifficultyItem scriptDifficultyItem = null;
						cfg.Cultivation.ScriptDifficultyItem scriptDifficultyItem2 = null;
						List<cfg.Cultivation.ScriptDifficultyItem>.Enumerator enumerator = list.GetEnumerator();
						try
						{
							while (true)
							{
								IL_0129:
								num = 0;
								while (true)
								{
									switch (num)
									{
									case 0:
										if (!enumerator.MoveNext())
										{
											goto end_IL_00fa;
										}
										num = 4;
										continue;
									case 1:
										if (((cfg.Cultivation.ScriptDifficultyItem)(current)).Difficulty == difficulty)
										{
											scriptDifficultyItem = current;
										}
										break;
									default:
										current = enumerator.Current;
										if (current == null)
										{
											break;
										}
										if (scriptDifficultyItem2 != null)
										{
											num = 2;
											continue;
										}
										goto IL_0132;
									case 3:
										if (difficulty > 0)
										{
											num = 1;
											continue;
										}
										break;
									case 2:
										{
											if (((cfg.Cultivation.ScriptDifficultyItem)(current)).Difficulty >= ((cfg.Cultivation.ScriptDifficultyItem)(scriptDifficultyItem2)).Difficulty)
											{
												goto IL_0117;
											}
											goto IL_0132;
										}
										IL_0117:
										num = 3;
										continue;
										IL_0132:
										scriptDifficultyItem2 = current;
										goto IL_0117;
									}
									goto IL_0129;
									continue;
									end_IL_00fa:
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
						while (true)
						{
							cfg.Cultivation.ScriptDifficultyItem scriptDifficultyItem4;
							switch (num)
							{
							case 1:
								scriptDifficultyItem3 = scriptDifficultyItem5;
								num = ((scriptDifficultyItem3 == null) ? 3 : 4);
								break;
							case 3:
								return (byte)(1) != 0;
							case 0:
								scriptDifficultyItem4 = scriptDifficultyItem2;
								goto IL_0251;
							default:
								scriptDifficultyItem4 = scriptDifficultyItem;
								if (scriptDifficultyItem4 == null)
								{
									scriptDifficultyItem5 = scriptDifficultyItem4;
									num = 0;
									break;
								}
								goto IL_0251;
							case 4:
								{
									return ((totalRating < ((cfg.Cultivation.ScriptDifficultyItem)(scriptDifficultyItem3)).MemoryCardPointThreshold) ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));
								}
								IL_0251:
								scriptDifficultyItem5 = scriptDifficultyItem4;
								num = 1;
								break;
							}
						}
					}
					IL_00d4:
					obj2 = obj;
					num = 0;
					break;
					IL_007b:
					num = 3;
					break;
				}
			}
		}

		public static Item_PrgTabBase.ETabStates GetTabState(int scriptID, DungeonPrepData data, Item_PrgTabBase.ETabSeq seq, bool isMatchCommission = false)
		{
			int num = 6;
			List<ReflectionBagCardData> list2 = default;
			object obj4 = default;
			List<IPCharacterData> list3 = default;
			List<Item_AssistCardData> list4 = default;
			cfg.Cultivation.CCultivationScript cCultivationScript2 = default;
			object obj2 = default;
			int num3 = default;
			object obj3 = default;
			object obj = default;
			List<MemoryCardBriefData> list = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 0:
					list2 = (List<ReflectionBagCardData>)obj4;
					if (list2 != null)
					{
						num = 4;
						continue;
					}
					goto IL_02a7;
				case 13:
					if (list3.Count != TeamEntity.MaxMemberCnt)
					{
						goto IL_026f;
					}
					return (Item_PrgTabBase.ETabStates)2;
				case 5:
					if (list4.Count <= 0)
					{
						goto IL_02bb;
					}
					return (Item_PrgTabBase.ETabStates)2;
				case 1:
					num2 = ((((cfg.Cultivation.CCultivationScript)(cCultivationScript2)).Type == (cfg.Cultivation.EScriptType)ExprUtility.Xor((-2097817526), (-2097817525))) ? 1 : 0);
					break;
				case 10:
					if (data.Difficulty <= ExprUtility.Multiply((-1691519837), (0)))
					{
						goto IL_01a6;
					}
					return (Item_PrgTabBase.ETabStates)2;
				case 7:
					list4 = (List<Item_AssistCardData>)obj2;
					if (list4 != null)
					{
						num = 5;
						continue;
					}
					goto IL_02bb;
				case 4:
					if (list2.Count > 0)
					{
						return (Item_PrgTabBase.ETabStates)2;
					}
					goto IL_02a7;
				case 2:
				{
					bool flag = (byte)num3 != 0;
					switch (seq)
					{
					case Item_PrgTabBase.ETabSeq.Team:
						if (flag)
						{
							return (Item_PrgTabBase.ETabStates)2;
						}
						obj3 = data?.Characters;
						num = 3;
						continue;
					case Item_PrgTabBase.ETabSeq.Record:
						obj = data?.MemoryCards;
						num = 11;
						continue;
					case Item_PrgTabBase.ETabSeq.Grade:
						break;
					case Item_PrgTabBase.ETabSeq.Space:
						obj4 = data?.ChessCards;
						num = 0;
						continue;
					case Item_PrgTabBase.ETabSeq.Protocol:
						obj2 = data?.AssistCards;
						num = 7;
						continue;
					default:
						return (Item_PrgTabBase.ETabStates)3;
					}
					if (data != null)
					{
						num = 10;
						continue;
					}
					goto IL_01a6;
				}
				case 8:
					if (list.Count <= 0)
					{
						goto IL_004b;
					}
					return (Item_PrgTabBase.ETabStates)2;
				case 12:
					if (list3.Count >= TeamEntity.MaxMemberCnt)
					{
						return (Item_PrgTabBase.ETabStates)2;
					}
					goto IL_01a0;
				case 9:
					num2 = 0;
					break;
				case 3:
					list3 = (List<IPCharacterData>)obj3;
					if (isMatchCommission)
					{
						if (list3 != null)
						{
							num = 13;
							continue;
						}
						goto IL_026f;
					}
					if (list3 != null)
					{
						num = 12;
						continue;
					}
					goto IL_01a0;
				default:
				{
					cfg.Cultivation.CCultivationScript cCultivationScript = ((cfg.Cultivation.TbCultivationScript)(((Tables)(CfgManager.tables)).TbCultivationScript)).GetOrDefault((scriptID));
					if (cCultivationScript == null)
					{
						cCultivationScript2 = cCultivationScript;
						num = 9;
					}
					else
					{
						cCultivationScript2 = cCultivationScript;
						num = 1;
					}
					continue;
				}
				case 11:
					{
						list = (List<MemoryCardBriefData>)obj;
						if (list != null)
						{
							num = 8;
							continue;
						}
						goto IL_004b;
					}
					IL_026f:
					return (Item_PrgTabBase.ETabStates)3;
					IL_01a6:
					return (Item_PrgTabBase.ETabStates)3;
					IL_02a7:
					return (Item_PrgTabBase.ETabStates)3;
					IL_01a0:
					return (Item_PrgTabBase.ETabStates)3;
					IL_004b:
					return (Item_PrgTabBase.ETabStates)3;
					IL_02bb:
					return (Item_PrgTabBase.ETabStates)3;
				}
				num3 = num2;
				num = 2;
			}
		}

		public static List<IPCharacterData> GetStoryTeam(DungeonFlowContext context)
		{
			int num;
			if (context != null)
			{
				num = 2;
				goto IL_000b;
			}
			goto IL_0047;
			IL_00a5:
			int num3;
			int num2 = num3;
			num = 1;
			goto IL_000b;
			IL_000b:
			List<IPCharacterData> list = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					context.StoryTeam = list;
					goto IL_00b1;
				case 4:
					return context.StoryTeam;
				case 0:
					break;
				case 1:
					list = DungeonPrepFlow.GetStoryTeam((num2));
					if (list != null && context != null)
					{
						num = 3;
						continue;
					}
					goto IL_00b1;
				default:
					goto IL_0083;
					IL_00b1:
					return list;
				}
				break;
				IL_0083:
				if (context.StoryTeam != null)
				{
					num = 4;
					continue;
				}
				goto IL_0047;
			}
			num3 = ExprUtility.Multiply((-1691519837), (0));
			goto IL_00a5;
			IL_0047:
			if (context != null)
			{
				num3 = context.ScriptID;
				goto IL_00a5;
			}
			num = 0;
			goto IL_000b;
		}

		private static List<IPCharacterData> GetStoryTeam(int scriptID)
		{
			int num = 6;
			RepeatedField<StoryInitIPCharacterInfo> repeatedField = default;
			object obj4 = default;
			<>c__DisplayClass21_0 obj5 = default;
			ScenarioComponent scenarioComponent2 = default;
			object obj7 = default;
			object obj3 = default;
			CCultivationCycleStoryInitInfo cCultivationCycleStoryInitInfo = default;
			StoryInitIPCharacterInfo current = default;
			while (true)
			{
				object obj;
				object obj2;
				switch (num)
				{
				case 10:
					if (((RepeatedField<StoryInitIPCharacterInfo>)(repeatedField)).Count == 0)
					{
						goto IL_0127;
					}
					num = 1;
					break;
				case 0:
					repeatedField = (RepeatedField<StoryInitIPCharacterInfo>)obj4;
					if (repeatedField != null)
					{
						num = 10;
						break;
					}
					goto IL_0127;
				case 9:
					Log.Warning((string)($"[DungeonPrepFlow] 剧本 {obj5.scriptID} 未下发剧情本初始化固定队伍"));
					return null;
				case 7:
					obj = null;
					goto IL_019b;
				case 2:
					obj = null;
					goto IL_019b;
				case 3:
					obj2 = ((ScenarioComponent)(scenarioComponent2)).GetStoryScript((Func<CultivationStoryScriptDetailData, bool>)(new Func<CultivationStoryScriptDetailData, bool>(obj5.<GetStoryTeam>b__0)));
					goto IL_0155;
				case 5:
				{
					object obj6 = obj7;
					if (obj6 == null)
					{
						obj3 = obj6;
						num = 7;
					}
					else
					{
						obj3 = obj6;
						num = 11;
					}
					break;
				}
				default:
				{
					obj5 = new <>c__DisplayClass21_0();
					obj5.scriptID = scriptID;
					ScenarioComponent scenarioComponent = ((Entity)(YIUIComponent.ClientScene)).ScenarioComp();
					if (scenarioComponent == null)
					{
						scenarioComponent2 = scenarioComponent;
						num = 4;
					}
					else
					{
						scenarioComponent2 = scenarioComponent;
						num = 3;
					}
					break;
				}
				case 11:
				{
					CCultivationCycleStoryInitInfo cCultivationCycleStoryInitInfo2 = ((CultivationStoryScriptDetailData)(obj3)).CycleStoryInitInfo;
					if (cCultivationCycleStoryInitInfo2 == null)
					{
						cCultivationCycleStoryInitInfo = cCultivationCycleStoryInitInfo2;
						num = 2;
					}
					else
					{
						cCultivationCycleStoryInitInfo = cCultivationCycleStoryInitInfo2;
						num = 8;
					}
					break;
				}
				case 8:
					obj = ((CCultivationCycleStoryInitInfo)(cCultivationCycleStoryInitInfo)).StoryInitIPCharacterInfoList;
					goto IL_019b;
				case 4:
					obj2 = null;
					goto IL_0155;
				case 1:
					{
						CharacterComponent characterComponent = ((Entity)(YIUIComponent.ClientScene)).CharacterComp();
						List<IPCharacterData> list = new List<IPCharacterData>(((RepeatedField<StoryInitIPCharacterInfo>)(repeatedField)).Count);
						using (IEnumerator<StoryInitIPCharacterInfo> enumerator = repeatedField.GetEnumerator())
						{
							while (true)
							{
								IL_0238:
								num = 3;
								while (true)
								{
									switch (num)
									{
									case 0:
										list.Add(DungeonPrepFlow.BuildStoryCharacterData((StoryInitIPCharacterInfo)(current), (CharacterComponent)(characterComponent)));
										break;
									case 1:
										if ((int)((StoryInitIPCharacterInfo)(current)).IpId > 0)
										{
											num = 0;
											continue;
										}
										break;
									case 3:
										if (!enumerator.MoveNext())
										{
											goto end_IL_01db;
										}
										num = 2;
										continue;
									default:
										current = enumerator.Current;
										if (current != null)
										{
											num = 1;
											continue;
										}
										break;
									}
									goto IL_0238;
									continue;
									end_IL_01db:
									break;
								}
								break;
							}
						}
						switch (0)
						{
						default:
							if (list.Count <= 0)
							{
								return null;
							}
							return list;
						}
					}
					IL_019b:
					obj4 = obj;
					num = 0;
					break;
					IL_0127:
					num = 9;
					break;
					IL_0155:
					obj7 = obj2;
					num = 5;
					break;
				}
			}
		}

		private static IPCharacterData BuildStoryCharacterData(StoryInitIPCharacterInfo info, CharacterComponent characterComp)
		{
			int num = 2;
			IPCharacterData iPCharacterData5 = default;
			IPCharacterData iPCharacterData7 = default;
			cfg.ip_character.IPCharacterEnum iPCharacterEnum = default;
			IPCharacterData iPCharacterData8 = default;
			object obj2 = default;
			IPCharacterData iPCharacterData2 = default;
			IPCharacterData iPCharacterData3 = default;
			int favorLevel = default;
			while (true)
			{
				IPCharacterData iPCharacterData4;
				IPCharacterData iPCharacterData6;
				int num2;
				object obj;
				switch (num)
				{
				case 0:
					iPCharacterData4 = iPCharacterData5;
					iPCharacterData6 = iPCharacterData7;
					num2 = 0;
					goto IL_00b3;
				case 4:
					obj = ((CharacterComponent)(characterComp)).GetUnlockedIPCharacter((cfg.ip_character.IPCharacterEnum)((int)iPCharacterEnum));
					goto IL_0089;
				case 5:
				{
					iPCharacterData8 = (IPCharacterData)obj2;
					IPCharacterData iPCharacterData9 = new IPCharacterData
					{
						IP = iPCharacterEnum
					};
					if (iPCharacterData8 == null)
					{
						iPCharacterData7 = iPCharacterData9;
						iPCharacterData5 = iPCharacterData9;
						num = 0;
					}
					else
					{
						iPCharacterData7 = iPCharacterData9;
						iPCharacterData5 = iPCharacterData9;
						num = 1;
					}
					break;
				}
				default:
					iPCharacterEnum = (cfg.ip_character.IPCharacterEnum)((StoryInitIPCharacterInfo)(info)).IpId;
					if (characterComp != null)
					{
						num = 4;
						break;
					}
					obj = null;
					goto IL_0089;
				case 1:
					iPCharacterData4 = iPCharacterData5;
					iPCharacterData6 = iPCharacterData7;
					num2 = iPCharacterData8.FavorLevel;
					goto IL_00b3;
				case 3:
					{
						IPCharacterData iPCharacterData = iPCharacterData2;
						iPCharacterData3.FavorLevel = favorLevel;
						iPCharacterData.LeaderStatusID = ((StoryInitIPCharacterInfo)(info)).LeaderStatusID;
						iPCharacterData.StoryCharacterID = ((StoryInitIPCharacterInfo)(info)).Appearance;
						iPCharacterData.Specialities = new Dictionary<int, int>
						{
							{
								0,
								((StoryInitIPCharacterInfo)(info)).InitSingLevel
							},
							{
								1,
								((StoryInitIPCharacterInfo)(info)).InitDanceLevel
							},
							{
								2,
								((StoryInitIPCharacterInfo)(info)).InitGameLevel
							},
							{
								3,
								((StoryInitIPCharacterInfo)(info)).InitTalkLevel
							}
						};
						iPCharacterData.Attributes = new Dictionary<int, int>
						{
							{
								0,
								((StoryInitIPCharacterInfo)(info)).InitWillPower
							},
							{
								ExprUtility.Xor((-2097817526), (-2097817525)),
								((StoryInitIPCharacterInfo)(info)).InitLogic
							},
							{
								2,
								((StoryInitIPCharacterInfo)(info)).InitPerception
							}
						};
						return iPCharacterData;
					}
					IL_0089:
					obj2 = obj;
					num = 5;
					break;
					IL_00b3:
					favorLevel = num2;
					iPCharacterData3 = iPCharacterData6;
					iPCharacterData2 = iPCharacterData4;
					num = 3;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<DepartAsync>d__23))]
		public unsafe static ETTask DepartAsync(DungeonFlowContext context)
		{
			<DepartAsync>d__23 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.context = context;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<ContinueDepartAsync>d__24))]
		private unsafe static ETTask ContinueDepartAsync(DungeonFlowContext context, int scriptId, bool skipConsumePhysical, List<MemoryCardBriefData> recordIndex)
		{
			<ContinueDepartAsync>d__24 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.context = context;
			obj.scriptId = scriptId;
			obj.skipConsumePhysical = skipConsumePhysical;
			obj.recordIndex = recordIndex;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<StartCultivationScript>d__25))]
		private unsafe static ETTask StartCultivationScript()
		{
			<StartCultivationScript>d__25 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public static bool IsGrandSlamScript(int scriptID)
		{
			int num = 2;
			cfg.Cultivation.CCultivationScript cCultivationScript = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return (byte)(0) != 0;
				case 0:
					return ((cfg.Cultivation.CCultivationScript)(cCultivationScript)).Type == (cfg.Cultivation.EScriptType)2;
				}
				cfg.Cultivation.CCultivationScript cCultivationScript2 = ((cfg.Cultivation.TbCultivationScript)(((Tables)(CfgManager.tables)).TbCultivationScript)).GetOrDefault((scriptID));
				if (cCultivationScript2 == null)
				{
					cCultivationScript = cCultivationScript2;
					num = 1;
				}
				else
				{
					cCultivationScript = cCultivationScript2;
					num = 0;
				}
			}
		}

		[AsyncStateMachine(typeof(<ConfirmGrandSlamStage>d__34))]
		private unsafe static ETTask<bool> ConfirmGrandSlamStage(int scriptID)
		{
			<ConfirmGrandSlamStage>d__34 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.scriptID = scriptID;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		public static GrandSlamStageResult EvaluateGrandSlamStage(int scriptID, List<MemoryCardBriefData> memoryCards, List<IPCharacterData> characters)
		{
			int num = 2;
			List<MemoryCardBriefData> list4 = default;
			Predicate<MemoryCardBriefData> match = default;
			cfg.Cultivation.CCultivationScript cCultivationScript = default;
			List<MemoryCardBriefData> list2 = default;
			GrandSlamStageResult grandSlamStageResult = default;
			cfg.Cultivation.CDanceSotry cDanceSotry2 = default;
			List<cfg.ip_character.IPCharacterEnum> list = default;
			while (true)
			{
				List<MemoryCardBriefData> list3;
				Predicate<MemoryCardBriefData> predicate;
				switch (num)
				{
				case 0:
					list3 = list4;
					predicate = (<>c.<>9__35_0 = (MemoryCardBriefData card) => ((MemoryCardBriefData)(card)).FinalSuccess);
					goto IL_022a;
				case 5:
				{
					bool flag = list4.TrueForAll(match);
					DungeonPrepFlow.EvaluateSoloConditions((((cfg.Cultivation.CCultivationScript)(cCultivationScript)).GrandSlamDanceSameLeaderCnt), (List<MemoryCardBriefData>)(list2), ((flag ? ((byte)1) : ((byte)0))) != 0, (GrandSlamStageResult)(grandSlamStageResult));
					if (flag)
					{
						num = 7;
						break;
					}
					goto IL_0130;
				}
				case 9:
					if (DungeonPrepFlow.TryMatchTeamStage((((cfg.Cultivation.CCultivationScript)(cCultivationScript)).GrandSlamDanceSameTeamCnt), (cfg.Cultivation.CDanceSotry)(cDanceSotry2), (List<MemoryCardBriefData>)(list2), (List<cfg.ip_character.IPCharacterEnum>)(list), (List<IPCharacterData>)(characters), (GrandSlamStageResult)(grandSlamStageResult)))
					{
						return grandSlamStageResult;
					}
					num = 4;
					break;
				case 1:
				{
					grandSlamStageResult.TeamLeader = list[0];
					GrandSlamStageResult grandSlamStageResult2 = grandSlamStageResult;
					cfg.Cultivation.CDanceSotry cDanceSotry = cDanceSotry2;
					HashSet<int> hashSet = new HashSet<int>();
					((HashSet<int>)(hashSet)).Add(((int)list[0]));
					grandSlamStageResult2.TeamLeaderHasStage = DungeonPrepFlow.HasDanceConfig((cfg.Cultivation.CDanceSotry)(cDanceSotry), (HashSet<int>)(hashSet));
					goto IL_00d8;
				}
				case 6:
					list2 = DungeonPrepFlow.CollectStageCards((List<MemoryCardBriefData>)(memoryCards));
					if (list2 == null)
					{
						return grandSlamStageResult;
					}
					num = 3;
					break;
				case 3:
					list3 = list2;
					predicate = <>c.<>9__35_0;
					if (predicate == null)
					{
						match = predicate;
						list4 = list3;
						num = 0;
						break;
					}
					goto IL_022a;
				case 8:
					list = DungeonPrepFlow.CollectStageTeam((List<IPCharacterData>)(characters));
					if (list.Count > 0)
					{
						num = 1;
						break;
					}
					goto IL_00d8;
				default:
					grandSlamStageResult = new GrandSlamStageResult
					{
						Type = (EGrandSlamStageType)(0)
					};
					cCultivationScript = ((cfg.Cultivation.TbCultivationScript)(((Tables)(CfgManager.tables)).TbCultivationScript)).GetOrDefault((scriptID));
					cDanceSotry2 = ((cfg.Cultivation.TBDanceSotry)(((Tables)(CfgManager.tables)).TBDanceSotry)).GetOrDefault((scriptID));
					if (cCultivationScript == null)
					{
						return grandSlamStageResult;
					}
					num = 8;
					break;
				case 7:
					if (list.Count != 0)
					{
						num = 9;
						break;
					}
					goto IL_0130;
				case 4:
					{
						DungeonPrepFlow.TryMatchSoloStage((GrandSlamStageResult)(grandSlamStageResult));
						return grandSlamStageResult;
					}
					IL_00d8:
					num = 6;
					break;
					IL_0130:
					return grandSlamStageResult;
					IL_022a:
					match = predicate;
					list4 = list3;
					num = 5;
					break;
				}
			}
		}

		private static void EvaluateSoloConditions(int needCnt, List<MemoryCardBriefData> cards, bool allPassed, GrandSlamStageResult result)
		{
			int num = 1;
			int num2 = default;
			GrandSlamStageResult grandSlamStageResult2 = default;
			GrandSlamStageResult grandSlamStageResult3 = default;
			int cardsSameLeader = default;
			while (true)
			{
				switch (num)
				{
				default:
					num2 = ((MemoryCardBriefData)(cards[0])).IpIdList[ExprUtility.Multiply((-1691519837), (0))];
					if (num2 == 0)
					{
						return;
					}
					break;
				case 0:
				{
					List<MemoryCardBriefData>.Enumerator enumerator = cards.GetEnumerator();
					try
					{
						while (true)
						{
							IL_00a8:
							num = 1;
							while (true)
							{
								switch (num)
								{
								case 1:
									if (!enumerator.MoveNext())
									{
										goto end_IL_0070;
									}
									num = 0;
									continue;
								}
								if (((MemoryCardBriefData)(enumerator.Current)).IpIdList[0] != num2)
								{
									return;
								}
								goto IL_00a8;
								continue;
								end_IL_0070:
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
					num = 1;
					while (true)
					{
						GrandSlamStageResult grandSlamStageResult;
						GrandSlamStageResult grandSlamStageResult4;
						int num3;
						switch (num)
						{
						case 3:
							grandSlamStageResult = grandSlamStageResult2;
							if (needCnt > ExprUtility.Multiply((-1691519837), (0)))
							{
								grandSlamStageResult2 = grandSlamStageResult;
								num = 4;
								continue;
							}
							goto IL_01a1;
						case 4:
							grandSlamStageResult4 = grandSlamStageResult2;
							num3 = ((((cards.Count < needCnt) ? 1 : 0) == 0) ? 1 : 0);
							break;
						case 2:
							grandSlamStageResult4 = grandSlamStageResult2;
							num3 = 0;
							break;
						case 0:
							grandSlamStageResult3.CardsSameLeader = (byte)cardsSameLeader != 0;
							result.TeamLeaderMatches = result.TeamLeader == result.CardLeader;
							return;
						default:
							{
								result.CardLeader = (cfg.ip_character.IPCharacterEnum)num2;
								grandSlamStageResult = result;
								if (allPassed)
								{
									grandSlamStageResult2 = grandSlamStageResult;
									num = 3;
									continue;
								}
								goto IL_01a1;
							}
							IL_01a1:
							grandSlamStageResult2 = grandSlamStageResult;
							num = 2;
							continue;
						}
						cardsSameLeader = num3;
						grandSlamStageResult3 = grandSlamStageResult4;
						num = 0;
					}
				}
				}
				num = 0;
			}
		}

		private static List<MemoryCardBriefData> CollectStageCards(List<MemoryCardBriefData> memoryCards)
		{
			if (memoryCards == null)
			{
				return null;
			}
			switch (0)
			{
			default:
			{
				List<MemoryCardBriefData> list = new List<MemoryCardBriefData>(memoryCards.Count);
				List<MemoryCardBriefData>.Enumerator enumerator = memoryCards.GetEnumerator();
				try
				{
					MemoryCardBriefData current = default;
					while (true)
					{
						IL_00bb:
						int num = 0;
						while (true)
						{
							switch (num)
							{
							case 1:
								if (((MemoryCardBriefData)(current)).IpIdList.Count == 0)
								{
									goto IL_00c7;
								}
								num = 4;
								continue;
							default:
								current = enumerator.Current;
								if (current != null)
								{
									num = 5;
									continue;
								}
								break;
							case 5:
								if (((MemoryCardBriefData)(current)).IpIdList != null)
								{
									num = 1;
									continue;
								}
								goto IL_00c7;
							case 0:
								if (enumerator.MoveNext())
								{
									num = 2;
									continue;
								}
								goto end_IL_0042;
							case 3:
								return null;
							case 4:
								{
									list.Add(current);
									break;
								}
								IL_00c7:
								num = 3;
								continue;
							}
							goto IL_00bb;
							continue;
							end_IL_0042:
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
					if (list.Count <= 0)
					{
						return null;
					}
					return list;
				}
			}
			}
		}

		private static List<cfg.ip_character.IPCharacterEnum> CollectStageTeam(List<IPCharacterData> characters)
		{
			int num = 1;
			List<cfg.ip_character.IPCharacterEnum> list = default;
			IPCharacterData current = default;
			while (true)
			{
				switch (num)
				{
				default:
					list = new List<cfg.ip_character.IPCharacterEnum>();
					if (characters == null)
					{
						return list;
					}
					break;
				case 0:
				{
					List<IPCharacterData>.Enumerator enumerator = characters.GetEnumerator();
					try
					{
						while (true)
						{
							num = 0;
							while (true)
							{
								switch (num)
								{
								default:
									current = enumerator.Current;
									if (current != null)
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
									return list;
								case 2:
									list.Add(current.IP);
									break;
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
				num = 0;
			}
		}

		private static bool TryMatchTeamStage(int needCnt, cfg.Cultivation.CDanceSotry danceCfg, List<MemoryCardBriefData> cards, List<cfg.ip_character.IPCharacterEnum> team, List<IPCharacterData> characters, GrandSlamStageResult result)
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (needCnt > 0)
					{
						num = 1;
						break;
					}
					goto IL_003d;
				case 1:
					if (cards.Count >= needCnt)
					{
						num = 4;
						break;
					}
					goto IL_003d;
				case 0:
					return (byte)(0) != 0;
				case 4:
					if (team.Count >= 2)
					{
						num = 3;
						break;
					}
					goto IL_003d;
				case 3:
					{
						HashSet<int> hashSet = new HashSet<int>();
						List<cfg.ip_character.IPCharacterEnum>.Enumerator enumerator = team.GetEnumerator();
						try
						{
							while (true)
							{
								IL_00b7:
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
										goto end_IL_009d;
									}
									cfg.ip_character.IPCharacterEnum current = enumerator.Current;
									((HashSet<int>)(hashSet)).Add(((int)current));
									goto IL_00b7;
									continue;
									end_IL_009d:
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
							List<MemoryCardBriefData>.Enumerator enumerator2 = cards.GetEnumerator();
							try
							{
								while (true)
								{
									IL_01a0:
									num = 2;
									while (true)
									{
										switch (num)
										{
										case 1:
											return (byte)(0) != 0;
										case 2:
											if (!enumerator2.MoveNext())
											{
												goto end_IL_013f;
											}
											num = 0;
											continue;
										}
										MemoryCardBriefData current2 = enumerator2.Current;
										if (!DungeonPrepFlow.SetEquals((HashSet<int>)(hashSet), (List<int>)(((MemoryCardBriefData)(current2)).IpIdList)))
										{
											num = 1;
											continue;
										}
										goto IL_01a0;
										continue;
										end_IL_013f:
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
							num = 3;
							while (true)
							{
								switch (num)
								{
								case 1:
									return (byte)(0) != 0;
								case 4:
									num2 = CultivationUtil.GetTeamNameID((List<IPCharacterData>)(characters), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
									num = ((num2 > 0) ? 2 : 0);
									break;
								case 2:
									result.Type = (EGrandSlamStageType)2;
									result.TeamMembers = team;
									result.TeamNameID = num2;
									return (byte)(1) != 0;
								case 0:
									return (byte)(0) != 0;
								default:
									num = ((!DungeonPrepFlow.HasDanceConfig((cfg.Cultivation.CDanceSotry)(danceCfg), (HashSet<int>)(hashSet))) ? 1 : 4);
									break;
								}
							}
						}
						}
					}
					IL_003d:
					num = 0;
					break;
				}
			}
		}

		private static bool TryMatchSoloStage(GrandSlamStageResult result)
		{
			int num = 2;
			GrandSlamStageResult grandSlamStageResult3 = default;
			GrandSlamStageResult grandSlamStageResult = default;
			int num2 = default;
			while (true)
			{
				GrandSlamStageResult grandSlamStageResult2;
				int num3;
				switch (num)
				{
				case 7:
					if (result.TeamLeaderMatches)
					{
						num = 6;
						break;
					}
					goto IL_0071;
				case 4:
					grandSlamStageResult2 = grandSlamStageResult3;
					num3 = 3;
					goto IL_00bc;
				case 6:
					if (result.CardLeader == cfg.ip_character.IPCharacterEnum.None)
					{
						goto IL_0071;
					}
					num = 5;
					break;
				case 0:
					return (byte)(0) != 0;
				case 5:
					if (!result.TeamLeaderHasStage)
					{
						grandSlamStageResult3 = result;
						num = 4;
					}
					else
					{
						grandSlamStageResult3 = result;
						num = 3;
					}
					break;
				default:
					if (result.CardsSameLeader)
					{
						num = 7;
						break;
					}
					goto IL_0071;
				case 3:
					grandSlamStageResult2 = grandSlamStageResult3;
					num3 = 1;
					goto IL_00bc;
				case 1:
					{
						grandSlamStageResult.Type = (EGrandSlamStageType)num2;
						result.SoloIP = result.CardLeader;
						return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					}
					IL_00bc:
					num2 = num3;
					grandSlamStageResult = grandSlamStageResult2;
					num = 1;
					break;
					IL_0071:
					num = 0;
					break;
				}
			}
		}

		private static bool HasDanceConfig(cfg.Cultivation.CDanceSotry danceCfg, HashSet<int> members)
		{
			object obj;
			if (danceCfg == null)
			{
				obj = null;
				goto IL_0064;
			}
			int num = 0;
			goto IL_0009;
			IL_0009:
			object obj4 = default;
			cfg.Cultivation.DanceSotryList current = default;
			object obj2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num = ((obj4 != null) ? 3 : 2);
					continue;
				case 2:
					return (byte)(0) != 0;
				case 3:
				{
					List<cfg.Cultivation.DanceSotryList>.Enumerator enumerator = ((cfg.Cultivation.CDanceSotry)(danceCfg)).DanceSotryList.GetEnumerator();
					try
					{
						while (true)
						{
							IL_023a:
							num = 1;
							while (true)
							{
								switch (num)
								{
								default:
									return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
								case 1:
									break;
								}
								if (!enumerator.MoveNext())
								{
									break;
								}
								num = 2;
								while (true)
								{
									object obj3;
									switch (num)
									{
									case 3:
										if (((cfg.Cultivation.DanceSotryList)(current)).IpIdList.Count == ((HashSet<int>)(members)).Count)
										{
											num = 4;
											continue;
										}
										break;
									case 1:
										if (obj2 != null)
										{
											num = 3;
											continue;
										}
										break;
									case 0:
										obj3 = ((cfg.Cultivation.DanceSotryList)(current)).IpIdList;
										goto IL_011a;
									default:
										current = enumerator.Current;
										if (current != null)
										{
											num = 0;
											continue;
										}
										obj3 = null;
										goto IL_011a;
									case 4:
										{
											bool flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
											List<cfg.ip_character.IPCharacterEnum>.Enumerator enumerator2 = ((cfg.Cultivation.DanceSotryList)(current)).IpIdList.GetEnumerator();
											try
											{
												while (true)
												{
													IL_01a9:
													num = 0;
													while (true)
													{
														switch (num)
														{
														case 1:
															flag = (byte)(0) != 0;
															goto end_IL_0157;
														case 0:
															if (enumerator2.MoveNext())
															{
																num = 2;
																continue;
															}
															goto end_IL_0157;
														}
														cfg.ip_character.IPCharacterEnum current2 = enumerator2.Current;
														if (!((HashSet<int>)(members)).Contains(((int)current2)))
														{
															num = 1;
															continue;
														}
														goto IL_01a9;
														continue;
														end_IL_0157:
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
											if (!flag)
											{
												break;
											}
											goto end_IL_0089;
										}
										IL_011a:
										obj2 = obj3;
										num = 1;
										continue;
									}
									goto IL_023a;
									continue;
									end_IL_0089:
									break;
								}
								num = 0;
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
					return 0 switch
					{
						_ => (byte)ExprUtility.Multiply((-1691519837), (0)) != 0, 
					};
				}
				}
				break;
			}
			obj = ((cfg.Cultivation.CDanceSotry)(danceCfg)).DanceSotryList;
			goto IL_0064;
			IL_0064:
			obj4 = obj;
			num = 1;
			goto IL_0009;
		}

		private static bool SetEquals(HashSet<int> set, List<int> list)
		{
			int num;
			if (list != null)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_001c;
			IL_001c:
			num = 1;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
				{
					List<int>.Enumerator enumerator = list.GetEnumerator();
					try
					{
						while (true)
						{
							IL_0086:
							num = 2;
							while (true)
							{
								switch (num)
								{
								case 1:
									return (byte)(0) != 0;
								case 2:
									if (enumerator.MoveNext())
									{
										num = 0;
										continue;
									}
									goto end_IL_0072;
								}
								int current = enumerator.Current;
								if (!((HashSet<int>)(set)).Contains((current)))
								{
									num = 1;
									continue;
								}
								goto IL_0086;
								continue;
								end_IL_0072:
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
					return 0 switch
					{
						_ => (byte)(1) != 0, 
					};
				}
				}
				if (list.Count != ((HashSet<int>)(set)).Count)
				{
					break;
				}
				num = 0;
			}
			goto IL_001c;
		}

		[AsyncStateMachine(typeof(<FillMemoryCardMembers>d__43))]
		private unsafe static ETTask FillMemoryCardMembers(List<MemoryCardBriefData> memoryCards)
		{
			<FillMemoryCardMembers>d__43 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.memoryCards = memoryCards;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private static GrandSlamStageContent BuildGrandSlamStageContent(GrandSlamStageResult result)
		{
			int num = 2;
			int num9 = default;
			GrandSlamStageContent grandSlamStageContent = default;
			string text = default;
			bool flag = default;
			int num3 = default;
			int num8 = default;
			int num7 = default;
			while (true)
			{
				int num5;
				int num2;
				int num4;
				int num6;
				switch (num)
				{
				case 0:
					num5 = ExprUtility.Add((-2010637107), (2010937933));
					goto IL_028b;
				case 7:
				{
					int num10 = num9;
					DungeonPrepFlow.FillStageMetContent((DungeonPrepFlow.GrandSlamStageContent)(grandSlamStageContent), (SoloStageTexts), (string)(text), (num10));
					break;
				}
				case 11:
					num2 = 0;
					goto IL_027d;
				case 9:
					flag = (byte)num3 != 0;
					if (result != null)
					{
						num4 = (result.TeamLeaderMatches ? 1 : 0);
						goto IL_02a7;
					}
					num = 10;
					continue;
				case 6:
					text = ((cfg.ip_character.TbIPCharacter)(((Tables)(CfgManager.tables)).TbIPCharacter)).GetCharacterName(((int)result.SoloIP));
					num = ((result.Type == (EGrandSlamStageType)3) ? 0 : 4);
					continue;
				case 4:
					num5 = SoloStageTexts.MetLine4;
					goto IL_028b;
				case 5:
				{
					EGrandSlamStageType eGrandSlamStageType = (EGrandSlamStageType)num8;
					switch (eGrandSlamStageType - (1))
					{
					case EGrandSlamStageType.None:
					case EGrandSlamStageType.Team:
						num = 6;
						continue;
					case EGrandSlamStageType.Solo:
						num = 1;
						continue;
					}
					if (result != null)
					{
						num6 = (result.CardsSameLeader ? 1 : 0);
						goto IL_0299;
					}
					num = 3;
					continue;
				}
				case 8:
				{
					bool flag2 = (byte)num7 != 0;
					grandSlamStageContent.Header = DungeonPrepFlow.GetStageText((SoloStageTexts.NoneLine1), (string)(null));
					DungeonPrepFlow.AddStageLine((List<ConditionMetLineData>)(grandSlamStageContent.Conditions), (string)(DungeonPrepFlow.GetStageText((SoloStageTexts.NoneLine2), (string)(null))), (((byte)(1))) != 0, ((flag ? ((byte)1) : ((byte)0))) != 0);
					DungeonPrepFlow.AddStageLine((List<ConditionMetLineData>)(grandSlamStageContent.Conditions), (string)(DungeonPrepFlow.GetStageText((SoloStageTexts.NoneLine3), (string)(null))), (((byte)(1))) != 0, ((flag2 ? ((byte)1) : ((byte)0))) != 0);
					break;
				}
				case 10:
					num4 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_02a7;
				case 1:
				{
					string item = CultivationUtil.GetTeamNameConfig((result.TeamNameID)).Item1;
					DungeonPrepFlow.FillStageMetContent((DungeonPrepFlow.GrandSlamStageContent)(grandSlamStageContent), (TeamStageTexts), (string)(item), (TeamStageTexts.MetLine4));
					break;
				}
				case 3:
					num6 = 0;
					goto IL_0299;
				default:
					{
						grandSlamStageContent = new GrandSlamStageContent();
						if (result != null)
						{
							num2 = (int)result.Type;
							goto IL_027d;
						}
						num = 11;
						continue;
					}
					IL_028b:
					num9 = num5;
					num = 7;
					continue;
					IL_02a7:
					num7 = num4;
					num = 8;
					continue;
					IL_0299:
					num3 = num6;
					num = 9;
					continue;
					IL_027d:
					num8 = num2;
					num = 5;
					continue;
				}
				break;
			}
			return grandSlamStageContent;
		}

		private static void FillStageMetContent(GrandSlamStageContent content, GrandSlamStageTexts texts, string name, int footerID)
		{
			content.Header = DungeonPrepFlow.GetStageText((texts.MetLine1), (string)(name));
			DungeonPrepFlow.AddStageLine((List<ConditionMetLineData>)(content.Conditions), (string)(DungeonPrepFlow.GetStageText((texts.MetLine2), (string)(name))), (((byte)(1))) != 0, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
			DungeonPrepFlow.AddStageLine((List<ConditionMetLineData>)(content.Conditions), (string)(DungeonPrepFlow.GetStageText((texts.MetLine3), (string)(name))), (((byte)(1))) != 0, (((byte)(1))) != 0);
			content.Footer = DungeonPrepFlow.GetStageText((footerID), (string)(name));
		}

		private static string GetStageText(int textID, string name)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					return YIUIL10N.GetText((textID), (string)(name));
				case 2:
					return YIUIL10N.GetText((textID));
				}
				if (textID <= ExprUtility.Multiply((-1691519837), (0)))
				{
					return string.Empty;
				}
				num = ((name == null) ? 2 : 0);
			}
		}

		private static void AddStageLine(List<ConditionMetLineData> lines, string text, bool isCondition, bool isMet)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (string.IsNullOrEmpty(text))
					{
						return;
					}
					break;
				case 0:
					lines.Add(new ConditionMetLineData(text, isCondition, isMet));
					return;
				}
				num = 0;
			}
		}
	}
}
