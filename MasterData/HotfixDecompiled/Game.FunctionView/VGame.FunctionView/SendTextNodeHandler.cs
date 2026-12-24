namespace VGame.FunctionView
{
	public class SendTextNodeHandler : SendPhoneMsgNodeHandler<SendTextNode>
	{
		protected override void OnFillSendChatData(SendTextNode node, ChatItemData chatItemData)
		{
			int num = 4;
			ChatItemData chatItemData2 = default;
			int num3 = default;
			DirectoryFriend directoryFriend = default;
			TextMessageData textMessageData = default;
			int num5 = default;
			int num6 = default;
			ChatItemData chatItemData4 = default;
			PhoneTxt phoneMsg = default;
			while (true)
			{
				ChatItemData chatItemData3;
				PhoneTxt phoneTxt;
				int num2;
				int num4;
				switch (num)
				{
				case 3:
				{
					chatItemData3 = chatItemData2;
					string text = Lang.GetPhoneText((node.phoneTextID), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					TraceRt.ViewEnter((108058535));
					phoneTxt = (PhoneTxt)(string)(text);
					TraceRt.ViewExit();
					goto IL_0203;
				}
				case 1:
					num2 = num3;
					num4 = directoryFriend.DirectoryId;
					goto IL_01da;
				case 2:
					textMessageData = PhoneMessageConditionBridge.ParseContentByMessageGroupId<TextMessageData>((num5), (num6));
					if (textMessageData != null)
					{
						num = 0;
						break;
					}
					return;
				case 5:
				{
					chatItemData3 = chatItemData2;
					int phoneTextID = node.phoneTextID;
					TraceRt.ViewEnter((ExprUtility.Multiply((1535622159), (-771494220))));
					phoneTxt = (PhoneTxt)(phoneTextID);
					TraceRt.ViewExit();
					goto IL_0203;
				}
				case 7:
					chatItemData4.PhoneMsg = phoneMsg;
					return;
				case 0:
				{
					string text2 = ((TextMessageData)(textMessageData)).Content;
					TraceRt.ViewEnter((67454946));
					PhoneTxt phoneMsg2 = (PhoneTxt)(string)(text2);
					TraceRt.ViewExit();
					chatItemData.PhoneMsg = phoneMsg2;
					return;
				}
				case 9:
				{
					int phoneTextID2 = node.phoneTextID;
					DirectoryFriend directory = chatItemData.directory;
					if (directory == null)
					{
						directoryFriend = directory;
						num3 = phoneTextID2;
						num = 8;
					}
					else
					{
						directoryFriend = directory;
						num3 = phoneTextID2;
						num = 1;
					}
					break;
				}
				default:
					chatItemData.ItemType = (ChatItemType)(0);
					num = (node.useMessageGroup ? 9 : 6);
					break;
				case 6:
					if (!Lang.IsPhoneTextPureString((node.phoneTextID), (((byte)(0))) != 0))
					{
						chatItemData2 = chatItemData;
						num = 3;
					}
					else
					{
						chatItemData2 = chatItemData;
						num = 5;
					}
					break;
				case 8:
					{
						num2 = num3;
						num4 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_01da;
					}
					IL_0203:
					phoneMsg = phoneTxt;
					chatItemData4 = chatItemData3;
					num = 7;
					break;
					IL_01da:
					num6 = num4;
					num5 = num2;
					num = 2;
					break;
				}
			}
		}
	}
}
