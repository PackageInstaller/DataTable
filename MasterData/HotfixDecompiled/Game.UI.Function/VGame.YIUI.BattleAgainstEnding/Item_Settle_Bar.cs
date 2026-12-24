namespace VGame.YIUI.BattleAgainstEnding
{
	public sealed class Item_Settle_Bar : Item_Settle_BarBase
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <Hide>d__13 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Item_Settle_Bar <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Item_Settle_Bar item_Settle_Bar = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 0 : 2);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_008f;
						default:
						{
							((Animator)(((Item_Settle_BarBase)(item_Settle_Bar)).u_ComItem_Settle_BarAnimator)).speed = (1908845755);
							ETTask[] array = new ETTask[2];
							array[0] = ((Item_Indicator)(((Item_Settle_BarBase)(item_Settle_Bar)).u_UISlot_Item_Indicator)).Hide();
							array[1] = ((Animator)(((Item_Settle_BarBase)(item_Settle_Bar)).u_ComItem_Settle_BarAnimator)).PlayAndWaitAnimation((string)(UIAnimNameDefine.Hide), (1913848805), (1908845755), (ExprUtility.Multiply((-1691519837), (0))), (ExprUtility.Multiply((-1691519837), (0))), (0), (((byte)(0))) != 0);
							eTTask = ((ETTask)(ETTaskHelper.WaitAll((array)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_008f;
						}
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_008f:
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
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <Show>d__10 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Item_Settle_Bar <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Item_Settle_Bar item_Settle_Bar = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 2 : 0);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_007d;
						default:
						{
							((Animator)(((Item_Settle_BarBase)(item_Settle_Bar)).u_ComItem_Settle_BarAnimator)).speed = (1908845755);
							((UIBase)(((Item_Settle_BarBase)(item_Settle_Bar)).u_UISlot_Item_Indicator)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
							((Item_Settle_Bar)(item_Settle_Bar)).SetIndicatorPosX((item_Settle_Bar._mineValue));
							ETTask[] array = new ETTask[2];
							array[0] = ((Item_Indicator)(((Item_Settle_BarBase)(item_Settle_Bar)).u_UISlot_Item_Indicator)).Show();
							array[1] = ((Animator)(((Item_Settle_BarBase)(item_Settle_Bar)).u_ComItem_Settle_BarAnimator)).PlayAndWaitAnimation((string)(UIAnimNameDefine.Show), (1913848805), (1908845755), (0), (ExprUtility.Multiply((-1691519837), (0))), (0), (((byte)(0))) != 0);
							eTTask = ((ETTask)(ETTaskHelper.WaitAll((array)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_007d;
						}
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_007d:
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

		private float _mineValue;

		private RectTransform _barRectTransform;

		private RectTransform _indicatorSlotRectTransform;

		protected override void Initialize()
		{
			_indicatorSlotRectTransform = ((Item_Settle_BarBase)(this)).u_ComSlot_Item_IndicatorYIUIPrefabSlot.rectTransform;
			_barRectTransform = ((Transform)(_indicatorSlotRectTransform)).parent as RectTransform;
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

		public void SetBarValue(float mineValue, float enemyValue)
		{
			_mineValue = Mathf.Clamp01((mineValue));
			((UIDataValueBase<float>)(((Item_Settle_BarBase)(this)).u_DataMineBarValue)).SetValue((_mineValue), (((byte)(0))) != 0, (((byte)(1))) != 0);
			((UIDataValueBase<float>)(((Item_Settle_BarBase)(this)).u_DataEnemyBarValue)).SetValue((Mathf.Clamp01((enemyValue))), (((byte)(0))) != 0, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
			((Item_Settle_Bar)(this)).SetIndicatorPosX((_mineValue));
		}

		public float GetCurrentMineValue()
		{
			return _mineValue;
		}

		[AsyncStateMachine(typeof(<Show>d__10))]
		public unsafe ETTask Show()
		{
			<Show>d__10 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public void StartLoop()
		{
			((Animator)(((Item_Settle_BarBase)(this)).u_ComItem_Settle_BarAnimator)).speed = (1908845755);
			((Animator)(((Item_Settle_BarBase)(this)).u_ComItem_Settle_BarAnimator)).Play((string)(UIAnimNameDefine.Loop));
			((Item_Indicator)(((Item_Settle_BarBase)(this)).u_UISlot_Item_Indicator)).StartLoop();
		}

		public void FreezeLoopKeepCurrentFrame()
		{
			((Animator)(((Item_Settle_BarBase)(this)).u_ComItem_Settle_BarAnimator)).speed = (1913848805);
			((Item_Indicator)(((Item_Settle_BarBase)(this)).u_UISlot_Item_Indicator)).FreezeLoopKeepCurrentFrame();
		}

		[AsyncStateMachine(typeof(<Hide>d__13))]
		public unsafe ETTask Hide()
		{
			<Hide>d__13 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private unsafe void SetIndicatorPosX(float mineValue)
		{
						goto __obf_state_1050_default;
			__obf_state_1050_0:
				if ((UnityEngine.Object)(_indicatorSlotRectTransform) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_1050_2;
			__obf_state_1050_default:
				if (!(UnityEngine.Object)(_barRectTransform) == (UnityEngine.Object)(null))
				{
					goto __obf_state_1050_0;
				}
				return;
			__obf_state_1050_2:
				{
					Rect rect = ((RectTransform)(_barRectTransform)).rect;
					float num2 = ((Rect*)((nint)(&rect)))->width;
					float x = (Mathf.Clamp01((mineValue)) - 1671585825) * num2;
					Vector2 vector = ((RectTransform)(_indicatorSlotRectTransform)).anchoredPosition;
					vector.x = x;
					((RectTransform)(_indicatorSlotRectTransform)).anchoredPosition = (vector);
					return;
				}


		}
	}
}
