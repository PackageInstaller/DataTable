namespace VGame.YIUI.PVPBattleRecord
{
	[PanelEvent]
	public sealed class PVPBattleRecordPanel : PVPBattleRecordPanelBase
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnCloseTween>d__12 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public PVPBattleRecordPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				PVPBattleRecordPanel pVPBattleRecordPanel = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 1 : 0);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 7:
							pVPBattleRecordPanel._switchHide = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							eTTask = ((ETTask)(((UIBase)(pVPBattleRecordPanel)).PlayAnimation((string)("UI_PVPBattleRecordPanel_Switch_Hide"), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (0), (((byte)(1))) != 0, (ExprUtility.Multiply((-1691519837), (0))), (1913848805)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 5;
								continue;
							}
							goto IL_0181;
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0260;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0181;
						default:
							num2 = ((num != ExprUtility.Xor((-2097817526), (-2097817525))) ? 8 : 2);
							continue;
						case 6:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 5:
							num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 8:
							num2 = (pVPBattleRecordPanel._switchHide ? 7 : 9);
							continue;
						case 9:
							eTTask = ((ETTask)(((PVPBattleRecordPanel)(pVPBattleRecordPanel)).<>n__0())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 6;
								continue;
							}
							goto IL_0260;
						case 3:
							((ETTask)(eTTask)).GetResult();
							break;
						case 4:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0260:
							num2 = 3;
							continue;
							IL_0181:
							num2 = 4;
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
		private struct <OnOpen>d__11 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public PVPBattleRecordPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				PVPBattleRecordPanel pVPBattleRecordPanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 2 : 3);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00e0;
						default:
							eTTask = ((ETTask)(((PVPBattleRecordPanel)(pVPBattleRecordPanel)).RefreshRecordList())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_00e0;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								flag = (byte)(1) != 0;
								break;
							}
							IL_00e0:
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
		private struct <RefreshRecordList>d__16 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public PVPBattleRecordPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				PVPBattleRecordPanel pVPBattleRecordPanel = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 1 : 4);
					ETTask<bool> eTTask2 = default;
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 8:
							num = (<>1__state = 0);
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
							return;
						case 5:
							((PVPBattleRecordPanel)(pVPBattleRecordPanel)).PresentList((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
							goto IL_00e2;
						case 3:
							if (((ETTask<bool>)(eTTask2)).GetResult())
							{
								num2 = 5;
								continue;
							}
							goto IL_00e2;
						default:
							num2 = ((num == (1)) ? 2 : 6);
							continue;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_009d;
						case 4:
							eTTask2 = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00ee;
						case 9:
							pVPBattleRecordPanel.Comp.Loading = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							eTTask = ((ETTask)(((PVPBattleRecordPanel)(pVPBattleRecordPanel)).TryLoadMore())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_009d;
						case 6:
							pVPBattleRecordPanel.Comp.Loading = (byte)(1) != 0;
							pVPBattleRecordPanel.Comp.NoMore = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							eTTask2 = ((ETTask<bool>)(((YIUI_PVPBattleRecordComponent)(pVPBattleRecordPanel.Comp)).LoadPage((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask2)).IsCompleted)
							{
								num2 = 8;
								continue;
							}
							goto IL_00ee;
						case 0:
							num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 7:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_00ee:
							num2 = 3;
							continue;
							IL_009d:
							num2 = 7;
							continue;
							IL_00e2:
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
		private struct <TryLoadMore>d__17 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public PVPBattleRecordPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				PVPBattleRecordPanel pVPBattleRecordPanel = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 1 : 7);
					ETTask<bool> eTTask2 = default;
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 7:
							eTTask2 = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00a9;
						case 12:
							pVPBattleRecordPanel.Comp.Loading = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							if (!pVPBattleRecordPanel.Comp.NoMore)
							{
								num2 = 6;
								continue;
							}
							break;
						case 11:
							if (((ETTask<bool>)(eTTask2)).GetResult())
							{
								num2 = 14;
								continue;
							}
							goto IL_0271;
						case 5:
							num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 15:
							if (!pVPBattleRecordPanel.Comp.Loading)
							{
								num2 = 13;
								continue;
							}
							break;
						case 4:
							if (pVPBattleRecordPanel.Comp.RecordList.Count != 0)
							{
								num2 = 3;
								continue;
							}
							break;
						case 3:
							if (((PVPBattleRecordPanel)(pVPBattleRecordPanel)).IsNearBottom())
							{
								num2 = 10;
								continue;
							}
							break;
						case 6:
							if (((PVPBattleRecordPanel)(pVPBattleRecordPanel)).IsNearBottom())
							{
								num2 = 2;
								continue;
							}
							break;
						case 10:
							pVPBattleRecordPanel.Comp.Loading = (byte)(1) != 0;
							eTTask2 = ((ETTask<bool>)(((YIUI_PVPBattleRecordComponent)(pVPBattleRecordPanel.Comp)).LoadPage((((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask2)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_00a9;
						case 13:
							if (pVPBattleRecordPanel.Comp.NoMore)
							{
								break;
							}
							num2 = 4;
							continue;
						case 14:
							((PVPBattleRecordPanel)(pVPBattleRecordPanel)).PresentList((((byte)(0))) != 0);
							goto IL_0271;
						case 2:
							eTTask = ((ETTask)(((PVPBattleRecordPanel)(pVPBattleRecordPanel)).TryLoadMore())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 5;
								continue;
							}
							goto IL_0080;
						case 8:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0080;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
							return;
						default:
							num2 = ((num == (1)) ? 8 : 15);
							continue;
						case 9:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_00a9:
							num2 = 11;
							continue;
							IL_0080:
							num2 = 9;
							continue;
							IL_0271:
							num2 = 12;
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

		private const float NearBottom = 0.05f;

		private const string SwitchHideAnim = "UI_PVPBattleRecordPanel_Switch_Hide";

		private const string TextNoRecord = "暂无记录";

		private YIUILoopScroll<RecordCellData, Item_RecordList_Cell> _loopScroll;

		private bool _switchHide;

		public YIUI_PVPBattleRecordComponent Comp;

		protected override void Initialize()
		{
			Comp = ((YIUIComponent)(YIUIComponent.Instance)).GetUIComponent<YIUI_PVPBattleRecordComponent>();
			_loopScroll = new YIUILoopScroll<RecordCellData, Item_RecordList_Cell>(((PVPBattleRecordPanelBase)(this)).u_ComLoopScrollVerticalLoopVerticalScrollRect, ItemRenderer);
			((UnityEvent<Vector2>)(((UnityEngine.UI.YIUILoopScrollRect.LoopScrollRectBase)(((PVPBattleRecordPanelBase)(this)).u_ComLoopScrollVerticalLoopVerticalScrollRect)).onValueChanged)).AddListener((UnityAction<Vector2>)(new UnityAction<Vector2>(OnRecordListScroll)));
			((TMP_Text)(((PVPBattleRecordPanelBase)(this)).u_ComTxt_TitleTextMeshProUGUI)).SetText((string)(Lang.GetText((302138), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0)), (((byte)(1))) != 0);
			((TMP_Text)(((PVPBattleRecordPanelBase)(this)).u_ComTxt_SubTitleTextMeshProUGUI)).SetText((string)(Lang.GetText((302139), (((byte)(0))) != 0)), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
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
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					((UnityEvent<Vector2>)(((UnityEngine.UI.YIUILoopScrollRect.LoopScrollRectBase)(((PVPBattleRecordPanelBase)(this)).u_ComLoopScrollVerticalLoopVerticalScrollRect)).onValueChanged)).RemoveListener((UnityAction<Vector2>)(new UnityAction<Vector2>(OnRecordListScroll)));
					return;
				}
				if ((UnityEngine.Object)(((PVPBattleRecordPanelBase)(this)).u_ComLoopScrollVerticalLoopVerticalScrollRect) != (UnityEngine.Object)(null))
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		[AsyncStateMachine(typeof(<OnOpen>d__11))]
		protected unsafe override ETTask<bool> OnOpen()
		{
			<OnOpen>d__11 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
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

		public void MarkSwitchToDetail()
		{
			_switchHide = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
		}

		private void ItemRenderer(int index, RecordCellData data, Item_RecordList_Cell item, bool select)
		{
			((Item_RecordList_Cell)(item)).SetData((data));
		}

		private void OnRecordListScroll(Vector2 pos)
		{
			((ETTask)(((PVPBattleRecordPanel)(this)).TryLoadMore())).Coroutine();
		}

		[AsyncStateMachine(typeof(<RefreshRecordList>d__16))]
		private unsafe ETTask RefreshRecordList()
		{
			<RefreshRecordList>d__16 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<TryLoadMore>d__17))]
		private unsafe ETTask TryLoadMore()
		{
			<TryLoadMore>d__17 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void PresentList(bool isFirst)
		{
			int num = 0;
			List<RecordCellData> recordList = default;
			while (true)
			{
				switch (num)
				{
				default:
					recordList = Comp.RecordList;
					num = (isFirst ? 4 : 2);
					break;
				case 2:
					((YIUILoopScroll<RecordCellData, Item_RecordList_Cell>)(_loopScroll)).UpdateDataOnly((IList<RecordCellData>)(recordList));
					((YIUILoopScroll<RecordCellData, Item_RecordList_Cell>)(_loopScroll)).RefreshCells();
					goto IL_0033;
				case 4:
					((YIUILoopScroll<RecordCellData, Item_RecordList_Cell>)(_loopScroll)).SetDataRefresh((IList<RecordCellData>)(recordList));
					if (recordList.Count > 0)
					{
						num = 3;
						break;
					}
					goto IL_0033;
				case 3:
					((ETTask)(((YIUILoopScroll<RecordCellData, Item_RecordList_Cell>)(_loopScroll)).PlayElementAnimEvent((UIAnimationAdapter.UIAnimEvent)(0), (((byte)(0))) != 0))).Coroutine();
					goto IL_0033;
				case 1:
					{
						((PVPBattleRecordPanel)(this)).ApplyEmptyState((((recordList.Count == ExprUtility.Multiply((-1691519837), (0))) ? ((byte)1) : ((byte)0))) != 0);
						return;
					}
					IL_0033:
					num = 1;
					break;
				}
			}
		}

		private bool IsNearBottom()
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)(1) != 0;
				case 1:
					return ((((YIUILoopScroll<RecordCellData, Item_RecordList_Cell>)(_loopScroll)).ItemEnd < Comp.RecordList.Count) ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));
				}
				num = ((((UnityEngine.UI.YIUILoopScrollRect.LoopScrollRectBase)(((PVPBattleRecordPanelBase)(this)).u_ComLoopScrollVerticalLoopVerticalScrollRect)).verticalNormalizedPosition <= 1555229842) ? 0 : 1);
			}
		}

		private void ApplyEmptyState(bool isEmpty)
		{
			int num = 3;
			Item_EmptyState item_EmptyState3 = default;
			Item_EmptyState item_EmptyState = default;
			int num2 = default;
			while (true)
			{
				Item_EmptyState item_EmptyState2;
				int num3;
				switch (num)
				{
				case 0:
					item_EmptyState2 = item_EmptyState3;
					num3 = 0;
					goto IL_007e;
				case 1:
					item_EmptyState2 = item_EmptyState3;
					num3 = 1;
					goto IL_007e;
				case 2:
					{
						((Item_EmptyState)(item_EmptyState)).SetEmptyState((EmptyStateType)(num2), (EmptyColorType)(0));
						((GameObject)(((UnityEngine.Component)(((PVPBattleRecordPanelBase)(this)).u_ComLoopScrollVerticalLoopVerticalScrollRect)).gameObject)).SetActive(((((isEmpty ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0))) ? ((byte)1) : ((byte)0))) != 0);
						return;
					}
					IL_007e:
					num2 = num3;
					item_EmptyState = item_EmptyState2;
					num = 2;
					continue;
				}
				((Item_EmptyState)(((PVPBattleRecordPanelBase)(this)).u_UIItem_EmptyState)).SetEmptyText((string)("暂无记录"));
				Item_EmptyState item_EmptyState4 = ((PVPBattleRecordPanelBase)(this)).u_UIItem_EmptyState;
				if (!isEmpty)
				{
					item_EmptyState3 = item_EmptyState4;
					num = 1;
				}
				else
				{
					item_EmptyState3 = item_EmptyState4;
					num = 0;
				}
			}
		}
	}
}
