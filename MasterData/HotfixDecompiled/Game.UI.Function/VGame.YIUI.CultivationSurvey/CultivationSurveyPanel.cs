namespace VGame.YIUI.CultivationSurvey
{
	[PanelEvent]
	public sealed class CultivationSurveyPanel : CultivationSurveyPanelBase, IYIUIOpen<CultivationSurveyPanelData>, IYIUIOpen
	{
		public enum ViewState
		{
			Survey,
			Task
		}

		public class SurveyComparer : IComparer<CultivationSurveyItemData>
		{
			public int Compare(CultivationSurveyItemData x, CultivationSurveyItemData y)
			{
				return ExprUtility.Subtract(((int)x.Status), ((int)y.Status));
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass36_0
		{
			public CultivationSurveyPanel <>4__this;

			public Animator animator;

			public ViewState tab;

			internal void <InitTabButton>b__0()
			{
				((CultivationSurveyPanel)(<>4__this)).OnTabPointerEnter((Animator)(animator), (CultivationSurveyPanel.ViewState)((int)tab));
			}

			internal void <InitTabButton>b__1()
			{
				((CultivationSurveyPanel)(<>4__this)).OnTabPointerExit((Animator)(animator), (CultivationSurveyPanel.ViewState)((int)tab));
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <CloseChildTween>d__62 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CultivationSurveyPanel <>4__this;

			private VGame.Core.Pool.PooledObject<List<ETTask>> <__list>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivationSurveyPanel cultivationSurveyPanel = <>4__this;
				try
				{
					List<ETTask> list = default;
					if (num != 0)
					{
						switch (0)
						{
						}
						<__list>5__2 = VGame.Core.Pool.ListPool<ETTask>.Get(out list);
					}
					try
					{
						int num2 = ((num != 0) ? 3 : 4);
						ETTask eTTask = default;
						while (true)
						{
							switch (num2)
							{
							case 8:
								list.Add(((YIUILoopScroll<CultivationSurveyItemData, CultivationSurveyItem2>)(cultivationSurveyPanel._surveyScroll2)).PlayElementAnimEvent((UIAnimationAdapter.UIAnimEvent)(ExprUtility.Xor((-2097817526), (-2097817525))), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0));
								goto IL_00f1;
							case 7:
								if (cultivationSurveyPanel._surveyScroll2 != null)
								{
									num2 = 8;
									continue;
								}
								goto IL_00f1;
							case 4:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0120;
							default:
								num2 = ((cultivationSurveyPanel._viewState != ViewState.Survey) ? 1 : 9);
								continue;
							case 6:
								list.Add(((YIUILoopScroll<CultivationSurveyItemData, CultivationSurveyItem>)(cultivationSurveyPanel._surveyScroll)).PlayElementAnimEvent((UIAnimationAdapter.UIAnimEvent)(ExprUtility.Xor((-2097817526), (-2097817525))), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0));
								goto IL_00f1;
							case 10:
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 0:
								eTTask = ((ETTask)(ETTaskHelper.WaitAll((List<ETTask>)(list)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 10;
									continue;
								}
								goto IL_0120;
							case 1:
								if (cultivationSurveyPanel._surveyScroll != null)
								{
									num2 = 6;
									continue;
								}
								goto IL_00f1;
							case 5:
								if (!cultivationSurveyPanel._data.IsInScript)
								{
									num2 = 7;
									continue;
								}
								goto IL_00f1;
							case 9:
								if (cultivationSurveyPanel._data != null)
								{
									num2 = 5;
									continue;
								}
								goto IL_00f1;
							case 2:
								{
									((ETTask)(eTTask)).GetResult();
									break;
								}
								IL_0120:
								num2 = 2;
								continue;
								IL_00f1:
								num2 = 0;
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
									goto IL_02d3;
								}
								break;
							case 1:
								((IDisposable)<__list>5__2/*cast due to constrained. prefix*/).Dispose();
								break;
							}
							break;
							IL_02d3:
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
					<__list>5__2 = default;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<__list>5__2 = default;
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
		private struct <OnCloseTween>d__61 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CultivationSurveyPanel <>4__this;

			private VGame.Core.Pool.PooledObject<List<ETTask>> <__list>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivationSurveyPanel cultivationSurveyPanel = <>4__this;
				try
				{
					List<ETTask> list = default;
					if (num != 0)
					{
						switch (0)
						{
						}
						<__list>5__2 = VGame.Core.Pool.ListPool<ETTask>.Get(out list);
					}
					try
					{
						int num2 = ((num != 0) ? 3 : 1);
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
								list.Add(((CultivationSurveyPanel)(cultivationSurveyPanel)).<>n__0());
								list.Add(((CultivationSurveyPanel)(cultivationSurveyPanel)).CloseChildTween());
								eTTask = ((ETTask)(ETTaskHelper.WaitAll((List<ETTask>)(list)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 2;
									continue;
								}
								goto IL_00bb;
							case 1:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_00bb;
							case 0:
								{
									((ETTask)(eTTask)).GetResult();
									((NewbieGuideComponent)(((Entity)(YIUIComponent.ClientScene)).NewbieGuideComp())).TryStartDayArrangementGuide((System.Action)(null));
									break;
								}
								IL_00bb:
								num2 = 0;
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
							default:
								if (num < 0)
								{
									goto IL_01c8;
								}
								break;
							case 0:
								((IDisposable)<__list>5__2/*cast due to constrained. prefix*/).Dispose();
								break;
							}
							break;
							IL_01c8:
							num2 = 0;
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
					<__list>5__2 = default;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				<__list>5__2 = default;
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
		private struct <OnOpen>d__57 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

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
					int num2 = ((num == 0) ? 2 : 3);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00d8;
						case 0:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_00d8;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								flag = (byte)(1) != 0;
								break;
							}
							IL_00d8:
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
		private struct <OnOpen>d__60 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public CultivationSurveyPanel <>4__this;

			public CultivationSurveyPanelData data;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivationSurveyPanel cultivationSurveyPanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num == 0) ? 2 : 7);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							((YIUILoopScroll<CultivationSurveyItemData, CultivationSurveyItem2>)(cultivationSurveyPanel._surveyScroll2)).SetDataRefresh((IList<CultivationSurveyItemData>)(cultivationSurveyPanel._surveys));
							((YIUILoopScroll<CultivationSurveyItemData, CultivationSurveyItem2>)(cultivationSurveyPanel._surveyScroll2)).ScrollToCellImmediately((((CultivationSurveyPanel)(cultivationSurveyPanel)).GetTargetIndex()));
							((ETTask)(((YIUILoopScroll<CultivationSurveyItemData, CultivationSurveyItem2>)(cultivationSurveyPanel._surveyScroll2)).PlayElementAnimEvent((UIAnimationAdapter.UIAnimEvent)(0), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).Coroutine();
							goto IL_02e7;
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_012a;
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 6:
							cultivationSurveyPanel._surveyScroll2 = new YIUILoopScroll<CultivationSurveyItemData, CultivationSurveyItem2>(((CultivationSurveyPanelBase)(cultivationSurveyPanel)).u_ComLoopScrollHorizontalLoopHorizontalScrollRect, cultivationSurveyPanel.SurveyItemRender2);
							goto IL_018d;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_012a;
						case 4:
							((YIUILoopScroll<CultivationSurveyItemData, CultivationSurveyItem>)(cultivationSurveyPanel._surveyScroll)).SetDataRefresh((IList<CultivationSurveyItemData>)(cultivationSurveyPanel._surveys));
							((YIUILoopScroll<CultivationSurveyItemData, CultivationSurveyItem>)(cultivationSurveyPanel._surveyScroll)).ScrollToCellImmediately((((CultivationSurveyPanel)(cultivationSurveyPanel)).GetTargetIndex()));
							((ETTask)(((YIUILoopScroll<CultivationSurveyItemData, CultivationSurveyItem>)(cultivationSurveyPanel._surveyScroll)).PlayElementAnimEvent((UIAnimationAdapter.UIAnimEvent)(0), (((byte)(0))) != 0))).Coroutine();
							goto IL_02e7;
						case 0:
							((ETTask)(eTTask)).GetResult();
							cultivationSurveyPanel._data = data;
							num2 = (cultivationSurveyPanel._data.IsInScript ? 8 : 6);
							continue;
						case 8:
							cultivationSurveyPanel._surveyScroll = new YIUILoopScroll<CultivationSurveyItemData, CultivationSurveyItem>(((CultivationSurveyPanelBase)(cultivationSurveyPanel)).u_ComLoopScrollHorizontalLoopHorizontalScrollRect, cultivationSurveyPanel.SurveyItemRender);
							goto IL_018d;
						case 9:
							((CultivationSurveyPanel)(cultivationSurveyPanel)).ConstructorData();
							cultivationSurveyPanel._surveyListShowPlayed = (byte)(0) != 0;
							cultivationSurveyPanel._taskListShowPlayed = (byte)(0) != 0;
							num2 = (cultivationSurveyPanel._data.IsInScript ? 4 : 1);
							continue;
						case 5:
							{
								cultivationSurveyPanel._surveyListShowPlayed = (byte)(1) != 0;
								((CultivationSurveyPanel)(cultivationSurveyPanel)).Fill_surveyClueList();
								((YIUILoopScroll<List<TargetTaskItemData>, Item_SurveyClueList>)(cultivationSurveyPanel._targetScroll)).SetDataRefresh((IList<List<TargetTaskItemData>>)(cultivationSurveyPanel._surveyClueList));
								((CultivationSurveyPanel)(cultivationSurveyPanel)).SyncTaskGuideLineWidth();
								flag = (byte)(1) != 0;
								break;
							}
							IL_02e7:
							num2 = 5;
							continue;
							IL_012a:
							num2 = 0;
							continue;
							IL_018d:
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

		private readonly int TabOnAnimHash = Animator.StringToHash((string)("UI_Btn_UnlockCondition_Pressed"));

		private readonly int TabOffAnimHash = Animator.StringToHash((string)("UI_Btn_UnlockCondition_Selected"));

		private readonly int TabHighlightedAnimHash = Animator.StringToHash((string)("Highlighted"));

		private const float TabCrossFadeTime = 0.1f;

		private ViewState? _appliedTabState;

		private CultivationSurveyPanelData _data;

		private bool _surveyListShowPlayed;

		private bool _taskListShowPlayed;

		private YIUILoopScroll<CultivationSurveyItemData, CultivationSurveyItem> _surveyScroll;

		private YIUILoopScroll<CultivationSurveyItemData, CultivationSurveyItem2> _surveyScroll2;

		private YIUILoopScroll<List<TargetTaskItemData>, Item_SurveyClueList> _targetScroll;

		private List<CultivationSurveyItemData> _surveys = new List<CultivationSurveyItemData>();

		private List<TargetTaskItemData> _targetTasks = new List<TargetTaskItemData>();

		private List<List<TargetTaskItemData>> _surveyClueList = new List<List<TargetTaskItemData>>();

		private List<ICultivationSurveyItem> _cultivationSurvey = new List<ICultivationSurveyItem>();

		private List<TargetTaskItem> _cultivationTask = new List<TargetTaskItem>();

		private Dictionary<int, float> _taskHeightDic = new Dictionary<int, float>();

		private const int _rowNumber = 4;

		private int _surveyCount;

		private int _surveyComplete;

		private int _targetCount;

		private int _targetComplete;

		private const int _surveyTitle = 300578;

		private const int _targetTitle = 300579;

		private const int TaskClueHeight = 320;

		private const int TaskClueSpace = 31;

		private const int BigTaskTipsID = 300584;

		private const int SmallTaskTipsID = 300848;

		private ViewState _viewState;

		private int TipsID
		{
			get
			{
				int num = 2;
				while (true)
				{
					switch (num)
					{
					case 1:
						return ExprUtility.Multiply((-1890555277), (2128498704));
					case 0:
						return 300584;
					}
					num = ((_viewState != ViewState.Survey) ? 1 : 0);
				}
			}
		}

		private ViewState viewState
		{
			get
			{
				return _viewState;
			}
			set
			{
				_viewState = value;
				((CultivationSurveyPanel)(this)).RefreshRender();
			}
		}

		protected override void Initialize()
		{
			_targetScroll = new YIUILoopScroll<List<TargetTaskItemData>, Item_SurveyClueList>(((CultivationSurveyPanelBase)(this)).u_ComLoopScrollHorizontalLoopHorizontalScrollRect_1, SurveyClueListItemRender);
			((UIDataValueBase<string>)(((CultivationSurveyPanelBase)(this)).u_DataSurveyName)).SetValue((string)(YIUIL10N.GetText((300578))), (((byte)(0))) != 0, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
			((UIDataValueBase<string>)(((CultivationSurveyPanelBase)(this)).u_DataTargetName)).SetValue((string)(YIUIL10N.GetText((814647260 ^ 0x308A11FF))), (((byte)(0))) != 0, (((byte)(1))) != 0);
			((CultivationSurveyPanel)(this)).InitTabButton((Animator)(((CultivationSurveyPanelBase)(this)).u_ComBtn_SurveyProgressAnimator), (CultivationSurveyPanel.ViewState)(0));
			((CultivationSurveyPanel)(this)).InitTabButton((Animator)(((CultivationSurveyPanelBase)(this)).u_ComBtn_UnlockConditionAnimator), (CultivationSurveyPanel.ViewState)(1));
		}

		private unsafe void InitTabButton(Animator animator, ViewState tab)
		{
			<>c__DisplayClass36_0 obj = default;
			UIButton uIButton = default;
						goto __obf_state_717_default;
			__obf_state_717_default:
				obj = new <>c__DisplayClass36_0();
				obj.<>4__this = this;
				obj.animator = animator;
				obj.tab = tab;
				if ((UnityEngine.Object)(obj.animator) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_717_2;
			__obf_state_717_2:
				((Animator)(obj.animator)).keepAnimatorStateOnDisable = (((byte)(1))) != 0;
				uIButton = ((UnityEngine.Component)(obj.animator)).GetComponent<UIButton>();
				if ((UnityEngine.Object)(uIButton) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_717_1;
			__obf_state_717_1:
				{
					uIButton.btnAudioId = 30043;
					((Selectable)(uIButton)).transition = (Selectable.Transition)(0);
					UIButton uIButton2 = uIButton;
					Navigation navigation = default;
					((Navigation*)((nint)(&navigation)))->mode = (Navigation.Mode)(0);
					((Selectable)(uIButton2)).navigation = (navigation);
					((UIButton)(uIButton)).OnPointerEnterEvent += (System.Action)(new System.Action(obj.<InitTabButton>b__0));
					((UIButton)(uIButton)).OnPointerExitEvent += (System.Action)(new System.Action(obj.<InitTabButton>b__1));
					return;
				}


		}

		private void OnTabPointerEnter(Animator animator, ViewState tab)
		{
						goto __obf_state_718_default;
			__obf_state_718_2:
				if (((Behaviour)(animator)).isActiveAndEnabled)
				{
					goto __obf_state_718_1;
				}
				return;
			__obf_state_718_default:
				if (_viewState != tab)
				{
					goto __obf_state_718_2;
				}
				return;
			__obf_state_718_1:
				((Animator)(animator)).CrossFade((TabHighlightedAnimHash), (1657413863), (ExprUtility.Multiply((-1691519837), (0))));
				return;


		}

		private void OnTabPointerExit(Animator animator, ViewState tab)
		{
						goto __obf_state_719_default;
			__obf_state_719_1:
				if (!((Behaviour)(animator)).isActiveAndEnabled)
				{
					return;
				}
				goto __obf_state_719_2;
			__obf_state_719_default:
				if (_viewState == tab)
				{
					return;
				}
				goto __obf_state_719_1;
			__obf_state_719_2:
				((Animator)(animator)).CrossFade((TabOffAnimHash), (1657413863), (0), (1908845755));
				return;


		}

		private void ConstructorData()
		{
			int num = 1;
			cfg.Cultivation.TbInquiryTask tbInquiryTask = default;
			cfg.Cultivation.TbInquiryStory tbInquiryStory = default;
			TargetTaskItemData targetTaskItemData = default;
			CultivationInvestigateTaskData current = default;
			cfg.Cultivation.CInquiryTask cInquiryTask = default;
			while (true)
			{
				switch (num)
				{
				default:
					_surveys.Clear();
					_targetTasks.Clear();
					tbInquiryTask = ((Tables)(CfgManager.tables)).TbInquiryTask;
					((Tables)(CfgManager.tables)).TbText;
					tbInquiryStory = ((Tables)(CfgManager.tables)).TbInquiryStory;
					if (_data.Info.TaskList != null)
					{
						goto IL_0018;
					}
					break;
				case 0:
				{
					List<CultivationInvestigateTaskData>.Enumerator enumerator = _data.Info.TaskList.GetEnumerator();
					try
					{
						while (true)
						{
							IL_0114:
							num = 5;
							while (true)
							{
								switch (num)
								{
								case 0:
									targetTaskItemData.CurrentProgress = current.Progress;
									goto IL_010b;
								case 2:
									break;
								case 1:
									targetTaskItemData.TaskID = current.TaskID;
									targetTaskItemData.Finished = current.Complete == (1);
									targetTaskItemData.TaskDescription = Lang.GetText((((cfg.Cultivation.CInquiryTask)(cInquiryTask)).InquiryTextID), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
									targetTaskItemData.MaxProgress = ((cfg.Cultivation.CInquiryTask)(cInquiryTask)).Num;
									num = ((((cfg.Cultivation.CInquiryTask)(cInquiryTask)).Num == ExprUtility.Xor((-2097817526), (-2097817525))) ? 4 : 0);
									continue;
								case 4:
									targetTaskItemData.CurrentProgress = current.Complete;
									goto IL_010b;
								default:
									current = enumerator.Current;
									cInquiryTask = ((cfg.Cultivation.TbInquiryTask)(tbInquiryTask)).DataMap[current.TaskID];
									targetTaskItemData = new TargetTaskItemData();
									if (((cfg.Cultivation.CInquiryTask)(cInquiryTask)).InquiryTaskType == (cfg.Cultivation.EInquiryTaskType)(1))
									{
										num = 1;
										continue;
									}
									goto IL_010b;
								case 5:
									{
										if (enumerator.MoveNext())
										{
											num = 3;
											continue;
										}
										goto end_IL_00b5;
									}
									IL_010b:
									num = 2;
									continue;
								}
								_targetTasks.Add(targetTaskItemData);
								goto IL_0114;
								continue;
								end_IL_00b5:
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
					break;
				}
				}
				break;
				IL_0018:
				num = 0;
			}
			num = 1;
			CultivationInquiryBigStoryInfo current2 = default;
			int num4 = default;
			CultivationSurveyItemData cultivationSurveyItemData = default;
			int num3 = default;
			cfg.Cultivation.CInquiryStory cInquiryStory = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (_data.Info.StoryInfo != null)
					{
						goto IL_0291;
					}
					break;
				case 0:
				{
					int num2 = 0;
					int scriptID = _data.Info.StoryInfo.ScriptID;
					List<CultivationInquiryBigStoryInfo>.Enumerator enumerator2 = _data.Info.StoryInfo.BigStoryInfo.GetEnumerator();
					try
					{
						while (true)
						{
							IL_050b:
							num = 0;
							while (true)
							{
								switch (num)
								{
								case 3:
								{
									CultivationInquiryLittleStoryInfo cultivationInquiryLittleStoryInfo = current2.StoryChapters[num4];
									SectionItemData sectionItemData = new SectionItemData();
									sectionItemData.ID = cultivationInquiryLittleStoryInfo.ChapterStoryID;
									sectionItemData.TimeLimit = cultivationInquiryLittleStoryInfo.TimeLimit;
									sectionItemData.Finished = cultivationInquiryLittleStoryInfo.Complete == (1);
									sectionItemData.Status = cultivationInquiryLittleStoryInfo.Status;
									sectionItemData.Days = cultivationInquiryLittleStoryInfo.RemainTime;
									cultivationSurveyItemData.Sections.Add(sectionItemData);
									num4 = ExprUtility.Add((num4), (1));
									goto IL_04cc;
								}
								case 1:
									Log.LogError((string)("[CultivationSurvey] TbInquiryStory 缺少配置 scriptID={0} InquiryStoryID={1}，跳过该条调查（请检查本地配置表与服务器数据是否同步）"), (scriptID), (current2.InquiryStoryID));
									break;
								case 5:
									cultivationSurveyItemData.ID = ExprUtility.Add((num3), (1));
									cultivationSurveyItemData.InquiryStoryID = current2.InquiryStoryID;
									cultivationSurveyItemData.Condition = Lang.GetText((((cfg.Cultivation.CInquiryStory)(cInquiryStory)).InquiryTaskTextID), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
									cultivationSurveyItemData.Status = (EnumCultivateInquiryStoryStatus)current2.Status;
									cultivationSurveyItemData.Rewards = current2.RewardList;
									cultivationSurveyItemData.PreSurveyComplete = ((CultivationSurveyPanel)(this)).GetPreComplete((num3));
									cultivationSurveyItemData.Name = Lang.GetText((((cfg.Cultivation.CInquiryStory)(cInquiryStory)).StoryTextID), (((byte)(0))) != 0);
									cultivationSurveyItemData.Sections = new List<SectionItemData>();
									cultivationSurveyItemData.CompletePrepositionStory = current2.CompletePrepositionStory;
									num4 = 0;
									goto IL_04cc;
								case 6:
									num = ((num4 < current2.StoryChapters.Count) ? 3 : 4);
									continue;
								case 4:
									_surveys.Add(cultivationSurveyItemData);
									break;
								default:
									current2 = enumerator2.Current;
									num3 = num2;
									num2 += ExprUtility.Xor((-2097817526), (-2097817525));
									cultivationSurveyItemData = new CultivationSurveyItemData();
									cInquiryStory = ((cfg.Cultivation.TbInquiryStory)(tbInquiryStory)).Get((scriptID), (current2.InquiryStoryID));
									num = ((cInquiryStory == null) ? 1 : 5);
									continue;
								case 0:
									{
										if (enumerator2.MoveNext())
										{
											num = 2;
											continue;
										}
										goto end_IL_02e6;
									}
									IL_04cc:
									num = 6;
									continue;
								}
								goto IL_050b;
								continue;
								end_IL_02e6:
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
				}
				break;
				IL_0291:
				num = 0;
			}
			switch (0)
			{
			}
			((CultivationSurveyPanel)(this)).InitProgressData();
		}

		private void SurveyItemRender(int index, CultivationSurveyItemData data, CultivationSurveyItem item, bool select)
		{
			((CultivationSurveyItem)(item)).UpdateData((CultivationSurveyItemData)(data), (CultivationCycleScriptDetailData)(_data.DetailData), (System.Action)(null));
			_cultivationSurvey.Add(item);
			((CultivationSurveyPanel)(this)).SetupSurveyItemShow((UIBase)(item), (index));
		}

		private void SurveyItemRender2(int index, CultivationSurveyItemData data, CultivationSurveyItem2 item, bool select)
		{
			((CultivationSurveyItem2)(item)).UpdateData((CultivationSurveyItemData)(data), (CultivationCycleScriptDetailData)(_data.DetailData), (System.Action)(_data.ReceiveRewardCallBack));
			((CultivationSurveyItem2)(item)).SetBigStoryInfo((CultivationInquiryBigStoryInfo)(((CultivationCycleScriptDetailData)(_data.DetailData)).InquiryInfo.StoryInfo.BigStoryInfo[index]));
			_cultivationSurvey.Add(item);
			((CultivationSurveyPanel)(this)).SetupSurveyItemShow((UIBase)(item), (index));
		}

		private unsafe void SetupSurveyItemShow(UIBase item, int index)
		{
			object obj = item?.OwnerGameObject;
			int num2 = default;
			YIUIMultipleElementAnimEvent yIUIMultipleElementAnimEvent = default;
			YIUIMultipleElementAnimEventSetting yIUIMultipleElementAnimEventSetting = default;
						goto __obf_state_720_default;
			__obf_state_720_5:
				num2 = ExprUtility.Multiply((-1691519837), (0));
				yIUIMultipleElementAnimEvent = ((UnityEngine.Component)(((CultivationSurveyPanelBase)(this)).u_ComLoopScrollHorizontalLoopHorizontalScrollRect)).GetComponent<YIUIMultipleElementAnimEvent>();
				if ((UnityEngine.Object)(yIUIMultipleElementAnimEvent) != (UnityEngine.Object)(null))
				{
					goto __obf_state_720_0;
				}
				goto IL_00cc;
			__obf_state_720_4:
				((ETTask)(((UIBase)(item)).PlayByAnimEventShow())).Coroutine();
				return;
			__obf_state_720_2:
				num2 = yIUIMultipleElementAnimEventSetting.DelayFrame + index * yIUIMultipleElementAnimEventSetting.IntervalFrame;
				goto IL_00cc;
			__obf_state_720_3:
				((UIBase)(item)).SetAnimEventOverrideDelayFrame((UIAnimationAdapter.UIAnimEvent)(0), (num2));
				if (_surveyListShowPlayed)
				{
					goto __obf_state_720_4;
				}
				return;
			__obf_state_720_default:
				if (!(UnityEngine.Object)(obj) == (UnityEngine.Object)(null))
				{
					goto __obf_state_720_5;
				}
				return;
			__obf_state_720_0:
				{
					if (((YIUISerializedDictionary<UIAnimationAdapter.UIAnimEvent, YIUIMultipleElementAnimEventSetting>)(yIUIMultipleElementAnimEvent.MultipleElementAnimEventSetting)).TryGetValue((UIAnimationAdapter.UIAnimEvent)(ExprUtility.Multiply((-1691519837), (0))), out yIUIMultipleElementAnimEventSetting))
					{
						goto __obf_state_720_2;
					}
					goto IL_00cc;
				}
			IL_00cc:
				goto __obf_state_720_3;


		}

		private void SurveyClueListItemRender(int index, List<TargetTaskItemData> data, Item_SurveyClueList item, bool select)
		{
			int num = 0;
			Item_SurveyClueList item_SurveyClueList3 = default;
			List<TargetTaskItemData> list3 = default;
			Action<TargetTaskItem> action3 = default;
			Item_SurveyClueList item_SurveyClueList = default;
			List<TargetTaskItemData> list = default;
			Action<TargetTaskItem> action = default;
			int num2 = default;
			while (true)
			{
				Item_SurveyClueList item_SurveyClueList2;
				List<TargetTaskItemData> list2;
				Action<TargetTaskItem> action2;
				int num3;
				switch (num)
				{
				case 2:
					item_SurveyClueList2 = item_SurveyClueList3;
					list2 = list3;
					action2 = action3;
					num3 = ((index == ExprUtility.Subtract((_surveyClueList.Count), (1))) ? 1 : 0);
					goto IL_00a2;
				case 3:
					item_SurveyClueList2 = item_SurveyClueList3;
					list2 = list3;
					action2 = action3;
					num3 = 0;
					goto IL_00a2;
				case 1:
					{
						((Item_SurveyClueList)(item_SurveyClueList)).UpdateData((List<TargetTaskItemData>)(list), (Action<TargetTaskItem>)(action), (((byte)num2)) != 0);
						((CultivationSurveyPanel)(this)).SetupTaskListItemShow((Item_SurveyClueList)(item), (index));
						return;
					}
					IL_00a2:
					num2 = num3;
					action = action2;
					list = list2;
					item_SurveyClueList = item_SurveyClueList2;
					num = 1;
					continue;
				}
				Action<TargetTaskItem> action4 = AddTargetListCall;
				if (_surveyClueList.Count > (1))
				{
					action3 = action4;
					list3 = data;
					item_SurveyClueList3 = item;
					num = 2;
				}
				else
				{
					action3 = action4;
					list3 = data;
					item_SurveyClueList3 = item;
					num = 3;
				}
			}
		}

		private unsafe void SetupTaskListItemShow(Item_SurveyClueList item, int index)
		{
			object obj = item?.OwnerGameObject;
			int num2 = default;
			YIUIMultipleElementAnimEvent yIUIMultipleElementAnimEvent = default;
			YIUIMultipleElementAnimEventSetting yIUIMultipleElementAnimEventSetting = default;
						goto __obf_state_721_default;
			__obf_state_721_2:
				((UIBase)(item)).SetAnimEventOverrideDelayFrame((UIAnimationAdapter.UIAnimEvent)(ExprUtility.Multiply((-1691519837), (0))), (num2));
				if (_taskListShowPlayed)
				{
					goto __obf_state_721_3;
				}
				return;
			__obf_state_721_3:
				((ETTask)(((UIBase)(item)).PlayByAnimEventShow())).Coroutine();
				return;
			__obf_state_721_1:
				if (((YIUISerializedDictionary<UIAnimationAdapter.UIAnimEvent, YIUIMultipleElementAnimEventSetting>)(yIUIMultipleElementAnimEvent.MultipleElementAnimEventSetting)).TryGetValue((UIAnimationAdapter.UIAnimEvent)(ExprUtility.Multiply((-1691519837), (0))), out yIUIMultipleElementAnimEventSetting))
				{
					goto __obf_state_721_0;
				}
				goto IL_0130;
			__obf_state_721_default:
				if ((UnityEngine.Object)(obj) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_721_5;
			__obf_state_721_5:
				num2 = 0;
				yIUIMultipleElementAnimEvent = ((UnityEngine.Component)(((CultivationSurveyPanelBase)(this)).u_ComLoopScrollHorizontalLoopHorizontalScrollRect_1)).GetComponent<YIUIMultipleElementAnimEvent>();
				if ((UnityEngine.Object)(yIUIMultipleElementAnimEvent) != (UnityEngine.Object)(null))
				{
					goto __obf_state_721_1;
				}
				goto IL_0130;
			__obf_state_721_0:
				{
					num2 = yIUIMultipleElementAnimEventSetting.DelayFrame + ExprUtility.Multiply((index), (yIUIMultipleElementAnimEventSetting.IntervalFrame));
					goto IL_0130;
				}
			IL_0130:
				goto __obf_state_721_2;


		}

		private unsafe void SortTargetTasksStable()
		{
			switch (0)
			{
			default:
			{
				List<TargetTaskItemData> list = default;
				VGame.Core.Pool.PooledObject<List<TargetTaskItemData>> pooledObject = VGame.Core.Pool.ListPool<TargetTaskItemData>.Get(out list);
				try
				{
					int num = 0;
					int num2 = default;
					int num3 = default;
					while (true)
					{
						switch (num)
						{
						case 7:
							list.Add(_targetTasks[num2]);
							goto IL_00ef;
						case 3:
							num = ((num2 < _targetTasks.Count) ? 1 : 10);
							break;
						case 5:
							list.Add(_targetTasks[num3]);
							goto IL_0136;
						case 6:
							num3 = ExprUtility.Add((num3), (1));
							goto IL_00d5;
						case 10:
							num3 = 0;
							goto IL_00d5;
						case 1:
							if (!_targetTasks[num2].Finished)
							{
								num = 7;
								break;
							}
							goto IL_00ef;
						default:
							num2 = 0;
							goto IL_0183;
						case 4:
							if (_targetTasks[num3].Finished)
							{
								num = 5;
								break;
							}
							goto IL_0136;
						case 2:
							num = ((num3 < _targetTasks.Count) ? 4 : 9);
							break;
						case 8:
							num2 += 1;
							goto IL_0183;
						case 9:
							{
								_targetTasks.Clear();
								_targetTasks.AddRange(list);
								return;
							}
							IL_0136:
							num = 6;
							break;
							IL_0183:
							num = 3;
							break;
							IL_00ef:
							num = 8;
							break;
							IL_00d5:
							num = 2;
							break;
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

		private void Fill_surveyClueList()
		{
			switch (0)
			{
			default:
			{
				((CultivationSurveyPanel)(this)).SortTargetTasksStable();
				_taskHeightDic.Clear();
				List<TargetTaskItemData>.Enumerator enumerator = _targetTasks.GetEnumerator();
				int num;
				try
				{
					while (true)
					{
						IL_0093:
						num = 0;
						while (true)
						{
							switch (num)
							{
							case 0:
								if (!enumerator.MoveNext())
								{
									goto end_IL_0048;
								}
								num = 1;
								continue;
							}
							TargetTaskItemData current = enumerator.Current;
							float value = ((TargetTaskItem)(((CultivationSurveyPanelBase)(this)).u_UITargetTaskItem)).GetHeight((string)(current.TaskDescription));
							_taskHeightDic.Add(current.TaskID, value);
							goto IL_0093;
							continue;
							end_IL_0048:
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
				num = 5;
				int num2 = default;
				List<TargetTaskItemData> list = default;
				while (true)
				{
					switch (num)
					{
					case 6:
						num2 = ExprUtility.Add((num2), (1));
						goto IL_016a;
					case 1:
						if (list.Count >= 4)
						{
							num = 2;
							break;
						}
						goto IL_0199;
					case 3:
						list.Remove(_targetTasks[num2]);
						list = new List<TargetTaskItemData>();
						_surveyClueList.Add(list);
						goto IL_016a;
					case 4:
						if (num2 >= _targetTasks.Count)
						{
							return;
						}
						num = 1;
						break;
					default:
						list = new List<TargetTaskItemData>();
						_surveyClueList.Add(list);
						num2 = 0;
						goto IL_016a;
					case 0:
						list.Add(_targetTasks[num2]);
						num = ((!((CultivationSurveyPanel)(this)).IsoverFlow((List<TargetTaskItemData>)(list))) ? 6 : 3);
						break;
					case 2:
						{
							list = new List<TargetTaskItemData>();
							_surveyClueList.Add(list);
							goto IL_0199;
						}
						IL_016a:
						num = 4;
						break;
						IL_0199:
						num = 0;
						break;
					}
				}
			}
			}
		}

		private bool IsoverFlow(List<TargetTaskItemData> list)
		{
			switch (0)
			{
			default:
			{
				float num = 1913848805;
				List<TargetTaskItemData>.Enumerator enumerator = list.GetEnumerator();
				int num2;
				try
				{
					while (true)
					{
						IL_0058:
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
								goto end_IL_0033;
							}
							TargetTaskItemData current = enumerator.Current;
							num += _taskHeightDic[current.TaskID];
							goto IL_0058;
							continue;
							end_IL_0033:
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
				num2 = 2;
				int num4 = default;
				while (true)
				{
					int num5;
					switch (num2)
					{
					default:
						num2 = ((ExprUtility.Subtract((list.Count), (1)) >= 0) ? 0 : 1);
						break;
					case 0:
						num5 = list.Count - (1);
						goto IL_0137;
					case 1:
						num5 = 0;
						goto IL_0137;
					case 3:
						{
							int num3 = num4;
							num += (float)(num3 * (31));
							return ((!(num >= -2096020682)) ? 1 : 0) == 0;
						}
						IL_0137:
						num4 = num5;
						num2 = 3;
						break;
					}
				}
			}
			}
		}

		private ECultivationSurveyStatus GetSurveyStatus(int status)
		{
			if (status == 0)
			{
				return (ECultivationSurveyStatus)2;
			}
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 3:
					if (status >= 2)
					{
						num = 1;
						break;
					}
					return (ECultivationSurveyStatus)2;
				case 2:
					return (ECultivationSurveyStatus)(1);
				case 1:
					return (ECultivationSurveyStatus)(0);
				default:
					num = ((status == (1)) ? 2 : 3);
					break;
				}
			}
		}

		private int GetPreComplete(int index)
		{
			if (index == 0)
			{
				return -1;
			}
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 0:
					return ExprUtility.Xor((-2097817526), (-2097817525));
				case 1:
					return 0;
				}
				num = ((_data.Info.StoryInfo.BigStoryInfo[index - ExprUtility.Xor((-2097817526), (-2097817525))].Status < 2) ? 1 : 0);
			}
		}

		private void InitProgressData()
		{
			int num = 2;
			int num3 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					num3 = 0;
					goto IL_0107;
				case 1:
					_targetComplete += 1;
					goto IL_0112;
				case 7:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_004e;
				case 6:
					num = ((num3 >= _targetTasks.Count) ? 3 : 9);
					break;
				case 0:
					num3 += 1;
					goto IL_0107;
				case 10:
					_surveyComplete += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_00be;
				case 4:
					if ((int)_surveys[num2].Status >= 2)
					{
						num = 10;
						break;
					}
					goto IL_00be;
				case 9:
					if (_targetTasks[num3].Finished)
					{
						num = 1;
						break;
					}
					goto IL_0112;
				default:
					num2 = 0;
					goto IL_004e;
				case 8:
					num = ((num2 < _surveys.Count) ? 4 : 5);
					break;
				case 3:
					{
						_surveyCount = _surveys.Count;
						_targetCount = _targetTasks.Count;
						((CultivationSurveyPanel)(this)).viewState = (CultivationSurveyPanel.ViewState)(0);
						return;
					}
					IL_004e:
					num = 8;
					break;
					IL_0112:
					num = 0;
					break;
					IL_00be:
					num = 7;
					break;
					IL_0107:
					num = 6;
					break;
				}
			}
		}

		private int GetTargetIndex()
		{
			int num = 4;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num2 += 1;
					goto IL_0064;
				case 6:
					if (_surveys[num2].Status == (EnumCultivateInquiryStoryStatus)(1))
					{
						return num2;
					}
					num = 3;
					break;
				default:
					num2 = 0;
					goto IL_0064;
				case 3:
					if (_surveys[num2].Status == EnumCultivateInquiryStoryStatus.ECultivateInquiryStoryStatusLocked)
					{
						return num2;
					}
					goto IL_00e7;
				case 2:
					num = ((num2 >= _surveys.Count) ? 5 : 0);
					break;
				case 0:
					if (_surveys[num2].Status != (EnumCultivateInquiryStoryStatus)2)
					{
						num = 6;
						break;
					}
					goto IL_00e7;
				case 5:
					{
						return ExprUtility.Subtract((_surveys.Count), (ExprUtility.Xor((-2097817526), (-2097817525))));
					}
					IL_0064:
					num = 2;
					break;
					IL_00e7:
					num = 1;
					break;
				}
			}
		}

		private void RefreshRender()
		{
			int num = 8;
			ViewState viewState = default;
			YIUILoopScroll<CultivationSurveyItemData, CultivationSurveyItem2> yIUILoopScroll = default;
			bool flag = default;
			int num3 = default;
			YIUILoopScroll<CultivationSurveyItemData, CultivationSurveyItem> yIUILoopScroll2 = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 5:
				{
					ViewState? appliedTabState = _appliedTabState;
					viewState = _viewState;
					num2 = ((((appliedTabState == viewState) ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0))) ? 1 : 0);
					goto IL_0389;
				}
				case 12:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0389;
				case 9:
					CultivationSurveyPanel.PlayViewRootShow((RectTransform)(((CultivationSurveyPanelBase)(this)).u_ComSurveyListViewRectTransform));
					num = (_data.IsInScript ? 4 : 14);
					break;
				case 11:
					((ETTask)(((YIUILoopScroll<CultivationSurveyItemData, CultivationSurveyItem2>)(yIUILoopScroll)).PlayElementAnimEvent((UIAnimationAdapter.UIAnimEvent)(0), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).Coroutine();
					return;
				default:
					num = (_appliedTabState.HasValue ? 5 : 12);
					break;
				case 10:
					if (viewState == (ViewState)(1))
					{
						num = 1;
						break;
					}
					return;
				case 2:
					return;
				case 13:
					flag = (byte)num3 != 0;
					((CultivationSurveyPanel)(this)).RefreshTabAnim();
					viewState = _viewState;
					num = ((viewState == ViewState.Survey) ? 7 : 10);
					break;
				case 4:
				{
					YIUILoopScroll<CultivationSurveyItemData, CultivationSurveyItem> surveyScroll2 = _surveyScroll;
					if (surveyScroll2 == null)
					{
						yIUILoopScroll2 = surveyScroll2;
						num = 0;
					}
					else
					{
						yIUILoopScroll2 = surveyScroll2;
						num = 3;
					}
					break;
				}
				case 6:
					CultivationSurveyPanel.PlayViewRootShow((RectTransform)(((CultivationSurveyPanelBase)(this)).u_ComTaskListViewRectTransform));
					return;
				case 0:
					return;
				case 3:
					((ETTask)(((YIUILoopScroll<CultivationSurveyItemData, CultivationSurveyItem>)(yIUILoopScroll2)).PlayElementAnimEvent((UIAnimationAdapter.UIAnimEvent)(0), (((byte)(0))) != 0))).Coroutine();
					return;
				case 1:
					((GameObject)(((UnityEngine.Component)(((CultivationSurveyPanelBase)(this)).u_ComSurveyListViewRectTransform)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					((GameObject)(((UnityEngine.Component)(((CultivationSurveyPanelBase)(this)).u_ComTaskListViewRectTransform)).gameObject)).SetActive((((byte)(1))) != 0);
					((TMP_Text)(((CultivationSurveyPanelBase)(this)).u_ComText_ProgressTextMeshProUGUI)).text = (string)(ZString.Format((string)("<color=#9e64ff>{0}</color>/{1}"), (_targetComplete), (_targetCount)));
					((TMP_Text)(((CultivationSurveyPanelBase)(this)).u_ComTxt_TitleTextMeshProUGUI)).text = (string)(((UIDataValueBase<string>)(((CultivationSurveyPanelBase)(this)).u_DataTargetName)).GetValue());
					if (flag)
					{
						num = 6;
						break;
					}
					return;
				case 7:
					((GameObject)(((UnityEngine.Component)(((CultivationSurveyPanelBase)(this)).u_ComSurveyListViewRectTransform)).gameObject)).SetActive((((byte)(1))) != 0);
					((GameObject)(((UnityEngine.Component)(((CultivationSurveyPanelBase)(this)).u_ComTaskListViewRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
					((TMP_Text)(((CultivationSurveyPanelBase)(this)).u_ComText_ProgressTextMeshProUGUI)).text = (string)(ZString.Format((string)("<color=#9e64ff>{0}</color>/{1}"), (_surveyComplete), (_surveyCount)));
					((TMP_Text)(((CultivationSurveyPanelBase)(this)).u_ComTxt_TitleTextMeshProUGUI)).text = (string)(((UIDataValueBase<string>)(((CultivationSurveyPanelBase)(this)).u_DataSurveyName)).GetValue());
					if (flag)
					{
						num = 9;
						break;
					}
					return;
				case 14:
					{
						YIUILoopScroll<CultivationSurveyItemData, CultivationSurveyItem2> surveyScroll = _surveyScroll2;
						if (surveyScroll == null)
						{
							yIUILoopScroll = surveyScroll;
							num = 2;
						}
						else
						{
							yIUILoopScroll = surveyScroll;
							num = 11;
						}
						break;
					}
					IL_0389:
					num3 = num2;
					num = 13;
					break;
				}
			}
		}

		private static void PlayViewRootShow(RectTransform viewRect)
		{
			UIAnimationAdapter uIAnimationAdapter = default;
						goto __obf_state_722_default;
			__obf_state_722_2:
				((ETTask)(((UIAnimationAdapter)(uIAnimationAdapter)).PlayByAnimEvent((UIAnimationAdapter.UIAnimEvent)(0), (0)))).Coroutine();
				return;
			__obf_state_722_default:
				if ((UnityEngine.Object)(viewRect) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_722_1;
			__obf_state_722_1:
				uIAnimationAdapter = ((UnityEngine.Component)(viewRect)).GetComponent<UIAnimationAdapter>();
				if ((UnityEngine.Object)(uIAnimationAdapter) != (UnityEngine.Object)(null))
				{
					goto __obf_state_722_2;
				}
				return;


		}

		private void RefreshTabAnim()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
				{
					ViewState? appliedTabState = _appliedTabState;
					ViewState viewState = _viewState;
					if (ExprUtility.And(((appliedTabState.GetValueOrDefault() == viewState) ? 1 : 0), (appliedTabState.HasValue ? 1 : 0)) != 0)
					{
						return;
					}
					break;
				}
				case 1:
					_appliedTabState = _viewState;
					((CultivationSurveyPanel)(this)).PlayTabAnim((Animator)(((CultivationSurveyPanelBase)(this)).u_ComBtn_SurveyProgressAnimator), (((_viewState == (ViewState)(0)) ? ((byte)1) : ((byte)0))) != 0, (1913848805));
					((CultivationSurveyPanel)(this)).PlayTabAnim((Animator)(((CultivationSurveyPanelBase)(this)).u_ComBtn_UnlockConditionAnimator), (((_viewState == (ViewState)(1)) ? ((byte)1) : ((byte)0))) != 0, (1913848805));
					return;
				}
				num = 1;
			}
		}

		private void PlayTabAnim(Animator animator, bool selected, float normalizedTime)
		{
			int num = 0;
			Animator animator4 = default;
			Animator animator2 = default;
			int num2 = default;
			while (true)
			{
				Animator animator3;
				int num3;
				switch (num)
				{
				case 3:
					if (!((Behaviour)(animator)).isActiveAndEnabled)
					{
						return;
					}
					num = 1;
					break;
				case 1:
					if (!selected)
					{
						animator4 = animator;
						num = 2;
					}
					else
					{
						animator4 = animator;
						num = 5;
					}
					break;
				case 2:
					animator3 = animator4;
					num3 = TabOffAnimHash;
					goto IL_008b;
				default:
					if (!(UnityEngine.Object)(animator) == (UnityEngine.Object)(null))
					{
						num = 3;
						break;
					}
					return;
				case 5:
					animator3 = animator4;
					num3 = TabOnAnimHash;
					goto IL_008b;
				case 4:
					{
						((Animator)(animator2)).Play((num2), (0), (normalizedTime));
						return;
					}
					IL_008b:
					num2 = num3;
					animator2 = animator3;
					num = 4;
					break;
				}
			}
		}

		protected override void OnEnable()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (!_appliedTabState.HasValue)
					{
						return;
					}
					break;
				case 0:
				{
					((CultivationSurveyPanel)(this)).PlayTabAnim((Animator)(((CultivationSurveyPanelBase)(this)).u_ComBtn_SurveyProgressAnimator), (((_appliedTabState == (ViewState?)(0)) ? ((byte)1) : ((byte)0))) != 0, (1908845755));
					Animator animator = ((CultivationSurveyPanelBase)(this)).u_ComBtn_UnlockConditionAnimator;
					ViewState? appliedTabState = _appliedTabState;
					ViewState viewState = (ViewState)ExprUtility.Xor((-2097817526), (-2097817525));
					((CultivationSurveyPanel)(this)).PlayTabAnim((Animator)(animator), (((byte)ExprUtility.And(((appliedTabState.GetValueOrDefault() == viewState) ? 1 : 0), (appliedTabState.HasValue ? 1 : 0)))) != 0, (1908845755));
					return;
				}
				}
				num = 0;
			}
		}

		[AsyncStateMachine(typeof(<OnOpen>d__57))]
		protected unsafe override ETTask<bool> OnOpen()
		{
			<OnOpen>d__57 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void OnOpenTweenStart()
		{
			((BasePanel)(this)).OnOpenTweenStart();
			((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30038), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)(0))) != 0, (GameObject)(null), (-1));
		}

		protected override void OnCloseTweenStart()
		{
			((BasePanel)(this)).OnCloseTweenStart();
			((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30039), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)(0))) != 0, (GameObject)(null), (-1));
		}

		[AsyncStateMachine(typeof(<OnOpen>d__60))]
		public unsafe ETTask<bool> OnOpen(CultivationSurveyPanelData data)
		{
			<OnOpen>d__60 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.data = data;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnCloseTween>d__61))]
		protected unsafe override ETTask OnCloseTween()
		{
			<OnCloseTween>d__61 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<CloseChildTween>d__62))]
		private unsafe ETTask CloseChildTween()
		{
			<CloseChildTween>d__62 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void AddTargetListCall(TargetTaskItem data)
		{
			_cultivationTask.Add(data);
		}

		private unsafe void SyncTaskGuideLineWidth()
		{
			RectTransform rectTransform = default;
			UnityEngine.UI.YIUILoopScrollRect.LoopHorizontalScrollRect loopHorizontalScrollRect = default;
						goto __obf_state_723_default;
			__obf_state_723_0:
				rectTransform = ((CultivationSurveyPanelBase)(this)).u_ComGuideLineRectTransform;
				if ((UnityEngine.Object)(rectTransform) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_723_2;
			__obf_state_723_1:
				if ((UnityEngine.Object)(((UnityEngine.UI.YIUILoopScrollRect.LoopScrollRectBase)(loopHorizontalScrollRect)).content) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_723_0;
			__obf_state_723_default:
				loopHorizontalScrollRect = ((CultivationSurveyPanelBase)(this)).u_ComLoopScrollHorizontalLoopHorizontalScrollRect;
				if ((UnityEngine.Object)(loopHorizontalScrollRect) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_723_1;
			__obf_state_723_2:
				{
					LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)(((UnityEngine.UI.YIUILoopScrollRect.LoopScrollRectBase)(loopHorizontalScrollRect)).content));
					Rect rect = ((RectTransform)(((UnityEngine.UI.YIUILoopScrollRect.LoopScrollRectBase)(loopHorizontalScrollRect)).content)).rect;
					float x = ((Rect*)((nint)(&rect)))->width;
					((RectTransform)(rectTransform)).anchorMin = (new Vector2(1913848805, ((RectTransform)(rectTransform)).anchorMin.y));
					((RectTransform)(rectTransform)).anchorMax = (new Vector2(1913848805, ((RectTransform)(rectTransform)).anchorMax.y));
					((RectTransform)(rectTransform)).pivot = (new Vector2(1913848805, ((RectTransform)(rectTransform)).pivot.y));
					((RectTransform)(rectTransform)).anchoredPosition = (new Vector2(1913848805, ((RectTransform)(rectTransform)).anchoredPosition.y));
					((RectTransform)(rectTransform)).sizeDelta = (new Vector2(x, ((RectTransform)(rectTransform)).sizeDelta.y));
					return;
				}


		}

		protected override void OnEventCloseAction()
		{
			((BasePanel)(this)).Close((((byte)(1))) != 0, (((byte)(0))) != 0, (EWindowCloseOption)(0));
		}

		protected override void OnEventSwitchViewAction(int p1)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					((CultivationSurveyPanel)(this)).RefreshTaskView();
					return;
				}
				((CultivationSurveyPanel)(this)).viewState = (CultivationSurveyPanel.ViewState)(p1);
				if (p1 == ExprUtility.Xor((-2097817526), (-2097817525)))
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		private void RefreshTaskView()
		{
			_taskListShowPlayed = (byte)(1) != 0;
			LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)(((UnityEngine.UI.YIUILoopScrollRect.LoopScrollRectBase)(((CultivationSurveyPanelBase)(this)).u_ComLoopScrollHorizontalLoopHorizontalScrollRect_1)).content));
			((YIUILoopScroll<List<TargetTaskItemData>, Item_SurveyClueList>)(_targetScroll)).RefreshCells();
		}

		protected override void OnEventSwitchTipsAction()
		{
			((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<Panel_SmallTipsPanel, Panel_SmallTipsPanelData>((Panel_SmallTipsPanelData)(new Panel_SmallTipsPanelData
			{
				target = (((UnityEngine.Component)(((CultivationSurveyPanelBase)(this)).u_ComBtn_TipsUIButton)).transform as RectTransform),
				desc = YIUIL10N.GetText((((CultivationSurveyPanel)(this)).TipsID)),
				corner = (TipsAlignCorner)(1),
				dir = (TipsAlignDir)ExprUtility.Add((2018297415), (-2018297411))
			}), (EWindowOpenOption)(0)))).Coroutine();
		}
	}
}
