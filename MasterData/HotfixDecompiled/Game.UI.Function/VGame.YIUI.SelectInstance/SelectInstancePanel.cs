namespace VGame.YIUI.SelectInstance
{
	[PanelEvent]
	public sealed class SelectInstancePanel : SelectInstancePanelBase, IYIUIOpen<int>, IYIUIOpen, IYIUIBack
	{
		private enum TabMode
		{
			Cultivate,
			Story
		}

		private enum GuideDisplayPhase
		{
			Inactive,
			Opening,
			Shown
		}

		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<cfg.Cultivation.CCultivationChapter, int> <>9__45_0;

			internal int <OpenSelectInstance>b__45_0(cfg.Cultivation.CCultivationChapter c)
			{
				return ((cfg.Cultivation.CCultivationChapter)(c)).Order;
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass53_0
		{
			public SelectInstancePanel <>4__this;

			public int scriptID;

			internal void <OnEventBtnFastChallengeAction>b__0(bool _)
			{
				((SelectInstancePanel)(<>4__this)).EnterDungeonPrep((scriptID), (((byte)(1))) != 0);
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass54_0
		{
			public SelectInstancePanel <>4__this;

			public int scriptID;

			internal void <OnClickEnterScript>b__0(bool _)
			{
				DungeonNewbieGuide.FireComplete((string)("SelectInstance_enterBtn_click"));
				((SelectInstancePanel)(<>4__this)).EnterScript((scriptID));
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <EnterDungeonPrepAsync>d__107 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public int scriptID;

			public bool isMatchCommission;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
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
							eTTask = ((ETTask)(DungeonPrepFlow.Enter((scriptID), ((isMatchCommission ? ((byte)1) : ((byte)0))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (DungeonGuideFlow)(null), (CommissionAgainLineup)(null)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_0051;
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0051;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0051:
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
		private struct <OnOpen>d__37 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public SelectInstancePanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				SelectInstancePanel selectInstancePanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num == 0) ? 5 : 3);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 6:
							selectInstancePanel._isMainEntry = (byte)(1) != 0;
							selectInstancePanel._noEnergyGuideCheckPending = (byte)(1) != 0;
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_00ca;
						default:
							num2 = ((num != (1)) ? 6 : 0);
							continue;
						case 7:
							((ETTask)(eTTask)).GetResult();
							eTTask = ((ETTask)(((SelectInstancePanel)(selectInstancePanel)).OpenSelectInstance((0)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_00be;
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00be;
						case 5:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00ca;
						case 4:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								flag = (byte)(1) != 0;
								break;
							}
							IL_00ca:
							num2 = 7;
							continue;
							IL_00be:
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
		private struct <OnOpen>d__38 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public SelectInstancePanel <>4__this;

			public int scriptID;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				SelectInstancePanel selectInstancePanel = <>4__this;
				bool flag;
				try
				{
					int num2 = num switch
					{
						1 => 9, 
						0 => 3, 
						2 => 1, 
						_ => 5, 
					};
					ETTask eTTask = default;
					int num5 = default;
					ICultivationScriptDetailData cultivationScriptDetailData = default;
					while (true)
					{
						bool flag2;
						switch (num2)
						{
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0349;
						case 6:
							flag2 = (SelectInstancePanel.IsGrandSlamScript((scriptID)) ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));
							goto IL_0407;
						case 11:
							num2 = ((num5 == 0) ? 10 : 7);
							continue;
						case 10:
							eTTask = ((ETTask)(((SelectInstancePanel)(selectInstancePanel)).OpenSelectInstance((scriptID)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_009c;
						case 8:
							flag2 = ((ICultivationScriptDetailData)(cultivationScriptDetailData)).ScriptStatus == (EnumCultivateScriptStatus)ExprUtility.Multiply((-1691519837), (0));
							goto IL_0407;
						case 0:
							num = (<>1__state = 2);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							selectInstancePanel._isMainEntry = (byte)(0) != 0;
							selectInstancePanel._noEnergyGuideCheckPending = (byte)(0) != 0;
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 14;
								continue;
							}
							goto IL_0349;
						case 2:
							((ETTask)(eTTask)).GetResult();
							cultivationScriptDetailData = ((SelectInstancePanel)(selectInstancePanel)).ResolveScriptDetail((scriptID));
							num2 = ((cultivationScriptDetailData == null) ? 6 : 8);
							continue;
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_009c;
						case 14:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 9:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_03d7;
						case 12:
							num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 7:
							eTTask = ((ETTask)(((SelectInstancePanel)(selectInstancePanel)).OpenSelectInstance((0)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 12;
								continue;
							}
							goto IL_03d7;
						case 4:
						{
							((ETTask)(eTTask)).GetResult();
							string text = Lang.GetText((1500215), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
							int num3 = ExprUtility.Multiply((-1691519837), (0));
							int num4 = 0;
							TraceRt.ViewEnter((165379047));
							UIHelper.ShowTips((string)(text), (TipsMode)(num3), (num4));
							TraceRt.ViewExit();
							flag = (byte)(1) != 0;
							break;
						}
						case 13:
							{
								((ETTask)(eTTask)).GetResult();
								flag = (byte)(1) != 0;
								break;
							}
							IL_03d7:
							num2 = 4;
							continue;
							IL_0349:
							num2 = 2;
							continue;
							IL_0407:
							num5 = (flag2 ? 1 : 0);
							num2 = 11;
							continue;
							IL_009c:
							num2 = 13;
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
		private struct <OpenCommissionSettlement>d__96 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public EnumCommissionStatus state;

			public int scriptID;

			private ScenarioComponent <scenario>5__2;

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
						2 => 4, 
						0 => 3, 
						1 => 12, 
						_ => 10, 
					};
					CommissionSettlementPreviewReward commissionSettlementPreviewReward = default;
					ETTask<CommissionSettlementPreviewReward> eTTask2 = default;
					ETTask<bool> eTTask3 = default;
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 6:
							commissionSettlementPreviewReward = ((ETTask<CommissionSettlementPreviewReward>)(eTTask2)).GetResult();
							num2 = ((commissionSettlementPreviewReward != null) ? 8 : 9);
							continue;
						case 12:
							eTTask2 = (ETTask<CommissionSettlementPreviewReward>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0074;
						case 3:
							eTTask3 = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0223;
						case 8:
							eTTask = ((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<MatchCommissionSettlementPanel, CommissionSettlementPreviewReward>((CommissionSettlementPreviewReward)(commissionSettlementPreviewReward), (EWindowOpenOption)(ExprUtility.Multiply((-1691519837), (0)))))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_007d;
						case 2:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask3;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask3, ref this);
							return;
						case 5:
							eTTask3 = ((ETTask<bool>)(((ScenarioComponent)(<scenario>5__2)).RequestCultivateCommissionClaim((scriptID)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask3)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_0223;
						case 4:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_007d;
						case 13:
							num = (<>1__state = 1);
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
							return;
						default:
							<scenario>5__2 = ((Entity)(YIUIComponent.ClientScene)).ScenarioComp();
							if (state == (EnumCommissionStatus)2)
							{
								num2 = 5;
								continue;
							}
							goto IL_00fc;
						case 1:
							num = (<>1__state = 2);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 0:
							if (!((ETTask<bool>)(eTTask3)).GetResult())
							{
								break;
							}
							goto IL_00fc;
						case 9:
						{
							int num3 = 0;
							int num4 = 0;
							TraceRt.ViewEnter((324657716));
							UIHelper.ShowTips((string)("获取委托结算数据失败"), (TipsMode)(num3), (num4));
							TraceRt.ViewExit();
							break;
						}
						case 7:
							eTTask2 = ((ETTask<CommissionSettlementPreviewReward>)(((ScenarioComponent)(<scenario>5__2)).EnsureCommissionReward((scriptID)))).GetAwaiter();
							if (!((ETTask<CommissionSettlementPreviewReward>)(eTTask2)).IsCompleted)
							{
								num2 = 13;
								continue;
							}
							goto IL_0074;
						case 11:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0223:
							num2 = 0;
							continue;
							IL_00fc:
							num2 = 7;
							continue;
							IL_0074:
							num2 = 6;
							continue;
							IL_007d:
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
					<scenario>5__2 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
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
		private struct <OpenSelectInstance>d__45 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public SelectInstancePanel <>4__this;

			public int scriptID;

			private TabMode <openTab>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				SelectInstancePanel selectInstancePanel = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 15 : 32);
					SelectInstancePanel selectInstancePanel12 = default;
					SelectInstancePanel selectInstancePanel10 = default;
					cfg.Cultivation.CCultivationChapter cCultivationChapter2 = default;
					List<cfg.Cultivation.CCultivationChapter> list3 = default;
					List<cfg.Cultivation.CCultivationChapter> list = default;
					ICultivationScriptDetailData cultivationScriptDetailData = default;
					SelectInstancePanel selectInstancePanel6 = default;
					int num5 = default;
					SelectInstancePanel selectInstancePanel11 = default;
					object curChapter2 = default;
					ETTask eTTask = default;
					SelectInstancePanel selectInstancePanel13 = default;
					int num9 = default;
					SelectInstancePanel selectInstancePanel8 = default;
					SelectInstancePanel selectInstancePanel4 = default;
					cfg.Cultivation.CCultivationChapter cCultivationChapter = default;
					SelectInstancePanel selectInstancePanel3 = default;
					int num8 = default;
					cfg.Cultivation.CCultivationChapter cCultivationChapter3 = default;
					Func<cfg.Cultivation.CCultivationChapter, int> func = default;
					int num4 = default;
					VGameToggle current = default;
					VGameToggle current2 = default;
					while (true)
					{
						SelectInstancePanel selectInstancePanel2;
						int num3;
						SelectInstancePanel selectInstancePanel9;
						int num6;
						List<cfg.Cultivation.CCultivationChapter> list4;
						List<cfg.Cultivation.CCultivationChapter> list2;
						Func<cfg.Cultivation.CCultivationChapter, int> func2;
						int num7;
						SelectInstancePanel selectInstancePanel7;
						object obj;
						switch (num2)
						{
						case 3:
							selectInstancePanel2 = selectInstancePanel12;
							num3 = ExprUtility.Multiply((-1691519837), (0));
							goto IL_07f0;
						case 24:
							selectInstancePanel9 = selectInstancePanel10;
							num6 = ((cfg.Cultivation.CCultivationChapter)(cCultivationChapter2)).StoryScriptID;
							goto IL_0776;
						case 2:
							list4 = list3;
							list2 = list;
							func2 = (<>c.<>9__45_0 = (cfg.Cultivation.CCultivationChapter c) => ((cfg.Cultivation.CCultivationChapter)(c)).Order);
							goto IL_0718;
						case 25:
							cultivationScriptDetailData = ((SelectInstancePanel)(selectInstancePanel6)).ResolveScriptDetail((num5));
							if (<openTab>5__2 != (TabMode)ExprUtility.Xor((-2097817526), (-2097817525)))
							{
								num2 = 11;
							}
							else
							{
								num2 = ((cultivationScriptDetailData != null) ? 30 : 28);
							}
							continue;
						case 0:
						{
							selectInstancePanel11._curChapter = (cfg.Cultivation.CCultivationChapter)curChapter2;
							selectInstancePanel._curTab = (TabMode)ExprUtility.Multiply((-1691519837), (0));
							cfg.Cultivation.CCultivationChapter curChapter4 = selectInstancePanel._curChapter;
							if (curChapter4 == null)
							{
								cCultivationChapter2 = curChapter4;
								selectInstancePanel10 = selectInstancePanel;
								num2 = 13;
							}
							else
							{
								cCultivationChapter2 = curChapter4;
								selectInstancePanel10 = selectInstancePanel;
								num2 = 24;
							}
							continue;
						}
						case 34:
							eTTask = ((ETTask)(((SelectInstancePanel)(selectInstancePanel13)).ViewScriptAsync((num9), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 35;
								continue;
							}
							goto IL_0375;
						case 29:
							if (selectInstancePanel._chapterList.Count <= 0)
							{
								selectInstancePanel8 = selectInstancePanel;
								num2 = 23;
							}
							else
							{
								selectInstancePanel8 = selectInstancePanel;
								num2 = 19;
							}
							continue;
						case 1:
							((YIUILoopScroll<cfg.Cultivation.CCultivationChapter, Item_InstanceCompetition>)(selectInstancePanel._scriptLoop)).ScrollToCellImmediately((selectInstancePanel._curChapterIndex));
							goto IL_04d9;
						case 9:
						{
							SelectInstancePanel selectInstancePanel5 = selectInstancePanel4;
							cfg.Cultivation.CCultivationChapter curChapter = selectInstancePanel._curChapter;
							if (curChapter == null)
							{
								cCultivationChapter = curChapter;
								selectInstancePanel3 = selectInstancePanel5;
								num2 = 6;
							}
							else
							{
								cCultivationChapter = curChapter;
								selectInstancePanel3 = selectInstancePanel5;
								num2 = 26;
							}
							continue;
						}
						case 26:
							selectInstancePanel2 = selectInstancePanel3;
							num3 = ((cfg.Cultivation.CCultivationChapter)(cCultivationChapter)).CultivationScriptID;
							goto IL_07f0;
						case 17:
							num2 = ((((cfg.Cultivation.CCultivationChapter)(selectInstancePanel._chapterList[num8])).StoryScriptID == scriptID) ? 10 : 4);
							continue;
						case 21:
							selectInstancePanel._curChapterIndex = num8;
							<openTab>5__2 = (TabMode)(0);
							goto IL_00d3;
						case 8:
							num8 = ExprUtility.Multiply((-1691519837), (0));
							goto IL_048c;
						case 20:
							((SelectInstancePanel)(selectInstancePanel)).OpenGrandSlam((scriptID));
							break;
						case 5:
							num2 = ((((cfg.Cultivation.CCultivationChapter)(selectInstancePanel._chapterList[num8])).CultivationScriptID == scriptID) ? 21 : 17);
							continue;
						case 12:
						{
							SelectInstancePanel selectInstancePanel14 = selectInstancePanel4;
							cfg.Cultivation.CCultivationChapter curChapter3 = selectInstancePanel._curChapter;
							if (curChapter3 == null)
							{
								cCultivationChapter3 = curChapter3;
								selectInstancePanel12 = selectInstancePanel14;
								num2 = 3;
							}
							else
							{
								cCultivationChapter3 = curChapter3;
								selectInstancePanel12 = selectInstancePanel14;
								num2 = 14;
							}
							continue;
						}
						case 13:
							selectInstancePanel9 = selectInstancePanel10;
							num6 = 0;
							goto IL_0776;
						case 30:
							num7 = (((uint)((ICultivationScriptDetailData)(cultivationScriptDetailData)).ScriptStatus > (uint)(0)) ? 1 : 0);
							goto IL_0786;
						case 18:
							if (num8 >= selectInstancePanel._chapterList.Count)
							{
								goto IL_00d3;
							}
							num2 = 5;
							continue;
						case 32:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0375;
						case 10:
							selectInstancePanel._curChapterIndex = num8;
							<openTab>5__2 = (TabMode)(1);
							goto IL_00d3;
						case 4:
							num8 += 1;
							goto IL_048c;
						case 6:
							selectInstancePanel2 = selectInstancePanel3;
							num3 = 0;
							goto IL_07f0;
						case 11:
							num7 = ExprUtility.Multiply((-1691519837), (0));
							goto IL_0786;
						case 35:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 16:
							selectInstancePanel._curChapterIndex = ((SelectInstancePanel)(selectInstancePanel)).FindLatestChallengeableChapterIndex();
							goto IL_00d3;
						case 14:
							selectInstancePanel2 = selectInstancePanel12;
							num3 = ((cfg.Cultivation.CCultivationChapter)(cCultivationChapter3)).StoryScriptID;
							goto IL_07f0;
						case 27:
							list3.AddRange(((IEnumerable<cfg.Cultivation.CCultivationChapter>)(list)).OrderBy((Func<cfg.Cultivation.CCultivationChapter, int>)(func)));
							selectInstancePanel._curChapterIndex = 0;
							<openTab>5__2 = (TabMode)ExprUtility.Multiply((-1691519837), (0));
							num2 = ((scriptID <= 0) ? 16 : 8);
							continue;
						case 19:
							selectInstancePanel7 = selectInstancePanel8;
							obj = selectInstancePanel._chapterList[selectInstancePanel._curChapterIndex];
							goto IL_0746;
						default:
							selectInstancePanel._guideDisplayPhase = (GuideDisplayPhase)(0);
							selectInstancePanel._selectionReady = (byte)(0) != 0;
							num2 = ((!SelectInstancePanel.IsGrandSlamScript((scriptID))) ? 31 : 20);
							continue;
						case 28:
							num7 = 1;
							goto IL_0786;
						case 31:
							selectInstancePanel._grandSlamScriptID = 0;
							selectInstancePanel._chapterList.Clear();
							list4 = selectInstancePanel._chapterList;
							list2 = ((cfg.Cultivation.TbCultivationChapter)(((Tables)(CfgManager.tables)).TbCultivationChapter)).DataList;
							func2 = <>c.<>9__45_0;
							if (func2 == null)
							{
								func = func2;
								list = list2;
								list3 = list4;
								num2 = 2;
								continue;
							}
							goto IL_0718;
						case 23:
							selectInstancePanel7 = selectInstancePanel8;
							obj = null;
							goto IL_0746;
						case 22:
						{
							bool flag = (byte)num4 != 0;
							((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30147), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)(0))) != 0, (GameObject)(null), (-1));
							((SelectInstancePanel)(selectInstancePanel)).ApplyBackgroundImmediate((UIAnimationAdapter)(((SelectInstancePanel)(selectInstancePanel)).ResolveChapterBackground((cfg.Cultivation.CCultivationChapter)(selectInstancePanel._curChapter))), ((flag ? ((byte)1) : ((byte)0))) != 0);
							if (<openTab>5__2 != (TabMode)(1))
							{
								selectInstancePanel4 = selectInstancePanel;
								num2 = 9;
							}
							else
							{
								selectInstancePanel4 = selectInstancePanel;
								num2 = 12;
							}
							continue;
						}
						case 7:
							((ETTask)(eTTask)).GetResult();
							((SelectInstancePanel)(selectInstancePanel)).RefreshTabState();
							selectInstancePanel._scriptAnimReplay = (byte)(1) != 0;
							((YIUILoopScroll<cfg.Cultivation.CCultivationChapter, Item_InstanceCompetition>)(selectInstancePanel._scriptLoop)).SetDataRefresh((IList<cfg.Cultivation.CCultivationChapter>)(selectInstancePanel._chapterList));
							selectInstancePanel._scriptAnimReplay = (byte)(0) != 0;
							if (selectInstancePanel._curChapterIndex > 0)
							{
								num2 = 1;
								continue;
							}
							goto IL_04d9;
						case 33:
							{
								List<VGameToggle>.Enumerator enumerator = ((VGameToggleGroup)(((SelectInstancePanelBase)(selectInstancePanel)).u_ComVGameToggleGruopVGameToggleGroup)).VGameToggles.GetEnumerator();
								try
								{
									while (true)
									{
										IL_0850:
										num2 = 1;
										while (true)
										{
											switch (num2)
											{
											case 1:
												if (!enumerator.MoveNext())
												{
													goto end_IL_0825;
												}
												num2 = 0;
												continue;
											default:
												current = enumerator.Current;
												if ((UnityEngine.Object)(current) != (UnityEngine.Object)(null))
												{
													num2 = 2;
													continue;
												}
												break;
											case 2:
												((VGameToggle)(current)).SuppressNextAnimOnce();
												break;
											}
											goto IL_0850;
											continue;
											end_IL_0825:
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
											if (num < 0)
											{
												goto IL_08b4;
											}
											break;
										case 0:
											((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
											break;
										}
										break;
										IL_08b4:
										num2 = 0;
									}
								}
								switch (0)
								{
								default:
									((SelectInstancePanel)(selectInstancePanel)).SyncToggleGroup();
									enumerator = ((VGameToggleGroup)(((SelectInstancePanelBase)(selectInstancePanel)).u_ComVGameToggleGruopVGameToggleGroup)).VGameToggles.GetEnumerator();
									try
									{
										while (true)
										{
											IL_097d:
											num2 = 1;
											while (true)
											{
												switch (num2)
												{
												case 0:
													((VGameToggle)(current2)).RefreshSelectLookSilently();
													break;
												case 1:
													if (enumerator.MoveNext())
													{
														num2 = 2;
														continue;
													}
													goto end_IL_0923;
												default:
													current2 = enumerator.Current;
													if ((UnityEngine.Object)(current2) != (UnityEngine.Object)(null))
													{
														num2 = 0;
														continue;
													}
													break;
												}
												goto IL_097d;
												continue;
												end_IL_0923:
												break;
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
									num2 = 0;
									while (true)
									{
										switch (num2)
										{
										default:
											((SelectInstancePanel)(selectInstancePanel)).RefreshScriptDetail();
											((SelectInstancePanel)(selectInstancePanel)).RefreshFastChallengeState();
											if (<openTab>5__2 == (TabMode)ExprUtility.Xor((-2097817526), (-2097817525)))
											{
												goto IL_09ec;
											}
											break;
										case 1:
											selectInstancePanel._suppressBgSwitchAnim = (byte)(1) != 0;
											try
											{
												switch (0)
												{
												default:
													((VGameToggleGroup)(((SelectInstancePanelBase)(selectInstancePanel)).u_ComVGameToggleGruopVGameToggleGroup)).SetSelectedIndex((ExprUtility.Xor((-2097817526), (-2097817525))));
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
														if (num < 0)
														{
															goto IL_0ab6;
														}
														break;
													case 0:
														selectInstancePanel._suppressBgSwitchAnim = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
														break;
													}
													break;
													IL_0ab6:
													num2 = 0;
												}
											}
											break;
										}
										break;
										IL_09ec:
										num2 = 1;
									}
									switch (0)
									{
									default:
										selectInstancePanel._selectionReady = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
										((SelectInstancePanel)(selectInstancePanel)).TryTriggerOpenGuides();
										break;
									}
									break;
								}
								break;
							}
							IL_0718:
							func = func2;
							list = list2;
							list3 = list4;
							num2 = 27;
							continue;
							IL_04d9:
							num2 = 33;
							continue;
							IL_0746:
							curChapter2 = obj;
							selectInstancePanel11 = selectInstancePanel7;
							num2 = 0;
							continue;
							IL_07f0:
							num9 = num3;
							selectInstancePanel13 = selectInstancePanel2;
							num2 = 34;
							continue;
							IL_0786:
							num4 = num7;
							num2 = 22;
							continue;
							IL_0776:
							num5 = num6;
							selectInstancePanel6 = selectInstancePanel9;
							num2 = 25;
							continue;
							IL_0375:
							num2 = 7;
							continue;
							IL_048c:
							num2 = 18;
							continue;
							IL_00d3:
							num2 = 29;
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
		private struct <PlayAllAnimByEvent>d__77 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public SelectInstancePanel <>4__this;

			public UIAnimationAdapter.UIAnimEvent animEvent;

			public int addParentFrame;

			private UIAnimationAdapter <bg>5__2;

			private int <version>5__3;

			private VGame.Core.Pool.PooledObject<List<ETTask>> <_>5__4;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				SelectInstancePanel selectInstancePanel = <>4__this;
				try
				{
					int num3 = default;
					List<ETTask> list = default;
					if (num != 0)
					{
						int num2 = 4;
						while (true)
						{
							switch (num2)
							{
							case 1:
								break;
							default:
								<bg>5__2 = selectInstancePanel._curBg;
								if ((UnityEngine.Object)(<bg>5__2) != (UnityEngine.Object)(null))
								{
									num2 = 0;
									continue;
								}
								goto IL_005d;
							case 3:
								((SelectInstancePanel)(selectInstancePanel)).ApplyBackgroundImmediate((UIAnimationAdapter)(<bg>5__2), ((selectInstancePanel._curBgStory ? ((byte)1) : ((byte)0))) != 0);
								goto IL_005d;
							case 0:
								if (((GameObject)(((UnityEngine.Component)(<bg>5__2)).gameObject)).activeSelf)
								{
									num2 = 2;
									continue;
								}
								goto IL_012a;
							case 2:
								{
									if (animEvent != (UIAnimationAdapter.UIAnimEvent)(1))
									{
										goto IL_005d;
									}
									goto IL_012a;
								}
								IL_005d:
								num2 = 1;
								continue;
								IL_012a:
								num2 = 3;
								continue;
							}
							break;
						}
						<version>5__3 = selectInstancePanel._bgVersion;
						num3 = ((UIAnimationAdapter)(selectInstancePanel.uIAnimationAdapter)).GetPlayDelayFrame((UIAnimationAdapter.UIAnimEvent)((int)animEvent), (addParentFrame));
						<_>5__4 = VGame.Core.Pool.ListPool<ETTask>.Get(out list);
					}
					try
					{
						int num2;
						if (num != 0)
						{
							num2 = 1;
							while (true)
							{
								switch (num2)
								{
								default:
									list.Add(((UIBase)(selectInstancePanel)).PlayByAnimEvent((UIAnimationAdapter.UIAnimEvent)((int)animEvent), (addParentFrame)));
									list.Add(((UIAnimationAdapter)(((SelectInstancePanelBase)(selectInstancePanel)).u_ComItem_CommonLockUIAnimationAdapter)).PlayByAnimEvent((UIAnimationAdapter.UIAnimEvent)((int)animEvent), (num3)));
									if ((UnityEngine.Object)(<bg>5__2) != (UnityEngine.Object)(null))
									{
										num2 = 0;
										continue;
									}
									goto IL_0164;
								case 0:
									list.Add(((UIAnimationAdapter)(<bg>5__2)).PlayByAnimEvent((UIAnimationAdapter.UIAnimEvent)((int)animEvent), (num3)));
									goto IL_0164;
								case 2:
									break;
									IL_0164:
									num2 = 2;
									continue;
								}
								break;
							}
							IEnumerator<UIBase> enumerator = ((YIUISerializedRefDictionary<string, UIBase>)(((UIBase)(selectInstancePanel)).CDETable.AllChildUIBase)).Values.GetEnumerator();
							try
							{
								while (true)
								{
									IL_025c:
									num2 = 1;
									while (true)
									{
										switch (num2)
										{
										case 1:
											if (enumerator.MoveNext())
											{
												num2 = 0;
												continue;
											}
											goto end_IL_0227;
										}
										UIBase current = enumerator.Current;
										list.Add(((UIBase)(current)).PlayAllAnimEvent((UIAnimationAdapter.UIAnimEvent)((int)animEvent), (num3)));
										goto IL_025c;
										continue;
										end_IL_0227:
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
							num2 = 5;
						}
						else
						{
							num2 = 1;
						}
						ETTask eTTask = default;
						while (true)
						{
							switch (num2)
							{
							case 6:
								if (<version>5__3 == selectInstancePanel._bgVersion)
								{
									num2 = 2;
									continue;
								}
								break;
							case 0:
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							default:
								eTTask = ((ETTask)(ETTaskHelper.WaitAll((List<ETTask>)(list)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 0;
									continue;
								}
								goto IL_03c1;
							case 3:
								if ((UnityEngine.Object)(<bg>5__2) != (UnityEngine.Object)(null))
								{
									num2 = 6;
									continue;
								}
								break;
							case 1:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_03c1;
							case 4:
								((ETTask)(eTTask)).GetResult();
								if (animEvent == (UIAnimationAdapter.UIAnimEvent)(1))
								{
									num2 = 3;
									continue;
								}
								break;
							case 2:
								{
									((GameObject)(((UnityEngine.Component)(<bg>5__2)).gameObject)).SetActive((((byte)(0))) != 0);
									break;
								}
								IL_03c1:
								num2 = 4;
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
								((IDisposable)<_>5__4/*cast due to constrained. prefix*/).Dispose();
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
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
					<bg>5__2 = null;
					<_>5__4 = default;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<bg>5__2 = null;
				<_>5__4 = default;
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
		private struct <SwitchBackgroundForChapter>d__76 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public SelectInstancePanel <>4__this;

			public cfg.Cultivation.CCultivationChapter chapter;

			private UIAnimationAdapter <target>5__2;

			private int <version>5__3;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				SelectInstancePanel selectInstancePanel = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 11 : 7);
					ETTask eTTask = default;
					UIAnimationAdapter curBg = default;
					while (true)
					{
						switch (num2)
						{
						case 4:
							if (!selectInstancePanel._curBgStory)
							{
								break;
							}
							num2 = 5;
							continue;
						case 5:
							eTTask = ((ETTask)(((SelectInstancePanel)(selectInstancePanel)).SwitchBackgroundMode((((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 13;
								continue;
							}
							goto IL_0212;
						case 2:
							<version>5__3 = (selectInstancePanel._bgVersion = ExprUtility.Add((selectInstancePanel._bgVersion), (ExprUtility.Xor((-2097817526), (-2097817525)))));
							curBg = selectInstancePanel._curBg;
							selectInstancePanel._curBg = <target>5__2;
							selectInstancePanel._curBgStory = (byte)(0) != 0;
							if ((UnityEngine.Object)(curBg) != (UnityEngine.Object)(null))
							{
								num2 = 8;
								continue;
							}
							goto IL_034e;
						case 6:
							((ETTask)(eTTask)).GetResult();
							if (<version>5__3 != selectInstancePanel._bgVersion)
							{
								break;
							}
							goto IL_034e;
						case 1:
							eTTask = ((ETTask)(((UIAnimationAdapter)(curBg)).PlayByCustomAnimEvent((string)("Background_Hide")))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 9;
								continue;
							}
							goto IL_029a;
						case 9:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 8:
							if (((GameObject)(((UnityEngine.Component)(curBg)).gameObject)).activeSelf)
							{
								num2 = 1;
								continue;
							}
							goto IL_034e;
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_029a;
						case 13:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 10:
							((ETTask)(eTTask)).GetResult();
							break;
						case 11:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0212;
						default:
							num2 = ((num != (1)) ? 3 : 0);
							continue;
						case 3:
							<target>5__2 = ((SelectInstancePanel)(selectInstancePanel)).ResolveChapterBackground((cfg.Cultivation.CCultivationChapter)(chapter));
							num2 = ((!(UnityEngine.Object)(<target>5__2) == (UnityEngine.Object)(selectInstancePanel._curBg)) ? 2 : 4);
							continue;
						case 12:
							{
								((SelectInstancePanel)(selectInstancePanel)).ApplyBackgroundImmediate((UIAnimationAdapter)(<target>5__2), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
								((ETTask)(((UIAnimationAdapter)(<target>5__2)).PlayByAnimEvent((UIAnimationAdapter.UIAnimEvent)(0), (0)))).Coroutine();
								break;
							}
							IL_0212:
							num2 = 10;
							continue;
							IL_034e:
							num2 = 12;
							continue;
							IL_029a:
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
					<target>5__2 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<target>5__2 = null;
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
		private struct <SwitchBackgroundMode>d__75 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public SelectInstancePanel <>4__this;

			public bool toStory;

			private UIAnimationAdapter <bg>5__2;

			private int <version>5__3;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				SelectInstancePanel selectInstancePanel = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 11 : 8);
					ETTask eTTask = default;
					ETTask eTTask2 = default;
					SelectInstancePanel selectInstancePanel4 = default;
					UIAnimationAdapter uIAnimationAdapter7 = default;
					int num6 = default;
					int num7 = default;
					UIAnimationAdapter uIAnimationAdapter4 = default;
					UIAnimationAssistant uIAnimationAssistant = default;
					SelectInstancePanel selectInstancePanel2 = default;
					UIAnimationAdapter uIAnimationAdapter2 = default;
					int num3 = default;
					UIAnimationAdapter uIAnimationAdapter5 = default;
					object obj = default;
					while (true)
					{
						UIAnimationAdapter uIAnimationAdapter3;
						string text;
						SelectInstancePanel selectInstancePanel3;
						UIAnimationAdapter uIAnimationAdapter6;
						int num4;
						int num5;
						switch (num2)
						{
						case 0:
							eTTask = ((ETTask)(eTTask2)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 10;
								continue;
							}
							goto IL_0177;
						case 13:
							if (!((GameObject)(((UnityEngine.Component)(<bg>5__2)).gameObject)).activeSelf)
							{
								goto end_IL_0037;
							}
							num2 = 12;
							continue;
						case 1:
							((SelectInstancePanel)(selectInstancePanel4)).SetImgR((UIAnimationAdapter)(uIAnimationAdapter7), (((byte)num6)) != 0, (num7));
							goto end_IL_0037;
						case 4:
							uIAnimationAdapter3 = uIAnimationAdapter4;
							text = "UI_SelectInstancePanel_BG_L_Switch";
							goto IL_03d4;
						case 6:
							if (!((GameObject)(((UnityEngine.Component)(uIAnimationAssistant)).gameObject)).activeSelf)
							{
								num2 = 15;
								continue;
							}
							goto IL_02a6;
						case 5:
							selectInstancePanel3 = selectInstancePanel2;
							uIAnimationAdapter6 = uIAnimationAdapter2;
							num4 = num3;
							num5 = 63;
							break;
						case 9:
						{
							UIAnimationAdapter uIAnimationAdapter8 = <bg>5__2;
							if (!toStory)
							{
								uIAnimationAdapter4 = uIAnimationAdapter8;
								num2 = 4;
							}
							else
							{
								uIAnimationAdapter4 = uIAnimationAdapter8;
								num2 = 16;
							}
							continue;
						}
						case 11:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0177;
						case 16:
							uIAnimationAdapter3 = uIAnimationAdapter4;
							text = "UI_SelectInstancePanel_BG_R_Switch";
							goto IL_03d4;
						case 15:
							eTTask2 = ((UIAnimationAdapter)(<bg>5__2)).Play((string)(BgTransitionClips[ExprUtility.Multiply((-1691519837), (0))]), (((byte)(1))) != 0, (0), (((byte)(1))) != 0, (ExprUtility.Multiply((-1691519837), (0))), (ETCancellationToken)(null), (1913848805), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
							((SelectInstancePanel)(selectInstancePanel)).SetImgR((UIAnimationAdapter)(<bg>5__2), (((byte)(1))) != 0, (0));
							goto IL_0388;
						case 12:
							<version>5__3 = (selectInstancePanel._bgVersion += ExprUtility.Xor((-2097817526), (-2097817525)));
							if (toStory)
							{
								num2 = 6;
								continue;
							}
							goto IL_02a6;
						case 2:
							((ETTask)(eTTask)).GetResult();
							if (<version>5__3 == selectInstancePanel._bgVersion)
							{
								num2 = 7;
								continue;
							}
							goto end_IL_0037;
						case 14:
							selectInstancePanel3 = selectInstancePanel2;
							uIAnimationAdapter6 = uIAnimationAdapter2;
							num4 = num3;
							num5 = 0;
							break;
						case 3:
							eTTask2 = ((UIAnimationAdapter)(uIAnimationAdapter5)).PlayByCustomAnimEvent((string)(obj));
							goto IL_0388;
						case 7:
						{
							UIAnimationAdapter uIAnimationAdapter = <bg>5__2;
							bool flag = toStory;
							if (!toStory)
							{
								num3 = (flag ? 1 : 0);
								uIAnimationAdapter2 = uIAnimationAdapter;
								selectInstancePanel2 = selectInstancePanel;
								num2 = 14;
							}
							else
							{
								num3 = (flag ? 1 : 0);
								uIAnimationAdapter2 = uIAnimationAdapter;
								selectInstancePanel2 = selectInstancePanel;
								num2 = 5;
							}
							continue;
						}
						case 10:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							{
								<bg>5__2 = selectInstancePanel._curBg;
								selectInstancePanel._curBgStory = toStory;
								uIAnimationAssistant = ((SelectInstancePanel)(selectInstancePanel)).GetImgR((UIAnimationAdapter)(<bg>5__2));
								if ((UnityEngine.Object)(uIAnimationAssistant) == (UnityEngine.Object)(null))
								{
									goto end_IL_0037;
								}
								num2 = 13;
								continue;
							}
							IL_02a6:
							num2 = 9;
							continue;
							IL_03d4:
							obj = text;
							uIAnimationAdapter5 = uIAnimationAdapter3;
							num2 = 3;
							continue;
							IL_0388:
							num2 = 0;
							continue;
							IL_0177:
							num2 = 2;
							continue;
						}
						num7 = num5;
						num6 = num4;
						uIAnimationAdapter7 = uIAnimationAdapter6;
						selectInstancePanel4 = selectInstancePanel3;
						num2 = 1;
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
					<bg>5__2 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<bg>5__2 = null;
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
		private struct <UnlockGrandSlamAsync>d__49 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public SelectInstancePanel <>4__this;

			public int scriptID;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				SelectInstancePanel selectInstancePanel = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 1 : 0);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 5:
							((SelectInstancePanel)(selectInstancePanel)).RefreshScriptDetail();
							goto end_IL_0037;
						default:
							eTTask = ((ETTask)(((SelectInstancePanel)(selectInstancePanel)).ViewScriptAsync((scriptID), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							break;
						case 2:
							if (selectInstancePanel._grandSlamScriptID == scriptID)
							{
								num2 = 5;
								continue;
							}
							goto end_IL_0037;
						case 4:
							((ETTask)(eTTask)).GetResult();
							if (((SelectInstancePanel)(selectInstancePanel)).IsGrandSlam)
							{
								num2 = 2;
								continue;
							}
							goto end_IL_0037;
						case 3:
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <ViewScriptAsync>d__44 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public int scriptID;

			public SelectInstancePanel <>4__this;

			public bool refreshUI;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				SelectInstancePanel selectInstancePanel = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 8 : 1);
					YIUILoopScroll<cfg.Cultivation.CCultivationChapter, Item_InstanceCompetition> yIUILoopScroll = default;
					ETTask<bool> eTTask = default;
					ICultivationScriptDetailData cultivationScriptDetailData = default;
					Scene scene = default;
					ScenarioComponent scenarioComponent2 = default;
					while (true)
					{
						switch (num2)
						{
						default:
							if (scriptID <= 0)
							{
								break;
							}
							num2 = 10;
							continue;
						case 15:
							Log.LogError((string)("[SelectInstance] 剧本解锁失败 scriptID={0}"), (scriptID));
							goto IL_02b5;
						case 12:
						{
							((SelectInstancePanel)(selectInstancePanel)).RefreshTabState();
							((SelectInstancePanel)(selectInstancePanel)).RefreshScriptDetail();
							((SelectInstancePanel)(selectInstancePanel)).RefreshFastChallengeState();
							YIUILoopScroll<cfg.Cultivation.CCultivationChapter, Item_InstanceCompetition> scriptLoop = selectInstancePanel._scriptLoop;
							if (scriptLoop == null)
							{
								yIUILoopScroll = scriptLoop;
								num2 = 2;
							}
							else
							{
								yIUILoopScroll = scriptLoop;
								num2 = 6;
							}
							continue;
						}
						case 9:
							if (refreshUI)
							{
								num2 = 12;
								continue;
							}
							break;
						case 0:
							if (!((ETTask<bool>)(eTTask)).GetResult())
							{
								num2 = 15;
								continue;
							}
							goto IL_02b5;
						case 13:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 8:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0242;
						case 5:
							eTTask = ((ETTask<bool>)(((ScenarioComponent)(((Entity)(YIUIComponent.ClientScene)).ScenarioComp())).RequestCultivateScriptUnlock((scriptID)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 13;
								continue;
							}
							goto IL_0242;
						case 10:
							cultivationScriptDetailData = ((SelectInstancePanel)(selectInstancePanel)).ResolveScriptDetail((scriptID));
							if (cultivationScriptDetailData != null)
							{
								num2 = 7;
								continue;
							}
							goto IL_02b5;
						case 6:
							((YIUILoopScroll<cfg.Cultivation.CCultivationChapter, Item_InstanceCompetition>)(yIUILoopScroll)).RefreshCells();
							break;
						case 14:
						{
							Scene clientScene = YIUIComponent.ClientScene;
							if (clientScene == null)
							{
								scene = clientScene;
								num2 = 4;
							}
							else
							{
								scene = clientScene;
								num2 = 16;
							}
							continue;
						}
						case 3:
						case 4:
							num2 = 9;
							continue;
						case 7:
							if (((ICultivationScriptDetailData)(cultivationScriptDetailData)).ScriptStatus == (EnumCultivateScriptStatus)(1))
							{
								num2 = 5;
								continue;
							}
							goto IL_02b5;
						case 2:
							break;
						case 11:
						{
							ScenarioComponent scenarioComponent3 = scenarioComponent2;
							int[] array = new int[1];
							array[0] = scriptID;
							((ScenarioComponent)(scenarioComponent3)).ClearNewScriptRedPoint((array));
							goto case 3;
						}
						case 16:
							{
								ScenarioComponent scenarioComponent = ((Entity)(scene)).ScenarioComp();
								if (scenarioComponent == null)
								{
									scenarioComponent2 = scenarioComponent;
									num2 = 3;
								}
								else
								{
									scenarioComponent2 = scenarioComponent;
									num2 = 11;
								}
								continue;
							}
							IL_02b5:
							num2 = 14;
							continue;
							IL_0242:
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

		private TabMode _curTab;

		private bool _syncingTab;

		private bool _suppressBgSwitchAnim;

		private readonly List<cfg.Cultivation.CCultivationChapter> _chapterList = new List<cfg.Cultivation.CCultivationChapter>();

		private int _curChapterIndex;

		private cfg.Cultivation.CCultivationChapter _curChapter;

		private ICultivationScriptDetailData _curScript;

		private int _grandSlamScriptID;

		private const int Play_ui_system_virtualroad_enter = 30147;

		private YIUILoopScroll<cfg.Cultivation.CCultivationChapter, Item_InstanceCompetition> _scriptLoop;

		private YIUILoopScroll<CScriptRewardPreview, Item_InstanceReward> _rewardLoop;

		private bool _scriptAnimReplay;

		private bool _backFromPanel;

		private bool _isMainEntry;

		private bool _noEnergyGuideCheckPending;

		private GuideDisplayPhase _guideDisplayPhase;

		private bool _selectionReady;

		private bool _commissionGuidePublished;

		private const string BgEvtToGirlGroup = "UI_SelectInstancePanel_BG_R_Switch";

		private const string BgEvtToCultivate = "UI_SelectInstancePanel_BG_L_Switch";

		private const string BgEvtRegionExit = "Background_Hide";

		private const int ImgRLastFrame = 63;

		private UIAnimationAdapter _curBg;

		private bool _curBgStory;

		private int _bgVersion;

		private static readonly string[] BgTransitionClips;

		private const int CommissionArrangeTextID = 300768;

		private const int CommissionRunningTextID = 300769;

		private const int CommissionClaimTextID = 300770;

		private const int CommissionLockTextID = 300771;

		private bool IsGrandSlam => _grandSlamScriptID > 0;

		private int CurScriptID
		{
			get
			{
				int num = 3;
				ICultivationScriptDetailData cultivationScriptDetailData = default;
				while (true)
				{
					switch (num)
					{
					default:
						num = ((!((SelectInstancePanel)(this)).IsGrandSlam) ? 0 : 1);
						break;
					case 2:
						return 0;
					case 4:
						return ((ICultivationScriptDetailData)(cultivationScriptDetailData)).ScriptID;
					case 0:
					{
						ICultivationScriptDetailData curScript = _curScript;
						if (curScript == null)
						{
							cultivationScriptDetailData = curScript;
							num = 2;
						}
						else
						{
							cultivationScriptDetailData = curScript;
							num = 4;
						}
						break;
					}
					case 1:
						return _grandSlamScriptID;
					}
				}
			}
		}

		private ICultivationScriptDetailData CurrentScriptDetail
		{
			get
			{
				int num = 4;
				int num3 = default;
				while (true)
				{
					int num4;
					switch (num)
					{
					case 3:
						num4 = ((cfg.Cultivation.CCultivationChapter)(_curChapter)).StoryScriptID;
						goto IL_007c;
					case 0:
						num4 = ((cfg.Cultivation.CCultivationChapter)(_curChapter)).CultivationScriptID;
						goto IL_007c;
					case 1:
						num = ((_curTab != TabMode.Cultivate) ? 3 : 0);
						continue;
					case 2:
						{
							int num2 = num3;
							return ((SelectInstancePanel)(this)).ResolveScriptDetail((num2));
						}
						IL_007c:
						num3 = num4;
						num = 2;
						continue;
					}
					if (_curChapter != null)
					{
						num = 1;
						continue;
					}
					return null;
				}
			}
		}

		public void DoBackAdd(PanelInfo info)
		{
			_backFromPanel = (byte)(1) != 0;
			_noEnergyGuideCheckPending = (byte)(0) != 0;
		}

		public void DoBackClose(PanelInfo info)
		{
		}

		public void DoBackHome(PanelInfo info)
		{
		}

		private void ReplayScriptItemAnim()
		{
			int num = 1;
			int num2 = default;
			Item_InstanceCompetition item_InstanceCompetition = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (_scriptLoop == null)
					{
						return;
					}
					num = 4;
					break;
				case 4:
					num2 = ((YIUILoopScroll<cfg.Cultivation.CCultivationChapter, Item_InstanceCompetition>)(_scriptLoop)).ItemStart;
					goto IL_0058;
				case 0:
				{
					Item_InstanceCompetition item_InstanceCompetition2 = ((YIUILoopScroll<cfg.Cultivation.CCultivationChapter, Item_InstanceCompetition>)(_scriptLoop)).GetItemByIndex((num2), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					if (item_InstanceCompetition2 == null)
					{
						item_InstanceCompetition = item_InstanceCompetition2;
						num = 2;
					}
					else
					{
						item_InstanceCompetition = item_InstanceCompetition2;
						num = 3;
					}
					break;
				}
				case 2:
					num = 5;
					break;
				case 6:
					if (num2 < ((YIUILoopScroll<cfg.Cultivation.CCultivationChapter, Item_InstanceCompetition>)(_scriptLoop)).ItemEnd)
					{
						num = 0;
						break;
					}
					return;
				case 5:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0058;
				case 3:
					{
						((Item_InstanceCompetition)(item_InstanceCompetition)).ReplaySelectAnimation();
						goto case 2;
					}
					IL_0058:
					num = 6;
					break;
				}
			}
		}

		protected override void Initialize()
		{
			int num = 2;
			List<VGameToggle> list = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					list[num2].btnAudioId = 30014;
					num2 += 1;
					goto IL_01aa;
				default:
					((Panel_Back)(((SelectInstancePanelBase)(this)).u_UIPanel_Back)).SetClickBack((System.Action)(new System.Action(OnClickBack)));
					((Btn_Common_Big)(((SelectInstancePanelBase)(this)).u_UIBtn_Common_Big)).SetBtnName((string)("出发"));
					((Btn_Common_Big)(((SelectInstancePanelBase)(this)).u_UIBtn_Common_Big)).SetBtnAction((UnityAction)(new UnityAction(OnClickEnterScript)));
					((SelectInstancePanelBase)(this)).u_ComBtn_CheckUIButton.btnAudioId = 30014;
					((SelectInstancePanelBase)(this)).u_ComBtn_ReviewUIButton.btnAudioId = ExprUtility.Multiply((1966246577), (1069259934));
					((SelectInstancePanelBase)(this)).u_ComBtn_SurveyUIButton.btnAudioId = 30014;
					((SelectInstancePanelBase)(this)).u_ComBtn_FastUIButton.btnAudioId = 9999;
					((Btn_Common_Big)(((SelectInstancePanelBase)(this)).u_UIBtn_Common_Big)).SetBtnAudio((30014));
					((VGameToggleGroup)(((SelectInstancePanelBase)(this)).u_ComVGameToggleGruopVGameToggleGroup)).OnSelectionChanged((Action<int>)(new Action<int>(OnSwitchInstanceTab)));
					((VGameToggleGroup)(((SelectInstancePanelBase)(this)).u_ComVGameToggleGruopVGameToggleGroup)).SetBeforeSelectChanged((Func<int, bool>)(new Func<int, bool>(OnBeforeSelectTab)));
					list = ((VGameToggleGroup)(((SelectInstancePanelBase)(this)).u_ComVGameToggleGruopVGameToggleGroup)).VGameToggles;
					num2 = 0;
					goto IL_01aa;
				case 1:
					num = ((num2 < list.Count) ? 0 : 3);
					break;
				case 3:
					{
						_scriptLoop = new YIUILoopScroll<cfg.Cultivation.CCultivationChapter, Item_InstanceCompetition>(((SelectInstancePanelBase)(this)).u_ComScriptHorizontalScrollRect, RenderScriptItem);
						((YIUILoopScroll<cfg.Cultivation.CCultivationChapter, Item_InstanceCompetition>)(_scriptLoop)).SetOnClickInfo((string)("u_EventClick"), (YIUILoopScroll<cfg.Cultivation.CCultivationChapter, Item_InstanceCompetition>.OnClickItemEvent)(new YIUILoopScroll<cfg.Cultivation.CCultivationChapter, Item_InstanceCompetition>.OnClickItemEvent(OnScriptItemClick)));
						_rewardLoop = new YIUILoopScroll<CScriptRewardPreview, Item_InstanceReward>(((SelectInstancePanelBase)(this)).u_ComRewardLoopHorizontalScrollRect, RenderRewardItem);
						((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_InquiryRewardReceived>)(new Action<Evt_InquiryRewardReceived>(OnInquiryRewardReceived)), (((byte)(0))) != 0);
						((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).RegisterEvent<Evt_CommissionClaimableChanged>((System.Action)(new System.Action(OnCommissionClaimableChanged)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
						return;
					}
					IL_01aa:
					num = 1;
					break;
				}
			}
		}

		protected override void Start()
		{
		}

		protected override void OnEnable()
		{
			int num = 10;
			Scene scene = default;
			RedPointComponent redPointComponent2 = default;
			YIUILoopScroll<cfg.Cultivation.CCultivationChapter, Item_InstanceCompetition> yIUILoopScroll = default;
			while (true)
			{
				switch (num)
				{
				case 8:
					((SelectInstancePanel)(this)).ReplayScriptItemAnim();
					goto IL_0181;
				case 4:
				case 5:
					num = 2;
					break;
				case 0:
				{
					_backFromPanel = (byte)(0) != 0;
					Scene clientScene = YIUIComponent.ClientScene;
					if (clientScene == null)
					{
						scene = clientScene;
						num = 4;
					}
					else
					{
						scene = clientScene;
						num = 3;
					}
					break;
				}
				case 3:
				{
					RedPointComponent redPointComponent3 = ((Entity)(scene)).RedPointComp();
					if (redPointComponent3 == null)
					{
						redPointComponent2 = redPointComponent3;
						num = 5;
					}
					else
					{
						redPointComponent2 = redPointComponent3;
						num = 12;
					}
					break;
				}
				case 6:
				{
					((SelectInstancePanel)(this)).RefreshFastChallengeState();
					((SelectInstancePanel)(this)).RefreshSurveyBtn();
					YIUILoopScroll<cfg.Cultivation.CCultivationChapter, Item_InstanceCompetition> scriptLoop = _scriptLoop;
					if (scriptLoop == null)
					{
						yIUILoopScroll = scriptLoop;
						num = 1;
					}
					else
					{
						yIUILoopScroll = scriptLoop;
						num = 7;
					}
					break;
				}
				default:
					if ((UnityEngine.Object)(_curBg) != (UnityEngine.Object)(null))
					{
						num = 9;
						break;
					}
					goto IL_0176;
				case 1:
					num = 11;
					break;
				case 9:
					((SelectInstancePanel)(this)).ApplyBackgroundImmediate((UIAnimationAdapter)(_curBg), ((_curBgStory ? ((byte)1) : ((byte)0))) != 0);
					((ETTask)(((UIAnimationAdapter)(_curBg)).PlayByAnimEvent((UIAnimationAdapter.UIAnimEvent)(ExprUtility.Multiply((-1691519837), (0))), (0)))).Coroutine();
					goto IL_0176;
				case 11:
					if (_backFromPanel)
					{
						num = 8;
						break;
					}
					goto IL_0181;
				case 7:
					((YIUILoopScroll<cfg.Cultivation.CCultivationChapter, Item_InstanceCompetition>)(yIUILoopScroll)).RefreshCells();
					goto case 1;
				case 12:
				{
					RedPointComponent redPointComponent = redPointComponent2;
					System.Action action = OnScriptRedPointChanged;
					int[] array = new int[2];
					array[ExprUtility.Multiply((-1691519837), (0))] = 37;
					array[ExprUtility.Xor((-2097817526), (-2097817525))] = 38;
					((RedPointComponent)(redPointComponent)).SubscribeRedPointChange((System.Action)(action), (array));
					goto case 4;
				}
				case 2:
					{
						((VGameRedDotBindMultiple)(((SelectInstancePanelBase)(this)).u_ComVGameRedDotBindMultipleVGameRedDotBindMultiple)).SetExtra((ERedDot)(64), (string)(Lang.GetText((1440012), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0)));
						return;
					}
					IL_0181:
					num = 0;
					break;
					IL_0176:
					num = 6;
					break;
				}
			}
		}

		protected override void OnDisable()
		{
			int num = 1;
			RedPointComponent redPointComponent = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num = 0;
					continue;
				case 3:
					((RedPointComponent)(redPointComponent)).UnSubscribeRedPointChange((System.Action)(new System.Action(OnScriptRedPointChanged)));
					goto case 2;
				case 0:
					_guideDisplayPhase = (GuideDisplayPhase)(0);
					_noEnergyGuideCheckPending = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					return;
				}
				RedPointComponent redPointComponent2 = ((Entity)(YIUIComponent.ClientScene)).RedPointComp();
				if (redPointComponent2 == null)
				{
					redPointComponent = redPointComponent2;
					num = 2;
				}
				else
				{
					redPointComponent = redPointComponent2;
					num = 3;
				}
			}
		}

		protected override void OnOpenTweenStart()
		{
			int num = 0;
			SystemBGMDomainManager systemBGMDomainManager3 = default;
			SystemBGMDomainManager systemBGMDomainManager = default;
			int num2 = default;
			while (true)
			{
				SystemBGMDomainManager systemBGMDomainManager2;
				int num3;
				switch (num)
				{
				case 1:
					systemBGMDomainManager2 = systemBGMDomainManager3;
					num3 = 38;
					goto IL_007b;
				case 3:
					systemBGMDomainManager2 = systemBGMDomainManager3;
					num3 = ExprUtility.Add((211491680), (-211491641));
					goto IL_007b;
				case 2:
					{
						((SystemBGMDomainManager)(systemBGMDomainManager)).EnterSystem((ESystemType)(num2));
						_guideDisplayPhase = (GuideDisplayPhase)(1);
						_commissionGuidePublished = (byte)(0) != 0;
						((SelectInstancePanel)(this)).TryTriggerOpenGuides();
						return;
					}
					IL_007b:
					num2 = num3;
					systemBGMDomainManager = systemBGMDomainManager2;
					num = 2;
					continue;
				}
				((BasePanel)(this)).OnOpenTweenStart();
				SystemBGMDomainManager systemBGMDomainManager4 = StandardSingleton<SystemBGMDomainManager>.Instance;
				if (!((SelectInstancePanel)(this)).IsGrandSlam)
				{
					systemBGMDomainManager3 = systemBGMDomainManager4;
					num = 1;
				}
				else
				{
					systemBGMDomainManager3 = systemBGMDomainManager4;
					num = 3;
				}
			}
		}

		protected override void OnOpenTweenEnd()
		{
			((BasePanel)(this)).OnOpenTweenEnd();
			_guideDisplayPhase = (GuideDisplayPhase)2;
			((SelectInstancePanel)(this)).TryTriggerOpenGuides();
		}

		private void OnScriptRedPointChanged()
		{
			int num = 3;
			YIUILoopScroll<cfg.Cultivation.CCultivationChapter, Item_InstanceCompetition> yIUILoopScroll = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num = 2;
					continue;
				case 1:
					((YIUILoopScroll<cfg.Cultivation.CCultivationChapter, Item_InstanceCompetition>)(yIUILoopScroll)).RefreshCells();
					goto case 0;
				case 2:
					((SelectInstancePanel)(this)).RefreshNewScriptRedPoints();
					((SelectInstancePanel)(this)).RefreshSurveyBtn();
					return;
				}
				YIUILoopScroll<cfg.Cultivation.CCultivationChapter, Item_InstanceCompetition> scriptLoop = _scriptLoop;
				if (scriptLoop == null)
				{
					yIUILoopScroll = scriptLoop;
					num = 0;
				}
				else
				{
					yIUILoopScroll = scriptLoop;
					num = 1;
				}
			}
		}

		private void OnInquiryRewardReceived(Evt_InquiryRewardReceived evt)
		{
			int num = 1;
			YIUILoopScroll<cfg.Cultivation.CCultivationChapter, Item_InstanceCompetition> yIUILoopScroll = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return;
				case 2:
					((YIUILoopScroll<cfg.Cultivation.CCultivationChapter, Item_InstanceCompetition>)(yIUILoopScroll)).RefreshCells();
					return;
				}
				((SelectInstancePanel)(this)).RefreshSurveyBtn();
				YIUILoopScroll<cfg.Cultivation.CCultivationChapter, Item_InstanceCompetition> scriptLoop = _scriptLoop;
				if (scriptLoop == null)
				{
					yIUILoopScroll = scriptLoop;
					num = 0;
				}
				else
				{
					yIUILoopScroll = scriptLoop;
					num = 2;
				}
			}
		}

		protected override void OnDestroy()
		{
			int num = 6;
			Scene scene = default;
			EventDispatcherComponent eventDispatcherComponent = default;
			Scene scene2 = default;
			EventDispatcherComponent eventDispatcherComponent2 = default;
			while (true)
			{
				switch (num)
				{
				case 7:
					return;
				case 5:
				{
					EventDispatcherComponent eventDispatcherComponent3 = ((Entity)(scene)).GetComponent<EventDispatcherComponent>();
					if (eventDispatcherComponent3 == null)
					{
						eventDispatcherComponent = eventDispatcherComponent3;
						num = 8;
					}
					else
					{
						eventDispatcherComponent = eventDispatcherComponent3;
						num = 4;
					}
					continue;
				}
				case 0:
				case 1:
					num = 2;
					continue;
				case 3:
				{
					EventDispatcherComponent eventDispatcherComponent4 = ((Entity)(scene2)).GetComponent<EventDispatcherComponent>();
					if (eventDispatcherComponent4 == null)
					{
						eventDispatcherComponent2 = eventDispatcherComponent4;
						num = 0;
					}
					else
					{
						eventDispatcherComponent2 = eventDispatcherComponent4;
						num = 9;
					}
					continue;
				}
				case 2:
				{
					Scene clientScene = YIUIComponent.ClientScene;
					if (clientScene == null)
					{
						scene = clientScene;
						num = 7;
					}
					else
					{
						scene = clientScene;
						num = 5;
					}
					continue;
				}
				case 8:
					return;
				case 9:
					((EventDispatcherComponent)(eventDispatcherComponent2)).UnRegisterEvent((Action<Evt_InquiryRewardReceived>)(new Action<Evt_InquiryRewardReceived>(OnInquiryRewardReceived)));
					goto case 0;
				case 4:
					((EventDispatcherComponent)(eventDispatcherComponent)).UnRegisterEvent<Evt_CommissionClaimableChanged>((System.Action)(new System.Action(OnCommissionClaimableChanged)));
					return;
				}
				((Btn_Common_Big)(((SelectInstancePanelBase)(this)).u_UIBtn_Common_Big)).RemoveBtnAction((UnityAction)(new UnityAction(OnClickEnterScript)));
				Scene clientScene2 = YIUIComponent.ClientScene;
				if (clientScene2 == null)
				{
					scene2 = clientScene2;
					num = 1;
				}
				else
				{
					scene2 = clientScene2;
					num = 3;
				}
			}
		}

		[AsyncStateMachine(typeof(<OnOpen>d__37))]
		protected unsafe override ETTask<bool> OnOpen()
		{
			<OnOpen>d__37 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnOpen>d__38))]
		public unsafe ETTask<bool> OnOpen(int scriptID)
		{
			<OnOpen>d__38 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.scriptID = scriptID;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void TryTriggerOpenGuides()
		{
			int num = 12;
			SelectInstancePanel selectInstancePanel2 = default;
			SelectInstancePanel selectInstancePanel3 = default;
			object obj2 = default;
			while (true)
			{
				SelectInstancePanel selectInstancePanel;
				object obj;
				switch (num)
				{
				case 4:
					selectInstancePanel = selectInstancePanel2;
					obj = null;
					goto IL_01a0;
				case 8:
					if (((SelectInstancePanel)(this)).IsGrandSlam)
					{
						return;
					}
					num = 5;
					break;
				case 1:
					if (_guideDisplayPhase != (GuideDisplayPhase)2)
					{
						return;
					}
					num = 0;
					break;
				case 11:
					_noEnergyGuideCheckPending = (byte)(0) != 0;
					((SelectInstancePanel)(this)).TryTriggerNoEnergyGuide();
					return;
				case 0:
					if (!_isMainEntry)
					{
						return;
					}
					num = 7;
					break;
				case 2:
					if (((SelectInstancePanel)(selectInstancePanel3)).TryTriggerGirlGroupGuide((System.Action)(obj2)))
					{
						return;
					}
					num = 3;
					break;
				case 7:
					if (!_noEnergyGuideCheckPending)
					{
						selectInstancePanel2 = this;
						num = 4;
					}
					else
					{
						selectInstancePanel2 = this;
						num = 6;
					}
					break;
				case 10:
					if (!((UIBase)(this)).ActiveSelf)
					{
						return;
					}
					num = 8;
					break;
				case 9:
					if (_guideDisplayPhase == GuideDisplayPhase.Inactive)
					{
						return;
					}
					num = 10;
					break;
				default:
					if (_selectionReady)
					{
						num = 9;
						break;
					}
					return;
				case 3:
					if (_noEnergyGuideCheckPending)
					{
						num = 11;
						break;
					}
					return;
				case 5:
					((SelectInstancePanel)(this)).TryTriggerCommissionGuide();
					if (_commissionGuidePublished)
					{
						return;
					}
					num = 1;
					break;
				case 6:
					{
						selectInstancePanel = selectInstancePanel2;
						obj = new System.Action(OnGirlGroupGuideFinished);
						goto IL_01a0;
					}
					IL_01a0:
					obj2 = obj;
					selectInstancePanel3 = selectInstancePanel;
					num = 2;
					break;
				}
			}
		}

		private void TryTriggerCommissionGuide()
		{
						goto __obf_state_252_default;
			__obf_state_252_default:
				if (!_commissionGuidePublished)
				{
					goto __obf_state_252_2;
				}
				return;
			__obf_state_252_1:
				if (_curChapter != null)
				{
					goto __obf_state_252_3;
				}
				return;
			__obf_state_252_2:
				if (_curTab == TabMode.Cultivate)
				{
					goto __obf_state_252_1;
				}
				return;
			__obf_state_252_3:
				_commissionGuidePublished = CommissionGuideUtil.TryTriggerEntranceGuide((((cfg.Cultivation.CCultivationChapter)(_curChapter)).CultivationScriptID));
				return;


		}

		private void OnGirlGroupGuideFinished()
		{
						goto __obf_state_253_default;
			__obf_state_253_2:
				if (!((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).HasOpened<SelectInstancePanel>((((byte)(1))) != 0))
				{
					return;
				}
				goto __obf_state_253_5;
			__obf_state_253_1:
				if (((UIBase)(this)).ActiveSelf)
				{
					goto __obf_state_253_2;
				}
				return;
			__obf_state_253_0:
				if (DungeonNewbieGuide.IsCompleted((3004001)))
				{
					return;
				}
				goto __obf_state_253_3;
			__obf_state_253_default:
				if (_noEnergyGuideCheckPending)
				{
					goto __obf_state_253_1;
				}
				return;
			__obf_state_253_5:
				_noEnergyGuideCheckPending = (byte)(0) != 0;
				if (!_commissionGuidePublished)
				{
					goto __obf_state_253_0;
				}
				return;
			__obf_state_253_3:
				((SelectInstancePanel)(this)).TryTriggerNoEnergyGuide();
				return;


		}

		private bool TryTriggerGirlGroupGuide(System.Action onFinished)
		{
			ICultivationScriptDetailData cultivationScriptDetailData = default;
						goto __obf_state_254_default;
			__obf_state_254_5:
				if (_curChapterIndex == 0)
				{
					goto __obf_state_254_4;
				}
				goto IL_00a2;
			__obf_state_254_default:
				if (_chapterList.Count != 0)
				{
					goto __obf_state_254_5;
				}
				goto IL_00a2;
			__obf_state_254_2:
				if (((ICultivationScriptDetailData)(cultivationScriptDetailData)).ScriptStatus == EnumCultivateScriptStatus.ECultivateScriptStatusLocked)
				{
					goto IL_008d;
				}
				goto __obf_state_254_1;
			__obf_state_254_0:
				return (byte)(0) != 0;
			__obf_state_254_4:
				if (_curTab != TabMode.Cultivate)
				{
					goto IL_00a2;
				}
				goto __obf_state_254_3;
			__obf_state_254_3:
				cultivationScriptDetailData = ((SelectInstancePanel)(this)).ResolveScriptDetail((((cfg.Cultivation.CCultivationChapter)(_chapterList[0])).StoryScriptID));
				if (cultivationScriptDetailData != null)
				{
					goto __obf_state_254_2;
				}
				goto IL_008d;
			__obf_state_254_7:
				return (byte)(0) != 0;
			__obf_state_254_1:
				{
					return DungeonNewbieGuide.TriggerStoryFirst((System.Action)(onFinished));
				}
			IL_00a2:
				goto __obf_state_254_7;
			IL_008d:
				goto __obf_state_254_0;


		}

		private bool TryTriggerNoEnergyGuide()
		{
			int num = 4;
			Scene scene = default;
			ScenarioComponent scenarioComponent = default;
			object obj = default;
			ICultivationScriptDetailData cultivationScriptDetailData3 = default;
			ICultivationScriptDetailData cultivationScriptDetailData = default;
			while (true)
			{
				ICultivationScriptDetailData cultivationScriptDetailData2;
				object obj2;
				switch (num)
				{
				case 11:
				{
					Scene clientScene = YIUIComponent.ClientScene;
					if (clientScene == null)
					{
						scene = clientScene;
						num = 10;
					}
					else
					{
						scene = clientScene;
						num = 1;
					}
					break;
				}
				case 9:
					scenarioComponent = (ScenarioComponent)obj;
					if (scenarioComponent != null)
					{
						num = 13;
						break;
					}
					goto IL_017a;
				case 15:
					cultivationScriptDetailData2 = ((SelectInstancePanel)(this)).CurrentScriptDetail;
					if (cultivationScriptDetailData2 == null)
					{
						cultivationScriptDetailData3 = cultivationScriptDetailData2;
						num = 12;
						break;
					}
					goto IL_01d0;
				case 8:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					obj2 = ((Entity)(scene)).ScenarioComp();
					goto IL_01f6;
				case 14:
					if (((ICultivationScriptDetailData)(cultivationScriptDetailData)).ScriptStatus == (EnumCultivateScriptStatus)2)
					{
						num = 11;
						break;
					}
					goto IL_0141;
				case 10:
					obj2 = null;
					goto IL_01f6;
				default:
					num = ((!((SelectInstancePanel)(this)).IsGrandSlam) ? 15 : 5);
					break;
				case 3:
					cultivationScriptDetailData = cultivationScriptDetailData3;
					if (cultivationScriptDetailData != null)
					{
						num = 14;
						break;
					}
					goto IL_0141;
				case 13:
					if (scenarioComponent.SkipConsumePhysical == (1))
					{
						num = 8;
						break;
					}
					goto IL_017a;
				case 2:
					return (byte)(0) != 0;
				case 5:
					return (byte)(0) != 0;
				case 12:
					cultivationScriptDetailData2 = _curScript;
					goto IL_01d0;
				case 7:
					num = ((!CultivationViewUtil.CheckCultivationScriptCostItem((((ICultivationScriptDetailData)(cultivationScriptDetailData)).ScriptID), (((byte)(0))) != 0)) ? 6 : 0);
					break;
				case 6:
					{
						return DungeonNewbieGuide.TriggerNoEnergyFacePop();
					}
					IL_017a:
					num = 7;
					break;
					IL_01d0:
					cultivationScriptDetailData3 = cultivationScriptDetailData2;
					num = 3;
					break;
					IL_0141:
					num = 2;
					break;
					IL_01f6:
					obj = obj2;
					num = 9;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<ViewScriptAsync>d__44))]
		private unsafe ETTask ViewScriptAsync(int scriptID, bool refreshUI = false)
		{
			<ViewScriptAsync>d__44 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.scriptID = scriptID;
			obj.refreshUI = refreshUI;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OpenSelectInstance>d__45))]
		private unsafe ETTask OpenSelectInstance(int scriptID)
		{
			<OpenSelectInstance>d__45 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.scriptID = scriptID;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private int FindLatestChallengeableChapterIndex()
		{
			int num = 5;
			ICultivationScriptDetailData cultivationScriptDetailData = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					cultivationScriptDetailData = ((SelectInstancePanel)(this)).ResolveScriptDetail((((cfg.Cultivation.CCultivationChapter)(_chapterList[num2])).CultivationScriptID));
					if (cultivationScriptDetailData != null)
					{
						num = 2;
						break;
					}
					goto IL_0099;
				case 4:
					num = ((num2 > 0) ? 1 : 0);
					break;
				default:
					num2 = _chapterList.Count - (1);
					goto IL_0075;
				case 3:
					num2 -= 1;
					goto IL_0075;
				case 2:
					if (((ICultivationScriptDetailData)(cultivationScriptDetailData)).ScriptStatus != EnumCultivateScriptStatus.ECultivateScriptStatusLocked)
					{
						return num2;
					}
					goto IL_0099;
				case 0:
					{
						return 0;
					}
					IL_0099:
					num = 3;
					break;
					IL_0075:
					num = 4;
					break;
				}
			}
		}

		private static bool IsGrandSlamScript(int scriptID)
		{
			int num = 3;
			cfg.Cultivation.CCultivationScript cCultivationScript = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					cCultivationScript = ((cfg.Cultivation.TbCultivationScript)(((Tables)(CfgManager.tables)).TbCultivationScript)).GetOrDefault((scriptID));
					num = ((cCultivationScript != null) ? 4 : 0);
					break;
				case 1:
					return (byte)(0) != 0;
				default:
					num = ((scriptID <= ExprUtility.Multiply((-1691519837), (0))) ? 1 : 2);
					break;
				case 4:
					return ((cfg.Cultivation.CCultivationScript)(cCultivationScript)).Type == (cfg.Cultivation.EScriptType)2;
				case 0:
					return (byte)(0) != 0;
				}
			}
		}

		private void OpenGrandSlam(int scriptID)
		{
			int num = 0;
			ICultivationScriptDetailData cultivationScriptDetailData = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (((ICultivationScriptDetailData)(cultivationScriptDetailData)).ScriptStatus == (EnumCultivateScriptStatus)(1))
					{
						num = 1;
						continue;
					}
					return;
				case 1:
					((ETTask)(((SelectInstancePanel)(this)).UnlockGrandSlamAsync((scriptID)))).Coroutine();
					return;
				}
				_grandSlamScriptID = scriptID;
				_curChapter = null;
				((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30134), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)(0))) != 0, (GameObject)(null), (-1));
				((SelectInstancePanel)(this)).ApplyBackgroundImmediate((UIAnimationAdapter)(((SelectInstancePanelBase)(this)).u_ComVX_SelectInstanceBackground_GrandSlamUIAnimationAdapter), (((byte)(0))) != 0);
				((SelectInstancePanel)(this)).RefreshTabState();
				((SelectInstancePanel)(this)).RefreshScriptDetail();
				cultivationScriptDetailData = ((SelectInstancePanel)(this)).ResolveScriptDetail((scriptID));
				if (cultivationScriptDetailData != null)
				{
					num = 2;
					continue;
				}
				return;
			}
		}

		[AsyncStateMachine(typeof(<UnlockGrandSlamAsync>d__49))]
		private unsafe ETTask UnlockGrandSlamAsync(int scriptID)
		{
			<UnlockGrandSlamAsync>d__49 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.scriptID = scriptID;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void OnEventBtnCheckDetailAction()
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num2 = ((SelectInstancePanel)(this)).CurScriptID;
					if (num2 <= 0)
					{
						return;
					}
					break;
				case 0:
				{
					ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
					Scene clientScene = YIUIComponent.ClientScene;
					Evt_ShowUIPanel<int> evt_ShowUIPanel = new Evt_ShowUIPanel<int>
					{
						PanelName = "IntelReportPanel",
						p1 = num2
					};
					TraceRt.ViewEnter((486475949));
					((ET.EventSystem)(eventSystem)).Publish((Scene)(clientScene), (evt_ShowUIPanel));
					TraceRt.ViewExit();
					return;
				}
				}
				num = 0;
			}
		}

		protected override void OnEventBtnReviewAction()
		{
			PlotRecapComponent plotRecapComponent = default;
						goto __obf_state_255_default;
			__obf_state_255_3:
				plotRecapComponent = ((Entity)(YIUIComponent.ClientScene)).PlotRecapComp();
				if (plotRecapComponent != null)
				{
					goto __obf_state_255_2;
				}
				goto IL_0041;
			__obf_state_255_default:
				if (_curScript != null)
				{
					goto __obf_state_255_0;
				}
				return;
			__obf_state_255_0:
				if (((SelectInstancePanel)(this)).IsGrandSlam)
				{
					return;
				}
				goto __obf_state_255_3;
			__obf_state_255_2:
				((PlotRecapComponent)(plotRecapComponent)).SetPendingOssEnterChannel((EOssPlotRecapEnterChannel)(2));
				goto IL_0041;
			__obf_state_255_1:
				{
					((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<PlotRecapPanel, int, Cfg.Cultivation.EScriptType>((((ICultivationScriptDetailData)(_curScript)).ScriptID), (Cfg.Cultivation.EScriptType)((int)((ICultivationScriptDetailData)(_curScript)).ScriptType), (EWindowOpenOption)(9)))).Coroutine();
					return;
				}
			IL_0041:
				goto __obf_state_255_1;


		}

		protected override void OnEventBtnSurveyAction()
		{
			int num = 9;
			RedPointData redPointData = default;
			Scene clientScene2 = default;
			object obj = default;
			RedPointComponent redPointComponent = default;
			List<int> list = default;
			ZoneCultivateRedPointClearItem zoneCultivateRedPointClearItem = default;
			object obj4 = default;
			CultivationCycleScriptDetailData cultivationCycleScriptDetailData = default;
			while (true)
			{
				object obj3;
				object obj2;
				switch (num)
				{
				case 8:
					obj3 = new List<int>(redPointData.SysList);
					goto IL_01fd;
				case 3:
					if (redPointData.RedFlag > 0)
					{
						num = 6;
						break;
					}
					goto IL_0092;
				case 11:
					if (!((Entity)(clientScene2)).IsDisposed)
					{
						num = 7;
						break;
					}
					goto IL_0092;
				case 1:
					redPointData = (RedPointData)obj;
					if (redPointData != null)
					{
						num = 3;
						break;
					}
					goto IL_0092;
				case 4:
					((RedPointComponent)(redPointComponent)).RemoveSysList((64), (IList<int>)(list));
					((ETTask<ZoneCultivateRedPointClearResp>)(RedPointNetworkUtil.RequestCultivateRedPointClear((Scene)(clientScene2), (IList<ZoneCultivateRedPointClearItem>)(new List<ZoneCultivateRedPointClearItem> { zoneCultivateRedPointClearItem })))).Coroutine();
					goto IL_0092;
				case 0:
					((RepeatedField<int>)(((ZoneCultivateRedPointClearItem)(zoneCultivateRedPointClearItem)).RedSysList)).AddRange((IEnumerable<int>)(list));
					goto IL_01a9;
				case 7:
					redPointComponent = ((Entity)(clientScene2)).RedPointComp();
					if (redPointComponent != null)
					{
						num = 2;
						break;
					}
					obj2 = null;
					goto IL_01ef;
				case 12:
				{
					list = (List<int>)obj4;
					ZoneCultivateRedPointClearItem zoneCultivateRedPointClearItem2 = new ZoneCultivateRedPointClearItem();
					((ZoneCultivateRedPointClearItem)(zoneCultivateRedPointClearItem2)).RedPointId = (64);
					zoneCultivateRedPointClearItem = zoneCultivateRedPointClearItem2;
					if (list != null)
					{
						num = 0;
						break;
					}
					goto IL_01a9;
				}
				case 6:
					if (((HashSet<int>)(redPointData.SysList)).Count > 0)
					{
						num = 8;
						break;
					}
					obj3 = null;
					goto IL_01fd;
				case 2:
					obj2 = ((RedPointComponent)(redPointComponent)).GetRedPoint((64));
					goto IL_01ef;
				case 5:
					cultivationCycleScriptDetailData = _curScript as CultivationCycleScriptDetailData;
					if (cultivationCycleScriptDetailData == null)
					{
						return;
					}
					num = 10;
					break;
				default:
					clientScene2 = YIUIComponent.ClientScene;
					if (clientScene2 != null)
					{
						num = 11;
						break;
					}
					goto IL_0092;
				case 10:
					{
						ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
						Scene clientScene = YIUIComponent.ClientScene;
						Evt_ShowUIPanel<CultivationSurveyPanelData> evt_ShowUIPanel = new Evt_ShowUIPanel<CultivationSurveyPanelData>
						{
							PanelName = "CultivationSurveyPanel",
							p1 = new CultivationSurveyPanelData
							{
								IsInScript = ((byte)(0) != 0),
								DetailData = cultivationCycleScriptDetailData,
								Info = ((CultivationCycleScriptDetailData)(cultivationCycleScriptDetailData)).InquiryInfo,
								ReceiveRewardCallBack = null
							}
						};
						TraceRt.ViewEnter((321682391));
						((ET.EventSystem)(eventSystem)).Publish((Scene)(clientScene), (evt_ShowUIPanel));
						TraceRt.ViewExit();
						return;
					}
					IL_0092:
					num = 5;
					break;
					IL_01ef:
					obj = obj2;
					num = 1;
					break;
					IL_01fd:
					obj4 = obj3;
					num = 12;
					break;
					IL_01a9:
					num = 4;
					break;
				}
			}
		}

		protected override void OnEventBtnFastChallengeAction()
		{
			int num = 9;
			ICultivationScriptDetailData cultivationScriptDetailData = default;
			<>c__DisplayClass53_0 obj = default;
			EnumCommissionStatus enumCommissionStatus = default;
			ScenarioComponent scenarioComponent = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					((SelectInstancePanel)(this)).ShowLockedTips((ICultivationScriptDetailData)(cultivationScriptDetailData));
					return;
				case 4:
					((SelectInstancePanel)(this)).EnterDungeonPrep((obj.scriptID), (((byte)(1))) != 0);
					return;
				default:
					obj = new <>c__DisplayClass53_0();
					obj.<>4__this = this;
					if (_curChapter == null)
					{
						return;
					}
					num = 6;
					break;
				case 1:
					enumCommissionStatus = ((ScenarioComponent)(scenarioComponent)).GetCommissionState((obj.scriptID));
					if (enumCommissionStatus != (EnumCommissionStatus)2)
					{
						num = 10;
						break;
					}
					goto IL_014f;
				case 2:
					num = ((enumCommissionStatus == (EnumCommissionStatus)(1)) ? 4 : 7);
					break;
				case 6:
					obj.scriptID = ((cfg.Cultivation.CCultivationChapter)(_curChapter)).CultivationScriptID;
					cultivationScriptDetailData = ((SelectInstancePanel)(this)).ResolveScriptDetail((obj.scriptID));
					if (cultivationScriptDetailData != null)
					{
						num = 3;
						break;
					}
					goto IL_0040;
				case 8:
					SelectInstancePanel.ShowCommissionLockedTips((obj.scriptID));
					return;
				case 3:
					if (((ICultivationScriptDetailData)(cultivationScriptDetailData)).ScriptStatus == (EnumCultivateScriptStatus)2)
					{
						num = 0;
						break;
					}
					goto IL_0040;
				case 11:
					((ETTask)(((SelectInstancePanel)(this)).OpenCommissionSettlement((obj.scriptID), (EnumCommissionStatus)((int)enumCommissionStatus)))).Coroutine();
					return;
				case 10:
					if (enumCommissionStatus != (EnumCommissionStatus)3)
					{
						num = 2;
						break;
					}
					goto IL_014f;
				case 0:
					scenarioComponent = ((Entity)(YIUIComponent.ClientScene)).ScenarioComp();
					num = (((ScenarioComponent)(scenarioComponent)).IsCommissionUnlocked((obj.scriptID)) ? 1 : 8);
					break;
				case 7:
					{
						CultivationViewUtil.HandleCultivationScriptCost((obj.scriptID), (Action<bool>)(new Action<bool>(obj.<OnEventBtnFastChallengeAction>b__0)), (string)("当前电量不足"), (string)("取消"), (((byte)(0))) != 0);
						return;
					}
					IL_014f:
					num = 11;
					break;
					IL_0040:
					num = 5;
					break;
				}
			}
		}

		private void OnClickEnterScript()
		{
			int num = 0;
			<>c__DisplayClass54_0 obj = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					((SelectInstancePanel)(this)).EnterGrandSlam();
					return;
				default:
					obj = new <>c__DisplayClass54_0();
					obj.<>4__this = this;
					num = (((SelectInstancePanel)(this)).IsGrandSlam ? 1 : 5);
					break;
				case 3:
					obj.scriptID = ((ICultivationScriptDetailData)(_curScript)).ScriptID;
					num = ((((ICultivationScriptDetailData)(_curScript)).ScriptStatus != (EnumCultivateScriptStatus)2) ? 2 : 4);
					break;
				case 5:
					if (_curScript != null)
					{
						num = 3;
						break;
					}
					return;
				case 2:
				{
					int num2 = 0;
					int num3 = ExprUtility.Multiply((-1691519837), (0));
					TraceRt.ViewEnter((257318400));
					UIHelper.ShowTips((string)("该赛程尚未解锁"), (TipsMode)(num2), (num3));
					TraceRt.ViewExit();
					return;
				}
				case 4:
					CultivationViewUtil.HandleCultivationScriptCost((obj.scriptID), (Action<bool>)(new Action<bool>(obj.<OnClickEnterScript>b__0)), (string)("当前电量不足\n完成比赛时<color=#E5409B>无法获取结算奖励</color>\n\n仍可体验剧情、探索分支、完成部分成就"), (string)(null), (((byte)(1))) != 0);
					return;
				}
			}
		}

		private void EnterGrandSlam()
		{
			DungeonNewbieGuide.FireComplete((string)("SelectInstance_grandSlamEnterBtn_click"));
			((ETTask)(DungeonPrepFlow.Enter((_grandSlamScriptID), (((byte)(0))) != 0, (((byte)(0))) != 0, (DungeonGuideFlow)(null), (CommissionAgainLineup)(null)))).Coroutine();
		}

		private bool OnBeforeSelectTab(int selectedIndex)
		{
			int num = 8;
			ICultivationScriptDetailData cultivationScriptDetailData = default;
			SelectInstancePanel selectInstancePanel3 = default;
			int num3 = default;
			SelectInstancePanel selectInstancePanel2 = default;
			cfg.Cultivation.CCultivationChapter cCultivationChapter = default;
			while (true)
			{
				SelectInstancePanel selectInstancePanel;
				int num2;
				switch (num)
				{
				default:
					num = ((selectedIndex <= 0) ? 7 : 2);
					break;
				case 1:
					cultivationScriptDetailData = ((SelectInstancePanel)(selectInstancePanel3)).ResolveScriptDetail((num3));
					if (cultivationScriptDetailData != null)
					{
						num = 4;
						break;
					}
					goto IL_0032;
				case 7:
					return (byte)(1) != 0;
				case 0:
					selectInstancePanel = selectInstancePanel2;
					num2 = ((cfg.Cultivation.CCultivationChapter)(cCultivationChapter)).StoryScriptID;
					goto IL_0103;
				case 5:
					return (byte)(1) != 0;
				case 2:
				{
					cfg.Cultivation.CCultivationChapter curChapter = _curChapter;
					if (curChapter == null)
					{
						cCultivationChapter = curChapter;
						selectInstancePanel2 = this;
						num = 6;
					}
					else
					{
						cCultivationChapter = curChapter;
						selectInstancePanel2 = this;
						num = 0;
					}
					break;
				}
				case 4:
					if (((ICultivationScriptDetailData)(cultivationScriptDetailData)).ScriptStatus == EnumCultivateScriptStatus.ECultivateScriptStatusLocked)
					{
						num = 3;
						break;
					}
					goto IL_0032;
				case 6:
					selectInstancePanel = selectInstancePanel2;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0103;
				case 3:
					{
						((SelectInstancePanel)(this)).ShowLockedTips((ICultivationScriptDetailData)(cultivationScriptDetailData));
						return (byte)(0) != 0;
					}
					IL_0032:
					num = 5;
					break;
					IL_0103:
					num3 = num2;
					selectInstancePanel3 = selectInstancePanel;
					num = 1;
					break;
				}
			}
		}

		private void OnSwitchInstanceTab(int selectedIndex)
		{
			int num = 22;
			SelectInstancePanel selectInstancePanel4 = default;
			cfg.Cultivation.CCultivationChapter cCultivationChapter3 = default;
			SelectInstancePanel selectInstancePanel7 = default;
			cfg.Cultivation.CCultivationChapter cCultivationChapter2 = default;
			ICultivationScriptDetailData cultivationScriptDetailData = default;
			SelectInstancePanel selectInstancePanel8 = default;
			int num6 = default;
			TabMode tabMode = default;
			int num4 = default;
			SelectInstancePanel selectInstancePanel5 = default;
			cfg.Cultivation.CCultivationChapter cCultivationChapter = default;
			SelectInstancePanel selectInstancePanel2 = default;
			SelectInstancePanel selectInstancePanel = default;
			int num2 = default;
			while (true)
			{
				SelectInstancePanel selectInstancePanel3;
				int num3;
				SelectInstancePanel selectInstancePanel6;
				int num5;
				int num7;
				switch (num)
				{
				case 11:
					selectInstancePanel3 = selectInstancePanel4;
					num3 = ((cfg.Cultivation.CCultivationChapter)(cCultivationChapter3)).StoryScriptID;
					goto IL_038f;
				case 4:
					selectInstancePanel6 = selectInstancePanel7;
					num5 = ((cfg.Cultivation.CCultivationChapter)(cCultivationChapter2)).StoryScriptID;
					goto IL_032a;
				case 17:
					selectInstancePanel6 = selectInstancePanel7;
					num5 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_032a;
				case 15:
					cultivationScriptDetailData = ((SelectInstancePanel)(selectInstancePanel8)).ResolveScriptDetail((num6));
					if (cultivationScriptDetailData != null)
					{
						num = 16;
						break;
					}
					goto IL_02f5;
				case 14:
				{
					cfg.Cultivation.CCultivationChapter curChapter = _curChapter;
					if (curChapter == null)
					{
						cCultivationChapter2 = curChapter;
						selectInstancePanel7 = this;
						num = 17;
					}
					else
					{
						cCultivationChapter2 = curChapter;
						selectInstancePanel7 = this;
						num = 4;
					}
					break;
				}
				case 16:
					if (((ICultivationScriptDetailData)(cultivationScriptDetailData)).ScriptStatus == EnumCultivateScriptStatus.ECultivateScriptStatusLocked)
					{
						num = 12;
						break;
					}
					goto IL_02f5;
				case 7:
					tabMode = (TabMode)num4;
					if (tabMode == (TabMode)(1))
					{
						num = 14;
						break;
					}
					goto IL_02f5;
				case 19:
					selectInstancePanel3 = selectInstancePanel5;
					num3 = ((cfg.Cultivation.CCultivationChapter)(cCultivationChapter)).CultivationScriptID;
					goto IL_038f;
				case 18:
					selectInstancePanel3 = selectInstancePanel4;
					num3 = 0;
					goto IL_038f;
				case 5:
					num7 = 1;
					goto IL_0300;
				case 20:
					num7 = 0;
					goto IL_0300;
				case 0:
					DungeonNewbieGuide.FireComplete((string)("SelectInstance_girlGroupToggle_click"));
					goto IL_0217;
				case 13:
				{
					SelectInstancePanel selectInstancePanel10 = selectInstancePanel2;
					cfg.Cultivation.CCultivationChapter curChapter3 = _curChapter;
					if (curChapter3 == null)
					{
						cCultivationChapter3 = curChapter3;
						selectInstancePanel4 = selectInstancePanel10;
						num = 18;
					}
					else
					{
						cCultivationChapter3 = curChapter3;
						selectInstancePanel4 = selectInstancePanel10;
						num = 11;
					}
					break;
				}
				case 10:
				{
					SelectInstancePanel selectInstancePanel9 = selectInstancePanel2;
					cfg.Cultivation.CCultivationChapter curChapter2 = _curChapter;
					if (curChapter2 == null)
					{
						cCultivationChapter = curChapter2;
						selectInstancePanel5 = selectInstancePanel9;
						num = 8;
					}
					else
					{
						cCultivationChapter = curChapter2;
						selectInstancePanel5 = selectInstancePanel9;
						num = 19;
					}
					break;
				}
				case 12:
					((SelectInstancePanel)(this)).ShowLockedTips((ICultivationScriptDetailData)(cultivationScriptDetailData));
					((VGameToggleGroup)(((SelectInstancePanelBase)(this)).u_ComVGameToggleGruopVGameToggleGroup)).SetSelectedIndex((0));
					return;
				case 1:
					if (!_suppressBgSwitchAnim)
					{
						num = 21;
						break;
					}
					goto IL_01d4;
				case 9:
					_curTab = tabMode;
					((SelectInstancePanel)(this)).RefreshTabState();
					((SelectInstancePanel)(this)).RefreshScriptDetail();
					((SelectInstancePanel)(this)).RefreshFastChallengeState();
					if (tabMode == (TabMode)(1))
					{
						num = 0;
						break;
					}
					goto IL_0217;
				case 3:
					if (tabMode != _curTab)
					{
						num = 1;
						break;
					}
					goto IL_01d4;
				case 21:
					((ETTask)(((SelectInstancePanel)(this)).SwitchBackgroundMode((((tabMode == (TabMode)(1)) ? ((byte)1) : ((byte)0))) != 0))).Coroutine();
					goto IL_01d4;
				case 8:
					selectInstancePanel3 = selectInstancePanel5;
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_038f;
				default:
					if (_syncingTab)
					{
						return;
					}
					num = ((selectedIndex != 0) ? 5 : 20);
					break;
				case 2:
					if (tabMode != (TabMode)(1))
					{
						selectInstancePanel2 = this;
						num = 10;
					}
					else
					{
						selectInstancePanel2 = this;
						num = 13;
					}
					break;
				case 6:
					{
						((ETTask)(((SelectInstancePanel)(selectInstancePanel)).ViewScriptAsync((num2), (((byte)(1))) != 0))).Coroutine();
						return;
					}
					IL_032a:
					num6 = num5;
					selectInstancePanel8 = selectInstancePanel6;
					num = 15;
					break;
					IL_01d4:
					num = 9;
					break;
					IL_038f:
					num2 = num3;
					selectInstancePanel = selectInstancePanel3;
					num = 6;
					break;
					IL_02f5:
					num = 3;
					break;
					IL_0217:
					num = 2;
					break;
					IL_0300:
					num4 = num7;
					num = 7;
					break;
				}
			}
		}

		private void SyncToggleGroup()
		{
			int num = 0;
			int num2 = default;
			int num4 = default;
			VGameToggleGroup vGameToggleGroup = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				case 5:
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00bf;
				case 3:
					num = ((_curTab == (TabMode)(1)) ? 2 : 5);
					break;
				case 1:
					num2 = num4;
					if (((VGameToggleGroup)(vGameToggleGroup)).SelectedIndex != num2)
					{
						num = 4;
						break;
					}
					return;
				case 2:
					num3 = 1;
					goto IL_00bf;
				default:
					vGameToggleGroup = ((SelectInstancePanelBase)(this)).u_ComVGameToggleGruopVGameToggleGroup;
					if ((UnityEngine.Object)(vGameToggleGroup) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 3;
					break;
				case 4:
					{
						_syncingTab = (byte)(1) != 0;
						((VGameToggleGroup)(vGameToggleGroup)).SetSelectedIndex((num2));
						_syncingTab = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
						return;
					}
					IL_00bf:
					num4 = num3;
					num = 1;
					break;
				}
			}
		}

		private void RefreshTabState()
		{
			int num = 5;
			SelectInstancePanel selectInstancePanel3 = default;
			SelectInstancePanel selectInstancePanel = default;
			int num2 = default;
			while (true)
			{
				SelectInstancePanel selectInstancePanel2;
				int num3;
				switch (num)
				{
				case 3:
					if (_curTab != (TabMode)(0))
					{
						selectInstancePanel3 = this;
						num = 0;
					}
					else
					{
						selectInstancePanel3 = this;
						num = 4;
					}
					break;
				default:
					num = ((!((SelectInstancePanel)(this)).IsGrandSlam) ? 3 : 1);
					break;
				case 0:
					selectInstancePanel2 = selectInstancePanel3;
					num3 = 1;
					goto IL_00b5;
				case 1:
					((SelectInstancePanelBase)(this)).ApplyStateSwitchinstance((SelectInstancePanelBase.ESwitchinstance)(2));
					return;
				case 4:
					selectInstancePanel2 = selectInstancePanel3;
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00b5;
				case 2:
					{
						((SelectInstancePanelBase)(selectInstancePanel)).ApplyStateSwitchinstance((SelectInstancePanelBase.ESwitchinstance)(num2));
						((SelectInstancePanel)(this)).RefreshNewScriptRedPoints();
						return;
					}
					IL_00b5:
					num2 = num3;
					selectInstancePanel = selectInstancePanel2;
					num = 2;
					break;
				}
			}
		}

		private void RefreshNewScriptRedPoints()
		{
			int num = 1;
			GameObject gameObject5 = default;
			ScenarioComponent scenarioComponent = default;
			bool flag = default;
			int num6 = default;
			GameObject gameObject3 = default;
			GameObject gameObject6 = default;
			int num7 = default;
			Scene scene = default;
			object obj2 = default;
			GameObject gameObject = default;
			int num2 = default;
			while (true)
			{
				GameObject gameObject4;
				int num4;
				int num5;
				GameObject gameObject2;
				int num3;
				object obj;
				switch (num)
				{
				case 7:
					gameObject4 = gameObject5;
					num4 = (((ScenarioComponent)(scenarioComponent)).HasNewScriptRedPoint((((cfg.Cultivation.CCultivationChapter)(_curChapter)).CultivationScriptID)) ? 1 : 0);
					goto IL_020f;
				case 11:
				{
					flag = (byte)num6 != 0;
					GameObject gameObject8 = ((UnityEngine.Component)(((SelectInstancePanelBase)(this)).u_ComCultivationRedPoint)).gameObject;
					if (flag)
					{
						gameObject5 = gameObject8;
						num = 7;
					}
					else
					{
						gameObject5 = gameObject8;
						num = 0;
					}
					break;
				}
				case 9:
					num5 = ((_curChapter != null) ? 1 : 0);
					goto IL_01e8;
				case 13:
					gameObject2 = gameObject3;
					num3 = 0;
					goto IL_0238;
				case 12:
					obj = null;
					goto IL_01db;
				case 3:
					if (!(UnityEngine.Object)(((SelectInstancePanelBase)(this)).u_ComStoryRedPoint) == (UnityEngine.Object)(null))
					{
						num = 8;
						break;
					}
					return;
				case 2:
				{
					((GameObject)(gameObject6)).SetActive((((byte)num7)) != 0);
					GameObject gameObject7 = ((UnityEngine.Component)(((SelectInstancePanelBase)(this)).u_ComStoryRedPoint)).gameObject;
					if (flag)
					{
						gameObject3 = gameObject7;
						num = 4;
					}
					else
					{
						gameObject3 = gameObject7;
						num = 13;
					}
					break;
				}
				case 8:
				{
					Scene clientScene = YIUIComponent.ClientScene;
					if (clientScene == null)
					{
						scene = clientScene;
						num = 12;
					}
					else
					{
						scene = clientScene;
						num = 10;
					}
					break;
				}
				case 5:
					num5 = 0;
					goto IL_01e8;
				case 14:
					scenarioComponent = (ScenarioComponent)obj2;
					num = ((scenarioComponent != null) ? 9 : 5);
					break;
				default:
					if (!(UnityEngine.Object)(((SelectInstancePanelBase)(this)).u_ComCultivationRedPoint) == (UnityEngine.Object)(null))
					{
						num = 3;
						break;
					}
					return;
				case 0:
					gameObject4 = gameObject5;
					num4 = 0;
					goto IL_020f;
				case 4:
					gameObject2 = gameObject3;
					num3 = (((ScenarioComponent)(scenarioComponent)).HasNewScriptRedPoint((((cfg.Cultivation.CCultivationChapter)(_curChapter)).StoryScriptID)) ? 1 : 0);
					goto IL_0238;
				case 10:
					obj = ((Entity)(scene)).ScenarioComp();
					goto IL_01db;
				case 6:
					{
						((GameObject)(gameObject)).SetActive((((byte)num2)) != 0);
						return;
					}
					IL_01db:
					obj2 = obj;
					num = 14;
					break;
					IL_0238:
					num2 = num3;
					gameObject = gameObject2;
					num = 6;
					break;
					IL_01e8:
					num6 = num5;
					num = 11;
					break;
					IL_020f:
					num7 = num4;
					gameObject6 = gameObject4;
					num = 2;
					break;
				}
			}
		}

		private void TryConsumeNewScriptUnlockRedDot()
		{
			int num = 6;
			ZoneCultivateRedPointClearItem zoneCultivateRedPointClearItem = default;
			RedPointData redPointData = default;
			RedPointComponent redPointComponent = default;
			Scene clientScene = default;
			List<int> list = default;
			object obj2 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 4:
				{
					ZoneCultivateRedPointClearItem zoneCultivateRedPointClearItem2 = new ZoneCultivateRedPointClearItem();
					((ZoneCultivateRedPointClearItem)(zoneCultivateRedPointClearItem2)).RedPointId = (66);
					zoneCultivateRedPointClearItem = zoneCultivateRedPointClearItem2;
					if (((HashSet<int>)(redPointData.SysList)).Count > ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 8;
						break;
					}
					goto IL_01a2;
				}
				case 9:
					redPointComponent = ((Entity)(clientScene)).RedPointComp();
					if (redPointComponent == null)
					{
						obj = null;
						goto IL_01ee;
					}
					num = 10;
					break;
				case 3:
					if (!((Entity)(clientScene)).IsDisposed)
					{
						num = 9;
						break;
					}
					return;
				case 11:
					if (!list.Contains(((ICultivationScriptDetailData)(_curScript)).ScriptID))
					{
						return;
					}
					num = 0;
					break;
				case 8:
					((RepeatedField<int>)(((ZoneCultivateRedPointClearItem)(zoneCultivateRedPointClearItem)).RedSysList)).AddRange((IEnumerable<int>)(redPointData.SysList));
					goto IL_01a2;
				case 0:
					clientScene = YIUIComponent.ClientScene;
					if (clientScene != null)
					{
						num = 3;
						break;
					}
					return;
				default:
					if (_curScript == null)
					{
						return;
					}
					num = 7;
					break;
				case 7:
					list = ((TbConstant)(((Tables)(CfgManager.tables)).TbConstant)).ScriptUnlockRedPoint;
					if (list != null)
					{
						num = 11;
						break;
					}
					return;
				case 1:
					if (redPointData.RedFlag > ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 4;
						break;
					}
					return;
				case 2:
					redPointData = (RedPointData)obj2;
					if (redPointData != null)
					{
						num = 1;
						break;
					}
					return;
				case 10:
					obj = ((RedPointComponent)(redPointComponent)).GetRedPoint((66));
					goto IL_01ee;
				case 5:
					{
						((RedPointComponent)(redPointComponent)).RemoveSysList((66), (IList<int>)(null));
						((ETTask<ZoneCultivateRedPointClearResp>)(RedPointNetworkUtil.RequestCultivateRedPointClear((Scene)(clientScene), (IList<ZoneCultivateRedPointClearItem>)(new List<ZoneCultivateRedPointClearItem> { zoneCultivateRedPointClearItem })))).Coroutine();
						return;
					}
					IL_01ee:
					obj2 = obj;
					num = 2;
					break;
					IL_01a2:
					num = 5;
					break;
				}
			}
		}

		private void RefreshScriptDetail()
		{
			int num = 1;
			SelectInstancePanel selectInstancePanel3 = default;
			ICultivationScriptDetailData curScript = default;
			SelectInstancePanel selectInstancePanel = default;
			while (true)
			{
				SelectInstancePanel selectInstancePanel2;
				ICultivationScriptDetailData cultivationScriptDetailData;
				switch (num)
				{
				case 2:
					selectInstancePanel3._curScript = curScript;
					((SelectInstancePanel)(this)).RefreshTabNames();
					((SelectInstancePanel)(this)).RefreshDetail();
					((SelectInstancePanel)(this)).RefreshReward();
					((SelectInstancePanel)(this)).RefreshSurveyBtn();
					((SelectInstancePanel)(this)).TryConsumeNewScriptUnlockRedDot();
					if ((UnityEngine.Object)(((SelectInstancePanelBase)(this)).u_ComBtn_ReviewUIButton) != (UnityEngine.Object)(null))
					{
						num = 4;
						continue;
					}
					return;
				case 0:
					selectInstancePanel2 = selectInstancePanel;
					cultivationScriptDetailData = ((SelectInstancePanel)(this)).CurrentScriptDetail;
					break;
				case 3:
				{
					selectInstancePanel2 = selectInstancePanel;
					ICultivationScriptDetailData cultivationScriptDetailData2 = ((ScenarioComponent)(((Entity)(YIUIComponent.ClientScene)).ScenarioComp())).GetGrandSlamScript((_grandSlamScriptID));
					cultivationScriptDetailData = cultivationScriptDetailData2;
					break;
				}
				default:
					if (!((SelectInstancePanel)(this)).IsGrandSlam)
					{
						selectInstancePanel = this;
						num = 0;
					}
					else
					{
						selectInstancePanel = this;
						num = 3;
					}
					continue;
				case 4:
					((GameObject)(((UnityEngine.Component)(((SelectInstancePanelBase)(this)).u_ComBtn_ReviewUIButton)).gameObject)).SetActive(((((((SelectInstancePanel)(this)).IsGrandSlam ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
				curScript = cultivationScriptDetailData;
				selectInstancePanel3 = selectInstancePanel2;
				num = 2;
			}
		}

		private UIAnimationAdapter ResolveChapterBackground(cfg.Cultivation.CCultivationChapter chapter)
		{
			int num;
			if (chapter != null)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_0038;
			IL_0038:
			num = 1;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 1:
					return ((SelectInstancePanelBase)(this)).u_ComVX_SelectInstanceBackground_ChanglingUIAnimationAdapter;
				case 0:
					return ((SelectInstancePanelBase)(this)).u_ComVX_SelectInstanceBackground_JinggangUIAnimationAdapter;
				}
				if (((cfg.Cultivation.CCultivationChapter)(chapter)).ID != 2)
				{
					break;
				}
				num = 0;
			}
			goto IL_0038;
		}

		private UIAnimationAssistant GetImgR(UIAnimationAdapter bg)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 3:
					return ((SelectInstancePanelBase)(this)).u_ComJinggangImgR;
				case 2:
					if (!(UnityEngine.Object)(bg) == (UnityEngine.Object)(((SelectInstancePanelBase)(this)).u_ComVX_SelectInstanceBackground_JinggangUIAnimationAdapter))
					{
						return null;
					}
					num = 3;
					break;
				default:
					num = ((UnityEngine.Object)(bg) == (UnityEngine.Object)(((SelectInstancePanelBase)(this)).u_ComVX_SelectInstanceBackground_ChanglingUIAnimationAdapter) ? 0 : 2);
					break;
				case 0:
					return ((SelectInstancePanelBase)(this)).u_ComChanglingImgR;
				}
			}
		}

		private void SetImgR(UIAnimationAdapter bg, bool active, int frame)
		{
			int num = 0;
			UIAnimationAssistant uIAnimationAssistant = default;
			while (true)
			{
				switch (num)
				{
				default:
					uIAnimationAssistant = ((SelectInstancePanel)(this)).GetImgR((UIAnimationAdapter)(bg));
					if ((UnityEngine.Object)(uIAnimationAssistant) == (UnityEngine.Object)(null))
					{
						return;
					}
					break;
				case 1:
					uIAnimationAssistant.sequenceManualFrame = frame;
					((GameObject)(((UnityEngine.Component)(uIAnimationAssistant)).gameObject)).SetActive(((active ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
				num = 1;
			}
		}

		private void ApplyBackgroundImmediate(UIAnimationAdapter target, bool story)
		{
			int num = 5;
			UIAnimationAdapter uIAnimationAdapter3 = default;
			UIAnimationAdapter[] array = default;
			int num2 = default;
			string[] bgTransitionClips = default;
			int num3 = default;
			SelectInstancePanel selectInstancePanel3 = default;
			UIAnimationAdapter uIAnimationAdapter5 = default;
			int num8 = default;
			int num9 = default;
			bool flag = default;
			SelectInstancePanel selectInstancePanel2 = default;
			UIAnimationAdapter uIAnimationAdapter2 = default;
			int num5 = default;
			while (true)
			{
				SelectInstancePanel selectInstancePanel;
				UIAnimationAdapter uIAnimationAdapter;
				int num4;
				int num6;
				switch (num)
				{
				case 3:
					uIAnimationAdapter3 = array[num2];
					if ((UnityEngine.Object)(((SelectInstancePanel)(this)).GetImgR((UIAnimationAdapter)(uIAnimationAdapter3))) != (UnityEngine.Object)(null))
					{
						num = 6;
						continue;
					}
					goto IL_01d8;
				case 6:
					bgTransitionClips = BgTransitionClips;
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00f2;
				case 1:
				{
					string text = bgTransitionClips[num3];
					((UIAnimationAdapter)(uIAnimationAdapter3)).Stop((string)(text));
					num3 += 1;
					goto IL_00f2;
				}
				case 9:
					((SelectInstancePanel)(selectInstancePanel3)).SetImgR((UIAnimationAdapter)(uIAnimationAdapter5), (((byte)num8)) != 0, (num9));
					((GameObject)(((UnityEngine.Component)(uIAnimationAdapter3)).gameObject)).SetActive(((flag ? ((byte)1) : ((byte)0))) != 0);
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0215;
				case 7:
					selectInstancePanel = selectInstancePanel2;
					uIAnimationAdapter = uIAnimationAdapter2;
					num4 = num5;
					num6 = 63;
					break;
				default:
				{
					_bgVersion += 1;
					_curBg = target;
					_curBgStory = story;
					UIAnimationAdapter[] array2 = new UIAnimationAdapter[3];
					array2[0] = ((SelectInstancePanelBase)(this)).u_ComVX_SelectInstanceBackground_ChanglingUIAnimationAdapter;
					array2[1] = ((SelectInstancePanelBase)(this)).u_ComVX_SelectInstanceBackground_JinggangUIAnimationAdapter;
					array2[2] = ((SelectInstancePanelBase)(this)).u_ComVX_SelectInstanceBackground_GrandSlamUIAnimationAdapter;
					array = array2;
					num2 = 0;
					goto IL_0215;
				}
				case 8:
				{
					flag = (UnityEngine.Object)(uIAnimationAdapter3) == (UnityEngine.Object)(target);
					UIAnimationAdapter uIAnimationAdapter4 = uIAnimationAdapter3;
					int num7 = ExprUtility.And((flag ? 1 : 0), (story ? 1 : 0));
					if (ExprUtility.And((flag ? 1 : 0), (story ? 1 : 0)) == 0)
					{
						num5 = num7;
						uIAnimationAdapter2 = uIAnimationAdapter4;
						selectInstancePanel2 = this;
						num = 4;
					}
					else
					{
						num5 = num7;
						uIAnimationAdapter2 = uIAnimationAdapter4;
						selectInstancePanel2 = this;
						num = 7;
					}
					continue;
				}
				case 4:
					selectInstancePanel = selectInstancePanel2;
					uIAnimationAdapter = uIAnimationAdapter2;
					num4 = num5;
					num6 = ExprUtility.Multiply((-1691519837), (0));
					break;
				case 0:
					if (num3 >= bgTransitionClips.Length)
					{
						goto IL_01d8;
					}
					num = 1;
					continue;
				case 2:
					{
						if (num2 < array.Length)
						{
							num = 3;
							continue;
						}
						return;
					}
					IL_00f2:
					num = 0;
					continue;
					IL_01d8:
					num = 8;
					continue;
					IL_0215:
					num = 2;
					continue;
				}
				num9 = num6;
				num8 = num4;
				uIAnimationAdapter5 = uIAnimationAdapter;
				selectInstancePanel3 = selectInstancePanel;
				num = 9;
			}
		}

		[AsyncStateMachine(typeof(<SwitchBackgroundMode>d__75))]
		private unsafe ETTask SwitchBackgroundMode(bool toStory)
		{
			<SwitchBackgroundMode>d__75 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.toStory = toStory;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<SwitchBackgroundForChapter>d__76))]
		private unsafe ETTask SwitchBackgroundForChapter(cfg.Cultivation.CCultivationChapter chapter)
		{
			<SwitchBackgroundForChapter>d__76 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.chapter = chapter;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<PlayAllAnimByEvent>d__77))]
		protected unsafe override ETTask PlayAllAnimByEvent(UIAnimationAdapter.UIAnimEvent animEvent, int addParentFrame = 0)
		{
			<PlayAllAnimByEvent>d__77 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.animEvent = animEvent;
			obj.addParentFrame = addParentFrame;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void RefreshSurveyBtn()
		{
			int num = 5;
			int num8 = default;
			int num7 = default;
			CultivationInquiryStoryInfo cultivationInquiryStoryInfo = default;
			object obj2 = default;
			object obj3 = default;
			bool flag = default;
			int num5 = default;
			CultivationCycleScriptDetailData cultivationCycleScriptDetailData = default;
			CultivationInquiryInfo cultivationInquiryInfo = default;
			int num4 = default;
			while (true)
			{
				object obj;
				int num6;
				int num2;
				int num3;
				switch (num)
				{
				case 6:
				{
					int num9 = num8;
					((TMP_Text)(((SelectInstancePanelBase)(this)).u_ComTxt_NumTextMeshProUGUI)).text = (string)(ZString.Format((string)("{0}/{1}"), (num9), (num7)));
					goto IL_0125;
				}
				case 11:
					obj = null;
					goto IL_02d9;
				case 17:
					cultivationInquiryStoryInfo = (CultivationInquiryStoryInfo)obj2;
					obj3 = cultivationInquiryStoryInfo?.BigStoryInfo;
					num = 4;
					break;
				case 14:
					num6 = SelectInstancePanel.GetSurveyCompleteCount((CultivationInquiryStoryInfo)(cultivationInquiryStoryInfo));
					goto IL_0311;
				case 1:
					if ((UnityEngine.Object)(((SelectInstancePanelBase)(this)).u_ComItem_RedPointRectTransform) != (UnityEngine.Object)(null))
					{
						num = 9;
						break;
					}
					return;
				case 15:
					((GameObject)(((UnityEngine.Component)(((SelectInstancePanelBase)(this)).u_ComBtn_SurveyUIButton)).gameObject)).SetActive(((flag ? ((byte)1) : ((byte)0))) != 0);
					goto IL_00b3;
				case 10:
					if ((UnityEngine.Object)(((SelectInstancePanelBase)(this)).u_ComTxt_NumTextMeshProUGUI) != (UnityEngine.Object)(null))
					{
						num = (flag ? 18 : 2);
						break;
					}
					goto IL_0125;
				case 12:
					num2 = ((cultivationInquiryStoryInfo.BigStoryInfo.Count > 0) ? 1 : 0);
					goto IL_02f5;
				case 8:
					num7 = num5;
					num = (flag ? 14 : 13);
					break;
				case 3:
				{
					CultivationInquiryInfo cultivationInquiryInfo2 = ((CultivationCycleScriptDetailData)(cultivationCycleScriptDetailData)).InquiryInfo;
					if (cultivationInquiryInfo2 == null)
					{
						cultivationInquiryInfo = cultivationInquiryInfo2;
						num = 11;
					}
					else
					{
						cultivationInquiryInfo = cultivationInquiryInfo2;
						num = 0;
					}
					break;
				}
				case 13:
					num6 = 0;
					goto IL_0311;
				case 9:
					((GameObject)(((UnityEngine.Component)(((SelectInstancePanelBase)(this)).u_ComItem_RedPointRectTransform)).gameObject)).SetActive(((ScenarioComponentSystem.HasSurveyRewardCanReceive((CultivationCycleScriptDetailData)(cultivationCycleScriptDetailData)) ? ((byte)1) : ((byte)0))) != 0);
					return;
				case 18:
					num3 = cultivationInquiryStoryInfo.BigStoryInfo.Count;
					goto IL_0303;
				case 0:
					obj = cultivationInquiryInfo.StoryInfo;
					goto IL_02d9;
				case 16:
					flag = (byte)num4 != 0;
					if ((UnityEngine.Object)(((SelectInstancePanelBase)(this)).u_ComBtn_SurveyUIButton) != (UnityEngine.Object)(null))
					{
						num = 15;
						break;
					}
					goto IL_00b3;
				case 4:
					num = ((obj3 == null) ? 7 : 12);
					break;
				case 2:
					num3 = 0;
					goto IL_0303;
				case 7:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_02f5;
				default:
					{
						cultivationCycleScriptDetailData = _curScript as CultivationCycleScriptDetailData;
						if (cultivationCycleScriptDetailData == null)
						{
							obj = null;
							goto IL_02d9;
						}
						num = 3;
						break;
					}
					IL_0125:
					num = 1;
					break;
					IL_02d9:
					obj2 = obj;
					num = 17;
					break;
					IL_00b3:
					num = 10;
					break;
					IL_0303:
					num5 = num3;
					num = 8;
					break;
					IL_0311:
					num8 = num6;
					num = 6;
					break;
					IL_02f5:
					num4 = num2;
					num = 16;
					break;
				}
			}
		}

		private static ECultivationSurveyStatus GetSurveyStatus(int status)
		{
			if (status != 0)
			{
				int num = 3;
				while (true)
				{
					switch (num)
					{
					case 2:
						return (ECultivationSurveyStatus)(0);
					case 1:
						return (ECultivationSurveyStatus)(1);
					default:
						num = ((status != (1)) ? 0 : 1);
						break;
					case 0:
						if (status >= 2)
						{
							num = 2;
							break;
						}
						return (ECultivationSurveyStatus)2;
					}
				}
			}
			return (ECultivationSurveyStatus)2;
		}

		private static int GetSurveyCompleteCount(CultivationInquiryStoryInfo cultivationInquiryStoryInfo)
		{
			switch (0)
			{
			default:
			{
				int num = 0;
				List<CultivationInquiryBigStoryInfo>.Enumerator enumerator = cultivationInquiryStoryInfo.BigStoryInfo.GetEnumerator();
				try
				{
					while (true)
					{
						int num2 = 0;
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
								return num;
							case 2:
								num = ExprUtility.Add((num), (1));
								break;
							default:
								if (SelectInstancePanel.GetSurveyStatus((enumerator.Current.Status)) == ECultivationSurveyStatus.EYet)
								{
									num2 = 2;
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
			}
		}

		private void RefreshTabNames()
		{
			int num = 4;
			cfg.Cultivation.CCultivationChapter cCultivationChapter2 = default;
			cfg.Cultivation.CCultivationChapter cCultivationChapter = default;
			int num3 = default;
			int num2 = default;
			while (true)
			{
				int num4;
				int num5;
				switch (num)
				{
				case 5:
					num4 = 0;
					goto IL_00e8;
				default:
				{
					cfg.Cultivation.CCultivationChapter curChapter2 = _curChapter;
					if (curChapter2 == null)
					{
						cCultivationChapter2 = curChapter2;
						num = 5;
					}
					else
					{
						cCultivationChapter2 = curChapter2;
						num = 2;
					}
					break;
				}
				case 2:
					num4 = ((cfg.Cultivation.CCultivationChapter)(cCultivationChapter2)).CultivationScriptID;
					goto IL_00e8;
				case 3:
					num5 = ((cfg.Cultivation.CCultivationChapter)(cCultivationChapter)).StoryScriptID;
					goto IL_010f;
				case 1:
					num5 = 0;
					goto IL_010f;
				case 0:
				{
					string text2 = SelectInstancePanel.GetChapterScriptName((num3));
					((TMP_Text)(((SelectInstancePanelBase)(this)).u_ComTxt_CultivationNormalTextMeshProUGUI)).text = (string)(text2);
					((TMP_Text)(((SelectInstancePanelBase)(this)).u_ComTxt_CultivationSelectedTextMeshProUGUI)).text = (string)(text2);
					cfg.Cultivation.CCultivationChapter curChapter = _curChapter;
					if (curChapter == null)
					{
						cCultivationChapter = curChapter;
						num = 1;
					}
					else
					{
						cCultivationChapter = curChapter;
						num = 3;
					}
					break;
				}
				case 6:
					{
						string text = SelectInstancePanel.GetChapterScriptName((num2));
						((TMP_Text)(((SelectInstancePanelBase)(this)).u_ComTxt_StoryNormalTextMeshProUGUI)).text = (string)(text);
						((TMP_Text)(((SelectInstancePanelBase)(this)).u_ComTxt_StorySelectedTextMeshProUGUI)).text = (string)(text);
						return;
					}
					IL_00e8:
					num3 = num4;
					num = 0;
					break;
					IL_010f:
					num2 = num5;
					num = 6;
					break;
				}
			}
		}

		private static string GetChapterScriptName(int scriptID)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (scriptID <= 0)
					{
						return string.Empty;
					}
					break;
				case 1:
					return CultivationViewUtil.GetScriptName((scriptID));
				}
				num = 1;
			}
		}

		private ICultivationScriptDetailData ResolveScriptDetail(int scriptID)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (scriptID <= ExprUtility.Multiply((-1691519837), (0)))
					{
						return null;
					}
					break;
				case 0:
					return ((ScenarioComponent)(((Entity)(YIUIComponent.ClientScene)).ScenarioComp())).GetScriptDetail((scriptID));
				}
				num = 0;
			}
		}

		private void OnScriptItemClick(int index, cfg.Cultivation.CCultivationChapter chapter, Item_InstanceCompetition item, bool select)
		{
			if (chapter == null || !select)
			{
				return;
			}
			ICultivationScriptDetailData cultivationScriptDetailData = default;
						goto __obf_state_256_default;
			__obf_state_256_3:
				((SelectInstancePanel)(this)).ShowLockedTips((ICultivationScriptDetailData)(cultivationScriptDetailData));
				((YIUILoopScroll<cfg.Cultivation.CCultivationChapter, Item_InstanceCompetition>)(_scriptLoop)).RefreshCells();
				return;
			__obf_state_256_0:
				if (((ICultivationScriptDetailData)(cultivationScriptDetailData)).ScriptStatus != EnumCultivateScriptStatus.ECultivateScriptStatusLocked)
				{
					goto __obf_state_256_2;
				}
				goto IL_002a;
			__obf_state_256_default:
				cultivationScriptDetailData = ((SelectInstancePanel)(this)).ResolveScriptDetail((((cfg.Cultivation.CCultivationChapter)(chapter)).CultivationScriptID));
				if (cultivationScriptDetailData != null)
				{
					goto __obf_state_256_0;
				}
				goto IL_002a;
			__obf_state_256_2:
				{
					_curChapterIndex = index;
					_curChapter = chapter;
					_curTab = (TabMode)(0);
					((ETTask)(((SelectInstancePanel)(this)).SwitchBackgroundForChapter((cfg.Cultivation.CCultivationChapter)(chapter)))).Coroutine();
					((SelectInstancePanel)(this)).SyncToggleGroup();
					((SelectInstancePanel)(this)).RefreshTabState();
					((YIUILoopScroll<cfg.Cultivation.CCultivationChapter, Item_InstanceCompetition>)(_scriptLoop)).RefreshCells();
					((SelectInstancePanel)(this)).RefreshScriptDetail();
					((SelectInstancePanel)(this)).RefreshFastChallengeState();
					((ETTask)(((SelectInstancePanel)(this)).ViewScriptAsync((((cfg.Cultivation.CCultivationChapter)(chapter)).CultivationScriptID), (((byte)(1))) != 0))).Coroutine();
					return;
				}
			IL_002a:
				goto __obf_state_256_3;


		}

		private void OnCommissionClaimableChanged()
		{
			((SelectInstancePanel)(this)).RefreshFastChallengeState();
		}

		private void RefreshFastChallengeState()
		{
			int num = 7;
			int num2 = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				case 2:
				{
					EBtn_State eBtn_State = SelectInstancePanel.ResolveCommissionBtnState((num2));
					((SelectInstancePanelBase)(this)).ApplyStateBtn_State((SelectInstancePanelBase.EBtn_State)((int)eBtn_State));
					((SelectInstancePanel)(this)).RefreshCommissionBtnText((SelectInstancePanelBase.EBtn_State)((int)eBtn_State));
					if (_selectionReady)
					{
						num = 1;
						break;
					}
					return;
				}
				case 6:
					num3 = 0;
					goto IL_011e;
				case 1:
					if (_guideDisplayPhase == (GuideDisplayPhase)2)
					{
						num = 4;
						break;
					}
					return;
				case 5:
					((SelectInstancePanel)(this)).TryTriggerCommissionGuide();
					return;
				case 4:
					if (((UIBase)(this)).ActiveSelf)
					{
						num = 3;
						break;
					}
					return;
				case 0:
					num3 = ((cfg.Cultivation.CCultivationChapter)(_curChapter)).CultivationScriptID;
					goto IL_011e;
				case 3:
					if (!((SelectInstancePanel)(this)).IsGrandSlam)
					{
						num = 5;
						break;
					}
					return;
				default:
					{
						num = ((_curChapter != null) ? 0 : 6);
						break;
					}
					IL_011e:
					num2 = num3;
					num = 2;
					break;
				}
			}
		}

		private static EBtn_State ResolveCommissionBtnState(int scriptID)
		{
			EnumCommissionStatus enumCommissionStatus = default;
			ScenarioComponent scenarioComponent = default;
						goto __obf_state_257_default;
			__obf_state_257_1:
				return (EBtn_State)(1);
			__obf_state_257_3:
				if (enumCommissionStatus != (EnumCommissionStatus)3)
				{
					goto __obf_state_257_5;
				}
				goto IL_007b;
			__obf_state_257_6:
				if (enumCommissionStatus != (EnumCommissionStatus)2)
				{
					goto __obf_state_257_3;
				}
				goto IL_007b;
			__obf_state_257_4:
				enumCommissionStatus = ((ScenarioComponent)(scenarioComponent)).GetCommissionState((scriptID));
				if (enumCommissionStatus == (EnumCommissionStatus)ExprUtility.Xor((-2097817526), (-2097817525)))
				{
					return (EBtn_State)2;
				}
				goto __obf_state_257_6;
			__obf_state_257_0:
				if (((ScenarioComponent)(scenarioComponent)).IsCommissionUnlocked((scriptID)))
				{
					goto __obf_state_257_4;
				}
				goto IL_00f9;
			__obf_state_257_default:
				scenarioComponent = ((Entity)(YIUIComponent.ClientScene)).ScenarioComp();
				if (scriptID > ExprUtility.Multiply((-1691519837), (0)) && scenarioComponent != null)
				{
					goto __obf_state_257_0;
				}
				goto IL_00f9;
			__obf_state_257_5:
				{
					return (EBtn_State)(0);
				}
			IL_007b:
				return (EBtn_State)3;
			IL_00f9:
				goto __obf_state_257_1;


		}

		private void RefreshCommissionBtnText(EBtn_State btnState)
		{
			int num = 1;
			int num2 = default;
			string text = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					num2 = ExprUtility.Multiply((-1669488139), (273617946));
					goto IL_009f;
				case 3:
					num2 = 300771;
					goto IL_009f;
				case 6:
					num2 = ExprUtility.Xor((-840098173), (-840333213));
					goto IL_009f;
				case 2:
					text = Lang.GetText((num2), (((byte)(0))) != 0);
					if (text == null)
					{
						text = string.Empty;
					}
					num = 0;
					break;
				default:
					num = ExprUtility.Subtract(((int)btnState), (ExprUtility.Xor((-2097817526), (-2097817525)))) switch
					{
						2 => 4, 
						1 => 5, 
						0 => 3, 
						_ => 6, 
					};
					break;
				case 5:
					num2 = 300769;
					goto IL_009f;
				case 0:
					{
						((TMP_Text)(((SelectInstancePanelBase)(this)).u_ComTxt_BtnTextMeshProUGUI)).text = (string)(text);
						return;
					}
					IL_009f:
					num = 2;
					break;
				}
			}
		}

		private static void ShowCommissionLockedTips(int scriptID)
		{
			cfg.Cultivation.CCultivationScript cCultivationScript = default;
			cfg.Cultivation.ScriptUnlockTask scriptUnlockTask = default;
						goto __obf_state_258_default;
			__obf_state_258_default:
				cCultivationScript = ((cfg.Cultivation.TbCultivationScript)(((Tables)(CfgManager.tables)).TbCultivationScript)).GetOrDefault((scriptID));
				if (cCultivationScript == null)
				{
					return;
				}
				goto __obf_state_258_0;
			__obf_state_258_0:
				if (((cfg.Cultivation.CCultivationScript)(cCultivationScript)).ScriptCommissionUnlockTaskList == null)
				{
					return;
				}
				goto __obf_state_258_2;
			__obf_state_258_2:
				if (((cfg.Cultivation.CCultivationScript)(cCultivationScript)).ScriptCommissionUnlockTaskList.Count == 0)
				{
					return;
				}
				goto __obf_state_258_1;
			__obf_state_258_1:
				scriptUnlockTask = ((cfg.Cultivation.CCultivationScript)(cCultivationScript)).ScriptCommissionUnlockTaskList[0];
				if (scriptUnlockTask != null)
				{
					goto __obf_state_258_3;
				}
				return;
			__obf_state_258_3:
				if (((cfg.Cultivation.ScriptUnlockTask)(scriptUnlockTask)).TextID <= ExprUtility.Multiply((-1691519837), (0)))
				{
					return;
				}
				goto __obf_state_258_4;
			__obf_state_258_4:
				SelectInstancePanel.ShowUnlockConditionTips((string)(Lang.GetText((((cfg.Cultivation.ScriptUnlockTask)(scriptUnlockTask)).TextID), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0)));
				return;


		}

		[AsyncStateMachine(typeof(<OpenCommissionSettlement>d__96))]
		private unsafe ETTask OpenCommissionSettlement(int scriptID, EnumCommissionStatus state)
		{
			<OpenCommissionSettlement>d__96 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.scriptID = scriptID;
			obj.state = state;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void ShowLockedTips(ICultivationScriptDetailData data)
		{
			int num = 2;
			string text = default;
			while (true)
			{
				switch (num)
				{
				case 1:
				{
					int num2 = 0;
					int num3 = 0;
					TraceRt.ViewEnter((42789547));
					UIHelper.ShowTips((string)("该赛程尚未解锁"), (TipsMode)(num2), (num3));
					TraceRt.ViewExit();
					return;
				}
				default:
					text = SelectInstanceUtils.GetUnlockConditionText((ICultivationScriptDetailData)(data));
					num = ((!string.IsNullOrEmpty(text)) ? 0 : 1);
					break;
				case 0:
					SelectInstancePanel.ShowUnlockConditionTips((string)(text));
					return;
				}
			}
		}

		private static void ShowUnlockConditionTips(string content)
		{
			ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
			Scene clientScene = YIUIComponent.ClientScene;
			Evt_ShowUIPanel<CommonBigTipsData> evt_ShowUIPanel = new Evt_ShowUIPanel<CommonBigTipsData>
			{
				PanelName = "CommonBigTipsPanel",
				p1 = new CommonBigTipsData
				{
					Content = content,
					ShowLock = ((byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0)
				}
			};
			TraceRt.ViewEnter((194038583));
			((ET.EventSystem)(eventSystem)).Publish((Scene)(clientScene), (evt_ShowUIPanel));
			TraceRt.ViewExit();
		}

		private void RenderScriptItem(int index, cfg.Cultivation.CCultivationChapter chapter, Item_InstanceCompetition item, bool select)
		{
			int num = 5;
			Scene scene = default;
			bool flag2 = default;
			int num5 = default;
			ScenarioComponent scenarioComponent = default;
			ICultivationScriptDetailData cultivationScriptDetailData = default;
			object obj2 = default;
			int num2 = default;
			while (true)
			{
				object obj;
				int num3;
				int num4;
				switch (num)
				{
				case 6:
					obj = ((Entity)(scene)).ScenarioComp();
					goto IL_0183;
				case 9:
				{
					flag2 = (byte)num5 != 0;
					Scene clientScene = YIUIComponent.ClientScene;
					if (clientScene == null)
					{
						scene = clientScene;
						num = 1;
					}
					else
					{
						scene = clientScene;
						num = 6;
					}
					break;
				}
				case 1:
					obj = null;
					goto IL_0183;
				case 8:
					num = (((ScenarioComponent)(scenarioComponent)).HasNewScriptRedPoint((cfg.Cultivation.CCultivationChapter)(chapter)) ? 2 : 4);
					break;
				case 4:
					num3 = (((ScenarioComponent)(scenarioComponent)).HasSurveyRewardCanReceive((cfg.Cultivation.CCultivationChapter)(chapter)) ? 1 : 0);
					goto IL_0191;
				case 2:
					num3 = 1;
					goto IL_0191;
				case 7:
					num4 = ((((ICultivationScriptDetailData)(cultivationScriptDetailData)).ScriptStatus == (EnumCultivateScriptStatus)(0)) ? 1 : 0);
					goto IL_0159;
				case 10:
					scenarioComponent = (ScenarioComponent)obj2;
					num = ((scenarioComponent == null) ? 3 : 8);
					break;
				case 11:
					num4 = 1;
					goto IL_0159;
				case 3:
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0191;
				default:
					cultivationScriptDetailData = ((SelectInstancePanel)(this)).ResolveScriptDetail((((cfg.Cultivation.CCultivationChapter)(chapter)).CultivationScriptID));
					num = ((cultivationScriptDetailData != null) ? 7 : 11);
					break;
				case 0:
					{
						bool flag = (byte)num2 != 0;
						((Item_InstanceCompetition)(item)).SetData((cfg.Cultivation.CCultivationChapter)(chapter), (index), (((index == _curChapterIndex) ? ((byte)1) : ((byte)0))) != 0, ((flag2 ? ((byte)1) : ((byte)0))) != 0, ((flag ? ((byte)1) : ((byte)0))) != 0, ((_scriptAnimReplay ? ((byte)1) : ((byte)0))) != 0);
						return;
					}
					IL_0183:
					obj2 = obj;
					num = 10;
					break;
					IL_0159:
					num5 = num4;
					num = 9;
					break;
					IL_0191:
					num2 = num3;
					num = 0;
					break;
				}
			}
		}

		private void RenderRewardItem(int index, CScriptRewardPreview data, Item_InstanceReward item, bool select)
		{
			((Item_InstanceReward)(item)).SetData((CScriptRewardPreview)(data));
			((Item_InstanceReward)(item)).SetClickCallback((Action<CScriptRewardPreview, Item_InstanceReward>)(new Action<CScriptRewardPreview, Item_InstanceReward>(OnClickRewardItem)));
			((Item_InstanceRewardBase)(item)).u_ComBtn_RewardUIButton.btnAudioId = 30040;
		}

		private void OnClickRewardItem(CScriptRewardPreview data, Item_InstanceReward item)
		{
			if (data == null || item == null)
			{
				return;
			}
			string text = default;
			string text2 = default;
						goto __obf_state_259_default;
			__obf_state_259_default:
				text = Lang.GetText((((CScriptRewardPreview)(data)).NameTextID), (((byte)(0))) != 0);
				text2 = Lang.GetText((((CScriptRewardPreview)(data)).DescTextID), (((byte)(0))) != 0);
				if (string.IsNullOrEmpty(text))
				{
					goto __obf_state_259_1;
				}
				goto IL_0027;
			__obf_state_259_1:
				if (string.IsNullOrEmpty(text2))
				{
					return;
				}
				goto IL_0027;
			__obf_state_259_2:
				{
					((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<Panel_CommonStatusTipsPanel, Panel_CommonStatusTipsPanelData>((Panel_CommonStatusTipsPanelData)(new Panel_CommonStatusTipsPanelData
					{
						target = item.OwnerRectTransform,
						arrow = (CommonStatusTips.ArrowDirection)2,
						offset = new Vector2(1913848805, 2011855265),
						title = text,
						desc = text2
					}), (EWindowOpenOption)(0)))).Coroutine();
					return;
				}
			IL_0027:
				goto __obf_state_259_2;


		}

		private void RefreshDetail()
		{
			int num = 10;
			GameObject gameObject3 = default;
			ICultivationScriptDetailData cultivationScriptDetailData = default;
			int num3 = default;
			cfg.Cultivation.CCultivationScript cCultivationScript = default;
			TextMeshProUGUI textMeshProUGUI2 = default;
			TextMeshProUGUI textMeshProUGUI3 = default;
			object obj = default;
			GameObject gameObject = default;
			int num2 = default;
			while (true)
			{
				GameObject gameObject4;
				int num4;
				TextMeshProUGUI textMeshProUGUI;
				string text;
				switch (num)
				{
				case 2:
					gameObject4 = gameObject3;
					num4 = 1;
					goto IL_027e;
				case 5:
					gameObject4 = gameObject3;
					num4 = ((((ICultivationScriptDetailData)(cultivationScriptDetailData)).ScriptStatus == (EnumCultivateScriptStatus)(0)) ? 1 : 0);
					goto IL_027e;
				case 0:
				{
					((TMP_Text)(((SelectInstancePanelBase)(this)).u_ComTxt_TitleTextMeshProUGUI)).text = (string)(CultivationViewUtil.GetScriptName((num3)));
					cCultivationScript = ((cfg.Cultivation.TbCultivationScript)(((Tables)(CfgManager.tables)).TbCultivationScript)).GetOrDefault((num3));
					TextMeshProUGUI textMeshProUGUI4 = ((SelectInstancePanelBase)(this)).u_ComTxt_ContentTextMeshProUGUI;
					if (cCultivationScript == null)
					{
						textMeshProUGUI2 = textMeshProUGUI4;
						num = 3;
					}
					else
					{
						textMeshProUGUI2 = textMeshProUGUI4;
						num = 7;
					}
					break;
				}
				case 3:
					textMeshProUGUI = textMeshProUGUI2;
					text = string.Empty;
					goto IL_0255;
				default:
					((SelectInstancePanel)(this)).RefreshConsume();
					num3 = ((SelectInstancePanel)(this)).CurScriptID;
					num = ((num3 > 0) ? 0 : 4);
					break;
				case 9:
				{
					cultivationScriptDetailData = ((SelectInstancePanel)(this)).ResolveScriptDetail((((cfg.Cultivation.CCultivationChapter)(_curChapter)).StoryScriptID));
					GameObject gameObject2 = ((UnityEngine.Component)(((SelectInstancePanelBase)(this)).u_ComItem_CommonLockRectTransform)).gameObject;
					if (cultivationScriptDetailData != null)
					{
						gameObject3 = gameObject2;
						num = 5;
					}
					else
					{
						gameObject3 = gameObject2;
						num = 2;
					}
					break;
				}
				case 4:
					((TMP_Text)(((SelectInstancePanelBase)(this)).u_ComTxt_TitleTextMeshProUGUI)).text = (string)(string.Empty);
					((TMP_Text)(((SelectInstancePanelBase)(this)).u_ComTxt_ContentTextMeshProUGUI)).text = (string)(string.Empty);
					((GameObject)(((UnityEngine.Component)(((SelectInstancePanelBase)(this)).u_ComItem_CommonLockRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
					return;
				case 6:
					((GameObject)(((UnityEngine.Component)(((SelectInstancePanelBase)(this)).u_ComItem_CommonLockRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
					return;
				case 8:
					((TMP_Text)(textMeshProUGUI3)).text = (string)(obj);
					num = (((SelectInstancePanel)(this)).IsGrandSlam ? 6 : 9);
					break;
				case 7:
					textMeshProUGUI = textMeshProUGUI2;
					text = Lang.GetText((((cfg.Cultivation.CCultivationScript)(cCultivationScript)).Desc), (((byte)(0))) != 0);
					goto IL_0255;
				case 1:
					{
						((GameObject)(gameObject)).SetActive((((byte)num2)) != 0);
						return;
					}
					IL_0255:
					obj = text;
					textMeshProUGUI3 = textMeshProUGUI;
					num = 8;
					break;
					IL_027e:
					num2 = num4;
					gameObject = gameObject4;
					num = 1;
					break;
				}
			}
		}

		private void RefreshConsume()
		{
			int num = 3;
			int num3 = default;
			int num2 = default;
			while (true)
			{
				int num4;
				switch (num)
				{
				case 0:
					num4 = 1;
					goto IL_00cc;
				case 2:
					num4 = ((((((ICultivationScriptDetailData)(_curScript)).StartCount > ExprUtility.Multiply((-1691519837), (0))) ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0))) ? 1 : 0);
					goto IL_00cc;
				default:
					num3 = ((SelectInstancePanel)(this)).CurScriptID;
					((Item_Consume)(((SelectInstancePanelBase)(this)).u_UIItem_Consume)).SetData((num3), (((byte)(0))) != 0, (((byte)(0))) != 0);
					num = ((_curScript == null) ? 0 : 2);
					break;
				case 1:
					{
						bool flag = (byte)num2 != 0;
						((Item_Consume)(((SelectInstancePanelBase)(this)).u_UIItem_Consume_Main)).SetData((num3), (((byte)(0))) != 0, ((flag ? ((byte)1) : ((byte)0))) != 0);
						((UIBase)(((SelectInstancePanelBase)(this)).u_UIItem_RedTips_Small)).SetActive(((flag ? ((byte)1) : ((byte)0))) != 0);
						return;
					}
					IL_00cc:
					num2 = num4;
					num = 1;
					break;
				}
			}
		}

		private void RefreshReward()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 3:
					((YIUILoopScroll<CScriptRewardPreview, Item_InstanceReward>)(_rewardLoop)).SetDataRefresh((IList<CScriptRewardPreview>)(new List<CScriptRewardPreview>()));
					return;
				default:
					num = ((!((SelectInstancePanel)(this)).IsGrandSlam) ? 0 : 4);
					break;
				case 0:
					num = ((_curScript == null) ? 3 : 2);
					break;
				case 4:
					((YIUILoopScroll<CScriptRewardPreview, Item_InstanceReward>)(_rewardLoop)).SetDataRefresh((IList<CScriptRewardPreview>)(SelectInstanceUtils.GetRewardPreviews((_grandSlamScriptID), (cfg.Cultivation.EScriptType)(2))));
					return;
				case 2:
				{
					List<CScriptRewardPreview> list = SelectInstanceUtils.GetRewardPreviews((((ICultivationScriptDetailData)(_curScript)).ScriptID), (cfg.Cultivation.EScriptType)((int)((ICultivationScriptDetailData)(_curScript)).ScriptType));
					((YIUILoopScroll<CScriptRewardPreview, Item_InstanceReward>)(_rewardLoop)).SetDataRefresh((IList<CScriptRewardPreview>)(list));
					return;
				}
				}
			}
		}

		private void EnterScript(int scriptID)
		{
			int num = 3;
			int num4 = default;
			DungeonGuideFlow dungeonGuideFlow = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 1:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00fd;
				default:
					num = ((_chapterList.Count > ExprUtility.Multiply((-1691519837), (0))) ? 4 : 1);
					break;
				case 5:
				{
					int num3 = num4;
					dungeonGuideFlow = DungeonNewbieGuide.ResolveEnterGuideFlow((scriptID), (num3));
					num = ((dungeonGuideFlow != null) ? 2 : 0);
					break;
				}
				case 4:
					num2 = ((cfg.Cultivation.CCultivationChapter)(_chapterList[0])).CultivationScriptID;
					goto IL_00fd;
				case 2:
					((ETTask)(DungeonPrepFlow.Enter((scriptID), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (((byte)(0))) != 0, (DungeonGuideFlow)(dungeonGuideFlow), (CommissionAgainLineup)(null)))).Coroutine();
					return;
				case 0:
					{
						((SelectInstancePanel)(this)).EnterDungeonPrep((scriptID), (((byte)(0))) != 0);
						return;
					}
					IL_00fd:
					num4 = num2;
					num = 5;
					break;
				}
			}
		}

		private void EnterDungeonPrep(int scriptID, bool isMatchCommission)
		{
			((ETTask)(((SelectInstancePanel)(this)).EnterDungeonPrepAsync((scriptID), ((isMatchCommission ? ((byte)1) : ((byte)0))) != 0))).Coroutine();
		}

		[AsyncStateMachine(typeof(<EnterDungeonPrepAsync>d__107))]
		private unsafe ETTask EnterDungeonPrepAsync(int scriptID, bool isMatchCommission)
		{
			<EnterDungeonPrepAsync>d__107 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.scriptID = scriptID;
			obj.isMatchCommission = isMatchCommission;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void OnClickBack()
		{
			int num = 4;
			SystemBGMDomainManager systemBGMDomainManager3 = default;
			SystemBGMDomainManager systemBGMDomainManager = default;
			int num2 = default;
			while (true)
			{
				SystemBGMDomainManager systemBGMDomainManager2;
				int num3;
				switch (num)
				{
				case 1:
					systemBGMDomainManager2 = systemBGMDomainManager3;
					num3 = ExprUtility.Add((211491680), (-211491641));
					goto IL_015b;
				case 2:
				{
					Scene clientScene = YIUIComponent.ClientScene;
					TraceRt.ViewEnter((ExprUtility.Multiply((-568839329), (-1979660469))));
					ETTask eTTask = SystemDomainChangeHelper.GotoLobbyAsync((Scene)(clientScene), (string)(""));
					TraceRt.ViewExit();
					((ETTask)(eTTask)).Coroutine();
					return;
				}
				case 0:
					systemBGMDomainManager2 = systemBGMDomainManager3;
					num3 = 38;
					goto IL_015b;
				case 5:
					((SystemBGMDomainManager)(systemBGMDomainManager)).LeaveSystem((ESystemType)(num2));
					num = (((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).HasOpened((string)("EnterInstancePanel"), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0) ? 3 : 2);
					continue;
				case 3:
					{
						((BasePanel)(this)).Close((((byte)(1))) != 0, (((byte)(0))) != 0, (EWindowCloseOption)(ExprUtility.Multiply((-1691519837), (0))));
						return;
					}
					IL_015b:
					num2 = num3;
					systemBGMDomainManager = systemBGMDomainManager2;
					num = 5;
					continue;
				}
				ScenarioComponent scenarioComponent = ((Entity)(YIUIComponent.ClientScene)).ScenarioComp();
				((ScenarioComponent)(scenarioComponent)).SetStartupScript((0));
				((ScenarioComponent)(scenarioComponent)).SetMatchCommission((((byte)(0))) != 0);
				SystemBGMDomainManager systemBGMDomainManager4 = StandardSingleton<SystemBGMDomainManager>.Instance;
				if (!((SelectInstancePanel)(this)).IsGrandSlam)
				{
					systemBGMDomainManager3 = systemBGMDomainManager4;
					num = 0;
				}
				else
				{
					systemBGMDomainManager3 = systemBGMDomainManager4;
					num = 1;
				}
			}
		}

		static SelectInstancePanel()
		{
			string[] array = new string[3];
			array[0] = "UI_SelectInstanceBackground_ToGirlGroup";
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = "UI_SelectInstanceBackground_ToCultivate";
			array[2] = "UI_SelectInstanceBackground_RegionExit";
			BgTransitionClips = array;
		}
	}
}
