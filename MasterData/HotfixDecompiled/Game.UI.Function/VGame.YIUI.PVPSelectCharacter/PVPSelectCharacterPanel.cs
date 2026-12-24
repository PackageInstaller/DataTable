namespace VGame.YIUI.PVPSelectCharacter
{
	[PanelEvent]
	public sealed class PVPSelectCharacterPanel : PVPSelectCharacterPanelBase
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass102_0
		{
			public Dictionary<cfg.numeric.ENumericId, FP> values;

			internal void <FillAttrStats>b__0(CCharacterAttrShowConf conf, Item_State item, int idx)
			{
				PVPSelectCharacterPanel.SetAttrStat((CCharacterAttrShowConf)(conf), (Item_State)(item), (Dictionary<cfg.numeric.ENumericId, FP>)(values));
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <EnterCoreBoxSelect>d__61 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public PVPSelectCharacterPanel <>4__this;

			private PVPArenaComponent <arena>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				PVPSelectCharacterPanel pVPSelectCharacterPanel = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 3 : 2);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0129;
						default:
							<arena>5__2 = ((YIUI_PVPSelectCharacterComponent)(pVPSelectCharacterPanel._comp)).Arena();
							eTTask = ((ETTask)(((BasePanel)(pVPSelectCharacterPanel)).CloseAsync((((byte)(1))) != 0, (((byte)(0))) != 0, (EWindowCloseOption)(0)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_0129;
						case 0:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								((PVPArenaComponent)(<arena>5__2)).SwitchPhase((EPVPArenaPhase)(3));
								break;
							}
							IL_0129:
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
					<arena>5__2 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<arena>5__2 = null;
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
		private struct <EnterMainEntranceAsync>d__48 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public PVPSelectCharacterPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				PVPSelectCharacterPanel pVPSelectCharacterPanel = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 7 : 4);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00c6;
						case 5:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							num2 = ((num != (1)) ? 0 : 2);
							continue;
						case 6:
							((ETTask)(eTTask)).GetResult();
							eTTask = ((ETTask)(PVPSettlePresentation.BackToEntranceAsync((ExprUtility.Multiply((-1691519837), (0)))))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 5;
								continue;
							}
							goto IL_00c6;
						case 4:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_008b;
						case 1:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 0:
							eTTask = ((ETTask)(((BasePanel)(pVPSelectCharacterPanel)).CloseAsync((((byte)(1))) != 0, (((byte)(0))) != 0, (EWindowCloseOption)(0)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_008b;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_00c6:
							num2 = 3;
							continue;
							IL_008b:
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
		private struct <FillAttrStats>d__102 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Dictionary<cfg.numeric.ENumericId, FP> values;

			public List<CCharacterAttrShowConf> confs;

			public PooledUIElementCollection<Item_State> items;

			public RectTransform root;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num != 0) ? 3 : 4);
					<>c__DisplayClass102_0 obj = default;
					ETTask<YIUIAsyncMatchResult> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 6:
							if ((UnityEngine.Object)(root) == (UnityEngine.Object)(null))
							{
								break;
							}
							num2 = 5;
							continue;
						default:
							obj = new <>c__DisplayClass102_0();
							obj.values = values;
							if (confs != null)
							{
								num2 = 1;
								continue;
							}
							break;
						case 5:
							eTTask = ((ETTask<YIUIAsyncMatchResult>)(YIUIMatchUIElementHelper.MatchAsync((IReadOnlyList<CCharacterAttrShowConf>)(confs), (PooledUIElementCollection<Item_State>)(items), (Action<CCharacterAttrShowConf, Item_State, int>)(new Action<CCharacterAttrShowConf, Item_State, int>(obj.<FillAttrStats>b__0)), (RectTransform)(root), (default)))).GetAwaiter();
							if (!((ETTask<YIUIAsyncMatchResult>)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_012a;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							if (items != null)
							{
								num2 = 6;
								continue;
							}
							break;
						case 4:
							eTTask = (ETTask<YIUIAsyncMatchResult>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_012a;
						case 2:
							{
								((ETTask<YIUIAsyncMatchResult>)(eTTask)).GetResult();
								break;
							}
							IL_012a:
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
		private struct <HideStatViewAsync>d__65 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public PVPSelectCharacterPanel <>4__this;

			private int <version>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				PVPSelectCharacterPanel pVPSelectCharacterPanel = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 3 : 2);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 0:
							((ETTask)(eTTask)).GetResult();
							if (<version>5__2 != pVPSelectCharacterPanel._statViewHideVersion)
							{
								break;
							}
							num2 = 4;
							continue;
						default:
							<version>5__2 = (pVPSelectCharacterPanel._statViewHideVersion += ExprUtility.Xor((-2097817526), (-2097817525)));
							((PVPSelectCharacterPanel)(pVPSelectCharacterPanel)).SetExpand((PVPSelectCharacterPanelBase.EExpand)(1));
							eTTask = ((ETTask)(((UIBase)(pVPSelectCharacterPanel)).PlayByCustomAnimEvent((string)("UI_PVPSelectCharacterPanel_StatView_Hide")))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_0057;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0057;
						case 4:
							{
								((GameObject)(((UnityEngine.Component)(((PVPSelectCharacterPanelBase)(pVPSelectCharacterPanel)).u_ComStatViewRectTransform)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
								((GameObject)(((UnityEngine.Component)(((PVPSelectCharacterPanelBase)(pVPSelectCharacterPanel)).u_ComPnl_StyleViewRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
								break;
							}
							IL_0057:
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
		private struct <LoadCharacter>d__68 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public PVPSelectCharacterPanel <>4__this;

			public int slotIndex;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				PVPSelectCharacterPanel pVPSelectCharacterPanel = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 3 : 9);
					ETTask eTTask = default;
					int num3 = default;
					int num4 = default;
					PreBattleViewComponent preBattleViewComponent = default;
					while (true)
					{
						switch (num2)
						{
						case 6:
							Log.Info((string)(ZString.Format((string)("[PVPSelect] LoadCharacter skip: preview missing slot={0}"), (slotIndex))));
							break;
						case 2:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 0:
							Log.Info((string)(ZString.Format((string)("[PVPSelect] LoadCharacter skip: no PreBattleViewComponent slot={0}"), (slotIndex))));
							break;
						case 1:
							num3 = ((YIUI_PVPSelectCharacterComponent)(pVPSelectCharacterPanel._comp)).GetCurrentSlotIndex();
							num4 = ((YIUI_PVPSelectCharacterComponent)(pVPSelectCharacterPanel._comp)).GetTeamSlotVtypeId((slotIndex));
							if (slotIndex == num3)
							{
								num2 = 8;
								continue;
							}
							goto IL_0299;
						case 4:
							Log.Info((string)(ZString.Format((string)("[PVPSelect] LoadCharacter skip: slot={0} current={1} slotVtype={2}"), (slotIndex), (num3), (num4))));
							break;
						case 10:
							preBattleViewComponent = ((Entity)(((Scene)(YIUIComponent.ClientScene)).CurrentScene())).GetComponent<PreBattleViewComponent>();
							num2 = ((preBattleViewComponent != null) ? 7 : 0);
							continue;
						case 9:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_02b1;
						case 7:
							Log.Info((string)(ZString.Format((string)("[PVPSelect] LoadCharacter apply slot={0} vtype={1}"), (slotIndex), (((PVPBattleCharacterData)(pVPSelectCharacterPanel._comp.PreviewBattleCharacter)).CharacterID))));
							eTTask = ((ETTask)(((PreBattleViewComponent)(preBattleViewComponent)).SelectCharacterToSlot((slotIndex), (PVPBattleCharacterData)(pVPSelectCharacterPanel._comp.PreviewBattleCharacter)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_02b1;
						case 8:
							if (num4 <= 0)
							{
								num2 = 10;
								continue;
							}
							goto IL_0299;
						default:
							num2 = ((pVPSelectCharacterPanel._comp.PreviewBattleCharacter == null) ? 6 : 1);
							continue;
						case 5:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0299:
							num2 = 4;
							continue;
							IL_02b1:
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
		private struct <NextRoundRefresh>d__62 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public PVPSelectCharacterPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				PVPSelectCharacterPanel pVPSelectCharacterPanel = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 2 : 3);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 8:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00b0;
						default:
							num2 = ((num == (1)) ? 8 : 4);
							continue;
						case 0:
							((ETTask)(eTTask)).GetResult();
							if (pVPSelectCharacterPanel._comp == null)
							{
								break;
							}
							num2 = 7;
							continue;
						case 7:
							eTTask = ((ETTask)(((PVPSelectCharacterPanel)(pVPSelectCharacterPanel)).RefreshAll((((byte)(1))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 6;
								continue;
							}
							goto IL_00b0;
						case 4:
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitFrameAsync((ETCancellationToken)(null)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_0075;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0075;
						case 6:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 5:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_00b0:
							num2 = 5;
							continue;
							IL_0075:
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
		private struct <NotifyTeamConfirmedForGuide>d__60 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public PVPSelectCharacterPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				PVPSelectCharacterPanel pVPSelectCharacterPanel = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 4 : 2);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							if (!((PVPSelectCharacterPanel)(pVPSelectCharacterPanel)).IsConfirmed())
							{
								break;
							}
							num2 = 3;
							continue;
						default:
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitFrameAsync((ETCancellationToken)(null)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 5;
								continue;
							}
							goto IL_00ac;
						case 1:
							((ETTask)(eTTask)).GetResult();
							if (pVPSelectCharacterPanel._comp == null)
							{
								break;
							}
							num2 = 0;
							continue;
						case 5:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00ac;
						case 3:
							{
								((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).FireEvent((new Evt_NewbieGuideWaitEventNotify
								{
									Key = "PVPSelectCharacter_team_confirmed"
								}));
								break;
							}
							IL_00ac:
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
		private struct <OnCharacterSelectedAsync>d__83 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public PVPSelectCharacterPanel <>4__this;

			public PVPCharacterItem item;

			public int index;

			private int <generation>5__2;

			private int <slotIndex>5__3;

			private int <prevPreviewId>5__4;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				PVPSelectCharacterPanel pVPSelectCharacterPanel = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 8 : 4);
					ETTask eTTask = default;
					int num3 = default;
					ETTask<YIUIAsyncMatchResult> eTTask2 = default;
					YIUIAsyncMatchResult yIUIAsyncMatchResult = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							if (!((PVPSelectCharacterPanel)(pVPSelectCharacterPanel)).IsWaitingConfirm())
							{
								num2 = 9;
								continue;
							}
							goto IL_01f5;
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01e9;
						case 14:
							if (((PVPSelectCharacterPanel)(pVPSelectCharacterPanel)).IsConfirmed())
							{
								break;
							}
							num2 = 0;
							continue;
						case 1:
							((PVPCharacterItem)(((PooledUIElementCollection<PVPCharacterItem>)(pVPSelectCharacterPanel._pvpCharacterItems))[(num3)])).SetSelect((((num3 == index) ? ((byte)1) : ((byte)0))) != 0, (((byte)(1))) != 0);
							num3 = ExprUtility.Add((num3), (ExprUtility.Xor((-2097817526), (-2097817525))));
							goto IL_00e0;
						case 7:
							((ETTask)(eTTask)).GetResult();
							if (<generation>5__2 == pVPSelectCharacterPanel._previewGeneration)
							{
								num2 = 14;
								continue;
							}
							break;
						case 13:
							eTTask2 = ((ETTask<YIUIAsyncMatchResult>)(((PVPSelectCharacterPanel)(pVPSelectCharacterPanel)).RefreshTeamSlots((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).GetAwaiter();
							if (!((ETTask<YIUIAsyncMatchResult>)(eTTask2)).IsCompleted)
							{
								num2 = 12;
								continue;
							}
							goto IL_0116;
						case 16:
							yIUIAsyncMatchResult = ((ETTask<YIUIAsyncMatchResult>)(eTTask2)).GetResult();
							if (<generation>5__2 != pVPSelectCharacterPanel._previewGeneration)
							{
								break;
							}
							num2 = 15;
							continue;
						case 12:
							num = (<>1__state = 0);
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
							return;
						case 10:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 6:
							num2 = ((num3 >= ((PooledUIElementCollection<PVPCharacterItem>)(pVPSelectCharacterPanel._pvpCharacterItems)).Count) ? 13 : 1);
							continue;
						case 15:
							if (!((PVPSelectCharacterPanel)(pVPSelectCharacterPanel)).IsConfirmed())
							{
								if (yIUIAsyncMatchResult == YIUIAsyncMatchResult.Committed)
								{
									num2 = 2;
									continue;
								}
								goto IL_01f5;
							}
							break;
						case 11:
							eTTask = ((ETTask)(((PVPSelectCharacterPanel)(pVPSelectCharacterPanel)).SelectVType())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 10;
								continue;
							}
							goto IL_01e9;
						case 5:
							<generation>5__2 = (pVPSelectCharacterPanel._previewGeneration += 1);
							<slotIndex>5__3 = ((YIUI_PVPSelectCharacterComponent)(pVPSelectCharacterPanel._comp)).GetCurrentSlotIndex();
							<prevPreviewId>5__4 = ((PVPSelectCharacterPanel)(pVPSelectCharacterPanel)).GetCurrentSlotPreviewId((<slotIndex>5__3));
							((YIUI_PVPSelectCharacterComponent)(pVPSelectCharacterPanel._comp)).SelectCandidate((PVPIPCharacterData)(((PVPCharacterItem)(item)).IPCharacterData));
							num3 = ExprUtility.Multiply((-1691519837), (0));
							goto IL_00e0;
						case 9:
							((PVPSelectCharacterPanel)(pVPSelectCharacterPanel)).PlayCurrentSlotLinkAnim((<slotIndex>5__3), (<prevPreviewId>5__4));
							goto IL_01f5;
						case 8:
							eTTask2 = (ETTask<YIUIAsyncMatchResult>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0116;
						default:
							num2 = ((num == (1)) ? 3 : 5);
							continue;
						case 0:
							{
								((ETTask)(((PVPSelectCharacterPanel)(pVPSelectCharacterPanel)).LoadCharacter((<slotIndex>5__3)))).Coroutine();
								((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).FireEvent((new Evt_NewbieGuideWaitEventNotify
								{
									Key = "PVPSelectCharacter_vtype_click"
								}));
								break;
							}
							IL_0116:
							num2 = 16;
							continue;
							IL_00e0:
							num2 = 6;
							continue;
							IL_01f5:
							num2 = 11;
							continue;
							IL_01e9:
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
		private struct <OnCloseTween>d__37 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public PVPSelectCharacterPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				PVPSelectCharacterPanel pVPSelectCharacterPanel = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 3 : 6);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 4:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_006b;
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_015d;
						default:
							num2 = ((num != (1)) ? 1 : 4);
							continue;
						case 2:
							((ETTask)(eTTask)).GetResult();
							eTTask = ((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<ScreenTransitionPanel, float, float, float>((-1530698754), (1908845755), (-1530698754), (EWindowOpenOption)(ExprUtility.Multiply((-1691519837), (0)))))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_006b;
						case 0:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 5:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							eTTask = ((ETTask)(((UIBase)(pVPSelectCharacterPanel)).PlayByAnimEventHide())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 5;
								continue;
							}
							goto IL_015d;
						case 7:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_015d:
							num2 = 2;
							continue;
							IL_006b:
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
		private struct <OnEventSelectCharacterAction>d__49 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public PVPSelectCharacterPanel <>4__this;

			private EPVPSelectConfirmResult <result>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				PVPSelectCharacterPanel pVPSelectCharacterPanel = <>4__this;
				try
				{
					int num2 = num switch
					{
						0 => 13, 
						2 => 1, 
						1 => 3, 
						_ => 16, 
					};
					ETTask<EPVPSelectConfirmResult> eTTask3 = default;
					ETTask<YIUIAsyncMatchResult> eTTask2 = default;
					ETTask eTTask = default;
					StyleViewComponent styleViewComponent = default;
					while (true)
					{
						switch (num2)
						{
						case 4:
							num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
							<>u__1 = eTTask3;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask3, ref this);
							return;
						case 18:
							num = (<>1__state = 2);
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
							return;
						case 14:
							num2 = 20;
							continue;
						case 13:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_012f;
						case 1:
							eTTask2 = (ETTask<YIUIAsyncMatchResult>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_03f2;
						case 11:
							((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30063), (HashSet<ulong>)(null), ((ulong)ExprUtility.Multiply((-1691519837), (0))), (((byte)(0))) != 0, (GameObject)(null), (-1));
							eTTask3 = ((ETTask<EPVPSelectConfirmResult>)(((YIUI_PVPSelectCharacterComponent)(pVPSelectCharacterPanel._comp)).ConfirmCurrentSelection())).GetAwaiter();
							if (!((ETTask<EPVPSelectConfirmResult>)(eTTask3)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_02cb;
						case 10:
							((StyleViewComponent)(styleViewComponent)).CloseSkillPopupsImmediate();
							goto case 14;
						default:
							num2 = (((PVPSelectCharacterPanel)(pVPSelectCharacterPanel)).IsConfirmed() ? 6 : 0);
							continue;
						case 6:
							((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).FireEvent((new Evt_NewbieGuideWaitEventNotify
							{
								Key = "PVPSelectCharacter_go_corebox"
							}));
							eTTask = ((ETTask)(((PVPSelectCharacterPanel)(pVPSelectCharacterPanel)).EnterCoreBoxSelect())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 19;
								continue;
							}
							goto IL_012f;
						case 17:
							((GameObject)(((UnityEngine.Component)(((PVPSelectCharacterPanelBase)(pVPSelectCharacterPanel)).u_ComClose_StyleViewButton)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
							goto IL_0123;
						case 2:
							((ETTask)(((PVPSelectCharacterPanel)(pVPSelectCharacterPanel)).NextRoundRefresh())).Coroutine();
							break;
						case 5:
						{
							EPVPSelectConfirmResult ePVPSelectConfirmResult = ((ETTask<EPVPSelectConfirmResult>)(eTTask3)).GetResult();
							<result>5__2 = ePVPSelectConfirmResult;
							eTTask2 = ((ETTask<YIUIAsyncMatchResult>)(((PVPSelectCharacterPanel)(pVPSelectCharacterPanel)).RefreshTeamSlots((((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask<YIUIAsyncMatchResult>)(eTTask2)).IsCompleted)
							{
								num2 = 18;
								continue;
							}
							goto IL_03f2;
						}
						case 8:
						{
							StyleViewComponent styleViewComponent2 = ((PVPSelectCharacterPanelBase)(pVPSelectCharacterPanel)).u_UIStyleViewComponent;
							if (styleViewComponent2 == null)
							{
								styleViewComponent = styleViewComponent2;
								num2 = 14;
							}
							else
							{
								styleViewComponent = styleViewComponent2;
								num2 = 10;
							}
							continue;
						}
						case 20:
							if ((UnityEngine.Object)(((PVPSelectCharacterPanelBase)(pVPSelectCharacterPanel)).u_ComClose_StyleViewButton) != (UnityEngine.Object)(null))
							{
								num2 = 17;
								continue;
							}
							goto IL_0123;
						case 3:
							eTTask3 = (ETTask<EPVPSelectConfirmResult>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_02cb;
						case 0:
							if (((PVPSelectCharacterPanel)(pVPSelectCharacterPanel)).IsWaitingConfirm())
							{
								break;
							}
							num2 = 11;
							continue;
						case 7:
							num2 = ((<result>5__2 != (EPVPSelectConfirmResult)ExprUtility.Xor((-2097817526), (-2097817525))) ? 15 : 2);
							continue;
						case 19:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 9:
							((ETTask<YIUIAsyncMatchResult>)(eTTask2)).GetResult();
							if (<result>5__2 != EPVPSelectConfirmResult.Failed)
							{
								num2 = 8;
								continue;
							}
							break;
						case 12:
							((ETTask)(eTTask)).GetResult();
							break;
						case 15:
							{
								((PVPSelectCharacterPanel)(pVPSelectCharacterPanel)).ApplyConfirmedState();
								break;
							}
							IL_02cb:
							num2 = 5;
							continue;
							IL_03f2:
							num2 = 9;
							continue;
							IL_0123:
							num2 = 7;
							continue;
							IL_012f:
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
		private struct <OnOpen>d__41 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public PVPSelectCharacterPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				PVPSelectCharacterPanel pVPSelectCharacterPanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 0 : 1);
					ETTask eTTask2 = default;
					ETTask<bool> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							eTTask2 = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00ea;
						case 4:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01f5;
						case 6:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 7:
							((YIUI_PVPSelectCharacterComponent)(pVPSelectCharacterPanel._comp)).ResetSelectState();
							eTTask2 = ((ETTask)(((PVPSelectCharacterPanel)(pVPSelectCharacterPanel)).RefreshAll((((byte)(1))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask2)).IsCompleted)
							{
								num2 = 5;
								continue;
							}
							goto IL_00ea;
						case 5:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
							return;
						case 2:
							((ETTask)(eTTask2)).GetResult();
							((PVPSelectCharacterPanel)(pVPSelectCharacterPanel)).PlayBGM();
							eTTask = ((ETTask<bool>)(((PVPSelectCharacterPanel)(pVPSelectCharacterPanel)).<>n__0())).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 6;
								continue;
							}
							goto IL_01f5;
						default:
							num2 = ((num != (1)) ? 7 : 4);
							continue;
						case 3:
							{
								flag = ((ETTask<bool>)(eTTask)).GetResult();
								break;
							}
							IL_01f5:
							num2 = 3;
							continue;
							IL_00ea:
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
		private struct <OnTeamSlotSelectAsync>d__81 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public PVPSelectCharacterPanel <>4__this;

			public int generation;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				PVPSelectCharacterPanel pVPSelectCharacterPanel = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 2 : 1);
					ETTask<YIUIAsyncMatchResult> eTTask2 = default;
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							eTTask2 = (ETTask<YIUIAsyncMatchResult>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0111;
						case 7:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 3:
							eTTask = ((ETTask)(((PVPSelectCharacterPanel)(pVPSelectCharacterPanel)).SelectVType())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 7;
								continue;
							}
							goto IL_0221;
						case 8:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0221;
						case 6:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
							return;
						case 5:
							if (((PVPSelectCharacterPanel)(pVPSelectCharacterPanel)).IsWaitingConfirm())
							{
								break;
							}
							num2 = 3;
							continue;
						case 0:
							eTTask2 = ((ETTask<YIUIAsyncMatchResult>)(((PVPSelectCharacterPanel)(pVPSelectCharacterPanel)).RefreshTeamSlots((((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask<YIUIAsyncMatchResult>)(eTTask2)).IsCompleted)
							{
								num2 = 6;
								continue;
							}
							goto IL_0111;
						case 9:
						{
							YIUIAsyncMatchResult yIUIAsyncMatchResult = ((ETTask<YIUIAsyncMatchResult>)(eTTask2)).GetResult();
							if (generation == pVPSelectCharacterPanel._previewGeneration && yIUIAsyncMatchResult == YIUIAsyncMatchResult.Committed)
							{
								num2 = 5;
								continue;
							}
							break;
						}
						default:
							num2 = ((num == (1)) ? 8 : 0);
							continue;
						case 4:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0111:
							num2 = 9;
							continue;
							IL_0221:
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
		private struct <PlayCandidateShowAsync>d__89 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public PVPSelectCharacterPanel <>4__this;

			private List<ETTask> <attrTasks>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				PVPSelectCharacterPanel pVPSelectCharacterPanel = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 7 : 6);
					ETTask eTTask = default;
					PVPCharacterItem pVPCharacterItem = default;
					ETTask eTTask2 = default;
					int num3 = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							((ETTask)(eTTask)).GetResult();
							goto end_IL_0034;
						case 10:
							if (!(UnityEngine.Object)(pVPCharacterItem.OwnerGameObject) == (UnityEngine.Object)(null))
							{
								num2 = 8;
								break;
							}
							goto IL_03a3;
						case 4:
							eTTask = ((ETTask)(ETTaskHelper.WaitAll((List<ETTask>)(<attrTasks>5__2)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 13;
								break;
							}
							goto IL_00f6;
						case 13:
							num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 6:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0080;
						case 5:
							eTTask = ((ETTask)(eTTask2)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 12;
								break;
							}
							goto IL_0080;
						case 1:
							pVPCharacterItem = ((PooledUIElementCollection<PVPCharacterItem>)(pVPSelectCharacterPanel._pvpCharacterItems))[(num3)];
							if (pVPCharacterItem != null)
							{
								num2 = 10;
								break;
							}
							goto IL_03a3;
						case 3:
							num3 += 1;
							goto IL_0238;
						case 11:
							num2 = ((num3 < ((PooledUIElementCollection<PVPCharacterItem>)(pVPSelectCharacterPanel._pvpCharacterItems)).Count) ? 1 : 5);
							break;
						default:
							num2 = ((num != (1)) ? 0 : 14);
							break;
						case 9:
							<attrTasks>5__2.Add(((PVPCharacterItem)(pVPCharacterItem)).PlayAttributeShow());
							goto IL_03a3;
						case 15:
							((ETTask)(eTTask)).GetResult();
							if (<attrTasks>5__2.Count > 0)
							{
								num2 = 4;
								break;
							}
							goto end_IL_0034;
						case 0:
							((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30220), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (GameObject)(null), (-1));
							eTTask2 = YIUIMatchUIElementHelper.PlayElementsAnimAsync((IReadOnlyList<PVPCharacterItem>)(pVPSelectCharacterPanel._pvpCharacterItems), (RectTransform)(((PVPSelectCharacterPanelBase)(pVPSelectCharacterPanel)).u_ComCharacterListYIUIMatchUIElementSlot.rectTransform), (UIAnimationAdapter.UIAnimEvent)(0));
							<attrTasks>5__2 = new List<ETTask>();
							num3 = 0;
							goto IL_0238;
						case 12:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 8:
							if (((GameObject)(pVPCharacterItem.OwnerGameObject)).activeInHierarchy)
							{
								num2 = 9;
								break;
							}
							goto IL_03a3;
						case 14:
							{
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_00f6;
							}
							IL_0080:
							num2 = 15;
							break;
							IL_03a3:
							num2 = 3;
							break;
							IL_00f6:
							num2 = 2;
							break;
							IL_0238:
							num2 = 11;
							break;
						}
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
					<attrTasks>5__2 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<attrTasks>5__2 = null;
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
		private struct <PlayEntranceShowAsync>d__88 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public PVPSelectCharacterPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				PVPSelectCharacterPanel pVPSelectCharacterPanel = <>4__this;
				try
				{
					if (num != 0)
					{
						switch (0)
						{
						}
						pVPSelectCharacterPanel._listAnimPlaying = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
						((PVPSelectCharacterPanel)(pVPSelectCharacterPanel)).SetCandidateInteractable((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
						((PVPSelectCharacterPanel)(pVPSelectCharacterPanel)).SetSlotInteractable((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					}
					try
					{
						int num2 = ((num == 0) ? 0 : 3);
						ETTask eTTask = default;
						while (true)
						{
							switch (num2)
							{
							default:
							{
								ETTask[] array = new ETTask[2];
								array[0] = ((PVPSelectCharacterPanel)(pVPSelectCharacterPanel)).PlayCandidateShowAsync();
								array[ExprUtility.Xor((-2097817526), (-2097817525))] = ((PVPSelectCharacterPanel)(pVPSelectCharacterPanel)).PlayTeamSlotShowAsync();
								eTTask = ((ETTask)(ETTaskHelper.WaitAll((array)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 1;
									continue;
								}
								goto IL_017a;
							}
							case 1:
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 0:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_017a;
							case 2:
								{
									((ETTask)(eTTask)).GetResult();
									break;
								}
								IL_017a:
								num2 = 2;
								continue;
							}
							break;
						}
					}
					finally
					{
						int num2 = 3;
						while (true)
						{
							switch (num2)
							{
							case 2:
								((PVPSelectCharacterPanel)(pVPSelectCharacterPanel)).SetCandidateInteractable((((byte)(1))) != 0);
								break;
							default:
								if (num < 0)
								{
									num2 = 0;
									continue;
								}
								break;
							case 1:
								if (!((PVPSelectCharacterPanel)(pVPSelectCharacterPanel)).IsTeamFull())
								{
									num2 = 2;
									continue;
								}
								break;
							case 0:
								pVPSelectCharacterPanel._listAnimPlaying = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
								((PVPSelectCharacterPanel)(pVPSelectCharacterPanel)).SetSlotInteractable((((byte)(1))) != 0);
								if (!((PVPSelectCharacterPanel)(pVPSelectCharacterPanel)).IsConfirmed())
								{
									num2 = 1;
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
		private struct <RefreshAll>d__73 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public PVPSelectCharacterPanel <>4__this;

			public bool playShow;

			private List<ETTask> <attrTasks>5__2;

			private ETTask<YIUIAsyncMatchResult> <slotTask>5__3;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				PVPSelectCharacterPanel pVPSelectCharacterPanel = <>4__this;
				try
				{
					int num2 = num switch
					{
						8 => 20, 
						5 => 35, 
						3 => 14, 
						0 => 12, 
						7 => 37, 
						1 => 0, 
						6 => 4, 
						4 => 52, 
						2 => 21, 
						_ => 23, 
					};
					int num5 = default;
					ETTask eTTask = default;
					ETTask<YIUIAsyncMatchResult> eTTask2 = default;
					PVPCharacterItem pVPCharacterItem = default;
					int num3 = default;
					YIUIAsyncMatchResult yIUIAsyncMatchResult = default;
					int num4 = default;
					PVPCharacterItem pVPCharacterItem2 = default;
					List<PVPIPCharacterData> list = default;
					while (true)
					{
						switch (num2)
						{
						case 17:
							num2 = ((num5 < ((PooledUIElementCollection<PVPCharacterItem>)(pVPSelectCharacterPanel._pvpCharacterItems)).Count) ? 38 : 60);
							break;
						case 56:
							((ETTask)(eTTask)).GetResult();
							goto IL_0566;
						case 59:
							num = (<>1__state = 8);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 21:
							eTTask2 = (ETTask<YIUIAsyncMatchResult>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_04da;
						case 37:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_02ca;
						case 44:
							((PVPSelectCharacterPanel)(pVPSelectCharacterPanel)).SetExpand((PVPSelectCharacterPanelBase.EExpand)(2));
							eTTask = ((ETTask)(((PVPSelectCharacterPanel)(pVPSelectCharacterPanel)).ShowConfirmedTeam())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 54;
								break;
							}
							goto IL_03f2;
						case 53:
							((ETTask)(eTTask)).GetResult();
							eTTask2 = ((ETTask<YIUIAsyncMatchResult>)(((PVPSelectCharacterPanel)(pVPSelectCharacterPanel)).RefreshTeamSlots((((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask<YIUIAsyncMatchResult>)(eTTask2)).IsCompleted)
							{
								num2 = 31;
								break;
							}
							goto IL_058a;
						case 50:
							if (!((PVPSelectCharacterPanel)(pVPSelectCharacterPanel)).IsConfirmed())
							{
								num2 = 27;
								break;
							}
							goto IL_0480;
						case 55:
							((PVPCharacterItem)(pVPCharacterItem)).HoldShowStart();
							goto case 6;
						case 52:
							eTTask2 = (ETTask<YIUIAsyncMatchResult>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_058a;
						case 28:
							((PVPSelectCharacterPanel)(pVPSelectCharacterPanel)).PreloadRoundCandidates();
							<slotTask>5__3 = ((PVPSelectCharacterPanel)(pVPSelectCharacterPanel)).RefreshTeamSlots(((playShow ? ((byte)1) : ((byte)0))) != 0);
							if (<attrTasks>5__2.Count > 0)
							{
								num2 = 25;
								break;
							}
							goto IL_0566;
						case 33:
							num3 = 0;
							goto IL_0964;
						case 34:
							if (((PVPSelectCharacterPanel)(pVPSelectCharacterPanel)).IsTeamFull())
							{
								num2 = 26;
								break;
							}
							goto end_IL_0037;
						case 41:
							((PVPSelectCharacterPanel)(pVPSelectCharacterPanel)).SetExpand((PVPSelectCharacterPanelBase.EExpand)(2));
							goto IL_0480;
						case 6:
							num2 = 61;
							break;
						case 15:
							num3 += 1;
							goto IL_0964;
						case 42:
							if (((PVPSelectCharacterPanel)(pVPSelectCharacterPanel)).IsTeamFull())
							{
								goto IL_0389;
							}
							num2 = 58;
							break;
						case 57:
							eTTask = ((ETTask)(((PVPSelectCharacterPanel)(pVPSelectCharacterPanel)).ShowConfirmedTeam())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 18;
								break;
							}
							goto IL_02fc;
						case 40:
							if (!((PVPSelectCharacterPanel)(pVPSelectCharacterPanel)).IsTeamFull())
							{
								num2 = 45;
								break;
							}
							goto IL_09d5;
						case 11:
							((ETTask<YIUIAsyncMatchResult>)(eTTask2)).GetResult();
							goto end_IL_0037;
						case 1:
							yIUIAsyncMatchResult = ((ETTask<YIUIAsyncMatchResult>)(eTTask2)).GetResult();
							if (!((PVPSelectCharacterPanel)(pVPSelectCharacterPanel)).IsConfirmed())
							{
								num2 = 42;
								break;
							}
							goto IL_0389;
						case 49:
							((ETTask)(eTTask)).GetResult();
							goto end_IL_0037;
						case 30:
							((ETTask)(eTTask)).GetResult();
							goto IL_09d5;
						case 14:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_03f2;
						case 27:
							((PVPSelectCharacterPanel)(pVPSelectCharacterPanel)).SetExpand((PVPSelectCharacterPanelBase.EExpand)(1));
							goto IL_0480;
						case 58:
							if ((yIUIAsyncMatchResult == (YIUIAsyncMatchResult)(0)) & playShow)
							{
								num2 = 51;
								break;
							}
							goto IL_0b9d;
						case 19:
							if (((PVPSelectCharacterPanel)(pVPSelectCharacterPanel)).IsTeamFull())
							{
								goto IL_018b;
							}
							num2 = 16;
							break;
						case 10:
							((ETTask)(eTTask)).GetResult();
							eTTask2 = ((ETTask<YIUIAsyncMatchResult>)(((PVPSelectCharacterPanel)(pVPSelectCharacterPanel)).RefreshTeamSlots((((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask<YIUIAsyncMatchResult>)(eTTask2)).IsCompleted)
							{
								num2 = 7;
								break;
							}
							goto IL_0a72;
						case 4:
							eTTask2 = (ETTask<YIUIAsyncMatchResult>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0a7e;
						case 24:
							pVPSelectCharacterPanel._listShowPlayed = (byte)(1) != 0;
							eTTask = ((ETTask)(((PVPSelectCharacterPanel)(pVPSelectCharacterPanel)).PlayEntranceShowAsync())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 48;
								break;
							}
							goto IL_02ca;
						case 3:
							if (num4 < ((PooledUIElementCollection<PVPCharacterItem>)(pVPSelectCharacterPanel._pvpCharacterItems)).Count)
							{
								num2 = 43;
								break;
							}
							goto IL_0b9d;
						case 43:
						{
							PVPCharacterItem pVPCharacterItem3 = ((PooledUIElementCollection<PVPCharacterItem>)(pVPSelectCharacterPanel._pvpCharacterItems))[(num4)];
							if (pVPCharacterItem3 == null)
							{
								pVPCharacterItem = pVPCharacterItem3;
								num2 = 6;
							}
							else
							{
								pVPCharacterItem = pVPCharacterItem3;
								num2 = 55;
							}
							break;
						}
						case 32:
							((ETTask<YIUIAsyncMatchResult>)(eTTask2)).GetResult();
							((VGameToggleGroup)(((PVPSelectCharacterPanelBase)(pVPSelectCharacterPanel)).u_ComCharacterListVGameToggleGroup)).AllowMutilOn = (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0;
							((VGameToggleGroup)(((PVPSelectCharacterPanelBase)(pVPSelectCharacterPanel)).u_ComCharacterListVGameToggleGroup)).RefreshButtons();
							num5 = 0;
							goto IL_0ad1;
						case 46:
							pVPCharacterItem2 = ((PooledUIElementCollection<PVPCharacterItem>)(pVPSelectCharacterPanel._pvpCharacterItems))[(num3)];
							if (pVPCharacterItem2 != null)
							{
								num2 = 36;
								break;
							}
							goto IL_0153;
						case 36:
							<attrTasks>5__2.Add(((PVPCharacterItem)(pVPCharacterItem2)).RefreshAttributesAsync(((playShow ? ((byte)1) : ((byte)0))) != 0));
							goto IL_0153;
						case 51:
							pVPSelectCharacterPanel._listAnimPlaying = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
							((PVPSelectCharacterPanel)(pVPSelectCharacterPanel)).SetCandidateInteractable((((byte)(0))) != 0);
							num4 = 0;
							goto IL_0b91;
						case 0:
							eTTask2 = (ETTask<YIUIAsyncMatchResult>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0a72;
						case 26:
							((PVPSelectCharacterPanel)(pVPSelectCharacterPanel)).SetExpand((PVPSelectCharacterPanelBase.EExpand)(2));
							eTTask = ((ETTask)(((PVPSelectCharacterPanel)(pVPSelectCharacterPanel)).ShowConfirmedTeam())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 59;
								break;
							}
							goto IL_0b2b;
						case 9:
							eTTask2 = ((ETTask<YIUIAsyncMatchResult>)(YIUIMatchUIElementHelper.MatchAsync((IReadOnlyList<PVPIPCharacterData>)(list), (PooledUIElementCollection<PVPCharacterItem>)(pVPSelectCharacterPanel._pvpCharacterItems), (Action<PVPIPCharacterData, PVPCharacterItem, int>)(new Action<PVPIPCharacterData, PVPCharacterItem, int>(pVPSelectCharacterPanel.SetCharacterData)), (RectTransform)(((PVPSelectCharacterPanelBase)(pVPSelectCharacterPanel)).u_ComCharacterListYIUIMatchUIElementSlot.rectTransform), (default)))).GetAwaiter();
							if (!((ETTask<YIUIAsyncMatchResult>)(eTTask2)).IsCompleted)
							{
								num2 = 5;
								break;
							}
							goto IL_04da;
						case 29:
							num = (<>1__state = 5);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 39:
							eTTask2 = ((ETTask<YIUIAsyncMatchResult>)(<slotTask>5__3)).GetAwaiter();
							if (!((ETTask<YIUIAsyncMatchResult>)(eTTask2)).IsCompleted)
							{
								num2 = 8;
								break;
							}
							goto IL_0a7e;
						case 25:
							eTTask = ((ETTask)(ETTaskHelper.WaitAll((List<ETTask>)(<attrTasks>5__2)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 29;
								break;
							}
							goto IL_0742;
						case 38:
							((PVPCharacterItem)(((PooledUIElementCollection<PVPCharacterItem>)(pVPSelectCharacterPanel._pvpCharacterItems))[(num5)])).SetSelect((((byte)(0))) != 0, (((byte)(0))) != 0);
							num5 = ExprUtility.Add((num5), (1));
							goto IL_0ad1;
						case 22:
							if (!((PVPSelectCharacterPanel)(pVPSelectCharacterPanel)).IsConfirmed())
							{
								num2 = 19;
								break;
							}
							goto IL_018b;
						case 31:
							num = (<>1__state = 4);
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
							return;
						case 48:
							num = (<>1__state = 7);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 13:
							((ETTask<YIUIAsyncMatchResult>)(eTTask2)).GetResult();
							goto end_IL_0037;
						case 5:
							num = (<>1__state = 2);
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
							return;
						default:
							num2 = ((!((PVPSelectCharacterPanel)(pVPSelectCharacterPanel)).IsTeamFull()) ? 50 : 41);
							break;
						case 61:
							num4 += 1;
							goto IL_0b91;
						case 8:
							num = (<>1__state = 6);
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
							return;
						case 45:
							((PVPSelectCharacterPanel)(pVPSelectCharacterPanel)).SetCandidateInteractable((((byte)(1))) != 0);
							goto IL_09d5;
						case 12:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_02fc;
						case 35:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0742;
						case 18:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							if (num3 < ((PooledUIElementCollection<PVPCharacterItem>)(pVPSelectCharacterPanel._pvpCharacterItems)).Count)
							{
								num2 = 46;
								break;
							}
							goto IL_0314;
						case 7:
							num = (<>1__state = 1);
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
							return;
						case 60:
							num2 = ((!playShow) ? 47 : 24);
							break;
						case 47:
							if (!((PVPSelectCharacterPanel)(pVPSelectCharacterPanel)).IsConfirmed())
							{
								num2 = 40;
								break;
							}
							goto IL_09d5;
						case 20:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0b2b;
						case 54:
							num = (<>1__state = 3);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 16:
							{
								<attrTasks>5__2 = new List<ETTask>();
								list = ((YIUI_PVPSelectCharacterComponent)(pVPSelectCharacterPanel._comp)).GetRandomCharacters();
								if (list != null)
								{
									num2 = 9;
									break;
								}
								goto IL_0314;
							}
							IL_0389:
							num2 = 44;
							break;
							IL_04da:
							num2 = 1;
							break;
							IL_0964:
							num2 = 2;
							break;
							IL_0742:
							num2 = 56;
							break;
							IL_0b2b:
							num2 = 49;
							break;
							IL_0b91:
							num2 = 3;
							break;
							IL_0153:
							num2 = 15;
							break;
							IL_0ad1:
							num2 = 17;
							break;
							IL_0480:
							num2 = 22;
							break;
							IL_0a7e:
							num2 = 32;
							break;
							IL_0566:
							num2 = 39;
							break;
							IL_0a72:
							num2 = 13;
							break;
							IL_018b:
							num2 = 57;
							break;
							IL_058a:
							num2 = 11;
							break;
							IL_0b9d:
							if (yIUIAsyncMatchResult == YIUIAsyncMatchResult.Committed)
							{
								num2 = 33;
								break;
							}
							goto IL_0314;
							IL_0314:
							num2 = 28;
							break;
							IL_03f2:
							num2 = 53;
							break;
							IL_09d5:
							num2 = 34;
							break;
							IL_02ca:
							num2 = 30;
							break;
							IL_02fc:
							num2 = 10;
							break;
						}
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
					<attrTasks>5__2 = null;
					<slotTask>5__3 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<attrTasks>5__2 = null;
				<slotTask>5__3 = null;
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
		private struct <RefreshResistanceStats>d__104 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public PVPSelectCharacterPanel <>4__this;

			public Dictionary<cfg.numeric.ENumericId, FP> ret;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				PVPSelectCharacterPanel pVPSelectCharacterPanel = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 2 : 7);
					CCharacterAttrShowConf cCharacterAttrShowConf = default;
					FP value = default;
					int num4 = default;
					int num3 = default;
					List<CCharacterAttrShowConf> list = default;
					ETTask<YIUIAsyncMatchResult> eTTask = default;
					FP fP = default;
					while (true)
					{
						switch (num2)
						{
						case 11:
							pVPSelectCharacterPanel._resistanceDatas.Add(new Item_Battle_ResistData
							{
								Conf = cCharacterAttrShowConf,
								Value = value,
								IsMax = ((byte)(0) != 0)
							});
							if (num4 >= 0)
							{
								num2 = 3;
								continue;
							}
							goto IL_0196;
						case 14:
							num2 = ((num3 >= list.Count) ? 10 : 8);
							continue;
						case 15:
							num3 += ExprUtility.Xor((-2097817526), (-2097817525));
							goto IL_0083;
						case 8:
							cCharacterAttrShowConf = list[num3];
							if (((CCharacterAttrShowConf)(cCharacterAttrShowConf)).ShowType == (cfg.Board.EAttrShowType)2)
							{
								num2 = 12;
								continue;
							}
							goto IL_0095;
						case 5:
						{
							Item_Battle_ResistData value2 = pVPSelectCharacterPanel._resistanceDatas[num4];
							value2.IsMax = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
							pVPSelectCharacterPanel._resistanceDatas[num4] = value2;
							goto IL_0382;
						}
						case 10:
							if (num4 >= ExprUtility.Multiply((-1691519837), (0)))
							{
								num2 = 5;
								continue;
							}
							goto IL_0382;
						case 6:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 7:
							eTTask = (ETTask<YIUIAsyncMatchResult>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00ee;
						case 4:
							fP = value;
							num4 = pVPSelectCharacterPanel._resistanceDatas.Count - ExprUtility.Xor((-2097817526), (-2097817525));
							goto IL_0095;
						case 12:
							if (((CCharacterAttrShowConf)(cCharacterAttrShowConf)).Numeric != cfg.numeric.ENumericId.None)
							{
								num2 = 13;
								continue;
							}
							goto IL_0095;
						default:
							pVPSelectCharacterPanel._resistanceDatas.Clear();
							list = ((TbCharacterAttrShowConf)(((Tables)(CfgManager.tables)).TbCharacterAttrShowConf)).DataList;
							fP = FP.MinValue;
							num4 = -1;
							num3 = ExprUtility.Multiply((-1691519837), (0));
							goto IL_0083;
						case 1:
							eTTask = ((ETTask<YIUIAsyncMatchResult>)(YIUIMatchUIElementHelper.MatchAsync((IReadOnlyList<Item_Battle_ResistData>)(pVPSelectCharacterPanel._resistanceDatas), (PooledUIElementCollection<Item_Battle_Resist>)(pVPSelectCharacterPanel._resistanceItems), (Action<Item_Battle_ResistData, Item_Battle_Resist, int>)(new Action<Item_Battle_ResistData, Item_Battle_Resist, int>(pVPSelectCharacterPanel.SetResistanceItem)), (RectTransform)(((PVPSelectCharacterPanelBase)(pVPSelectCharacterPanel)).u_ComList_ResistanceStatsYIUIMatchUIElementSlot.rectTransform), (default)))).GetAwaiter();
							if (!((ETTask<YIUIAsyncMatchResult>)(eTTask)).IsCompleted)
							{
								num2 = 6;
								continue;
							}
							goto IL_00ee;
						case 3:
							if (!(fP) < (value))
							{
								goto IL_0095;
							}
							goto IL_0196;
						case 9:
							value = (FP)(0);
							goto IL_01eb;
						case 13:
							if (!ret.TryGetValue(((CCharacterAttrShowConf)(cCharacterAttrShowConf)).Numeric, out value))
							{
								num2 = 9;
								continue;
							}
							goto IL_01eb;
						case 0:
							{
								((ETTask<YIUIAsyncMatchResult>)(eTTask)).GetResult();
								break;
							}
							IL_01eb:
							num2 = 11;
							continue;
							IL_0083:
							num2 = 14;
							continue;
							IL_00ee:
							num2 = 0;
							continue;
							IL_0382:
							num2 = 1;
							continue;
							IL_0196:
							num2 = 4;
							continue;
							IL_0095:
							num2 = 15;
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
		private struct <RefreshTeamSlots>d__75 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<YIUIAsyncMatchResult> <>t__builder;

			public PVPSelectCharacterPanel <>4__this;

			public bool holdShow;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				PVPSelectCharacterPanel pVPSelectCharacterPanel = <>4__this;
				YIUIAsyncMatchResult yIUIAsyncMatchResult;
				try
				{
					int num2 = ((num != 0) ? 7 : 6);
					YIUIAsyncMatchResult yIUIAsyncMatchResult2 = default;
					ETTask<YIUIAsyncMatchResult> eTTask = default;
					int num4 = default;
					Item_Character item_Character = default;
					int num3 = default;
					while (true)
					{
						switch (num2)
						{
						case 15:
							yIUIAsyncMatchResult2 = ((ETTask<YIUIAsyncMatchResult>)(eTTask)).GetResult();
							num2 = ((yIUIAsyncMatchResult2 != YIUIAsyncMatchResult.Committed) ? 16 : 8);
							continue;
						case 11:
							eTTask = ((ETTask<YIUIAsyncMatchResult>)(YIUIMatchUIElementHelper.MatchAsync((IReadOnlyList<Item_CharacterData>)(pVPSelectCharacterPanel._teamSlotDatas), (PooledUIElementCollection<Item_Character>)(pVPSelectCharacterPanel._teamSlots), (Action<Item_CharacterData, Item_Character, int>)(new Action<Item_CharacterData, Item_Character, int>(pVPSelectCharacterPanel.SetTeamSlotData)), (RectTransform)(((PVPSelectCharacterPanelBase)(pVPSelectCharacterPanel)).u_ComItems_1YIUIMatchUIElementSlot.rectTransform), (default)))).GetAwaiter();
							if (!((ETTask<YIUIAsyncMatchResult>)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_0389;
						case 8:
							if (holdShow)
							{
								num2 = 1;
								continue;
							}
							goto IL_0358;
						case 17:
							((PVPSelectCharacterPanel)(pVPSelectCharacterPanel)).SetSlotInteractable((((byte)(0))) != 0);
							goto IL_008b;
						case 12:
						{
							Item_Character item_Character2 = ((PooledUIElementCollection<Item_Character>)(pVPSelectCharacterPanel._teamSlots))[(num4)];
							if (item_Character2 == null)
							{
								item_Character = item_Character2;
								num2 = 5;
							}
							else
							{
								item_Character = item_Character2;
								num2 = 9;
							}
							continue;
						}
						case 6:
							eTTask = (ETTask<YIUIAsyncMatchResult>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0389;
						case 2:
							pVPSelectCharacterPanel._teamSlotDatas.Add(new Item_CharacterData
							{
								Index = num3 + (1),
								VtypeId = ((PVPSelectCharacterPanel)(pVPSelectCharacterPanel)).GetTeamSlotDisplayVtypeId((num3))
							});
							num3 = ExprUtility.Add((num3), (1));
							goto IL_02a8;
						case 0:
							((VGameToggleGroup)(((PVPSelectCharacterPanelBase)(pVPSelectCharacterPanel)).u_ComItems_ListVGameToggleGroup)).AllowMutilOn = (((byte)(0))) != 0;
							((VGameToggleGroup)(((PVPSelectCharacterPanelBase)(pVPSelectCharacterPanel)).u_ComItems_ListVGameToggleGroup)).RefreshButtons();
							if (holdShow)
							{
								num2 = 17;
								continue;
							}
							goto IL_008b;
						case 5:
							num2 = 4;
							continue;
						case 4:
							num4 += 1;
							goto IL_0165;
						default:
							pVPSelectCharacterPanel._teamSlotDatas.Clear();
							num3 = 0;
							goto IL_02a8;
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<YIUIAsyncMatchResult>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							pVPSelectCharacterPanel._listAnimPlaying = (byte)(1) != 0;
							num4 = ExprUtility.Multiply((-1691519837), (0));
							goto IL_0165;
						case 10:
							if (num4 < ((PooledUIElementCollection<Item_Character>)(pVPSelectCharacterPanel._teamSlots)).Count)
							{
								num2 = 12;
								continue;
							}
							goto IL_0358;
						case 9:
							((Item_Character)(item_Character)).HoldShowStart();
							goto case 5;
						case 16:
							yIUIAsyncMatchResult = yIUIAsyncMatchResult2;
							break;
						case 14:
							num2 = ((num3 < 3) ? 2 : 11);
							continue;
						case 13:
							{
								yIUIAsyncMatchResult = yIUIAsyncMatchResult2;
								break;
							}
							IL_008b:
							num2 = 13;
							continue;
							IL_0389:
							num2 = 15;
							continue;
							IL_0165:
							num2 = 10;
							continue;
							IL_0358:
							num2 = 0;
							continue;
							IL_02a8:
							num2 = 14;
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
					((ETAsyncTaskMethodBuilder<YIUIAsyncMatchResult>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				((ETAsyncTaskMethodBuilder<YIUIAsyncMatchResult>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult((YIUIAsyncMatchResult)((int)yIUIAsyncMatchResult));
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<YIUIAsyncMatchResult>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <SelectVType>d__84 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public PVPSelectCharacterPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				PVPSelectCharacterPanel pVPSelectCharacterPanel = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 5 : 1);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							((YIUI_PVPSelectCharacterComponent)(pVPSelectCharacterPanel._comp)).RefreshPreviewBattleCharacter();
							if (pVPSelectCharacterPanel._comp.PreviewBattleCharacter != null)
							{
								num2 = 6;
								continue;
							}
							break;
						case 2:
							pVPSelectCharacterPanel._statViewHideVersion += 1;
							((GameObject)(((UnityEngine.Component)(((PVPSelectCharacterPanelBase)(pVPSelectCharacterPanel)).u_ComStatViewRectTransform)).gameObject)).SetActive((((byte)(1))) != 0);
							((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((ExprUtility.Xor((-1771893735), (-1771865729))), (HashSet<ulong>)(null), ((ulong)ExprUtility.Multiply((-1691519837), (0))), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (GameObject)(null), (-1));
							((ETTask)(((UIBase)(pVPSelectCharacterPanel)).PlayByCustomAnimEvent((string)("UI_PVPSelectCharacterPanel_StatView_Show")))).Coroutine();
							goto IL_008d;
						case 6:
						{
							bool flag = ((UIStateBinder)(((PVPSelectCharacterPanelBase)(pVPSelectCharacterPanel)).u_ComExpand)).CurrentState == (1);
							((PVPSelectCharacterPanel)(pVPSelectCharacterPanel)).SetExpand((PVPSelectCharacterPanelBase.EExpand)(0));
							if (pVPSelectCharacterPanel._viewTab == 0)
							{
								num2 = (flag ? 2 : 4);
								continue;
							}
							goto IL_008d;
						}
						case 5:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0060;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 7:
							((PVPSelectCharacterPanel)(pVPSelectCharacterPanel)).SetViewTab((pVPSelectCharacterPanel._viewTab), (((byte)(0))) != 0);
							eTTask = ((ETTask)(((PVPSelectCharacterPanel)(pVPSelectCharacterPanel)).UpdateView())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_0060;
						case 4:
							((ETTask)(((UIBase)(pVPSelectCharacterPanel)).PlayAnimation((string)("UI_PVPSelectCharacterPanel_StatView_Switch"), (((byte)(0))) != 0, (0), (((byte)(0))) != 0, (0), (1913848805)))).Coroutine();
							goto IL_008d;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								((PVPSelectCharacterPanel)(pVPSelectCharacterPanel)).PlayResistanceShow();
								((PVPSelectCharacterPanel)(pVPSelectCharacterPanel)).RefreshStyleView();
								break;
							}
							IL_0060:
							num2 = 3;
							continue;
							IL_008d:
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
		private struct <ShowConfirmedTeam>d__55 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public PVPSelectCharacterPanel <>4__this;

			private object <>u__1;

			private int <i>5__2;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				PVPSelectCharacterPanel pVPSelectCharacterPanel = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 19 : 7);
					PVPIPCharacterData pVPIPCharacterData = default;
					int num3 = default;
					ETTask<YIUIAsyncMatchResult> eTTask2 = default;
					List<PVPIPCharacterData> list = default;
					PVPCharacterItem pVPCharacterItem = default;
					ETTask eTTask = default;
					int num4 = default;
					while (true)
					{
						switch (num2)
						{
						case 16:
							pVPIPCharacterData = ((YIUI_PVPSelectCharacterComponent)(pVPSelectCharacterPanel._comp)).FindIPCharacterByVtypeId((num3));
							if (pVPIPCharacterData != null)
							{
								num2 = 13;
								continue;
							}
							goto IL_01cf;
						case 7:
							eTTask2 = (ETTask<YIUIAsyncMatchResult>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0374;
						case 9:
							num2 = ((<i>5__2 >= ((PooledUIElementCollection<PVPCharacterItem>)(pVPSelectCharacterPanel._pvpCharacterItems)).Count) ? 5 : 3);
							continue;
						case 13:
							list.Add(pVPIPCharacterData);
							goto IL_01cf;
						default:
							num2 = ((num == (1)) ? 6 : 11);
							continue;
						case 18:
							((PVPCharacterItem)(pVPCharacterItem)).SetSelect((((byte)(0))) != 0, (((byte)(0))) != 0);
							eTTask = ((ETTask)(((PVPCharacterItem)(pVPCharacterItem)).RefreshAttributesAsync((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_0206;
						case 4:
							if (((ETTask<YIUIAsyncMatchResult>)(eTTask2)).GetResult() != YIUIAsyncMatchResult.Committed)
							{
								break;
							}
							num2 = 1;
							continue;
						case 12:
							num4 += 1;
							goto IL_00d6;
						case 8:
							num = (<>1__state = 0);
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
							return;
						case 10:
						{
							int num5 = <i>5__2;
							<i>5__2 = ExprUtility.Add((num5), (ExprUtility.Xor((-2097817526), (-2097817525))));
							goto IL_01fa;
						}
						case 15:
							eTTask2 = ((ETTask<YIUIAsyncMatchResult>)(YIUIMatchUIElementHelper.MatchAsync((IReadOnlyList<PVPIPCharacterData>)(list), (PooledUIElementCollection<PVPCharacterItem>)(pVPSelectCharacterPanel._pvpCharacterItems), (Action<PVPIPCharacterData, PVPCharacterItem, int>)(new Action<PVPIPCharacterData, PVPCharacterItem, int>(pVPSelectCharacterPanel.SetCharacterData)), (RectTransform)(((PVPSelectCharacterPanelBase)(pVPSelectCharacterPanel)).u_ComCharacterListYIUIMatchUIElementSlot.rectTransform), (default)))).GetAwaiter();
							if (!((ETTask<YIUIAsyncMatchResult>)(eTTask2)).IsCompleted)
							{
								num2 = 8;
								continue;
							}
							goto IL_0374;
						case 0:
							num2 = ((num4 < 3) ? 17 : 15);
							continue;
						case 2:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 11:
							((PVPSelectCharacterPanel)(pVPSelectCharacterPanel)).SetCandidateInteractable((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
							list = new List<PVPIPCharacterData>(3);
							num4 = ExprUtility.Multiply((-1691519837), (0));
							goto IL_00d6;
						case 3:
							pVPCharacterItem = ((PooledUIElementCollection<PVPCharacterItem>)(pVPSelectCharacterPanel._pvpCharacterItems))[(<i>5__2)];
							if (pVPCharacterItem != null)
							{
								num2 = 18;
								continue;
							}
							goto IL_00ee;
						case 6:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0206;
						case 1:
							<i>5__2 = 0;
							goto IL_01fa;
						case 17:
							num3 = ((YIUI_PVPSelectCharacterComponent)(pVPSelectCharacterPanel._comp)).GetTeamSlotVtypeId((num4));
							if (num3 > ExprUtility.Multiply((-1691519837), (0)))
							{
								num2 = 16;
								continue;
							}
							goto IL_01cf;
						case 14:
							((ETTask)(eTTask)).GetResult();
							goto IL_00ee;
						case 5:
							{
								((VGameToggleGroup)(((PVPSelectCharacterPanelBase)(pVPSelectCharacterPanel)).u_ComCharacterListVGameToggleGroup)).RefreshButtons();
								((PVPSelectCharacterPanel)(pVPSelectCharacterPanel)).SetCandidateInteractable((((byte)(0))) != 0);
								break;
							}
							IL_00ee:
							num2 = 10;
							continue;
							IL_0374:
							num2 = 4;
							continue;
							IL_01fa:
							num2 = 9;
							continue;
							IL_00d6:
							num2 = 0;
							continue;
							IL_01cf:
							num2 = 12;
							continue;
							IL_0206:
							num2 = 14;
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
		private struct <UnloadCharacter>d__69 : IAsyncStateMachine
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
					int num2 = ((num == 0) ? 2 : 3);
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
						{
							ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
							Scene clientScene = YIUIComponent.ClientScene;
							TraceRt.ViewEnter((515606563));
							ETTask eTTask2 = ((ET.EventSystem)(eventSystem)).PublishAsync((Scene)(clientScene), (default));
							TraceRt.ViewExit();
							eTTask = ((ETTask)(eTTask2)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_010c;
						}
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_010c;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_010c:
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
		private struct <UpdateView>d__99 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public PVPSelectCharacterPanel <>4__this;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				PVPSelectCharacterPanel pVPSelectCharacterPanel = <>4__this;
				try
				{
					int num = 12;
					CCharacter cCharacter = default;
					VGame.Battle.Model.TeamExtraBuildData teamExtraBuildData2 = default;
					int num2 = default;
					FP value2 = default;
					int num3 = default;
					BattleWorldSnapshot battleWorldSnapshot = default;
					BattleTeamBuild battleTeamBuild = default;
					TeamPresetComponent teamPresetComponent2 = default;
					TeamAttrBuildReult teamAttrBuildReult2 = default;
					int num4 = default;
					Dictionary<cfg.numeric.ENumericId, FP> value = default;
					FP value3 = default;
					Dictionary<int, Dictionary<cfg.numeric.ENumericId, FP>> dictionary = default;
					BattleBuildConf battleBuildConf = default;
					TeamSaveData teamSaveData2 = default;
					TeamAttrBuildReult teamAttrBuildReult = default;
					object obj2 = default;
					while (true)
					{
						object obj;
						switch (num)
						{
						case 14:
						{
							int key = (int)((CCharacter)(cCharacter)).IpId;
							teamExtraBuildData2.data[key] = new VGame.Battle.Model.CharacterExtraBuildData
							{
								OnStageState = (VGame.Battle.Model.EOnStageState)ExprUtility.Multiply((-1691519837), (0))
							};
							teamExtraBuildData2.data[key].Attributes[1] = ((PVPBattleCharacterData)(pVPSelectCharacterPanel._comp.PreviewBattleCharacter)).Logic;
							goto IL_04e6;
						}
						case 17:
							num2 = ((FP*)((nint)(&value2)))->AsInt();
							goto IL_01f9;
						case 13:
							num3 = ((BattleWorldSnapshot)(battleWorldSnapshot)).TeamIndexOf((((BattleWorldSnapshot)(battleWorldSnapshot)).MyTeamId));
							if (num3 >= 0)
							{
								num = 8;
								continue;
							}
							goto IL_043a;
						case 16:
						{
							Scene scene = ((Scene)(YIUIComponent.ClientScene)).CurrentScene();
							TraceRt.ViewEnter((120017947));
							BattleWorldSnapshot battleWorldSnapshot2 = BattleWorldView.Read((Scene)(scene));
							TraceRt.ViewExit();
							battleWorldSnapshot = battleWorldSnapshot2;
							battleTeamBuild = null;
							if (battleWorldSnapshot != null)
							{
								num = 21;
								continue;
							}
							goto IL_043a;
						}
						case 24:
						{
							BattleTeamBuild battleTeamBuild2 = battleTeamBuild;
							TeamPresetComponent teamPresetComponent3 = teamPresetComponent2;
							TraceRt.ViewEnter((117513601));
							TeamAttrBuildReult teamAttrBuildReult4 = ((BattleTeamBuild)(battleTeamBuild2)).GetAttr((TeamPresetComponent)(teamPresetComponent3));
							TraceRt.ViewExit();
							teamAttrBuildReult2 = teamAttrBuildReult4;
							if (teamAttrBuildReult2.result != null)
							{
								num = 3;
								continue;
							}
							goto IL_014d;
						}
						case 3:
							if (teamAttrBuildReult2.result.TryGetValue(num4, out value))
							{
								num = 2;
								continue;
							}
							goto IL_014d;
						case 10:
							num2 = ((FP*)((nint)(&value3)))->AsInt();
							goto IL_014d;
						default:
							if (pVPSelectCharacterPanel._comp.PreviewBattleCharacter != null)
							{
								num = 5;
								continue;
							}
							break;
						case 6:
							dictionary.TryGetValue(num4, out value);
							goto case 0;
						case 23:
							obj = null;
							goto IL_0545;
						case 18:
						{
							BattleBuildConf battleBuildConf2 = ((BattleTeamBuild)(battleTeamBuild)).Conf;
							if (battleBuildConf2 == null)
							{
								battleBuildConf = battleBuildConf2;
								num = 23;
							}
							else
							{
								battleBuildConf = battleBuildConf2;
								num = 11;
							}
							continue;
						}
						case 1:
							if (teamAttrBuildReult2.AttrTotalScore.TryGetValue(num4, out value3))
							{
								num = 10;
								continue;
							}
							goto IL_014d;
						case 5:
							num4 = ((PVPBattleCharacterData)(pVPSelectCharacterPanel._comp.PreviewBattleCharacter)).CharacterID;
							teamPresetComponent2 = ((Entity)(YIUIComponent.ClientScene)).GetComponent<TeamPresetComponent>();
							value = null;
							num2 = 0;
							if (!PVPSelectCharacterPanel.TryFillServerAttr((TeamPresetComponent)(teamPresetComponent2), (PVPBattleCharacterData)(pVPSelectCharacterPanel._comp.PreviewBattleCharacter), out value, out num2))
							{
								num = 16;
								continue;
							}
							goto IL_01f9;
						case 11:
							obj = battleBuildConf.CharacterConfs;
							goto IL_0545;
						case 2:
							if (teamAttrBuildReult2.AttrTotalScore != null)
							{
								num = 1;
								continue;
							}
							goto IL_014d;
						case 22:
							teamSaveData2 = ((PVPBattleCharacterData)(pVPSelectCharacterPanel._comp.PreviewBattleCharacter)).GetOnlyCharacterTeamSaveData((TeamPresetComponent.OnlyCharacterBoardID));
							teamExtraBuildData2 = new VGame.Battle.Model.TeamExtraBuildData();
							cCharacter = ((TbCharacter)(((Tables)(CfgManager.tables)).TbCharacter)).GetCharacterById((num4));
							if (cCharacter != null)
							{
								num = 14;
								continue;
							}
							goto IL_04e6;
						case 4:
						{
							TeamPresetComponent teamPresetComponent = teamPresetComponent2;
							TeamSaveData teamSaveData = teamSaveData2;
							VGame.Battle.Model.TeamExtraBuildData teamExtraBuildData = teamExtraBuildData2;
							TraceRt.ViewEnter((ExprUtility.Multiply((-842511727), (1106715591))));
							TeamAttrBuildReult teamAttrBuildReult3 = BattleAPI.GetAttrData((TeamPresetComponent)(teamPresetComponent), (TeamSaveData)(teamSaveData), (VGame.Battle.Model.TeamExtraBuildData)(teamExtraBuildData));
							TraceRt.ViewExit();
							teamAttrBuildReult = teamAttrBuildReult3;
							Dictionary<int, Dictionary<cfg.numeric.ENumericId, FP>> result = teamAttrBuildReult.result;
							if (result == null)
							{
								dictionary = result;
								num = 0;
							}
							else
							{
								dictionary = result;
								num = 6;
							}
							continue;
						}
						case 20:
							if (teamAttrBuildReult.AttrTotalScore != null)
							{
								num = 9;
								continue;
							}
							goto IL_01f9;
						case 19:
							if (obj2 != null)
							{
								num = 15;
								continue;
							}
							goto IL_014d;
						case 9:
							if (teamAttrBuildReult.AttrTotalScore.TryGetValue(num4, out value2))
							{
								num = 17;
								continue;
							}
							goto IL_01f9;
						case 21:
							if (((BattleWorldSnapshot)(battleWorldSnapshot)).MyTeamId != 0)
							{
								num = 13;
								continue;
							}
							goto IL_043a;
						case 15:
							if (((BattleTeamBuild)(battleTeamBuild)).Conf.CharacterConfs.Count > ExprUtility.Multiply((-1691519837), (0)))
							{
								num = 24;
								continue;
							}
							goto IL_014d;
						case 8:
							battleTeamBuild = ((BattleWorldSnapshot)(battleWorldSnapshot)).TeamAt((num3)).Build;
							goto IL_043a;
						case 0:
							num = 20;
							continue;
						case 7:
							{
								((ETTask)(((PVPSelectCharacterPanel)(pVPSelectCharacterPanel)).FillAttrStats((List<CCharacterAttrShowConf>)(pVPSelectCharacterPanel._basicAttrConfs), (PooledUIElementCollection<Item_State>)(pVPSelectCharacterPanel._basicStatItems), (RectTransform)(pVPSelectCharacterPanel._basicStatRoot), (Dictionary<cfg.numeric.ENumericId, FP>)(value)))).Coroutine();
								((ETTask)(((PVPSelectCharacterPanel)(pVPSelectCharacterPanel)).FillAttrStats((List<CCharacterAttrShowConf>)(pVPSelectCharacterPanel._bonusAttrConfs), (PooledUIElementCollection<Item_State>)(pVPSelectCharacterPanel._bonusStatItems), (RectTransform)(pVPSelectCharacterPanel._bonusStatRoot), (Dictionary<cfg.numeric.ENumericId, FP>)(value)))).Coroutine();
								((ETTask)(((PVPSelectCharacterPanel)(pVPSelectCharacterPanel)).RefreshResistanceStats((Dictionary<cfg.numeric.ENumericId, FP>)(value)))).Coroutine();
								((TMP_Text)(((PVPSelectCharacterPanelBase)(pVPSelectCharacterPanel)).u_ComTxt_NumTextMeshProUGUI)).SetText((num2));
								break;
							}
							IL_043a:
							if (battleTeamBuild == null)
							{
								obj = null;
								goto IL_0545;
							}
							num = 18;
							continue;
							IL_04e6:
							num = 4;
							continue;
							IL_0545:
							obj2 = obj;
							num = 19;
							continue;
							IL_014d:
							if (value == null)
							{
								num = 22;
								continue;
							}
							goto IL_01f9;
							IL_01f9:
							if (value == null)
							{
								value = new Dictionary<cfg.numeric.ENumericId, FP>();
							}
							num = 7;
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

		private const int SoundTabSwitch = 30054;

		private const int SoundToggleDetail = 30052;

		private const int SoundSelectCharacter = 30060;

		private const int SoundJoinTeam = 30063;

		private const int SoundListExpand = 30220;

		private const int TextIdSelectJoin = 302082;

		private const int TextIdGoCoreBox = 302079;

		private const string GuideKeySelectVType = "PVPSelectCharacter_vtype_click";

		private const string GuideKeyTeamConfirmed = "PVPSelectCharacter_team_confirmed";

		private const string GuideKeyGoCoreBox = "PVPSelectCharacter_go_corebox";

		private const int GuideIdSelectFace = 5000403;

		private YIUI_PVPSelectCharacterComponent _comp;

		private PooledUIElementCollection<PVPCharacterItem> _pvpCharacterItems;

		private PooledUIElementCollection<Item_Character> _teamSlots;

		private readonly List<Item_CharacterData> _teamSlotDatas = new List<Item_CharacterData>(3);

		private readonly List<CCharacterAttrShowConf> _basicAttrConfs = new List<CCharacterAttrShowConf>(ExprUtility.Add((2018297415), (-2018297411)));

		private readonly List<CCharacterAttrShowConf> _bonusAttrConfs = new List<CCharacterAttrShowConf>(5);

		private PooledUIElementCollection<Item_State> _basicStatItems;

		private PooledUIElementCollection<Item_State> _bonusStatItems;

		private RectTransform _basicStatRoot;

		private RectTransform _bonusStatRoot;

		private readonly List<Item_Battle_ResistData> _resistanceDatas = new List<Item_Battle_ResistData>(4);

		private PooledUIElementCollection<Item_Battle_Resist> _resistanceItems;

		private const int ViewTabStat = 0;

		private const int ViewTabStyle = 1;

		private const string AnimStatViewShow = "UI_PVPSelectCharacterPanel_StatView_Show";

		private const string AnimStatViewHide = "UI_PVPSelectCharacterPanel_StatView_Hide";

		private const string AnimStatViewSwitch = "UI_PVPSelectCharacterPanel_StatView_Switch";

		private const string AnimConfirmTeam = "UI_PVPSelectCharacterPanel_Confirm_Team";

		private const int SoundConfirmTeam = 30211;

		private int _viewTab;

		private int _statViewHideVersion;

		private bool _listShowPlayed;

		private bool _listAnimPlaying;

		private int _previewGeneration;

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
			((PVPSelectCharacterPanelBase)(this)).GetDependentRes((List<string>)(lstRes), (ParamVo)(paramVo));
			lstRes.Add("VGameUI/Common/Prefabs/Battle/Item_Battle_Resist.prefab");
		}

		protected override void Initialize()
		{
						goto __obf_state_323_default;
			__obf_state_323_2:
				((StyleViewComponent)(((PVPSelectCharacterPanelBase)(this)).u_UIStyleViewComponent)).InitSetting((((byte)(0))) != 0, (StyleViewType)(3), (Button)(((PVPSelectCharacterPanelBase)(this)).u_ComClose_StyleViewButton), (Action<int, int>)(new Action<int, int>(OnStyleViewStyleChanged)));
				goto IL_001a;
			__obf_state_323_default:
				{
					_pvpCharacterItems = ((YIUIAsyncObjectPoolManager)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).AsyncPoolMgr)).CreateCollection<PVPCharacterItem>((UIBase)(this));
					_teamSlots = ((YIUIAsyncObjectPoolManager)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).AsyncPoolMgr)).CreateCollection<Item_Character>((UIBase)(this));
					_resistanceItems = ((YIUIAsyncObjectPoolManager)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).AsyncPoolMgr)).CreateCollection<Item_Battle_Resist>((UIBase)(this));
					_basicStatItems = ((YIUIAsyncObjectPoolManager)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).AsyncPoolMgr)).CreateCollection<Item_State>((UIBase)(this));
					_bonusStatItems = ((YIUIAsyncObjectPoolManager)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).AsyncPoolMgr)).CreateCollection<Item_State>((UIBase)(this));
					YIUIComponent instance = YIUIComponent.Instance;
					TraceRt.ViewEnter((ExprUtility.Multiply((-777701447), (1865952310))));
					YIUI_PVPSelectCharacterComponent comp = ((Entity)(instance)).GetOrAddComponent<YIUI_PVPSelectCharacterComponent>();
					TraceRt.ViewExit();
					_comp = comp;
					((PVPSelectCharacterPanel)(this)).CollectAttrShowConfs();
					_basicStatRoot = ((PVPSelectCharacterPanel)(this)).FindStatDataList((string)("CharacterStats"));
					_bonusStatRoot = ((PVPSelectCharacterPanel)(this)).FindStatDataList((string)("BonusStats"));
					((VGameToggleGroup)(((PVPSelectCharacterPanelBase)(this)).u_ComCharacterListVGameToggleGroup)).AllowMutilOn = (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0;
					((VGameToggleGroup)(((PVPSelectCharacterPanelBase)(this)).u_ComCharacterListVGameToggleGroup)).OnSelectionChanged((Action<int>)(new Action<int>(OnCharacterListSelected)));
					((VGameToggleGroup)(((PVPSelectCharacterPanelBase)(this)).u_ComCharacterListVGameToggleGroup)).SetBeforeSelectChanged((Func<int, bool>)(new Func<int, bool>(AllowSelectWhileIdle)));
					((VGameToggleGroup)(((PVPSelectCharacterPanelBase)(this)).u_ComItems_ListVGameToggleGroup)).AllowMutilOn = (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0;
					((VGameToggleGroup)(((PVPSelectCharacterPanelBase)(this)).u_ComItems_ListVGameToggleGroup)).OnSelectionChanged((Action<int>)(new Action<int>(OnTeamListSelected)));
					((VGameToggleGroup)(((PVPSelectCharacterPanelBase)(this)).u_ComItems_ListVGameToggleGroup)).SetBeforeSelectChanged((Func<int, bool>)(new Func<int, bool>(AllowSelectWhileIdle)));
					((Item_Inbattle_SideTab)(((PVPSelectCharacterPanelBase)(this)).u_UITab_stat)).SetData((string)("属性"), (string)(null), (((byte)(1))) != 0, (((byte)(1))) != 0);
					((Item_Inbattle_SideTab)(((PVPSelectCharacterPanelBase)(this)).u_UITab_type)).SetData((string)(Lang.GetText((302103), (((byte)(0))) != 0)), (string)(null), (((byte)(0))) != 0, (((byte)(1))) != 0);
					((UnityEngine.Events.UnityEvent)(((Button)(((Item_Inbattle_SideTabBase)(((PVPSelectCharacterPanelBase)(this)).u_UITab_stat)).u_ComItem_Inbattle_SideTabVGameToggle)).onClick)).AddListener((UnityAction)(new UnityAction(OnClickTabStat)));
					((UnityEngine.Events.UnityEvent)(((Button)(((Item_Inbattle_SideTabBase)(((PVPSelectCharacterPanelBase)(this)).u_UITab_type)).u_ComItem_Inbattle_SideTabVGameToggle)).onClick)).AddListener((UnityAction)(new UnityAction(OnClickTabType)));
					((UnityEngine.Events.UnityEvent)(((Button)(((PVPSelectCharacterPanelBase)(this)).u_ComBtn_HlepUIButton)).onClick)).AddListener((UnityAction)(new UnityAction(OnEventBaseAttrHelpAction)));
					((UnityEngine.Events.UnityEvent)(((Button)(((PVPSelectCharacterPanelBase)(this)).u_ComBtn_HlepUIButton_1)).onClick)).AddListener((UnityAction)(new UnityAction(OnEventBonusAttrHelpAction)));
					((UnityEngine.Events.UnityEvent)(((Button)(((PVPSelectCharacterPanelBase)(this)).u_ComBtn_HlepUIButton_2)).onClick)).AddListener((UnityAction)(new UnityAction(OnEventResisAttrHelpAction)));
					((PVPSelectCharacterPanel)(this)).SetExpand((PVPSelectCharacterPanelBase.EExpand)(1));
					if (((PVPSelectCharacterPanelBase)(this)).u_UIStyleViewComponent != null)
					{
						goto __obf_state_323_2;
					}
					goto IL_001a;
				}
			__obf_state_323_1:
				{
					((Btn_Battle_Back)(((PVPSelectCharacterPanelBase)(this)).u_UIBtn_Battle_Back)).SetClickBack((System.Action)(new System.Action(OnBackAction)));
					return;
				}
			IL_001a:
				goto __obf_state_323_1;


		}

		[AsyncStateMachine(typeof(<OnCloseTween>d__37))]
		protected unsafe override ETTask OnCloseTween()
		{
			<OnCloseTween>d__37 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void OnEnable()
		{
			((YIUI_PVPSelectCharacterComponent)(_comp)).ResetSelectState();
			((BindableProperty<int>)(_comp.CandidateVersion)).Register((Action<int>)(new Action<int>(OnCandidateVersionChange)));
			((PVPSelectCharacterPanel)(this)).HideBackButtonForFirstSelectGuide();
		}

		protected override void OnDisable()
		{
			((BindableProperty<int>)(_comp.CandidateVersion)).UnRegister((Action<int>)(new Action<int>(OnCandidateVersionChange)));
			((ETTask)(((PVPSelectCharacterPanel)(this)).UnloadCharacter())).Coroutine();
		}

		protected override void OnDestroy()
		{
			int num = 14;
			PooledUIElementCollection<Item_State> pooledUIElementCollection5 = default;
			PooledUIElementCollection<Item_State> pooledUIElementCollection4 = default;
			PooledUIElementCollection<Item_Character> pooledUIElementCollection2 = default;
			PooledUIElementCollection<Item_Battle_Resist> pooledUIElementCollection3 = default;
			PooledUIElementCollection<PVPCharacterItem> pooledUIElementCollection = default;
			while (true)
			{
				switch (num)
				{
				case 12:
					((PooledUIElementCollection<Item_State>)(pooledUIElementCollection5)).Dispose();
					goto case 1;
				case 9:
				{
					_resistanceItems = null;
					PooledUIElementCollection<Item_State> basicStatItems = _basicStatItems;
					if (basicStatItems == null)
					{
						pooledUIElementCollection4 = basicStatItems;
						num = 4;
					}
					else
					{
						pooledUIElementCollection4 = basicStatItems;
						num = 3;
					}
					break;
				}
				case 5:
					num = 8;
					break;
				case 1:
					num = 7;
					break;
				case 0:
					((PooledUIElementCollection<Item_Character>)(pooledUIElementCollection2)).Dispose();
					goto case 5;
				case 10:
					((PooledUIElementCollection<Item_Battle_Resist>)(pooledUIElementCollection3)).Dispose();
					goto case 2;
				case 4:
					num = 15;
					break;
				case 13:
					num = 11;
					break;
				case 8:
				{
					_teamSlots = null;
					PooledUIElementCollection<Item_Battle_Resist> resistanceItems = _resistanceItems;
					if (resistanceItems == null)
					{
						pooledUIElementCollection3 = resistanceItems;
						num = 2;
					}
					else
					{
						pooledUIElementCollection3 = resistanceItems;
						num = 10;
					}
					break;
				}
				case 15:
				{
					_basicStatItems = null;
					PooledUIElementCollection<Item_State> bonusStatItems = _bonusStatItems;
					if (bonusStatItems == null)
					{
						pooledUIElementCollection5 = bonusStatItems;
						num = 1;
					}
					else
					{
						pooledUIElementCollection5 = bonusStatItems;
						num = 12;
					}
					break;
				}
				default:
				{
					PooledUIElementCollection<PVPCharacterItem> pvpCharacterItems = _pvpCharacterItems;
					if (pvpCharacterItems == null)
					{
						pooledUIElementCollection = pvpCharacterItems;
						num = 13;
					}
					else
					{
						pooledUIElementCollection = pvpCharacterItems;
						num = 6;
					}
					break;
				}
				case 3:
					((PooledUIElementCollection<Item_State>)(pooledUIElementCollection4)).Dispose();
					goto case 4;
				case 11:
				{
					_pvpCharacterItems = null;
					PooledUIElementCollection<Item_Character> teamSlots = _teamSlots;
					if (teamSlots == null)
					{
						pooledUIElementCollection2 = teamSlots;
						num = 5;
					}
					else
					{
						pooledUIElementCollection2 = teamSlots;
						num = 0;
					}
					break;
				}
				case 6:
					((PooledUIElementCollection<PVPCharacterItem>)(pooledUIElementCollection)).Dispose();
					goto case 13;
				case 2:
					num = 9;
					break;
				case 7:
					_bonusStatItems = null;
					((UnityEngine.Events.UnityEvent)(((Button)(((Item_Inbattle_SideTabBase)(((PVPSelectCharacterPanelBase)(this)).u_UITab_stat)).u_ComItem_Inbattle_SideTabVGameToggle)).onClick)).RemoveListener((UnityAction)(new UnityAction(OnClickTabStat)));
					((UnityEngine.Events.UnityEvent)(((Button)(((Item_Inbattle_SideTabBase)(((PVPSelectCharacterPanelBase)(this)).u_UITab_type)).u_ComItem_Inbattle_SideTabVGameToggle)).onClick)).RemoveListener((UnityAction)(new UnityAction(OnClickTabType)));
					((UnityEngine.Events.UnityEvent)(((Button)(((PVPSelectCharacterPanelBase)(this)).u_ComBtn_HlepUIButton)).onClick)).RemoveListener((UnityAction)(new UnityAction(OnEventBaseAttrHelpAction)));
					((UnityEngine.Events.UnityEvent)(((Button)(((PVPSelectCharacterPanelBase)(this)).u_ComBtn_HlepUIButton_1)).onClick)).RemoveListener((UnityAction)(new UnityAction(OnEventBonusAttrHelpAction)));
					((UnityEngine.Events.UnityEvent)(((Button)(((PVPSelectCharacterPanelBase)(this)).u_ComBtn_HlepUIButton_2)).onClick)).RemoveListener((UnityAction)(new UnityAction(OnEventResisAttrHelpAction)));
					((VGameToggleGroup)(((PVPSelectCharacterPanelBase)(this)).u_ComCharacterListVGameToggleGroup)).OnSelectionChanged((Action<int>)(null));
					((VGameToggleGroup)(((PVPSelectCharacterPanelBase)(this)).u_ComItems_ListVGameToggleGroup)).OnSelectionChanged((Action<int>)(null));
					return;
				}
			}
		}

		[AsyncStateMachine(typeof(<OnOpen>d__41))]
		protected unsafe override ETTask<bool> OnOpen()
		{
			<OnOpen>d__41 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void OnBackAction()
		{
			((ETTask)(((PVPSelectCharacterPanel)(this)).EnterMainEntranceAsync())).Coroutine();
		}

		private void HideBackButtonForFirstSelectGuide()
		{
			int num = 0;
			Scene scene = default;
			NewbieGuideComponent newbieGuideComponent = default;
			object obj = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 5:
					obj2 = ((Entity)(scene)).GetComponent<NewbieGuideComponent>();
					goto IL_00c0;
				case 3:
					if (!((NewbieGuideComponent)(newbieGuideComponent)).IsGuideCompleted((5000403)))
					{
						num = 2;
						continue;
					}
					return;
				case 4:
					obj2 = null;
					goto IL_00c0;
				case 2:
					((GameObject)(((PVPSelectCharacterPanelBase)(this)).u_UIBtn_Battle_Back.OwnerGameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					return;
				case 1:
					{
						newbieGuideComponent = (NewbieGuideComponent)obj;
						if (newbieGuideComponent != null)
						{
							num = 3;
							continue;
						}
						return;
					}
					IL_00c0:
					obj = obj2;
					num = 1;
					continue;
				}
				Scene clientScene = YIUIComponent.ClientScene;
				if (clientScene == null)
				{
					scene = clientScene;
					num = 4;
				}
				else
				{
					scene = clientScene;
					num = 5;
				}
			}
		}

		private void OnEventBaseAttrHelpAction()
		{
			((PVPSelectCharacterPanel)(this)).OpenAttributeHelp((UIButton)(((PVPSelectCharacterPanelBase)(this)).u_ComBtn_HlepUIButton), (ExprUtility.Add((793064154), (-792764137))), (string)("角色属性说明"));
		}

		private void OnEventBonusAttrHelpAction()
		{
			((PVPSelectCharacterPanel)(this)).OpenAttributeHelp((UIButton)(((PVPSelectCharacterPanelBase)(this)).u_ComBtn_HlepUIButton_1), (300018), (string)("加成属性说明"));
		}

		private void OnEventResisAttrHelpAction()
		{
			((PVPSelectCharacterPanel)(this)).OpenAttributeHelp((UIButton)(((PVPSelectCharacterPanelBase)(this)).u_ComBtn_HlepUIButton_2), (ExprUtility.Add((-2031946382), (2032546391))), (string)("对抗属性说明"));
		}

		private unsafe void OpenAttributeHelp(UIButton button, int textId, string title)
		{
			RectTransform rectTransform = ((PVPSelectCharacterPanelBase)(this)).u_ComStatViewRectTransform;
			Rect rect = ((RectTransform)(rectTransform)).rect;
			Vector3 vector = ((Transform)(rectTransform)).TransformPoint((new Vector3(((Rect*)((nint)(&rect)))->xMin, 1913848805)));
			RectTransform rectTransform2 = (RectTransform)((UnityEngine.Component)(button)).transform;
			rect = ((RectTransform)(rectTransform2)).rect;
			float x = ((Rect*)((nint)(&rect)))->center.x;
			rect = ((RectTransform)(rectTransform2)).rect;
			Vector3 vector2 = ((Transform)(rectTransform2)).TransformPoint((new Vector3(x, ((Rect*)((nint)(&rect)))->yMax)));
			Vector3 vector3 = new Vector3(vector.x, vector2.y, vector2.z);
			((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<Panel_SmallTipsPanel, Vector3, int, string, Transform>((vector3), (textId), (string)(title), (Transform)(rectTransform2), (EWindowOpenOption)(0)))).Coroutine();
		}

		[AsyncStateMachine(typeof(<EnterMainEntranceAsync>d__48))]
		private unsafe ETTask EnterMainEntranceAsync()
		{
			<EnterMainEntranceAsync>d__48 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnEventSelectCharacterAction>d__49))]
		protected unsafe override ETTask OnEventSelectCharacterAction()
		{
			<OnEventSelectCharacterAction>d__49 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private bool IsConfirmed()
		{
			return ((UIStateBinder)(((PVPSelectCharacterPanelBase)(this)).u_ComExpand)).CurrentState == 2;
		}

		private bool IsWaitingConfirm()
		{
			int num = 2;
			PVPCharacterSelectComponent pVPCharacterSelectComponent = default;
			object obj2 = default;
			PVPArenaComponent pVPArenaComponent = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 1:
					obj = null;
					goto IL_008d;
				case 4:
					pVPCharacterSelectComponent = (PVPCharacterSelectComponent)obj2;
					num = ((pVPCharacterSelectComponent == null) ? 0 : 5);
					continue;
				case 5:
					return ((PVPCharacterSelectComponent)(pVPCharacterSelectComponent)).IsWaitingServerResponse;
				case 3:
					obj = ((PVPArenaComponent)(pVPArenaComponent)).GetCurrentPhaseComponent<PVPCharacterSelectComponent>();
					goto IL_008d;
				case 0:
					{
						return (byte)(0) != 0;
					}
					IL_008d:
					obj2 = obj;
					num = 4;
					continue;
				}
				PVPArenaComponent pVPArenaComponent2 = ((YIUI_PVPSelectCharacterComponent)(_comp)).Arena();
				if (pVPArenaComponent2 == null)
				{
					pVPArenaComponent = pVPArenaComponent2;
					num = 1;
				}
				else
				{
					pVPArenaComponent = pVPArenaComponent2;
					num = 3;
				}
			}
		}

		private bool IsTeamFull()
		{
			int num = 2;
			PVPArenaComponent pVPArenaComponent = default;
			PVPCharacterSelectComponent pVPCharacterSelectComponent = default;
			object obj = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 1:
					obj2 = ((PVPArenaComponent)(pVPArenaComponent)).GetCurrentPhaseComponent<PVPCharacterSelectComponent>();
					goto IL_00b3;
				case 3:
					obj2 = null;
					goto IL_00b3;
				case 5:
					pVPCharacterSelectComponent = (PVPCharacterSelectComponent)obj;
					num = ((pVPCharacterSelectComponent != null) ? 4 : 0);
					continue;
				case 4:
					return ((((PVPCharacterSelectComponent)(pVPCharacterSelectComponent)).CurrentSlotIndex < ((PVPCharacterSelectComponent)(pVPCharacterSelectComponent)).TotalSlots) ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));
				case 0:
					{
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
					IL_00b3:
					obj = obj2;
					num = 5;
					continue;
				}
				PVPArenaComponent pVPArenaComponent2 = ((YIUI_PVPSelectCharacterComponent)(_comp)).Arena();
				if (pVPArenaComponent2 == null)
				{
					pVPArenaComponent = pVPArenaComponent2;
					num = 3;
				}
				else
				{
					pVPArenaComponent = pVPArenaComponent2;
					num = 1;
				}
			}
		}

		private void SetExpand(EExpand state)
		{
			((PVPSelectCharacterPanelBase)(this)).ApplyStateExpand((PVPSelectCharacterPanelBase.EExpand)((int)state));
			((PVPSelectCharacterPanel)(this)).RefreshSelectChrome();
		}

		private void RefreshSelectChrome()
		{
			int num = 7;
			TextMeshProUGUI textMeshProUGUI4 = default;
			int num3 = default;
			TextMeshProUGUI textMeshProUGUI2 = default;
			GameObject gameObject2 = default;
			GameObject gameObject3 = default;
			int num5 = default;
			while (true)
			{
				TextMeshProUGUI textMeshProUGUI3;
				int num2;
				GameObject gameObject;
				int num4;
				switch (num)
				{
				case 2:
					if ((UnityEngine.Object)(((PVPSelectCharacterPanelBase)(this)).u_ComPnl_BtnOpenRectTransform) != (UnityEngine.Object)(null))
					{
						num = 9;
						continue;
					}
					return;
				case 1:
					((TMP_Text)(textMeshProUGUI4)).text = (string)(Lang.GetText((num3), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0));
					goto IL_00d5;
				case 4:
					textMeshProUGUI3 = textMeshProUGUI2;
					num2 = 302079;
					goto IL_0178;
				case 9:
				{
					GameObject gameObject4 = ((UnityEngine.Component)(((PVPSelectCharacterPanelBase)(this)).u_ComPnl_BtnOpenRectTransform)).gameObject;
					if (_comp != null)
					{
						gameObject2 = gameObject4;
						num = 3;
					}
					else
					{
						gameObject2 = gameObject4;
						num = 8;
					}
					continue;
				}
				case 3:
					gameObject = gameObject2;
					num4 = ((_comp.CandidateIPCharacter != null) ? 1 : 0);
					break;
				case 0:
					textMeshProUGUI3 = textMeshProUGUI2;
					num2 = 302082;
					goto IL_0178;
				case 5:
					((GameObject)(gameObject3)).SetActive((((byte)num5)) != 0);
					return;
				case 8:
					gameObject = gameObject2;
					num4 = ExprUtility.Multiply((-1691519837), (0));
					break;
				default:
					if ((UnityEngine.Object)(((PVPSelectCharacterPanelBase)(this)).u_ComTxtTextMeshProUGUI) != (UnityEngine.Object)(null))
					{
						num = 6;
						continue;
					}
					goto IL_00d5;
				case 6:
					{
						TextMeshProUGUI textMeshProUGUI = ((PVPSelectCharacterPanelBase)(this)).u_ComTxtTextMeshProUGUI;
						if (!((PVPSelectCharacterPanel)(this)).IsConfirmed())
						{
							textMeshProUGUI2 = textMeshProUGUI;
							num = 0;
						}
						else
						{
							textMeshProUGUI2 = textMeshProUGUI;
							num = 4;
						}
						continue;
					}
					IL_0178:
					num3 = num2;
					textMeshProUGUI4 = textMeshProUGUI3;
					num = 1;
					continue;
					IL_00d5:
					num = 2;
					continue;
				}
				num5 = num4;
				gameObject3 = gameObject;
				num = 5;
			}
		}

		[AsyncStateMachine(typeof(<ShowConfirmedTeam>d__55))]
		private unsafe ETTask ShowConfirmedTeam()
		{
			<ShowConfirmedTeam>d__55 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void SetCandidateInteractable(bool interactable)
		{
			switch (0)
			{
			default:
			{
				using IEnumerator<PVPCharacterItem> enumerator = _pvpCharacterItems.GetEnumerator();
				while (true)
				{
					int num = 0;
					while (true)
					{
						switch (num)
						{
						case 0:
							if (!enumerator.MoveNext())
							{
								return;
							}
							num = 1;
							continue;
						}
						break;
					}
					((PVPCharacterItem)(enumerator.Current)).SetToggleInteractable(((interactable ? ((byte)1) : ((byte)0))) != 0);
				}
			}
			}
		}

		private void SetSlotInteractable(bool interactable)
		{
			int num = 0;
			int num2 = default;
			List<VGameToggle> list = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num2 += 1;
					break;
				case 1:
					if (num2 >= list.Count)
					{
						return;
					}
					num = 4;
					continue;
				case 2:
					((Selectable)(list[num2])).interactable = ((interactable ? ((byte)1) : ((byte)0))) != 0;
					goto IL_0022;
				default:
					list = ((VGameToggleGroup)(((PVPSelectCharacterPanelBase)(this)).u_ComItems_ListVGameToggleGroup)).VGameToggles;
					num2 = 0;
					break;
				case 4:
					{
						if ((UnityEngine.Object)(list[num2]) != (UnityEngine.Object)(null))
						{
							num = 2;
							continue;
						}
						goto IL_0022;
					}
					IL_0022:
					num = 3;
					continue;
				}
				num = 1;
			}
		}

		private bool AllowSelectWhileIdle(int _)
		{
			return (_listAnimPlaying ? 1 : 0) == 0;
		}

		private void ApplyConfirmedState()
		{
			((YIUI_PVPSelectCharacterComponent)(_comp)).ResetSelectState();
			_comp.PreviewSource = (EPVPSelectPreviewSource)(0);
			_comp.PreviewVtypeId = 0;
			((ETTask)(((PVPSelectCharacterPanel)(this)).ShowConfirmedTeam())).Coroutine();
			((ETTask<YIUIAsyncMatchResult>)(((PVPSelectCharacterPanel)(this)).RefreshTeamSlots((((byte)(0))) != 0))).Coroutine();
			((PVPSelectCharacterPanel)(this)).SetExpand((PVPSelectCharacterPanelBase.EExpand)(2));
			((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30211), (HashSet<ulong>)(null), ((ulong)ExprUtility.Multiply((-1691519837), (0))), (((byte)(0))) != 0, (GameObject)(null), (-1));
			((ETTask)(((UIBase)(this)).PlayByCustomAnimEvent((string)("UI_PVPSelectCharacterPanel_Confirm_Team")))).Coroutine();
			((ETTask)(((PVPSelectCharacterPanel)(this)).NotifyTeamConfirmedForGuide())).Coroutine();
		}

		[AsyncStateMachine(typeof(<NotifyTeamConfirmedForGuide>d__60))]
		private unsafe ETTask NotifyTeamConfirmedForGuide()
		{
			<NotifyTeamConfirmedForGuide>d__60 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<EnterCoreBoxSelect>d__61))]
		private unsafe ETTask EnterCoreBoxSelect()
		{
			<EnterCoreBoxSelect>d__61 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<NextRoundRefresh>d__62))]
		private unsafe ETTask NextRoundRefresh()
		{
			<NextRoundRefresh>d__62 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void OnEventOpenSkillDetailAction()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 2:
					((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30052), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)(0))) != 0, (GameObject)(null), (-1));
					num = ((((UIStateBinder)(((PVPSelectCharacterPanelBase)(this)).u_ComExpand)).CurrentState == (1)) ? 3 : 0);
					continue;
				case 3:
					((PVPSelectCharacterPanel)(this)).ShowStatView();
					return;
				case 0:
					((ETTask)(((PVPSelectCharacterPanel)(this)).HideStatViewAsync())).Coroutine();
					return;
				}
				if (((PVPSelectCharacterPanel)(this)).IsConfirmed())
				{
					return;
				}
				num = 2;
			}
		}

		private void ShowStatView()
		{
			_statViewHideVersion = ExprUtility.Add((_statViewHideVersion), (ExprUtility.Xor((-2097817526), (-2097817525))));
			((GameObject)(((UnityEngine.Component)(((PVPSelectCharacterPanelBase)(this)).u_ComStatViewRectTransform)).gameObject)).SetActive((((byte)(1))) != 0);
			((PVPSelectCharacterPanel)(this)).SetExpand((PVPSelectCharacterPanelBase.EExpand)(ExprUtility.Multiply((-1691519837), (0))));
			((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((ExprUtility.Xor((-1771893735), (-1771865729))), (HashSet<ulong>)(null), ((ulong)ExprUtility.Multiply((-1691519837), (0))), (((byte)(0))) != 0, (GameObject)(null), (-1));
			((ETTask)(((UIBase)(this)).PlayByCustomAnimEvent((string)("UI_PVPSelectCharacterPanel_StatView_Show")))).Coroutine();
			((PVPSelectCharacterPanel)(this)).PlayResistanceShow();
		}

		[AsyncStateMachine(typeof(<HideStatViewAsync>d__65))]
		private unsafe ETTask HideStatViewAsync()
		{
			<HideStatViewAsync>d__65 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void OnClickTabStat()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (_viewTab == 0)
					{
						return;
					}
					break;
				case 0:
					((PVPSelectCharacterPanel)(this)).SetViewTab((ExprUtility.Multiply((-1691519837), (0))), (((byte)(1))) != 0);
					((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30054), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)(0))) != 0, (GameObject)(null), (-1));
					return;
				}
				num = 0;
			}
		}

		private void OnClickTabType()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (_viewTab == ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						return;
					}
					break;
				case 0:
					((PVPSelectCharacterPanel)(this)).SetViewTab((1), (((byte)(1))) != 0);
					((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30054), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (GameObject)(null), (-1));
					return;
				}
				num = 0;
			}
		}

		[AsyncStateMachine(typeof(<LoadCharacter>d__68))]
		private unsafe ETTask LoadCharacter(int slotIndex)
		{
			<LoadCharacter>d__68 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.slotIndex = slotIndex;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<UnloadCharacter>d__69))]
		private unsafe ETTask UnloadCharacter()
		{
			<UnloadCharacter>d__69 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void PreloadRoundCandidates()
		{
			int num = 0;
			PreBattleViewComponent preBattleViewComponent = default;
			while (true)
			{
				switch (num)
				{
				default:
					preBattleViewComponent = ((Entity)(((Scene)(YIUIComponent.ClientScene)).CurrentScene())).GetComponent<PreBattleViewComponent>();
					if (preBattleViewComponent == null)
					{
						return;
					}
					break;
				case 1:
				{
					List<PVPBattleCharacterData> list = ((PVPArenaComponent)(((YIUI_PVPSelectCharacterComponent)(_comp)).Arena())).GetRoundCandidateCharacters();
					((ETTask)(((PreBattleViewComponent)(preBattleViewComponent)).PrepareRoundCandidates((List<PVPBattleCharacterData>)(list)))).Coroutine();
					return;
				}
				}
				num = 1;
			}
		}

		private void PlayBGM()
		{
			ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
			Scene clientScene = YIUIComponent.ClientScene;
			Evt_SystemBGM evt_SystemBGM = new Evt_SystemBGM
			{
				systemID = 16,
				stageType = (CommonState)8,
				signalState = (SignalStateType)(0)
			};
			TraceRt.ViewEnter((11563077));
			((ET.EventSystem)(eventSystem)).Publish((Scene)(clientScene), (evt_SystemBGM));
			TraceRt.ViewExit();
		}

		private void OnCandidateVersionChange(int _)
		{
			((ETTask)(((PVPSelectCharacterPanel)(this)).RefreshAll(((_listShowPlayed ? ((byte)1) : ((byte)0))) != 0))).Coroutine();
		}

		[AsyncStateMachine(typeof(<RefreshAll>d__73))]
		private unsafe ETTask RefreshAll(bool playShow = false)
		{
			<RefreshAll>d__73 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.playShow = playShow;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void SetCharacterData(PVPIPCharacterData data, PVPCharacterItem item, int idx)
		{
			((PVPCharacterItem)(item)).UpdateData((PVPIPCharacterData)(data), (idx), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
		}

		[AsyncStateMachine(typeof(<RefreshTeamSlots>d__75))]
		private unsafe ETTask<YIUIAsyncMatchResult> RefreshTeamSlots(bool holdShow = false)
		{
			<RefreshTeamSlots>d__75 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<YIUIAsyncMatchResult>.Create();
			obj.<>4__this = this;
			obj.holdShow = holdShow;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<YIUIAsyncMatchResult>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<YIUIAsyncMatchResult>*)((nint)(&obj.<>t__builder)))->Task;
		}

		private int GetTeamSlotDisplayVtypeId(int index)
		{
			int num = 9;
			while (true)
			{
				switch (num)
				{
				case 8:
					if (_comp.PreviewSource != (EPVPSelectPreviewSource)(1))
					{
						goto IL_0083;
					}
					num = 2;
					continue;
				case 2:
					if (_comp.PreviewBattleCharacter != null)
					{
						num = 0;
						continue;
					}
					goto IL_014d;
				case 6:
					return 0;
				case 7:
					return ((PVPBattleCharacterData)(_comp.PreviewBattleCharacter)).CharacterID;
				case 3:
					return 0;
				case 4:
					num = ((_comp.PreviewIPCharacter == null) ? 6 : 1);
					continue;
				case 5:
					if (index == ((YIUI_PVPSelectCharacterComponent)(_comp)).GetCurrentSlotIndex())
					{
						num = 8;
						continue;
					}
					goto IL_0083;
				case 0:
					if (((PVPBattleCharacterData)(_comp.PreviewBattleCharacter)).CharacterID > 0)
					{
						num = 7;
						continue;
					}
					goto IL_014d;
				case 1:
					{
						return ((PVPIPCharacterData)(_comp.PreviewIPCharacter)).BattleCharacterID;
					}
					IL_0083:
					num = 3;
					continue;
					IL_014d:
					num = 4;
					continue;
				}
				int num2 = ((YIUI_PVPSelectCharacterComponent)(_comp)).GetTeamSlotVtypeId((index));
				if (num2 <= 0)
				{
					num = 5;
					continue;
				}
				return num2;
			}
		}

		private void SetTeamSlotData(Item_CharacterData data, Item_Character item, int idx)
		{
			((Item_Character)(item)).SetData((data), (Item_CharacterBase.EStatus)((int)((PVPSelectCharacterPanel)(this)).GetTeamSlotStatus((data), (idx))));
		}

		private Item_CharacterBase.EStatus GetTeamSlotStatus(Item_CharacterData data, int index)
		{
						goto __obf_state_324_default;
			__obf_state_324_4:
				if (data.VtypeId == _comp.PreviewVtypeId)
				{
					goto __obf_state_324_5;
				}
				goto IL_00d8;
			__obf_state_324_7:
				if (((YIUI_PVPSelectCharacterComponent)(_comp)).GetTeamSlotVtypeId((index)) <= ExprUtility.Multiply((-1691519837), (0)))
				{
					goto __obf_state_324_0;
				}
				goto IL_0104;
			__obf_state_324_6:
				if (_comp.PreviewSource == (EPVPSelectPreviewSource)2)
				{
					goto __obf_state_324_4;
				}
				goto IL_00d8;
			__obf_state_324_default:
				if (data.VtypeId <= ExprUtility.Multiply((-1691519837), (0)))
				{
					return (Item_CharacterBase.EStatus)2;
				}
				goto __obf_state_324_6;
			__obf_state_324_0:
				return (Item_CharacterBase.EStatus)(0);
			__obf_state_324_5:
				return (Item_CharacterBase.EStatus)(0);
			__obf_state_324_2:
				if (index == ((YIUI_PVPSelectCharacterComponent)(_comp)).GetCurrentSlotIndex())
				{
					goto __obf_state_324_7;
				}
				goto IL_0104;
			__obf_state_324_8:
				if (_comp.PreviewSource == (EPVPSelectPreviewSource)(1))
				{
					goto __obf_state_324_2;
				}
				goto IL_0104;
			__obf_state_324_1:
				{
					return (Item_CharacterBase.EStatus)(1);
				}
			IL_00d8:
				goto __obf_state_324_8;
			IL_0104:
				goto __obf_state_324_1;


		}

		private void OnTeamListSelected(int index)
		{
			int num2 = default;
						goto __obf_state_325_default;
			__obf_state_325_5:
				{
					Item_Character item_Character = ((PooledUIElementCollection<Item_Character>)(_teamSlots))[(index)];
					num2 = ((YIUI_PVPSelectCharacterComponent)(_comp)).GetTeamSlotVtypeId((index));
					if (item_Character == null)
					{
						return;
					}
					goto __obf_state_325_7;
				}
			__obf_state_325_2:
				if (index >= ((PooledUIElementCollection<Item_Character>)(_teamSlots)).Count)
				{
					return;
				}
				goto __obf_state_325_5;
			__obf_state_325_7:
				if (num2 <= 0)
				{
					return;
				}
				goto __obf_state_325_4;
			__obf_state_325_3:
				if (((PVPSelectCharacterPanel)(this)).IsConfirmed())
				{
					return;
				}
				goto __obf_state_325_1;
			__obf_state_325_0:
				if (index >= ExprUtility.Multiply((-1691519837), (0)))
				{
					goto __obf_state_325_2;
				}
				return;
			__obf_state_325_1:
				if (((PVPSelectCharacterPanel)(this)).IsWaitingConfirm())
				{
					return;
				}
				goto __obf_state_325_0;
			__obf_state_325_default:
				if (_listAnimPlaying)
				{
					return;
				}
				goto __obf_state_325_3;
			__obf_state_325_4:
				((PVPSelectCharacterPanel)(this)).OnTeamSlotSelect((num2));
				return;


		}

		private void OnTeamSlotSelect(int vtypeId)
		{
			int num = (_previewGeneration += 1);
			((YIUI_PVPSelectCharacterComponent)(_comp)).SelectTeamSlot((vtypeId));
			((ETTask)(((PVPSelectCharacterPanel)(this)).OnTeamSlotSelectAsync((num)))).Coroutine();
		}

		[AsyncStateMachine(typeof(<OnTeamSlotSelectAsync>d__81))]
		private unsafe ETTask OnTeamSlotSelectAsync(int generation)
		{
			<OnTeamSlotSelectAsync>d__81 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.generation = generation;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void OnCharacterListSelected(int index)
		{
			PVPCharacterItem pVPCharacterItem = default;
						goto __obf_state_326_default;
			__obf_state_326_6:
				if (((PVPSelectCharacterPanel)(this)).IsConfirmed())
				{
					return;
				}
				goto __obf_state_326_1;
			__obf_state_326_7:
				if (!((GameObject)(pVPCharacterItem.OwnerGameObject)).activeSelf)
				{
					return;
				}
				goto __obf_state_326_3;
			__obf_state_326_5:
				pVPCharacterItem = ((PooledUIElementCollection<PVPCharacterItem>)(_pvpCharacterItems))[(index)];
				if (pVPCharacterItem == null)
				{
					return;
				}
				goto __obf_state_326_7;
			__obf_state_326_2:
				if (index < ((PooledUIElementCollection<PVPCharacterItem>)(_pvpCharacterItems)).Count)
				{
					goto __obf_state_326_5;
				}
				return;
			__obf_state_326_default:
				if (_listAnimPlaying)
				{
					return;
				}
				goto __obf_state_326_6;
			__obf_state_326_1:
				if (((PVPSelectCharacterPanel)(this)).IsWaitingConfirm())
				{
					return;
				}
				goto __obf_state_326_0;
			__obf_state_326_0:
				if (index >= 0)
				{
					goto __obf_state_326_2;
				}
				return;
			__obf_state_326_3:
				((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30060), (HashSet<ulong>)(null), ((ulong)ExprUtility.Multiply((-1691519837), (0))), (((byte)(0))) != 0, (GameObject)(null), (-1));
				((ETTask)(((PVPSelectCharacterPanel)(this)).OnCharacterSelectedAsync((index), (PVPCharacterItem)(pVPCharacterItem)))).Coroutine();
				return;


		}

		[AsyncStateMachine(typeof(<OnCharacterSelectedAsync>d__83))]
		private unsafe ETTask OnCharacterSelectedAsync(int index, PVPCharacterItem item)
		{
			<OnCharacterSelectedAsync>d__83 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.index = index;
			obj.item = item;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<SelectVType>d__84))]
		private unsafe ETTask SelectVType()
		{
			<SelectVType>d__84 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void SetViewTab(int index, bool playTabAnim = true)
		{
			int num = 7;
			bool flag = default;
			int num3 = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 4:
					if ((UnityEngine.Object)(((PVPSelectCharacterPanelBase)(this)).u_ComItem_BattleTitleUIAnimationAdapter) != (UnityEngine.Object)(null))
					{
						num = 0;
						continue;
					}
					return;
				case 1:
					((ETTask)(((UIBase)(this)).PlayAnimation((string)("UI_PVPSelectCharacterPanel_StatView_Switch"), (((byte)(0))) != 0, (0), (((byte)(0))) != 0, (0), (1913848805)))).Coroutine();
					((PVPSelectCharacterPanel)(this)).PlayStatContentShow();
					return;
				case 0:
					((ETTask)(((UIAnimationAdapter)(((PVPSelectCharacterPanelBase)(this)).u_ComItem_BattleTitleUIAnimationAdapter)).PlayByAnimEvent((UIAnimationAdapter.UIAnimEvent)(0), (ExprUtility.Multiply((-1691519837), (0)))))).Coroutine();
					return;
				default:
					num2 = ((((_viewTab == index) ? 1 : 0) == 0) ? 1 : 0);
					_viewTab = index;
					flag = index == 0;
					((Item_Inbattle_SideTab)(((PVPSelectCharacterPanelBase)(this)).u_UITab_stat)).SetSelected(((flag ? ((byte)1) : ((byte)0))) != 0);
					((Item_Inbattle_SideTab)(((PVPSelectCharacterPanelBase)(this)).u_UITab_type)).SetSelected(((((flag ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0);
					((GameObject)(((UnityEngine.Component)(((PVPSelectCharacterPanelBase)(this)).u_ComStatViewRectTransform)).gameObject)).SetActive(((flag ? ((byte)1) : ((byte)0))) != 0);
					((GameObject)(((UnityEngine.Component)(((PVPSelectCharacterPanelBase)(this)).u_ComPnl_StyleViewRectTransform)).gameObject)).SetActive(((((flag ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0))) ? ((byte)1) : ((byte)0))) != 0);
					if (!flag)
					{
						num3 = num2;
						num = 6;
						continue;
					}
					break;
				case 3:
					if (num3 != 0 && playTabAnim)
					{
						num = (flag ? 1 : 2);
						continue;
					}
					return;
				case 2:
					if (((PVPSelectCharacterPanelBase)(this)).u_UIStyleViewComponent != null)
					{
						num = 5;
						continue;
					}
					goto IL_023f;
				case 6:
					num2 = num3;
					((PVPSelectCharacterPanel)(this)).RefreshStyleView();
					break;
				case 5:
					{
						((ETTask)(((UIBase)(((PVPSelectCharacterPanelBase)(this)).u_UIStyleViewComponent)).PlayByAnimEventShow())).Coroutine();
						goto IL_023f;
					}
					IL_023f:
					num = 4;
					continue;
				}
				num3 = num2;
				num = 3;
			}
		}

		private void PlayStatContentShow()
		{
			PVPSelectCharacterPanel.PlayAttrItemsShow((PooledUIElementCollection<Item_State>)(_basicStatItems));
			PVPSelectCharacterPanel.PlayAttrItemsShow((PooledUIElementCollection<Item_State>)(_bonusStatItems));
			((PVPSelectCharacterPanel)(this)).PlayResistanceShow();
		}

		private static void PlayAttrItemsShow(PooledUIElementCollection<Item_State> items)
		{
			if (items == null)
			{
				return;
			}
			int num = 4;
			int num2 = default;
			Item_State item_State = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					if (num2 >= ((PooledUIElementCollection<Item_State>)(items)).Count)
					{
						return;
					}
					num = 0;
					continue;
				case 1:
					((ETTask)(((UIBase)(item_State)).PlayByAnimEventShow())).Coroutine();
					break;
				case 0:
					item_State = ((PooledUIElementCollection<Item_State>)(items))[(num2)];
					if (item_State != null)
					{
						num = 1;
						continue;
					}
					break;
				case 2:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_006c;
				default:
					{
						num2 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_006c;
					}
					IL_006c:
					num = 3;
					continue;
				}
				num = 2;
			}
		}

		[AsyncStateMachine(typeof(<PlayEntranceShowAsync>d__88))]
		private unsafe ETTask PlayEntranceShowAsync()
		{
			<PlayEntranceShowAsync>d__88 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<PlayCandidateShowAsync>d__89))]
		private unsafe ETTask PlayCandidateShowAsync()
		{
			<PlayCandidateShowAsync>d__89 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void PlayResistanceShow()
		{
			YIUIMatchUIElementHelper.PlayElementsAnim((IReadOnlyList<Item_Battle_Resist>)(_resistanceItems), (RectTransform)(((PVPSelectCharacterPanelBase)(this)).u_ComList_ResistanceStatsYIUIMatchUIElementSlot.rectTransform), (UIAnimationAdapter.UIAnimEvent)(0));
		}

		private ETTask PlayTeamSlotShowAsync()
		{
			return YIUIMatchUIElementHelper.PlayElementsAnimAsync((IReadOnlyList<Item_Character>)(_teamSlots), (RectTransform)(((PVPSelectCharacterPanelBase)(this)).u_ComItems_1YIUIMatchUIElementSlot.rectTransform), (UIAnimationAdapter.UIAnimEvent)(0));
		}

		private int GetCurrentSlotPreviewId(int slotIndex)
		{
			Item_Character item_Character = default;
						goto __obf_state_327_default;
			__obf_state_327_6:
				return 0;
			__obf_state_327_default:
				if (slotIndex >= 0)
				{
					goto __obf_state_327_3;
				}
				goto IL_0036;
			__obf_state_327_4:
				if (((YIUI_PVPSelectCharacterComponent)(_comp)).GetTeamSlotVtypeId((slotIndex)) > ExprUtility.Multiply((-1691519837), (0)))
				{
					goto IL_0036;
				}
				goto __obf_state_327_7;
			__obf_state_327_2:
				return ExprUtility.Multiply((-1691519837), (0));
			__obf_state_327_3:
				if (slotIndex < ((PooledUIElementCollection<Item_Character>)(_teamSlots)).Count)
				{
					goto __obf_state_327_4;
				}
				goto IL_0036;
			__obf_state_327_0:
				if (((Item_Character)(item_Character)).Status != Item_CharacterBase.EStatus.Select)
				{
					goto IL_0093;
				}
				goto __obf_state_327_5;
			__obf_state_327_7:
				item_Character = ((PooledUIElementCollection<Item_Character>)(_teamSlots))[(slotIndex)];
				if (item_Character != null)
				{
					goto __obf_state_327_0;
				}
				goto IL_0093;
			__obf_state_327_5:
				{
					return ((Item_Character)(item_Character)).VtypeId;
				}
			IL_0036:
				goto __obf_state_327_6;
			IL_0093:
				goto __obf_state_327_2;


		}

		private void PlayCurrentSlotLinkAnim(int slotIndex, int prevPreviewId)
		{
			Item_Character item_Character = default;
			int num2 = default;
						goto __obf_state_328_default;
			__obf_state_328_5:
				item_Character = ((PooledUIElementCollection<Item_Character>)(_teamSlots))[(slotIndex)];
				num2 = ((PVPSelectCharacterPanel)(this)).GetTeamSlotDisplayVtypeId((slotIndex));
				if (item_Character != null)
				{
					goto __obf_state_328_3;
				}
				return;
			__obf_state_328_0:
				if (num2 != prevPreviewId)
				{
					goto __obf_state_328_4;
				}
				return;
			__obf_state_328_3:
				if (num2 > ExprUtility.Multiply((-1691519837), (0)))
				{
					goto __obf_state_328_0;
				}
				return;
			__obf_state_328_default:
				if (slotIndex >= ExprUtility.Multiply((-1691519837), (0)))
				{
					goto __obf_state_328_1;
				}
				return;
			__obf_state_328_1:
				if (slotIndex < ((PooledUIElementCollection<Item_Character>)(_teamSlots)).Count)
				{
					goto __obf_state_328_6;
				}
				return;
			__obf_state_328_6:
				if (((YIUI_PVPSelectCharacterComponent)(_comp)).GetTeamSlotVtypeId((slotIndex)) > 0)
				{
					return;
				}
				goto __obf_state_328_5;
			__obf_state_328_4:
				((Item_Character)(item_Character)).PlayLinkedSelect((((prevPreviewId > 0) ? ((byte)1) : ((byte)0))) != 0);
				return;


		}

		private void RefreshStyleView()
		{
			int value = default;
						goto __obf_state_329_default;
			__obf_state_329_1:
				value = 0;
				if (_comp.PreviewIPCharacter != null)
				{
					goto __obf_state_329_2;
				}
				goto IL_0029;
			__obf_state_329_0:
				((PVPIPCharacterData)(_comp.PreviewIPCharacter)).Attributes.TryGetValue(0, out value);
				goto IL_0029;
			__obf_state_329_4:
				if (_comp.PreviewBattleCharacter == null)
				{
					return;
				}
				goto __obf_state_329_1;
			__obf_state_329_2:
				if (((PVPIPCharacterData)(_comp.PreviewIPCharacter)).Attributes != null)
				{
					goto __obf_state_329_0;
				}
				goto IL_0029;
			__obf_state_329_default:
				if (((PVPSelectCharacterPanelBase)(this)).u_UIStyleViewComponent != null)
				{
					goto __obf_state_329_4;
				}
				return;
			__obf_state_329_5:
				{
					TeamSaveData teamSaveData = ((PVPBattleCharacterData)(_comp.PreviewBattleCharacter)).GetOnlyCharacterTeamSaveData((TeamPresetComponent.OnlyCharacterBoardID));
					((StyleViewComponent)(((PVPSelectCharacterPanelBase)(this)).u_UIStyleViewComponent)).SetData((((PVPBattleCharacterData)(_comp.PreviewBattleCharacter)).CharacterID), (TeamSaveData)(teamSaveData), (VGame.Battle.Model.TeamExtraBuildData)(null), (value), (0), (((byte)(0))) != 0, (IList<int>)(PVPSelectCharacterPanel.CollectServerStyleIds((PVPBattleCharacterData)(_comp.PreviewBattleCharacter))));
					return;
				}
			IL_0029:
				goto __obf_state_329_5;


		}

		private static List<int> CollectServerStyleIds(PVPBattleCharacterData battle)
		{
			int num = 5;
			List<int> list = default;
			PVPBattleCharacterStyleData pVPBattleCharacterStyleData = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 10:
					list.Add(((PVPBattleCharacterStyleData)(pVPBattleCharacterStyleData)).StyleID);
					goto IL_0139;
				case 6:
					if (!list.Contains(((PVPBattleCharacterData)(battle)).StyleID))
					{
						num = 0;
						continue;
					}
					break;
				case 8:
					if (((PVPBattleCharacterStyleData)(pVPBattleCharacterStyleData)).StyleID > ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 4;
						continue;
					}
					goto IL_0139;
				case 4:
					if (!list.Contains(((PVPBattleCharacterStyleData)(pVPBattleCharacterStyleData)).StyleID))
					{
						num = 10;
						continue;
					}
					goto IL_0139;
				case 7:
					num2 += 1;
					goto IL_0086;
				case 2:
					if (((PVPBattleCharacterData)(battle)).StyleID > 0)
					{
						num = 6;
						continue;
					}
					break;
				case 1:
					if (num2 >= ((PVPBattleCharacterData)(battle)).Styles.Count)
					{
						goto IL_01a1;
					}
					num = 9;
					continue;
				case 9:
					pVPBattleCharacterStyleData = ((PVPBattleCharacterData)(battle)).Styles[num2];
					if (pVPBattleCharacterStyleData != null)
					{
						num = 8;
						continue;
					}
					goto IL_0139;
				default:
					list = new List<int>();
					if (((PVPBattleCharacterData)(battle)).Styles != null)
					{
						num = 3;
						continue;
					}
					goto IL_01a1;
				case 3:
					num2 = 0;
					goto IL_0086;
				case 0:
					{
						list.Add(((PVPBattleCharacterData)(battle)).StyleID);
						break;
					}
					IL_0139:
					num = 7;
					continue;
					IL_01a1:
					num = 2;
					continue;
					IL_0086:
					num = 1;
					continue;
				}
				break;
			}
			return list;
		}

		private void OnStyleViewStyleChanged(int configID, int styleID)
		{
						goto __obf_state_330_default;
			__obf_state_330_2:
				((PVPBattleCharacterData)(_comp.PreviewBattleCharacter)).StyleID = (styleID);
				if (_comp.PreviewSource == (EPVPSelectPreviewSource)(1))
				{
					goto __obf_state_330_4;
				}
				goto IL_0081;
			__obf_state_330_default:
				if (_comp.PreviewBattleCharacter != null)
				{
					goto __obf_state_330_2;
				}
				return;
			__obf_state_330_3:
				((PVPBattleCharacterData)(_comp.CandidateBattleCharacter)).StyleID = (styleID);
				goto IL_0081;
			__obf_state_330_4:
				if (_comp.CandidateBattleCharacter != null)
				{
					goto __obf_state_330_3;
				}
				goto IL_0081;
			__obf_state_330_1:
				{
					((ETTask)(((PVPSelectCharacterPanel)(this)).UpdateView())).Coroutine();
					return;
				}
			IL_0081:
				goto __obf_state_330_1;


		}

		private unsafe static bool TryFillServerAttr(TeamPresetComponent presetSys, PVPBattleCharacterData battle, out Dictionary<cfg.numeric.ENumericId, FP> ret, out int score)
		{
			PVPBattleCharacterStyleData pVPBattleCharacterStyleData = default;
			int num2 = default;
			List<(cfg.Board.EChessNumericType, long)> list2 = default;
						goto __obf_state_331_default;
			__obf_state_331_8:
				if (((PVPBattleCharacterStyleData)(pVPBattleCharacterStyleData)).ExtraNumericList != null)
				{
					goto __obf_state_331_4;
				}
				goto IL_0152;
			__obf_state_331_2:
				if (num2 >= ((PVPBattleCharacterStyleData)(pVPBattleCharacterStyleData)).ExtraNumericList.Count)
				{
					goto IL_0152;
				}
				goto __obf_state_331_1;
			__obf_state_331_5:
				if (((PVPBattleCharacterData)(battle)).NumericCfg != null && presetSys != null)
				{
					goto __obf_state_331_6;
				}
				goto IL_00db;
			__obf_state_331_6:
				list2 = new List<(cfg.Board.EChessNumericType, long)>();
				pVPBattleCharacterStyleData = PVPSelectCharacterPanel.FindCurrentStyle((PVPBattleCharacterData)(battle));
				if (pVPBattleCharacterStyleData != null)
				{
					goto __obf_state_331_8;
				}
				goto IL_0152;
			__obf_state_331_1:
				{
					PVPStyleExtraNumeric pVPStyleExtraNumeric = ((PVPBattleCharacterStyleData)(pVPBattleCharacterStyleData)).ExtraNumericList[num2];
					list2.Add(((cfg.Board.EChessNumericType)pVPStyleExtraNumeric.Type, pVPStyleExtraNumeric.Value));
					num2 += 1;
					goto IL_00ff;
				}
			__obf_state_331_7:
				return (byte)(0) != 0;
			__obf_state_331_default:
				ret = null;
				score = 0;
				if (battle != null)
				{
					goto __obf_state_331_5;
				}
				goto IL_00db;
			__obf_state_331_4:
				num2 = 0;
				goto IL_00ff;
			__obf_state_331_0:
				{
					ret = new Dictionary<cfg.numeric.ENumericId, FP>();
					MapField<int, long> mapField = ((Cfg.Numeric.CCharacterNumeric)(((PVPBattleCharacterData)(battle)).NumericCfg)).NumericMap;
					List<(cfg.Board.EChessNumericType, long)> list = list2;
					Dictionary<cfg.numeric.ENumericId, FP> obj = ret;
					TraceRt.ViewEnter((169328133));
					BattleAPI.FillArenaCharacterAttr((TeamPresetComponent)(presetSys), (IEnumerable<KeyValuePair<int, long>>)(mapField), (IList<(cfg.Board.EChessNumericType type, long rawValue)>)(list), (Dictionary<cfg.numeric.ENumericId, FP>)(obj), out score);
					TraceRt.ViewExit();
					return (byte)(1) != 0;
				}
			IL_00db:
				goto __obf_state_331_7;
			IL_00ff:
				goto __obf_state_331_2;
			IL_0152:
				goto __obf_state_331_0;


		}

		private static PVPBattleCharacterStyleData FindCurrentStyle(PVPBattleCharacterData battle)
		{
			int num3 = default;
			int num2 = default;
			PVPBattleCharacterStyleData pVPBattleCharacterStyleData = default;
						goto __obf_state_332_default;
			__obf_state_332_0:
				num3 = ((PVPBattleCharacterData)(battle)).StyleID;
				num2 = 0;
				goto IL_0048;
			__obf_state_332_default:
				if (((PVPBattleCharacterData)(battle)).Styles != null)
				{
					goto __obf_state_332_0;
				}
				return null;
			__obf_state_332_2:
				num2 += 1;
				goto IL_0048;
			__obf_state_332_3:
				if (num2 < ((PVPBattleCharacterData)(battle)).Styles.Count)
				{
					goto __obf_state_332_4;
				}
				return null;
			__obf_state_332_5:
				if (((PVPBattleCharacterStyleData)(pVPBattleCharacterStyleData)).StyleID == num3)
				{
					return pVPBattleCharacterStyleData;
				}
				goto IL_0090;
			__obf_state_332_4:
				{
					pVPBattleCharacterStyleData = ((PVPBattleCharacterData)(battle)).Styles[num2];
					if (pVPBattleCharacterStyleData != null)
					{
						goto __obf_state_332_5;
					}
					goto IL_0090;
				}
			IL_0090:
				goto __obf_state_332_2;
			IL_0048:
				goto __obf_state_332_3;


		}

		[AsyncStateMachine(typeof(<UpdateView>d__99))]
		private unsafe ETTask UpdateView()
		{
			<UpdateView>d__99 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void CollectAttrShowConfs()
		{
			int num = 2;
			CCharacterAttrShowConf cCharacterAttrShowConf = default;
			int num2 = default;
			List<CCharacterAttrShowConf> list = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					_bonusAttrConfs.Add(cCharacterAttrShowConf);
					goto IL_0090;
				case 3:
					if (num2 >= list.Count)
					{
						return;
					}
					num = 4;
					continue;
				case 1:
					_basicAttrConfs.Add(cCharacterAttrShowConf);
					goto IL_0090;
				default:
					list = ((TbCharacterAttrShowConf)(((Tables)(CfgManager.tables)).TbCharacterAttrShowConf)).DataList;
					num2 = 0;
					break;
				case 0:
					if (((CCharacterAttrShowConf)(cCharacterAttrShowConf)).ShowType == (cfg.Board.EAttrShowType)(1))
					{
						num = 5;
						continue;
					}
					goto IL_0090;
				case 6:
					num = ((((CCharacterAttrShowConf)(cCharacterAttrShowConf)).ShowType != cfg.Board.EAttrShowType.Noraml) ? 0 : 1);
					continue;
				case 7:
					num2 += 1;
					break;
				case 4:
					{
						cCharacterAttrShowConf = list[num2];
						if (((CCharacterAttrShowConf)(cCharacterAttrShowConf)).Numeric != cfg.numeric.ENumericId.None)
						{
							num = 6;
							continue;
						}
						goto IL_0090;
					}
					IL_0090:
					num = 7;
					continue;
				}
				num = 3;
			}
		}

		private RectTransform FindStatDataList(string sectionName)
		{
			int num = 0;
			RectTransform rectTransform = default;
			while (true)
			{
				switch (num)
				{
				default:
					rectTransform = ((PVPSelectCharacterPanelBase)(this)).u_ComStatViewRectTransform;
					if ((UnityEngine.Object)(rectTransform) == (UnityEngine.Object)(null))
					{
						return null;
					}
					break;
				case 1:
					return ((Transform)(rectTransform)).Find((string)("Scroll View/Viewport/Content/" + sectionName + "/DataList")) as RectTransform;
				}
				num = 1;
			}
		}

		[AsyncStateMachine(typeof(<FillAttrStats>d__102))]
		private unsafe ETTask FillAttrStats(List<CCharacterAttrShowConf> confs, PooledUIElementCollection<Item_State> items, RectTransform root, Dictionary<cfg.numeric.ENumericId, FP> values)
		{
			<FillAttrStats>d__102 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.confs = confs;
			obj.items = items;
			obj.root = root;
			obj.values = values;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private static void SetAttrStat(CCharacterAttrShowConf conf, Item_State item, Dictionary<cfg.numeric.ENumericId, FP> values)
		{
			((TMP_Text)(((Item_StateBase)(item)).u_ComStatNameTextMeshProUGUI)).SetText((string)(((CCharacterAttrShowConf)(conf)).Name), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
			values.TryGetValue(((CCharacterAttrShowConf)(conf)).Numeric, out var value);
			((TMP_Text)(((Item_StateBase)(item)).u_ComValueTextMeshProUGUI)).SetText((string)(BattleAPI.GetNumericFinalValueStr((cfg.numeric.ENumericId)((int)((CCharacterAttrShowConf)(conf)).Numeric), (value))), (((byte)(1))) != 0);
		}

		[AsyncStateMachine(typeof(<RefreshResistanceStats>d__104))]
		private unsafe ETTask RefreshResistanceStats(Dictionary<cfg.numeric.ENumericId, FP> ret)
		{
			<RefreshResistanceStats>d__104 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.ret = ret;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void SetResistanceItem(Item_Battle_ResistData data, Item_Battle_Resist item, int idx)
		{
			((Item_Battle_Resist)(item)).SetData((data));
		}
	}
}
