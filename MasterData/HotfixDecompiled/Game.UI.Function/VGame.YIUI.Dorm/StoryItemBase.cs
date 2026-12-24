namespace VGame.YIUI.Dorm
{
	public abstract class StoryItemBase : BaseComponent
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnEventClickRewardAction>d__42 : IAsyncStateMachine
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
					int num2 = ((num != 0) ? 0 : 2);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_0080;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0080;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0080:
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

		public const string PkgName = "Dorm";

		public const string ResName = "StoryItem";

		public const string ResLoadPath = "VGameUI/Dorm/Prefabs/DependentRes/StoryItem.prefab";

		public TextMeshProUGUI u_ComTxtStoryNameTextMeshProUGUI { get; private set; }

		public Image u_ComImgIsBattleStoryImage { get; private set; }

		public RectTransform u_ComTxtIsOverRectTransform { get; private set; }

		public RectTransform u_ComLockStateRectTransform { get; private set; }

		public Image u_ComImgOverImage { get; private set; }

		public UIEventP0 u_EventClickSelect { get; private set; }

		protected UIEventHandleP0 u_EventClickSelectHandle { get; private set; }

		public UITaskEventP0 u_EventClickReward { get; private set; }

		protected UITaskEventHandleP0 u_EventClickRewardHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((StoryItemBase)(this)).u_ComTxtStoryNameTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxtStoryNameTextMeshProUGUI")));
			((StoryItemBase)(this)).u_ComImgIsBattleStoryImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImgIsBattleStoryImage")));
			((StoryItemBase)(this)).u_ComTxtIsOverRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComTxtIsOverRectTransform")));
			((StoryItemBase)(this)).u_ComLockStateRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComLockStateRectTransform")));
			((StoryItemBase)(this)).u_ComImgOverImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImgOverImage")));
			((StoryItemBase)(this)).u_EventClickSelect = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClickSelect")));
			((StoryItemBase)(this)).u_EventClickSelectHandle = (UIEventHandleP0)(((UIEventP0)(((StoryItemBase)(this)).u_EventClickSelect)).Add((UIEventDelegate)(new UIEventDelegate(OnEventClickSelectAction))));
			((StoryItemBase)(this)).u_EventClickReward = (UITaskEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UITaskEventP0>((string)("u_EventClickReward")));
			((StoryItemBase)(this)).u_EventClickRewardHandle = (UITaskEventHandleP0)(((UITaskEventP0)(((StoryItemBase)(this)).u_EventClickReward)).Add((UITaskEventDelegate)(new UITaskEventDelegate(OnEventClickRewardAction))));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((StoryItemBase)(this)).u_EventClickSelect)).Remove((UIEventHandleP0)(((StoryItemBase)(this)).u_EventClickSelectHandle));
			((UITaskEventP0)(((StoryItemBase)(this)).u_EventClickReward)).Remove((UITaskEventHandleP0)(((StoryItemBase)(this)).u_EventClickRewardHandle));
		}

		protected virtual void OnEventClickSelectAction()
		{
		}

		[AsyncStateMachine(typeof(<OnEventClickRewardAction>d__42))]
		protected unsafe virtual ETTask OnEventClickRewardAction()
		{
			<OnEventClickRewardAction>d__42 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
