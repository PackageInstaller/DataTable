namespace VGame.YIUI.CharacterDetails
{
	public abstract class CharacterDetailsPanelBase : BasePanel
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnEventSelectConfirmAction>d__103 : IAsyncStateMachine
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
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_00df;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00df;
						case 0:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_00df:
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
		private struct <OnEventShowFullLevelInfoAction>d__101 : IAsyncStateMachine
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
					int num2 = ((num == 0) ? 1 : 3);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00df;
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
							goto IL_00df;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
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

		public const string PkgName = "CharacterDetails";

		public const string ResName = "CharacterDetailsPanel";

		public const string ResLoadPath = "VGameUI/CharacterDetails/Prefabs/CharacterDetailsPanel.prefab";

		public static string Item_CharaterList = "VGameUI/CharacterDetails/Prefabs/DependentRes/Item_CharaterList.prefab";

		public static string Item_Growth = "VGameUI/CharacterDetails/Prefabs/DependentRes/Item_Growth.prefab";

		public static string Btn_MenuPath = "VGameUI/Common/Prefabs/Item/Btn_Menu.prefab";

		public override EWindowOption WindowOption => (EWindowOption)(0);

		public override EPanelLayer Layer => (EPanelLayer)3;

		public override EPanelOption PanelOption => (EPanelOption)32;

		public override EPanelStackOption StackOption => (EPanelStackOption)2;

		public override int Priority => 0;

		public override EUICategory Category => (EUICategory)(0);

		public UIAnimationAdapter u_ComCharacterDetailsPanelUIAnimationAdapter { get; private set; }

		public UIButton u_ComBtn_MidUIButton { get; private set; }

		public TextMeshProUGUI u_ComNomalGreenTextTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComNomalWhiteTextTextMeshProUGUI { get; private set; }

		public RectTransform u_ComPop_CharaterSwitchParentRectTransform { get; private set; }

		public Animator u_ComPop_CharaterSwitchAnimator { get; private set; }

		public UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect u_ComLoopScrollVerticalGroupLoopVerticalScrollRect { get; private set; }

		public RectTransform u_ComMask_StyleDetailRectTransform { get; private set; }

		public Panel_Back u_UIPanel_Back { get; private set; }

		public Btn_Common_Big u_UIIncreaseBtn_New { get; private set; }

		public Item_CharaHead_1 u_UIItem_CharaHead_1 { get; private set; }

		public Btn_Common_Small u_UIBtn_Confirm_New { get; private set; }

		public Btn_Common_Small u_UIBtn_Cancel_New { get; private set; }

		public List<Btn_Common_Small> Btn_Common_SmallList { get; private set; }

		public UITaskEventP0 u_EventShowFullLevelInfo { get; private set; }

		protected UITaskEventHandleP0 u_EventShowFullLevelInfoHandle { get; private set; }

		public UIEventP0 u_EventSelectCancel { get; private set; }

		protected UIEventHandleP0 u_EventSelectCancelHandle { get; private set; }

		public UITaskEventP0 u_EventSelectConfirm { get; private set; }

		protected UITaskEventHandleP0 u_EventSelectConfirmHandle { get; private set; }

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
			lstRes.Add(Item_CharaterList);
			lstRes.Add(Item_Growth);
			lstRes.Add(Btn_MenuPath);
		}

		protected sealed override void UIBind()
		{
			((CharacterDetailsPanelBase)(this)).u_ComCharacterDetailsPanelUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComCharacterDetailsPanelUIAnimationAdapter")));
			((CharacterDetailsPanelBase)(this)).u_ComBtn_MidUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComBtn_MidUIButton")));
			((CharacterDetailsPanelBase)(this)).u_ComNomalGreenTextTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComNomalGreenTextTextMeshProUGUI")));
			((CharacterDetailsPanelBase)(this)).u_ComNomalWhiteTextTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComNomalWhiteTextTextMeshProUGUI")));
			((CharacterDetailsPanelBase)(this)).u_ComPop_CharaterSwitchParentRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComPop_CharaterSwitchParentRectTransform")));
			((CharacterDetailsPanelBase)(this)).u_ComPop_CharaterSwitchAnimator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComPop_CharaterSwitchAnimator")));
			((CharacterDetailsPanelBase)(this)).u_ComLoopScrollVerticalGroupLoopVerticalScrollRect = (UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect>((string)("u_ComLoopScrollVerticalGroupLoopVerticalScrollRect")));
			((CharacterDetailsPanelBase)(this)).u_ComMask_StyleDetailRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComMask_StyleDetailRectTransform")));
			((CharacterDetailsPanelBase)(this)).u_EventShowFullLevelInfo = (UITaskEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UITaskEventP0>((string)("u_EventShowFullLevelInfo")));
			((CharacterDetailsPanelBase)(this)).u_EventShowFullLevelInfoHandle = (UITaskEventHandleP0)(((UITaskEventP0)(((CharacterDetailsPanelBase)(this)).u_EventShowFullLevelInfo)).Add((UITaskEventDelegate)(new UITaskEventDelegate(OnEventShowFullLevelInfoAction))));
			((CharacterDetailsPanelBase)(this)).u_EventSelectCancel = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventSelectCancel")));
			((CharacterDetailsPanelBase)(this)).u_EventSelectCancelHandle = (UIEventHandleP0)(((UIEventP0)(((CharacterDetailsPanelBase)(this)).u_EventSelectCancel)).Add((UIEventDelegate)(new UIEventDelegate(OnEventSelectCancelAction))));
			((CharacterDetailsPanelBase)(this)).u_EventSelectConfirm = (UITaskEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UITaskEventP0>((string)("u_EventSelectConfirm")));
			((CharacterDetailsPanelBase)(this)).u_EventSelectConfirmHandle = (UITaskEventHandleP0)(((UITaskEventP0)(((CharacterDetailsPanelBase)(this)).u_EventSelectConfirm)).Add((UITaskEventDelegate)(new UITaskEventDelegate(OnEventSelectConfirmAction))));
			((CharacterDetailsPanelBase)(this)).u_UIPanel_Back = (Panel_Back)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Panel_Back>((string)("Panel_Back")));
			((CharacterDetailsPanelBase)(this)).u_UIIncreaseBtn_New = (Btn_Common_Big)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Btn_Common_Big>((string)("IncreaseBtn_New")));
			((CharacterDetailsPanelBase)(this)).u_UIItem_CharaHead_1 = (Item_CharaHead_1)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_CharaHead_1>((string)("Item_CharaHead_1")));
			((CharacterDetailsPanelBase)(this)).u_UIBtn_Confirm_New = (Btn_Common_Small)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Btn_Common_Small>((string)("Btn_Confirm_New")));
			((CharacterDetailsPanelBase)(this)).u_UIBtn_Cancel_New = (Btn_Common_Small)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Btn_Common_Small>((string)("Btn_Cancel_New")));
			((CharacterDetailsPanelBase)(this)).Btn_Common_SmallList = (List<Btn_Common_Small>)(new List<Btn_Common_Small>(2)
			{
				((CharacterDetailsPanelBase)(this)).u_UIBtn_Confirm_New,
				((CharacterDetailsPanelBase)(this)).u_UIBtn_Cancel_New
			});
		}

		protected sealed override void UnUIBind()
		{
			((UITaskEventP0)(((CharacterDetailsPanelBase)(this)).u_EventShowFullLevelInfo)).Remove((UITaskEventHandleP0)(((CharacterDetailsPanelBase)(this)).u_EventShowFullLevelInfoHandle));
			((UIEventP0)(((CharacterDetailsPanelBase)(this)).u_EventSelectCancel)).Remove((UIEventHandleP0)(((CharacterDetailsPanelBase)(this)).u_EventSelectCancelHandle));
			((UITaskEventP0)(((CharacterDetailsPanelBase)(this)).u_EventSelectConfirm)).Remove((UITaskEventHandleP0)(((CharacterDetailsPanelBase)(this)).u_EventSelectConfirmHandle));
		}

		[AsyncStateMachine(typeof(<OnEventShowFullLevelInfoAction>d__101))]
		protected unsafe virtual ETTask OnEventShowFullLevelInfoAction()
		{
			<OnEventShowFullLevelInfoAction>d__101 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected virtual void OnEventSelectCancelAction()
		{
		}

		[AsyncStateMachine(typeof(<OnEventSelectConfirmAction>d__103))]
		protected unsafe virtual ETTask OnEventSelectConfirmAction()
		{
			<OnEventSelectConfirmAction>d__103 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
