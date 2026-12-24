namespace VGame.FunctionView
{
	public class SendImageNodeHandler : SendPhoneMsgNodeHandler<SendImageNode>
	{
		protected override void OnFillSendChatData(SendImageNode node, ChatItemData chatItemData)
		{
			int num = 4;
			ImageMessageData imageMessageData = default;
			int result = default;
			DirectoryFriend directoryFriend = default;
			int num3 = default;
			int num6 = default;
			int num5 = default;
			while (true)
			{
				int num2;
				int num4;
				switch (num)
				{
				case 6:
					chatItemData.Img = SendImageNode.ResolveRuntimeImagePath((EImageSource)((int)node.imageSource), (string)(((ImageMessageData)(imageMessageData)).Image));
					goto IL_0083;
				case 8:
					if (int.TryParse(node.imagePath, out result))
					{
						num = 3;
						break;
					}
					goto IL_0083;
				case 3:
				{
					int num7 = result;
					DirectoryFriend directory = chatItemData.directory;
					if (directory == null)
					{
						directoryFriend = directory;
						num3 = num7;
						num = 5;
					}
					else
					{
						directoryFriend = directory;
						num3 = num7;
						num = 2;
					}
					break;
				}
				case 1:
					imageMessageData = PhoneMessageConditionBridge.ParseContentByMessageGroupId<ImageMessageData>((num6), (num5));
					if (imageMessageData != null)
					{
						num = 6;
						break;
					}
					goto IL_0083;
				case 5:
					num2 = num3;
					num4 = 0;
					goto IL_013f;
				case 0:
					chatItemData.Img = ((SendImageNode)(node)).ResolveRuntimeImagePath();
					goto IL_0083;
				case 2:
					num2 = num3;
					num4 = directoryFriend.DirectoryId;
					goto IL_013f;
				default:
					chatItemData.ItemType = (ChatItemType)ExprUtility.Xor((-2097817526), (-2097817525));
					num = (node.useMessageGroup ? 8 : 0);
					break;
				case 7:
					{
						chatItemData.canPreviewImg = node.canPreviewImg;
						return;
					}
					IL_0083:
					num = 7;
					break;
					IL_013f:
					num5 = num4;
					num6 = num2;
					num = 1;
					break;
				}
			}
		}
	}
}
