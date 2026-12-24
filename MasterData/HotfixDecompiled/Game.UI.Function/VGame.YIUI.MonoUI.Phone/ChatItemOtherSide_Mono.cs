namespace VGame.YIUI.MonoUI.Phone
{
	public class ChatItemOtherSide_Mono : VGameMonoUIBase, IChatItem
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <PlayOpenAnimation>d__18 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public ChatItemOtherSide_Mono <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				ChatItemOtherSide_Mono chatItemOtherSide_Mono = <>4__this;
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
							goto IL_011e;
						default:
							eTTask = ((ETTask)(((Animator)(chatItemOtherSide_Mono.u_ComChatItemOtherSideAnimator)).PlayAndWaitAnimation((ShowHash), (1913848805), (1908845755), (0), (0), (0), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_011e;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_011e:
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

		public const string ResPath = "VGameUI/Phone_New/Prefabs/DependentRes/Item/ChatItemOtherSide_Mono.prefab";

		public const string PkgName = "Phone";

		public const string ResName = "ChatItemOtherSide";

		public TextMeshProUGUI u_ComTxtNameTextMeshProUGUI;

		public RawImage u_ComAaronRawImage;

		public TextMeshProUGUI u_ComTxtChatMsgTextMeshProUGUI;

		public RectTransform u_ComChatBGRectTransform;

		public LayoutElement u_ComChatItemOtherSideLayoutElement;

		public Animator u_ComChatItemOtherSideAnimator;

		public RawImage u_ComImgwanringRawImage;

		public static int ShowHash = Animator.StringToHash((string)("UI_Phone_ChatItemOtherSide_show"));

		public ChatItemData ChatItemData { get; set; }

		public override void GetDependentRes(List<string> lstRes)
		{
		}

		protected override void Initialize()
		{
		}

		public void OnRelease()
		{
		}

		[AsyncStateMachine(typeof(<PlayOpenAnimation>d__18))]
		private unsafe ETTask PlayOpenAnimation()
		{
			<PlayOpenAnimation>d__18 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public void SetData()
		{
						goto __obf_state_1158_default;
			__obf_state_1158_2:
				((ETTask)(((ChatItemOtherSide_Mono)(this)).PlayOpenAnimation())).Coroutine();
				((ChatItemOtherSide_Mono)(this)).ChatItemData.hasShow = (byte)(1) != 0;
				return;
			__obf_state_1158_0:
				if (!((ChatItemOtherSide_Mono)(this)).ChatItemData.hasShow)
				{
					goto __obf_state_1158_2;
				}
				return;
			__obf_state_1158_3:
				PhoneHelper.SetFriendName((TextMeshProUGUI)(u_ComTxtNameTextMeshProUGUI), (DirectoryFriend)(((ChatItemOtherSide_Mono)(this)).ChatItemData.directory));
				PhoneHelper.SetAvatar((RawImage)(u_ComAaronRawImage), (DirectoryFriend)(((ChatItemOtherSide_Mono)(this)).ChatItemData.directory), (string)("ChatItem_Mono"), (((byte)(0))) != 0);
				((TMP_Text)(u_ComTxtChatMsgTextMeshProUGUI)).text = (string)(EscapeCharUtil.ToEscape((string)((string)(PhoneTxt)(((ChatItemOtherSide_Mono)(this)).ChatItemData.PhoneMsg))));
				if (((ChatItemOtherSide_Mono)(this)).ChatItemData.EndItem)
				{
					goto __obf_state_1158_0;
				}
				return;
			__obf_state_1158_default:
				if (((ChatItemOtherSide_Mono)(this)).ChatItemData == null)
				{
					return;
				}
				goto __obf_state_1158_3;


		}

		public float GetSize()
		{
			return ((RectTransform)(u_ComChatBGRectTransform)).sizeDelta.y;
		}

		public void UpdateSize(float height)
		{
			((LayoutElement)(u_ComChatItemOtherSideLayoutElement)).preferredHeight = (height);
		}

		public void SetIdx(int idx)
		{
		}
	}
}
