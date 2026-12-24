namespace VGame.YIUI.Mall
{
	public sealed class Item_PurchaseContent : Item_PurchaseContentBase, IPopupPanelContent
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <BeforeOnCloseTween>d__5 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Item_PurchaseContent <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Item_PurchaseContent item_PurchaseContent = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 0 : 1);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_008f;
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_008f;
						case 3:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								((Item_PurchaseContent)(item_PurchaseContent)).PlayHideAnimation();
								break;
							}
							IL_008f:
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

		[AsyncStateMachine(typeof(<BeforeOnCloseTween>d__5))]
		public unsafe ETTask BeforeOnCloseTween()
		{
			<BeforeOnCloseTween>d__5 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public void SetData(CMall mallItem, CItemConf itemConfig)
		{
			((Item_CommonItem_2)(((Item_PurchaseContentBase)(this)).u_UIItem_CommonItem_2)).UpdateInfoAndDesc((((CItemConf)(itemConfig)).Id), (string)(((CItemConf)(itemConfig)).Name), (string)(((CItemConf)(itemConfig)).ItemIconName), (((CMall)(mallItem)).ItemNum), (string)(((CItemConf)(itemConfig)).Desc), (((byte)(1))) != 0, (Action<int>)(null));
			((UIStateBinder)(((Item_PurchaseContentBase)(this)).u_ComCurrency)).ApplyState((((CMall)(mallItem)).CurrencyType));
			((TMP_Text)(((Item_PurchaseContentBase)(this)).u_ComTxt_CostValueTextMeshProUGUI)).text = (string)(((CMall)(mallItem)).Price.ToString());
		}

		public void PlayShowAnimation()
		{
			((Animator)(((Item_PurchaseContentBase)(this)).u_ComItem_PurchaseContentAnimator)).PlayAnimation((string)(UIAnimNameDefine.Show));
		}

		public void PlayHideAnimation()
		{
			((Item_CommonItem_2)(((Item_PurchaseContentBase)(this)).u_UIItem_CommonItem_2)).PlayHideAnimation();
			((Animator)(((Item_PurchaseContentBase)(this)).u_ComItem_PurchaseContentAnimator)).PlayAnimation((string)(UIAnimNameDefine.Hide));
		}
	}
}
