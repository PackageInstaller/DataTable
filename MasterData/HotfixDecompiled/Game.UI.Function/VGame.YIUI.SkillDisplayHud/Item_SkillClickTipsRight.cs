namespace VGame.YIUI.SkillDisplayHud
{
	public sealed class Item_SkillClickTipsRight : Item_SkillClickTipsRightBase
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <Hide>d__10 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Item_SkillClickTipsRight <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Item_SkillClickTipsRight item_SkillClickTipsRight = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 1 : 3);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0134;
						case 2:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							eTTask = ((ETTask)(((Animator)(((Item_SkillClickTipsRightBase)(item_SkillClickTipsRight)).u_ComItem_SkillClickTipsRightAnimator)).PlayAndWaitAnimation((string)("UI_Item_SkillTips_Hide"), (1913848805), (1908845755), (0), (0), (0), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_0134;
						case 0:
							{
								((ETTask)(eTTask)).GetResult();
								((UIStateBinder)(((Item_SkillClickTipsRightBase)(item_SkillClickTipsRight)).u_ComIsActive)).ApplyState((ExprUtility.Multiply((-1691519837), (0))));
								break;
							}
							IL_0134:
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
					<>1__state = -2;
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

		public const string ShowAnim = "UI_Item_SkillTips_Show";

		public const string HideAnim = "UI_Item_SkillTips_Hide";

		protected override void Initialize()
		{
		}

		protected override void Start()
		{
		}

		protected override void OnEnable()
		{
		}

		protected override void OnDisable()
		{
		}

		protected override void OnDestroy()
		{
		}

		public void SetCfg(PassiveSkill cfg)
		{
			((ETTask)(((Image)(((Item_SkillClickTipsRightBase)(this)).u_ComImg_SkillImage)).SetImageSpriteByIconStr((string)(((PassiveSkill)(cfg)).Icon), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (((byte)(1))) != 0))).Coroutine();
			((TMP_Text)(((Item_SkillClickTipsRightBase)(this)).u_ComTxt_SkillDescTextMeshProUGUI)).SetTextWithStyle((ETextStyle)(4), (string)(((PassiveSkill)(cfg)).Desc), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
		}

		public void SwitchActive(bool isActive)
		{
			switch (isActive ? 0 : 1)
			{
			default:
				((Item_SkillClickTipsRight)(this)).Show();
				break;
			case 1:
				((ETTask)(((Item_SkillClickTipsRight)(this)).Hide())).Coroutine();
				break;
			}
		}

		public void Show()
		{
			((Animator)(((Item_SkillClickTipsRightBase)(this)).u_ComItem_SkillClickTipsRightAnimator)).PlayAndWaitAnimation((string)("UI_Item_SkillTips_Show"), (1913848805), (1908845755), (0), (ExprUtility.Multiply((-1691519837), (0))), (0), (((byte)(0))) != 0);
			((UIStateBinder)(((Item_SkillClickTipsRightBase)(this)).u_ComIsActive)).ApplyState((1));
		}

		[AsyncStateMachine(typeof(<Hide>d__10))]
		public unsafe ETTask Hide()
		{
			<Hide>d__10 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
