namespace VGame.YIUI.CultivationPromotionResult
{
	[PanelEvent]
	public sealed class CultivationPromotionResultPanel : CultivationPromotionResultPanelBase, IYIUIOpen<BattleSettlementData>, IYIUIOpen
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <MatchScoreMatchRecords>d__27 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CultivationPromotionResultPanel <>4__this;

			private int <serial>5__2;

			private RectTransform <parent>5__3;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivationPromotionResultPanel cultivationPromotionResultPanel = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 2 : 1);
					IReadOnlyList<ScoreMatchRecordData> readOnlyList = default;
					YIUIAsyncMatchResult yIUIAsyncMatchResult = default;
					ETTask<YIUIAsyncMatchResult> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)(<parent>5__3));
							goto IL_008a;
						default:
							<serial>5__2 = (cultivationPromotionResultPanel._recordMatchSerial += 1);
							cultivationPromotionResultPanel._isRecordMatching = (byte)(1) != 0;
							readOnlyList = cultivationPromotionResultPanel._data.RecordList;
							if (readOnlyList == null)
							{
								readOnlyList = Array.Empty<ScoreMatchRecordData>();
							}
							num2 = 5;
							continue;
						case 8:
							yIUIAsyncMatchResult = ((ETTask<YIUIAsyncMatchResult>)(eTTask)).GetResult();
							if (<serial>5__2 != cultivationPromotionResultPanel._recordMatchSerial)
							{
								break;
							}
							num2 = 3;
							continue;
						case 7:
							if ((UnityEngine.Object)(<parent>5__3) != (UnityEngine.Object)(null))
							{
								num2 = 0;
								continue;
							}
							goto IL_008a;
						case 5:
							<parent>5__3 = ((CultivationPromotionResultPanelBase)(cultivationPromotionResultPanel)).u_ComItemListYIUIMatchUIElementSlot.rectTransform;
							eTTask = ((ETTask<YIUIAsyncMatchResult>)(YIUIMatchUIElementHelper.MatchAsync((IReadOnlyList<ScoreMatchRecordData>)(readOnlyList), (PooledUIElementCollection<Item_ScoreMatchRecord>)(cultivationPromotionResultPanel._scoreMatchRecordItems), (Action<ScoreMatchRecordData, Item_ScoreMatchRecord, int>)(new Action<ScoreMatchRecordData, Item_ScoreMatchRecord, int>(cultivationPromotionResultPanel.SetScoreMatchRecordDataAction)), (RectTransform)(<parent>5__3), (default)))).GetAwaiter();
							if (!((ETTask<YIUIAsyncMatchResult>)(eTTask)).IsCompleted)
							{
								num2 = 6;
								continue;
							}
							goto IL_01ab;
						case 3:
							cultivationPromotionResultPanel._isRecordMatching = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							if (yIUIAsyncMatchResult == YIUIAsyncMatchResult.Committed)
							{
								num2 = 7;
								continue;
							}
							goto IL_008a;
						case 1:
							eTTask = (ETTask<YIUIAsyncMatchResult>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01ab;
						case 6:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 4:
							{
								((CultivationPromotionResultPanel)(cultivationPromotionResultPanel)).NotifyRecordMatchWaiters();
								break;
							}
							IL_01ab:
							num2 = 8;
							continue;
							IL_008a:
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
					<parent>5__3 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				<parent>5__3 = null;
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
		private struct <OnEventCloseAction>d__21 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CultivationPromotionResultPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivationPromotionResultPanel cultivationPromotionResultPanel = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 3 : 2);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 10:
						{
							ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
							Scene clientScene = YIUIComponent.ClientScene;
							Evt_BattleSettlementEnd evt_BattleSettlementEnd = new Evt_BattleSettlementEnd
							{
								ViewData = cultivationPromotionResultPanel._viewData
							};
							TraceRt.ViewEnter((300153724));
							ETTask eTTask2 = ((ET.EventSystem)(eventSystem)).PublishAsync((Scene)(clientScene), (evt_BattleSettlementEnd));
							TraceRt.ViewExit();
							eTTask = ((ETTask)(eTTask2)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 8;
								continue;
							}
							goto IL_02bb;
						}
						case 7:
							((ETTask)(eTTask)).GetResult();
							break;
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0171;
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_02bb;
						case 4:
							if (!cultivationPromotionResultPanel._closing)
							{
								num2 = 6;
								continue;
							}
							break;
						default:
							num2 = ((num == (1)) ? 0 : 4);
							continue;
						case 5:
							eTTask = ((ETTask)(((BasePanel)(cultivationPromotionResultPanel)).CloseAsync((((byte)(1))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (EWindowCloseOption)(0)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 9;
								continue;
							}
							goto IL_0171;
						case 9:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 6:
							cultivationPromotionResultPanel._closing = (byte)(1) != 0;
							num2 = ((!cultivationPromotionResultPanel._viewData.IsPreview) ? 10 : 5);
							continue;
						case 8:
							num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0171:
							num2 = 7;
							continue;
							IL_02bb:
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
		private struct <OnOpen>d__14 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public CultivationPromotionResultPanel <>4__this;

			public BattleSettlementData viewData;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivationPromotionResultPanel cultivationPromotionResultPanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 2 : 0);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_0050;
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0050;
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								cultivationPromotionResultPanel._closing = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
								cultivationPromotionResultPanel._viewData = viewData;
								cultivationPromotionResultPanel._data = CultivationPromotionResultHelper.GetPromotionResultData((BattleSettleData)(viewData.SettleData));
								((CultivationPromotionResultPanel)(cultivationPromotionResultPanel)).UpdateView();
								flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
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
		private struct <OnOpen>d__15 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public CultivationPromotionResultPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivationPromotionResultPanel cultivationPromotionResultPanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num == 0) ? 3 : 1);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_00df;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00df;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								cultivationPromotionResultPanel._closing = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
								flag = (byte)(1) != 0;
								break;
							}
							IL_00df:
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
					((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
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
		private struct <OnOpenTween>d__16 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CultivationPromotionResultPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivationPromotionResultPanel cultivationPromotionResultPanel = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 3 : 1);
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
						default:
							eTTask = ((ETTask)(((CultivationPromotionResultPanel)(cultivationPromotionResultPanel)).PanelOpenAnim())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_00f5;
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00f5;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_00f5:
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
		private struct <PanelOpenAnim>d__17 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CultivationPromotionResultPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivationPromotionResultPanel cultivationPromotionResultPanel = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 6 : 1);
					ETTask eTTask = default;
					UIAnimationAdapter uIAnimationAdapter2 = default;
					UIAnimationAdapter uIAnimationAdapter3 = default;
					object obj = default;
					while (true)
					{
						UIAnimationAdapter uIAnimationAdapter;
						string text;
						switch (num2)
						{
						case 6:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_009c;
						case 3:
							uIAnimationAdapter = uIAnimationAdapter2;
							text = "UI_CultivationPromotionResultPanel_Show";
							goto IL_01ea;
						default:
						{
							((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((666216939 ^ 0x27B5DFE3), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)(0))) != 0, (GameObject)(null), (-1));
							UIAnimationAdapter uIAnimationAdapter4 = ((CultivationPromotionResultPanelBase)(cultivationPromotionResultPanel)).u_ComCultivationPromotionResultPanelUIAnimationAdapter;
							if (!cultivationPromotionResultPanel._data.IsPromotionPass)
							{
								uIAnimationAdapter2 = uIAnimationAdapter4;
								num2 = 4;
							}
							else
							{
								uIAnimationAdapter2 = uIAnimationAdapter4;
								num2 = 3;
							}
							continue;
						}
						case 5:
							eTTask = ((ETTask)(((UIAnimationAdapter)(uIAnimationAdapter3)).Play((string)(obj), (((byte)(1))) != 0, (0), (((byte)(0))) != 0, (0), (ETCancellationToken)(null), (1913848805), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_009c;
						case 2:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 4:
							uIAnimationAdapter = uIAnimationAdapter2;
							text = "UI_CultivationPromotionResultPanel_Failed_Show";
							goto IL_01ea;
						case 0:
							{
								((ETTask)(eTTask)).GetResult();
								((ETTask)(((UIAnimationAdapter)(((CultivationPromotionResultPanelBase)(cultivationPromotionResultPanel)).u_ComCultivationPromotionResultPanelUIAnimationAdapter)).Play((string)("UI_CultivationPromotionResultPanel_Loop"), (((byte)(0))) != 0, (0), (((byte)(0))) != 0, (ExprUtility.Multiply((-1691519837), (0))), (ETCancellationToken)(null), (1913848805), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).Coroutine();
								break;
							}
							IL_01ea:
							obj = text;
							uIAnimationAdapter3 = uIAnimationAdapter;
							num2 = 5;
							continue;
							IL_009c:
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
		private struct <PlayScoreMatchRecordAnim>d__18 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CultivationPromotionResultPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivationPromotionResultPanel cultivationPromotionResultPanel = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 6 : 0);
					ETTask eTTask2 = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							if (cultivationPromotionResultPanel._isDestroyed)
							{
								break;
							}
							num2 = 4;
							continue;
						case 3:
							if (cultivationPromotionResultPanel._isRecordMatching)
							{
								num2 = 7;
								continue;
							}
							goto IL_008e;
						case 0:
							eTTask2 = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00d1;
						default:
							if (!cultivationPromotionResultPanel._isDestroyed)
							{
								num2 = 3;
								continue;
							}
							break;
						case 5:
							num = (<>1__state = 0);
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
							return;
						case 2:
							((ETTask)(eTTask2)).GetResult();
							goto IL_008e;
						case 7:
						{
							ETTask eTTask = ETTask.Create((((byte)(1))) != 0);
							cultivationPromotionResultPanel._recordMatchWaiters.Add(eTTask);
							eTTask2 = ((ETTask)(eTTask)).GetAwaiter();
							if (!((ETTask)(eTTask2)).IsCompleted)
							{
								num2 = 5;
								continue;
							}
							goto IL_00d1;
						}
						case 4:
							{
								YIUIMatchUIElementHelper.PlayElementsAnim((IReadOnlyList<Item_ScoreMatchRecord>)(cultivationPromotionResultPanel._scoreMatchRecordItems), (RectTransform)(((CultivationPromotionResultPanelBase)(cultivationPromotionResultPanel)).u_ComItemListYIUIMatchUIElementSlot.rectTransform), (UIAnimationAdapter.UIAnimEvent)(0));
								break;
							}
							IL_008e:
							num2 = 1;
							continue;
							IL_00d1:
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

		private BattleSettlementData _viewData;

		private CultivationPromotionResultData _data;

		private bool _closing;

		private PooledUIElementCollection<Item_ScoreMatchRecord> _scoreMatchRecordItems;

		private int _recordMatchSerial;

		private bool _isRecordMatching;

		private readonly List<ETTask> _recordMatchWaiters = new List<ETTask>();

		private string tipFormat = "----------  {0}  ----------";

		private bool _isDestroyed;

		private const string SuccessAnimFrameEventName = "PromotionResultSuccessShow";

		private const string FailAnimFrameEventName = "PromotionResultFailedShow";

		private const int Play_ui_battlepost_advance_success = 30216;

		protected override void Initialize()
		{
			((UnityEngine.Events.UnityEvent)(((Button)(((CultivationPromotionResultPanelBase)(this)).u_ComClickUIButton)).onClick)).AddListener((UnityAction)(new UnityAction(OnClickClose)));
			_scoreMatchRecordItems = ((YIUIAsyncObjectPoolManager)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).AsyncPoolMgr)).CreateCollection<Item_ScoreMatchRecord>((UIBase)(this));
			((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).RegisterEvent((Action<Evt_UIAnimFrame>)(new Action<Evt_UIAnimFrame>(OnUIAnimFrame)), (((byte)(0))) != 0);
		}

		protected override void OnDestroy()
		{
			int num = 1;
			PooledUIElementCollection<Item_ScoreMatchRecord> pooledUIElementCollection = default;
			EventDispatcherComponent eventDispatcherComponent = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num = 0;
					continue;
				case 2:
					((PooledUIElementCollection<Item_ScoreMatchRecord>)(pooledUIElementCollection)).Dispose();
					goto case 5;
				case 5:
					num = 4;
					continue;
				case 6:
					((EventDispatcherComponent)(eventDispatcherComponent)).UnRegisterEvent((Action<Evt_UIAnimFrame>)(new Action<Evt_UIAnimFrame>(OnUIAnimFrame)));
					goto case 3;
				case 0:
				{
					PooledUIElementCollection<Item_ScoreMatchRecord> scoreMatchRecordItems = _scoreMatchRecordItems;
					if (scoreMatchRecordItems == null)
					{
						pooledUIElementCollection = scoreMatchRecordItems;
						num = 5;
					}
					else
					{
						pooledUIElementCollection = scoreMatchRecordItems;
						num = 2;
					}
					continue;
				}
				case 4:
					_scoreMatchRecordItems = null;
					_isDestroyed = (byte)(1) != 0;
					((CultivationPromotionResultPanel)(this)).NotifyRecordMatchWaiters();
					return;
				}
				((UnityEngine.Events.UnityEvent)(((Button)(((CultivationPromotionResultPanelBase)(this)).u_ComClickUIButton)).onClick)).RemoveListener((UnityAction)(new UnityAction(OnClickClose)));
				EventDispatcherComponent eventDispatcherComponent2 = YIUIComponent.EventDispatcher;
				if (eventDispatcherComponent2 == null)
				{
					eventDispatcherComponent = eventDispatcherComponent2;
					num = 3;
				}
				else
				{
					eventDispatcherComponent = eventDispatcherComponent2;
					num = 6;
				}
			}
		}

		[AsyncStateMachine(typeof(<OnOpen>d__14))]
		public unsafe ETTask<bool> OnOpen(BattleSettlementData viewData)
		{
			<OnOpen>d__14 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.viewData = viewData;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnOpen>d__15))]
		protected unsafe override ETTask<bool> OnOpen()
		{
			<OnOpen>d__15 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnOpenTween>d__16))]
		protected unsafe override ETTask OnOpenTween()
		{
			<OnOpenTween>d__16 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<PanelOpenAnim>d__17))]
		private unsafe ETTask PanelOpenAnim()
		{
			<PanelOpenAnim>d__17 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<PlayScoreMatchRecordAnim>d__18))]
		private unsafe ETTask PlayScoreMatchRecordAnim()
		{
			<PlayScoreMatchRecordAnim>d__18 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private unsafe void NotifyRecordMatchWaiters()
		{
			int num = 1;
			List<ETTask> list = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (_recordMatchWaiters.Count == 0)
					{
						return;
					}
					break;
				case 0:
				{
					VGame.Core.Pool.PooledObject<List<ETTask>> pooledObject = VGame.Core.Pool.ListPool<ETTask>.Get(out list);
					try
					{
						switch (0)
						{
						default:
						{
							list.AddRange(_recordMatchWaiters);
							_recordMatchWaiters.Clear();
							List<ETTask>.Enumerator enumerator = list.GetEnumerator();
							try
							{
								while (true)
								{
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
											return;
										}
										break;
									}
									((ETTask)(enumerator.Current)).SetResult();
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
							((IDisposable)pooledObject/*cast due to constrained. prefix*/).Dispose();
							break;
						}
					}
				}
				}
				num = 0;
			}
		}

		private void OnClickClose()
		{
			((ETTask)(((CultivationPromotionResultPanel)(this)).OnEventCloseAction())).Coroutine();
		}

		[AsyncStateMachine(typeof(<OnEventCloseAction>d__21))]
		private unsafe ETTask OnEventCloseAction()
		{
			<OnEventCloseAction>d__21 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public void UpdateView()
		{
			((CultivationPromotionResultPanel)(this)).UpdateTeamInfo();
			((CultivationPromotionResultPanel)(this)).UpdatePromotionResult();
			((CultivationPromotionResultPanel)(this)).UpdateScoreMatchRecords();
			((CultivationPromotionResultPanel)(this)).UpdateTips();
		}

		private void UpdateTeamInfo()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					((TMP_Text)(((CultivationPromotionResultPanelBase)(this)).u_ComTxt_NameTextMeshProUGUI)).text = (string)(_data.TeamName);
					if (!string.IsNullOrEmpty(_data.TeamIcon))
					{
						break;
					}
					return;
				case 0:
					((ETTask)(((Image)(((CultivationPromotionResultPanelBase)(this)).u_ComImg_IconImage)).SetImageSpriteByIconStr((string)(_data.TeamIcon), (((byte)(0))) != 0, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0))).Coroutine();
					return;
				}
				num = 0;
			}
		}

		private void UpdatePromotionResult()
		{
			int num = 3;
			int num2 = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				case 1:
					num3 = 0;
					goto IL_008d;
				case 0:
					num3 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_008d;
				default:
					((TMP_Text)(((CultivationPromotionResultPanelBase)(this)).u_ComTxt_WinningPointsTextMeshProUGUI)).text = (string)(_data.FinalScore.ToString());
					num = (_data.IsPromotionPass ? 1 : 0);
					break;
				case 2:
					{
						ESuccessOrFailed eSuccessOrFailed = (ESuccessOrFailed)num2;
						((UIStateBinder)(((CultivationPromotionResultPanelBase)(this)).u_ComSuccessOrFailed)).ApplyState(((int)eSuccessOrFailed));
						((CultivationPromotionResultPanelBase)(this)).ApplyStateSuccessOrFailed((CultivationPromotionResultPanelBase.ESuccessOrFailed)((int)eSuccessOrFailed));
						return;
					}
					IL_008d:
					num2 = num3;
					num = 2;
					break;
				}
			}
		}

		private void UpdateScoreMatchRecords()
		{
			((ETTask)(((CultivationPromotionResultPanel)(this)).MatchScoreMatchRecords())).Coroutine();
		}

		private void OnUIAnimFrame(Evt_UIAnimFrame evt)
		{
			((ETTask)(((CultivationPromotionResultPanel)(this)).PlayScoreMatchRecordAnim())).Coroutine();
		}

		[AsyncStateMachine(typeof(<MatchScoreMatchRecords>d__27))]
		private unsafe ETTask MatchScoreMatchRecords()
		{
			<MatchScoreMatchRecords>d__27 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void SetScoreMatchRecordDataAction(ScoreMatchRecordData recordData, Item_ScoreMatchRecord item, int index)
		{
			((Item_ScoreMatchRecord)(item)).SetData((recordData.No), (EnumFightResult)((int)recordData.MatchResult), (recordData.ScoreDelta));
		}

		private void UpdateTips()
		{
			string text = ZString.Format((string)(Lang.GetText((ExprUtility.Multiply((1810871695), (-597303669))), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0)), (_data.PromotionThreshold));
			((TMP_Text)(((CultivationPromotionResultPanelBase)(this)).u_ComTxt_TipsTextMeshProUGUI)).text = (string)(ZString.Format((string)(tipFormat), (string)(text)));
		}
	}
}
