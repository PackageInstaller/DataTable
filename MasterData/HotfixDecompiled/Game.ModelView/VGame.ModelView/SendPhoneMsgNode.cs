namespace VGame.ModelView
{
	public abstract class SendPhoneMsgNode : TriggerNode
	{
		[fsSerializeAs("choiceIds")]
		[Game.Base.UniScript.CanvasCore.Design.Name("回复选项", 0)]
		[MemoryPackOrder(0)]
		[SendPhoneMsgNodeChoiceAttr("sendChoices")]
		public List<int> choiceIds = new List<int>();

		[fsSerializeAs("choiceNames")]
		[HideInInspector]
		[MemoryPackOrder(1)]
		public List<string> choiceNames = new List<string>();

		[fsSerializeAs("sender")]
		[Game.Base.UniScript.CanvasCore.Design.Name("发送人", 0)]
		[HideInInspector]
		[MemoryPackOrder(2)]
		public int senderID;

		[fsSerializeAs("reject")]
		[Game.Base.UniScript.CanvasCore.Design.Name("拒收", 0)]
		[MemoryPackOrder(3)]
		public bool reject;

		[fsSerializeAs("noticeRejectDelay")]
		[Game.Base.UniScript.CanvasCore.Design.Name("拒收提示延迟ms(-1:读表)", 0)]
		[MemoryPackOrder(101)]
		[Game.Base.UniScript.CanvasCore.Design.ShowIf("reject", 1)]
		public int noticeRejectDelay = -1;

		[fsSerializeAs("msgRead")]
		[Game.Base.UniScript.CanvasCore.Design.Name("消息是否已读", 0)]
		[MemoryPackOrder(102)]
		public bool msgRead;

		[fsSerializeAs("msgInputDelayMS")]
		[Game.Base.UniScript.CanvasCore.Design.Name("等待输入时间（毫秒）", 0)]
		[MemoryPackOrder(111)]
		public long msgInputDelayMS = 1000;

		[fsSerializeAs("msgDelayMS")]
		[Game.Base.UniScript.CanvasCore.Design.Name("消息发送耗时（毫秒）", 0)]
		[MemoryPackOrder(103)]
		public long msgDelayMS;

		[fsSerializeAs("friendID")]
		[Game.Base.UniScript.CanvasCore.Design.Name("好友", 0)]
		[HideInInspector]
		[MemoryPackOrder(104)]
		public int friendID;

		[fsSerializeAs("toID")]
		[Game.Base.UniScript.CanvasCore.Design.Name("发给谁", 0)]
		[HideInInspector]
		[MemoryPackOrder(105)]
		public int toID;

		[fsSerializeAs("skipAsDefault")]
		[Game.Base.UniScript.CanvasCore.Design.Name("跳过时作为默认选项", 0)]
		[MemoryPackOrder(106)]
		public bool skipAsDefault;

		[fsSerializeAs("msgOptionsDelayMS")]
		[Game.Base.UniScript.CanvasCore.Design.Name("选项出现耗时（毫秒）", 0)]
		[MemoryPackOrder(107)]
		[Game.Base.UniScript.CanvasCore.Design.ShowIf("HasChoices", 1)]
		public long msgOptionsDelayMS;

		[fsSerializeAs("sendChoices")]
		[Game.Base.UniScript.CanvasCore.Design.Name("选项是否发送", 0)]
		[MemoryPackOrder(109)]
		[HideInInspector]
		public List<bool> sendChoices = new List<bool>();

		[fsSerializeAs("isDynamicFriend")]
		[Game.Base.UniScript.CanvasCore.Design.Name("发言人是否动态位", 0)]
		[HideInInspector]
		[MemoryPackOrder(110)]
		public bool isDynamicFriend;

		[NonSerialized]
		public List<FlowOutput> outSelectionFlows = new List<FlowOutput>();

		public Flow cachedFlow;

		public EventDispatcherComponent eventDispatcherComp;

		public int waitingSenderUIOpenID = -1;

		public Action<Evt_SendChatInfoToFriend> _onNextMsgHandler;

		public Action<Evt_CurDirectoryIdChange> _onCurDirectoryIdChangeHandler;

		[MemoryPackIgnore]
		public bool HasChoices
		{
			get
			{
				int num = 0;
				List<int> list = default;
				while (true)
				{
					switch (num)
					{
					case 2:
						return list.Count > 0;
					case 1:
						return (byte)(0) != 0;
					}
					list = choiceIds;
					num = ((list != null) ? 2 : 1);
				}
			}
		}

		public override bool blockOnPrepare => (byte)(1) != 0;

		public override string name
		{
			get
			{
				TraceRt.ViewEnter((488626476));
				string text = ((Node)(this)).name;
				TraceRt.ViewExit();
				return ZString.Concat((string)(text), (string)(ZString.Format((string)(" [{0}]"), (((Node)(this)).GetUID64()))));
			}
		}

		public override void OnValidate(Graph flowGraph)
		{
			int num = 3;
			SendPhoneMsgNode sendPhoneMsgNode2 = default;
			SendPhoneMsgNode sendPhoneMsgNode3 = default;
			int num3 = default;
			PhoneDirectory phoneDirectory = default;
			while (true)
			{
				SendPhoneMsgNode sendPhoneMsgNode;
				int num2;
				switch (num)
				{
				case 6:
					if (senderID == PhoneCommon.SelfId)
					{
						sendPhoneMsgNode2 = this;
						num = 8;
					}
					else
					{
						sendPhoneMsgNode2 = this;
						num = 4;
					}
					break;
				case 8:
					sendPhoneMsgNode = sendPhoneMsgNode2;
					num2 = toID;
					goto IL_019f;
				case 0:
					sendChoices.AddRange(Enumerable.Repeat((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (choiceIds.Count - sendChoices.Count)));
					goto IL_00ac;
				case 5:
					sendPhoneMsgNode3.friendID = num3;
					return;
				case 7:
					if (friendID == PhoneCommon.SelfId)
					{
						num = 6;
						break;
					}
					return;
				case 4:
					sendPhoneMsgNode = sendPhoneMsgNode2;
					num2 = senderID;
					goto IL_019f;
				case 1:
					TraceRt.ViewEnter((384855469));
					((FlowNode)(this)).OnValidate((Graph)(flowGraph));
					TraceRt.ViewExit();
					phoneDirectory = ((TbPhoneDirectory)(((Tables)(CfgManager.tables)).TbPhoneDirectory)).GetOrDefault((senderID));
					if (phoneDirectory != null)
					{
						num = 2;
						break;
					}
					return;
				case 2:
					if (((PhoneDirectory)(phoneDirectory)).Type == DirectoryType.INDIVIDUAL)
					{
						num = 7;
						break;
					}
					return;
				default:
					{
						if (choiceIds.Count > sendChoices.Count)
						{
							num = 0;
							break;
						}
						goto IL_00ac;
					}
					IL_00ac:
					num = 1;
					break;
					IL_019f:
					num3 = num2;
					sendPhoneMsgNode3 = sendPhoneMsgNode;
					num = 5;
					break;
				}
			}
		}

		public DirectoryFriend CreateDirectoryFriend()
		{
			DirectoryFriend directoryFriend = default;
			PhoneDirectory phoneDirectory = default;
						goto __obf_state_982_default;
			__obf_state_982_2:
				directoryFriend.DirectoryId = friendID;
				directoryFriend.FriendId = senderID;
				goto IL_005c;
			__obf_state_982_0:
				directoryFriend.DirectoryId = senderID;
				directoryFriend.FriendId = friendID;
				goto IL_005c;
			__obf_state_982_1:
				if (((PhoneDirectory)(phoneDirectory)).Type == DirectoryType.INDIVIDUAL)
				{
					goto __obf_state_982_2;
				}
				goto IL_0054;
			__obf_state_982_default:
				directoryFriend = new DirectoryFriend();
				phoneDirectory = ((TbPhoneDirectory)(((Tables)(CfgManager.tables)).TbPhoneDirectory)).GetOrDefault((senderID));
				if (phoneDirectory != null)
				{
					goto __obf_state_982_1;
				}
				goto IL_0054;
			__obf_state_982_4:
				{
					directoryFriend.To = toID;
					return directoryFriend;
				}
			IL_005c:
				goto __obf_state_982_4;
			IL_0054:
				goto __obf_state_982_0;


		}
	}
}
