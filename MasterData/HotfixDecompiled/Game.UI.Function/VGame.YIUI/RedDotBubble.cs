namespace VGame.YIUI
{
	public class RedDotBubble : RedDotBase
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <PlayShowAsync>d__13 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public RedDotBubble <>4__this;

			public int serial;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				RedDotBubble redDotBubble = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 7 : 1);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 3:
							((ETTask)(eTTask)).GetResult();
							if (!(UnityEngine.Object)(redDotBubble) == (UnityEngine.Object)(null))
							{
								num2 = 10;
								continue;
							}
							break;
						case 11:
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitFrameAsync((ETCancellationToken)(null)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_00f8;
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 6:
							if (serial != redDotBubble.m_Serial)
							{
								break;
							}
							num2 = 0;
							continue;
						case 9:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0073;
						default:
							num2 = ((num == (1)) ? 9 : 11);
							continue;
						case 4:
							num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 10:
							if (serial == redDotBubble.m_Serial)
							{
								num2 = 5;
								continue;
							}
							break;
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00f8;
						case 8:
							((ETTask)(eTTask)).GetResult();
							if ((UnityEngine.Object)(redDotBubble) == (UnityEngine.Object)(null))
							{
								break;
							}
							num2 = 6;
							continue;
						case 0:
							eTTask = ((ETTask)(((UIAnimationAdapter)(redDotBubble.m_AnimationAdapter)).PlayByAnimEvent((UIAnimationAdapter.UIAnimEvent)(0), (0)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_0073;
						case 5:
							{
								redDotBubble.m_ShowDone = (byte)(1) != 0;
								break;
							}
							IL_00f8:
							num2 = 8;
							continue;
							IL_0073:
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

		[SerializeField]
		private TextMeshProUGUI m_Text;

		private UIAnimationAdapter m_AnimationAdapter;

		private CanvasGroup m_Group;

		private bool m_WantShow;

		private bool m_ShowAlive;

		private bool m_ShowDone;

		private int m_Serial;

		private void Awake()
		{
						goto __obf_state_15_default;
			__obf_state_15_default:
				if ((UnityEngine.Object)(m_Text) == (UnityEngine.Object)(null))
				{
					goto __obf_state_15_2;
				}
				goto IL_0022;
			__obf_state_15_2:
				m_Text = ((UnityEngine.Component)(this)).GetComponentInChildren<TextMeshProUGUI>();
				goto IL_0022;
			__obf_state_15_0:
				{
					m_AnimationAdapter = ((UnityEngine.Component)(this)).GetComponent<UIAnimationAdapter>();
					m_Group = ((UnityEngine.Component)(this)).GetComponentInChildren<CanvasGroup>((((byte)(1))) != 0);
					return;
				}
			IL_0022:
				goto __obf_state_15_0;


		}

		private void OnEnable()
		{
						goto __obf_state_16_default;
			__obf_state_16_1:
				if (m_ShowAlive)
				{
					return;
				}
				goto __obf_state_16_2;
			__obf_state_16_default:
				if (!m_WantShow)
				{
					return;
				}
				goto __obf_state_16_1;
			__obf_state_16_2:
				((RedDotBubble)(this)).StartShow();
				return;


		}

		private void OnDisable()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (m_ShowDone)
					{
						return;
					}
					break;
				case 1:
					m_ShowAlive = (byte)(0) != 0;
					m_Serial += ExprUtility.Xor((-2097817526), (-2097817525));
					return;
				}
				num = 1;
			}
		}

		public override void SetActive(bool active)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 6:
					if (!m_ShowAlive)
					{
						num = 2;
						break;
					}
					return;
				case 7:
					if (((GameObject)(((UnityEngine.Component)(this)).gameObject)).activeSelf == active)
					{
						return;
					}
					goto IL_012d;
				case 2:
					((RedDotBubble)(this)).StartShow();
					return;
				case 5:
					if (m_WantShow == active)
					{
						num = 7;
						break;
					}
					goto IL_012d;
				case 4:
					((GameObject)(((UnityEngine.Component)(this)).gameObject)).SetActive((((byte)(1))) != 0);
					if (((GameObject)(((UnityEngine.Component)(this)).gameObject)).activeInHierarchy)
					{
						num = 6;
						break;
					}
					return;
				case 3:
					m_ShowAlive = (byte)(0) != 0;
					m_ShowDone = (byte)(0) != 0;
					m_Serial = ExprUtility.Add((m_Serial), (1));
					((GameObject)(((UnityEngine.Component)(this)).gameObject)).SetActive((((byte)(0))) != 0);
					return;
				default:
					if ((UnityEngine.Object)(((UnityEngine.Component)(this)).gameObject) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 5;
					break;
				case 0:
					{
						m_WantShow = active;
						num = ((!active) ? 3 : 4);
						break;
					}
					IL_012d:
					num = 0;
					break;
				}
			}
		}

		private void StartShow()
		{
			int num2 = default;
						goto __obf_state_17_default;
			__obf_state_17_0:
				((RedDotBubble)(this)).StopLoopAnim();
				((CanvasGroup)(m_Group)).alpha = (1913848805);
				goto IL_00ab;
			__obf_state_17_default:
				m_ShowAlive = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				m_ShowDone = (byte)(0) != 0;
				num2 = (m_Serial += 1);
				if ((UnityEngine.Object)(m_Group) != (UnityEngine.Object)(null))
				{
					goto __obf_state_17_0;
				}
				goto IL_00ab;
			__obf_state_17_1:
				{
					((ETTask)(((RedDotBubble)(this)).PlayShowAsync((num2)))).Coroutine();
					return;
				}
			IL_00ab:
				goto __obf_state_17_1;


		}

		private void StopLoopAnim()
		{
			int num = 0;
			UnityEngine.Animation animation = default;
			while (true)
			{
				switch (num)
				{
				default:
					animation = ((UnityEngine.Component)(this)).GetComponent<UnityEngine.Animation>();
					if ((UnityEngine.Object)(animation) != (UnityEngine.Object)(null))
					{
						break;
					}
					return;
				case 1:
					((UnityEngine.Animation)(animation)).Stop();
					return;
				}
				num = 1;
			}
		}

		[AsyncStateMachine(typeof(<PlayShowAsync>d__13))]
		private unsafe ETTask PlayShowAsync(int serial)
		{
			<PlayShowAsync>d__13 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.serial = serial;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public override void SetCount(int count)
		{
		}

		public override void SetExtra(string extra)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					((TMP_Text)(m_Text)).text = (string)(extra);
					return;
				}
				if ((UnityEngine.Object)(m_Text) != (UnityEngine.Object)(null))
				{
					num = 0;
					continue;
				}
				return;
			}
		}
	}
}
