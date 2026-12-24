namespace VGame.YIUI.CultivationDaySettlement
{
	public sealed class DaySettlement2View : DaySettlement2ViewBase
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnCloseTween>d__9 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public DaySettlement2View <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				DaySettlement2View daySettlement2View = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 1 : 6);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 6:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00fc;
						case 5:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 0:
							((ETTask)(eTTask)).GetResult();
							eTTask = ((ETTask)(((DaySettlement2View)(daySettlement2View)).<>n__1())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 5;
								continue;
							}
							goto IL_0108;
						case 7:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0108;
						default:
							num2 = ((num != (1)) ? 2 : 7);
							continue;
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							eTTask = ((ETTask)(((YIUILoopScroll<DaySettlementTeamItemData, DaySettlementTeamItem>)(daySettlement2View._teamLoop)).PlayElementAnimEvent((UIAnimationAdapter.UIAnimEvent)(1), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_00fc;
						case 4:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0108:
							num2 = 4;
							continue;
							IL_00fc:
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
		private struct <OnOpen>d__4 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public DaySettlement2View <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				DaySettlement2View daySettlement2View = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num == 0) ? 2 : 3);
					ETTask eTTask = default;
					YIUI_CultivationDaySettlementComponent yIUI_CultivationDaySettlementComponent = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							((ETTask)(eTTask)).GetResult();
							yIUI_CultivationDaySettlementComponent = ((YIUIComponent)(YIUIComponent.Instance)).GetUIComponent<YIUI_CultivationDaySettlementComponent>();
							num2 = ((yIUI_CultivationDaySettlementComponent == null) ? 4 : 5);
							continue;
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_0121;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0121;
						case 4:
							Log.Error((string)("[CultivationDaySettlement][DaySettlement2View] 结算UI组件为空"));
							flag = (byte)(0) != 0;
							break;
						case 5:
							{
								((DaySettlement2View)(daySettlement2View)).BuildTeamDatas((YIUI_CultivationDaySettlementComponent)(yIUI_CultivationDaySettlementComponent));
								((YIUILoopScroll<DaySettlementTeamItemData, DaySettlementTeamItem>)(daySettlement2View._teamLoop)).SetDataRefresh((IList<DaySettlementTeamItemData>)(daySettlement2View._teamDatas));
								flag = (byte)(1) != 0;
								break;
							}
							IL_0121:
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
		private struct <OnOpenTween>d__8 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public DaySettlement2View <>4__this;

			private VGame.Core.Pool.PooledObject<List<ETTask>> <__taskList>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				DaySettlement2View daySettlement2View = <>4__this;
				try
				{
					List<ETTask> list = default;
					if (num != 0)
					{
						switch (0)
						{
						}
						((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30089), (HashSet<ulong>)(null), ((ulong)ExprUtility.Multiply((-1691519837), (0))), (((byte)(0))) != 0, (GameObject)(null), (-1));
						<__taskList>5__2 = VGame.Core.Pool.ListPool<ETTask>.Get(out list);
					}
					try
					{
						int num2 = ((num == 0) ? 2 : 1);
						ETTask eTTask = default;
						while (true)
						{
							switch (num2)
							{
							default:
								list.Add(((DaySettlement2View)(daySettlement2View)).<>n__0());
								list.Add(((YIUILoopScroll<DaySettlementTeamItemData, DaySettlementTeamItem>)(daySettlement2View._teamLoop)).PlayElementAnimEvent((UIAnimationAdapter.UIAnimEvent)(0), (((byte)(0))) != 0));
								eTTask = ((ETTask)(ETTaskHelper.WaitAll((List<ETTask>)(list)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 0;
									continue;
								}
								goto IL_012e;
							case 0:
								num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 2:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_012e;
							case 3:
								{
									((ETTask)(eTTask)).GetResult();
									break;
								}
								IL_012e:
								num2 = 3;
								continue;
							}
							break;
						}
					}
					finally
					{
						int num2 = 0;
						while (true)
						{
							switch (num2)
							{
							default:
								if (num < 0)
								{
									goto IL_01f4;
								}
								break;
							case 1:
								((IDisposable)<__taskList>5__2/*cast due to constrained. prefix*/).Dispose();
								break;
							}
							break;
							IL_01f4:
							num2 = 1;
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

		private const int Play_ui_system_loading_schedule_account_teamdata = 30089;

		private YIUILoopScroll<DaySettlementTeamItemData, DaySettlementTeamItem> _teamLoop;

		private readonly List<DaySettlementTeamItemData> _teamDatas = new List<DaySettlementTeamItemData>();

		protected override void Initialize()
		{
			_teamLoop = new YIUILoopScroll<DaySettlementTeamItemData, DaySettlementTeamItem>(((DaySettlement2ViewBase)(this)).u_ComLoopScrollVerticalLoopVerticalScrollRect, RenderTeamItem);
		}

		[AsyncStateMachine(typeof(<OnOpen>d__4))]
		protected unsafe override ETTask<bool> OnOpen()
		{
			<OnOpen>d__4 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void BuildTeamDatas(YIUI_CultivationDaySettlementComponent uiComp)
		{
						goto __obf_state_991_default;
			__obf_state_991_1:
				_teamDatas.Add(new DaySettlementTeamItemData
				{
					type = (DaySettlementTeamItemBase.EIconAndName)2,
					originValue = uiComp.originCellCnt,
					growthValue = uiComp.finalCellCnt - uiComp.originCellCnt,
					finalValue = uiComp.finalCellCnt
				});
				return;
			__obf_state_991_3:
				if (uiComp.finalCellCnt > uiComp.originCellCnt)
				{
					goto __obf_state_991_1;
				}
				return;
			__obf_state_991_0:
				_teamDatas.Add(new DaySettlementTeamItemData
				{
					type = (DaySettlementTeamItemBase.EIconAndName)3,
					originValue = uiComp.originStars,
					growthValue = ExprUtility.Subtract((uiComp.finalStars), (uiComp.originStars)),
					finalValue = uiComp.finalStars
				});
				goto IL_0087;
			__obf_state_991_default:
				{
					_teamDatas.Clear();
					_teamDatas.Add(new DaySettlementTeamItemData
					{
						type = (DaySettlementTeamItemBase.EIconAndName)(0),
						originValue = uiComp.originalFans,
						growthValue = uiComp.fansGrowth,
						finalValue = uiComp.fansFinal
					});
					_teamDatas.Add(new DaySettlementTeamItemData
					{
						type = (DaySettlementTeamItemBase.EIconAndName)(1),
						originValue = uiComp.originalPt,
						growthValue = uiComp.ptGrowth,
						finalValue = uiComp.ptFinal
					});
					if (uiComp.finalStars != uiComp.originStars)
					{
						goto __obf_state_991_0;
					}
					goto IL_0087;
				}
			IL_0087:
				goto __obf_state_991_3;


		}

		private void AddTestTeamData(DaySettlementTeamItemBase.EIconAndName type, int originValue, int finalValue)
		{
			_teamDatas.Add(new DaySettlementTeamItemData
			{
				type = type,
				originValue = originValue,
				growthValue = finalValue - originValue,
				finalValue = finalValue
			});
		}

		private void RenderTeamItem(int index, DaySettlementTeamItemData data, DaySettlementTeamItem item, bool select)
		{
			((DaySettlementTeamItem)(item)).UpdateData((DaySettlementTeamItemData)(data));
		}

		[AsyncStateMachine(typeof(<OnOpenTween>d__8))]
		protected unsafe override ETTask OnOpenTween()
		{
			<OnOpenTween>d__8 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnCloseTween>d__9))]
		protected unsafe override ETTask OnCloseTween()
		{
			<OnCloseTween>d__9 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void OnEventCloseAction()
		{
			YIUI_CultivationDaySettlementComponent yIUI_CultivationDaySettlementComponent = default;
						goto __obf_state_992_default;
			__obf_state_992_default:
				yIUI_CultivationDaySettlementComponent = ((YIUIComponent)(YIUIComponent.Instance)).GetUIComponent<YIUI_CultivationDaySettlementComponent>();
				if (yIUI_CultivationDaySettlementComponent != null)
				{
					goto __obf_state_992_0;
				}
				goto IL_007c;
			__obf_state_992_2:
				((CultivationComponent)(((Entity)(YIUIComponent.ClientScene)).CultivationComp())).TransferToNextStage((cfg.Cultivation.EScheduleStageType)(60));
				return;
			__obf_state_992_0:
				if (yIUI_CultivationDaySettlementComponent.reflectionCards.Count > 0)
				{
					goto __obf_state_992_3;
				}
				goto IL_007c;
			__obf_state_992_3:
				{
					((ETTask<DaySettlement3View>)(((BaseView)(this)).OpenViewAsync<DaySettlement3View>())).Coroutine();
					return;
				}
			IL_007c:
				goto __obf_state_992_2;


		}
	}
}
