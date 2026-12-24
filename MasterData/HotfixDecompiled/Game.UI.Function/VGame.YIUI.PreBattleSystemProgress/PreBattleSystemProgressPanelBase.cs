namespace VGame.YIUI.PreBattleSystemProgress
{
	public abstract class PreBattleSystemProgressPanelBase : BasePanel
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnEventOnCloseAction>d__63 : IAsyncStateMachine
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
					int num2 = ((num == 0) ? 3 : 2);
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
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0044;
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_0044;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0044:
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

		public const string PkgName = "PreBattleSystemProgress";

		public const string ResName = "PreBattleSystemProgressPanel";

		public const string ResLoadPath = "VGameUI/PreBattleSystemProgress/Prefabs/PreBattleSystemProgressPanel.prefab";

		public override EWindowOption WindowOption => (EWindowOption)(0);

		public override EPanelLayer Layer => (EPanelLayer)3;

		public override EPanelOption PanelOption => (EPanelOption)ExprUtility.Multiply((-1691519837), (0));

		public override EPanelStackOption StackOption => (EPanelStackOption)(1);

		public override int Priority => ExprUtility.Multiply((-1691519837), (0));

		public Animator u_ComPreBattleSystemProgressPanelAnimator { get; private set; }

		public RectTransform u_ComItemListRectTransform { get; private set; }

		public UIButton u_ComYIUIButton_NoTextUIButton { get; private set; }

		public LoadItem u_UILoadItem_5 { get; private set; }

		public LoadItem u_UILoadItem_4 { get; private set; }

		public LoadItem u_UILoadItem_3 { get; private set; }

		public LoadItem u_UILoadItem_2 { get; private set; }

		public LoadItem u_UILoadItem_1 { get; private set; }

		public LoadItem u_UILoadItem { get; private set; }

		public List<LoadItem> LoadItemList { get; private set; }

		public UITaskEventP0 u_EventOnClose { get; private set; }

		protected UITaskEventHandleP0 u_EventOnCloseHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((PreBattleSystemProgressPanelBase)(this)).u_ComPreBattleSystemProgressPanelAnimator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComPreBattleSystemProgressPanelAnimator")));
			((PreBattleSystemProgressPanelBase)(this)).u_ComItemListRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComItemListRectTransform")));
			((PreBattleSystemProgressPanelBase)(this)).u_ComYIUIButton_NoTextUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComYIUIButton_NoTextUIButton")));
			((PreBattleSystemProgressPanelBase)(this)).u_EventOnClose = (UITaskEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UITaskEventP0>((string)("u_EventOnClose")));
			((PreBattleSystemProgressPanelBase)(this)).u_EventOnCloseHandle = (UITaskEventHandleP0)(((UITaskEventP0)(((PreBattleSystemProgressPanelBase)(this)).u_EventOnClose)).Add((UITaskEventDelegate)(new UITaskEventDelegate(OnEventOnCloseAction))));
			((PreBattleSystemProgressPanelBase)(this)).u_UILoadItem_5 = (LoadItem)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<LoadItem>((string)("LoadItem_5")));
			((PreBattleSystemProgressPanelBase)(this)).u_UILoadItem_4 = (LoadItem)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<LoadItem>((string)("LoadItem_4")));
			((PreBattleSystemProgressPanelBase)(this)).u_UILoadItem_3 = (LoadItem)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<LoadItem>((string)("LoadItem_3")));
			((PreBattleSystemProgressPanelBase)(this)).u_UILoadItem_2 = (LoadItem)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<LoadItem>((string)("LoadItem_2")));
			((PreBattleSystemProgressPanelBase)(this)).u_UILoadItem_1 = (LoadItem)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<LoadItem>((string)("LoadItem_1")));
			((PreBattleSystemProgressPanelBase)(this)).u_UILoadItem = (LoadItem)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<LoadItem>((string)("LoadItem")));
			((PreBattleSystemProgressPanelBase)(this)).LoadItemList = (List<LoadItem>)(new List<LoadItem>(6)
			{
				((PreBattleSystemProgressPanelBase)(this)).u_UILoadItem_5,
				((PreBattleSystemProgressPanelBase)(this)).u_UILoadItem_4,
				((PreBattleSystemProgressPanelBase)(this)).u_UILoadItem_3,
				((PreBattleSystemProgressPanelBase)(this)).u_UILoadItem_2,
				((PreBattleSystemProgressPanelBase)(this)).u_UILoadItem_1,
				((PreBattleSystemProgressPanelBase)(this)).u_UILoadItem
			});
		}

		protected sealed override void UnUIBind()
		{
			((UITaskEventP0)(((PreBattleSystemProgressPanelBase)(this)).u_EventOnClose)).Remove((UITaskEventHandleP0)(((PreBattleSystemProgressPanelBase)(this)).u_EventOnCloseHandle));
		}

		[AsyncStateMachine(typeof(<OnEventOnCloseAction>d__63))]
		protected unsafe virtual ETTask OnEventOnCloseAction()
		{
			<OnEventOnCloseAction>d__63 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
