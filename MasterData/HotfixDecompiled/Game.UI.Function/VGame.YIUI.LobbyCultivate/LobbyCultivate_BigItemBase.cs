namespace VGame.YIUI.LobbyCultivate
{
	public abstract class LobbyCultivate_BigItemBase : BaseComponent
	{
		public enum EGrowth
		{
			Character,
			Protocol,
			ProtocolSkill
		}

		public enum ELock
		{
			Lock,
			Unlock
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnEventClickAction>d__69 : IAsyncStateMachine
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
					int num2 = ((num == 0) ? 1 : 0);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00b0;
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_00b0;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_00b0:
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

		public const string PkgName = "LobbyCultivate";

		public const string ResName = "LobbyCultivate_BigItem";

		public const string ResLoadPath = "VGameUI/LobbyCultivate/Prefabs/DependentRes/LobbyCultivate_BigItem.prefab";

		public UIStateBinder u_ComLobbyCultivate_StyleBinder { get; private set; }

		public UIStateBinder u_ComLobbyCultivate_LockBinder { get; private set; }

		public UIAnimationAdapter u_ComLobbyCultivate_BigItemUIAnimationAdapter { get; private set; }

		public CEdgeDetect u_ComLobbyCultivate_BigItemCEdgeDetect { get; private set; }

		public TextMeshProUGUI u_ComTxt_Tip_ExplanationTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_TitleTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_LockTextMeshProUGUI { get; private set; }

		public CanvasGroup u_ComUI_ClickCanvasGroup { get; private set; }

		public RectTransform u_ComNode_RedPoint { get; private set; }

		public RectTransform u_ComNode_RedPointNew { get; private set; }

		public UIAnimationAdapter u_ComItem_RedPointNewUIAnimationAdapter { get; private set; }

		public UIAnimationAdapter u_ComItem_RedPointOverloadUIAnimationAdapter_1 { get; private set; }

		public UIAnimationAdapter u_ComItem_RedPointFullUIAnimationAdapter { get; private set; }

		public TextMeshProUGUI u_ComTxt_ItemTextMeshProUGUI { get; private set; }

		public UITaskEventP0 u_EventClick { get; private set; }

		protected UITaskEventHandleP0 u_EventClickHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((LobbyCultivate_BigItemBase)(this)).u_ComLobbyCultivate_StyleBinder = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComLobbyCultivate_StyleBinder")));
			((LobbyCultivate_BigItemBase)(this)).u_ComLobbyCultivate_LockBinder = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComLobbyCultivate_LockBinder")));
			((LobbyCultivate_BigItemBase)(this)).u_ComLobbyCultivate_BigItemUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComLobbyCultivate_BigItemUIAnimationAdapter")));
			((LobbyCultivate_BigItemBase)(this)).u_ComLobbyCultivate_BigItemCEdgeDetect = (CEdgeDetect)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<CEdgeDetect>((string)("u_ComLobbyCultivate_BigItemCEdgeDetect")));
			((LobbyCultivate_BigItemBase)(this)).u_ComTxt_Tip_ExplanationTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_Tip_ExplanationTextMeshProUGUI")));
			((LobbyCultivate_BigItemBase)(this)).u_ComTxt_TitleTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_TitleTextMeshProUGUI")));
			((LobbyCultivate_BigItemBase)(this)).u_ComTxt_LockTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_LockTextMeshProUGUI")));
			((LobbyCultivate_BigItemBase)(this)).u_ComUI_ClickCanvasGroup = (CanvasGroup)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<CanvasGroup>((string)("u_ComUI_ClickCanvasGroup")));
			((LobbyCultivate_BigItemBase)(this)).u_ComNode_RedPoint = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComNode_RedPoint")));
			((LobbyCultivate_BigItemBase)(this)).u_ComNode_RedPointNew = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComNode_RedPointNew")));
			((LobbyCultivate_BigItemBase)(this)).u_ComItem_RedPointNewUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComItem_RedPointNewUIAnimationAdapter")));
			UIAnimationAdapter[] array = new UIAnimationAdapter[ExprUtility.Xor((-2097817526), (-2097817525))];
			array[0] = ((LobbyCultivate_BigItemBase)(this)).u_ComItem_RedPointNewUIAnimationAdapter;
			((UIBase)(this)).AddExtraAnimAdapter((array));
			((LobbyCultivate_BigItemBase)(this)).u_ComItem_RedPointOverloadUIAnimationAdapter_1 = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComItem_RedPointOverloadUIAnimationAdapter_1")));
			UIAnimationAdapter[] array2 = new UIAnimationAdapter[1];
			array2[0] = ((LobbyCultivate_BigItemBase)(this)).u_ComItem_RedPointOverloadUIAnimationAdapter_1;
			((UIBase)(this)).AddExtraAnimAdapter((array2));
			((LobbyCultivate_BigItemBase)(this)).u_ComItem_RedPointFullUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComItem_RedPointFullUIAnimationAdapter")));
			UIAnimationAdapter[] array3 = new UIAnimationAdapter[1];
			array3[0] = ((LobbyCultivate_BigItemBase)(this)).u_ComItem_RedPointFullUIAnimationAdapter;
			((UIBase)(this)).AddExtraAnimAdapter((array3));
			((LobbyCultivate_BigItemBase)(this)).u_ComTxt_ItemTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_ItemTextMeshProUGUI")));
			((LobbyCultivate_BigItemBase)(this)).u_EventClick = (UITaskEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UITaskEventP0>((string)("u_EventClick")));
			((LobbyCultivate_BigItemBase)(this)).u_EventClickHandle = (UITaskEventHandleP0)(((UITaskEventP0)(((LobbyCultivate_BigItemBase)(this)).u_EventClick)).Add((UITaskEventDelegate)(new UITaskEventDelegate(OnEventClickAction))));
		}

		protected sealed override void UnUIBind()
		{
			((UITaskEventP0)(((LobbyCultivate_BigItemBase)(this)).u_EventClick)).Remove((UITaskEventHandleP0)(((LobbyCultivate_BigItemBase)(this)).u_EventClickHandle));
		}

		[AsyncStateMachine(typeof(<OnEventClickAction>d__69))]
		protected unsafe virtual ETTask OnEventClickAction()
		{
			<OnEventClickAction>d__69 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public virtual void ApplyStateGrowth(EGrowth stateEnum)
		{
			((UIStateBinder)(((LobbyCultivate_BigItemBase)(this)).u_ComLobbyCultivate_StyleBinder)).ApplyState(((int)stateEnum));
		}

		public virtual void ApplyStateLock(ELock stateEnum)
		{
			((UIStateBinder)(((LobbyCultivate_BigItemBase)(this)).u_ComLobbyCultivate_LockBinder)).ApplyState(((int)stateEnum));
		}
	}
}
