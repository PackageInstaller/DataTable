namespace VGame.YIUI.Common
{
	public sealed class Item_LayoutStar : Item_LayoutStarBase
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <PlayShowAnim>d__10 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Item_LayoutStar <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Item_LayoutStar item_LayoutStar = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 1 : 3);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00e0;
						default:
							eTTask = ((ETTask)(((UIBase)(item_LayoutStar)).PlayByAnimEventShow())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_00e0;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_00e0:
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

		public bool PlayAnimOnShowHide { get; set; } = (byte)(1) != 0;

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

		protected override ETTask PlayAllAnimByEvent(UIAnimationAdapter.UIAnimEvent animEvent, int addParentFrame = 0)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 0:
					return ETTask.CompletedTask;
				case 1:
					return ((UIBase)(this)).PlayAllAnimByEvent((UIAnimationAdapter.UIAnimEvent)((int)animEvent), (addParentFrame));
				}
				num = ((!((Item_LayoutStar)(this)).PlayAnimOnShowHide) ? 0 : 1);
			}
		}

		[AsyncStateMachine(typeof(<PlayShowAnim>d__10))]
		public unsafe ETTask PlayShowAnim()
		{
			<PlayShowAnim>d__10 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public void SetStarCount(int count)
		{
						goto __obf_state_1264_default;
			__obf_state_1264_default:
				if (count >= (1))
				{
					goto __obf_state_1264_1;
				}
				goto IL_0048;
			__obf_state_1264_1:
				if (count <= 5)
				{
					goto __obf_state_1264_0;
				}
				goto IL_0048;
			__obf_state_1264_3:
				Log.Error((string)(ZString.Format((string)("SetStarCount: count {0} is out of range (1-5)"), (count))));
				return;
			__obf_state_1264_0:
				{
					((Item_LayoutStarBase)(this)).ApplyStateNum((Item_LayoutStarBase.ENum)(count - ExprUtility.Xor((-2097817526), (-2097817525))));
					return;
				}
			IL_0048:
				goto __obf_state_1264_3;


		}

		public void SetStarLayout(int totalStar, int litCount)
		{
						goto __obf_state_1265_default;
			__obf_state_1265_2:
				if (totalStar > 5)
				{
					goto IL_0026;
				}
				goto __obf_state_1265_0;
			__obf_state_1265_default:
				if (totalStar >= ExprUtility.Xor((-2097817526), (-2097817525)))
				{
					goto __obf_state_1265_2;
				}
				goto IL_0026;
			__obf_state_1265_1:
				Log.Error((string)(ZString.Format((string)("SetStarLayout: totalStar {0} is out of range (1-5)"), (totalStar))));
				return;
			__obf_state_1265_0:
				{
					((Item_LayoutStarBase)(this)).ApplyStateNum((Item_LayoutStarBase.ENum)(ExprUtility.Subtract((totalStar), (1))));
					((Item_LayoutStarBase)(this)).ApplyStateNumWithEmpty((Item_LayoutStarBase.ENumWithEmpty)(Mathf.Clamp((litCount), (0), (totalStar))));
					return;
				}
			IL_0026:
				goto __obf_state_1265_1;


		}
	}
}
