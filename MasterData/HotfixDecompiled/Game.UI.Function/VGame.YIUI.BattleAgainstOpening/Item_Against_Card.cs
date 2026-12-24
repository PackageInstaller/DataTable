namespace VGame.YIUI.BattleAgainstOpening
{
	public sealed class Item_Against_Card : Item_Against_CardBase
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <Hide>d__7 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Item_Against_Card <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Item_Against_Card item_Against_Card = <>4__this;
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
							((Animator)(((Item_Against_CardBase)(item_Against_Card)).u_ComItem_Against_CardAnimator)).speed = (1908845755);
							eTTask = ((ETTask)(((Animator)(((Item_Against_CardBase)(item_Against_Card)).u_ComItem_Against_CardAnimator)).PlayAndWaitAnimation((string)(UIAnimNameDefine.Hide), (1913848805), (1908845755), (ExprUtility.Multiply((-1691519837), (0))), (0), (0), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).GetAwaiter();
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

			public Item_Against_Card <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Item_Against_Card item_Against_Card = <>4__this;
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
							((Animator)(((Item_Against_CardBase)(item_Against_Card)).u_ComItem_Against_CardAnimator)).speed = (1908845755);
							eTTask = ((ETTask)(((Animator)(((Item_Against_CardBase)(item_Against_Card)).u_ComItem_Against_CardAnimator)).PlayAndWaitAnimation((string)(UIAnimNameDefine.Show), (1913848805), (1908845755), (0), (ExprUtility.Multiply((-1691519837), (0))), (0), (((byte)(0))) != 0))).GetAwaiter();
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
			int num = 3;
			while (true)
			{
				switch (num)
				{
				case 1:
					((Animator)(((Item_Against_CardBase)(this)).u_ComItem_Against_CardAnimator)).Play((UIAnimNameDefine.LoopHash), (0));
					return;
				case 0:
					if (((Animator)(((Item_Against_CardBase)(this)).u_ComItem_Against_CardAnimator)).HasState((ExprUtility.Multiply((-1691519837), (0))), (UIAnimNameDefine.LoopHash)))
					{
						num = 1;
						continue;
					}
					return;
				case 2:
					if ((UnityEngine.Object)(((Animator)(((Item_Against_CardBase)(this)).u_ComItem_Against_CardAnimator)).runtimeAnimatorController) != (UnityEngine.Object)(null))
					{
						num = 0;
						continue;
					}
					return;
				}
				((Animator)(((Item_Against_CardBase)(this)).u_ComItem_Against_CardAnimator)).speed = (1908845755);
				if (((Behaviour)(((Item_Against_CardBase)(this)).u_ComItem_Against_CardAnimator)).isActiveAndEnabled)
				{
					num = 2;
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
			((Animator)(((Item_Against_CardBase)(this)).u_ComItem_Against_CardAnimator)).speed = (1913848805);
		}

		public void SetAgainstTag(EAgainstTag tag)
		{
			CTactic cTactic = ((TbTactic)(((Tables)(CfgManager.tables)).TbTactic)).GetOrDefault((EAgainstTag)((int)tag));
			((TMP_Text)(((Item_Against_CardBase)(this)).u_ComTxt_NameTextMeshProUGUI)).SetText((string)(((CTactic)(cTactic)).Name), (((byte)(1))) != 0);
			((UIStateBinder)(((Item_Against_CardBase)(this)).u_ComTypeUIStateBinder)).ApplyState(((int)tag));
		}
	}
}
