namespace VGame.YIUI.NewbieGuideFacePopStyle
{
	public abstract class NewbieGuideFacePopStylePanelBase : BasePanel
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnEventCloseAction>d__71 : IAsyncStateMachine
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
					int num2 = ((num != 0) ? 3 : 0);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_009c;
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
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
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_009c:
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

		public const string PkgName = "NewbieGuideFacePopStyle";

		public const string ResName = "NewbieGuideFacePopStylePanel";

		public const string ResLoadPath = "VGameUI/NewbieGuideFacePopStyle/Prefabs/NewbieGuideFacePopStylePanel.prefab";

		public static string NewbieGuideFacePopStyleItem = "VGameUI/NewbieGuideFacePopStyle/Prefabs/DependentRes/NewbieGuideFacePopStyleItem.prefab";

		public override EWindowOption WindowOption => (EWindowOption)(0);

		public override EPanelLayer Layer => (EPanelLayer)2;

		public override EPanelOption PanelOption => (EPanelOption)(0);

		public override EPanelStackOption StackOption => (EPanelStackOption)2;

		public override int Priority => 1;

		public TextMeshProUGUI u_ComTxt_TipsTextMeshProUGUI { get; private set; }

		public UIButton u_ComBtn_PageUpUIButton { get; private set; }

		public UIButton u_ComBtn_PageDownUIButton { get; private set; }

		public UIButton u_ComImg_MaskUIButton { get; private set; }

		public UnityEngine.UI.YIUILoopScrollRect.LoopHorizontalScrollRect u_ComLoopScrollHorizontalLoopHorizontalScrollRect { get; private set; }

		public Animator u_ComNewbieGuideFacePopStylePanelAnimator { get; private set; }

		public RectTransform u_ComNode_TutorialCultivationTipsRectTransform { get; private set; }

		public UIEventP0 u_EventPageUp { get; private set; }

		protected UIEventHandleP0 u_EventPageUpHandle { get; private set; }

		public UIEventP0 u_EventPageDown { get; private set; }

		protected UIEventHandleP0 u_EventPageDownHandle { get; private set; }

		public UITaskEventP0 u_EventClose { get; private set; }

		protected UITaskEventHandleP0 u_EventCloseHandle { get; private set; }

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
			lstRes.Add(NewbieGuideFacePopStyleItem);
		}

		protected sealed override void UIBind()
		{
			((NewbieGuideFacePopStylePanelBase)(this)).u_ComTxt_TipsTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_TipsTextMeshProUGUI")));
			((NewbieGuideFacePopStylePanelBase)(this)).u_ComBtn_PageUpUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComBtn_PageUpUIButton")));
			((NewbieGuideFacePopStylePanelBase)(this)).u_ComBtn_PageDownUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComBtn_PageDownUIButton")));
			((NewbieGuideFacePopStylePanelBase)(this)).u_ComImg_MaskUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComImg_MaskUIButton")));
			((NewbieGuideFacePopStylePanelBase)(this)).u_ComLoopScrollHorizontalLoopHorizontalScrollRect = (UnityEngine.UI.YIUILoopScrollRect.LoopHorizontalScrollRect)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UnityEngine.UI.YIUILoopScrollRect.LoopHorizontalScrollRect>((string)("u_ComLoopScrollHorizontalLoopHorizontalScrollRect")));
			((NewbieGuideFacePopStylePanelBase)(this)).u_ComNewbieGuideFacePopStylePanelAnimator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComNewbieGuideFacePopStylePanelAnimator")));
			((NewbieGuideFacePopStylePanelBase)(this)).u_ComNode_TutorialCultivationTipsRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComNode_TutorialCultivationTipsRectTransform")));
			((NewbieGuideFacePopStylePanelBase)(this)).u_EventPageUp = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventPageUp")));
			((NewbieGuideFacePopStylePanelBase)(this)).u_EventPageUpHandle = (UIEventHandleP0)(((UIEventP0)(((NewbieGuideFacePopStylePanelBase)(this)).u_EventPageUp)).Add((UIEventDelegate)(new UIEventDelegate(OnEventPageUpAction))));
			((NewbieGuideFacePopStylePanelBase)(this)).u_EventPageDown = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventPageDown")));
			((NewbieGuideFacePopStylePanelBase)(this)).u_EventPageDownHandle = (UIEventHandleP0)(((UIEventP0)(((NewbieGuideFacePopStylePanelBase)(this)).u_EventPageDown)).Add((UIEventDelegate)(new UIEventDelegate(OnEventPageDownAction))));
			((NewbieGuideFacePopStylePanelBase)(this)).u_EventClose = (UITaskEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UITaskEventP0>((string)("u_EventClose")));
			((NewbieGuideFacePopStylePanelBase)(this)).u_EventCloseHandle = (UITaskEventHandleP0)(((UITaskEventP0)(((NewbieGuideFacePopStylePanelBase)(this)).u_EventClose)).Add((UITaskEventDelegate)(new UITaskEventDelegate(OnEventCloseAction))));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((NewbieGuideFacePopStylePanelBase)(this)).u_EventPageUp)).Remove((UIEventHandleP0)(((NewbieGuideFacePopStylePanelBase)(this)).u_EventPageUpHandle));
			((UIEventP0)(((NewbieGuideFacePopStylePanelBase)(this)).u_EventPageDown)).Remove((UIEventHandleP0)(((NewbieGuideFacePopStylePanelBase)(this)).u_EventPageDownHandle));
			((UITaskEventP0)(((NewbieGuideFacePopStylePanelBase)(this)).u_EventClose)).Remove((UITaskEventHandleP0)(((NewbieGuideFacePopStylePanelBase)(this)).u_EventCloseHandle));
		}

		protected virtual void OnEventPageUpAction()
		{
		}

		protected virtual void OnEventPageDownAction()
		{
		}

		[AsyncStateMachine(typeof(<OnEventCloseAction>d__71))]
		protected unsafe virtual ETTask OnEventCloseAction()
		{
			<OnEventCloseAction>d__71 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
