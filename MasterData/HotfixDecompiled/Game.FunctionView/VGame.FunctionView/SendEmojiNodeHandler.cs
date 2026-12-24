namespace VGame.FunctionView
{
	public class SendEmojiNodeHandler : SendPhoneMsgNodeHandler<SendEmojiNode>
	{
		protected override void OnFillSendChatData(SendEmojiNode node, ChatItemData chatItemData)
		{
			int num = 6;
			int num3 = default;
			EmojiMessageData emojiMessageData = default;
			int num5 = default;
			int num6 = default;
			DirectoryFriend directoryFriend = default;
			while (true)
			{
				int num2;
				int num4;
				switch (num)
				{
				case 4:
					num2 = num3;
					num4 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00ef;
				case 5:
					emojiMessageData = PhoneMessageConditionBridge.ParseContentByMessageGroupId<EmojiMessageData>((num5), (num6));
					if (emojiMessageData != null)
					{
						num = 0;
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
						num = 4;
					}
					else
					{
						directoryFriend = directory;
						num3 = messageGroupID;
						num = 1;
					}
					break;
				}
				case 2:
					chatItemData.EmojiId = node.emojiID;
					return;
				case 1:
					num2 = num3;
					num4 = directoryFriend.DirectoryId;
					goto IL_00ef;
				default:
					chatItemData.ItemType = (ChatItemType)2;
					num = (node.useMessageGroup ? 3 : 2);
					break;
				case 0:
					{
						chatItemData.EmojiId = ((EmojiMessageData)(emojiMessageData)).EmojiID;
						return;
					}
					IL_00ef:
					num6 = num4;
					num5 = num2;
					num = 5;
					break;
				}
			}
		}
	}
}
