namespace VGame.YIUI.Phone
{
	public sealed class CallDuringPhoneView : CallDuringPhoneViewBase
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnOpen>d__5 : IAsyncStateMachine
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
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00a1;
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_00a1;
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								flag = (byte)(1) != 0;
								break;
							}
							IL_00a1:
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

		protected override void Initialize()
		{
		}

		protected override void Start()
		{
		}

		protected override void OnEnable()
		{
			((Node_PhoneInfo)(((CallDuringPhoneViewBase)(this)).u_UINode_PhoneInfo)).InitPhoneInfo((System.Action)(new System.Action(FinishCall)), (Action<int>)(new Action<int>(PlayContent)));
		}

		protected override void OnDisable()
		{
			((Node_PhoneInfo)(((CallDuringPhoneViewBase)(this)).u_UINode_PhoneInfo)).UnInitPhoneInfo();
		}

		protected override void OnDestroy()
		{
		}

		[AsyncStateMachine(typeof(<OnOpen>d__5))]
		protected unsafe override ETTask<bool> OnOpen()
		{
			<OnOpen>d__5 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void OnEventCloseDuringAction()
		{
			((Node_PhoneInfo)(((CallDuringPhoneViewBase)(this)).u_UINode_PhoneInfo)).CloseDuring();
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).FireEvent((default));
		}

		protected override void OnEventNextDuringAction()
		{
			((Node_PhoneInfo)(((CallDuringPhoneViewBase)(this)).u_UINode_PhoneInfo)).PlayNextContent();
		}

		public void Update(int directionId, List<int> content)
		{
						goto __obf_state_398_default;
			__obf_state_398_3:
				if (content.Count > ExprUtility.Multiply((-1691519837), (0)))
				{
					goto __obf_state_398_2;
				}
				goto IL_0056;
			__obf_state_398_2:
				((Node_PhoneInfo)(((CallDuringPhoneViewBase)(this)).u_UINode_PhoneInfo)).SetContent((List<int>)(content));
				return;
			__obf_state_398_default:
				{
					PhoneDirectory phoneDirectory = ((TbPhoneDirectory)(((Tables)(CfgManager.tables)).TbPhoneDirectory)).GetOrDefault((directionId));
					((Item_CharaHead_2)(((CallDuringPhoneViewBase)(this)).u_UIItem_CharaHead_2)).UpdateIcon((string)(((PhoneDirectory)(phoneDirectory)).Icon));
					YIUI_PhoneComponent yIUI_PhoneComponent = ((YIUIComponent)(YIUIComponent.Instance)).GetUIComponent<YIUI_PhoneComponent>();
					((TMP_Text)(((CallDuringPhoneViewBase)(this)).u_ComText_FriendNameTextMeshProUGUI)).text = (string)(((YIUI_PhoneComponent)(yIUI_PhoneComponent)).GetDirectoryName((directionId)));
					if (content != null)
					{
						goto __obf_state_398_3;
					}
					goto IL_0056;
				}
			__obf_state_398_0:
				{
					((TMP_Text)(((CallDuringPhoneViewBase)(this)).u_ComText_DuringContentTextMeshProUGUI)).text = (string)("");
					return;
				}
			IL_0056:
				goto __obf_state_398_0;


		}

		private void FinishCall()
		{
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).FireEvent((default));
		}

		private void PlayContent(int id)
		{
			DialogueText dialogueText = ((TbDialogue)(((Tables)(CfgManager.tables)).TbDialogue)).Get((id), (cfg.ip_character.IPCharacterEnum)(0));
			((TMP_Text)(((CallDuringPhoneViewBase)(this)).u_ComText_FriendNameTextMeshProUGUI)).SetText((string)(((DialogueText)(dialogueText)).SpeakerName), (((byte)(1))) != 0);
		}

		public void TriggerSkip()
		{
			((Node_PhoneInfo)(((CallDuringPhoneViewBase)(this)).u_UINode_PhoneInfo)).CloseDuring();
		}
	}
}
