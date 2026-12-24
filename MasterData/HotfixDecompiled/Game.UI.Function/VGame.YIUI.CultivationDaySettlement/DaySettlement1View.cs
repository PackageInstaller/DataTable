namespace VGame.YIUI.CultivationDaySettlement
{
	public sealed class DaySettlement1View : DaySettlement1ViewBase
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass20_0
		{
			public int statusID;

			internal bool <GetNewStatuses>b__0(CultivationCharacterStatusData x)
			{
				return x.ID == statusID;
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <MatchSettlementItems>d__14 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public DaySettlement1View <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				DaySettlement1View daySettlement1View = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 5 : 3);
					ETTask<YIUIAsyncMatchResult> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 5:
							eTTask = (ETTask<YIUIAsyncMatchResult>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0091;
						case 0:
							if (((ETTask<YIUIAsyncMatchResult>)(eTTask)).GetResult() != YIUIAsyncMatchResult.Committed)
							{
								break;
							}
							num2 = 1;
							continue;
						default:
							eTTask = ((ETTask<YIUIAsyncMatchResult>)(YIUIMatchUIElementHelper.MatchAsync((IReadOnlyList<DaySettlementData>)(daySettlement1View._allData), (PooledUIElementCollection<DaySettlementItem>)(daySettlement1View._settlementItems), (Action<DaySettlementData, DaySettlementItem, int>)(new Action<DaySettlementData, DaySettlementItem, int>(daySettlement1View.SetData)), (RectTransform)(((DaySettlement1ViewBase)(daySettlement1View)).u_ComLoopScrollDaySettlementRectTransform), (default)))).GetAwaiter();
							if (!((ETTask<YIUIAsyncMatchResult>)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_0091;
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 4:
							((DaySettlement1View)(daySettlement1View)).PlayItemsShow();
							break;
						case 1:
							{
								daySettlement1View._isItemsCommitted = (byte)(1) != 0;
								if (daySettlement1View._isItemsShowRequested)
								{
									num2 = 4;
									continue;
								}
								break;
							}
							IL_0091:
							num2 = 0;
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
		private struct <OnCloseTween>d__12 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public DaySettlement1View <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				DaySettlement1View daySettlement1View = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 2 : 3);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0050;
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_0050;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								IEnumerator<DaySettlementItem> enumerator = daySettlement1View._settlementItems.GetEnumerator();
								try
								{
									while (true)
									{
										IL_015b:
										num2 = 0;
										while (true)
										{
											switch (num2)
											{
											case 0:
												if (enumerator.MoveNext())
												{
													num2 = 1;
													continue;
												}
												goto end_IL_0123;
											}
											((DaySettlementItem)(enumerator.Current)).Hide();
											goto IL_015b;
											continue;
											end_IL_0123:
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
										if (num < 0)
										{
											enumerator?.Dispose();
										}
										break;
									}
								}
								break;
							}
							IL_0050:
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
		private struct <OnOpen>d__13 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public DaySettlement1View <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				DaySettlement1View daySettlement1View = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num == 0) ? 1 : 3);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0075;
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_0075;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								daySettlement1View._allData.Clear();
								CultivationScheduleComponent cultivationScheduleComponent = ((CultivationComponent)(daySettlement1View._cultivationComp)).ScheduleComp();
								CultivationDaySettlementStepResultData cultivationDaySettlementStepResultData = ((CultivationScheduleComponent)(cultivationScheduleComponent)).GetDaySettlementOriginResult();
								CultivationDaySettlementStepResultData cultivationDaySettlementStepResultData2 = ((CultivationScheduleComponent)(cultivationScheduleComponent)).GetDaySettlementFinalResult();
								((DaySettlement1View)(daySettlement1View)).BuildCharacterResult((CultivationDaySettlementStepResultData)(cultivationDaySettlementStepResultData), (CultivationDaySettlementStepResultData)(cultivationDaySettlementStepResultData2));
								((DaySettlement1View)(daySettlement1View)).BuildTeamResult((CultivationDaySettlementStepResultData)(cultivationDaySettlementStepResultData), (CultivationDaySettlementStepResultData)(cultivationDaySettlementStepResultData2));
								daySettlement1View._isItemsCommitted = (byte)(0) != 0;
								daySettlement1View._isItemsShowRequested = (byte)(0) != 0;
								((ETTask)(((DaySettlement1View)(daySettlement1View)).MatchSettlementItems())).Coroutine();
								flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
								break;
							}
							IL_0075:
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
		private struct <OnOpenTween>d__11 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public DaySettlement1View <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				DaySettlement1View daySettlement1View = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 4 : 3);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							((DaySettlement1View)(daySettlement1View)).PlayItemsShow();
							goto end_IL_0034;
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							break;
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							break;
						case 2:
							((ETTask)(eTTask)).GetResult();
							((ETTask)(((DaySettlement1View)(daySettlement1View)).<>n__0())).Coroutine();
							daySettlement1View._isItemsShowRequested = (byte)(1) != 0;
							if (daySettlement1View._isItemsCommitted)
							{
								num2 = 0;
								continue;
							}
							goto end_IL_0034;
						case 1:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						}
						num2 = 2;
						continue;
						end_IL_0034:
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
		private struct <WaitItemsEntranceAsync>d__16 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public DaySettlement1View <>4__this;

			private VGame.Core.Pool.PooledObject<List<ETTask>> <__taskList>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				DaySettlement1View daySettlement1View = <>4__this;
				try
				{
					List<ETTask> list = default;
					if (num != 0)
					{
						switch (0)
						{
						}
						<__taskList>5__2 = VGame.Core.Pool.ListPool<ETTask>.Get(out list);
					}
					try
					{
						int num2 = ((num != 0) ? 2 : 5);
						int num3 = default;
						ETTask eTTask = default;
						while (true)
						{
							switch (num2)
							{
							case 4:
								list.Add(((DaySettlementItem)(((PooledUIElementCollection<DaySettlementItem>)(daySettlement1View._settlementItems))[(num3)])).WaitEntranceAsync());
								num3 += 1;
								goto IL_010d;
							case 0:
								eTTask = ((ETTask)(ETTaskHelper.WaitAll((List<ETTask>)(list)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 1;
									continue;
								}
								goto IL_0130;
							default:
								num3 = ExprUtility.Multiply((-1691519837), (0));
								goto IL_010d;
							case 5:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0130;
							case 6:
								num2 = ((num3 >= ((PooledUIElementCollection<DaySettlementItem>)(daySettlement1View._settlementItems)).Count) ? 0 : 4);
								continue;
							case 1:
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 3:
								{
									((ETTask)(eTTask)).GetResult();
									daySettlement1View._isEntrancePlaying = (byte)(0) != 0;
									((NewbieGuideComponent)(((Entity)(YIUIComponent.ClientScene)).NewbieGuideComp())).TryStartDayArrangementGuide((System.Action)(new System.Action(CultivationHudUnlockUtil.RefreshHudAfterGuide)));
									break;
								}
								IL_0130:
								num2 = 3;
								continue;
								IL_010d:
								num2 = 6;
								continue;
							}
							break;
						}
					}
					finally
					{
						int num2 = 1;
						while (true)
						{
							switch (num2)
							{
							case 0:
								((IDisposable)<__taskList>5__2/*cast due to constrained. prefix*/).Dispose();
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
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception ex2 = ex;
					<>1__state = -2;
					<__taskList>5__2 = default;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<__taskList>5__2 = default;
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

		private List<DaySettlementData> _allData = new List<DaySettlementData>();

		private PooledUIElementCollection<DaySettlementItem> _settlementItems;

		private CultivationComponent _cultivationComp;

		private bool _isItemsCommitted;

		private bool _isItemsShowRequested;

		private bool _isEntrancePlaying;

		protected override void Initialize()
		{
			_cultivationComp = ((Entity)(YIUIComponent.ClientScene)).CultivationComp();
			_settlementItems = ((YIUIAsyncObjectPoolManager)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).AsyncPoolMgr)).CreateCollection<DaySettlementItem>((UIBase)(this));
		}

		protected override void Start()
		{
		}

		protected override void OnEnable()
		{
		}

		protected override void OnDisable()
		{
		}

		protected override void OnDestroy()
		{
		}

		[AsyncStateMachine(typeof(<OnOpenTween>d__11))]
		protected unsafe override ETTask OnOpenTween()
		{
			<OnOpenTween>d__11 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnCloseTween>d__12))]
		protected unsafe override ETTask OnCloseTween()
		{
			<OnCloseTween>d__12 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnOpen>d__13))]
		protected unsafe override ETTask<bool> OnOpen()
		{
			<OnOpen>d__13 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<MatchSettlementItems>d__14))]
		private unsafe ETTask MatchSettlementItems()
		{
			<MatchSettlementItems>d__14 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void PlayItemsShow()
		{
			int num = 3;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					((DaySettlementItem)(((PooledUIElementCollection<DaySettlementItem>)(_settlementItems))[(num2)])).Show((num2 + ExprUtility.Xor((-2097817526), (-2097817525))));
					num2 += 1;
					goto IL_008e;
				default:
					_isEntrancePlaying = (byte)(1) != 0;
					num2 = 0;
					goto IL_008e;
				case 1:
					num = ((num2 >= ((PooledUIElementCollection<DaySettlementItem>)(_settlementItems)).Count) ? 0 : 2);
					break;
				case 0:
					{
						((ETTask)(((DaySettlement1View)(this)).WaitItemsEntranceAsync())).Coroutine();
						return;
					}
					IL_008e:
					num = 1;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<WaitItemsEntranceAsync>d__16))]
		private unsafe ETTask WaitItemsEntranceAsync()
		{
			<WaitItemsEntranceAsync>d__16 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void SetData(DaySettlementData data, DaySettlementItem item, int idx)
		{
			((DaySettlementItem)(item)).UpdateData((DaySettlementData)(data));
		}

		private void BuildCharacterResult(CultivationDaySettlementStepResultData originResult, CultivationDaySettlementStepResultData finalResult)
		{
			if (originResult == null || finalResult == null)
			{
				return;
			}
			switch (0)
			{
			default:
			{
				using IEnumerator<CultivationCharacterData> enumerator = ((CultivationScriptComponent)(((CultivationComponent)(_cultivationComp)).ScriptComp())).GetDayCharacters().GetEnumerator();
				CultivationCharacterData current = default;
				CultivationDaySettlementCharacterResultData valueOrDefault = default;
				CultivationDaySettlementCharacterResultData valueOrDefault2 = default;
				while (true)
				{
					int num = 1;
					while (true)
					{
						switch (num)
						{
						case 0:
						{
							DaySettlementData daySettlementData = new DaySettlementData
							{
								storyCharacterId = current.StoryCharacterID,
								ip = current.IP,
								name = current.Name,
								liveId = ((CultivationCharacterData)(current)).GetScheduleID((cfg.Cultivation.ECharacterScheduleType)(2)),
								trainingId = ((CultivationCharacterData)(current)).GetScheduleID((cfg.Cultivation.ECharacterScheduleType)(4)),
								restId = ((CultivationCharacterData)(current)).GetScheduleID((cfg.Cultivation.ECharacterScheduleType)(8)),
								dateId = ((CultivationCharacterData)(current)).GetScheduleID((cfg.Cultivation.ECharacterScheduleType)(16)),
								pressureLimitBefore = current.PressureMax,
								pressureLimitAfter = current.PressureMax
							};
							Log.LogInfo((string)("[Cultivation] 养成白天结算填充角色 {0} 数据"), (cfg.ip_character.IPCharacterEnum)((int)current.IP));
							_allData.Add(daySettlementData);
							daySettlementData.pressureBefore = valueOrDefault.Pressure;
							daySettlementData.pressureAfter = valueOrDefault2.Pressure;
							daySettlementData.willpower = valueOrDefault2.Attributes.GetValueOrDefault(ExprUtility.Multiply((-1691519837), (0)));
							daySettlementData.logic = valueOrDefault2.Attributes.GetValueOrDefault(1);
							daySettlementData.perception = valueOrDefault2.Attributes.GetValueOrDefault(2);
							daySettlementData.willpowerGrowth = daySettlementData.willpower - valueOrDefault.Attributes.GetValueOrDefault(0);
							daySettlementData.logicGrowth = ExprUtility.Subtract((daySettlementData.logic), (valueOrDefault.Attributes.GetValueOrDefault(1)));
							daySettlementData.perceptionGrowth = ExprUtility.Subtract((daySettlementData.perception), (valueOrDefault.Attributes.GetValueOrDefault(2)));
							daySettlementData.liveGreatSuccess = valueOrDefault2.LiveGreatSuccess;
							daySettlementData.trainingGreatSuccess = valueOrDefault2.TrainingGreatSuccess;
							List<CultivationCharacterStatusData> newStatuses = ((DaySettlement1View)(this)).GetNewStatuses((CultivationCharacterData)(current), (List<CultivationCharacterStatusData>)(valueOrDefault.Statuses), (List<CultivationCharacterStatusData>)(valueOrDefault2.Statuses));
							daySettlementData.NewStatuses = newStatuses;
							daySettlementData.NewSkills = ((DaySettlement1View)(this)).GetNewSkills((cfg.ip_character.IPCharacterEnum)((int)current.IP), (daySettlementData.willpower - daySettlementData.willpowerGrowth), (daySettlementData.willpower));
							break;
						}
						case 1:
							if (!enumerator.MoveNext())
							{
								return;
							}
							num = 2;
							continue;
						default:
							current = enumerator.Current;
							valueOrDefault = originResult.CharacterResults.GetValueOrDefault((int)current.IP);
							valueOrDefault2 = finalResult.CharacterResults.GetValueOrDefault((int)current.IP);
							if (valueOrDefault != null && valueOrDefault2 != null)
							{
								num = 0;
								continue;
							}
							break;
						}
						break;
					}
				}
			}
			}
		}

		private unsafe List<CNumericSkill> GetNewSkills(cfg.ip_character.IPCharacterEnum ip, int originWillpower, int finalWillpower)
		{
			int num = 0;
			List<CNumericSkill> list3 = default;
			List<CNumericSkill> list = default;
			List<CNumericSkill> list2 = default;
			HashSet<int> hashSet = default;
			CNumericSkill current2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					list3 = new List<CNumericSkill>();
					if (finalWillpower <= originWillpower)
					{
						return list3;
					}
					break;
				case 1:
				{
					CultivationBattleComponent cultivationBattleComponent = ((CultivationComponent)(_cultivationComp)).BattleComp();
					VGame.Core.Pool.PooledObject<List<CNumericSkill>> pooledObject = VGame.Core.Pool.ListPool<CNumericSkill>.Get(out list);
					try
					{
						switch (0)
						{
						default:
						{
							VGame.Core.Pool.PooledObject<List<CNumericSkill>> pooledObject2 = VGame.Core.Pool.ListPool<CNumericSkill>.Get(out list2);
							try
							{
								switch (0)
								{
								default:
								{
									((CultivationBattleComponent)(cultivationBattleComponent)).GetCharacterUnlockedNumericSkills((cfg.ip_character.IPCharacterEnum)((int)ip), (originWillpower), (List<CNumericSkill>)(list));
									((CultivationBattleComponent)(cultivationBattleComponent)).GetCharacterUnlockedNumericSkills((cfg.ip_character.IPCharacterEnum)((int)ip), (finalWillpower), (List<CNumericSkill>)(list2));
									VGame.Core.Pool.PooledObject<HashSet<int>> pooledObject3 = VGame.Core.Pool.HashSetPool<int>.Get(out hashSet);
									try
									{
										switch (0)
										{
										default:
										{
											List<CNumericSkill>.Enumerator enumerator = list.GetEnumerator();
											try
											{
												while (true)
												{
													IL_0113:
													num = 1;
													while (true)
													{
														switch (num)
														{
														case 1:
															if (!enumerator.MoveNext())
															{
																goto end_IL_00f7;
															}
															num = 0;
															continue;
														}
														CNumericSkill current = enumerator.Current;
														((HashSet<int>)(hashSet)).Add((((CNumericSkill)(current)).Id));
														goto IL_0113;
														continue;
														end_IL_00f7:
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
												enumerator = list2.GetEnumerator();
												try
												{
													while (true)
													{
														IL_020a:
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
																goto end_IL_01a7;
															default:
																current2 = enumerator.Current;
																if (!((HashSet<int>)(hashSet)).Contains((((CNumericSkill)(current2)).Id)))
																{
																	num = 2;
																	continue;
																}
																break;
															case 2:
																list3.Add(current2);
																break;
															}
															goto IL_020a;
															continue;
															end_IL_01a7:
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
													_ => list3, 
												};
											}
										}
										}
									}
									finally
									{
										switch (0)
										{
										default:
											((IDisposable)pooledObject3/*cast due to constrained. prefix*/).Dispose();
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
				num = 1;
			}
		}

		private unsafe List<CultivationCharacterStatusData> GetNewStatuses(CultivationCharacterData character, List<CultivationCharacterStatusData> prevStatuses, List<CultivationCharacterStatusData> nextStatues)
		{
			switch (0)
			{
			default:
			{
				HashSet<int> hashSet = default;
				VGame.Core.Pool.PooledObject<HashSet<int>> pooledObject = VGame.Core.Pool.HashSetPool<int>.Get(out hashSet);
				try
				{
					switch (0)
					{
					default:
					{
						List<CultivationCharacterStatusData>.Enumerator enumerator = prevStatuses.GetEnumerator();
						try
						{
							while (true)
							{
								IL_0094:
								int num = 0;
								while (true)
								{
									switch (num)
									{
									case 0:
										if (!enumerator.MoveNext())
										{
											goto end_IL_0058;
										}
										num = 1;
										continue;
									}
									CultivationCharacterStatusData current = enumerator.Current;
									((HashSet<int>)(hashSet)).Add((current.ID));
									goto IL_0094;
									continue;
									end_IL_0058:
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
							List<CultivationCharacterStatusData> list = new List<CultivationCharacterStatusData>();
							List<int> list2 = new List<int>();
							enumerator = nextStatues.GetEnumerator();
							try
							{
								CultivationCharacterStatusData current2 = default;
								while (true)
								{
									IL_012b:
									int num = 0;
									while (true)
									{
										switch (num)
										{
										default:
											current2 = enumerator.Current;
											if (!((HashSet<int>)(hashSet)).Contains((current2.ID)))
											{
												num = 2;
												continue;
											}
											break;
										case 2:
											list2.Add(current2.ID);
											break;
										case 0:
											if (enumerator.MoveNext())
											{
												num = 1;
												continue;
											}
											goto end_IL_010d;
										}
										goto IL_012b;
										continue;
										end_IL_010d:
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
								List<int>.Enumerator enumerator2 = list2.GetEnumerator();
								try
								{
									CultivationCharacterStatusData cultivationCharacterStatusData = default;
									<>c__DisplayClass20_0 obj = default;
									while (true)
									{
										IL_0210:
										int num = 1;
										while (true)
										{
											switch (num)
											{
											case 1:
												if (enumerator2.MoveNext())
												{
													num = 0;
													continue;
												}
												goto end_IL_01d3;
											case 2:
												if (cultivationCharacterStatusData.IsStatusVisible)
												{
													num = 3;
													continue;
												}
												break;
											default:
												obj = new <>c__DisplayClass20_0();
												obj.statusID = enumerator2.Current;
												cultivationCharacterStatusData = ((CultivationCharacterData)(character)).GetStatus((Func<CultivationCharacterStatusData, bool>)(new Func<CultivationCharacterStatusData, bool>(obj.<GetNewStatuses>b__0)));
												num = ((cultivationCharacterStatusData == null) ? 4 : 2);
												continue;
											case 3:
												list.Add(cultivationCharacterStatusData);
												break;
											case 4:
												Log.LogError((string)("[DaySettlement] 结算中有但未在角色身上找到状态 {0}"), (obj.statusID));
												break;
											}
											goto IL_0210;
											continue;
											end_IL_01d3:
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
								return 0 switch
								{
									_ => list, 
								};
							}
							}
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

		private void BuildTeamResult(CultivationDaySettlementStepResultData originResult, CultivationDaySettlementStepResultData finalResult)
		{
			if (originResult != null && finalResult != null)
			{
				switch (0)
				{
				}
				YIUI_CultivationDaySettlementComponent yIUI_CultivationDaySettlementComponent = ((YIUIComponent)(YIUIComponent.Instance)).GetUIComponent<YIUI_CultivationDaySettlementComponent>();
				yIUI_CultivationDaySettlementComponent.originalFans = originResult.Fans;
				yIUI_CultivationDaySettlementComponent.originalPt = originResult.Points;
				yIUI_CultivationDaySettlementComponent.fansFinal = finalResult.Fans;
				yIUI_CultivationDaySettlementComponent.ptFinal = finalResult.Points;
				yIUI_CultivationDaySettlementComponent.fansGrowth = ExprUtility.Subtract((finalResult.Fans), (originResult.Fans));
				yIUI_CultivationDaySettlementComponent.ptGrowth = finalResult.Points - originResult.Points;
				yIUI_CultivationDaySettlementComponent.reflectionCards = finalResult.NewCards;
				((DaySettlement1View)(this)).BuildCellCntResult((YIUI_CultivationDaySettlementComponent)(yIUI_CultivationDaySettlementComponent), (CultivationDaySettlementStepResultData)(originResult), (CultivationDaySettlementStepResultData)(finalResult));
				CultivationBattleComponent cultivationBattleComponent = ((CultivationComponent)(_cultivationComp)).BattleComp();
				yIUI_CultivationDaySettlementComponent.originStars = ((CultivationBattleComponent)(cultivationBattleComponent)).GetCoreBoxStarsForSettlement((CultivationDaySettlementStepResultData)(originResult));
				yIUI_CultivationDaySettlementComponent.finalStars = ((CultivationBattleComponent)(cultivationBattleComponent)).GetCoreBoxStarsForSettlement((CultivationDaySettlementStepResultData)(finalResult));
			}
		}

		private void BuildCellCntResult(YIUI_CultivationDaySettlementComponent uiComp, CultivationDaySettlementStepResultData originResult, CultivationDaySettlementStepResultData finalResult)
		{
			switch (0)
			{
			}
			DungeonComponent dungeonComponent = ((Entity)(YIUIComponent.ClientScene)).DungeonComp();
			int num = ExprUtility.Multiply((-1691519837), (0));
			int num2 = 0;
			using (IEnumerator<CultivationCharacterData> enumerator = ((CultivationScriptComponent)(((CultivationComponent)(_cultivationComp)).ScriptComp())).GetCharacters((Func<CultivationCharacterData, bool>)(null)).GetEnumerator())
			{
				CultivationDaySettlementCharacterResultData valueOrDefault2 = default;
				CultivationCharacterData current = default;
				int num4 = default;
				CultivationDaySettlementCharacterResultData valueOrDefault = default;
				while (true)
				{
					IL_019a:
					int num3 = 1;
					while (true)
					{
						switch (num3)
						{
						case 3:
							valueOrDefault2 = finalResult.CharacterResults.GetValueOrDefault((int)current.IP);
							num3 = ((valueOrDefault2 == null) ? 0 : 5);
							continue;
						case 5:
							num2 = ExprUtility.Add((num2), (valueOrDefault2.Attributes.GetValueOrDefault(2)));
							break;
						case 1:
							if (!enumerator.MoveNext())
							{
								goto end_IL_007c;
							}
							num3 = 6;
							continue;
						default:
							current = enumerator.Current;
							num4 = ((DungeonComponent)(dungeonComponent)).GetCharacterAttribute((cfg.ip_character.IPCharacterEnum)((int)current.IP), (cfg.Cultivation.EAttributeType)(2), (((byte)(1))) != 0);
							valueOrDefault = originResult.CharacterResults.GetValueOrDefault((int)current.IP);
							num3 = ((valueOrDefault != null) ? 2 : 4);
							continue;
						case 0:
							num2 += num4;
							break;
						case 4:
							num += num4;
							goto IL_018c;
						case 2:
							{
								num = ExprUtility.Add((num), (valueOrDefault.Attributes.GetValueOrDefault(2)));
								goto IL_018c;
							}
							IL_018c:
							num3 = 3;
							continue;
						}
						goto IL_019a;
						continue;
						end_IL_007c:
						break;
					}
					break;
				}
			}
			switch (0)
			{
			}
			CultivationBattleComponent cultivationBattleComponent = ((CultivationComponent)(_cultivationComp)).BattleComp();
			uiComp.originCellCnt = ((CultivationBattleComponent)(cultivationBattleComponent)).GetCurrentCoreBoxMaxCellCnt((num));
			uiComp.finalCellCnt = ((CultivationBattleComponent)(cultivationBattleComponent)).GetCurrentCoreBoxMaxCellCnt((num2));
		}

		protected override void OnEventNextPageAction()
		{
			int num = 5;
			YIUI_CultivationDaySettlementComponent yIUI_CultivationDaySettlementComponent = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (yIUI_CultivationDaySettlementComponent.ptGrowth <= 0)
					{
						num = 3;
						break;
					}
					goto IL_0133;
				case 4:
					num = ((yIUI_CultivationDaySettlementComponent.reflectionCards.Count <= 0) ? 7 : 2);
					break;
				case 1:
					yIUI_CultivationDaySettlementComponent = ((YIUIComponent)(YIUIComponent.Instance)).GetUIComponent<YIUI_CultivationDaySettlementComponent>();
					if (yIUI_CultivationDaySettlementComponent.fansGrowth <= 0)
					{
						num = 0;
						break;
					}
					goto IL_0133;
				default:
					if (_isEntrancePlaying)
					{
						return;
					}
					num = 1;
					break;
				case 8:
					((ETTask<DaySettlement2View>)(((BaseView)(this)).OpenViewAsync<DaySettlement2View>())).Coroutine();
					return;
				case 6:
					if (yIUI_CultivationDaySettlementComponent.finalStars == yIUI_CultivationDaySettlementComponent.originStars)
					{
						num = 4;
						break;
					}
					goto IL_0133;
				case 3:
					if (yIUI_CultivationDaySettlementComponent.finalCellCnt <= yIUI_CultivationDaySettlementComponent.originCellCnt)
					{
						num = 6;
						break;
					}
					goto IL_0133;
				case 2:
					((ETTask<DaySettlement3View>)(((BaseView)(this)).OpenViewAsync<DaySettlement3View>())).Coroutine();
					return;
				case 7:
					{
						((CultivationComponent)(((Entity)(YIUIComponent.ClientScene)).CultivationComp())).TransferToNextStage((cfg.Cultivation.EScheduleStageType)(60));
						return;
					}
					IL_0133:
					num = 8;
					break;
				}
			}
		}
	}
}
