namespace VGame.YIUI.DungeonPrep
{
	[PanelEvent]
	public sealed class DungeonPrepPanel : DungeonPrepPanelBase, IYIUIOpen<DungeonPrepOpenParam>, IYIUIOpen, IYIUIBack
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass64_0
		{
			public DungeonPrepPanel <>4__this;

			public int scriptID;

			internal ETTask <ShowCancelCommissionPopup>b__0()
			{
				return ((DungeonPrepPanel)(<>4__this)).CancelCommission((scriptID));
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <CancelCommission>d__65 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public int scriptID;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num != 0) ? 9 : 3);
					ETTask eTTask = default;
					ETTask<bool> eTTask2 = default;
					ScenarioComponent scenarioComponent = default;
					while (true)
					{
						switch (num2)
						{
						case 8:
							eTTask = ((ETTask)(DungeonPrepFlow.ReturnToSelectInstance())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 5;
								continue;
							}
							goto IL_01f7;
						case 5:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 3:
							eTTask2 = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_016b;
						case 4:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01f7;
						default:
							num2 = ((num != (1)) ? 1 : 4);
							continue;
						case 0:
							eTTask2 = ((ETTask<bool>)(((ScenarioComponent)(scenarioComponent)).RequestCultivateCommissionCancel((scriptID)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask2)).IsCompleted)
							{
								num2 = 6;
								continue;
							}
							goto IL_016b;
						case 6:
							num = (<>1__state = 0);
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
							return;
						case 1:
							scenarioComponent = ((Entity)(YIUIComponent.ClientScene)).ScenarioComp();
							if (scriptID <= ExprUtility.Multiply((-1691519837), (0)) || scenarioComponent == null)
							{
								break;
							}
							num2 = 0;
							continue;
						case 2:
							if (!((ETTask<bool>)(eTTask2)).GetResult())
							{
								break;
							}
							num2 = 8;
							continue;
						case 7:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_016b:
							num2 = 2;
							continue;
							IL_01f7:
							num2 = 7;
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
		private struct <EnsurePrgTabsAsync>d__28 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public DungeonPrepPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				DungeonPrepPanel CS$<>8__locals6 = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 6 : 5);
					ETTask<YIUIAsyncMatchResult> eTTask = default;
					YIUIAsyncMatchResult yIUIAsyncMatchResult = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							CS$<>8__locals6._prgTabsReady = (byte)(1) != 0;
							break;
						case 3:
							eTTask = ((ETTask<YIUIAsyncMatchResult>)(YIUIMatchUIElementHelper.MatchAsync((IReadOnlyList<Item_PrgTabBase.ETabSeq>)(TabSeqs), (PooledUIElementCollection<Item_PrgTab>)(CS$<>8__locals6.Item_PrgTabList), (Action<Item_PrgTabBase.ETabSeq, Item_PrgTab, int>)((Action<Item_PrgTabBase.ETabSeq, Item_PrgTab, int>)((Item_PrgTabBase.ETabSeq seq, Item_PrgTab tab, int idx) =>
							{
								DungeonPrepPanel dungeonPrepPanel = CS$<>8__locals6;
								string text = ZString.Concat((string)("Item_PrgTab"), (string)("_"), (idx + (1)));
								((UnityEngine.Object)(tab.OwnerGameObject)).name = (string)(text);
								((UIBase)(CS$<>8__locals6)).AddUIBase((string)(text), (UIBase)(tab));
								((Item_PrgTab)(tab)).SetClickAction((System.Action)((System.Action)(() =>
								{
									((DungeonPrepPanel)(dungeonPrepPanel)).TryOpenTab((Item_PrgTabBase.ETabSeq)((int)seq));
								})));
							})), (RectTransform)(((DungeonPrepPanelBase)(CS$<>8__locals6)).u_ComPanel_TabBarYIUIMatchUIElementSlot.rectTransform), (default)))).GetAwaiter();
							if (!((ETTask<YIUIAsyncMatchResult>)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_005f;
						case 6:
							eTTask = (ETTask<YIUIAsyncMatchResult>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_005f;
						default:
							if (CS$<>8__locals6._prgTabsReady)
							{
								break;
							}
							num2 = 3;
							continue;
						case 4:
							yIUIAsyncMatchResult = ((ETTask<YIUIAsyncMatchResult>)(eTTask)).GetResult();
							num2 = ((yIUIAsyncMatchResult != YIUIAsyncMatchResult.Committed) ? 0 : 1);
							continue;
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 0:
							{
								Log.Warning((string)($"[DungeonPrepPanel] 页签创建未完成：{yIUIAsyncMatchResult}"));
								break;
							}
							IL_005f:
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
		private struct <GetViewPreloadSafe>d__43<T> : IAsyncStateMachine where T : BaseView, new()
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public DungeonPrepPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				int num = <>1__state;
				DungeonPrepPanel dungeonPrepPanel = <>4__this;
				try
				{
					ETTask<T> awaiter;
					if (num == 0)
					{
						awaiter = (ETTask<T>)<>u__1;
						<>u__1 = null;
						num = (<>1__state = -1);
						goto IL_0090;
					}
					if (!(UnityEngine.Object)(dungeonPrepPanel.OwnerGameObject) == (UnityEngine.Object)(null))
					{
						awaiter = dungeonPrepPanel.GetView<T>().GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = awaiter;
							<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
						goto IL_0090;
					}
					goto end_IL_000e;
					IL_0090:
					awaiter.GetResult();
					end_IL_000e:;
				}
				catch (Exception ex)
				{
					<>1__state = -2;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex));
					return;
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
		private struct <OnCloseTween>d__35 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public DungeonPrepPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				DungeonPrepPanel dungeonPrepPanel = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 5 : 6);
					BaseView u_CurrentOpenView = default;
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 10:
						{
							dungeonPrepPanel._viewHiddenByPanelTween = (byte)(1) != 0;
							ETTask[] array = new ETTask[2];
							array[ExprUtility.Multiply((-1691519837), (0))] = ((DungeonPrepPanel)(dungeonPrepPanel)).<>n__0();
							array[1] = ((UIBase)(u_CurrentOpenView)).PlayByAnimEventHide();
							eTTask = ((ETTask)(ETTaskHelper.WaitAll((array)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 7;
								continue;
							}
							goto IL_006c;
						}
						case 8:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_006c;
						case 4:
							((ETTask)(eTTask)).GetResult();
							break;
						case 3:
							eTTask = ((ETTask)(((DungeonPrepPanel)(dungeonPrepPanel)).<>n__0())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 8;
								continue;
							}
							goto IL_020b;
						case 9:
							if (((UIBase)(u_CurrentOpenView)).ActiveSelf)
							{
								num2 = 10;
								continue;
							}
							goto IL_01f3;
						case 1:
							u_CurrentOpenView = dungeonPrepPanel.u_CurrentOpenView;
							if (u_CurrentOpenView != null)
							{
								num2 = 9;
								continue;
							}
							goto IL_01f3;
						default:
							num2 = ((num != (1)) ? 1 : 2);
							continue;
						case 7:
							num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 6:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_020b;
						case 0:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_01f3:
							num2 = 3;
							continue;
							IL_006c:
							num2 = 0;
							continue;
							IL_020b:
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
		private struct <OnOpen>d__38 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public DungeonPrepPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				DungeonPrepPanel dungeonPrepPanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num == 0) ? 0 : 2);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0075;
						case 1:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							eTTask = ((ETTask)(((DungeonPrepPanel)(dungeonPrepPanel)).EnsurePrgTabsAsync())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_0075;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								dungeonPrepPanel._viewHiddenByPanelTween = (byte)(0) != 0;
								dungeonPrepPanel._navMode = (DungeonPrepNavMode)ExprUtility.Multiply((-1691519837), (0));
								((DungeonPrepPanel)(dungeonPrepPanel)).EnsurePrepareData();
								((DungeonPrepPanel)(dungeonPrepPanel)).SyncDifficultyFromStartup();
								dungeonPrepPanel._openTab = (Item_PrgTabBase.ETabSeq)ExprUtility.Multiply((-1691519837), (0));
								((ETTask)(((DungeonPrepPanel)(dungeonPrepPanel)).OpenTab((Item_PrgTabBase.ETabSeq)((int)dungeonPrepPanel._openTab)))).Coroutine();
								flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
								break;
							}
							IL_0075:
							num2 = 3;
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
		private struct <OnOpen>d__39 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public DungeonPrepPanel <>4__this;

			public DungeonPrepOpenParam param;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				DungeonPrepPanel dungeonPrepPanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num == 0) ? 24 : 12);
					DungeonPrepPanel dungeonPrepPanel6 = default;
					DungeonPrepPanel dungeonPrepPanel4 = default;
					DungeonPrepOpenParam dungeonPrepOpenParam2 = default;
					DungeonPrepPanel dungeonPrepPanel10 = default;
					DungeonPrepOpenParam dungeonPrepOpenParam6 = default;
					DungeonPrepPanel dungeonPrepPanel8 = default;
					DungeonPrepOpenParam dungeonPrepOpenParam4 = default;
					DungeonPrepPanel dungeonPrepPanel3 = default;
					int mode = default;
					DungeonPrepPanel dungeonPrepPanel13 = default;
					int navMode = default;
					DungeonPrepPanel dungeonPrepPanel11 = default;
					int openTab = default;
					ETTask eTTask = default;
					DungeonPrepOpenParam dungeonPrepOpenParam3 = default;
					DungeonFlowContext context = default;
					DungeonPrepPanel dungeonPrepPanel2 = default;
					object context2 = default;
					while (true)
					{
						DungeonPrepPanel dungeonPrepPanel5;
						int num3;
						DungeonPrepPanel dungeonPrepPanel12;
						int num5;
						DungeonPrepPanel dungeonPrepPanel9;
						object obj;
						DungeonPrepPanel dungeonPrepPanel7;
						int num4;
						switch (num2)
						{
						case 11:
							dungeonPrepPanel._data = new DungeonPrepData();
							dungeonPrepPanel.returnToLobbyOnBack = (byte)(0) != 0;
							goto IL_02bc;
						case 5:
							dungeonPrepPanel5 = dungeonPrepPanel6;
							num3 = 0;
							goto IL_03d9;
						case 23:
							dungeonPrepPanel12 = dungeonPrepPanel4;
							num5 = (int)dungeonPrepOpenParam2.Tab;
							goto IL_0439;
						case 22:
							dungeonPrepPanel9 = dungeonPrepPanel10;
							obj = dungeonPrepOpenParam6.Context;
							goto IL_0469;
						case 15:
							dungeonPrepPanel7 = dungeonPrepPanel8;
							num4 = (int)dungeonPrepOpenParam4.Mode;
							goto IL_0409;
						case 6:
						{
							dungeonPrepPanel3._mode = (DungeonPrepPanelMode)mode;
							DungeonPrepOpenParam dungeonPrepOpenParam = param;
							if (dungeonPrepOpenParam == null)
							{
								dungeonPrepOpenParam2 = dungeonPrepOpenParam;
								dungeonPrepPanel4 = dungeonPrepPanel;
								num2 = 19;
							}
							else
							{
								dungeonPrepOpenParam2 = dungeonPrepOpenParam;
								dungeonPrepPanel4 = dungeonPrepPanel;
								num2 = 23;
							}
							continue;
						}
						case 20:
							dungeonPrepPanel._openTab = DungeonPrepFlow.FindFirstEnterableTab((DungeonFlowContext)(dungeonPrepPanel._context), (((DungeonPrepPanel)(dungeonPrepPanel)).CurrentScriptID));
							goto IL_01e8;
						case 19:
							dungeonPrepPanel12 = dungeonPrepPanel4;
							num5 = 0;
							goto IL_0439;
						case 17:
							dungeonPrepPanel9 = dungeonPrepPanel10;
							obj = null;
							goto IL_0469;
						case 7:
							dungeonPrepPanel._data = dungeonPrepPanel._context.Data;
							dungeonPrepPanel.returnToLobbyOnBack = dungeonPrepPanel._context.ReturnToLobbyOnBack;
							goto IL_02bc;
						case 2:
							if (!((DungeonPrepPanel)(dungeonPrepPanel)).IsTabEnterable((Item_PrgTabBase.ETabSeq)((int)dungeonPrepPanel._openTab)))
							{
								num2 = 20;
								continue;
							}
							goto IL_01e8;
						case 1:
						{
							dungeonPrepPanel13._navMode = (DungeonPrepNavMode)navMode;
							DungeonPrepOpenParam dungeonPrepOpenParam8 = param;
							if (dungeonPrepOpenParam8 == null)
							{
								dungeonPrepOpenParam4 = dungeonPrepOpenParam8;
								dungeonPrepPanel8 = dungeonPrepPanel;
								num2 = 10;
							}
							else
							{
								dungeonPrepOpenParam4 = dungeonPrepOpenParam8;
								dungeonPrepPanel8 = dungeonPrepPanel;
								num2 = 15;
							}
							continue;
						}
						case 18:
						{
							dungeonPrepPanel11._openTab = (Item_PrgTabBase.ETabSeq)openTab;
							DungeonPrepOpenParam dungeonPrepOpenParam7 = param;
							if (dungeonPrepOpenParam7 == null)
							{
								dungeonPrepOpenParam6 = dungeonPrepOpenParam7;
								dungeonPrepPanel10 = dungeonPrepPanel;
								num2 = 17;
							}
							else
							{
								dungeonPrepOpenParam6 = dungeonPrepOpenParam7;
								dungeonPrepPanel10 = dungeonPrepPanel;
								num2 = 22;
							}
							continue;
						}
						case 10:
							dungeonPrepPanel7 = dungeonPrepPanel8;
							num4 = ExprUtility.Multiply((-1691519837), (0));
							goto IL_0409;
						case 13:
						{
							((ETTask)(eTTask)).GetResult();
							dungeonPrepPanel._viewHiddenByPanelTween = (byte)(0) != 0;
							DungeonPrepOpenParam dungeonPrepOpenParam5 = param;
							if (dungeonPrepOpenParam5 == null)
							{
								dungeonPrepOpenParam3 = dungeonPrepOpenParam5;
								dungeonPrepPanel6 = dungeonPrepPanel;
								num2 = 5;
							}
							else
							{
								dungeonPrepOpenParam3 = dungeonPrepOpenParam5;
								dungeonPrepPanel6 = dungeonPrepPanel;
								num2 = 4;
							}
							continue;
						}
						case 14:
							if (((DungeonPrepPanel)(dungeonPrepPanel)).IsPrepare)
							{
								num2 = 0;
								continue;
							}
							goto IL_00c7;
						case 3:
							context = dungeonPrepPanel._context;
							if (context.Data == null)
							{
								num2 = 16;
								continue;
							}
							goto IL_019d;
						case 4:
							dungeonPrepPanel5 = dungeonPrepPanel6;
							num3 = (int)dungeonPrepOpenParam3.NavMode;
							goto IL_03d9;
						case 8:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							eTTask = ((ETTask)(((DungeonPrepPanel)(dungeonPrepPanel)).EnsurePrgTabsAsync())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 8;
								continue;
							}
							goto IL_0308;
						case 0:
							((DungeonPrepPanel)(dungeonPrepPanel)).SyncDifficultyFromStartup();
							goto IL_00c7;
						case 24:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0308;
						case 9:
							dungeonPrepPanel2._context = (DungeonFlowContext)context2;
							num2 = ((dungeonPrepPanel._context == null) ? 11 : 3);
							continue;
						case 16:
							context.Data = new DungeonPrepData();
							goto IL_019d;
						case 21:
							{
								((ETTask)(((DungeonPrepPanel)(dungeonPrepPanel)).OpenTab((Item_PrgTabBase.ETabSeq)((int)dungeonPrepPanel._openTab)))).Coroutine();
								flag = (byte)(1) != 0;
								break;
							}
							IL_01e8:
							num2 = 21;
							continue;
							IL_0308:
							num2 = 13;
							continue;
							IL_02bc:
							num2 = 14;
							continue;
							IL_019d:
							num2 = 7;
							continue;
							IL_00c7:
							num2 = 2;
							continue;
							IL_0409:
							mode = num4;
							dungeonPrepPanel3 = dungeonPrepPanel7;
							num2 = 6;
							continue;
							IL_0469:
							context2 = obj;
							dungeonPrepPanel2 = dungeonPrepPanel9;
							num2 = 9;
							continue;
							IL_0439:
							openTab = num5;
							dungeonPrepPanel11 = dungeonPrepPanel12;
							num2 = 18;
							continue;
							IL_03d9:
							navMode = num3;
							dungeonPrepPanel13 = dungeonPrepPanel5;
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
		private struct <OpenDungeonSummaryAsync>d__46 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public DungeonPrepPanel <>4__this;

			private DungeonFlowContext <>7__wrap1;

			private DungeonFlowContext <>7__wrap2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				DungeonPrepPanel dungeonPrepPanel = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 9 : 7);
					ScenarioComponent scenarioComponent = default;
					CultivationStartupData cultivationStartupData = default;
					ETTask<List<ReflectionBagData>> eTTask2 = default;
					int? num4 = default;
					ETTask eTTask = default;
					while (true)
					{
						int? num5;
						switch (num2)
						{
						case 14:
						{
							ScenarioComponent scenarioComponent2 = ((Entity)(YIUIComponent.ClientScene)).ScenarioComp();
							if (scenarioComponent2 == null)
							{
								scenarioComponent = scenarioComponent2;
								num2 = 8;
							}
							else
							{
								scenarioComponent = scenarioComponent2;
								num2 = 13;
							}
							continue;
						}
						case 2:
							num5 = ((CultivationStartupData)(cultivationStartupData)).ScriptID;
							goto IL_036d;
						case 6:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
							return;
						case 4:
						{
							int? num3 = num4;
							int valueOrDefault = num3.GetValueOrDefault();
							<>7__wrap2 = new DungeonFlowContext();
							<>7__wrap2.ScriptID = valueOrDefault;
							<>7__wrap2.IsMatchCommission = ((DungeonPrepPanel)(dungeonPrepPanel)).IsMatchCommission;
							<>7__wrap2.ReturnToLobbyOnBack = dungeonPrepPanel.returnToLobbyOnBack;
							<>7__wrap1 = <>7__wrap2;
							eTTask2 = ((ETTask<List<ReflectionBagData>>)(DungeonPrepFlow.RequestChessBagListAsync())).GetAwaiter();
							if (!((ETTask<List<ReflectionBagData>>)(eTTask2)).IsCompleted)
							{
								num2 = 6;
								continue;
							}
							goto IL_01fd;
						}
						case 11:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							num2 = ((num == (1)) ? 1 : 10);
							continue;
						case 10:
							if (dungeonPrepPanel._context == null)
							{
								num2 = 14;
								continue;
							}
							goto IL_0329;
						case 9:
							eTTask2 = (ETTask<List<ReflectionBagData>>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01fd;
						case 8:
							num5 = null;
							goto IL_036d;
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0311;
						case 5:
						{
							List<ReflectionBagData> bagList = ((ETTask<List<ReflectionBagData>>)(eTTask2)).GetResult();
							<>7__wrap1.BagList = bagList;
							<>7__wrap2.Data = dungeonPrepPanel._data;
							dungeonPrepPanel._context = <>7__wrap2;
							<>7__wrap1 = null;
							<>7__wrap2 = null;
							goto IL_0329;
						}
						case 12:
							dungeonPrepPanel._context.Data = dungeonPrepPanel._data;
							eTTask = ((ETTask)(DungeonPrepFlow.OpenSummary((DungeonFlowContext)(dungeonPrepPanel._context)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 11;
								continue;
							}
							goto IL_0311;
						case 3:
							num5 = null;
							goto IL_036d;
						case 13:
						{
							CultivationStartupData startupData = scenarioComponent.StartupData;
							if (startupData == null)
							{
								cultivationStartupData = startupData;
								num2 = 3;
							}
							else
							{
								cultivationStartupData = startupData;
								num2 = 2;
							}
							continue;
						}
						case 0:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_01fd:
							num2 = 5;
							continue;
							IL_0311:
							num2 = 0;
							continue;
							IL_0329:
							num2 = 12;
							continue;
							IL_036d:
							num4 = num5;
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
		private struct <OpenMemoryCardDetailView>d__77 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public DungeonPrepPanel <>4__this;

			public MemoryCardBriefData data;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				DungeonPrepPanel dungeonPrepPanel = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 1 : 3);
					ETTask<DungeonMemoryCardDetailView> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 3:
							eTTask = (ETTask<DungeonMemoryCardDetailView>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00d4;
						default:
							eTTask = ((ETTask<DungeonMemoryCardDetailView>)(((BasePanel)(dungeonPrepPanel)).OpenViewAsync<DungeonMemoryCardDetailView, MemoryCardBriefData>((MemoryCardBriefData)(data)))).GetAwaiter();
							if (!((ETTask<DungeonMemoryCardDetailView>)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_00d4;
						case 0:
							{
								((ETTask<DungeonMemoryCardDetailView>)(eTTask)).GetResult();
								break;
							}
							IL_00d4:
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
		private struct <OpenRecordDetailsView>d__76 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public DungeonPrepPanel <>4__this;

			public MemoryCardBriefData data;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				DungeonPrepPanel dungeonPrepPanel = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 2 : 3);
					ETTask<DungeonRecordDetailsView> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							eTTask = (ETTask<DungeonRecordDetailsView>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00f5;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							eTTask = ((ETTask<DungeonRecordDetailsView>)(((BasePanel)(dungeonPrepPanel)).OpenViewAsync<DungeonRecordDetailsView, MemoryCardBriefData>((MemoryCardBriefData)(data)))).GetAwaiter();
							if (!((ETTask<DungeonRecordDetailsView>)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_00f5;
						case 1:
							{
								((ETTask<DungeonRecordDetailsView>)(eTTask)).GetResult();
								break;
							}
							IL_00f5:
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
		private struct <OpenTab>d__59 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public DungeonPrepPanel <>4__this;

			public Item_PrgTabBase.ETabSeq seq;

			private int <version>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				DungeonPrepPanel dungeonPrepPanel = <>4__this;
				try
				{
					int num2 = num switch
					{
						4 => 13, 
						0 => 26, 
						2 => 20, 
						3 => 41, 
						1 => 27, 
						_ => 0, 
					};
					DungeonPrepPanel dungeonPrepPanel5 = default;
					TeamViewOpenArgs teamViewOpenArgs3 = default;
					TeamViewOpenArgs teamViewOpenArgs2 = default;
					bool flag = default;
					DungeonFlowContext dungeonFlowContext = default;
					RefCardBagViewOpenArgs refCardBagViewOpenArgs7 = default;
					RefCardBagViewOpenArgs refCardBagViewOpenArgs5 = default;
					DungeonPrepPanel dungeonPrepPanel9 = default;
					int teamID = default;
					ETTask<RefCardBagView> eTTask3 = default;
					DungeonPrepPanel dungeonPrepPanel3 = default;
					RaidChallengeViewOpenArgs raidChallengeViewOpenArgs6 = default;
					RaidChallengeViewOpenArgs raidChallengeViewOpenArgs4 = default;
					int initialDifficulty = default;
					ETTask<RaidChallengeView> eTTask5 = default;
					DungeonPrepPanel dungeonPrepPanel14 = default;
					AssistSkillViewOpenArgs assistSkillViewOpenArgs7 = default;
					AssistSkillViewOpenArgs assistSkillViewOpenArgs6 = default;
					ETTask<RecordView> eTTask = default;
					DungeonPrepPanel dungeonPrepPanel2 = default;
					RaidChallengeViewOpenArgs raidChallengeViewOpenArgs3 = default;
					RaidChallengeViewOpenArgs raidChallengeViewOpenArgs2 = default;
					bool flag2 = default;
					DungeonPrepPanel dungeonPrepPanel17 = default;
					TeamViewOpenArgs teamViewOpenArgs9 = default;
					TeamViewOpenArgs teamViewOpenArgs8 = default;
					object onFixedRoleClick = default;
					ETTask<TeamView> eTTask4 = default;
					DungeonPrepPanel dungeonPrepPanel24 = default;
					TeamViewOpenArgs teamViewOpenArgs13 = default;
					TeamViewOpenArgs teamViewOpenArgs14 = default;
					int editable2 = default;
					List<IPCharacterData> characters = default;
					TeamViewOpenArgs teamViewOpenArgs7 = default;
					TeamViewOpenArgs teamViewOpenArgs5 = default;
					DungeonPrepPanel dungeonPrepPanel13 = default;
					DungeonPrepPanel dungeonPrepPanel11 = default;
					AssistSkillViewOpenArgs assistSkillViewOpenArgs2 = default;
					AssistSkillViewOpenArgs assistSkillViewOpenArgs4 = default;
					BaseView baseView = default;
					BaseView baseView2 = default;
					DungeonPrepPanel dungeonPrepPanel19 = default;
					AssistSkillViewOpenArgs assistSkillViewOpenArgs14 = default;
					AssistSkillViewOpenArgs assistSkillViewOpenArgs13 = default;
					int editable = default;
					DungeonPrepData dungeonPrepData = default;
					DungeonPrepPanel dungeonPrepPanel16 = default;
					AssistSkillViewOpenArgs assistSkillViewOpenArgs9 = default;
					AssistSkillViewOpenArgs assistSkillViewOpenArgs10 = default;
					object onFixedCardClick = default;
					ETTask<AssistSkillView> eTTask2 = default;
					int num5 = default;
					DungeonPrepPanel dungeonPrepPanel7 = default;
					RefCardBagViewOpenArgs refCardBagViewOpenArgs2 = default;
					RefCardBagViewOpenArgs refCardBagViewOpenArgs3 = default;
					object bagList = default;
					while (true)
					{
						DungeonPrepPanel dungeonPrepPanel22;
						TeamViewOpenArgs teamViewOpenArgs10;
						TeamViewOpenArgs teamViewOpenArgs11;
						int num7;
						DungeonPrepPanel dungeonPrepPanel18;
						AssistSkillViewOpenArgs assistSkillViewOpenArgs11;
						AssistSkillViewOpenArgs assistSkillViewOpenArgs12;
						int num6;
						int num4;
						DungeonPrepPanel dungeonPrepPanel4;
						RaidChallengeViewOpenArgs raidChallengeViewOpenArgs7;
						RaidChallengeViewOpenArgs raidChallengeViewOpenArgs5;
						int num3;
						DungeonPrepPanel dungeonPrepPanel10;
						AssistSkillViewOpenArgs assistSkillViewOpenArgs;
						AssistSkillViewOpenArgs assistSkillViewOpenArgs3;
						object obj2;
						DungeonPrepPanel dungeonPrepPanel12;
						TeamViewOpenArgs teamViewOpenArgs4;
						TeamViewOpenArgs teamViewOpenArgs6;
						object obj3;
						DungeonPrepPanel dungeonPrepPanel8;
						RefCardBagViewOpenArgs refCardBagViewOpenArgs4;
						RefCardBagViewOpenArgs refCardBagViewOpenArgs6;
						object obj;
						switch (num2)
						{
						case 49:
							dungeonPrepPanel22 = dungeonPrepPanel5;
							teamViewOpenArgs10 = teamViewOpenArgs3;
							teamViewOpenArgs11 = teamViewOpenArgs2;
							num7 = 0;
							goto IL_0a52;
						case 23:
						{
							RefCardBagViewOpenArgs refCardBagViewOpenArgs8 = new RefCardBagViewOpenArgs
							{
								OnCardsChanged = dungeonPrepPanel.OnChessBagChanged,
								Editable = flag,
								Bag = ((DungeonPrepPanel)(dungeonPrepPanel)).GetChessBag(),
								SelectedCards = ((DungeonPrepPanel)(dungeonPrepPanel)).GetChessBagCards()
							};
							DungeonFlowContext context = dungeonPrepPanel._context;
							if (context == null)
							{
								dungeonFlowContext = context;
								refCardBagViewOpenArgs7 = refCardBagViewOpenArgs8;
								refCardBagViewOpenArgs5 = refCardBagViewOpenArgs8;
								dungeonPrepPanel9 = dungeonPrepPanel;
								num2 = 17;
							}
							else
							{
								dungeonFlowContext = context;
								refCardBagViewOpenArgs7 = refCardBagViewOpenArgs8;
								refCardBagViewOpenArgs5 = refCardBagViewOpenArgs8;
								dungeonPrepPanel9 = dungeonPrepPanel;
								num2 = 40;
							}
							continue;
						}
						case 47:
							teamID = 0;
							if (dungeonPrepPanel._data != null)
							{
								num2 = 46;
								continue;
							}
							goto IL_050c;
						case 46:
							teamID = dungeonPrepPanel._data.TeamID;
							goto IL_050c;
						case 20:
							eTTask3 = (ETTask<RefCardBagView>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_09e6;
						case 11:
						{
							DungeonPrepPanel dungeonPrepPanel21 = dungeonPrepPanel3;
							RaidChallengeViewOpenArgs raidChallengeViewOpenArgs8 = raidChallengeViewOpenArgs6;
							raidChallengeViewOpenArgs4.InitialDifficulty = initialDifficulty;
							raidChallengeViewOpenArgs8.TotalRating = DungeonPrepFlow.CalcMemoryCardTotalPoint((DungeonPrepData)(dungeonPrepPanel._data));
							raidChallengeViewOpenArgs8.Editable = flag;
							raidChallengeViewOpenArgs8.OnDifficultyChanged = dungeonPrepPanel.OnDifficultyChanged;
							eTTask5 = ((ETTask<RaidChallengeView>)(((BasePanel)(dungeonPrepPanel21)).OpenViewAsync<RaidChallengeView, RaidChallengeViewOpenArgs>((RaidChallengeViewOpenArgs)(raidChallengeViewOpenArgs8)))).GetAwaiter();
							if (!((ETTask<RaidChallengeView>)(eTTask5)).IsCompleted)
							{
								num2 = 30;
								continue;
							}
							goto IL_0524;
						}
						case 38:
							dungeonPrepPanel18 = dungeonPrepPanel14;
							assistSkillViewOpenArgs11 = assistSkillViewOpenArgs7;
							assistSkillViewOpenArgs12 = assistSkillViewOpenArgs6;
							num6 = 0;
							goto IL_0b3a;
						case 29:
							num4 = 0;
							goto IL_0a20;
						case 27:
							eTTask = (ETTask<RecordView>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01b1;
						case 37:
						{
							TeamViewOpenArgs teamViewOpenArgs = new TeamViewOpenArgs
							{
								OnTeamChanged = dungeonPrepPanel.OnTeamChanged
							};
							if (flag)
							{
								teamViewOpenArgs2 = teamViewOpenArgs;
								teamViewOpenArgs3 = teamViewOpenArgs;
								dungeonPrepPanel5 = dungeonPrepPanel;
								num2 = 16;
							}
							else
							{
								teamViewOpenArgs2 = teamViewOpenArgs;
								teamViewOpenArgs3 = teamViewOpenArgs;
								dungeonPrepPanel5 = dungeonPrepPanel;
								num2 = 49;
							}
							continue;
						}
						case 45:
							dungeonPrepPanel4 = dungeonPrepPanel2;
							raidChallengeViewOpenArgs7 = raidChallengeViewOpenArgs3;
							raidChallengeViewOpenArgs5 = raidChallengeViewOpenArgs2;
							num3 = 0;
							goto IL_0b02;
						case 16:
							dungeonPrepPanel22 = dungeonPrepPanel5;
							teamViewOpenArgs10 = teamViewOpenArgs3;
							teamViewOpenArgs11 = teamViewOpenArgs2;
							num7 = (((flag2 ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0))) ? 1 : 0);
							goto IL_0a52;
						case 33:
							eTTask = ((ETTask<RecordView>)(((BasePanel)(dungeonPrepPanel)).OpenViewAsync<RecordView, RecordViewOpenArgs>((RecordViewOpenArgs)(new RecordViewOpenArgs
							{
								OnCardsChanged = dungeonPrepPanel.OnRecordCardsChanged,
								Editable = flag,
								SlotRules = ((DungeonPrepPanel)(dungeonPrepPanel)).BuildSlotRules((((DungeonPrepPanel)(dungeonPrepPanel)).CurrentScriptID)),
								Cards = ((DungeonPrepPanel)(dungeonPrepPanel)).GetMemoryCards()
							})))).GetAwaiter();
							if (!((ETTask<RecordView>)(eTTask)).IsCompleted)
							{
								num2 = 28;
								continue;
							}
							goto IL_01b1;
						case 1:
						{
							DungeonPrepPanel dungeonPrepPanel25 = dungeonPrepPanel17;
							TeamViewOpenArgs teamViewOpenArgs15 = teamViewOpenArgs9;
							teamViewOpenArgs8.OnFixedRoleClick = (System.Action)onFixedRoleClick;
							eTTask4 = ((ETTask<TeamView>)(((BasePanel)(dungeonPrepPanel25)).OpenViewAsync<TeamView, TeamViewOpenArgs>((TeamViewOpenArgs)(teamViewOpenArgs15)))).GetAwaiter();
							if (!((ETTask<TeamView>)(eTTask4)).IsCompleted)
							{
								num2 = 21;
								continue;
							}
							goto IL_0900;
						}
						case 6:
							num = (<>1__state = 2);
							<>u__1 = eTTask3;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask3, ref this);
							return;
						case 50:
							dungeonPrepPanel18 = dungeonPrepPanel14;
							assistSkillViewOpenArgs11 = assistSkillViewOpenArgs7;
							assistSkillViewOpenArgs12 = assistSkillViewOpenArgs6;
							num6 = (((flag2 ? 1 : 0) == 0) ? 1 : 0);
							goto IL_0b3a;
						case 9:
						{
							DungeonPrepPanel dungeonPrepPanel23 = dungeonPrepPanel24;
							TeamViewOpenArgs teamViewOpenArgs12 = teamViewOpenArgs13;
							teamViewOpenArgs14.Editable = (byte)editable2 != 0;
							teamViewOpenArgs12.Characters = characters;
							teamViewOpenArgs12.TeamID = teamID;
							if (!flag2)
							{
								teamViewOpenArgs7 = teamViewOpenArgs12;
								teamViewOpenArgs5 = teamViewOpenArgs12;
								dungeonPrepPanel13 = dungeonPrepPanel23;
								num2 = 25;
							}
							else
							{
								teamViewOpenArgs7 = teamViewOpenArgs12;
								teamViewOpenArgs5 = teamViewOpenArgs12;
								dungeonPrepPanel13 = dungeonPrepPanel23;
								num2 = 51;
							}
							continue;
						}
						case 5:
							dungeonPrepPanel10 = dungeonPrepPanel11;
							assistSkillViewOpenArgs = assistSkillViewOpenArgs2;
							assistSkillViewOpenArgs3 = assistSkillViewOpenArgs4;
							obj2 = new System.Action(dungeonPrepPanel.OnStoryFixedCardClick);
							goto IL_0b72;
						case 41:
							eTTask5 = (ETTask<RaidChallengeView>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0524;
						case 35:
							baseView = ((ETTask<TeamView>)(eTTask4)).GetResult();
							goto IL_0838;
						default:
						{
							<version>5__2 = (dungeonPrepPanel._openTabVersion += ExprUtility.Xor((-2097817526), (-2097817525)));
							dungeonPrepPanel._tabOpening = (byte)(1) != 0;
							dungeonPrepPanel._tabShownView = null;
							BaseView u_CurrentOpenView = dungeonPrepPanel.u_CurrentOpenView;
							if (u_CurrentOpenView == null)
							{
								baseView2 = u_CurrentOpenView;
								num2 = 12;
							}
							else
							{
								baseView2 = u_CurrentOpenView;
								num2 = 19;
							}
							continue;
						}
						case 12:
							num2 = 22;
							continue;
						case 18:
						{
							DungeonPrepPanel dungeonPrepPanel20 = dungeonPrepPanel19;
							AssistSkillViewOpenArgs assistSkillViewOpenArgs15 = assistSkillViewOpenArgs14;
							assistSkillViewOpenArgs13.Editable = (byte)editable != 0;
							assistSkillViewOpenArgs15.Cards = ((DungeonPrepPanel)(dungeonPrepPanel)).GetAssistCards();
							if (!flag2)
							{
								assistSkillViewOpenArgs4 = assistSkillViewOpenArgs15;
								assistSkillViewOpenArgs2 = assistSkillViewOpenArgs15;
								dungeonPrepPanel11 = dungeonPrepPanel20;
								num2 = 48;
							}
							else
							{
								assistSkillViewOpenArgs4 = assistSkillViewOpenArgs15;
								assistSkillViewOpenArgs2 = assistSkillViewOpenArgs15;
								dungeonPrepPanel11 = dungeonPrepPanel20;
								num2 = 5;
							}
							continue;
						}
						case 31:
							characters = DungeonPrepFlow.GetStoryTeam((DungeonFlowContext)(dungeonPrepPanel._context));
							goto IL_071a;
						case 24:
							baseView = ((ETTask<RaidChallengeView>)(eTTask5)).GetResult();
							goto IL_0838;
						case 22:
							dungeonPrepPanel._currentTab = seq;
							((DungeonPrepPanel)(dungeonPrepPanel)).RefreshTabs();
							baseView = null;
							flag = ((DungeonPrepPanel)(dungeonPrepPanel)).IsPrepare;
							num2 = ((!((DungeonPrepPanel)(dungeonPrepPanel)).IsPrepare) ? 29 : 10);
							continue;
						case 4:
							dungeonPrepPanel4 = dungeonPrepPanel2;
							raidChallengeViewOpenArgs7 = raidChallengeViewOpenArgs3;
							raidChallengeViewOpenArgs5 = raidChallengeViewOpenArgs2;
							num3 = dungeonPrepData.Difficulty;
							goto IL_0b02;
						case 25:
							dungeonPrepPanel12 = dungeonPrepPanel13;
							teamViewOpenArgs4 = teamViewOpenArgs5;
							teamViewOpenArgs6 = teamViewOpenArgs7;
							obj3 = null;
							goto IL_0a8a;
						case 44:
						{
							DungeonPrepPanel dungeonPrepPanel15 = dungeonPrepPanel16;
							AssistSkillViewOpenArgs assistSkillViewOpenArgs8 = assistSkillViewOpenArgs9;
							assistSkillViewOpenArgs10.OnFixedCardClick = (System.Action)onFixedCardClick;
							eTTask2 = ((ETTask<AssistSkillView>)(((BasePanel)(dungeonPrepPanel15)).OpenViewAsync<AssistSkillView, AssistSkillViewOpenArgs>((AssistSkillViewOpenArgs)(assistSkillViewOpenArgs8)))).GetAwaiter();
							if (!((ETTask<AssistSkillView>)(eTTask2)).IsCompleted)
							{
								num2 = 42;
								continue;
							}
							goto IL_01a5;
						}
						case 28:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 40:
							dungeonPrepPanel8 = dungeonPrepPanel9;
							refCardBagViewOpenArgs4 = refCardBagViewOpenArgs5;
							refCardBagViewOpenArgs6 = refCardBagViewOpenArgs7;
							obj = dungeonFlowContext.BagList;
							goto IL_0ac6;
						case 30:
							num = (<>1__state = 3);
							<>u__1 = eTTask5;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask5, ref this);
							return;
						case 8:
							characters = ((DungeonPrepPanel)(dungeonPrepPanel)).GetCharacters();
							goto IL_071a;
						case 43:
							baseView = ((ETTask<AssistSkillView>)(eTTask2)).GetResult();
							goto IL_0838;
						case 21:
							num = (<>1__state = 0);
							<>u__1 = eTTask4;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask4, ref this);
							return;
						case 7:
						{
							AssistSkillViewOpenArgs assistSkillViewOpenArgs5 = new AssistSkillViewOpenArgs
							{
								OnCardsChanged = dungeonPrepPanel.OnAssistCardsChanged
							};
							if (flag)
							{
								assistSkillViewOpenArgs6 = assistSkillViewOpenArgs5;
								assistSkillViewOpenArgs7 = assistSkillViewOpenArgs5;
								dungeonPrepPanel14 = dungeonPrepPanel;
								num2 = 50;
							}
							else
							{
								assistSkillViewOpenArgs6 = assistSkillViewOpenArgs5;
								assistSkillViewOpenArgs7 = assistSkillViewOpenArgs5;
								dungeonPrepPanel14 = dungeonPrepPanel;
								num2 = 38;
							}
							continue;
						}
						case 14:
							num2 = ((<version>5__2 != dungeonPrepPanel._openTabVersion) ? 34 : 39);
							continue;
						case 51:
							dungeonPrepPanel12 = dungeonPrepPanel13;
							teamViewOpenArgs4 = teamViewOpenArgs5;
							teamViewOpenArgs6 = teamViewOpenArgs7;
							obj3 = new System.Action(dungeonPrepPanel.OnStoryFixedRoleClick);
							goto IL_0a8a;
						case 2:
							flag2 = (byte)num5 != 0;
							((DungeonPrepPanel)(dungeonPrepPanel)).NotifyGuideTabShown((Item_PrgTabBase.ETabSeq)((int)seq));
							switch (seq)
							{
							case Item_PrgTabBase.ETabSeq.Team:
								num2 = (flag2 ? 31 : 8);
								continue;
							case Item_PrgTabBase.ETabSeq.Grade:
								num2 = 3;
								continue;
							case Item_PrgTabBase.ETabSeq.Protocol:
								num2 = 7;
								continue;
							case Item_PrgTabBase.ETabSeq.Record:
								num2 = 33;
								continue;
							case Item_PrgTabBase.ETabSeq.Space:
								num2 = 23;
								continue;
							}
							goto IL_0838;
						case 48:
							dungeonPrepPanel10 = dungeonPrepPanel11;
							assistSkillViewOpenArgs = assistSkillViewOpenArgs2;
							assistSkillViewOpenArgs3 = assistSkillViewOpenArgs4;
							obj2 = null;
							goto IL_0b72;
						case 13:
							eTTask2 = (ETTask<AssistSkillView>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01a5;
						case 19:
							((UIBase)(baseView2)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
							goto case 12;
						case 36:
							baseView = ((ETTask<RefCardBagView>)(eTTask3)).GetResult();
							goto IL_0838;
						case 26:
							eTTask4 = (ETTask<TeamView>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0900;
						case 10:
							num4 = (((DungeonPrepPanel)(dungeonPrepPanel)).IsStoryScript() ? 1 : 0);
							goto IL_0a20;
						case 17:
							dungeonPrepPanel8 = dungeonPrepPanel9;
							refCardBagViewOpenArgs4 = refCardBagViewOpenArgs5;
							refCardBagViewOpenArgs6 = refCardBagViewOpenArgs7;
							obj = null;
							goto IL_0ac6;
						case 15:
						{
							DungeonPrepPanel dungeonPrepPanel6 = dungeonPrepPanel7;
							RefCardBagViewOpenArgs refCardBagViewOpenArgs = refCardBagViewOpenArgs2;
							refCardBagViewOpenArgs3.BagList = (List<ReflectionBagData>)bagList;
							refCardBagViewOpenArgs.MaxPoint = DungeonPrepFlow.CalcMemoryCardTotalPoint((DungeonPrepData)(dungeonPrepPanel._data));
							eTTask3 = ((ETTask<RefCardBagView>)(((BasePanel)(dungeonPrepPanel6)).OpenViewAsync<RefCardBagView, RefCardBagViewOpenArgs>((RefCardBagViewOpenArgs)(refCardBagViewOpenArgs)))).GetAwaiter();
							if (!((ETTask<RefCardBagView>)(eTTask3)).IsCompleted)
							{
								num2 = 6;
								continue;
							}
							goto IL_09e6;
						}
						case 3:
						{
							RaidChallengeViewOpenArgs raidChallengeViewOpenArgs = new RaidChallengeViewOpenArgs
							{
								ScriptID = ((DungeonPrepPanel)(dungeonPrepPanel)).CurrentScriptID
							};
							DungeonPrepData data = dungeonPrepPanel._data;
							if (data == null)
							{
								dungeonPrepData = data;
								raidChallengeViewOpenArgs2 = raidChallengeViewOpenArgs;
								raidChallengeViewOpenArgs3 = raidChallengeViewOpenArgs;
								dungeonPrepPanel2 = dungeonPrepPanel;
								num2 = 45;
							}
							else
							{
								dungeonPrepData = data;
								raidChallengeViewOpenArgs2 = raidChallengeViewOpenArgs;
								raidChallengeViewOpenArgs3 = raidChallengeViewOpenArgs;
								dungeonPrepPanel2 = dungeonPrepPanel;
								num2 = 4;
							}
							continue;
						}
						case 34:
							((DungeonPrepPanel)(dungeonPrepPanel)).DiscardStaleTabView((Item_PrgTabBase.ETabSeq)((int)seq), (BaseView)(baseView));
							break;
						case 42:
							num = (<>1__state = 4);
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
							return;
						case 32:
							baseView = ((ETTask<RecordView>)(eTTask)).GetResult();
							goto IL_0838;
						case 39:
							{
								dungeonPrepPanel._tabOpening = (byte)(0) != 0;
								dungeonPrepPanel._tabShownView = baseView;
								break;
							}
							IL_0b02:
							initialDifficulty = num3;
							raidChallengeViewOpenArgs4 = raidChallengeViewOpenArgs5;
							raidChallengeViewOpenArgs6 = raidChallengeViewOpenArgs7;
							dungeonPrepPanel3 = dungeonPrepPanel4;
							num2 = 11;
							continue;
							IL_050c:
							num2 = 37;
							continue;
							IL_01b1:
							num2 = 32;
							continue;
							IL_0ac6:
							bagList = obj;
							refCardBagViewOpenArgs3 = refCardBagViewOpenArgs6;
							refCardBagViewOpenArgs2 = refCardBagViewOpenArgs4;
							dungeonPrepPanel7 = dungeonPrepPanel8;
							num2 = 15;
							continue;
							IL_0a20:
							num5 = num4;
							num2 = 2;
							continue;
							IL_01a5:
							num2 = 43;
							continue;
							IL_0a8a:
							onFixedRoleClick = obj3;
							teamViewOpenArgs8 = teamViewOpenArgs6;
							teamViewOpenArgs9 = teamViewOpenArgs4;
							dungeonPrepPanel17 = dungeonPrepPanel12;
							num2 = 1;
							continue;
							IL_0b3a:
							editable = num6;
							assistSkillViewOpenArgs13 = assistSkillViewOpenArgs12;
							assistSkillViewOpenArgs14 = assistSkillViewOpenArgs11;
							dungeonPrepPanel19 = dungeonPrepPanel18;
							num2 = 18;
							continue;
							IL_071a:
							num2 = 47;
							continue;
							IL_0524:
							num2 = 24;
							continue;
							IL_0838:
							num2 = 14;
							continue;
							IL_0b72:
							onFixedCardClick = obj2;
							assistSkillViewOpenArgs10 = assistSkillViewOpenArgs3;
							assistSkillViewOpenArgs9 = assistSkillViewOpenArgs;
							dungeonPrepPanel16 = dungeonPrepPanel10;
							num2 = 44;
							continue;
							IL_09e6:
							num2 = 36;
							continue;
							IL_0900:
							num2 = 35;
							continue;
							IL_0a52:
							editable2 = num7;
							teamViewOpenArgs14 = teamViewOpenArgs11;
							teamViewOpenArgs13 = teamViewOpenArgs10;
							dungeonPrepPanel24 = dungeonPrepPanel22;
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
		private struct <PreloadViewsAsync>d__42 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public DungeonPrepPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				DungeonPrepPanel dungeonPrepPanel = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 4 : 1);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 3:
						{
							dungeonPrepPanel._viewsPreloaded = (byte)(1) != 0;
							ETTask[] array = new ETTask[5];
							array[0] = ((DungeonPrepPanel)(dungeonPrepPanel)).GetViewPreloadSafe<TeamView>();
							array[1] = ((DungeonPrepPanel)(dungeonPrepPanel)).GetViewPreloadSafe<RecordView>();
							array[2] = ((DungeonPrepPanel)(dungeonPrepPanel)).GetViewPreloadSafe<RefCardBagView>();
							array[3] = ((DungeonPrepPanel)(dungeonPrepPanel)).GetViewPreloadSafe<AssistSkillView>();
							array[4] = ((DungeonPrepPanel)(dungeonPrepPanel)).GetViewPreloadSafe<RaidChallengeView>();
							eTTask = ((ETTask)(ETTaskHelper.WaitAll((array)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_0191;
						}
						case 4:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0191;
						default:
							if (!dungeonPrepPanel._viewsPreloaded)
							{
								num2 = 3;
								continue;
							}
							break;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0191:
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
		private struct <RefreshSkillEnergyAsync>d__51 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public DungeonPrepPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				DungeonPrepPanel dungeonPrepPanel = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 1 : 0);
					ETTask<NetworkResult<ZoneAssistCardInfoResp>> eTTask = default;
					NetworkResult<ZoneAssistCardInfoResp> networkResult = default;
					ZoneAssistCardInfoResp zoneAssistCardInfoResp = default;
					object obj = default;
					while (true)
					{
						object obj2;
						switch (num2)
						{
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 7:
							obj2 = null;
							goto IL_01e2;
						case 5:
						{
							ZoneAssistCardInfoResp zoneAssistCardInfoResp2 = ((NetworkResult<ZoneAssistCardInfoResp>*)((nint)(&networkResult)))->Data;
							if (zoneAssistCardInfoResp2 == null)
							{
								zoneAssistCardInfoResp = zoneAssistCardInfoResp2;
								num2 = 7;
							}
							else
							{
								zoneAssistCardInfoResp = zoneAssistCardInfoResp2;
								num2 = 8;
							}
							continue;
						}
						case 6:
							networkResult = ((ETTask<NetworkResult<ZoneAssistCardInfoResp>>)(eTTask)).GetResult();
							if (((NetworkResult<ZoneAssistCardInfoResp>*)((nint)(&networkResult)))->IsCompleteSuccess)
							{
								num2 = 5;
								continue;
							}
							break;
						case 0:
							eTTask = (ETTask<NetworkResult<ZoneAssistCardInfoResp>>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0067;
						default:
							eTTask = ((ETTask<NetworkResult<ZoneAssistCardInfoResp>>)(((NetworkComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<NetworkComponent>())).SendAsync<ZoneAssistCardInfoResp>(((uint)(51429377)), (IMsg)(new ZoneAssistCardInfoReq()), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (-652000555), (-1), (NetworkErrorHandle)(null), (NetworkReceiveErrorHandle)(null)))).GetAwaiter();
							if (!((ETTask<NetworkResult<ZoneAssistCardInfoResp>>)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_0067;
						case 8:
							obj2 = ((ZoneAssistCardInfoResp)(zoneAssistCardInfoResp)).Info;
							goto IL_01e2;
						case 4:
							if (obj != null)
							{
								num2 = 3;
								continue;
							}
							break;
						case 3:
							{
								dungeonPrepPanel._skillEnergyLoaded = (byte)(1) != 0;
								((DungeonPrepPanel)(dungeonPrepPanel)).ApplySkillEnergyInfo((ZoneAssistCardInfo)(((ZoneAssistCardInfoResp)(((NetworkResult<ZoneAssistCardInfoResp>*)((nint)(&networkResult)))->Data)).Info), (((byte)(1))) != 0);
								break;
							}
							IL_01e2:
							obj = obj2;
							num2 = 4;
							continue;
							IL_0067:
							num2 = 6;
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
		private struct <RequestNetworkAsync>d__37 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public DungeonPrepPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				DungeonPrepPanel dungeonPrepPanel = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 9 : 6);
					object obj2 = default;
					ETTask<NetworkResult<ZoneAssistCardInfoResp>> eTTask = default;
					NetworkResult<ZoneAssistCardInfoResp> networkResult = default;
					ZoneAssistCardInfoResp zoneAssistCardInfoResp = default;
					while (true)
					{
						object obj;
						switch (num2)
						{
						case 1:
							if (obj2 == null)
							{
								break;
							}
							num2 = 5;
							continue;
						case 9:
							eTTask = (ETTask<NetworkResult<ZoneAssistCardInfoResp>>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01e6;
						case 4:
						{
							ZoneAssistCardInfoResp zoneAssistCardInfoResp2 = ((NetworkResult<ZoneAssistCardInfoResp>*)((nint)(&networkResult)))->Data;
							if (zoneAssistCardInfoResp2 == null)
							{
								zoneAssistCardInfoResp = zoneAssistCardInfoResp2;
								num2 = 0;
							}
							else
							{
								zoneAssistCardInfoResp = zoneAssistCardInfoResp2;
								num2 = 3;
							}
							continue;
						}
						case 2:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 0:
							obj = null;
							goto IL_020e;
						default:
							if (dungeonPrepPanel._skillEnergyLoaded)
							{
								break;
							}
							num2 = 8;
							continue;
						case 7:
							networkResult = ((ETTask<NetworkResult<ZoneAssistCardInfoResp>>)(eTTask)).GetResult();
							if (!((NetworkResult<ZoneAssistCardInfoResp>*)((nint)(&networkResult)))->IsCompleteSuccess)
							{
								break;
							}
							num2 = 4;
							continue;
						case 8:
						{
							ZoneAssistCardInfoReq zoneAssistCardInfoReq = new ZoneAssistCardInfoReq();
							eTTask = ((ETTask<NetworkResult<ZoneAssistCardInfoResp>>)(((NetworkComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<NetworkComponent>())).SendAsync<ZoneAssistCardInfoResp>(((uint)(51429377)), (IMsg)(zoneAssistCardInfoReq), (((byte)(1))) != 0, (-652000555), (-1), (NetworkErrorHandle)(null), (NetworkReceiveErrorHandle)(null)))).GetAwaiter();
							if (!((ETTask<NetworkResult<ZoneAssistCardInfoResp>>)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_01e6;
						}
						case 3:
							obj = ((ZoneAssistCardInfoResp)(zoneAssistCardInfoResp)).Info;
							goto IL_020e;
						case 5:
							{
								dungeonPrepPanel._skillEnergyLoaded = (byte)(1) != 0;
								((DungeonPrepPanel)(dungeonPrepPanel)).ApplySkillEnergyInfo((ZoneAssistCardInfo)(((ZoneAssistCardInfoResp)(((NetworkResult<ZoneAssistCardInfoResp>*)((nint)(&networkResult)))->Data)).Info), (((byte)(1))) != 0);
								break;
							}
							IL_01e6:
							num2 = 7;
							continue;
							IL_020e:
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

		private DungeonPrepPanelMode _mode;

		private DungeonPrepData _data;

		private DungeonFlowContext _context;

		private Item_PrgTabBase.ETabSeq _currentTab;

		private int _openTabVersion;

		private bool _tabOpening;

		private BaseView _tabShownView;

		private Item_PrgTabBase.ETabSeq _openTab;

		private bool returnToLobbyOnBack;

		private DungeonPrepNavMode _navMode;

		private int _skillEnergyTotal;

		private int _skillEnergyPrivilege;

		private int _skillEnergyUsed;

		private bool _skillEnergyLoaded;

		private bool _backFromPanel;

		private bool _viewHiddenByPanelTween;

		private static readonly Item_PrgTabBase.ETabSeq[] TabSeqs;

		private PooledUIElementCollection<Item_PrgTab> Item_PrgTabList;

		private bool _prgTabsReady;

		private bool _viewsPreloaded;

		private const int TeamInsufficientTipsTextID = 300757;

		private const int AnyScriptRecordTextID = 300879;

		private bool IsPrepare => _mode == (DungeonPrepPanelMode)(0);

		private bool IsMatchCommission
		{
			get
			{
				int num = 4;
				ScenarioComponent scenarioComponent = default;
				while (true)
				{
					switch (num)
					{
					case 3:
						return (byte)(0) != 0;
					default:
						num = ((!((DungeonPrepPanel)(this)).IsPrepare) ? 1 : 2);
						break;
					case 2:
					{
						ScenarioComponent scenarioComponent2 = ((Entity)(YIUIComponent.ClientScene)).ScenarioComp();
						if (scenarioComponent2 == null)
						{
							scenarioComponent = scenarioComponent2;
							num = 3;
						}
						else
						{
							scenarioComponent = scenarioComponent2;
							num = 0;
						}
						break;
					}
					case 0:
						return ((ScenarioComponent)(scenarioComponent)).IsMatchCommission();
					case 1:
						return (byte)(0) != 0;
					}
				}
			}
		}

		private int CurrentScriptID
		{
			get
			{
				int num = 1;
				CultivationStartupData cultivationStartupData = default;
				ScenarioComponent scenarioComponent = default;
				int? num3 = default;
				while (true)
				{
					int? num4;
					switch (num)
					{
					case 4:
						num4 = null;
						goto IL_0159;
					case 7:
						num4 = ((CultivationStartupData)(cultivationStartupData)).ScriptID;
						goto IL_0159;
					case 8:
					{
						ScenarioComponent scenarioComponent2 = ((Entity)(YIUIComponent.ClientScene)).ScenarioComp();
						if (scenarioComponent2 == null)
						{
							scenarioComponent = scenarioComponent2;
							num = 4;
						}
						else
						{
							scenarioComponent = scenarioComponent2;
							num = 10;
						}
						break;
					}
					case 6:
						num = (((DungeonPrepPanel)(this)).IsPrepare ? 8 : 5);
						break;
					default:
						if (_context != null)
						{
							num = 9;
							break;
						}
						goto IL_00b3;
					case 2:
						num4 = null;
						goto IL_0159;
					case 5:
						return ExprUtility.Multiply((-1691519837), (0));
					case 10:
					{
						CultivationStartupData startupData = scenarioComponent.StartupData;
						if (startupData == null)
						{
							cultivationStartupData = startupData;
							num = 2;
						}
						else
						{
							cultivationStartupData = startupData;
							num = 7;
						}
						break;
					}
					case 9:
						if (_context.ScriptID > 0)
						{
							num = 3;
							break;
						}
						goto IL_00b3;
					case 0:
					{
						int? num2 = num3;
						return num2.GetValueOrDefault();
					}
					case 3:
						{
							return _context.ScriptID;
						}
						IL_0159:
						num3 = num4;
						num = 0;
						break;
						IL_00b3:
						num = 6;
						break;
					}
				}
			}
		}

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
			((DungeonPrepPanelBase)(this)).GetDependentRes((List<string>)(lstRes), (ParamVo)(paramVo));
			lstRes.Add("VGameUI/DungeonPrep/Prefabs/TeamView.prefab");
			lstRes.Add("VGameUI/DungeonPrep/Prefabs/RecordView.prefab");
			lstRes.Add("VGameUI/DungeonPrep/Prefabs/RefCardBagView.prefab");
			lstRes.Add("VGameUI/DungeonPrep/Prefabs/AssistSkillView.prefab");
			lstRes.Add("VGameUI/DungeonPrep/Prefabs/RaidChallengeView.prefab");
			DungeonPrepPanel.AddTeamIllustrationRes((List<string>)(lstRes), (ParamVo)(paramVo));
		}

		private static void AddTeamIllustrationRes(List<string> lstRes, ParamVo paramVo)
		{
			int num;
			if (paramVo != null)
			{
				num = 19;
				goto IL_000c;
			}
			object obj = null;
			goto IL_037b;
			IL_000c:
			int num24 = default;
			ScenarioComponent scenarioComponent = default;
			object obj17 = default;
			DungeonFlowContext dungeonFlowContext = default;
			int num15 = default;
			int num22 = default;
			int num8 = default;
			object obj5 = default;
			int num21 = default;
			int num4 = default;
			cfg.Cultivation.CCultivationScript cCultivationScript = default;
			object obj3 = default;
			object obj4 = default;
			List<IPCharacterData> list = default;
			object obj19 = default;
			object obj14 = default;
			object obj7 = default;
			DungeonPrepData dungeonPrepData = default;
			int num11 = default;
			object obj10 = default;
			object obj11 = default;
			object obj8 = default;
			int num17 = default;
			int? num16 = default;
			int num13 = default;
			CultivationStartupData cultivationStartupData = default;
			int num3 = default;
			int num5 = default;
			IPCharacterData current = default;
			while (true)
			{
				int num14;
				int num18;
				int num20;
				object obj6;
				int num6;
				int num25;
				object obj18;
				object obj16;
				object obj15;
				object obj12;
				object obj13;
				int num10;
				int num7;
				int? num9;
				switch (num)
				{
				case 23:
					num14 = num24;
					scenarioComponent = (ScenarioComponent)obj17;
					if (dungeonFlowContext != null)
					{
						num15 = num14;
						num = 7;
						continue;
					}
					goto IL_041d;
				case 20:
					num18 = num15;
					num20 = dungeonFlowContext.ScriptID;
					goto IL_0485;
				case 6:
					obj6 = ((ScenarioComponent)(scenarioComponent)).GetStartupIPCharacters();
					goto IL_0505;
				case 4:
					num6 = 0;
					goto IL_04b1;
				case 29:
					num25 = num22;
					obj18 = ((Entity)(YIUIComponent.ClientScene)).ScenarioComp();
					goto IL_03ff;
				case 13:
				{
					int num23 = num15;
					if (scenarioComponent == null)
					{
						num8 = num23;
						num = 33;
					}
					else
					{
						num8 = num23;
						num = 1;
					}
					continue;
				}
				case 16:
					obj16 = obj5;
					obj15 = null;
					goto IL_03a9;
				case 18:
					obj12 = null;
					goto IL_04e9;
				case 15:
				{
					bool flag = num21 == 0;
					if (!flag)
					{
						num22 = (flag ? 1 : 0);
						num = 34;
					}
					else
					{
						num22 = (flag ? 1 : 0);
						num = 29;
					}
					continue;
				}
				case 5:
				{
					cfg.Cultivation.CCultivationScript cCultivationScript2 = ((cfg.Cultivation.TbCultivationScript)(((Tables)(CfgManager.tables)).TbCultivationScript)).GetOrDefault((num4));
					if (cCultivationScript2 == null)
					{
						cCultivationScript = cCultivationScript2;
						num = 31;
					}
					else
					{
						cCultivationScript = cCultivationScript2;
						num = 8;
					}
					continue;
				}
				case 8:
					num6 = ((((cfg.Cultivation.CCultivationScript)(cCultivationScript)).Type == (cfg.Cultivation.EScriptType)(1)) ? 1 : 0);
					goto IL_04b1;
				case 30:
				{
					object obj2 = obj3;
					if (obj2 == null)
					{
						obj4 = obj2;
						obj5 = obj2;
						num = 16;
					}
					else
					{
						obj4 = obj2;
						obj5 = obj2;
						num = 24;
					}
					continue;
				}
				case 34:
					num25 = num22;
					obj18 = null;
					goto IL_03ff;
				case 12:
					list = (List<IPCharacterData>)obj19;
					goto IL_012e;
				case 24:
					obj16 = obj5;
					obj15 = ((DungeonPrepOpenParam)obj4).Context;
					goto IL_03a9;
				case 22:
					obj13 = DungeonPrepFlow.GetStoryTeam((DungeonFlowContext)(dungeonFlowContext));
					goto IL_04bf;
				case 2:
					obj6 = obj14;
					if (obj6 == null)
					{
						obj7 = obj6;
						num = 32;
						continue;
					}
					goto IL_0505;
				case 11:
					obj12 = dungeonPrepData.Characters;
					goto IL_04e9;
				case 28:
					if (num11 != 0)
					{
						if (dungeonFlowContext == null)
						{
							obj13 = null;
							goto IL_04bf;
						}
						num = 22;
						continue;
					}
					if (dungeonFlowContext == null)
					{
						obj12 = null;
						goto IL_04e9;
					}
					num = 3;
					continue;
				case 32:
					if (scenarioComponent == null)
					{
						obj6 = null;
						goto IL_0505;
					}
					num = 6;
					continue;
				case 21:
				{
					object obj9 = obj10;
					dungeonFlowContext = (DungeonFlowContext)obj11;
					if (obj9 == null)
					{
						obj8 = obj9;
						num = 27;
					}
					else
					{
						obj8 = obj9;
						num = 10;
					}
					continue;
				}
				case 10:
					num10 = (int)((DungeonPrepOpenParam)obj8).Mode;
					goto IL_03d5;
				case 14:
					list = (List<IPCharacterData>)obj7;
					goto IL_012e;
				case 17:
				{
					num18 = num17;
					int? num19 = num16;
					num20 = num19.GetValueOrDefault();
					goto IL_0485;
				}
				case 0:
					num7 = num13;
					num9 = ((CultivationStartupData)(cultivationStartupData)).ScriptID;
					goto IL_0467;
				case 31:
					num6 = 0;
					goto IL_04b1;
				case 7:
					num14 = num15;
					if (dungeonFlowContext.ScriptID <= 0)
					{
						goto IL_041d;
					}
					num15 = num14;
					num = 20;
					continue;
				case 9:
					num7 = num13;
					num9 = null;
					goto IL_0467;
				case 1:
				{
					int num12 = num8;
					CultivationStartupData startupData = scenarioComponent.StartupData;
					if (startupData == null)
					{
						cultivationStartupData = startupData;
						num13 = num12;
						num = 9;
					}
					else
					{
						cultivationStartupData = startupData;
						num13 = num12;
						num = 0;
					}
					continue;
				}
				case 3:
				{
					DungeonPrepData data = dungeonFlowContext.Data;
					if (data == null)
					{
						dungeonPrepData = data;
						num = 18;
					}
					else
					{
						dungeonPrepData = data;
						num = 11;
					}
					continue;
				}
				case 27:
					num10 = 0;
					goto IL_03d5;
				case 33:
					num7 = num8;
					num9 = null;
					goto IL_0467;
				case 26:
				{
					int num2 = num3;
					num4 = num5;
					num = ((num2 != 0) ? 5 : 4);
					continue;
				}
				case 25:
					{
						List<IPCharacterData>.Enumerator enumerator = list.GetEnumerator();
						try
						{
							while (true)
							{
								num = 2;
								while (true)
								{
									switch (num)
									{
									case 0:
										CharacterIllustrationHelper.AddPath((List<string>)(lstRes), (cfg.ip_character.IPCharacterEnum)((int)current.IP));
										break;
									default:
										current = enumerator.Current;
										if (current != null)
										{
											num = 0;
											continue;
										}
										break;
									case 2:
										if (enumerator.MoveNext())
										{
											num = 1;
											continue;
										}
										return;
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
					IL_04b1:
					num11 = num6;
					num = 28;
					continue;
					IL_0505:
					obj7 = obj6;
					num = 14;
					continue;
					IL_0467:
					num16 = num9;
					num17 = num7;
					num = 17;
					continue;
					IL_03d5:
					num21 = num10;
					num = 15;
					continue;
					IL_0485:
					num5 = num20;
					num3 = num18;
					num = 26;
					continue;
					IL_04e9:
					obj14 = obj12;
					num = 2;
					continue;
					IL_03a9:
					obj11 = obj15;
					obj10 = obj16;
					num = 21;
					continue;
					IL_041d:
					num15 = num14;
					num = 13;
					continue;
					IL_04bf:
					obj19 = obj13;
					num = 12;
					continue;
					IL_012e:
					if (list == null)
					{
						return;
					}
					num = 25;
					continue;
					IL_03ff:
					obj17 = obj18;
					num24 = num25;
					num = 23;
					continue;
				}
				break;
			}
			obj = ((ParamVo)(paramVo)).Get((ExprUtility.Multiply((-1691519837), (0))), (DungeonPrepOpenParam)(null));
			goto IL_037b;
			IL_037b:
			obj3 = obj;
			num = 30;
			goto IL_000c;
		}

		public void DoBackAdd(PanelInfo info)
		{
			_backFromPanel = (byte)(1) != 0;
		}

		public void DoBackClose(PanelInfo info)
		{
		}

		public void DoBackHome(PanelInfo info)
		{
		}

		[AsyncStateMachine(typeof(<EnsurePrgTabsAsync>d__28))]
		private unsafe ETTask EnsurePrgTabsAsync()
		{
			<EnsurePrgTabsAsync>d__28 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void ReplayTabAnim()
		{
			int num = 5;
			int num2 = default;
			Item_PrgTab item_PrgTab = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num = 2;
					break;
				case 2:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0070;
				case 4:
					if (num2 >= ((PooledUIElementCollection<Item_PrgTab>)(Item_PrgTabList)).Count)
					{
						return;
					}
					num = 0;
					break;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0070;
				case 0:
				{
					Item_PrgTab item_PrgTab2 = ((PooledUIElementCollection<Item_PrgTab>)(Item_PrgTabList))[(num2)];
					if (item_PrgTab2 == null)
					{
						item_PrgTab = item_PrgTab2;
						num = 1;
					}
					else
					{
						item_PrgTab = item_PrgTab2;
						num = 3;
					}
					break;
				}
				case 3:
					{
						((Item_PrgTab)(item_PrgTab)).ReplaySelectAnimation();
						goto case 1;
					}
					IL_0070:
					num = 4;
					break;
				}
			}
		}

		protected override void Initialize()
		{
			((Panel_Back)(((DungeonPrepPanelBase)(this)).u_UIPanel_Back)).SetClickBack((System.Action)(new System.Action(OnBackClick)));
			((Btn_Common_Big)(((DungeonPrepPanelBase)(this)).u_UIBtn_Confirm)).SetBtnAction((UnityAction)(new UnityAction(OnConfirmClick)));
			((Btn_Common_Big)(((DungeonPrepPanelBase)(this)).u_UIBtn_AssistSkill)).SetBtnAction((UnityAction)(new UnityAction(OnAssistSkillClick)));
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_AssistCardChange>)(new Action<Evt_AssistCardChange>(OnAssistCardChange)), (((byte)(0))) != 0);
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_CoachUpdatePrivilegeActiveState>)(new Action<Evt_CoachUpdatePrivilegeActiveState>(OnCoachPrivilegeChanged)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
			((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).RegisterEvent((Action<Evt_NewbieGuideFindTargetUI>)(new Action<Evt_NewbieGuideFindTargetUI>(OnFindGuideTarget)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
			Item_PrgTabList = ((YIUIAsyncObjectPoolManager)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).AsyncPoolMgr)).CreateCollection<Item_PrgTab>((UIBase)(this), (5));
			((ETTask)(((DungeonPrepPanel)(this)).PreloadViewsAsync())).Coroutine();
			((DungeonPrepPanel)(this)).InitReBindSound();
		}

		protected override void OnDestroy()
		{
			int num = 7;
			EventDispatcherComponent eventDispatcherComponent5 = default;
			EventDispatcherComponent eventDispatcherComponent3 = default;
			Scene scene2 = default;
			Scene scene = default;
			EventDispatcherComponent eventDispatcherComponent = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					((EventDispatcherComponent)(eventDispatcherComponent5)).UnRegisterEvent((Action<Evt_CoachUpdatePrivilegeActiveState>)(new Action<Evt_CoachUpdatePrivilegeActiveState>(OnCoachPrivilegeChanged)));
					goto case 8;
				case 6:
					((EventDispatcherComponent)(eventDispatcherComponent3)).UnRegisterEvent((Action<Evt_AssistCardChange>)(new Action<Evt_AssistCardChange>(OnAssistCardChange)));
					goto case 2;
				case 8:
				case 11:
					num = 4;
					break;
				case 1:
					return;
				case 0:
				{
					Scene clientScene = YIUIComponent.ClientScene;
					if (clientScene == null)
					{
						scene2 = clientScene;
						num = 8;
					}
					else
					{
						scene2 = clientScene;
						num = 9;
					}
					break;
				}
				case 9:
				{
					EventDispatcherComponent eventDispatcherComponent4 = ((Entity)(scene2)).GetComponent<EventDispatcherComponent>();
					if (eventDispatcherComponent4 == null)
					{
						eventDispatcherComponent5 = eventDispatcherComponent4;
						num = 11;
					}
					else
					{
						eventDispatcherComponent5 = eventDispatcherComponent4;
						num = 5;
					}
					break;
				}
				case 2:
				case 3:
					num = 0;
					break;
				default:
				{
					Scene clientScene2 = YIUIComponent.ClientScene;
					if (clientScene2 == null)
					{
						scene = clientScene2;
						num = 3;
					}
					else
					{
						scene = clientScene2;
						num = 12;
					}
					break;
				}
				case 4:
				{
					EventDispatcherComponent eventDispatcherComponent6 = YIUIComponent.EventDispatcher;
					if (eventDispatcherComponent6 == null)
					{
						eventDispatcherComponent = eventDispatcherComponent6;
						num = 1;
					}
					else
					{
						eventDispatcherComponent = eventDispatcherComponent6;
						num = 10;
					}
					break;
				}
				case 12:
				{
					EventDispatcherComponent eventDispatcherComponent2 = ((Entity)(scene)).GetComponent<EventDispatcherComponent>();
					if (eventDispatcherComponent2 == null)
					{
						eventDispatcherComponent3 = eventDispatcherComponent2;
						num = 2;
					}
					else
					{
						eventDispatcherComponent3 = eventDispatcherComponent2;
						num = 6;
					}
					break;
				}
				case 10:
					((EventDispatcherComponent)(eventDispatcherComponent)).UnRegisterEvent((Action<Evt_NewbieGuideFindTargetUI>)(new Action<Evt_NewbieGuideFindTargetUI>(OnFindGuideTarget)));
					return;
				}
			}
		}

		protected override void OnOpenTweenStart()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					((BasePanel)(this)).OnOpenTweenStart();
					if (!((DungeonPrepPanel)(this)).IsPrepare)
					{
						return;
					}
					break;
				case 0:
					DungeonNewbieGuide.TryTriggerOnPrepOpened(((((DungeonPrepPanel)(this)).IsStoryScript() ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
				num = 0;
			}
		}

		private void NotifyGuideTabShown(Item_PrgTabBase.ETabSeq seq)
		{
			int num = 4;
			DungeonFlowContext dungeonFlowContext = default;
			DungeonGuideFlow dungeonGuideFlow = default;
			int num3 = default;
			cfg.Cultivation.CCultivationScript cCultivationScript = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 9:
					DungeonNewbieGuide.TryTriggerOnSpaceTabShown();
					return;
				default:
					if (!((DungeonPrepPanel)(this)).IsPrepare)
					{
						return;
					}
					num = 8;
					break;
				case 6:
					num = ((seq != (Item_PrgTabBase.ETabSeq)2) ? 10 : 9);
					break;
				case 8:
					if (_currentTab != seq)
					{
						return;
					}
					num = 2;
					break;
				case 12:
				case 14:
					num = 6;
					break;
				case 7:
				{
					DungeonGuideFlow guideFlow = dungeonFlowContext.GuideFlow;
					if (guideFlow == null)
					{
						dungeonGuideFlow = guideFlow;
						num = 14;
					}
					else
					{
						dungeonGuideFlow = guideFlow;
						num = 0;
					}
					break;
				}
				case 1:
					if (num3 != 0)
					{
						num = 13;
						break;
					}
					return;
				case 13:
					DungeonNewbieGuide.TryTriggerOnRecordTabShown(((((DungeonPrepPanel)(this)).IsMatchCommission ? ((byte)1) : ((byte)0))) != 0);
					return;
				case 5:
				{
					cfg.Cultivation.CCultivationScript cCultivationScript2 = ((cfg.Cultivation.TbCultivationScript)(((Tables)(CfgManager.tables)).TbCultivationScript)).GetOrDefault((((DungeonPrepPanel)(this)).CurrentScriptID));
					if (cCultivationScript2 == null)
					{
						cCultivationScript = cCultivationScript2;
						num = 3;
					}
					else
					{
						cCultivationScript = cCultivationScript2;
						num = 11;
					}
					break;
				}
				case 2:
				{
					DungeonFlowContext context = _context;
					if (context == null)
					{
						dungeonFlowContext = context;
						num = 12;
					}
					else
					{
						dungeonFlowContext = context;
						num = 7;
					}
					break;
				}
				case 11:
					num2 = ((((cfg.Cultivation.CCultivationScript)(cCultivationScript)).Type == (cfg.Cultivation.EScriptType)2) ? 1 : 0);
					goto IL_01f4;
				case 10:
					if (seq == (Item_PrgTabBase.ETabSeq)ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 5;
						break;
					}
					return;
				case 0:
					((DungeonGuideFlow)(dungeonGuideFlow)).OnTabShown((Item_PrgTabBase.ETabSeq)((int)seq));
					goto case 12;
				case 3:
					{
						num2 = 0;
						goto IL_01f4;
					}
					IL_01f4:
					num3 = num2;
					num = 1;
					break;
				}
			}
		}

		protected override void OnEnable()
		{
						goto __obf_state_653_default;
			__obf_state_653_default:
				((DungeonPrepPanel)(this)).RefreshSkillNumText();
				if (_backFromPanel)
				{
					goto __obf_state_653_1;
				}
				goto IL_007e;
			__obf_state_653_1:
				((DungeonPrepPanel)(this)).ReplayTabAnim();
				((DungeonPrepPanel)(this)).ReplayCurrentViewShow();
				((DungeonPrepPanel)(this)).NotifyGuideTabShown((Item_PrgTabBase.ETabSeq)((int)_currentTab));
				((DungeonPrepPanel)(this)).RefreshBottomBar();
				((DungeonPrepPanel)(this)).RefreshCurrentViewCommissionTips();
				goto IL_007e;
			__obf_state_653_2:
				{
					_backFromPanel = (byte)(0) != 0;
					return;
				}
			IL_007e:
				goto __obf_state_653_2;


		}

		[AsyncStateMachine(typeof(<OnCloseTween>d__35))]
		protected unsafe override ETTask OnCloseTween()
		{
			<OnCloseTween>d__35 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void ReplayCurrentViewShow()
		{
			BaseView baseView = default;
						goto __obf_state_654_default;
			__obf_state_654_default:
				if (!_viewHiddenByPanelTween)
				{
					return;
				}
				goto __obf_state_654_2;
			__obf_state_654_3:
				if (!((UIBase)(baseView)).ActiveSelf)
				{
					return;
				}
				goto __obf_state_654_1;
			__obf_state_654_2:
				_viewHiddenByPanelTween = (byte)(0) != 0;
				baseView = u_CurrentOpenView;
				if (baseView != null)
				{
					goto __obf_state_654_3;
				}
				return;
			__obf_state_654_1:
				((ETTask)(((UIBase)(baseView)).PlayByAnimEventShow())).Coroutine();
				return;


		}

		[AsyncStateMachine(typeof(<RequestNetworkAsync>d__37))]
		public unsafe override ETTask RequestNetworkAsync()
		{
			<RequestNetworkAsync>d__37 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnOpen>d__38))]
		protected unsafe override ETTask<bool> OnOpen()
		{
			<OnOpen>d__38 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnOpen>d__39))]
		public unsafe ETTask<bool> OnOpen(DungeonPrepOpenParam param)
		{
			<OnOpen>d__39 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.param = param;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void InitReBindSound()
		{
			((Btn_Common_Big)(((DungeonPrepPanelBase)(this)).u_UIBtn_AssistSkill)).SetBtnAudio((30014));
		}

		[AsyncStateMachine(typeof(<PreloadViewsAsync>d__42))]
		private unsafe ETTask PreloadViewsAsync()
		{
			<PreloadViewsAsync>d__42 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<GetViewPreloadSafe>d__43<>))]
		private unsafe ETTask GetViewPreloadSafe<T>() where T : BaseView, new()
		{
			<GetViewPreloadSafe>d__43<T> stateMachine = default;
			stateMachine.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			stateMachine.<>4__this = this;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&stateMachine.<>t__builder)))->Task;
		}

		private void OnBackClick()
		{
			int num = 3;
			DungeonGuideFlow dungeonGuideFlow = default;
			Item_PrgTabBase.ETabSeq? eTabSeq = default;
			bool? flag3 = default;
			int num3 = default;
			DungeonFlowContext dungeonFlowContext = default;
			while (true)
			{
				bool? flag;
				int num2;
				switch (num)
				{
				case 11:
					flag = ((DungeonGuideFlow)(dungeonGuideFlow)).CanSwitchTab;
					goto IL_0255;
				case 8:
					((ETTask)(((DungeonPrepPanel)(this)).OpenTab((Item_PrgTabBase.ETabSeq)((int)eTabSeq.Value)))).Coroutine();
					return;
				case 10:
					num2 = 1;
					goto IL_0262;
				case 9:
				{
					bool? flag2 = flag3;
					if (!flag2.HasValue)
					{
						num = 10;
						break;
					}
					num2 = ((flag2 == true) ? 1 : 0);
					goto IL_0262;
				}
				case 13:
					eTabSeq = ((DungeonPrepPanel)(this)).FindPrevUnlockTab((Item_PrgTabBase.ETabSeq)((int)_currentTab));
					if (eTabSeq.HasValue)
					{
						num = 8;
						break;
					}
					goto IL_0067;
				case 12:
					flag = null;
					goto IL_0255;
				case 0:
					flag = null;
					goto IL_0255;
				case 15:
					if (((DungeonPrepPanel)(this)).IsPrepare)
					{
						num = 1;
						break;
					}
					goto IL_0067;
				case 2:
					DungeonPrepFlow.ReturnToLobby();
					return;
				case 6:
					if (num3 != 0)
					{
						num = 13;
						break;
					}
					goto IL_0067;
				case 1:
				{
					DungeonFlowContext context = _context;
					if (context == null)
					{
						dungeonFlowContext = context;
						num = 0;
					}
					else
					{
						dungeonFlowContext = context;
						num = 14;
					}
					break;
				}
				case 14:
				{
					DungeonGuideFlow guideFlow = dungeonFlowContext.GuideFlow;
					if (guideFlow == null)
					{
						dungeonGuideFlow = guideFlow;
						num = 12;
					}
					else
					{
						dungeonGuideFlow = guideFlow;
						num = 11;
					}
					break;
				}
				default:
					num = ((_navMode == (DungeonPrepNavMode)ExprUtility.Xor((-2097817526), (-2097817525))) ? 5 : 15);
					break;
				case 5:
					((ETTask)(((BasePanel)(this)).CloseAsync((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (EWindowCloseOption)(0)))).Coroutine();
					return;
				case 7:
					num = (returnToLobbyOnBack ? 2 : 4);
					break;
				case 4:
					{
						((ETTask)(((BasePanel)(this)).CloseAsync((((byte)(1))) != 0, (((byte)(0))) != 0, (EWindowCloseOption)(0)))).Coroutine();
						return;
					}
					IL_0067:
					num = 7;
					break;
					IL_0255:
					flag3 = flag;
					num = 9;
					break;
					IL_0262:
					num3 = num2;
					num = 6;
					break;
				}
			}
		}

		private void OnConfirmClick()
		{
			int num = 6;
			DungeonFlowContext dungeonFlowContext = default;
			Item_PrgTabBase.ETabSeq? eTabSeq = default;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((!CommissionPrepUtil.IsRunning()) ? 4 : 3);
					break;
				case 2:
					DungeonNewbieGuide.FireComplete((string)("DungeonPrep_confirmBtn_click"));
					num = ((_navMode == (DungeonPrepNavMode)(1)) ? 12 : 0);
					break;
				case 8:
				{
					string text = Lang.GetText((300757), (((byte)(0))) != 0);
					int num2 = 0;
					int num3 = 0;
					TraceRt.ViewEnter((ExprUtility.Add((654326925), (-153250739))));
					UIHelper.ShowTips((string)(text), (TipsMode)(num2), (num3));
					TraceRt.ViewExit();
					return;
				}
				case 11:
					((ETTask)(((DungeonPrepPanel)(this)).OpenDungeonSummaryAsync())).Coroutine();
					return;
				case 9:
					((HashSet<Item_PrgTabBase.ETabSeq>)(dungeonFlowContext.ConfirmedTabs)).Add((Item_PrgTabBase.ETabSeq)((int)_currentTab));
					goto case 7;
				case 1:
				{
					DungeonFlowContext context = _context;
					if (context == null)
					{
						dungeonFlowContext = context;
						num = 7;
					}
					else
					{
						dungeonFlowContext = context;
						num = 9;
					}
					break;
				}
				case 7:
					num = 2;
					break;
				case 0:
					eTabSeq = ((DungeonPrepPanel)(this)).FindNextUnlockTab((Item_PrgTabBase.ETabSeq)((int)_currentTab));
					num = ((!eTabSeq.HasValue) ? 11 : 5);
					break;
				case 12:
					((ETTask)(((BasePanel)(this)).CloseAsync((((byte)(1))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (EWindowCloseOption)(0)))).Coroutine();
					return;
				case 10:
					if (((DungeonPrepPanel)(this)).IsTeamInsufficient())
					{
						num = 8;
						break;
					}
					goto IL_01df;
				case 3:
					((DungeonPrepPanel)(this)).ShowCancelCommissionPopup();
					return;
				case 4:
					if (_currentTab == Item_PrgTabBase.ETabSeq.Team)
					{
						num = 10;
						break;
					}
					goto IL_01df;
				case 5:
					{
						((ETTask)(((DungeonPrepPanel)(this)).OpenTab((Item_PrgTabBase.ETabSeq)((int)eTabSeq.Value)))).Coroutine();
						return;
					}
					IL_01df:
					num = 1;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<OpenDungeonSummaryAsync>d__46))]
		private unsafe ETTask OpenDungeonSummaryAsync()
		{
			<OpenDungeonSummaryAsync>d__46 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void OnAssistSkillClick()
		{
			int num = 1;
			RubbingAssistOpenParam rubbingAssistOpenParam5 = default;
			RubbingAssistOpenParam rubbingAssistOpenParam6 = default;
			object boardEquippedCards = default;
			RubbingAssistOpenParam rubbingAssistOpenParam4 = default;
			RubbingAssistOpenParam rubbingAssistOpenParam3 = default;
			RubbingAssistOpenParam rubbingAssistOpenParam10 = default;
			RubbingAssistOpenParam rubbingAssistOpenParam12 = default;
			object obj5 = default;
			DungeonPrepData dungeonPrepData = default;
			object obj = default;
			while (true)
			{
				object obj2;
				RubbingAssistOpenParam rubbingAssistOpenParam7;
				RubbingAssistOpenParam rubbingAssistOpenParam8;
				object obj3;
				RubbingAssistOpenParam rubbingAssistOpenParam9;
				RubbingAssistOpenParam rubbingAssistOpenParam11;
				object obj4;
				switch (num)
				{
				case 3:
					obj2 = rubbingAssistOpenParam5;
					rubbingAssistOpenParam6.BoardEquippedCards = (List<Item_AssistCardData>)boardEquippedCards;
					goto IL_0202;
				case 11:
					if (((DungeonPrepPanel)(this)).IsPrepare)
					{
						num = 4;
						break;
					}
					goto IL_010f;
				case 9:
					if (((DungeonPrepPanel)(this)).IsPrepare)
					{
						obj2 = null;
						goto IL_0202;
					}
					num = 6;
					break;
				case 4:
					if (((DungeonPrepPanel)(this)).IsStoryScript())
					{
						num = 0;
						break;
					}
					goto IL_010f;
				case 12:
					rubbingAssistOpenParam7 = rubbingAssistOpenParam4;
					rubbingAssistOpenParam8 = rubbingAssistOpenParam3;
					obj3 = null;
					goto IL_01cf;
				case 8:
					rubbingAssistOpenParam9 = rubbingAssistOpenParam5;
					rubbingAssistOpenParam11 = rubbingAssistOpenParam6;
					obj4 = new List<Item_AssistCardData>();
					goto IL_01f1;
				case 7:
					rubbingAssistOpenParam9 = rubbingAssistOpenParam10;
					rubbingAssistOpenParam11 = rubbingAssistOpenParam12;
					obj4 = obj5;
					if (obj4 == null)
					{
						boardEquippedCards = obj4;
						rubbingAssistOpenParam6 = rubbingAssistOpenParam11;
						rubbingAssistOpenParam5 = rubbingAssistOpenParam9;
						num = 8;
						break;
					}
					goto IL_01f1;
				case 2:
					rubbingAssistOpenParam7 = rubbingAssistOpenParam4;
					rubbingAssistOpenParam8 = rubbingAssistOpenParam3;
					obj3 = dungeonPrepData.SkillAssistCards;
					goto IL_01cf;
				case 0:
					((DungeonPrepPanel)(this)).OnStoryFixedProtocolClick();
					return;
				case 6:
				{
					RubbingAssistOpenParam rubbingAssistOpenParam2 = new RubbingAssistOpenParam();
					DungeonPrepData data = _data;
					if (data == null)
					{
						dungeonPrepData = data;
						rubbingAssistOpenParam3 = rubbingAssistOpenParam2;
						rubbingAssistOpenParam4 = rubbingAssistOpenParam2;
						num = 12;
					}
					else
					{
						dungeonPrepData = data;
						rubbingAssistOpenParam3 = rubbingAssistOpenParam2;
						rubbingAssistOpenParam4 = rubbingAssistOpenParam2;
						num = 2;
					}
					break;
				}
				default:
					num = ((!((DungeonPrepPanel)(this)).IsMatchCommission) ? 11 : 10);
					break;
				case 10:
				{
					string text = Lang.GetText((300755), (((byte)(0))) != 0);
					int num2 = 0;
					int num3 = ExprUtility.Multiply((-1691519837), (0));
					TraceRt.ViewEnter((403575835));
					UIHelper.ShowTips((string)(text), (TipsMode)(num2), (num3));
					TraceRt.ViewExit();
					return;
				}
				case 5:
					{
						RubbingAssistOpenParam rubbingAssistOpenParam = (RubbingAssistOpenParam)obj;
						((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<RubbingAssistPanel, RubbingAssistOpenParam>((RubbingAssistOpenParam)(rubbingAssistOpenParam), (EWindowOpenOption)(0)))).Coroutine();
						return;
					}
					IL_0202:
					obj = obj2;
					num = 5;
					break;
					IL_010f:
					num = 9;
					break;
					IL_01f1:
					boardEquippedCards = obj4;
					rubbingAssistOpenParam6 = rubbingAssistOpenParam11;
					rubbingAssistOpenParam5 = rubbingAssistOpenParam9;
					num = 3;
					break;
					IL_01cf:
					obj5 = obj3;
					rubbingAssistOpenParam12 = rubbingAssistOpenParam8;
					rubbingAssistOpenParam10 = rubbingAssistOpenParam7;
					num = 7;
					break;
				}
			}
		}

		private void OnAssistCardChange(Evt_AssistCardChange evt)
		{
			int num = 4;
			DungeonPrepPanel dungeonPrepPanel3 = default;
			ZoneAssistCardInfo zoneAssistCardInfo3 = default;
			DungeonPrepPanel dungeonPrepPanel = default;
			ZoneAssistCardInfo zoneAssistCardInfo = default;
			int num2 = default;
			while (true)
			{
				DungeonPrepPanel dungeonPrepPanel2;
				ZoneAssistCardInfo zoneAssistCardInfo2;
				int num3;
				switch (num)
				{
				case 1:
					dungeonPrepPanel2 = dungeonPrepPanel3;
					zoneAssistCardInfo2 = zoneAssistCardInfo3;
					num3 = ((((RepeatedField<ZoneAssistCardCardInfo>)(((ZoneAssistCardInfo)(evt.Info)).CardList)).Count > 0) ? 1 : 0);
					goto IL_00ac;
				default:
					if (evt.Info == null)
					{
						return;
					}
					num = 2;
					break;
				case 2:
				{
					ZoneAssistCardInfo info = evt.Info;
					if (((ZoneAssistCardInfo)(evt.Info)).CardList != null)
					{
						zoneAssistCardInfo3 = info;
						dungeonPrepPanel3 = this;
						num = 1;
					}
					else
					{
						zoneAssistCardInfo3 = info;
						dungeonPrepPanel3 = this;
						num = 3;
					}
					break;
				}
				case 3:
					dungeonPrepPanel2 = dungeonPrepPanel3;
					zoneAssistCardInfo2 = zoneAssistCardInfo3;
					num3 = 0;
					goto IL_00ac;
				case 0:
					{
						((DungeonPrepPanel)(dungeonPrepPanel)).ApplySkillEnergyInfo((ZoneAssistCardInfo)(zoneAssistCardInfo), (((byte)num2)) != 0);
						return;
					}
					IL_00ac:
					num2 = num3;
					zoneAssistCardInfo = zoneAssistCardInfo2;
					dungeonPrepPanel = dungeonPrepPanel2;
					num = 0;
					break;
				}
			}
		}

		private void ApplySkillEnergyInfo(ZoneAssistCardInfo info, bool updateUsed = true)
		{
						goto __obf_state_655_default;
			__obf_state_655_0:
				_skillEnergyUsed = AssistCardHelper.CalcSkillEnergyUsed((ZoneAssistCardInfo)(info));
				goto IL_0064;
			__obf_state_655_default:
				_skillEnergyTotal = ((ZoneAssistCardInfo)(info)).EneryTotal;
				_skillEnergyPrivilege = ((ZoneAssistCardInfo)(info)).EneryPrivilege;
				if (updateUsed)
				{
					goto __obf_state_655_0;
				}
				goto IL_0064;
			__obf_state_655_1:
				{
					((DungeonPrepPanel)(this)).RefreshSkillNumText();
					return;
				}
			IL_0064:
				goto __obf_state_655_1;


		}

		private void OnCoachPrivilegeChanged(Evt_CoachUpdatePrivilegeActiveState evt)
		{
			_skillEnergyLoaded = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			((ETTask)(((DungeonPrepPanel)(this)).RefreshSkillEnergyAsync())).Coroutine();
		}

		[AsyncStateMachine(typeof(<RefreshSkillEnergyAsync>d__51))]
		private unsafe ETTask RefreshSkillEnergyAsync()
		{
			<RefreshSkillEnergyAsync>d__51 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void TryOpenTab(Item_PrgTabBase.ETabSeq seq)
		{
			int num = 12;
			DungeonFlowContext dungeonFlowContext = default;
			DungeonGuideFlow dungeonGuideFlow = default;
			object obj2 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 10:
				{
					string text = Lang.GetText((ExprUtility.Add((-151392157), (151692893))), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					int num2 = ExprUtility.Multiply((-1691519837), (0));
					int num3 = 0;
					TraceRt.ViewEnter((1141591));
					UIHelper.ShowTips((string)(text), (TipsMode)(num2), (num3));
					TraceRt.ViewExit();
					return;
				}
				case 8:
				{
					string text2 = Lang.GetText((300757), (((byte)(0))) != 0);
					int num6 = ExprUtility.Multiply((-1691519837), (0));
					int num7 = 0;
					TraceRt.ViewEnter((ExprUtility.Xor((1618005568), (1961352263))));
					UIHelper.ShowTips((string)(text2), (TipsMode)(num6), (num7));
					TraceRt.ViewExit();
					return;
				}
				case 16:
					if (((UIBase)(_tabShownView)).ActiveSelf)
					{
						return;
					}
					goto IL_023d;
				case 3:
					if (seq != _currentTab)
					{
						num = 13;
						break;
					}
					goto IL_020d;
				case 17:
					if (_tabOpening)
					{
						return;
					}
					num = 0;
					break;
				case 11:
				{
					DungeonFlowContext context = _context;
					if (context == null)
					{
						dungeonFlowContext = context;
						num = 1;
					}
					else
					{
						dungeonFlowContext = context;
						num = 2;
					}
					break;
				}
				case 14:
					num = (((DungeonPrepPanel)(this)).IsTabEnterable((Item_PrgTabBase.ETabSeq)((int)seq)) ? 6 : 7);
					break;
				case 9:
					dungeonGuideFlow = (DungeonGuideFlow)obj2;
					if (seq != _currentTab)
					{
						num = 5;
						break;
					}
					goto IL_02c8;
				default:
					if (seq == _currentTab)
					{
						num = 17;
						break;
					}
					goto IL_023d;
				case 1:
					obj = null;
					goto IL_0323;
				case 5:
					if (((DungeonPrepPanel)(this)).IsPrepare && dungeonGuideFlow != null)
					{
						num = 4;
						break;
					}
					goto IL_02c8;
				case 7:
				{
					int num4 = ExprUtility.Multiply((-1691519837), (0));
					int num5 = 0;
					TraceRt.ViewEnter((403573548));
					UIHelper.ShowTips((string)("该页签未开放"), (TipsMode)(num4), (num5));
					TraceRt.ViewExit();
					return;
				}
				case 4:
					if (!((DungeonGuideFlow)(dungeonGuideFlow)).CanSwitchTab)
					{
						num = 10;
						break;
					}
					goto IL_02c8;
				case 0:
					if (_tabShownView != null)
					{
						num = 16;
						break;
					}
					goto IL_023d;
				case 2:
					obj = dungeonFlowContext.GuideFlow;
					goto IL_0323;
				case 13:
					if (_currentTab == Item_PrgTabBase.ETabSeq.Team)
					{
						num = 15;
						break;
					}
					goto IL_020d;
				case 15:
					if (((DungeonPrepPanel)(this)).IsTeamInsufficient())
					{
						num = 8;
						break;
					}
					goto IL_020d;
				case 6:
					{
						DungeonNewbieGuide.FireComplete((string)("DungeonPrep_tab" + ExprUtility.Add(((int)seq), (ExprUtility.Xor((-2097817526), (-2097817525))))));
						((ETTask)(((DungeonPrepPanel)(this)).OpenTab((Item_PrgTabBase.ETabSeq)((int)seq)))).Coroutine();
						return;
					}
					IL_020d:
					num = 14;
					break;
					IL_023d:
					num = 11;
					break;
					IL_0323:
					obj2 = obj;
					num = 9;
					break;
					IL_02c8:
					num = 3;
					break;
				}
			}
		}

		private bool IsTeamInsufficient()
		{
			int num = 0;
			DungeonPrepData dungeonPrepData = default;
			List<IPCharacterData> list = default;
			object obj2 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 5:
					if (!((DungeonPrepPanel)(this)).IsStoryScript())
					{
						num = 2;
						break;
					}
					goto IL_007e;
				case 1:
					obj = dungeonPrepData.Characters;
					goto IL_00d7;
				case 2:
				{
					DungeonPrepData data = _data;
					if (data == null)
					{
						dungeonPrepData = data;
						num = 6;
					}
					else
					{
						dungeonPrepData = data;
						num = 1;
					}
					break;
				}
				case 3:
					list = (List<IPCharacterData>)obj2;
					num = ((list != null) ? 8 : 7);
					break;
				case 4:
					return (byte)(0) != 0;
				default:
					if (((DungeonPrepPanel)(this)).IsPrepare)
					{
						num = 5;
						break;
					}
					goto IL_007e;
				case 6:
					obj = null;
					goto IL_00d7;
				case 8:
					return list.Count < TeamEntity.MaxMemberCnt;
				case 7:
					{
						return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					}
					IL_007e:
					num = 4;
					break;
					IL_00d7:
					obj2 = obj;
					num = 3;
					break;
				}
			}
		}

		private EDungeonTabAccess GetTabAccess(Item_PrgTabBase.ETabSeq seq)
		{
			return DungeonPrepFlow.GetTabAccess((DungeonFlowContext)(_context), (((DungeonPrepPanel)(this)).CurrentScriptID), (Item_PrgTabBase.ETabSeq)((int)seq));
		}

		private bool IsTabEnterable(Item_PrgTabBase.ETabSeq seq)
		{
			return ((DungeonPrepPanel)(this)).GetTabAccess((Item_PrgTabBase.ETabSeq)((int)seq)) == (EDungeonTabAccess)ExprUtility.Multiply((-1691519837), (0));
		}

		private Item_PrgTabBase.ETabSeq? FindNextUnlockTab(Item_PrgTabBase.ETabSeq current)
		{
			int num = 0;
			int num2 = default;
			Item_PrgTabBase.ETabSeq eTabSeq = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num = ((num2 <= 4) ? 5 : 1);
					break;
				case 4:
					return eTabSeq;
				case 5:
					eTabSeq = (Item_PrgTabBase.ETabSeq)num2;
					num = (((DungeonPrepPanel)(this)).IsTabEnterable((Item_PrgTabBase.ETabSeq)((int)eTabSeq)) ? 4 : 3);
					break;
				default:
					num2 = (int)(current + ExprUtility.Xor((-2097817526), (-2097817525)));
					goto IL_0046;
				case 3:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0046;
				case 1:
					{
						return null;
					}
					IL_0046:
					num = 2;
					break;
				}
			}
		}

		private Item_PrgTabBase.ETabSeq? FindPrevUnlockTab(Item_PrgTabBase.ETabSeq current)
		{
			int num = 4;
			int num2 = default;
			Item_PrgTabBase.ETabSeq eTabSeq = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num2 -= ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_009e;
				case 0:
					num = ((num2 >= 0) ? 3 : 5);
					break;
				case 3:
					eTabSeq = (Item_PrgTabBase.ETabSeq)num2;
					num = ((!((DungeonPrepPanel)(this)).IsTabEnterable((Item_PrgTabBase.ETabSeq)((int)eTabSeq))) ? 1 : 2);
					break;
				default:
					num2 = (int)(current - (1));
					goto IL_009e;
				case 2:
					return eTabSeq;
				case 5:
					{
						return null;
					}
					IL_009e:
					num = 0;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<OpenTab>d__59))]
		private unsafe ETTask OpenTab(Item_PrgTabBase.ETabSeq seq)
		{
			<OpenTab>d__59 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.seq = seq;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void DiscardStaleTabView(Item_PrgTabBase.ETabSeq staleSeq, BaseView staleView)
		{
			if (staleView == null)
			{
				return;
			}
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 3:
					u_CurrentOpenView = null;
					return;
				default:
					if (staleSeq == _currentTab)
					{
						return;
					}
					num = 0;
					break;
				case 4:
					((UIBase)(_tabShownView)).SetActive((((byte)(1))) != 0);
					u_CurrentOpenView = _tabShownView;
					return;
				case 2:
					if (u_CurrentOpenView == staleView)
					{
						num = 3;
						break;
					}
					return;
				case 0:
					((UIBase)(staleView)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					num = ((_tabShownView == null) ? 2 : 4);
					break;
				}
			}
		}

		private void RefreshBottomBar()
		{
			int num = 0;
			Btn_Common_Big btn_Common_Big3 = default;
			GameObject gameObject4 = default;
			int num5 = default;
			GameObject gameObject2 = default;
			Btn_Common_Big btn_Common_Big = default;
			int num2 = default;
			while (true)
			{
				GameObject gameObject3;
				int num4;
				Btn_Common_Big btn_Common_Big2;
				int num3;
				switch (num)
				{
				case 10:
					((Btn_Common_Big)(((DungeonPrepPanelBase)(this)).u_UIBtn_Confirm)).SetBtnName((string)(Lang.GetText((300743), (((byte)(0))) != 0)));
					((Btn_Common_Big)(((DungeonPrepPanelBase)(this)).u_UIBtn_Confirm)).SetBtnState((Btn_Common_Big.EBtn_Cultivation_BigState)(ExprUtility.Xor((-2097817526), (-2097817525))));
					((Btn_Common_Big)(((DungeonPrepPanelBase)(this)).u_UIBtn_Confirm)).SetBtnAudio((ExprUtility.Multiply((-1691519837), (0))));
					return;
				case 6:
					((UIBase)(((DungeonPrepPanelBase)(this)).u_UIBtn_Confirm)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					num = (CommissionPrepUtil.IsRunning() ? 10 : 8);
					break;
				case 8:
				{
					((Btn_Common_Big)(((DungeonPrepPanelBase)(this)).u_UIBtn_Confirm)).SetBtnName((string)("确定选择"));
					((Btn_Common_Big)(((DungeonPrepPanelBase)(this)).u_UIBtn_Confirm)).SetBtnAudio((30008));
					Btn_Common_Big btn_Common_Big4 = ((DungeonPrepPanelBase)(this)).u_UIBtn_Confirm;
					if (!((DungeonPrepPanel)(this)).IsCurrentTabConfigured())
					{
						btn_Common_Big3 = btn_Common_Big4;
						num = 9;
					}
					else
					{
						btn_Common_Big3 = btn_Common_Big4;
						num = 1;
					}
					break;
				}
				case 4:
					((GameObject)(gameObject4)).SetActive((((byte)num5)) != 0);
					num = (((DungeonPrepPanel)(this)).IsPrepare ? 6 : 2);
					break;
				case 5:
					gameObject3 = gameObject2;
					num4 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_027f;
				case 7:
					gameObject3 = gameObject2;
					num4 = (DungeonNewbieGuide.IsProtocolSkillUnlocked() ? 1 : 0);
					goto IL_027f;
				case 2:
					((UIBase)(((DungeonPrepPanelBase)(this)).u_UIBtn_Confirm)).SetActive((((byte)(0))) != 0);
					return;
				case 9:
					btn_Common_Big2 = btn_Common_Big3;
					num3 = 3;
					goto IL_02a6;
				default:
				{
					CultivationViewUtil.RefreshMatchCommissionTips((RectTransform)(((DungeonPrepPanelBase)(this)).u_ComCommissionTipsRectTransform));
					((DungeonPrepPanel)(this)).RefreshAssistSkillBtn();
					GameObject gameObject = ((UnityEngine.Component)(((DungeonPrepPanelBase)(this)).u_ComNode_SkillNumRectTransform)).gameObject;
					if (_currentTab == (Item_PrgTabBase.ETabSeq)(4))
					{
						gameObject2 = gameObject;
						num = 7;
					}
					else
					{
						gameObject2 = gameObject;
						num = 5;
					}
					break;
				}
				case 1:
					btn_Common_Big2 = btn_Common_Big3;
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_02a6;
				case 3:
					{
						((Btn_Common_Big)(btn_Common_Big)).SetBtnState((Btn_Common_Big.EBtn_Cultivation_BigState)(num2));
						return;
					}
					IL_02a6:
					num2 = num3;
					btn_Common_Big = btn_Common_Big2;
					num = 3;
					break;
					IL_027f:
					num5 = num4;
					gameObject4 = gameObject3;
					num = 4;
					break;
				}
			}
		}

		private bool IsCurrentTabConfigured()
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 1:
					return (byte)(0) != 0;
				case 0:
					return DungeonPrepFlow.GetTabState((((DungeonPrepPanel)(this)).CurrentScriptID), (DungeonPrepData)(_data), (Item_PrgTabBase.ETabSeq)((int)_currentTab), ((((DungeonPrepPanel)(this)).IsMatchCommission ? ((byte)1) : ((byte)0))) != 0) == (Item_PrgTabBase.ETabStates)2;
				}
				num = ((!((DungeonPrepPanel)(this)).IsTabEnterable((Item_PrgTabBase.ETabSeq)((int)_currentTab))) ? 1 : 0);
			}
		}

		private void RefreshAssistSkillBtn()
		{
			int num = 5;
			Btn_Common_Big btn_Common_Big3 = default;
			Btn_Common_Big btn_Common_Big = default;
			int num2 = default;
			while (true)
			{
				Btn_Common_Big btn_Common_Big2;
				int num3;
				switch (num)
				{
				case 2:
					if (((DungeonPrepPanel)(this)).IsStoryScript())
					{
						num = 3;
						break;
					}
					goto IL_0047;
				case 1:
					btn_Common_Big2 = btn_Common_Big3;
					num3 = 2;
					goto IL_0102;
				case 4:
				{
					((UIBase)(((DungeonPrepPanelBase)(this)).u_UIBtn_AssistSkill)).SetActive((((byte)(1))) != 0);
					Btn_Common_Big btn_Common_Big4 = ((DungeonPrepPanelBase)(this)).u_UIBtn_AssistSkill;
					if (!CommissionPrepUtil.IsRunning())
					{
						btn_Common_Big3 = btn_Common_Big4;
						num = 6;
					}
					else
					{
						btn_Common_Big3 = btn_Common_Big4;
						num = 1;
					}
					break;
				}
				case 6:
					btn_Common_Big2 = btn_Common_Big3;
					num3 = 1;
					goto IL_0102;
				case 3:
					((UIBase)(((DungeonPrepPanelBase)(this)).u_UIBtn_AssistSkill)).SetActive((((byte)(0))) != 0);
					return;
				default:
					if (!((DungeonPrepPanel)(this)).IsPrepare)
					{
						num = 2;
						break;
					}
					goto IL_0047;
				case 0:
					{
						((Btn_Common_Big)(btn_Common_Big)).SetBtnState((Btn_Common_Big.EBtn_Cultivation_BigState)(num2));
						return;
					}
					IL_0102:
					num2 = num3;
					btn_Common_Big = btn_Common_Big2;
					num = 0;
					break;
					IL_0047:
					num = 4;
					break;
				}
			}
		}

		private void ShowCancelCommissionPopup()
		{
			int num = 0;
			<>c__DisplayClass64_0 obj7 = default;
			<>c__DisplayClass64_0 obj3 = default;
			ScenarioComponent scenarioComponent = default;
			CultivationStartupData cultivationStartupData = default;
			<>c__DisplayClass64_0 obj5 = default;
			<>c__DisplayClass64_0 obj2 = default;
			int? num3 = default;
			while (true)
			{
				<>c__DisplayClass64_0 obj4;
				int? num4;
				switch (num)
				{
				case 3:
					obj4 = obj7;
					num4 = null;
					goto IL_00cb;
				default:
				{
					obj3 = new <>c__DisplayClass64_0();
					obj3.<>4__this = this;
					scenarioComponent = ((Entity)(YIUIComponent.ClientScene)).ScenarioComp();
					<>c__DisplayClass64_0 obj8 = obj3;
					if (scenarioComponent == null)
					{
						obj7 = obj8;
						num = 3;
					}
					else
					{
						obj7 = obj8;
						num = 2;
					}
					break;
				}
				case 2:
				{
					<>c__DisplayClass64_0 obj6 = obj7;
					CultivationStartupData startupData = scenarioComponent.StartupData;
					if (startupData == null)
					{
						cultivationStartupData = startupData;
						obj5 = obj6;
						num = 5;
					}
					else
					{
						cultivationStartupData = startupData;
						obj5 = obj6;
						num = 1;
					}
					break;
				}
				case 1:
					obj4 = obj5;
					num4 = ((CultivationStartupData)(cultivationStartupData)).ScriptID;
					goto IL_00cb;
				case 5:
					obj4 = obj5;
					num4 = null;
					goto IL_00cb;
				case 4:
					{
						<>c__DisplayClass64_0 obj = obj2;
						int? num2 = num3;
						obj.scriptID = num2.GetValueOrDefault();
						CommissionPrepUtil.ShowCancelPopup((obj3.scriptID), (ScenarioComponent)(scenarioComponent), (Func<ETTask>)(new Func<ETTask>(obj3.<ShowCancelCommissionPopup>b__0)));
						return;
					}
					IL_00cb:
					num3 = num4;
					obj2 = obj4;
					num = 4;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<CancelCommission>d__65))]
		private unsafe ETTask CancelCommission(int scriptID)
		{
			<CancelCommission>d__65 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.scriptID = scriptID;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void RefreshCurrentViewCommissionTips()
		{
			int num = 0;
			AssistSkillView assistSkillView = default;
			BaseView baseView = default;
			RefCardBagView refCardBagView = default;
			TeamView teamView = default;
			RecordView recordView = default;
			RaidChallengeView raidChallengeView = default;
			while (true)
			{
				switch (num)
				{
				case 9:
					assistSkillView = baseView as AssistSkillView;
					num = ((assistSkillView != null) ? 4 : 8);
					break;
				case 8:
					refCardBagView = baseView as RefCardBagView;
					num = ((refCardBagView == null) ? 2 : 7);
					break;
				case 6:
					((TeamView)(teamView)).RefreshCommissionRunningTips();
					return;
				case 3:
					((RecordView)(recordView)).RefreshCommissionRunningTips();
					return;
				case 5:
					raidChallengeView = baseView as RaidChallengeView;
					if (raidChallengeView == null)
					{
						return;
					}
					num = 1;
					break;
				default:
					baseView = u_CurrentOpenView;
					teamView = baseView as TeamView;
					num = ((teamView == null) ? 9 : 6);
					break;
				case 7:
					((RefCardBagView)(refCardBagView)).RefreshCommissionRunningTips();
					return;
				case 2:
					recordView = baseView as RecordView;
					num = ((recordView == null) ? 5 : 3);
					break;
				case 4:
					((AssistSkillView)(assistSkillView)).RefreshCommissionRunningTips();
					return;
				case 1:
					((RaidChallengeView)(raidChallengeView)).RefreshCommissionRunningTips();
					return;
				}
			}
		}

		private void RefreshSkillNumText()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (((DungeonPrepPanelBase)(this)).u_UIBtn_AssistSkill == null)
					{
						return;
					}
					break;
				case 1:
					((Btn_Common_Big)(((DungeonPrepPanelBase)(this)).u_UIBtn_AssistSkill)).SetBtnNumber((string)(AssistCardHelper.FormatSkillCapacityText((_skillEnergyUsed), (_skillEnergyTotal), (_skillEnergyPrivilege))));
					return;
				}
				num = 1;
			}
		}

		private void RefreshTabs()
		{
			int num = 10;
			Item_PrgTab item_PrgTab10 = default;
			PrgTabData prgTabData15 = default;
			PrgTabData prgTabData14 = default;
			Item_PrgTab item_PrgTab3 = default;
			int num2 = default;
			string text2 = default;
			Item_PrgTabBase.ETabSeq eTabSeq = default;
			PrgTabData prgTabData6 = default;
			PrgTabData prgTabData7 = default;
			Item_PrgTab item_PrgTab5 = default;
			Item_PrgTab item_PrgTab13 = default;
			PrgTabData prgTabData19 = default;
			PrgTabData prgTabData20 = default;
			int state = default;
			PrgTabData prgTabData4 = default;
			PrgTabData prgTabData2 = default;
			Item_PrgTab item_PrgTab2 = default;
			string text = default;
			Item_PrgTab item_PrgTab9 = default;
			PrgTabData prgTabData12 = default;
			PrgTabData prgTabData13 = default;
			object ratingText = default;
			Item_PrgTab item_PrgTab7 = default;
			PrgTabData prgTabData9 = default;
			PrgTabData prgTabData10 = default;
			object raidLevelText = default;
			while (true)
			{
				Item_PrgTab item_PrgTab11;
				PrgTabData prgTabData16;
				PrgTabData prgTabData17;
				object obj2;
				Item_PrgTab item_PrgTab14;
				PrgTabData prgTabData21;
				PrgTabData prgTabData22;
				int num3;
				Item_PrgTab item_PrgTab;
				PrgTabData prgTabData;
				PrgTabData prgTabData3;
				object obj;
				switch (num)
				{
				case 0:
					item_PrgTab11 = item_PrgTab10;
					prgTabData16 = prgTabData15;
					prgTabData17 = prgTabData14;
					obj2 = null;
					goto IL_02cc;
				case 7:
					item_PrgTab3 = ((PooledUIElementCollection<Item_PrgTab>)(Item_PrgTabList))[(num2)];
					if (item_PrgTab3 != null)
					{
						num = 4;
						break;
					}
					goto IL_022c;
				case 5:
					item_PrgTab11 = item_PrgTab10;
					prgTabData16 = prgTabData15;
					prgTabData17 = prgTabData14;
					obj2 = text2;
					goto IL_02cc;
				case 4:
				{
					eTabSeq = (Item_PrgTabBase.ETabSeq)num2;
					EDungeonTabAccess eDungeonTabAccess = ((DungeonPrepPanel)(this)).GetTabAccess((Item_PrgTabBase.ETabSeq)((int)eTabSeq));
					((UIBase)(item_PrgTab3)).SetActive((((((eDungeonTabAccess == (EDungeonTabAccess)2) ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0);
					Item_PrgTab item_PrgTab4 = item_PrgTab3;
					PrgTabData prgTabData5 = new PrgTabData
					{
						Seq = eTabSeq,
						Selected = (eTabSeq == _currentTab)
					};
					if (eDungeonTabAccess != (EDungeonTabAccess)(1))
					{
						prgTabData6 = prgTabData5;
						prgTabData7 = prgTabData5;
						item_PrgTab5 = item_PrgTab4;
						num = 9;
					}
					else
					{
						prgTabData6 = prgTabData5;
						prgTabData7 = prgTabData5;
						item_PrgTab5 = item_PrgTab4;
						num = 6;
					}
					break;
				}
				case 9:
					item_PrgTab14 = item_PrgTab5;
					prgTabData21 = prgTabData7;
					prgTabData22 = prgTabData6;
					num3 = (int)((DungeonPrepPanel)(this)).GetTabState((Item_PrgTabBase.ETabSeq)((int)eTabSeq));
					goto IL_025c;
				case 6:
					item_PrgTab14 = item_PrgTab5;
					prgTabData21 = prgTabData7;
					prgTabData22 = prgTabData6;
					num3 = 1;
					goto IL_025c;
				case 2:
				{
					Item_PrgTab item_PrgTab12 = item_PrgTab13;
					PrgTabData prgTabData18 = prgTabData19;
					prgTabData20.State = (Item_PrgTabBase.ETabStates)state;
					if (eTabSeq != (Item_PrgTabBase.ETabSeq)(1))
					{
						prgTabData4 = prgTabData18;
						prgTabData2 = prgTabData18;
						item_PrgTab2 = item_PrgTab12;
						num = 12;
					}
					else
					{
						prgTabData4 = prgTabData18;
						prgTabData2 = prgTabData18;
						item_PrgTab2 = item_PrgTab12;
						num = 14;
					}
					break;
				}
				case 12:
					item_PrgTab = item_PrgTab2;
					prgTabData = prgTabData2;
					prgTabData3 = prgTabData4;
					obj = null;
					goto IL_0294;
				case 13:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_0217;
				default:
					text = ((DungeonPrepPanel)(this)).CalcRecordScoreText();
					text2 = ((DungeonPrepPanel)(this)).CalcGradeLevelText();
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0217;
				case 8:
				{
					Item_PrgTab item_PrgTab8 = item_PrgTab9;
					PrgTabData prgTabData11 = prgTabData12;
					prgTabData13.RatingText = (string)ratingText;
					if (eTabSeq != (Item_PrgTabBase.ETabSeq)3)
					{
						prgTabData14 = prgTabData11;
						prgTabData15 = prgTabData11;
						item_PrgTab10 = item_PrgTab8;
						num = 0;
					}
					else
					{
						prgTabData14 = prgTabData11;
						prgTabData15 = prgTabData11;
						item_PrgTab10 = item_PrgTab8;
						num = 5;
					}
					break;
				}
				case 11:
				{
					Item_PrgTab item_PrgTab6 = item_PrgTab7;
					PrgTabData prgTabData8 = prgTabData9;
					prgTabData10.RaidLevelText = (string)raidLevelText;
					((Item_PrgTab)(item_PrgTab6)).SetData((PrgTabData)(prgTabData8));
					goto IL_022c;
				}
				case 3:
					num = ((num2 >= ((PooledUIElementCollection<Item_PrgTab>)(Item_PrgTabList)).Count) ? 1 : 7);
					break;
				case 14:
					item_PrgTab = item_PrgTab2;
					prgTabData = prgTabData2;
					prgTabData3 = prgTabData4;
					obj = text;
					goto IL_0294;
				case 1:
					{
						((DungeonPrepPanel)(this)).RefreshBottomBar();
						return;
					}
					IL_022c:
					num = 13;
					break;
					IL_0217:
					num = 3;
					break;
					IL_0294:
					ratingText = obj;
					prgTabData13 = prgTabData3;
					prgTabData12 = prgTabData;
					item_PrgTab9 = item_PrgTab;
					num = 8;
					break;
					IL_02cc:
					raidLevelText = obj2;
					prgTabData10 = prgTabData17;
					prgTabData9 = prgTabData16;
					item_PrgTab7 = item_PrgTab11;
					num = 11;
					break;
					IL_025c:
					state = num3;
					prgTabData20 = prgTabData22;
					prgTabData19 = prgTabData21;
					item_PrgTab13 = item_PrgTab14;
					num = 2;
					break;
				}
			}
		}

		private Item_PrgTabBase.ETabStates GetTabState(Item_PrgTabBase.ETabSeq seq)
		{
						goto __obf_state_656_default;
			__obf_state_656_default:
				if (!((DungeonPrepPanel)(this)).IsPrepare)
				{
					return (Item_PrgTabBase.ETabStates)2;
				}
				if (seq != Item_PrgTabBase.ETabSeq.Team)
				{
					goto __obf_state_656_0;
				}
				goto IL_002d;
			__obf_state_656_0:
				if (_context != null)
				{
					goto __obf_state_656_3;
				}
				goto IL_002d;
			__obf_state_656_3:
				if (!((HashSet<Item_PrgTabBase.ETabSeq>)(_context.ConfirmedTabs)).Contains((Item_PrgTabBase.ETabSeq)((int)seq)))
				{
					return (Item_PrgTabBase.ETabStates)3;
				}
				return (Item_PrgTabBase.ETabStates)2;
			__obf_state_656_1:
				{
					return DungeonPrepFlow.GetTabState((((DungeonPrepPanel)(this)).CurrentScriptID), (DungeonPrepData)(_data), (Item_PrgTabBase.ETabSeq)((int)seq), ((((DungeonPrepPanel)(this)).IsMatchCommission ? ((byte)1) : ((byte)0))) != 0);
				}
			IL_002d:
				goto __obf_state_656_1;


		}

		private bool IsStoryScript()
		{
			int num = 2;
			cfg.Cultivation.CCultivationScript cCultivationScript = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)(0) != 0;
				case 1:
					return ((cfg.Cultivation.CCultivationScript)(cCultivationScript)).Type == (cfg.Cultivation.EScriptType)ExprUtility.Xor((-2097817526), (-2097817525));
				}
				cfg.Cultivation.CCultivationScript cCultivationScript2 = ((cfg.Cultivation.TbCultivationScript)(((Tables)(CfgManager.tables)).TbCultivationScript)).GetOrDefault((((DungeonPrepPanel)(this)).CurrentScriptID));
				if (cCultivationScript2 == null)
				{
					cCultivationScript = cCultivationScript2;
					num = 0;
				}
				else
				{
					cCultivationScript = cCultivationScript2;
					num = 1;
				}
			}
		}

		private void OnStoryFixedRoleClick()
		{
			PopupData popupData = new PopupData
			{
				PopupState = (CommonPopupState)(1),
				Title = Lang.GetText((300214), (((byte)(0))) != 0),
				Style = (MessageBoxStyle)ExprUtility.Xor((-2097817526), (-2097817525)),
				ContentText = "差分线的队伍为固定队伍，无法选择",
				OkLabel = "确定"
			};
			TraceRt.ViewEnter((262210607));
			UIHelper.ShowPopup((PopupData)(popupData));
			TraceRt.ViewExit();
		}

		private void OnStoryFixedCardClick()
		{
			PopupData popupData = new PopupData
			{
				PopupState = (CommonPopupState)ExprUtility.Xor((-2097817526), (-2097817525)),
				Title = Lang.GetText((300214), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0),
				Style = (MessageBoxStyle)ExprUtility.Xor((-2097817526), (-2097817525)),
				ContentText = Lang.GetText((300890), (((byte)(0))) != 0),
				OkLabel = "确定"
			};
			TraceRt.ViewEnter((273919306));
			UIHelper.ShowPopup((PopupData)(popupData));
			TraceRt.ViewExit();
		}

		private void OnStoryFixedProtocolClick()
		{
			PopupData popupData = new PopupData
			{
				PopupState = (CommonPopupState)(1),
				Title = Lang.GetText((300214), (((byte)(0))) != 0),
				Style = (MessageBoxStyle)(1),
				ContentText = Lang.GetText((ExprUtility.Multiply((1234135997), (1619936946))), (((byte)(0))) != 0),
				OkLabel = "确定"
			};
			TraceRt.ViewEnter((480867535));
			UIHelper.ShowPopup((PopupData)(popupData));
			TraceRt.ViewExit();
		}

		[AsyncStateMachine(typeof(<OpenRecordDetailsView>d__76))]
		public unsafe ETTask OpenRecordDetailsView(MemoryCardBriefData data)
		{
			<OpenRecordDetailsView>d__76 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.data = data;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OpenMemoryCardDetailView>d__77))]
		public unsafe ETTask OpenMemoryCardDetailView(MemoryCardBriefData data)
		{
			<OpenMemoryCardDetailView>d__77 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.data = data;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void OnFindGuideTarget(Evt_NewbieGuideFindTargetUI evt)
		{
			int num = 34;
			RaidChallengeView raidChallengeView2 = default;
			RaidChallengeView raidChallengeView3 = default;
			RecordView recordView2 = default;
			int result2 = default;
			string param = default;
			Item_PrgTab item_PrgTab = default;
			RefCardBagView refCardBagView = default;
			RecordView recordView = default;
			RaidChallengeView raidChallengeView = default;
			int result = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (!((GameObject)(OwnerGameObject)).activeInHierarchy)
					{
						return;
					}
					num = 16;
					break;
				case 35:
					if (!(UnityEngine.Object)(OwnerGameObject) == (UnityEngine.Object)(null))
					{
						num = 0;
						break;
					}
					return;
				case 23:
					raidChallengeView2 = u_CurrentOpenView as RaidChallengeView;
					if (raidChallengeView2 != null)
					{
						num = 26;
						break;
					}
					return;
				case 19:
					if (_currentTab == (Item_PrgTabBase.ETabSeq)2)
					{
						num = 36;
						break;
					}
					return;
				case 4:
					evt.Result = ((RaidChallengeView)(raidChallengeView3)).GuideSelectedDifficultyItemRect;
					return;
				case 36:
					if (((DungeonPrepPanelBase)(this)).u_UIBtn_Confirm != null)
					{
						num = 6;
						break;
					}
					return;
				case 3:
					if (evt.Param.StartsWith("RaidItem#", (StringComparison)ExprUtility.Add((2018297415), (-2018297411))))
					{
						num = 20;
						break;
					}
					goto IL_018a;
				case 18:
					evt.Result = ((RecordView)(recordView2)).GuideNextEmptySlotRect;
					return;
				case 22:
					if (_currentTab == (Item_PrgTabBase.ETabSeq)3)
					{
						num = 23;
						break;
					}
					return;
				case 26:
					if (!((RaidChallengeView)(raidChallengeView2)).IsAutoMaxDifficultyOn)
					{
						num = 5;
						break;
					}
					return;
				case 20:
					if (int.TryParse(evt.Param.Substring("RaidItem#".Length), out result2))
					{
						num = 12;
						break;
					}
					goto IL_018a;
				case 31:
					param = evt.Param;
					num = ((param == "RefCardBag") ? 1 : 41);
					break;
				case 1:
					if (_currentTab == (Item_PrgTabBase.ETabSeq)2)
					{
						num = 39;
						break;
					}
					return;
				case 24:
					raidChallengeView3 = u_CurrentOpenView as RaidChallengeView;
					if (raidChallengeView3 != null)
					{
						num = 4;
						break;
					}
					return;
				case 32:
					if (((GameObject)(item_PrgTab.OwnerGameObject)).activeInHierarchy)
					{
						num = 43;
						break;
					}
					return;
				case 5:
					evt.Result = ((RaidChallengeView)(raidChallengeView2)).GuideSwitchAreaRect;
					return;
				case 39:
					refCardBagView = u_CurrentOpenView as RefCardBagView;
					if (refCardBagView != null)
					{
						num = 14;
						break;
					}
					return;
				case 6:
					evt.Result = ((DungeonPrepPanelBase)(this)).u_UIBtn_Confirm.OwnerRectTransform;
					return;
				case 29:
					recordView = u_CurrentOpenView as RecordView;
					if (recordView != null)
					{
						num = 8;
						break;
					}
					goto IL_050b;
				case 33:
					raidChallengeView = u_CurrentOpenView as RaidChallengeView;
					if (raidChallengeView != null)
					{
						num = 25;
						break;
					}
					goto IL_018a;
				case 27:
					if (result <= ((PooledUIElementCollection<Item_PrgTab>)(Item_PrgTabList)).Count)
					{
						num = 17;
						break;
					}
					return;
				case 40:
					recordView2 = u_CurrentOpenView as RecordView;
					if (recordView2 == null)
					{
						return;
					}
					num = 18;
					break;
				case 12:
					if (_currentTab == (Item_PrgTabBase.ETabSeq)3)
					{
						num = 33;
						break;
					}
					goto IL_018a;
				case 10:
					if (_currentTab == (Item_PrgTabBase.ETabSeq)(1))
					{
						num = 40;
						break;
					}
					return;
				case 42:
					if (result >= ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 27;
						break;
					}
					return;
				case 37:
					if (_currentTab == (Item_PrgTabBase.ETabSeq)(1))
					{
						num = 29;
						break;
					}
					goto IL_050b;
				case 8:
					evt.Result = ((RecordView)(recordView)).GetGuideSlotRect((string)(evt.Param.Substring("RecordSlot#".Length)));
					goto IL_050b;
				case 13:
					if (!((DungeonPrepPanel)(this)).IsPrepare)
					{
						return;
					}
					num = 35;
					break;
				case 41:
					num = ((!(param == "ConfirmOnSpace")) ? 7 : 19);
					break;
				case 2:
					if (int.TryParse(evt.Param.Substring("PrepTab#".Length), out result))
					{
						num = 30;
						break;
					}
					return;
				case 14:
					evt.Result = ((RefCardBagView)(refCardBagView)).GuideBagGroupRect;
					return;
				case 11:
					if (evt.Type != (EGuideSpecialTargetType)(300104))
					{
						return;
					}
					num = 13;
					break;
				case 15:
					if (evt.Param.StartsWith("RecordSlot#", (StringComparison)(4)))
					{
						num = 37;
						break;
					}
					goto IL_050b;
				case 38:
					num = ((param == "RaidItemSelected") ? 21 : 9);
					break;
				case 7:
					num = ((!(param == "AutoMaxSwitchOff")) ? 38 : 22);
					break;
				case 21:
					if (_currentTab == (Item_PrgTabBase.ETabSeq)3)
					{
						num = 24;
						break;
					}
					return;
				case 43:
					evt.Result = item_PrgTab.OwnerRectTransform;
					return;
				case 16:
					if (evt.Param != null)
					{
						num = 31;
						break;
					}
					return;
				default:
					if ((UnityEngine.Object)(evt.Result) != (UnityEngine.Object)(null))
					{
						return;
					}
					num = 11;
					break;
				case 17:
					item_PrgTab = ((PooledUIElementCollection<Item_PrgTab>)(Item_PrgTabList))[(result - (1))];
					if (item_PrgTab != null)
					{
						num = 32;
						break;
					}
					return;
				case 25:
					evt.Result = ((RaidChallengeView)(raidChallengeView)).GetGuideDifficultyItemRect((result2));
					goto IL_018a;
				case 28:
					if (evt.Param.StartsWith("PrepTab#", (StringComparison)(4)))
					{
						num = 2;
						break;
					}
					return;
				case 9:
					num = ((!(param == "RecordSlotNext")) ? 3 : 10);
					break;
				case 30:
					{
						if (_prgTabsReady)
						{
							num = 42;
							break;
						}
						return;
					}
					IL_050b:
					num = 28;
					break;
					IL_018a:
					num = 15;
					break;
				}
			}
		}

		public bool IsShowingPrepareTab(Item_PrgTabBase.ETabSeq seq)
		{
						goto __obf_state_657_default;
			__obf_state_657_4:
				if (_currentTab == seq)
				{
					goto __obf_state_657_1;
				}
				goto IL_0055;
			__obf_state_657_2:
				if (((GameObject)(OwnerGameObject)).activeInHierarchy)
				{
					goto __obf_state_657_4;
				}
				goto IL_0055;
			__obf_state_657_1:
				return (_tabOpening ? 1 : 0) == 0;
			__obf_state_657_0:
				if ((UnityEngine.Object)(OwnerGameObject) != (UnityEngine.Object)(null))
				{
					goto __obf_state_657_2;
				}
				goto IL_0055;
			__obf_state_657_default:
				if (((DungeonPrepPanel)(this)).IsPrepare)
				{
					goto __obf_state_657_0;
				}
				goto IL_0055;
			__obf_state_657_3:
				{
					return (byte)(0) != 0;
				}
			IL_0055:
				goto __obf_state_657_3;


		}

		private void OnTeamChanged(List<IPCharacterData> characters)
		{
			int num = 3;
			ScenarioComponent scenarioComponent = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (!((DungeonPrepPanel)(this)).IsPrepare)
					{
						return;
					}
					num = 4;
					break;
				case 4:
				{
					characters = ((DungeonPrepPanel)(this)).TrimTeamForCommission((List<IPCharacterData>)(characters));
					_data.Characters = characters;
					ScenarioComponent scenarioComponent2 = ((Entity)(YIUIComponent.ClientScene)).ScenarioComp();
					if (scenarioComponent2 == null)
					{
						scenarioComponent = scenarioComponent2;
						num = 2;
					}
					else
					{
						scenarioComponent = scenarioComponent2;
						num = 0;
					}
					break;
				}
				case 2:
					num = 1;
					break;
				case 0:
					((ScenarioComponent)(scenarioComponent)).SetStartupIPCharacters((List<IPCharacterData>)(characters));
					goto case 2;
				case 1:
					((DungeonPrepPanel)(this)).RefreshTabs();
					return;
				}
			}
		}

		private List<IPCharacterData> TrimTeamForCommission(List<IPCharacterData> characters)
		{
			if (characters == null)
			{
				characters = new List<IPCharacterData>();
			}
						goto __obf_state_658_default;
			__obf_state_658_2:
				if (characters.Count <= TeamEntity.MaxMemberCnt)
				{
					goto IL_003a;
				}
				goto __obf_state_658_0;
			__obf_state_658_default:
				if (((DungeonPrepPanel)(this)).IsMatchCommission)
				{
					goto __obf_state_658_2;
				}
				goto IL_003a;
			__obf_state_658_0:
				{
					return characters.GetRange(0, TeamEntity.MaxMemberCnt);
				}
			IL_003a:
				return characters;


		}

		private void OnRecordCardsChanged(List<MemoryCardBriefData> cards)
		{
			int num = 3;
			ScenarioComponent scenarioComponent = default;
			while (true)
			{
				switch (num)
				{
				case 0:
				{
					_data.MemoryCards = cards;
					ScenarioComponent scenarioComponent2 = ((Entity)(YIUIComponent.ClientScene)).ScenarioComp();
					if (scenarioComponent2 == null)
					{
						scenarioComponent = scenarioComponent2;
						num = 4;
					}
					else
					{
						scenarioComponent = scenarioComponent2;
						num = 2;
					}
					break;
				}
				default:
					if (!((DungeonPrepPanel)(this)).IsPrepare)
					{
						return;
					}
					if (cards == null)
					{
						cards = new List<MemoryCardBriefData>();
					}
					num = 0;
					break;
				case 2:
					((ScenarioComponent)(scenarioComponent)).SetStartupMemoryCards((List<MemoryCardBriefData>)(cards));
					goto case 4;
				case 4:
					num = 1;
					break;
				case 1:
					((DungeonPrepPanel)(this)).CancelInheritedChessIfOverLimit();
					((DungeonPrepPanel)(this)).ApplyAutoDifficulty();
					((DungeonPrepPanel)(this)).RefreshTabs();
					return;
				}
			}
		}

		private void CancelInheritedChessIfOverLimit()
		{
			int num = 8;
			ScenarioComponent scenarioComponent = default;
			DungeonPrepData dungeonPrepData = default;
			DungeonFlowContext dungeonFlowContext = default;
			object obj = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 3:
				{
					_data.ChessBag = null;
					_data.ChessCards = new List<ReflectionBagCardData>();
					ScenarioComponent scenarioComponent2 = ((Entity)(YIUIComponent.ClientScene)).ScenarioComp();
					if (scenarioComponent2 == null)
					{
						scenarioComponent = scenarioComponent2;
						num = 5;
					}
					else
					{
						scenarioComponent = scenarioComponent2;
						num = 10;
					}
					break;
				}
				case 0:
					num = 6;
					break;
				case 5:
					num = 7;
					break;
				default:
				{
					DungeonPrepData data = _data;
					if (data == null)
					{
						dungeonPrepData = data;
						num = 12;
					}
					else
					{
						dungeonPrepData = data;
						num = 9;
					}
					break;
				}
				case 10:
					((ScenarioComponent)(scenarioComponent)).SetStartupChessBag((ExprUtility.Multiply((-1691519837), (0))), (List<ReflectionBagCardData>)(_data.ChessCards));
					goto case 5;
				case 1:
					if (_data.ChessCards.Count != 0)
					{
						num = 11;
						break;
					}
					return;
				case 4:
					((HashSet<Item_PrgTabBase.ETabSeq>)(dungeonFlowContext.ConfirmedTabs)).Remove((Item_PrgTabBase.ETabSeq)(2));
					goto case 0;
				case 11:
					if (DungeonPrepFlow.CalcChessCardsCost((List<ReflectionBagCardData>)(_data.ChessCards)) > DungeonPrepFlow.CalcMemoryCardTotalPoint((DungeonPrepData)(_data)))
					{
						num = 3;
						break;
					}
					return;
				case 9:
					obj2 = dungeonPrepData.ChessCards;
					goto IL_0196;
				case 7:
				{
					DungeonFlowContext context = _context;
					if (context == null)
					{
						dungeonFlowContext = context;
						num = 0;
					}
					else
					{
						dungeonFlowContext = context;
						num = 4;
					}
					break;
				}
				case 12:
					obj2 = null;
					goto IL_0196;
				case 2:
					if (obj != null)
					{
						num = 1;
						break;
					}
					return;
				case 6:
					{
						int num2 = 0;
						int num3 = 0;
						TraceRt.ViewEnter((410111499));
						UIHelper.ShowTips((string)("原选择的心得卡已失效或评分不足，请重新选择"), (TipsMode)(num2), (num3));
						TraceRt.ViewExit();
						return;
					}
					IL_0196:
					obj = obj2;
					num = 2;
					break;
				}
			}
		}

		private void SyncDifficultyFromStartup()
		{
			int num = 7;
			ScenarioComponent scenarioComponent = default;
			DungeonPrepData dungeonPrepData6 = default;
			CultivationStartupData cultivationStartupData = default;
			DungeonPrepData dungeonPrepData4 = default;
			DungeonPrepData dungeonPrepData2 = default;
			int? num3 = default;
			while (true)
			{
				DungeonPrepData dungeonPrepData3;
				int? num4;
				switch (num)
				{
				case 3:
				{
					DungeonPrepData data = _data;
					ScenarioComponent scenarioComponent2 = ((Entity)(YIUIComponent.ClientScene)).ScenarioComp();
					if (scenarioComponent2 == null)
					{
						scenarioComponent = scenarioComponent2;
						dungeonPrepData6 = data;
						num = 0;
					}
					else
					{
						scenarioComponent = scenarioComponent2;
						dungeonPrepData6 = data;
						num = 5;
					}
					break;
				}
				case 5:
				{
					DungeonPrepData dungeonPrepData5 = dungeonPrepData6;
					CultivationStartupData startupData = scenarioComponent.StartupData;
					if (startupData == null)
					{
						cultivationStartupData = startupData;
						dungeonPrepData4 = dungeonPrepData5;
						num = 4;
					}
					else
					{
						cultivationStartupData = startupData;
						dungeonPrepData4 = dungeonPrepData5;
						num = 6;
					}
					break;
				}
				case 0:
					dungeonPrepData3 = dungeonPrepData6;
					num4 = null;
					goto IL_0106;
				default:
					if (((DungeonPrepPanel)(this)).IsPrepare)
					{
						num = 2;
						break;
					}
					return;
				case 2:
					if (_data == null)
					{
						return;
					}
					num = 3;
					break;
				case 6:
					dungeonPrepData3 = dungeonPrepData4;
					num4 = ((CultivationStartupData)(cultivationStartupData)).Difficulty;
					goto IL_0106;
				case 4:
					dungeonPrepData3 = dungeonPrepData4;
					num4 = null;
					goto IL_0106;
				case 1:
					{
						DungeonPrepData dungeonPrepData = dungeonPrepData2;
						int? num2 = num3;
						dungeonPrepData.Difficulty = num2.GetValueOrDefault();
						((DungeonPrepPanel)(this)).ApplyAutoDifficulty();
						return;
					}
					IL_0106:
					num3 = num4;
					dungeonPrepData2 = dungeonPrepData3;
					num = 1;
					break;
				}
			}
		}

		private void ApplyAutoDifficulty()
		{
			int num = 6;
			int num8 = default;
			ScenarioComponent scenarioComponent = default;
			CultivationStartupData cultivationStartupData = default;
			int num3 = default;
			int num4 = default;
			int num10 = default;
			cfg.Cultivation.CCultivationScript cCultivationScript = default;
			int num7 = default;
			int num6 = default;
			while (true)
			{
				int num2;
				int num5;
				int num9;
				switch (num)
				{
				case 5:
					num2 = _data.Difficulty;
					goto IL_0339;
				case 16:
					if (num8 != 0)
					{
						return;
					}
					num = 10;
					break;
				case 3:
				{
					CultivationStartupData startupData = scenarioComponent.StartupData;
					if (startupData == null)
					{
						cultivationStartupData = startupData;
						num = 12;
					}
					else
					{
						cultivationStartupData = startupData;
						num = 11;
					}
					break;
				}
				case 12:
					num5 = 0;
					goto IL_0301;
				default:
					if (((DungeonPrepPanel)(this)).IsPrepare)
					{
						num = 17;
						break;
					}
					return;
				case 1:
					if (num3 <= ExprUtility.Multiply((-1691519837), (0)))
					{
						return;
					}
					num = 15;
					break;
				case 15:
					if (!((ScenarioComponent)(scenarioComponent)).GetAutoMaxDifficulty())
					{
						num = 19;
						break;
					}
					num2 = num3;
					goto IL_0339;
				case 0:
				{
					num4 = num10;
					cfg.Cultivation.CCultivationScript cCultivationScript2 = ((cfg.Cultivation.TbCultivationScript)(((Tables)(CfgManager.tables)).TbCultivationScript)).GetOrDefault((num4));
					if (cCultivationScript2 == null)
					{
						cCultivationScript = cCultivationScript2;
						num = 7;
					}
					else
					{
						cCultivationScript = cCultivationScript2;
						num = 8;
					}
					break;
				}
				case 14:
					((CultivationStartupData)(scenarioComponent.StartupData)).Difficulty = (num7);
					return;
				case 8:
					num9 = ((((cfg.Cultivation.CCultivationScript)(cCultivationScript)).Type == (cfg.Cultivation.EScriptType)(1)) ? 1 : 0);
					goto IL_032b;
				case 7:
					num9 = 0;
					goto IL_032b;
				case 4:
					num7 = num6;
					if (num7 != _data.Difficulty)
					{
						num = 18;
						break;
					}
					return;
				case 19:
					if (_data.Difficulty > 0)
					{
						num = 9;
						break;
					}
					goto IL_00ab;
				case 9:
					if (_data.Difficulty >= num3)
					{
						goto IL_00ab;
					}
					num = 5;
					break;
				case 18:
					_data.Difficulty = num7;
					if (scenarioComponent.StartupData != null)
					{
						num = 14;
						break;
					}
					return;
				case 17:
					if (_data == null)
					{
						return;
					}
					num = 13;
					break;
				case 11:
					num5 = ((CultivationStartupData)(cultivationStartupData)).ScriptID;
					goto IL_0301;
				case 2:
					num3 = DungeonPrepFlow.CalcMinDifficulty((num4));
					goto IL_0157;
				case 10:
					num3 = DungeonPrepFlow.CalcMaxDifficultyByRating((num4), (DungeonPrepFlow.CalcMemoryCardTotalPoint((DungeonPrepData)(_data))));
					if (num3 <= ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 2;
						break;
					}
					goto IL_0157;
				case 13:
					{
						scenarioComponent = ((Entity)(YIUIComponent.ClientScene)).ScenarioComp();
						if (scenarioComponent == null)
						{
							return;
						}
						num = 3;
						break;
					}
					IL_0157:
					num = 1;
					break;
					IL_0339:
					num6 = num2;
					num = 4;
					break;
					IL_00ab:
					num2 = num3;
					goto IL_0339;
					IL_032b:
					num8 = num9;
					num = 16;
					break;
					IL_0301:
					num10 = num5;
					num = 0;
					break;
				}
			}
		}

		private void OnDifficultyChanged(int difficulty)
		{
			int num = 7;
			ScenarioComponent scenarioComponent2 = default;
			CultivationStartupData cultivationStartupData = default;
			object obj2 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				default:
					if (((DungeonPrepPanel)(this)).IsPrepare)
					{
						num = 2;
						break;
					}
					return;
				case 4:
					obj = null;
					goto IL_00d0;
				case 2:
					if (_data != null)
					{
						num = 6;
						break;
					}
					return;
				case 0:
					obj = scenarioComponent2.StartupData;
					goto IL_00d0;
				case 5:
					((CultivationStartupData)(cultivationStartupData)).Difficulty = (difficulty);
					goto IL_0086;
				case 1:
					cultivationStartupData = (CultivationStartupData)obj2;
					if (cultivationStartupData != null)
					{
						num = 5;
						break;
					}
					goto IL_0086;
				case 6:
				{
					_data.Difficulty = difficulty;
					ScenarioComponent scenarioComponent = ((Entity)(YIUIComponent.ClientScene)).ScenarioComp();
					if (scenarioComponent == null)
					{
						scenarioComponent2 = scenarioComponent;
						num = 4;
					}
					else
					{
						scenarioComponent2 = scenarioComponent;
						num = 0;
					}
					break;
				}
				case 3:
					{
						((DungeonPrepPanel)(this)).RefreshTabs();
						return;
					}
					IL_00d0:
					obj2 = obj;
					num = 1;
					break;
					IL_0086:
					num = 3;
					break;
				}
			}
		}

		private void OnChessBagChanged(ReflectionBagData bag, List<ReflectionBagCardData> cards)
		{
			int num = 5;
			ScenarioComponent scenarioComponent2 = default;
			ScenarioComponent scenarioComponent6 = default;
			int num3 = default;
			ScenarioComponent scenarioComponent4 = default;
			while (true)
			{
				ScenarioComponent scenarioComponent;
				int num2;
				switch (num)
				{
				case 1:
					scenarioComponent = scenarioComponent2;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0106;
				default:
					if (!((DungeonPrepPanel)(this)).IsPrepare)
					{
						return;
					}
					if (cards == null)
					{
						cards = new List<ReflectionBagCardData>();
					}
					num = 6;
					break;
				case 4:
					((ScenarioComponent)(scenarioComponent6)).SetStartupChessBag((num3), (List<ReflectionBagCardData>)(cards));
					goto case 7;
				case 2:
				{
					ScenarioComponent scenarioComponent5 = scenarioComponent4;
					if (bag == null)
					{
						scenarioComponent2 = scenarioComponent5;
						num = 1;
					}
					else
					{
						scenarioComponent2 = scenarioComponent5;
						num = 0;
					}
					break;
				}
				case 6:
				{
					_data.ChessBag = bag;
					_data.ChessCards = cards;
					ScenarioComponent scenarioComponent3 = ((Entity)(YIUIComponent.ClientScene)).ScenarioComp();
					if (scenarioComponent3 == null)
					{
						scenarioComponent4 = scenarioComponent3;
						num = 7;
					}
					else
					{
						scenarioComponent4 = scenarioComponent3;
						num = 2;
					}
					break;
				}
				case 7:
					num = 3;
					break;
				case 0:
					scenarioComponent = scenarioComponent2;
					num2 = bag.BagID;
					goto IL_0106;
				case 3:
					{
						((DungeonPrepPanel)(this)).RefreshTabs();
						return;
					}
					IL_0106:
					num3 = num2;
					scenarioComponent6 = scenarioComponent;
					num = 4;
					break;
				}
			}
		}

		private void OnAssistCardsChanged(List<Item_AssistCardData> cards)
		{
			int num = 4;
			ScenarioComponent scenarioComponent = default;
			while (true)
			{
				switch (num)
				{
				case 0:
				{
					_data.AssistCards = cards;
					ScenarioComponent scenarioComponent2 = ((Entity)(YIUIComponent.ClientScene)).ScenarioComp();
					if (scenarioComponent2 == null)
					{
						scenarioComponent = scenarioComponent2;
						num = 3;
					}
					else
					{
						scenarioComponent = scenarioComponent2;
						num = 2;
					}
					continue;
				}
				case 3:
					num = 1;
					continue;
				case 2:
					((ScenarioComponent)(scenarioComponent)).SetStartupAssistCards((List<Item_AssistCardData>)(cards));
					goto case 3;
				case 1:
					((DungeonPrepPanel)(this)).RefreshTabs();
					return;
				}
				if (((DungeonPrepPanel)(this)).IsPrepare)
				{
					if (cards == null)
					{
						cards = new List<Item_AssistCardData>();
					}
					num = 0;
					continue;
				}
				return;
			}
		}

		private List<IPCharacterData> GetCharacters()
		{
			int num = 0;
			DungeonPrepData dungeonPrepData = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return null;
				case 2:
					return dungeonPrepData.Characters;
				}
				DungeonPrepData data = _data;
				if (data == null)
				{
					dungeonPrepData = data;
					num = 1;
				}
				else
				{
					dungeonPrepData = data;
					num = 2;
				}
			}
		}

		private List<MemoryCardBriefData> GetMemoryCards()
		{
			int num = 0;
			DungeonPrepData dungeonPrepData = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return null;
				case 1:
					return dungeonPrepData.MemoryCards;
				}
				DungeonPrepData data = _data;
				if (data == null)
				{
					dungeonPrepData = data;
					num = 2;
				}
				else
				{
					dungeonPrepData = data;
					num = 1;
				}
			}
		}

		private ReflectionBagData GetChessBag()
		{
			int num = 2;
			DungeonPrepData dungeonPrepData = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return null;
				case 1:
					return dungeonPrepData.ChessBag;
				}
				DungeonPrepData data = _data;
				if (data == null)
				{
					dungeonPrepData = data;
					num = 0;
				}
				else
				{
					dungeonPrepData = data;
					num = 1;
				}
			}
		}

		private List<ReflectionBagCardData> GetChessBagCards()
		{
			int num = 2;
			DungeonPrepData dungeonPrepData = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return null;
				case 0:
					return dungeonPrepData.ChessCards;
				}
				DungeonPrepData data = _data;
				if (data == null)
				{
					dungeonPrepData = data;
					num = 1;
				}
				else
				{
					dungeonPrepData = data;
					num = 0;
				}
			}
		}

		private List<Item_AssistCardData> GetAssistCards()
		{
			int num = 1;
			DungeonPrepData dungeonPrepData = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return null;
				case 0:
					return dungeonPrepData.AssistCards;
				}
				DungeonPrepData data = _data;
				if (data == null)
				{
					dungeonPrepData = data;
					num = 2;
				}
				else
				{
					dungeonPrepData = data;
					num = 0;
				}
			}
		}

		private void EnsurePrepareData()
		{
			int num = 10;
			DungeonPrepPanel dungeonPrepPanel10 = default;
			DungeonPrepData dungeonPrepData15 = default;
			DungeonPrepData dungeonPrepData16 = default;
			object assistCards = default;
			ScenarioComponent scenarioComponent = default;
			DungeonPrepData dungeonPrepData9 = default;
			DungeonPrepData dungeonPrepData7 = default;
			DungeonPrepPanel dungeonPrepPanel5 = default;
			DungeonPrepPanel dungeonPrepPanel3 = default;
			DungeonPrepData dungeonPrepData5 = default;
			DungeonPrepData dungeonPrepData4 = default;
			DungeonPrepPanel dungeonPrepPanel8 = default;
			DungeonPrepData dungeonPrepData14 = default;
			DungeonPrepData dungeonPrepData13 = default;
			DungeonPrepPanel dungeonPrepPanel7 = default;
			DungeonPrepData dungeonPrepData11 = default;
			DungeonPrepData dungeonPrepData12 = default;
			object memoryCards = default;
			DungeonPrepPanel dungeonPrepPanel2 = default;
			DungeonPrepData dungeonPrepData2 = default;
			DungeonPrepData dungeonPrepData3 = default;
			object characters = default;
			while (true)
			{
				DungeonPrepPanel dungeonPrepPanel4;
				DungeonPrepData dungeonPrepData6;
				DungeonPrepData dungeonPrepData8;
				object obj;
				DungeonPrepPanel dungeonPrepPanel11;
				DungeonPrepData dungeonPrepData18;
				DungeonPrepData dungeonPrepData19;
				object obj2;
				DungeonPrepPanel dungeonPrepPanel12;
				DungeonPrepData dungeonPrepData20;
				DungeonPrepData dungeonPrepData21;
				object obj3;
				switch (num)
				{
				case 11:
				{
					DungeonPrepPanel dungeonPrepPanel9 = dungeonPrepPanel10;
					DungeonPrepData data = dungeonPrepData15;
					dungeonPrepData16.AssistCards = (List<Item_AssistCardData>)assistCards;
					dungeonPrepPanel9._data = data;
					if (_context != null)
					{
						num = 8;
						continue;
					}
					return;
				}
				case 9:
				{
					scenarioComponent = ((Entity)(YIUIComponent.ClientScene)).ScenarioComp();
					DungeonPrepData dungeonPrepData17 = new DungeonPrepData();
					if (scenarioComponent == null)
					{
						dungeonPrepData9 = dungeonPrepData17;
						dungeonPrepData7 = dungeonPrepData17;
						dungeonPrepPanel5 = this;
						num = 5;
					}
					else
					{
						dungeonPrepData9 = dungeonPrepData17;
						dungeonPrepData7 = dungeonPrepData17;
						dungeonPrepPanel5 = this;
						num = 3;
					}
					continue;
				}
				case 0:
					if (_data != null)
					{
						return;
					}
					num = 9;
					continue;
				case 5:
					dungeonPrepPanel4 = dungeonPrepPanel5;
					dungeonPrepData6 = dungeonPrepData7;
					dungeonPrepData8 = dungeonPrepData9;
					obj = null;
					goto IL_0191;
				case 8:
					_context.Data = _data;
					return;
				case 12:
					dungeonPrepPanel11 = dungeonPrepPanel3;
					dungeonPrepData18 = dungeonPrepData5;
					dungeonPrepData19 = dungeonPrepData4;
					obj2 = ((ScenarioComponent)(scenarioComponent)).GetStartupMemoryCards();
					goto IL_01c6;
				case 6:
					dungeonPrepPanel12 = dungeonPrepPanel8;
					dungeonPrepData20 = dungeonPrepData14;
					dungeonPrepData21 = dungeonPrepData13;
					obj3 = null;
					break;
				case 1:
					dungeonPrepPanel12 = dungeonPrepPanel8;
					dungeonPrepData20 = dungeonPrepData14;
					dungeonPrepData21 = dungeonPrepData13;
					obj3 = ((ScenarioComponent)(scenarioComponent)).GetStartupAssistCards();
					break;
				case 3:
					dungeonPrepPanel4 = dungeonPrepPanel5;
					dungeonPrepData6 = dungeonPrepData7;
					dungeonPrepData8 = dungeonPrepData9;
					obj = ((ScenarioComponent)(scenarioComponent)).GetStartupIPCharacters();
					goto IL_0191;
				case 2:
					dungeonPrepPanel11 = dungeonPrepPanel3;
					dungeonPrepData18 = dungeonPrepData5;
					dungeonPrepData19 = dungeonPrepData4;
					obj2 = null;
					goto IL_01c6;
				case 4:
				{
					DungeonPrepPanel dungeonPrepPanel6 = dungeonPrepPanel7;
					DungeonPrepData dungeonPrepData10 = dungeonPrepData11;
					dungeonPrepData12.MemoryCards = (List<MemoryCardBriefData>)memoryCards;
					if (scenarioComponent == null)
					{
						dungeonPrepData13 = dungeonPrepData10;
						dungeonPrepData14 = dungeonPrepData10;
						dungeonPrepPanel8 = dungeonPrepPanel6;
						num = 6;
					}
					else
					{
						dungeonPrepData13 = dungeonPrepData10;
						dungeonPrepData14 = dungeonPrepData10;
						dungeonPrepPanel8 = dungeonPrepPanel6;
						num = 1;
					}
					continue;
				}
				default:
					if (!((DungeonPrepPanel)(this)).IsPrepare)
					{
						return;
					}
					num = 0;
					continue;
				case 7:
					{
						DungeonPrepPanel dungeonPrepPanel = dungeonPrepPanel2;
						DungeonPrepData dungeonPrepData = dungeonPrepData2;
						dungeonPrepData3.Characters = (List<IPCharacterData>)characters;
						if (scenarioComponent == null)
						{
							dungeonPrepData4 = dungeonPrepData;
							dungeonPrepData5 = dungeonPrepData;
							dungeonPrepPanel3 = dungeonPrepPanel;
							num = 2;
						}
						else
						{
							dungeonPrepData4 = dungeonPrepData;
							dungeonPrepData5 = dungeonPrepData;
							dungeonPrepPanel3 = dungeonPrepPanel;
							num = 12;
						}
						continue;
					}
					IL_0191:
					characters = obj;
					dungeonPrepData3 = dungeonPrepData8;
					dungeonPrepData2 = dungeonPrepData6;
					dungeonPrepPanel2 = dungeonPrepPanel4;
					num = 7;
					continue;
					IL_01c6:
					memoryCards = obj2;
					dungeonPrepData12 = dungeonPrepData19;
					dungeonPrepData11 = dungeonPrepData18;
					dungeonPrepPanel7 = dungeonPrepPanel11;
					num = 4;
					continue;
				}
				assistCards = obj3;
				dungeonPrepData16 = dungeonPrepData21;
				dungeonPrepData15 = dungeonPrepData20;
				dungeonPrepPanel10 = dungeonPrepPanel12;
				num = 11;
			}
		}

		private string CalcRecordScoreText()
		{
			List<MemoryCardBriefData> list = default;
						goto __obf_state_659_default;
			__obf_state_659_default:
				list = ((DungeonPrepPanel)(this)).GetMemoryCards();
				if (list != null)
				{
					goto __obf_state_659_1;
				}
				goto IL_001a;
			__obf_state_659_1:
				if (list.Count != 0)
				{
					goto __obf_state_659_0;
				}
				goto IL_001a;
			__obf_state_659_0:
				{
					return DungeonPrepFlow.CalcMemoryCardTotalPoint((DungeonPrepData)(_data)).ToString();
				}
			IL_001a:
				return string.Empty;


		}

		private string CalcGradeLevelText()
		{
			int num = 0;
			DungeonPrepData dungeonPrepData = default;
			int num2 = default;
			int num4 = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				case 2:
					num3 = dungeonPrepData.Difficulty;
					goto IL_007e;
				case 3:
					num2 = num4;
					if (num2 > 0)
					{
						num = 4;
						continue;
					}
					return string.Empty;
				case 1:
					num3 = 0;
					goto IL_007e;
				case 4:
					{
						return ZString.Format((string)("lv{0}"), (num2));
					}
					IL_007e:
					num4 = num3;
					num = 3;
					continue;
				}
				DungeonPrepData data = _data;
				if (data == null)
				{
					dungeonPrepData = data;
					num = 1;
				}
				else
				{
					dungeonPrepData = data;
					num = 2;
				}
			}
		}

		private List<RecordSlotRule> BuildSlotRules(int scriptID)
		{
			int num = 7;
			cfg.Cultivation.CCultivationScript cCultivationScript = default;
			List<RecordSlotRule> list4 = default;
			int num3 = default;
			List<RecordSlotRule> list2 = default;
			List<int> list = default;
			int num5 = default;
			int num4 = default;
			List<RecordSlotRule> list5 = default;
			List<RecordSlotRule> list7 = default;
			int num2 = default;
			int num9 = default;
			int num7 = default;
			cfg.Cultivation.EScriptType? eScriptType2 = default;
			cfg.Cultivation.EScriptType? eScriptType3 = default;
			int num8 = default;
			List<RecordSlotRule> list6 = default;
			RecordSlotRule item = default;
			List<RecordSlotRule> list10 = default;
			RecordSlotRule recordSlotRule3 = default;
			RecordSlotRule recordSlotRule5 = default;
			List<RecordSlotRule> list12 = default;
			RecordSlotRule recordSlotRule7 = default;
			RecordSlotRule recordSlotRule8 = default;
			object allowedScriptIds = default;
			while (true)
			{
				int num6;
				List<RecordSlotRule> list3;
				RecordSlotRule recordSlotRule;
				cfg.Cultivation.EScriptType? eScriptType;
				int num10;
				switch (num)
				{
				case 12:
					if (((cfg.Cultivation.CCultivationScript)(cCultivationScript)).MaxMemoryCardNum <= ExprUtility.Multiply((-1691519837), (0)))
					{
						num6 = 2;
						goto IL_0353;
					}
					num = 11;
					continue;
				case 4:
					list3 = list4;
					recordSlotRule = DungeonPrepPanel.CreateAnyRule((num3));
					goto IL_038b;
				case 1:
					list2 = new List<RecordSlotRule>();
					list = ((cfg.Cultivation.CCultivationScript)(cCultivationScript)).MemoryCardScriptID;
					if (list != null)
					{
						num = 15;
						continue;
					}
					goto IL_050b;
				case 20:
					eScriptType = ((cfg.Cultivation.CCultivationScript)(cCultivationScript)).Type;
					goto IL_0345;
				case 16:
					if (num5 < num4)
					{
						num = 8;
						continue;
					}
					return list5;
				case 13:
					num10 = 1;
					goto IL_0361;
				case 10:
					num10 = ((cfg.Cultivation.CCultivationScript)(cCultivationScript)).MaxMemoryCardNum;
					goto IL_0361;
				case 3:
				{
					List<RecordSlotRule> list8 = list7;
					if (num2 <= 0)
					{
						list4 = list8;
						num = 4;
					}
					else
					{
						list4 = list8;
						num = 18;
					}
					continue;
				}
				case 14:
					num4 = num9;
					list5 = new List<RecordSlotRule>(num4);
					num5 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_01a6;
				case 9:
					if (num7 >= num3)
					{
						return list7;
					}
					num = 3;
					continue;
				case 5:
					eScriptType2 = eScriptType3;
					if (eScriptType2.HasValue)
					{
						num = 0;
						continue;
					}
					break;
				case 0:
					switch (eScriptType2.GetValueOrDefault())
					{
					case cfg.Cultivation.EScriptType.GrandSlam:
						num = 1;
						continue;
					case cfg.Cultivation.EScriptType.Story:
						num = 17;
						continue;
					case cfg.Cultivation.EScriptType.Cultivation:
						num = 12;
						continue;
					}
					break;
				case 19:
					num3 = num8;
					list7 = new List<RecordSlotRule>(num3);
					num7 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_019a;
				case 17:
					num2 = DungeonPrepPanel.GetChapterCultivationScriptId((scriptID));
					num = ((((cfg.Cultivation.CCultivationScript)(cCultivationScript)).MaxMemoryCardNum <= ExprUtility.Multiply((-1691519837), (0))) ? 13 : 10);
					continue;
				default:
					cCultivationScript = ((cfg.Cultivation.TbCultivationScript)(((Tables)(CfgManager.tables)).TbCultivationScript)).GetOrDefault((scriptID));
					num = ((cCultivationScript != null) ? 20 : 2);
					continue;
				case 6:
					list6.Add(item);
					num7 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_019a;
				case 11:
					num6 = ((cfg.Cultivation.CCultivationScript)(cCultivationScript)).MaxMemoryCardNum;
					goto IL_0353;
				case 8:
					list5.Add(DungeonPrepPanel.CreateScriptRule((scriptID), (num4)));
					num5 += 1;
					goto IL_01a6;
				case 2:
					eScriptType = null;
					goto IL_0345;
				case 18:
					list3 = list4;
					recordSlotRule = DungeonPrepPanel.CreateScriptRule((num2), (num3));
					goto IL_038b;
				case 15:
					{
						List<int>.Enumerator enumerator = list.GetEnumerator();
						try
						{
							while (true)
							{
								IL_03c0:
								num = 1;
								while (true)
								{
									switch (num)
									{
									case 1:
										if (enumerator.MoveNext())
										{
											num = 0;
											continue;
										}
										goto end_IL_03ad;
									}
									int current = enumerator.Current;
									list2.Add(DungeonPrepPanel.CreateScriptRule((current), (1)));
									goto IL_03c0;
									continue;
									end_IL_03ad:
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
						goto IL_050b;
					}
					IL_038b:
					item = recordSlotRule;
					list6 = list3;
					num = 6;
					continue;
					IL_019a:
					num = 9;
					continue;
					IL_0345:
					eScriptType3 = eScriptType;
					num = 5;
					continue;
					IL_01a6:
					num = 16;
					continue;
					IL_050b:
					num = 2;
					while (true)
					{
						List<RecordSlotRule> list13;
						RecordSlotRule recordSlotRule9;
						RecordSlotRule recordSlotRule10;
						object obj;
						List<RecordSlotRule> list9;
						RecordSlotRule recordSlotRule2;
						RecordSlotRule recordSlotRule4;
						switch (num)
						{
						case 3:
							list13 = list10;
							recordSlotRule9 = recordSlotRule3;
							recordSlotRule10 = recordSlotRule5;
							obj = new HashSet<int>(list);
							break;
						case 1:
						{
							List<RecordSlotRule> list11 = list12;
							RecordSlotRule recordSlotRule6 = recordSlotRule7;
							recordSlotRule8.AllowedScriptIds = (HashSet<int>)allowedScriptIds;
							recordSlotRule6.SelectCount = ExprUtility.Xor((-2097817526), (-2097817525));
							recordSlotRule6.MaxSelectCount = 1;
							list11.Add(recordSlotRule6);
							return list2;
						}
						case 4:
							list13 = list10;
							recordSlotRule9 = recordSlotRule3;
							recordSlotRule10 = recordSlotRule5;
							obj = null;
							break;
						default:
							list9 = list2;
							recordSlotRule2 = new RecordSlotRule
							{
								EmptyText = Lang.GetText((300879), (((byte)(0))) != 0)
							};
							recordSlotRule4 = recordSlotRule2;
							if (list != null)
							{
								recordSlotRule5 = recordSlotRule4;
								recordSlotRule3 = recordSlotRule2;
								list10 = list9;
								num = 0;
								continue;
							}
							goto IL_0529;
						case 0:
							{
								list9 = list10;
								recordSlotRule2 = recordSlotRule3;
								recordSlotRule4 = recordSlotRule5;
								if (list.Count <= ExprUtility.Multiply((-1691519837), (0)))
								{
									goto IL_0529;
								}
								recordSlotRule5 = recordSlotRule4;
								recordSlotRule3 = recordSlotRule2;
								list10 = list9;
								num = 3;
								continue;
							}
							IL_0529:
							recordSlotRule5 = recordSlotRule4;
							recordSlotRule3 = recordSlotRule2;
							list10 = list9;
							num = 4;
							continue;
						}
						allowedScriptIds = obj;
						recordSlotRule8 = recordSlotRule10;
						recordSlotRule7 = recordSlotRule9;
						list12 = list13;
						num = 1;
					}
					IL_0353:
					num9 = num6;
					num = 14;
					continue;
					IL_0361:
					num8 = num10;
					num = 19;
					continue;
				}
				break;
			}
			return new List<RecordSlotRule>();
		}

		private static RecordSlotRule CreateScriptRule(int scriptID, int selectCount)
		{
			RecordSlotRule recordSlotRule = new RecordSlotRule
			{
				EmptyText = CultivationViewUtil.GetChapterNameByScriptID((scriptID))
			};
			HashSet<int> hashSet = new HashSet<int>();
			((HashSet<int>)(hashSet)).Add((scriptID));
			recordSlotRule.AllowedScriptIds = hashSet;
			recordSlotRule.SelectCount = selectCount;
			recordSlotRule.MaxSelectCount = selectCount;
			return recordSlotRule;
		}

		private static RecordSlotRule CreateAnyRule(int selectCount)
		{
			return new RecordSlotRule
			{
				EmptyText = "任意",
				SelectCount = selectCount,
				MaxSelectCount = selectCount
			};
		}

		private static int GetChapterCultivationScriptId(int storyScriptId)
		{
			switch (0)
			{
			default:
			{
				List<cfg.Cultivation.CCultivationChapter>.Enumerator enumerator = ((cfg.Cultivation.TbCultivationChapter)(((Tables)(CfgManager.tables)).TbCultivationChapter)).DataList.GetEnumerator();
				try
				{
					cfg.Cultivation.CCultivationChapter current = default;
					while (true)
					{
						IL_00a4:
						int num = 1;
						while (true)
						{
							switch (num)
							{
							case 3:
								return ((cfg.Cultivation.CCultivationChapter)(current)).CultivationScriptID;
							default:
								current = enumerator.Current;
								if (current != null)
								{
									num = 2;
									continue;
								}
								break;
							case 2:
								if (((cfg.Cultivation.CCultivationChapter)(current)).StoryScriptID == storyScriptId)
								{
									num = 3;
									continue;
								}
								break;
							case 1:
								if (enumerator.MoveNext())
								{
									num = 0;
									continue;
								}
								goto end_IL_0046;
							}
							goto IL_00a4;
							continue;
							end_IL_0046:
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
					_ => 0, 
				};
			}
			}
		}

		static DungeonPrepPanel()
		{
			Item_PrgTabBase.ETabSeq[] array = new Item_PrgTabBase.ETabSeq[5];
			EncryptionService<DefaultStaticEncryptionScope>.DecryptInitializeArray(array, __ldtoken(<PrivateImplementationDetails>.E528F4309E1413E6BC35AEA5D8DB8519384D2FCC33F9DD5D1126D73F104CF92A), 20, 55, -497032463);
			TabSeqs = array;
		}
	}
}
