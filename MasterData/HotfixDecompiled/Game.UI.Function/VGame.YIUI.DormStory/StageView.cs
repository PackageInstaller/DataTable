namespace VGame.YIUI.DormStory
{
	public sealed class StageView : StageViewBase, IYIUIOpen<cfg.ip_character.IPCharacterEnum>, IYIUIOpen
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnOpen>d__17 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public StageView <>4__this;

			public cfg.ip_character.IPCharacterEnum ip;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				StageView stageView = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num == 0) ? 0 : 3);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_010c;
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							stageView._ipCharacterEnum = ip;
							stageView._component.CurrentIP = ip;
							eTTask = ((ETTask)(((StageView)(stageView)).RefreshViewAsync())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_010c;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								flag = (byte)(1) != 0;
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
		private struct <OnOpen>d__18 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public StageView <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				StageView stageView = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num == 0) ? 1 : 5);
					ETTask<bool> eTTask = default;
					cfg.ip_character.IPCharacterEnum iPCharacterEnum = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							eTTask = ((ETTask<bool>)(((StageView)(stageView)).OnOpen((cfg.ip_character.IPCharacterEnum)((int)iPCharacterEnum)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_00f6;
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							iPCharacterEnum = ((DormitoryComponent)(((Entity)(YIUIComponent.ClientScene)).DormitoryComp())).GetCurrentDormCharacter();
							num2 = ((iPCharacterEnum == cfg.ip_character.IPCharacterEnum.None) ? 4 : 0);
							continue;
						case 1:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00f6;
						case 4:
							flag = (byte)(0) != 0;
							break;
						case 2:
							{
								flag = ((ETTask<bool>)(eTTask)).GetResult();
								break;
							}
							IL_00f6:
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
		private struct <OnReviewStageStory>d__28 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public MemoryFragDisplayData data;

			public StageView <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				StageView stageView = <>4__this;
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
							if (data != null)
							{
								num2 = 4;
								continue;
							}
							break;
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0099;
						case 4:
							eTTask = ((ETTask)(DormStoryReviewHelper.Play((data.StoryId), (cfg.ip_character.IPCharacterEnum)((int)stageView._ipCharacterEnum), (data.BranchId)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_0099;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0099:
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
		private struct <OnStageReviewPopupCallback>d__30 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Func<ETTask> close;

			public MessageBoxStyle style;

			public StageView <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				StageView stageView = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 8 : 4);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 7:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							((ETTask)(eTTask)).GetResult();
							break;
						case 1:
							eTTask = ((ETTask)(close())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_0204;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 6:
							eTTask = ((ETTask)(((StageView)(stageView)).OnReviewStageStory((MemoryFragDisplayData)(stageView._pendingFragData)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 7;
								continue;
							}
							goto IL_00ef;
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00ef;
						default:
							num2 = ((num != (1)) ? 1 : 3);
							continue;
						case 5:
							((ETTask)(eTTask)).GetResult();
							if (style == (MessageBoxStyle)(1))
							{
								num2 = 6;
								continue;
							}
							break;
						case 4:
							{
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0204;
							}
							IL_0204:
							num2 = 5;
							continue;
							IL_00ef:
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OpenReviewPopup>d__26 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public MemoryFragDisplayData data;

			public StageView <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				StageView stageView = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 1 : 0);
					PlotRecapPopupData plotRecapPopupData7 = default;
					PlotRecapPopupData plotRecapPopupData6 = default;
					PlotRecapPopupData plotRecapPopupData9 = default;
					PlotRecapPopupData plotRecapPopupData11 = default;
					PersonalStoryDisplayData personalStoryDisplayData6 = default;
					PersonalStoryDisplayData personalStoryDisplayData7 = default;
					object storyTitle = default;
					ETTask eTTask = default;
					PlotRecapPopupData plotRecapPopupData2 = default;
					PlotRecapPopupData plotRecapPopupData4 = default;
					PersonalStoryDisplayData personalStoryDisplayData2 = default;
					PersonalStoryDisplayData personalStoryDisplayData4 = default;
					PlotRecapPopupData plotRecapPopupData15 = default;
					PlotRecapPopupData plotRecapPopupData13 = default;
					object title = default;
					while (true)
					{
						PlotRecapPopupData plotRecapPopupData16;
						PlotRecapPopupData plotRecapPopupData14;
						string text2;
						PlotRecapPopupData plotRecapPopupData;
						PlotRecapPopupData plotRecapPopupData3;
						PersonalStoryDisplayData personalStoryDisplayData;
						PersonalStoryDisplayData personalStoryDisplayData3;
						string text;
						switch (num2)
						{
						case 6:
							plotRecapPopupData16 = plotRecapPopupData7;
							plotRecapPopupData14 = plotRecapPopupData6;
							text2 = Lang.GetText((data.StoryTitle), (((byte)(0))) != 0);
							goto IL_0307;
						case 4:
						{
							PlotRecapPopupData plotRecapPopupData8 = plotRecapPopupData9;
							PlotRecapPopupData plotRecapPopupData10 = plotRecapPopupData11;
							PersonalStoryDisplayData personalStoryDisplayData5 = personalStoryDisplayData6;
							personalStoryDisplayData7.StoryTitle = (string)storyTitle;
							personalStoryDisplayData5.Icon = data.Icon;
							personalStoryDisplayData5.IP = stageView._ipCharacterEnum;
							plotRecapPopupData10.DisplayData = personalStoryDisplayData5;
							plotRecapPopupData8.TwoMode = (PlotInfoPopUpViewBase.ETwomodes)(1);
							plotRecapPopupData8.ShowTitleIcon = (byte)(0) != 0;
							plotRecapPopupData8.OkLabel = "回看";
							plotRecapPopupData8.CancelLabel = "取消";
							plotRecapPopupData8.Callback = stageView.OnStageReviewPopupCallback;
							PlotRecapPopupData plotRecapPopupData12 = plotRecapPopupData8;
							eTTask = ((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<PlotRecapPopupPanel, PlotRecapPopupData>((PlotRecapPopupData)(plotRecapPopupData12), (EWindowOpenOption)(0)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_016a;
						}
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_016a;
						case 9:
							plotRecapPopupData16 = plotRecapPopupData7;
							plotRecapPopupData14 = plotRecapPopupData6;
							text2 = string.Empty;
							goto IL_0307;
						case 8:
							plotRecapPopupData = plotRecapPopupData2;
							plotRecapPopupData3 = plotRecapPopupData4;
							personalStoryDisplayData = personalStoryDisplayData2;
							personalStoryDisplayData3 = personalStoryDisplayData4;
							text = Lang.GetText((data.StoryTitle), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
							goto IL_0341;
						case 2:
						{
							PlotRecapPopupData plotRecapPopupData17 = plotRecapPopupData15;
							plotRecapPopupData13.Title = (string)title;
							plotRecapPopupData17.Style = (MessageBoxStyle)7;
							plotRecapPopupData17.PopupState = (CommonPopupState)(1);
							plotRecapPopupData17.Mode = (PlotRecapPopupData.EContentMode)(1);
							PersonalStoryDisplayData personalStoryDisplayData8 = new PersonalStoryDisplayData
							{
								StoryId = data.StoryId,
								ArchiveStoryId = data.StoryId,
								BranchId = data.BranchId
							};
							if (data.StoryTitle <= 0)
							{
								personalStoryDisplayData4 = personalStoryDisplayData8;
								personalStoryDisplayData2 = personalStoryDisplayData8;
								plotRecapPopupData4 = plotRecapPopupData17;
								plotRecapPopupData2 = plotRecapPopupData17;
								num2 = 5;
							}
							else
							{
								personalStoryDisplayData4 = personalStoryDisplayData8;
								personalStoryDisplayData2 = personalStoryDisplayData8;
								plotRecapPopupData4 = plotRecapPopupData17;
								plotRecapPopupData2 = plotRecapPopupData17;
								num2 = 8;
							}
							continue;
						}
						default:
						{
							PlotRecapPopupData plotRecapPopupData5 = new PlotRecapPopupData();
							if (data.StoryTitle <= 0)
							{
								plotRecapPopupData6 = plotRecapPopupData5;
								plotRecapPopupData7 = plotRecapPopupData5;
								num2 = 9;
							}
							else
							{
								plotRecapPopupData6 = plotRecapPopupData5;
								plotRecapPopupData7 = plotRecapPopupData5;
								num2 = 6;
							}
							continue;
						}
						case 5:
							plotRecapPopupData = plotRecapPopupData2;
							plotRecapPopupData3 = plotRecapPopupData4;
							personalStoryDisplayData = personalStoryDisplayData2;
							personalStoryDisplayData3 = personalStoryDisplayData4;
							text = string.Empty;
							goto IL_0341;
						case 3:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 7:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0307:
							title = text2;
							plotRecapPopupData13 = plotRecapPopupData14;
							plotRecapPopupData15 = plotRecapPopupData16;
							num2 = 2;
							continue;
							IL_016a:
							num2 = 7;
							continue;
							IL_0341:
							storyTitle = text;
							personalStoryDisplayData7 = personalStoryDisplayData3;
							personalStoryDisplayData6 = personalStoryDisplayData;
							plotRecapPopupData11 = plotRecapPopupData3;
							plotRecapPopupData9 = plotRecapPopupData;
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
		private struct <RefreshViewAsync>d__19 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public StageView <>4__this;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				StageView stageView = <>4__this;
				try
				{
					int num = 2;
					while (true)
					{
						switch (num)
						{
						default:
							stageView._plot = StageView.FindStagePlot((cfg.ip_character.IPCharacterEnum)((int)stageView._ipCharacterEnum));
							num = ((stageView._plot != null) ? 0 : 1);
							continue;
						case 1:
							stageView._currentIndex = 0;
							stageView._displayList.Clear();
							((YIUILoopScroll<MemoryFragDisplayData, StageItem>)(stageView._loopScroll)).SetDataRefresh((IList<MemoryFragDisplayData>)(stageView._displayList));
							((StageView)(stageView)).NotifyPanelEmpty((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
							break;
						case 0:
							((StageView)(stageView)).CacheStageTags();
							((StageView)(stageView)).LoadProgressFromCache();
							((StageView)(stageView)).RefreshList();
							break;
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

		private cfg.ip_character.IPCharacterEnum _ipCharacterEnum;

		private YIUI_DormStoryComponent _component;

		private YIUILoopScroll<MemoryFragDisplayData, StageItem> _loopScroll;

		private readonly List<MemoryFragDisplayData> _displayList = new List<MemoryFragDisplayData>();

		private readonly List<TagType> _stageTags = new List<TagType>();

		private CPlotProgress _plot;

		private StoryArchiveProgressData _progressData;

		private MemoryFragDisplayData _pendingFragData;

		private int _currentIndex;

		private const float SwipeThreshold = 80f;

		private const float PageTime = 0.25f;

		public bool HasContent { get; private set; } = (byte)(1) != 0;

		protected override void Initialize()
		{
			YIUIComponent instance = YIUIComponent.Instance;
			TraceRt.ViewEnter((ExprUtility.Xor((-1437837832), (-1359233753))));
			YIUI_DormStoryComponent component = ((Entity)(instance)).GetOrAddComponent<YIUI_DormStoryComponent>();
			TraceRt.ViewExit();
			_component = component;
			_loopScroll = new YIUILoopScroll<MemoryFragDisplayData, StageItem>(((StageViewBase)(this)).u_ComSnapLoopScrollHorizontalSnapLoopHorizontalScrollRect, ItemRenderer);
			((YIUILoopScroll<MemoryFragDisplayData, StageItem>)(_loopScroll)).SetOnClickInfo((string)("u_EventClick"), (YIUILoopScroll<MemoryFragDisplayData, StageItem>.OnClickItemEvent)(new YIUILoopScroll<MemoryFragDisplayData, StageItem>.OnClickItemEvent(OnItemClick)));
			((YIUILoopScroll<MemoryFragDisplayData, StageItem>)(_loopScroll)).CanDrag = (((byte)(0))) != 0;
			((SnapLoopHorizontalScrollRect)(((StageViewBase)(this)).u_ComSnapLoopScrollHorizontalSnapLoopHorizontalScrollRect)).SnapSettings.Enable = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			((UnityEngine.UI.YIUILoopScrollRect.LoopScrollRectBase)(((StageViewBase)(this)).u_ComSnapLoopScrollHorizontalSnapLoopHorizontalScrollRect)).SetOnEndDragCB((Action<PointerEventData>)(new Action<PointerEventData>(OnStageEndDrag)));
		}

		private void OnStageEndDrag(PointerEventData eventData)
		{
			int num = 4;
			int num8 = default;
			int num7 = default;
			int num2 = default;
			int num4 = default;
			float num3 = default;
			while (true)
			{
				int num5;
				int num6;
				switch (num)
				{
				case 3:
					num2 = num8 + num7;
					num2 = Mathf.Clamp((num2), (0), (_displayList.Count - ExprUtility.Xor((-2097817526), (-2097817525))));
					if (num2 == _currentIndex)
					{
						return;
					}
					num = 2;
					break;
				case 0:
					num5 = num4;
					num6 = -1;
					goto IL_0102;
				default:
					num3 = ((PointerEventData)(eventData)).position.x - ((PointerEventData)(eventData)).pressPosition.x;
					if (!(Mathf.Abs((num3)) < -943444452))
					{
						num = 1;
						break;
					}
					return;
				case 5:
					num5 = num4;
					num6 = 1;
					goto IL_0102;
				case 1:
				{
					int currentIndex = _currentIndex;
					if (!(num3 < 1913848805))
					{
						num4 = currentIndex;
						num = 0;
					}
					else
					{
						num4 = currentIndex;
						num = 5;
					}
					break;
				}
				case 2:
					{
						_currentIndex = num2;
						((SnapScrollController)(((SnapLoopHorizontalScrollRect)(((StageViewBase)(this)).u_ComSnapLoopScrollHorizontalSnapLoopHorizontalScrollRect)).SnapController)).StartDriveToDataIndex((_currentIndex), (645235676), (System.Action)(null));
						return;
					}
					IL_0102:
					num7 = num6;
					num8 = num5;
					num = 3;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<OnOpen>d__17))]
		public unsafe ETTask<bool> OnOpen(cfg.ip_character.IPCharacterEnum ip)
		{
			<OnOpen>d__17 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.ip = ip;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnOpen>d__18))]
		protected unsafe override ETTask<bool> OnOpen()
		{
			<OnOpen>d__18 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<RefreshViewAsync>d__19))]
		private unsafe ETTask RefreshViewAsync()
		{
			<RefreshViewAsync>d__19 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void CacheStageTags()
		{
			int num = 3;
			CPlotProgress cPlotProgress = default;
			int num2 = default;
			object obj2 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				default:
				{
					_stageTags.Clear();
					CPlotProgress plot = _plot;
					if (plot == null)
					{
						cPlotProgress = plot;
						num = 0;
					}
					else
					{
						cPlotProgress = plot;
						num = 5;
					}
					continue;
				}
				case 4:
					if (num2 < ((CPlotProgress)(_plot)).TagList.Count)
					{
						num = 1;
						continue;
					}
					return;
				case 6:
					if (obj2 == null)
					{
						return;
					}
					num = 2;
					continue;
				case 0:
					obj = null;
					break;
				case 5:
					obj = ((CPlotProgress)(cPlotProgress)).TagList;
					break;
				case 1:
					_stageTags.Add(((CPlotProgress)(_plot)).TagList[num2]);
					num2 = ExprUtility.Add((num2), (1));
					goto IL_002a;
				case 2:
					{
						num2 = 0;
						goto IL_002a;
					}
					IL_002a:
					num = 4;
					continue;
				}
				obj2 = obj;
				num = 6;
			}
		}

		private void LoadProgressFromCache()
		{
			_progressData = null;
			((Entity)(YIUIComponent.ClientScene)).DormitoryComp().PageProgressData.TryGetValue(DormitoryComponentSystem.StoryArchiveProgressKey((ExprUtility.Add((2018297415), (-2018297411))), ((int)_ipCharacterEnum)), out _progressData);
		}

		private void RefreshList()
		{
			int num = 3;
			StoryArchiveProgressData storyArchiveProgressData = default;
			object obj = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				default:
					num = ((_stageTags.Count != 0) ? 4 : 1);
					break;
				case 2:
					obj2 = null;
					goto IL_00c9;
				case 5:
					obj2 = storyArchiveProgressData.StoryStatusMap;
					goto IL_00c9;
				case 1:
					_currentIndex = 0;
					_displayList.Clear();
					((YIUILoopScroll<MemoryFragDisplayData, StageItem>)(_loopScroll)).SetDataRefresh((IList<MemoryFragDisplayData>)(_displayList));
					((StageView)(this)).NotifyPanelEmpty((((byte)(1))) != 0);
					return;
				case 4:
				{
					StoryArchiveProgressData progressData = _progressData;
					if (progressData == null)
					{
						storyArchiveProgressData = progressData;
						num = 2;
					}
					else
					{
						storyArchiveProgressData = progressData;
						num = 5;
					}
					break;
				}
				case 0:
					{
						Dictionary<int, bool> dictionary = (Dictionary<int, bool>)obj;
						((YIUI_DormStoryComponent)(_component)).BuildMemoryFragDisplayList((cfg.ip_character.IPCharacterEnum)((int)_ipCharacterEnum), (List<TagType>)(_stageTags), (-1), (Dictionary<int, bool>)(dictionary), (((byte)(0))) != 0, (List<MemoryFragDisplayData>)(_displayList), (((byte)(0))) != 0, (Func<int, HashSet<int>>)(null));
						_currentIndex = 0;
						((YIUILoopScroll<MemoryFragDisplayData, StageItem>)(_loopScroll)).SetDataRefresh((IList<MemoryFragDisplayData>)(_displayList));
						((StageView)(this)).NotifyPanelEmpty((((_displayList.Count == 0) ? ((byte)1) : ((byte)0))) != 0);
						return;
					}
					IL_00c9:
					obj = obj2;
					num = 0;
					break;
				}
			}
		}

		private void NotifyPanelEmpty(bool empty)
		{
			int num = 1;
			DormStoryPanel dormStoryPanel = default;
			while (true)
			{
				switch (num)
				{
				default:
					((StageView)(this)).HasContent = ((((empty ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0;
					dormStoryPanel = ((BaseView)(this)).Owner as DormStoryPanel;
					if (dormStoryPanel != null)
					{
						break;
					}
					return;
				case 0:
					((DormStoryPanel)(dormStoryPanel)).SetContentEmpty(((empty ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
				num = 0;
			}
		}

		private void ItemRenderer(int index, MemoryFragDisplayData data, StageItem item, bool select)
		{
			((StageItem)(item)).UpdateData((MemoryFragDisplayData)(data));
		}

		private void OnItemClick(int index, MemoryFragDisplayData data, StageItem item, bool select)
		{
			if (!select || data == null)
			{
				return;
			}
			int num = 4;
			object obj = default;
			while (true)
			{
				string text;
				switch (num)
				{
				case 2:
					text = Lang.GetText((data.LockedText), (((byte)(0))) != 0);
					goto IL_0125;
				case 1:
				{
					object obj2 = obj;
					Action<CommonPopupCallbackData> action = OnLockedFragPopupCallback;
					int num2 = 7;
					int num3 = 1;
					int num4 = 0;
					TraceRt.ViewEnter((102903375));
					UIHelper.ShowMessagePopup((string)(obj2), (Action<CommonPopupCallbackData>)(action), (MessageBoxStyle)(num2), (string)("提示"), (string)("前往养成"), (string)("取消"), (((byte)num3)) != 0, (null), (CommonPopupState)(num4));
					TraceRt.ViewExit();
					return;
				}
				case 0:
					_pendingFragData = data;
					if (data.LockedText <= ExprUtility.Multiply((-1691519837), (0)))
					{
						text = string.Empty;
						goto IL_0125;
					}
					num = 2;
					break;
				default:
					((StageItem)(item)).PlayPressedAnimation();
					num = (data.Unlocked ? 3 : 0);
					break;
				case 3:
					{
						_pendingFragData = data;
						((ETTask)(((StageView)(this)).OpenReviewPopup((MemoryFragDisplayData)(data)))).Coroutine();
						return;
					}
					IL_0125:
					obj = text;
					num = 1;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<OpenReviewPopup>d__26))]
		private unsafe ETTask OpenReviewPopup(MemoryFragDisplayData data)
		{
			<OpenReviewPopup>d__26 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.data = data;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void UnlockStoryCondition(MemoryFragDisplayData data)
		{
			((ETTask)(CultivationEntryUtil.TryEnterAsync((ExprUtility.Multiply((-1691519837), (0)))))).Coroutine();
		}

		[AsyncStateMachine(typeof(<OnReviewStageStory>d__28))]
		private unsafe ETTask OnReviewStageStory(MemoryFragDisplayData data)
		{
			<OnReviewStageStory>d__28 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.data = data;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void OnLockedFragPopupCallback(CommonPopupCallbackData cb)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					((StageView)(this)).UnlockStoryCondition((MemoryFragDisplayData)(_pendingFragData));
					return;
				}
				if (cb.style == (MessageBoxStyle)(1))
				{
					num = 0;
					continue;
				}
				return;
			}
		}

		[AsyncStateMachine(typeof(<OnStageReviewPopupCallback>d__30))]
		private unsafe ETTask OnStageReviewPopupCallback(MessageBoxStyle style, Func<ETTask> close)
		{
			<OnStageReviewPopupCallback>d__30 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.style = style;
			obj.close = close;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private static CPlotProgress FindStagePlot(cfg.ip_character.IPCharacterEnum ip)
		{
			switch (0)
			{
			default:
			{
				List<CPlotProgress>.Enumerator enumerator = ((TBPlotProgress)(((Tables)(CfgManager.tables)).TBPlotProgress)).DataList.GetEnumerator();
				try
				{
					CPlotProgress current = default;
					ModuleDorm moduleDorm = default;
					while (true)
					{
						IL_006a:
						int num = 0;
						while (true)
						{
							switch (num)
							{
							default:
								current = enumerator.Current;
								moduleDorm = ((CPlotProgress)(current)).ModuleSystem as ModuleDorm;
								if (moduleDorm != null)
								{
									num = 1;
									continue;
								}
								break;
							case 1:
								if (((ModuleDorm)(moduleDorm)).DormNavigation == (DormNavigation)(4))
								{
									num = 2;
									continue;
								}
								break;
							case 2:
								if (((ModuleDorm)(moduleDorm)).IpId == ip)
								{
									num = 4;
									continue;
								}
								break;
							case 0:
								if (enumerator.MoveNext())
								{
									num = 3;
									continue;
								}
								goto end_IL_004d;
							case 4:
								return current;
							}
							goto IL_006a;
							continue;
							end_IL_004d:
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
				return null;
			}
			}
		}
	}
}
