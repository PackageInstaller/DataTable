namespace VGame.YIUI.MonoUI.Phone
{
	public class CallDuringPhoneView_Mono : VGameMonoUIBase
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnOpen>d__20 : IAsyncStateMachine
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
					int num2 = ((num == 0) ? 2 : 3);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_00d8;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00d8;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								flag = (byte)(1) != 0;
								break;
							}
							IL_00d8:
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

		public const string ResPath = "VGameUI/Phone_New/Prefabs/CallDuringPhoneView_Mono.prefab";

		public const string PkgName = "Phone";

		public const string ResName = "CallDuringPhoneView";

		public TextMeshProUGUI u_ComText_DuringContentTextMeshProUGUI;

		public TextMeshProUGUI u_ComText_DuringTimeTextMeshProUGUI;

		public TextMeshProUGUI u_ComText_FriendNameTextMeshProUGUI;

		public Animator u_ComUI_CallDuringPhoneViewAnimator;

		public UIButton u_ComBtn_HangUpUIButton;

		public UIButton u_ComButton_CloseUIButton;

		public UIButton u_ComBtn_ContentUIButton;

		public UIButton u_ComBtn_HornUIButton;

		public UIButton u_ComBtn_MikeUIButton;

		public UIButton u_ComBtn_KeyUIButton;

		public Item_CharaHead_Mono u_UIItem_CharaHead_2;

		public Node_PhoneInfo_Mono u_UINode_PhoneInfo;

		public override void GetDependentRes(List<string> lstRes)
		{
		}

		protected override void UIBind()
		{
						goto __obf_state_1152_default;
			__obf_state_1152_0:
				if ((UnityEngine.Object)(u_ComBtn_ContentUIButton) != (UnityEngine.Object)(null))
				{
					goto __obf_state_1152_3;
				}
				return;
			__obf_state_1152_1:
				((UnityEngine.Events.UnityEvent)(((Button)(u_ComBtn_HangUpUIButton)).onClick)).AddListener((UnityAction)(new UnityAction(OnEventCloseDuringAction)));
				goto IL_0043;
			__obf_state_1152_3:
				((UnityEngine.Events.UnityEvent)(((Button)(u_ComBtn_ContentUIButton)).onClick)).AddListener((UnityAction)(new UnityAction(OnEventNextDuringAction)));
				return;
			__obf_state_1152_default:
				{
					if ((UnityEngine.Object)(u_ComBtn_HangUpUIButton) != (UnityEngine.Object)(null))
					{
						goto __obf_state_1152_1;
					}
					goto IL_0043;
				}
			IL_0043:
				goto __obf_state_1152_0;


		}

		protected override void Initialize()
		{
		}

		protected override void OnEnable()
		{
			((Node_PhoneInfo_Mono)(u_UINode_PhoneInfo)).InitPhoneInfo((System.Action)(new System.Action(FinishCall)), (Action<int>)(new Action<int>(PlayContent)));
		}

		protected override void OnDisable()
		{
			((Node_PhoneInfo_Mono)(u_UINode_PhoneInfo)).UnInitPhoneInfo();
		}

		[AsyncStateMachine(typeof(<OnOpen>d__20))]
		public unsafe override ETTask<bool> OnOpen()
		{
			<OnOpen>d__20 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		public void OnEventCloseDuringAction()
		{
			((Node_PhoneInfo_Mono)(u_UINode_PhoneInfo)).CloseDuring();
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).FireEvent((default));
		}

		public void OnEventNextDuringAction()
		{
			((Node_PhoneInfo_Mono)(u_UINode_PhoneInfo)).PlayNextContent();
		}

		public void UpdateData(int directionId, List<int> content)
		{
						goto __obf_state_1153_default;
			__obf_state_1153_2:
				if (content.Count > 0)
				{
					goto __obf_state_1153_1;
				}
				goto IL_00c2;
			__obf_state_1153_default:
				{
					PhoneDirectory phoneDirectory = ((TbPhoneDirectory)(((Tables)(CfgManager.tables)).TbPhoneDirectory)).GetOrDefault((directionId));
					((Item_CharaHead_Mono)(u_UIItem_CharaHead_2)).UpdateIcon((string)(((PhoneDirectory)(phoneDirectory)).Icon));
					YIUI_PhoneComponent yIUI_PhoneComponent = ((YIUIComponent)(YIUIComponent.Instance)).GetUIComponent<YIUI_PhoneComponent>();
					((TMP_Text)(u_ComText_FriendNameTextMeshProUGUI)).text = (string)(EscapeCharUtil.ToEscape((string)(((YIUI_PhoneComponent)(yIUI_PhoneComponent)).GetDirectoryName((directionId)))));
					if (content != null)
					{
						goto __obf_state_1153_2;
					}
					goto IL_00c2;
				}
			__obf_state_1153_1:
				((Node_PhoneInfo_Mono)(u_UINode_PhoneInfo)).SetContent((List<int>)(content));
				return;
			__obf_state_1153_0:
				{
					((TMP_Text)(u_ComText_DuringContentTextMeshProUGUI)).text = (string)("");
					return;
				}
			IL_00c2:
				goto __obf_state_1153_0;


		}

		private void FinishCall()
		{
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).FireEvent((default));
		}

		private void PlayContent(int id)
		{
			DialogueText dialogueText = ((TbDialogue)(((Tables)(CfgManager.tables)).TbDialogue)).Get((id), (cfg.ip_character.IPCharacterEnum)(ExprUtility.Multiply((-1691519837), (0))));
			((TMP_Text)(u_ComText_FriendNameTextMeshProUGUI)).SetText((string)(EscapeCharUtil.ToEscape((string)(((DialogueText)(dialogueText)).SpeakerName))), (((byte)(1))) != 0);
		}

		public void TriggerSkip()
		{
			((Node_PhoneInfo_Mono)(u_UINode_PhoneInfo)).CloseDuring();
		}
	}
}
