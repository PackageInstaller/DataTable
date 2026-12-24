namespace VGame.YIUI.Lobby
{
	public abstract class Item_InteractiveGuidanceBase : BaseComponent
	{
		public enum EArrowDirection
		{
			Left,
			Right
		}

		public enum EInteractiveInfo
		{
			InteractionContent,
			InteractionPoint
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnEventClickCollectItemAction>d__25 : IAsyncStateMachine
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
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_009c;
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_009c;
						case 0:
							num = (<>1__state = 0);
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

		public const string PkgName = "Lobby";

		public const string ResName = "Item_InteractiveGuidance";

		public const string ResLoadPath = "VGameUI/Lobby/Prefabs/DependentRes/Items/Item_InteractiveGuidance.prefab";

		public UIStateBinder u_ComArrowDirection { get; private set; }

		public UIStateBinder u_ComInteractiveInfo { get; private set; }

		public Image u_ComIconImage { get; private set; }

		public UITaskEventP0 u_EventClickCollectItem { get; private set; }

		protected UITaskEventHandleP0 u_EventClickCollectItemHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_InteractiveGuidanceBase)(this)).u_ComArrowDirection = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComArrowDirection")));
			((Item_InteractiveGuidanceBase)(this)).u_ComInteractiveInfo = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComInteractiveInfo")));
			((Item_InteractiveGuidanceBase)(this)).u_ComIconImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComIconImage")));
			((Item_InteractiveGuidanceBase)(this)).u_EventClickCollectItem = (UITaskEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UITaskEventP0>((string)("u_EventClickCollectItem")));
			((Item_InteractiveGuidanceBase)(this)).u_EventClickCollectItemHandle = (UITaskEventHandleP0)(((UITaskEventP0)(((Item_InteractiveGuidanceBase)(this)).u_EventClickCollectItem)).Add((UITaskEventDelegate)(new UITaskEventDelegate(OnEventClickCollectItemAction))));
		}

		protected sealed override void UnUIBind()
		{
			((UITaskEventP0)(((Item_InteractiveGuidanceBase)(this)).u_EventClickCollectItem)).Remove((UITaskEventHandleP0)(((Item_InteractiveGuidanceBase)(this)).u_EventClickCollectItemHandle));
		}

		[AsyncStateMachine(typeof(<OnEventClickCollectItemAction>d__25))]
		protected unsafe virtual ETTask OnEventClickCollectItemAction()
		{
			<OnEventClickCollectItemAction>d__25 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public virtual void ApplyStateArrowDirection(EArrowDirection stateEnum)
		{
			((UIStateBinder)(((Item_InteractiveGuidanceBase)(this)).u_ComArrowDirection)).ApplyState(((int)stateEnum));
		}

		public virtual void ApplyStateInteractiveInfo(EInteractiveInfo stateEnum)
		{
			((UIStateBinder)(((Item_InteractiveGuidanceBase)(this)).u_ComInteractiveInfo)).ApplyState(((int)stateEnum));
		}
	}
}
