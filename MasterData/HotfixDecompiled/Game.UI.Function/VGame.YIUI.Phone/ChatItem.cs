namespace VGame.YIUI.Phone
{
	public sealed class ChatItem : ChatItemBase, IUIBasePoolable, IChatItem
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <PlayOpenAnimation>d__9 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public ChatItem <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				ChatItem chatItem = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 3 : 1);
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
							eTTask = ((ETTask)(((Animator)(((ChatItemBase)(chatItem)).u_ComChatItemAnimator)).PlayAndWaitAnimation((ShowHash), (1913848805), (1908845755), (ExprUtility.Multiply((-1691519837), (0))), (0), (0), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_0103;
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0103;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0103:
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

		public static int ShowHash = Animator.StringToHash((string)("UI_Phone_ChatItem_show"));

		public ChatItemData ChatItemData { get; set; }

		public void SetData()
		{
			int num = 0;
			GameObject gameObject3 = default;
			GameObject gameObject = default;
			int num2 = default;
			while (true)
			{
				GameObject gameObject2;
				int num3;
				switch (num)
				{
				case 5:
					if (!((ChatItem)(this)).ChatItemData.hasShow)
					{
						num = 2;
						break;
					}
					goto IL_01bd;
				case 7:
					gameObject2 = gameObject3;
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_01e0;
				case 6:
				{
					GameObject gameObject4 = ((UnityEngine.Component)(((ChatItemBase)(this)).u_ComImg_WarningImage)).gameObject;
					if (((ChatItem)(this)).ChatItemData.Reject)
					{
						gameObject3 = gameObject4;
						num = 3;
					}
					else
					{
						gameObject3 = gameObject4;
						num = 7;
					}
					break;
				}
				default:
					if (((ChatItem)(this)).ChatItemData != null)
					{
						num = 1;
						break;
					}
					return;
				case 2:
					((ChatItem)(this)).ChatItemData.hasShow = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					((ETTask)(((ChatItem)(this)).PlayOpenAnimation())).Coroutine();
					goto IL_01bd;
				case 1:
					PhoneHelper.SetAvatar((RawImage)(((ChatItemBase)(this)).u_ComRawImgHeadRawImage), (DirectoryFriend)(((ChatItem)(this)).ChatItemData.directory), (string)("ChatItem"), (((byte)(0))) != 0);
					((TMP_Text)(((ChatItemBase)(this)).u_ComTxt_ChatTextMeshProUGUI)).text = (string)(EscapeCharUtil.ToEscape((string)((string)(PhoneTxt)(((ChatItem)(this)).ChatItemData.PhoneMsg))));
					LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)(OwnerRectTransform));
					if (((ChatItem)(this)).ChatItemData.EndItem)
					{
						num = 5;
						break;
					}
					goto IL_01bd;
				case 3:
					gameObject2 = gameObject3;
					num3 = ((((ChatItem)(this)).ChatItemData.NoticeRejectDelay == 0) ? 1 : 0);
					goto IL_01e0;
				case 4:
					{
						((GameObject)(gameObject)).SetActive((((byte)num2)) != 0);
						((GameObject)(((UnityEngine.Component)(((ChatItemBase)(this)).u_ComTxtIsReadTextMeshProUGUI)).gameObject)).SetActive(((((((ChatItem)(this)).ChatItemData.Reject ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0);
						return;
					}
					IL_01e0:
					num2 = num3;
					gameObject = gameObject2;
					num = 4;
					break;
					IL_01bd:
					num = 6;
					break;
				}
			}
		}

		public float GetSize()
		{
			return ((RectTransform)(((ChatItemBase)(this)).u_ComImgChatBGRectTransform)).sizeDelta.y;
		}

		public void UpdateSize(float height)
		{
			((LayoutElement)(((ChatItemBase)(this)).u_ComChatItemLayoutElement)).preferredHeight = (height);
		}

		public void SetIdx(int idx)
		{
		}

		[AsyncStateMachine(typeof(<PlayOpenAnimation>d__9))]
		private unsafe ETTask PlayOpenAnimation()
		{
			<PlayOpenAnimation>d__9 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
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
		}

		protected override void OnDestroy()
		{
		}

		public void OnRelease()
		{
		}
	}
}
