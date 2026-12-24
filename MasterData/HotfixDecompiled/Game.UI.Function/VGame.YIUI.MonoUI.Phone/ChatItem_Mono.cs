namespace VGame.YIUI.MonoUI.Phone
{
	public class ChatItem_Mono : VGameMonoUIBase, IChatItem
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <PlayOpenAnimation>d__21 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public ChatItem_Mono <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				ChatItem_Mono chatItem_Mono = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 1 : 3);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_004d;
						default:
							eTTask = ((ETTask)(((Animator)(chatItem_Mono.u_ComChatItemAnimator)).PlayAndWaitAnimation((ShowHash), (1913848805), (1908845755), (ExprUtility.Multiply((-1691519837), (0))), (0), (ExprUtility.Multiply((-1691519837), (0))), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_004d;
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
							IL_004d:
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

		public const string ResPath = "VGameUI/Phone_New/Prefabs/DependentRes/Item/ChatItem_Mono.prefab";

		public const string PkgName = "Phone";

		public const string ResName = "ChatItem";

		public TextMeshProUGUI u_ComTxt_ChatTextMeshProUGUI;

		public TextMeshProUGUI u_ComTxtIsReadTextMeshProUGUI;

		public RawImage u_ComRawImgHeadRawImage;

		public LayoutElement u_ComChatItemLayoutElement;

		public RectTransform u_ComImgChatBGRectTransform;

		public RectTransform u_ComHeadbgRectTransform;

		public Animator u_ComChatItemAnimator;

		public Image u_ComImg_WarningImage;

		public static int ShowHash = Animator.StringToHash((string)("UI_Phone_ChatItem_show"));

		public ChatItemData ChatItemData { get; set; }

		public override void GetDependentRes(List<string> lstRes)
		{
		}

		public void SetData()
		{
			int num = 1;
			GameObject gameObject3 = default;
			GameObject gameObject = default;
			int num2 = default;
			while (true)
			{
				GameObject gameObject4;
				int num3;
				switch (num)
				{
				case 4:
				{
					GameObject gameObject2 = ((UnityEngine.Component)(u_ComImg_WarningImage)).gameObject;
					if (((ChatItem_Mono)(this)).ChatItemData.Reject)
					{
						gameObject3 = gameObject2;
						num = 2;
					}
					else
					{
						gameObject3 = gameObject2;
						num = 0;
					}
					break;
				}
				case 5:
					PhoneHelper.SetAvatar((RawImage)(u_ComRawImgHeadRawImage), (DirectoryFriend)(((ChatItem_Mono)(this)).ChatItemData.directory), (string)("ChatItem_Mono"), (((byte)(0))) != 0);
					((TMP_Text)(u_ComTxt_ChatTextMeshProUGUI)).text = (string)(EscapeCharUtil.ToEscape((string)((string)(PhoneTxt)(((ChatItem_Mono)(this)).ChatItemData.PhoneMsg))));
					LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)(((VGameMonoUIBase)(this)).OwnerRectTransform));
					if (((ChatItem_Mono)(this)).ChatItemData.EndItem)
					{
						num = 6;
						break;
					}
					goto IL_015e;
				case 2:
					gameObject4 = gameObject3;
					num3 = ((((ChatItem_Mono)(this)).ChatItemData.NoticeRejectDelay == 0) ? 1 : 0);
					goto IL_01c7;
				case 0:
					gameObject4 = gameObject3;
					num3 = 0;
					goto IL_01c7;
				default:
					if (((ChatItem_Mono)(this)).ChatItemData != null)
					{
						num = 5;
						break;
					}
					return;
				case 6:
					if (!((ChatItem_Mono)(this)).ChatItemData.hasShow)
					{
						num = 7;
						break;
					}
					goto IL_015e;
				case 7:
					((ChatItem_Mono)(this)).ChatItemData.hasShow = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					((ETTask)(((ChatItem_Mono)(this)).PlayOpenAnimation())).Coroutine();
					goto IL_015e;
				case 3:
					{
						((GameObject)(gameObject)).SetActive((((byte)num2)) != 0);
						((GameObject)(((UnityEngine.Component)(u_ComTxtIsReadTextMeshProUGUI)).gameObject)).SetActive(((((((ChatItem_Mono)(this)).ChatItemData.Reject ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0))) ? ((byte)1) : ((byte)0))) != 0);
						return;
					}
					IL_015e:
					num = 4;
					break;
					IL_01c7:
					num2 = num3;
					gameObject = gameObject4;
					num = 3;
					break;
				}
			}
		}

		public float GetSize()
		{
			return ((RectTransform)(u_ComImgChatBGRectTransform)).sizeDelta.y;
		}

		public void UpdateSize(float height)
		{
			((LayoutElement)(u_ComChatItemLayoutElement)).preferredHeight = (height);
		}

		public void SetIdx(int idx)
		{
		}

		[AsyncStateMachine(typeof(<PlayOpenAnimation>d__21))]
		private unsafe ETTask PlayOpenAnimation()
		{
			<PlayOpenAnimation>d__21 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void Initialize()
		{
		}

		public void OnRelease()
		{
		}
	}
}
