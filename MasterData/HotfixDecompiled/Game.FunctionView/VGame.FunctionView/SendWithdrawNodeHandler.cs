namespace VGame.FunctionView
{
	public class SendWithdrawNodeHandler : SendPhoneMsgNodeHandler<SendWithdrawNode>
	{
		protected override void OnFillSendChatData(SendWithdrawNode node, ChatItemData chatItemData)
		{
			switch (0)
			{
			}
			chatItemData.ItemType = (ChatItemType)5;
			List<ulong> list = new List<ulong>();
			List<string>.Enumerator enumerator = node.withdrawIDstrs.GetEnumerator();
			try
			{
				ulong result = default;
				while (true)
				{
					IL_0068:
					int num = 0;
					while (true)
					{
						switch (num)
						{
						case 0:
							if (!enumerator.MoveNext())
							{
								goto end_IL_003f;
							}
							num = 1;
							continue;
						case 2:
							list.Add(result);
							break;
						default:
							if (ulong.TryParse(enumerator.Current, out result))
							{
								num = 2;
								continue;
							}
							break;
						}
						goto IL_0068;
						continue;
						end_IL_003f:
						break;
					}
					break;
				}
			}
			finally
			{
				switch (0)
				{
				default:
					((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
					break;
				}
			}
			switch (0)
			{
			}
			chatItemData.WithdrawMsgIds = list.ToArray();
		}
	}
}
