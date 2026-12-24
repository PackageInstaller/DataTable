namespace VGame.FunctionView
{
	public class SendLinkNodeHandler : SendPhoneMsgNodeHandler<SendLinkNode>
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass1_0
		{
			public SendLinkNodeHandler <>4__this;

			public SendLinkNode node;

			internal void <ExecAsync>b__0(Evt_PhoneLinkClickScanObject evt)
			{
				((SendLinkNodeHandler)(<>4__this)).OnLinkClickScanObject((SendLinkNode)(node), (evt));
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <ExecAsync>d__1 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public SendLinkNodeHandler <>4__this;

			public SendLinkNode node;

			public Flow flow;

			private <>c__DisplayClass1_0 <>8__1;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				SendLinkNodeHandler sendLinkNodeHandler = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 0 : 2);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							<>8__1 = new <>c__DisplayClass1_0();
							<>8__1.<>4__this = <>4__this;
							<>8__1.node = node;
							eTTask = ((ETTask)(((SendLinkNodeHandler)(sendLinkNodeHandler)).<>n__0((flow), (SendLinkNode)(<>8__1.node)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_00ed;
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 5:
							((ETTask)(eTTask)).GetResult();
							if (((FlowNode)(<>8__1.node)).isPreparing)
							{
								break;
							}
							num2 = 1;
							continue;
						case 1:
							if (<>8__1.node.linkType != (ELinkType)(1))
							{
								break;
							}
							num2 = 4;
							continue;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00ed;
						case 4:
							{
								<>8__1.node._onLinkClickScanHandler = (Evt_PhoneLinkClickScanObject evt) =>
								{
									((SendLinkNodeHandler)(<>8__1.<>4__this)).OnLinkClickScanObject((SendLinkNode)(<>8__1.node), (evt));
								};
								((EventDispatcherComponent)(<>8__1.node.eventDispatcherComp)).RegisterEvent((Action<Evt_PhoneLinkClickScanObject>)(<>8__1.node._onLinkClickScanHandler), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
								break;
							}
							IL_00ed:
							num2 = 5;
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
					<>8__1 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				<>8__1 = null;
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

		protected override bool WaitExternalContinue(SendLinkNode node)
		{
			return node.linkType == (ELinkType)(1);
		}

		[AsyncStateMachine(typeof(<ExecAsync>d__1))]
		protected unsafe override ETTask ExecAsync(Flow flow, SendLinkNode node)
		{
			<ExecAsync>d__1 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.flow = flow;
			obj.node = node;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(SendLinkNodeHandler.<ExecAsync>d__1*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public override void OnGraphStoped(SendLinkNode flowNode)
		{
			SendLinkNodeHandler.UnRegisterLinkClickScan((SendLinkNode)(flowNode));
			((SendPhoneMsgNodeHandler<SendLinkNode>)(this)).OnGraphStoped((SendLinkNode)(flowNode));
		}

		private void OnLinkClickScanObject(SendLinkNode node, Evt_PhoneLinkClickScanObject evt)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (evt.ChatItemId != ((Node)(node)).GetUID64())
					{
						return;
					}
					break;
				case 0:
					SendLinkNodeHandler.UnRegisterLinkClickScan((SendLinkNode)(node));
					((SendPhoneMsgNodeHandler<SendLinkNode>)(this)).ContinueFromExternal((SendLinkNode)(node));
					return;
				}
				num = 0;
			}
		}

		private static void UnRegisterLinkClickScan(SendLinkNode node)
		{
			if (node == null)
			{
				return;
			}
						goto __obf_state_236_default;
			__obf_state_236_1:
				if (node.eventDispatcherComp == null)
				{
					return;
				}
				goto __obf_state_236_0;
			__obf_state_236_default:
				if (node._onLinkClickScanHandler == null)
				{
					return;
				}
				goto __obf_state_236_1;
			__obf_state_236_0:
				((EventDispatcherComponent)(node.eventDispatcherComp)).UnRegisterEvent((Action<Evt_PhoneLinkClickScanObject>)(node._onLinkClickScanHandler));
				node._onLinkClickScanHandler = null;
				return;


		}

		protected override void OnFillSendChatData(SendLinkNode node, ChatItemData chatItemData)
		{
			int num = 1;
			int num3 = default;
			DirectoryFriend directoryFriend = default;
			LinkMessageData linkMessageData = default;
			int num6 = default;
			int num5 = default;
			while (true)
			{
				int num2;
				int num4;
				switch (num)
				{
				default:
					chatItemData.ItemType = (ChatItemType)3;
					chatItemData.linkType = (int)node.linkType;
					num = (node.useMessageGroup ? 3 : 5);
					break;
				case 6:
					num2 = num3;
					num4 = directoryFriend.DirectoryId;
					goto IL_01e8;
				case 4:
					linkMessageData = PhoneMessageConditionBridge.ParseContentByMessageGroupId<LinkMessageData>((num6), (num5));
					if (linkMessageData != null)
					{
						num = 2;
						break;
					}
					return;
				case 3:
				{
					int messageGroupID = node.messageGroupID;
					DirectoryFriend directory = chatItemData.directory;
					if (directory == null)
					{
						directoryFriend = directory;
						num3 = messageGroupID;
						num = 0;
					}
					else
					{
						directoryFriend = directory;
						num3 = messageGroupID;
						num = 6;
					}
					break;
				}
				case 5:
				{
					string text4 = Lang.GetPhoneText((node.titleID), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					TraceRt.ViewEnter((314473866));
					PhoneTxt titleTxt2 = (PhoneTxt)(string)(text4);
					TraceRt.ViewExit();
					chatItemData.titleTxt = titleTxt2;
					string text5 = Lang.GetPhoneText((node.contentID), (((byte)(0))) != 0);
					TraceRt.ViewEnter((ExprUtility.Add((2096167112), (-1863627897))));
					PhoneTxt shareTxt2 = (PhoneTxt)(string)(text5);
					TraceRt.ViewExit();
					chatItemData.ShareTxt = shareTxt2;
					string text6 = Lang.GetPhoneText((node.shareSourceID), (((byte)(0))) != 0);
					TraceRt.ViewEnter((325505928));
					PhoneTxt shareSourceTxt2 = (PhoneTxt)(string)(text6);
					TraceRt.ViewExit();
					chatItemData.ShareSourceTxt = shareSourceTxt2;
					chatItemData.Img = node.linkImagePath;
					chatItemData.ShareSourceImg = node.shareSourceImagePath;
					chatItemData.linkPreviewImg = node.linkPreviewImg;
					chatItemData.linkLoadTime = node.linkLoadTime;
					return;
				}
				case 0:
					num2 = num3;
					num4 = 0;
					goto IL_01e8;
				case 2:
					{
						string text = Lang.GetPhoneText((((LinkMessageData)(linkMessageData)).TitleId), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
						TraceRt.ViewEnter((0x196DEC1C ^ 340662143));
						PhoneTxt titleTxt = (PhoneTxt)(string)(text);
						TraceRt.ViewExit();
						chatItemData.titleTxt = titleTxt;
						string text2 = Lang.GetPhoneText((((LinkMessageData)(linkMessageData)).ContentId), (((byte)(0))) != 0);
						TraceRt.ViewEnter((330822238));
						PhoneTxt shareTxt = (PhoneTxt)(string)(text2);
						TraceRt.ViewExit();
						chatItemData.ShareTxt = shareTxt;
						string text3 = Lang.GetPhoneText((((LinkMessageData)(linkMessageData)).ShareSourceID), (((byte)(0))) != 0);
						TraceRt.ViewEnter((ExprUtility.Multiply((-1035119641), (161379643))));
						PhoneTxt shareSourceTxt = (PhoneTxt)(string)(text3);
						TraceRt.ViewExit();
						chatItemData.ShareSourceTxt = shareSourceTxt;
						chatItemData.Img = ((LinkMessageData)(linkMessageData)).LinkImagePath;
						chatItemData.ShareSourceImg = ((LinkMessageData)(linkMessageData)).ShareSourceImagePath;
						chatItemData.linkPreviewImg = ((LinkMessageData)(linkMessageData)).LinkPreviewImg;
						chatItemData.linkLoadTime = ((LinkMessageData)(linkMessageData)).LinkLoadTime;
						return;
					}
					IL_01e8:
					num5 = num4;
					num6 = num2;
					num = 4;
					break;
				}
			}
		}
	}
}
