namespace VGame.YIUI.BattleJumpText
{
	public class JumpTextCountDownHandler : IRefPool
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass11_0
		{
			public int timerVersion;

			public JumpTextCountDownHandler <>4__this;

			internal void <StartTimer>b__0(double remaining, double elapsed, double total)
			{
								goto __obf_state_1019_default;
				__obf_state_1019_default:
					if (timerVersion == <>4__this._timerVersion)
					{
						goto __obf_state_1019_0;
					}
					return;
				__obf_state_1019_2:
					((JumpTextCountDownHandler)(<>4__this)).OnCountDownOver((remaining), (elapsed), (total));
					return;
				__obf_state_1019_0:
					if (<>4__this._pool != null)
					{
						goto __obf_state_1019_2;
					}
					return;


			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <PlayGroupExitAndRecycle>d__17 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public JumpTextCountDownHandler <>4__this;

			public int version;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				JumpTextCountDownHandler jumpTextCountDownHandler = <>4__this;
				try
				{
					switch (0)
					{
					default:
						try
						{
							int num2 = ((num != 0) ? 2 : 3);
							ETTask eTTask = default;
							while (true)
							{
								switch (num2)
								{
								case 0:
									num = (<>1__state = 0);
									<>u__1 = eTTask;
									((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
									return;
								default:
									eTTask = ((ETTask)(((BattleJumpTextItem)(jumpTextCountDownHandler._item)).PlayGroupExitAsync())).GetAwaiter();
									if (!((ETTask)(eTTask)).IsCompleted)
									{
										num2 = 0;
										continue;
									}
									goto IL_00da;
								case 3:
									eTTask = (ETTask)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_00da;
								case 1:
									{
										((ETTask)(eTTask)).GetResult();
										break;
									}
									IL_00da:
									num2 = 1;
									continue;
								}
								break;
							}
						}
						finally
						{
							int num2 = 1;
							while (true)
							{
								switch (num2)
								{
								default:
									if (num < ExprUtility.Multiply((-1691519837), (0)))
									{
										num2 = 3;
										continue;
									}
									break;
								case 3:
									if (version == jumpTextCountDownHandler._version)
									{
										num2 = 0;
										continue;
									}
									break;
								case 0:
									if (jumpTextCountDownHandler._pool != null)
									{
										num2 = 2;
										continue;
									}
									break;
								case 2:
									((JumpTextCountDownHandler)(jumpTextCountDownHandler)).Dispose();
									break;
								}
								break;
							}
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

		private int _countDownGuid;

		private ComponentPool<BattleJumpTextItem> _pool;

		private BattleJumpTextItem _item;

		private List<JumpTextCountDownHandler> _group;

		private float _duration;

		private bool _exiting;

		private int _version;

		private int _timerVersion;

		public System.Action OnRecycled;

		public void StartCountDown(ComponentPool<BattleJumpTextItem> pool, BattleJumpTextItem item, float duration, List<JumpTextCountDownHandler> group)
		{
			_pool = pool;
			_item = item;
			_group = group;
			_duration = Mathf.Max((duration), (((BattleJumpTextItem)(item)).GetAccumulateDuration()));
			_exiting = (byte)(0) != 0;
			_version = ExprUtility.Add((_version), (ExprUtility.Xor((-2097817526), (-2097817525))));
			group.Add(this);
			((JumpTextCountDownHandler)(this)).StartTimer();
		}

		public void RestartCountDown()
		{
			int num = 5;
			BattleJumpTextItem battleJumpTextItem = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num = 2;
					break;
				default:
					if (_pool == null)
					{
						return;
					}
					num = 3;
					break;
				case 4:
				{
					BattleJumpTextItem item = _item;
					if ((object)item == null)
					{
						battleJumpTextItem = item;
						num = 0;
					}
					else
					{
						battleJumpTextItem = item;
						num = 1;
					}
					break;
				}
				case 1:
					((BattleJumpTextItem)(battleJumpTextItem)).RestartCountDown();
					goto case 0;
				case 3:
					if (!_exiting)
					{
						num = 4;
						break;
					}
					return;
				case 2:
					((JumpTextCountDownHandler)(this)).StartTimer();
					return;
				}
			}
		}

		private unsafe void StartTimer()
		{
			int num = 3;
			CountDownMgr countDownMgr3 = default;
			<>c__DisplayClass11_0 obj = default;
			CountDownMgr countDownMgr = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					((CountDownMgr)(countDownMgr3)).Remove(ref _countDownGuid);
					goto case 1;
				case 2:
				{
					obj.timerVersion = (_timerVersion = ExprUtility.Add((_timerVersion), (1)));
					CountDownMgr countDownMgr2 = YIUIFramework.Singleton<CountDownMgr>.Inst;
					if (countDownMgr2 == null)
					{
						countDownMgr = countDownMgr2;
						num = 0;
					}
					else
					{
						countDownMgr = countDownMgr2;
						num = 5;
					}
					continue;
				}
				case 0:
					return;
				case 1:
					num = 2;
					continue;
				case 5:
					((CountDownMgr)(countDownMgr)).Add(ref _countDownGuid, (_duration), (CountDownMgr.TimerCallback)(new CountDownMgr.TimerCallback(obj.<StartTimer>b__0)), (((byte)(0))) != 0);
					return;
				}
				obj = new <>c__DisplayClass11_0();
				obj.<>4__this = this;
				CountDownMgr countDownMgr4 = YIUIFramework.Singleton<CountDownMgr>.Inst;
				if (countDownMgr4 == null)
				{
					countDownMgr3 = countDownMgr4;
					num = 1;
				}
				else
				{
					countDownMgr3 = countDownMgr4;
					num = 4;
				}
			}
		}

		public bool TryAccumulate(JumpTextData data)
		{
						goto __obf_state_1020_default;
			__obf_state_1020_6:
				if (!(((JumpTextType)((int)((JumpTextData)(data)).Type)).GetBaseDuration() * data.DurationModifier <= 1913848805))
				{
					goto __obf_state_1020_5;
				}
				goto IL_0076;
			__obf_state_1020_3:
				return (byte)(0) != 0;
			__obf_state_1020_1:
				if (!_exiting)
				{
					goto __obf_state_1020_4;
				}
				goto IL_0076;
			__obf_state_1020_5:
				if (((BattleJumpTextItem)(_item)).TryAccumulate((JumpTextData)(data)))
				{
					goto __obf_state_1020_0;
				}
				goto IL_0076;
			__obf_state_1020_default:
				if (_pool != null)
				{
					goto __obf_state_1020_1;
				}
				goto IL_0076;
			__obf_state_1020_4:
				if ((UnityEngine.Object)(_item))
				{
					goto __obf_state_1020_6;
				}
				goto IL_0076;
			__obf_state_1020_0:
				{
					_duration = Mathf.Max((((JumpTextType)((int)((JumpTextData)(data)).Type)).GetBaseDuration() * data.DurationModifier), (Mathf.Max((((BattleJumpTextItem)(_item)).GetAccumulateDuration()), (((BattleJumpTextItem)(_item)).GetStateDuration((JumpTextType)((int)((JumpTextData)(data)).Type), (string)("Loop"))))));
					((JumpTextCountDownHandler)(this)).StartTimer();
					return (byte)(1) != 0;
				}
			IL_0076:
				goto __obf_state_1020_3;


		}

		private void OnCountDownOver(double residuetime, double elapsetime, double totaltime)
		{
						goto __obf_state_1021_default;
			__obf_state_1021_default:
				if ((UnityEngine.Object)(_item))
				{
					goto __obf_state_1021_1;
				}
				goto IL_0042;
			__obf_state_1021_3:
				((JumpTextCountDownHandler)(this)).PlayEnd();
				return;
			__obf_state_1021_1:
				if (((BattleJumpTextItem)(_item)).IsGroupJumpText)
				{
					goto __obf_state_1021_3;
				}
				goto IL_0042;
			__obf_state_1021_0:
				{
					((JumpTextCountDownHandler)(this)).Dispose();
					return;
				}
			IL_0042:
				goto __obf_state_1021_0;


		}

		private unsafe void Dispose()
		{
			int num = 3;
			JumpTextArea jumpTextArea = default;
			CountDownMgr countDownMgr2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					((JumpTextArea)(jumpTextArea)).UnRegister();
					goto IL_0127;
				case 5:
					((CountDownMgr)(countDownMgr2)).Remove(ref _countDownGuid);
					goto case 0;
				case 0:
					num = 4;
					break;
				case 7:
					jumpTextArea = ((UnityEngine.Component)(_item)).GetComponent<JumpTextArea>();
					if ((UnityEngine.Object)(jumpTextArea))
					{
						num = 1;
						break;
					}
					goto IL_0127;
				case 6:
					if (_pool == null)
					{
						return;
					}
					num = 2;
					break;
				default:
					if ((UnityEngine.Object)(_item) != (UnityEngine.Object)(null))
					{
						num = 7;
						break;
					}
					goto IL_0127;
				case 2:
				{
					_version = ExprUtility.Add((_version), (ExprUtility.Xor((-2097817526), (-2097817525))));
					_timerVersion = ExprUtility.Add((_timerVersion), (1));
					CountDownMgr countDownMgr = YIUIFramework.Singleton<CountDownMgr>.Inst;
					if (countDownMgr == null)
					{
						countDownMgr2 = countDownMgr;
						num = 0;
					}
					else
					{
						countDownMgr2 = countDownMgr;
						num = 5;
					}
					break;
				}
				case 4:
					{
						ComponentPool<BattleJumpTextItem> pool = _pool;
						BattleJumpTextItem item = _item;
						_pool = null;
						_group.Remove(this);
						((ComponentPool<BattleJumpTextItem>)(pool)).Release((BattleJumpTextItem)(item));
						RefPool.Put((IRefPool)(this));
						return;
					}
					IL_0127:
					num = 6;
					break;
				}
			}
		}

		public void Cancel()
		{
			((JumpTextCountDownHandler)(this)).Dispose();
		}

		public unsafe void PlayEnd()
		{
			int num = 5;
			BattleJumpTextItem battleJumpTextItem = default;
			CountDownMgr countDownMgr2 = default;
			while (true)
			{
				switch (num)
				{
				case 8:
					num = 6;
					break;
				case 4:
				{
					BattleJumpTextItem item = _item;
					if ((object)item == null)
					{
						battleJumpTextItem = item;
						num = 2;
					}
					else
					{
						battleJumpTextItem = item;
						num = 7;
					}
					break;
				}
				case 2:
					return;
				case 0:
					if (_exiting)
					{
						return;
					}
					num = 1;
					break;
				case 6:
					((ETTask)(((JumpTextCountDownHandler)(this)).PlayGroupExitAndRecycle((_version)))).Coroutine();
					return;
				case 10:
					if (((BattleJumpTextItem)(_item)).IsGroupJumpText)
					{
						num = 3;
						break;
					}
					goto IL_004d;
				case 9:
					((CountDownMgr)(countDownMgr2)).Remove(ref _countDownGuid);
					goto case 8;
				case 3:
				{
					_exiting = (byte)(1) != 0;
					_timerVersion += ExprUtility.Xor((-2097817526), (-2097817525));
					CountDownMgr countDownMgr = YIUIFramework.Singleton<CountDownMgr>.Inst;
					if (countDownMgr == null)
					{
						countDownMgr2 = countDownMgr;
						num = 8;
					}
					else
					{
						countDownMgr2 = countDownMgr;
						num = 9;
					}
					break;
				}
				default:
					if (_pool == null)
					{
						return;
					}
					num = 0;
					break;
				case 1:
					if ((UnityEngine.Object)(_item))
					{
						num = 10;
						break;
					}
					goto IL_004d;
				case 7:
					{
						((BattleJumpTextItem)(battleJumpTextItem)).PlayEnd();
						return;
					}
					IL_004d:
					num = 4;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<PlayGroupExitAndRecycle>d__17))]
		private unsafe ETTask PlayGroupExitAndRecycle(int version)
		{
			<PlayGroupExitAndRecycle>d__17 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.version = version;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public void Recycle()
		{
			int num = 1;
			System.Action action = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return;
				case 2:
					action();
					return;
				}
				_pool = null;
				_item = null;
				_group = null;
				_duration = 1913848805;
				_exiting = (byte)(0) != 0;
				_countDownGuid = 0;
				System.Action onRecycled = OnRecycled;
				OnRecycled = null;
				if (onRecycled == null)
				{
					action = onRecycled;
					num = 0;
				}
				else
				{
					action = onRecycled;
					num = 2;
				}
			}
		}
	}
}
