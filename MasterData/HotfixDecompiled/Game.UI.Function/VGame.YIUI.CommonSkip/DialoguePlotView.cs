namespace VGame.YIUI.CommonSkip
{
	public sealed class DialoguePlotView : DialoguePlotViewBase
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnOpen>d__7 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public DialoguePlotView <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				DialoguePlotView dialoguePlotView = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num == 0) ? 1 : 0);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_009f;
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_009f;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								((RectTransform)(dialoguePlotView.OwnerRectTransform)).ResetToFullScreen();
								((DialoguePlotView)(dialoguePlotView)).RefreshConversationList((((byte)(1))) != 0);
								flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
								break;
							}
							IL_009f:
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
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
					((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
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

		private YIUILoopScroll<ConversationData, DialogueItem> _loopScroll;

		private readonly List<ConversationData> _conversationList = new List<ConversationData>();

		protected override void Initialize()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(((DialoguePlotViewBase)(this)).u_ComLoopScrollVerticalLoopVerticalScrollRect) != (UnityEngine.Object)(null))
					{
						break;
					}
					return;
				case 0:
					_loopScroll = new YIUILoopScroll<ConversationData, DialogueItem>(((DialoguePlotViewBase)(this)).u_ComLoopScrollVerticalLoopVerticalScrollRect, DialogueItemRenderer);
					return;
				}
				num = 0;
			}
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
			int num = 2;
			List<ConversationData> list = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return;
				case 0:
					list.Clear();
					return;
				}
				_loopScroll = null;
				List<ConversationData> conversationList = _conversationList;
				if (conversationList == null)
				{
					list = conversationList;
					num = 1;
				}
				else
				{
					list = conversationList;
					num = 0;
				}
			}
		}

		[AsyncStateMachine(typeof(<OnOpen>d__7))]
		protected unsafe override ETTask<bool> OnOpen()
		{
			<OnOpen>d__7 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		public void RefreshConversationList(bool scrollToEnd = false)
		{
			List<ConversationData> list = default;
						goto __obf_state_817_default;
			__obf_state_817_3:
				if (_conversationList.Count > 0)
				{
					goto __obf_state_817_1;
				}
				return;
			__obf_state_817_1:
				((YIUILoopScroll<ConversationData, DialogueItem>)(_loopScroll)).RefillCellsFromEnd((ExprUtility.Multiply((-1691519837), (0))), (1913848805));
				return;
			__obf_state_817_2:
				_conversationList.AddRange(list);
				goto IL_002d;
			__obf_state_817_6:
				((YIUILoopScroll<ConversationData, DialogueItem>)(_loopScroll)).SetDataRefresh((IList<ConversationData>)(_conversationList));
				if (scrollToEnd)
				{
					goto __obf_state_817_3;
				}
				return;
			__obf_state_817_5:
				if (list.Count > 0)
				{
					goto __obf_state_817_2;
				}
				goto IL_002d;
			__obf_state_817_default:
				_conversationList.Clear();
				list = DialogueUtil.GetAllConversationRecord();
				if (list != null)
				{
					goto __obf_state_817_5;
				}
				goto IL_002d;
			__obf_state_817_0:
				{
					if (_loopScroll != null)
					{
						goto __obf_state_817_6;
					}
					return;
				}
			IL_002d:
				goto __obf_state_817_0;


		}

		private void DialogueItemRenderer(int index, ConversationData conversationID, DialogueItem item, bool select)
		{
			if (item == null)
			{
				return;
			}
						goto __obf_state_818_default;
			__obf_state_818_3:
				if (!((GameObject)(item.OwnerGameObject)).activeSelf)
				{
					goto __obf_state_818_2;
				}
				goto IL_0083;
			__obf_state_818_default:
				if ((UnityEngine.Object)(item.OwnerGameObject) != (UnityEngine.Object)(null))
				{
					goto __obf_state_818_3;
				}
				goto IL_0083;
			__obf_state_818_2:
				((GameObject)(item.OwnerGameObject)).SetActive((((byte)(1))) != 0);
				goto IL_0083;
			__obf_state_818_0:
				{
					((DialogueItem)(item)).UpdateData((conversationID));
					LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)(item.OwnerRectTransform));
					return;
				}
			IL_0083:
				goto __obf_state_818_0;


		}

		protected override void OnEventOnCloseBtnClickAction()
		{
			((BaseView)(this)).Close((((byte)(1))) != 0, (((byte)(0))) != 0, (EWindowCloseOption)(ExprUtility.Multiply((-1691519837), (0))));
		}
	}
}
