namespace VGame.YIUI.MonoUI.Phone
{
	public class CallPhoneView_Mono : VGameMonoUIBase
	{
		[CompilerGenerated]
		private sealed class <CallDuringPhoneCoroutine>d__26 : IEnumerator<float>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private float <>2__current;

			public CallPhoneView_Mono <>4__this;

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
			public <CallDuringPhoneCoroutine>d__26(int <>1__state)
			{
				this.<>1__state = <>1__state;
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				int num = 3;
				int num2 = default;
				CallPhoneView_Mono callPhoneView_Mono = default;
				while (true)
				{
					switch (num)
					{
					case 2:
						<>1__state = -1;
						((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).FireEvent((new Evt_AnswerCallPhone
						{
							AnswerCallPhone = ExprUtility.Multiply((-1691519837), (0))
						}));
						<>2__current = Timing.WaitForSeconds((1671585825));
						<>1__state = ExprUtility.Xor((-2097817526), (-2097817525));
						return (byte)(1) != 0;
					default:
						num2 = <>1__state;
						callPhoneView_Mono = <>4__this;
						num = ((num2 == 0) ? 2 : 1);
						break;
					case 1:
						num = ((num2 == ExprUtility.Xor((-2097817526), (-2097817525))) ? 4 : 0);
						break;
					case 0:
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					case 4:
						<>1__state = -1;
						((ETTask)(((CallPhoneView_Mono)(callPhoneView_Mono)).Close())).Coroutine();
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
		private struct <Close>d__27 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CallPhoneView_Mono <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CallPhoneView_Mono callPhoneView_Mono = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 3 : 1);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0141;
						default:
							eTTask = ((ETTask)(((Animator)(callPhoneView_Mono.u_ComUI_CallPhoneViewAnimator)).PlayAndWaitAnimation((UIAnimNameDefine.HideHash), (1913848805), (1908845755), (ExprUtility.Multiply((-1691519837), (0))), (0), (0), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_0141;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								((VGameMonoUIBase)(callPhoneView_Mono)).SetActive((((byte)(0))) != 0);
								break;
							}
							IL_0141:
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
		private struct <OnOpen>d__23 : IAsyncStateMachine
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
					int num2 = ((num == 0) ? 2 : 0);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_0098;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0098;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								flag = (byte)(1) != 0;
								break;
							}
							IL_0098:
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

		public const string ResPath = "VGameUI/Phone_New/Prefabs/CallPhoneView_Mono.prefab";

		public const string PkgName = "Phone";

		public const string ResName = "CallPhoneView";

		public TextMeshProUGUI u_ComText_FriendNameTextMeshProUGUI;

		public TextMeshProUGUI u_ComText_FriendProfileTextMeshProUGUI;

		public Animator u_ComUI_CallPhoneViewAnimator;

		public UIStateBinder u_ComTouxiangtypeswitching;

		public UIButton u_ComBtn_CloseUIButton;

		public UIButton u_ComBtn_HangUpUIButton;

		public UIButton u_ComBtn_MessageUIButton;

		public UIButton u_ComBtn_VoiceMailUIButton;

		public UIButton u_ComBtn_KeyUIButton;

		public UIButton u_ComBtn_AnswerUIButton;

		public Item_CharaHead_Mono u_UIItem_CharaHead_2;

		private const string RingEvent = "Play_object_narrative_common_mobilephone_ring_lp";

		private const string RingBank = "object_narrative_common_props";

		private ulong _ringId;

		public override void GetDependentRes(List<string> lstRes)
		{
		}

		private void StopRing()
		{
			int num = 3;
			VGameAudioManager vGameAudioManager = default;
			while (true)
			{
				switch (num)
				{
				case 2:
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
				case 1:
					num = 4;
					break;
				default:
					if (_ringId != 0L)
					{
						num = 2;
						break;
					}
					return;
				case 0:
					((VGameAudioManager)(vGameAudioManager)).StopSEF((_ringId), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					goto case 1;
				case 4:
					_ringId = (ulong)ExprUtility.Multiply((-1691519837), (0));
					return;
				}
			}
		}

		protected override void UIBind()
		{
						goto __obf_state_1154_default;
			__obf_state_1154_1:
				((UnityEngine.Events.UnityEvent)(((Button)(u_ComBtn_HangUpUIButton)).onClick)).AddListener((UnityAction)(new UnityAction(OnEventHangUpCallPhoneAction)));
				return;
			__obf_state_1154_default:
				if ((UnityEngine.Object)(u_ComBtn_AnswerUIButton) != (UnityEngine.Object)(null))
				{
					goto __obf_state_1154_0;
				}
				goto IL_0063;
			__obf_state_1154_2:
				if ((UnityEngine.Object)(u_ComBtn_HangUpUIButton) != (UnityEngine.Object)(null))
				{
					goto __obf_state_1154_1;
				}
				return;
			__obf_state_1154_0:
				{
					((UnityEngine.Events.UnityEvent)(((Button)(u_ComBtn_AnswerUIButton)).onClick)).AddListener((UnityAction)(new UnityAction(OnEventAnswerCallPhoneAction)));
					goto IL_0063;
				}
			IL_0063:
				goto __obf_state_1154_2;


		}

		protected override void Initialize()
		{
		}

		protected override void OnDisable()
		{
			((CallPhoneView_Mono)(this)).StopRing();
			((VGameMonoUIBase)(this)).OnDisable();
		}

		protected override void OnDestroy()
		{
			((CallPhoneView_Mono)(this)).StopRing();
			((VGameMonoUIBase)(this)).OnDestroy();
		}

		[AsyncStateMachine(typeof(<OnOpen>d__23))]
		public unsafe override ETTask<bool> OnOpen()
		{
			<OnOpen>d__23 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		public void OnEventAnswerCallPhoneAction()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (CallPhoneNodeHandler.TryBlockByReview((ExprUtility.Multiply((-1691519837), (0)))))
					{
						return;
					}
					break;
				case 1:
					((CallPhoneView_Mono)(this)).StopRing();
					Timing.RunCoroutine((IEnumerator<float>)(((CallPhoneView_Mono)(this)).CallDuringPhoneCoroutine()), (GameObject)(((VGameMonoUIBase)(this)).OwnerGameObject));
					return;
				}
				num = 1;
			}
		}

		public void OnEventHangUpCallPhoneAction()
		{
			((CallPhoneView_Mono)(this)).StopRing();
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).FireEvent((new Evt_AnswerCallPhone
			{
				AnswerCallPhone = (1)
			}));
		}

		[IteratorStateMachine(typeof(<CallDuringPhoneCoroutine>d__26))]
		private IEnumerator<float> CallDuringPhoneCoroutine()
		{
			return new <CallDuringPhoneCoroutine>d__26(ExprUtility.Multiply((-1691519837), (0)))
			{
				<>4__this = this
			};
		}

		[AsyncStateMachine(typeof(<Close>d__27))]
		private unsafe ETTask Close()
		{
			<Close>d__27 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public void UpdateData(int directionId)
		{
						goto __obf_state_1155_default;
			__obf_state_1155_2:
				_ringId = ((VGameAudioManager)(VGameAudioManager.Instance)).Play((SoundType)(2), (string)("Play_object_narrative_common_mobilephone_ring_lp"), ((ulong)(0)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (null), (-1), (-1), (GameObject)(null), (string)("object_narrative_common_props"), (((byte)(1))) != 0);
				goto IL_001d;
			__obf_state_1155_default:
				if (_ringId == 0L)
				{
					goto __obf_state_1155_2;
				}
				goto IL_001d;
			__obf_state_1155_1:
				{
					PhoneDirectory phoneDirectory = ((TbPhoneDirectory)(((Tables)(CfgManager.tables)).TbPhoneDirectory)).GetOrDefault((directionId));
					((Item_CharaHead_Mono)(u_UIItem_CharaHead_2)).UpdateIcon((string)(((PhoneDirectory)(phoneDirectory)).Icon));
					YIUI_PhoneComponent yIUI_PhoneComponent = ((YIUIComponent)(YIUIComponent.Instance)).GetUIComponent<YIUI_PhoneComponent>();
					((TMP_Text)(u_ComText_FriendNameTextMeshProUGUI)).text = (string)(((YIUI_PhoneComponent)(yIUI_PhoneComponent)).GetDirectoryName((directionId)));
					return;
				}
			IL_001d:
				goto __obf_state_1155_1;


		}

		public void TriggerSkip()
		{
		}
	}
}
