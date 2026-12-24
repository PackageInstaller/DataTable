namespace VGame.YIUI.CultivationNightHealing
{
	public abstract class CultivationStatusBrief_NightHealingBase : BaseComponent
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnEventOnClickAction>d__25 : IAsyncStateMachine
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
					int num2 = ((num == 0) ? 0 : 3);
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
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0049;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0049:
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

		public const string PkgName = "CultivationNightHealing";

		public const string ResName = "CultivationStatusBrief_NightHealing";

		public const string ResLoadPath = "VGameUI/CultivationNightHealing/Prefabs/Item/CultivationStatusBrief_NightHealing.prefab";

		public RectTransform u_ComArrowPosRectTransform { get; private set; }

		public Image u_ComCultivationStatusBrief_NightHealingImage { get; private set; }

		public UIButton u_ComCultivationStatusBrief_NightHealingUIButton { get; private set; }

		public UITaskEventP0 u_EventOnClick { get; private set; }

		protected UITaskEventHandleP0 u_EventOnClickHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((CultivationStatusBrief_NightHealingBase)(this)).u_ComArrowPosRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComArrowPosRectTransform")));
			((CultivationStatusBrief_NightHealingBase)(this)).u_ComCultivationStatusBrief_NightHealingImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComCultivationStatusBrief_NightHealingImage")));
			((CultivationStatusBrief_NightHealingBase)(this)).u_ComCultivationStatusBrief_NightHealingUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComCultivationStatusBrief_NightHealingUIButton")));
			((CultivationStatusBrief_NightHealingBase)(this)).u_EventOnClick = (UITaskEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UITaskEventP0>((string)("u_EventOnClick")));
			((CultivationStatusBrief_NightHealingBase)(this)).u_EventOnClickHandle = (UITaskEventHandleP0)(((UITaskEventP0)(((CultivationStatusBrief_NightHealingBase)(this)).u_EventOnClick)).Add((UITaskEventDelegate)(new UITaskEventDelegate(OnEventOnClickAction))));
		}

		protected sealed override void UnUIBind()
		{
			((UITaskEventP0)(((CultivationStatusBrief_NightHealingBase)(this)).u_EventOnClick)).Remove((UITaskEventHandleP0)(((CultivationStatusBrief_NightHealingBase)(this)).u_EventOnClickHandle));
		}

		[AsyncStateMachine(typeof(<OnEventOnClickAction>d__25))]
		protected unsafe virtual ETTask OnEventOnClickAction()
		{
			<OnEventOnClickAction>d__25 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
