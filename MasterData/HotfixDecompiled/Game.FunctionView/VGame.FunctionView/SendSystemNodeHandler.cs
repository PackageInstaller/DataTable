namespace VGame.FunctionView
{
	public class SendSystemNodeHandler : SendPhoneMsgNodeHandler<SendSystemNode>
	{
		protected override void OnFillSendChatData(SendSystemNode node, ChatItemData chatItemData)
		{
			int num = 2;
			int num5 = default;
			ChatItemData chatItemData4 = default;
			DirectoryFriend directoryFriend = default;
			int num3 = default;
			SystemMessageData systemMessageData = default;
			int num7 = default;
			int num6 = default;
			ChatItemData chatItemData2 = default;
			PhoneTxt phoneMsg = default;
			while (true)
			{
				ChatItemData chatItemData3;
				PhoneTxt phoneTxt;
				int num2;
				int num4;
				switch (num)
				{
				default:
					chatItemData.ItemType = (ChatItemType)(4);
					num5 = node.systemPhoneTextID;
					if (node.useMessageGroup)
					{
						num = 4;
						break;
					}
					goto IL_008c;
				case 5:
				{
					chatItemData3 = chatItemData4;
					int num8 = num5;
					TraceRt.ViewEnter((390970587));
					phoneTxt = (PhoneTxt)(num8);
					TraceRt.ViewExit();
					goto IL_01b8;
				}
				case 8:
					if (!Lang.IsPhoneTextPureString((num5), (((byte)(0))) != 0))
					{
						chatItemData4 = chatItemData;
						num = 7;
					}
					else
					{
						chatItemData4 = chatItemData;
						num = 5;
					}
					break;
				case 7:
				{
					chatItemData3 = chatItemData4;
					string text = Lang.GetPhoneText((num5), (((byte)(0))) != 0);
					TraceRt.ViewEnter((303562846));
					phoneTxt = (PhoneTxt)(string)(text);
					TraceRt.ViewExit();
					goto IL_01b8;
				}
				case 4:
				{
					int messageGroupID = node.messageGroupID;
					DirectoryFriend directory = chatItemData.directory;
					if (directory == null)
					{
						directoryFriend = directory;
						num3 = messageGroupID;
						num = 3;
					}
					else
					{
						directoryFriend = directory;
						num3 = messageGroupID;
						num = 6;
					}
					break;
				}
				case 1:
					systemMessageData = PhoneMessageConditionBridge.ParseContentByMessageGroupId<SystemMessageData>((num7), (num6));
					if (systemMessageData != null)
					{
						num = 0;
						break;
					}
					goto IL_008c;
				case 6:
					num2 = num3;
					num4 = directoryFriend.DirectoryId;
					goto IL_018f;
				case 0:
					num5 = ((SystemMessageData)(systemMessageData)).SystemMessageID;
					goto IL_008c;
				case 3:
					num2 = num3;
					num4 = 0;
					goto IL_018f;
				case 9:
					{
						chatItemData2.PhoneMsg = phoneMsg;
						return;
					}
					IL_018f:
					num6 = num4;
					num7 = num2;
					num = 1;
					break;
					IL_008c:
					num = 8;
					break;
					IL_01b8:
					phoneMsg = phoneTxt;
					chatItemData2 = chatItemData3;
					num = 9;
					break;
				}
			}
		}
	}
}
