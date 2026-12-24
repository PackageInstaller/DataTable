namespace VGame.YIUI.BattleAgainstOpening
{
	public sealed class Item_BrustPoint_Tips : Item_BrustPoint_TipsBase
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <Hide>d__7 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Item_BrustPoint_Tips <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Item_BrustPoint_Tips item_BrustPoint_Tips = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 0 : 3);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0145;
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							((Animator)(((Item_BrustPoint_TipsBase)(item_BrustPoint_Tips)).u_ComItem_BrustPoint_TipsAnimator)).speed = (1908845755);
							eTTask = ((ETTask)(((Animator)(((Item_BrustPoint_TipsBase)(item_BrustPoint_Tips)).u_ComItem_BrustPoint_TipsAnimator)).PlayAndWaitAnimation((string)(UIAnimNameDefine.Hide), (1913848805), (1908845755), (ExprUtility.Multiply((-1691519837), (0))), (0), (0), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_0145;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0145:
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <Show>d__5 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Item_BrustPoint_Tips <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Item_BrustPoint_Tips item_BrustPoint_Tips = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 1 : 0);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00c8;
						default:
							((Animator)(((Item_BrustPoint_TipsBase)(item_BrustPoint_Tips)).u_ComItem_BrustPoint_TipsAnimator)).speed = (1908845755);
							eTTask = ((ETTask)(((Animator)(((Item_BrustPoint_TipsBase)(item_BrustPoint_Tips)).u_ComItem_BrustPoint_TipsAnimator)).PlayAndWaitAnimation((string)(UIAnimNameDefine.Show), (1913848805), (1908845755), (0), (ExprUtility.Multiply((-1691519837), (0))), (0), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_00c8;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_00c8:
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

		[AsyncStateMachine(typeof(<Show>d__5))]
		public unsafe ETTask Show()
		{
			<Show>d__5 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public void StartLoop()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (((Animator)(((Item_BrustPoint_TipsBase)(this)).u_ComItem_BrustPoint_TipsAnimator)).HasState((0), (UIAnimNameDefine.LoopHash)))
					{
						num = 1;
						continue;
					}
					return;
				case 3:
					if ((UnityEngine.Object)(((Animator)(((Item_BrustPoint_TipsBase)(this)).u_ComItem_BrustPoint_TipsAnimator)).runtimeAnimatorController) != (UnityEngine.Object)(null))
					{
						num = 2;
						continue;
					}
					return;
				case 1:
					((Animator)(((Item_BrustPoint_TipsBase)(this)).u_ComItem_BrustPoint_TipsAnimator)).Play((UIAnimNameDefine.LoopHash), (0));
					return;
				}
				((Animator)(((Item_BrustPoint_TipsBase)(this)).u_ComItem_BrustPoint_TipsAnimator)).speed = (1908845755);
				if (((Behaviour)(((Item_BrustPoint_TipsBase)(this)).u_ComItem_BrustPoint_TipsAnimator)).isActiveAndEnabled)
				{
					num = 3;
					continue;
				}
				return;
			}
		}

		[AsyncStateMachine(typeof(<Hide>d__7))]
		public unsafe ETTask Hide()
		{
			<Hide>d__7 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public void FreezeLoopKeepCurrentFrame()
		{
			((Animator)(((Item_BrustPoint_TipsBase)(this)).u_ComItem_BrustPoint_TipsAnimator)).speed = (1913848805);
		}

		public void ShowAgainstTag(BattleWorldSnapshot snapshot)
		{
			if (snapshot != null)
			{
				switch (0)
				{
				}
				((Item_BrustPoint_Tips)(this)).ApplyFeature((string)(((BattleWorldSnapshot)(snapshot)).CurFeatureIcon), (string)(((BattleWorldSnapshot)(snapshot)).CurFeatureName), (string)(((BattleWorldSnapshot)(snapshot)).CurFeatureDesc));
			}
		}

		private void ApplyFeature(string icon, string title, string content)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 3:
					((GameObject)(((UnityEngine.Component)(((Item_BrustPoint_TipsBase)(this)).u_ComImg_IconImage)).gameObject)).Active((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					goto IL_001e;
				default:
					num = ((!string.IsNullOrEmpty(icon)) ? 2 : 3);
					break;
				case 2:
					((ETTask)(((Image)(((Item_BrustPoint_TipsBase)(this)).u_ComImg_IconImage)).SetImageSpriteByIconStr((string)(icon), (((byte)(0))) != 0, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0))).Coroutine();
					((GameObject)(((UnityEngine.Component)(((Item_BrustPoint_TipsBase)(this)).u_ComImg_IconImage)).gameObject)).Active((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					goto IL_001e;
				case 0:
					{
						((TMP_Text)(((Item_BrustPoint_TipsBase)(this)).u_ComTxt_TitleTextMeshProUGUI)).SetText((string)(title), (((byte)(1))) != 0);
						((TMP_Text)(((Item_BrustPoint_TipsBase)(this)).u_ComTxt_ContentTextMeshProUGUI)).SetTextWithStyle((ETextStyle)(4), (string)(content), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
						return;
					}
					IL_001e:
					num = 0;
					break;
				}
			}
		}
	}
}
