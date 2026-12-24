namespace VGame.YIUI.LobbyCultivate
{
	public abstract class LobbyCultivate_SmallItemBase : BaseComponent
	{
		public enum EMemory
		{
			Record,
			Inherit,
			Memory
		}

		public enum ELock
		{
			Unlock,
			Lock
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnEventClickAction>d__57 : IAsyncStateMachine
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
					int num2 = ((num != 0) ? 3 : 2);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0068;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_0068;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0068:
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

		public const string PkgName = "LobbyCultivate";

		public const string ResName = "LobbyCultivate_SmallItem";

		public const string ResLoadPath = "VGameUI/LobbyCultivate/Prefabs/DependentRes/LobbyCultivate_SmallItem.prefab";

		public UIStateBinder u_ComLobbyCultivate_StyleBinder { get; private set; }

		public UIStateBinder u_ComLobbyCultivate_LockBinder { get; private set; }

		public UIAnimationAdapter u_ComLobbyCultivate_SmallItemUIAnimationAdapter { get; private set; }

		public CEdgeDetect u_ComLobbyCultivate_SmallItemCEdgeDetect { get; private set; }

		public TextMeshProUGUI u_ComTxt_Tip_ExplanationTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_TitleTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_LockTextMeshProUGUI { get; private set; }

		public CanvasGroup u_ComUI_ClickCanvasGroup { get; private set; }

		public UIAnimationAdapter u_ComItem_RedPointUIAnimationAdapter { get; private set; }

		public UIAnimationAdapter u_ComItem_RedPointRecordedUIAnimationAdapter { get; private set; }

		public UIAnimationAdapter u_ComItem_RedPointFullUIAnimationAdapter { get; private set; }

		public UITaskEventP0 u_EventClick { get; private set; }

		protected UITaskEventHandleP0 u_EventClickHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((LobbyCultivate_SmallItemBase)(this)).u_ComLobbyCultivate_StyleBinder = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComLobbyCultivate_StyleBinder")));
			((LobbyCultivate_SmallItemBase)(this)).u_ComLobbyCultivate_LockBinder = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComLobbyCultivate_LockBinder")));
			((LobbyCultivate_SmallItemBase)(this)).u_ComLobbyCultivate_SmallItemUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComLobbyCultivate_SmallItemUIAnimationAdapter")));
			((LobbyCultivate_SmallItemBase)(this)).u_ComLobbyCultivate_SmallItemCEdgeDetect = (CEdgeDetect)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<CEdgeDetect>((string)("u_ComLobbyCultivate_SmallItemCEdgeDetect")));
			((LobbyCultivate_SmallItemBase)(this)).u_ComTxt_Tip_ExplanationTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_Tip_ExplanationTextMeshProUGUI")));
			((LobbyCultivate_SmallItemBase)(this)).u_ComTxt_TitleTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_TitleTextMeshProUGUI")));
			((LobbyCultivate_SmallItemBase)(this)).u_ComTxt_LockTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_LockTextMeshProUGUI")));
			((LobbyCultivate_SmallItemBase)(this)).u_ComUI_ClickCanvasGroup = (CanvasGroup)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<CanvasGroup>((string)("u_ComUI_ClickCanvasGroup")));
			((LobbyCultivate_SmallItemBase)(this)).u_ComItem_RedPointUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComItem_RedPointUIAnimationAdapter")));
			UIAnimationAdapter[] array = new UIAnimationAdapter[ExprUtility.Xor((-2097817526), (-2097817525))];
			array[ExprUtility.Multiply((-1691519837), (0))] = ((LobbyCultivate_SmallItemBase)(this)).u_ComItem_RedPointUIAnimationAdapter;
			((UIBase)(this)).AddExtraAnimAdapter((array));
			((LobbyCultivate_SmallItemBase)(this)).u_ComItem_RedPointRecordedUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComItem_RedPointRecordedUIAnimationAdapter")));
			UIAnimationAdapter[] array2 = new UIAnimationAdapter[ExprUtility.Xor((-2097817526), (-2097817525))];
			array2[ExprUtility.Multiply((-1691519837), (0))] = ((LobbyCultivate_SmallItemBase)(this)).u_ComItem_RedPointRecordedUIAnimationAdapter;
			((UIBase)(this)).AddExtraAnimAdapter((array2));
			((LobbyCultivate_SmallItemBase)(this)).u_ComItem_RedPointFullUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComItem_RedPointFullUIAnimationAdapter")));
			UIAnimationAdapter[] array3 = new UIAnimationAdapter[1];
			array3[ExprUtility.Multiply((-1691519837), (0))] = ((LobbyCultivate_SmallItemBase)(this)).u_ComItem_RedPointFullUIAnimationAdapter;
			((UIBase)(this)).AddExtraAnimAdapter((array3));
			((LobbyCultivate_SmallItemBase)(this)).u_EventClick = (UITaskEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UITaskEventP0>((string)("u_EventClick")));
			((LobbyCultivate_SmallItemBase)(this)).u_EventClickHandle = (UITaskEventHandleP0)(((UITaskEventP0)(((LobbyCultivate_SmallItemBase)(this)).u_EventClick)).Add((UITaskEventDelegate)(new UITaskEventDelegate(OnEventClickAction))));
		}

		protected sealed override void UnUIBind()
		{
			((UITaskEventP0)(((LobbyCultivate_SmallItemBase)(this)).u_EventClick)).Remove((UITaskEventHandleP0)(((LobbyCultivate_SmallItemBase)(this)).u_EventClickHandle));
		}

		[AsyncStateMachine(typeof(<OnEventClickAction>d__57))]
		protected unsafe virtual ETTask OnEventClickAction()
		{
			<OnEventClickAction>d__57 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public virtual void ApplyStateMemory(EMemory stateEnum)
		{
			((UIStateBinder)(((LobbyCultivate_SmallItemBase)(this)).u_ComLobbyCultivate_StyleBinder)).ApplyState(((int)stateEnum));
		}

		public virtual void ApplyStateLock(ELock stateEnum)
		{
			((UIStateBinder)(((LobbyCultivate_SmallItemBase)(this)).u_ComLobbyCultivate_LockBinder)).ApplyState(((int)stateEnum));
		}
	}
}
