namespace VGame.YIUI.CultivationSchedule
{
	public abstract class Item_Cultivation_HeadGroupBase : BaseComponent
	{
		public enum EisExpand
		{
			State0_未展开,
			State1_展开
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnEventClickAction>d__37 : IAsyncStateMachine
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
					int num2 = ((num != 0) ? 1 : 3);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_0041;
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0041;
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 0:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0041:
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

		public const string PkgName = "CultivationSchedule";

		public const string ResName = "Item_Cultivation_HeadGroup";

		public const string ResLoadPath = "VGameUI/CultivationSchedule/Prefabs/New/Item_Cultivation_HeadGroup.prefab";

		public YIUIPrefabSlot u_ComSlot_HeadYIUIPrefabSlot { get; private set; }

		public YIUIPrefabSlot u_ComSlot_Head_SpecialityYIUIPrefabSlot { get; private set; }

		public UIAnimationAdapter u_ComUIAnimationAdapter { get; private set; }

		public UIStateBinder u_ComItem_Cultivation_HeadGroupUIStateBinder { get; private set; }

		public Item_Cultivation_Head u_UIItem_Cultivation_Head { get; private set; }

		public Item_Cultivation_Head_Speciality u_UIItem_Cultivation_Head_Speciality { get; private set; }

		public UITaskEventP0 u_EventClick { get; private set; }

		protected UITaskEventHandleP0 u_EventClickHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_Cultivation_HeadGroupBase)(this)).u_ComSlot_HeadYIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_HeadYIUIPrefabSlot")));
			((Item_Cultivation_HeadGroupBase)(this)).u_ComSlot_Head_SpecialityYIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_Head_SpecialityYIUIPrefabSlot")));
			((Item_Cultivation_HeadGroupBase)(this)).u_ComUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComUIAnimationAdapter")));
			((Item_Cultivation_HeadGroupBase)(this)).u_ComItem_Cultivation_HeadGroupUIStateBinder = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComItem_Cultivation_HeadGroupUIStateBinder")));
			((Item_Cultivation_HeadGroupBase)(this)).u_EventClick = (UITaskEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UITaskEventP0>((string)("u_EventClick")));
			((Item_Cultivation_HeadGroupBase)(this)).u_EventClickHandle = (UITaskEventHandleP0)(((UITaskEventP0)(((Item_Cultivation_HeadGroupBase)(this)).u_EventClick)).Add((UITaskEventDelegate)(new UITaskEventDelegate(OnEventClickAction))));
			((Item_Cultivation_HeadGroupBase)(this)).u_UIItem_Cultivation_Head = (Item_Cultivation_Head)(YIUIFactory.InstantiateResetToFullScreen<Item_Cultivation_Head>((RectTransform)(((Item_Cultivation_HeadGroupBase)(this)).u_ComSlot_HeadYIUIPrefabSlot.rectTransform)));
			((UIBase)(this)).AddUIBase((string)("u_UIItem_Cultivation_Head"), (UIBase)(((Item_Cultivation_HeadGroupBase)(this)).u_UIItem_Cultivation_Head));
			((Item_Cultivation_HeadGroupBase)(this)).u_ComSlot_HeadYIUIPrefabSlot.rumTimeChildUIBase = ((Item_Cultivation_HeadGroupBase)(this)).u_UIItem_Cultivation_Head;
			((Item_Cultivation_HeadGroupBase)(this)).u_UIItem_Cultivation_Head_Speciality = (Item_Cultivation_Head_Speciality)(YIUIFactory.InstantiateResetToFullScreen<Item_Cultivation_Head_Speciality>((RectTransform)(((Item_Cultivation_HeadGroupBase)(this)).u_ComSlot_Head_SpecialityYIUIPrefabSlot.rectTransform)));
			((UIBase)(this)).AddUIBase((string)("u_UIItem_Cultivation_Head_Speciality"), (UIBase)(((Item_Cultivation_HeadGroupBase)(this)).u_UIItem_Cultivation_Head_Speciality));
			((Item_Cultivation_HeadGroupBase)(this)).u_ComSlot_Head_SpecialityYIUIPrefabSlot.rumTimeChildUIBase = ((Item_Cultivation_HeadGroupBase)(this)).u_UIItem_Cultivation_Head_Speciality;
		}

		protected sealed override void UnUIBind()
		{
			((UITaskEventP0)(((Item_Cultivation_HeadGroupBase)(this)).u_EventClick)).Remove((UITaskEventHandleP0)(((Item_Cultivation_HeadGroupBase)(this)).u_EventClickHandle));
		}

		[AsyncStateMachine(typeof(<OnEventClickAction>d__37))]
		protected unsafe virtual ETTask OnEventClickAction()
		{
			<OnEventClickAction>d__37 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected virtual void ApplyStateisExpand(EisExpand stateEnum)
		{
			((UIStateBinder)(((Item_Cultivation_HeadGroupBase)(this)).u_ComItem_Cultivation_HeadGroupUIStateBinder)).ApplyState(((int)stateEnum));
		}
	}
}
