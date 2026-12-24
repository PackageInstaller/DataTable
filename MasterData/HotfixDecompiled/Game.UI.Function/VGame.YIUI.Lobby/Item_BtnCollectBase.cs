namespace VGame.YIUI.Lobby
{
	public abstract class Item_BtnCollectBase : BaseComponent
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnEventClickCollectItemAction>d__37 : IAsyncStateMachine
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
					int num2 = ((num != 0) ? 0 : 1);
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
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_0049;
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0049;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0049:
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

		public const string PkgName = "Lobby";

		public const string ResName = "Item_BtnCollect";

		public const string ResLoadPath = "VGameUI/Lobby/Prefabs/DependentRes/Items/Item_BtnCollect.prefab";

		public UIAnimationAdapter u_ComItem_BtnCollectUIAnimationAdapter { get; private set; }

		public Image u_ComCollectDeco { get; private set; }

		public Image u_ComCollectIcon { get; private set; }

		public TextMeshProUGUI u_ComCollectNum { get; private set; }

		public TextMeshProUGUI u_ComCollectName { get; private set; }

		public RectTransform u_ComLockRectTransform { get; private set; }

		public UITaskEventP0 u_EventClickCollectItem { get; private set; }

		protected UITaskEventHandleP0 u_EventClickCollectItemHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_BtnCollectBase)(this)).u_ComItem_BtnCollectUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComItem_BtnCollectUIAnimationAdapter")));
			((Item_BtnCollectBase)(this)).u_ComCollectDeco = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComCollectDeco")));
			((Item_BtnCollectBase)(this)).u_ComCollectIcon = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComCollectIcon")));
			((Item_BtnCollectBase)(this)).u_ComCollectNum = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComCollectNum")));
			((Item_BtnCollectBase)(this)).u_ComCollectName = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComCollectName")));
			((Item_BtnCollectBase)(this)).u_ComLockRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComLockRectTransform")));
			((Item_BtnCollectBase)(this)).u_EventClickCollectItem = (UITaskEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UITaskEventP0>((string)("u_EventClickCollectItem")));
			((Item_BtnCollectBase)(this)).u_EventClickCollectItemHandle = (UITaskEventHandleP0)(((UITaskEventP0)(((Item_BtnCollectBase)(this)).u_EventClickCollectItem)).Add((UITaskEventDelegate)(new UITaskEventDelegate(OnEventClickCollectItemAction))));
		}

		protected sealed override void UnUIBind()
		{
			((UITaskEventP0)(((Item_BtnCollectBase)(this)).u_EventClickCollectItem)).Remove((UITaskEventHandleP0)(((Item_BtnCollectBase)(this)).u_EventClickCollectItemHandle));
		}

		[AsyncStateMachine(typeof(<OnEventClickCollectItemAction>d__37))]
		protected unsafe virtual ETTask OnEventClickCollectItemAction()
		{
			<OnEventClickCollectItemAction>d__37 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
