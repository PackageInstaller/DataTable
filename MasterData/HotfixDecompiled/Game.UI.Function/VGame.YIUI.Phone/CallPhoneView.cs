namespace VGame.YIUI.Phone
{
	public sealed class CallPhoneView : CallPhoneViewBase
	{
		[CompilerGenerated]
		private sealed class <CallDuringPhoneCoroutine>d__12 : IEnumerator<float>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private float <>2__current;

			public CallPhoneView <>4__this;

			float IEnumerator<float>.Current
			{
				[DebuggerHidden]
				get
				{
					return <>2__current;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return <>2__current;
				}
			}

			[DebuggerHidden]
			public <CallDuringPhoneCoroutine>d__12(int <>1__state)
			{
				this.<>1__state = <>1__state;
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				int num = 1;
				int num2 = default;
				CallPhoneView callPhoneView = default;
				while (true)
				{
					switch (num)
					{
					default:
						num2 = <>1__state;
						callPhoneView = <>4__this;
						num = ((num2 == 0) ? 4 : 3);
						break;
					case 2:
						return (byte)(0) != 0;
					case 3:
						num = ((num2 != (1)) ? 2 : 0);
						break;
					case 4:
						<>1__state = -1;
						((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).FireEvent((new Evt_AnswerCallPhone
						{
							AnswerCallPhone = ExprUtility.Multiply((-1691519837), (0))
						}));
						<>2__current = Timing.WaitForSeconds((1671585825));
						<>1__state = ExprUtility.Xor((-2097817526), (-2097817525));
						return (byte)(1) != 0;
					case 0:
						<>1__state = -1;
						((ETTask)(((CallPhoneView)(callPhoneView)).Close())).Coroutine();
						return (byte)(0) != 0;
					}
				}
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
				throw new NotSupportedException();
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <Close>d__13 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CallPhoneView <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CallPhoneView callPhoneView = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 0 : 2);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_008f;
						default:
							eTTask = ((ETTask)(((Animator)(((CallPhoneViewBase)(callPhoneView)).u_ComUI_CallPhoneViewAnimator)).PlayAndWaitAnimation((UIAnimNameDefine.HideHash), (1913848805), (1908845755), (0), (0), (0), (((byte)(0))) != 0))).GetAwaiter();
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
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								((UIBase)(callPhoneView)).SetActive((((byte)(0))) != 0);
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
		private struct <OnOpen>d__9 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 0 : 1);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_00a3;
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00a3;
						case 3:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								flag = (byte)(1) != 0;
								break;
							}
							IL_00a3:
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
					((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult(((flag ? ((byte)1) : ((byte)0))) != 0);
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		private const string RingEvent = "Play_object_narrative_common_mobilephone_ring_lp";

		private const string RingBank = "object_narrative_common_props";

		private ulong _ringId;

		private void StopRing()
		{
			int num = 2;
			VGameAudioManager vGameAudioManager = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num = 3;
					break;
				case 4:
				{
					VGameAudioManager vGameAudioManager2 = VGameAudioManager.Instance;
					if (vGameAudioManager2 == null)
					{
						vGameAudioManager = vGameAudioManager2;
						num = 1;
					}
					else
					{
						vGameAudioManager = vGameAudioManager2;
						num = 0;
					}
					break;
				}
				case 0:
					((VGameAudioManager)(vGameAudioManager)).StopSEF((_ringId), (((byte)(1))) != 0);
					goto case 1;
				default:
					if (_ringId == 0L)
					{
						return;
					}
					num = 4;
					break;
				case 3:
					_ringId = (ulong)(0);
					return;
				}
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
			((CallPhoneView)(this)).StopRing();
		}

		protected override void OnDestroy()
		{
			((CallPhoneView)(this)).StopRing();
		}

		[AsyncStateMachine(typeof(<OnOpen>d__9))]
		protected unsafe override ETTask<bool> OnOpen()
		{
			<OnOpen>d__9 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void OnEventAnswerCallPhoneAction()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (CallPhoneNodeHandler.TryBlockByReview((0)))
					{
						return;
					}
					break;
				case 0:
					((CallPhoneView)(this)).StopRing();
					Timing.RunCoroutine((IEnumerator<float>)(((CallPhoneView)(this)).CallDuringPhoneCoroutine()), (GameObject)(OwnerGameObject));
					return;
				}
				num = 0;
			}
		}

		protected override void OnEventHangUpCallPhoneAction()
		{
			((CallPhoneView)(this)).StopRing();
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).FireEvent((new Evt_AnswerCallPhone
			{
				AnswerCallPhone = ExprUtility.Xor((-2097817526), (-2097817525))
			}));
		}

		[IteratorStateMachine(typeof(<CallDuringPhoneCoroutine>d__12))]
		private IEnumerator<float> CallDuringPhoneCoroutine()
		{
			return new <CallDuringPhoneCoroutine>d__12(ExprUtility.Multiply((-1691519837), (0)))
			{
				<>4__this = this
			};
		}

		[AsyncStateMachine(typeof(<Close>d__13))]
		private unsafe ETTask Close()
		{
			<Close>d__13 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public void Update(int directionId)
		{
						goto __obf_state_399_default;
			__obf_state_399_0:
				_ringId = ((VGameAudioManager)(VGameAudioManager.Instance)).Play((SoundType)(2), (string)("Play_object_narrative_common_mobilephone_ring_lp"), ((ulong)(0)), (((byte)(0))) != 0, (null), (-1), (-1), (GameObject)(null), (string)("object_narrative_common_props"), (((byte)(1))) != 0);
				goto IL_0083;
			__obf_state_399_default:
				if (_ringId == 0L)
				{
					goto __obf_state_399_0;
				}
				goto IL_0083;
			__obf_state_399_1:
				{
					PhoneDirectory phoneDirectory = ((TbPhoneDirectory)(((Tables)(CfgManager.tables)).TbPhoneDirectory)).GetOrDefault((directionId));
					((Item_CharaHead_2)(((CallPhoneViewBase)(this)).u_UIItem_CharaHead_2)).UpdateIcon((string)(((PhoneDirectory)(phoneDirectory)).Icon));
					YIUI_PhoneComponent yIUI_PhoneComponent = ((YIUIComponent)(YIUIComponent.Instance)).GetUIComponent<YIUI_PhoneComponent>();
					((TMP_Text)(((CallPhoneViewBase)(this)).u_ComText_FriendNameTextMeshProUGUI)).text = (string)(((YIUI_PhoneComponent)(yIUI_PhoneComponent)).GetDirectoryName((directionId)));
					return;
				}
			IL_0083:
				goto __obf_state_399_1;


		}

		public void TriggerSkip()
		{
		}
	}
}
