namespace VGame.Function.Network
{
	public static class MessageQueueSystem
	{
		public static void AddMessage(this MessageQueue self, uint cmdId, uint serial, object message)
		{
			int num = 1;
			UnroutedMessage unroutedMessage = default;
			while (true)
			{
				switch (num)
				{
				case 0:
				{
					int index = ExprUtility.Subtract((self._msgSize), (1));
					unroutedMessage = self._messages[index];
					goto IL_009f;
				}
				default:
					self._msgSize += 1;
					unroutedMessage = null;
					num = ((self._messages.Count >= self._msgSize) ? 0 : 3);
					break;
				case 3:
					self._messages.Add(unroutedMessage = new UnroutedMessage());
					goto IL_009f;
				case 2:
					{
						unroutedMessage.cmdId = cmdId;
						unroutedMessage.serial = serial;
						unroutedMessage.message = message;
						return;
					}
					IL_009f:
					num = 2;
					break;
				}
			}
		}

		public static void Distribute(this MessageQueue self)
		{
			int num = 0;
			UnroutedMessage unroutedMessage = default;
			object message = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					self._msgIndex = 0;
					self._msgSize = ExprUtility.Multiply((-1691519837), (0));
					return;
				case 4:
					((MessageRouter)(self._msgRouter)).Route((unroutedMessage.cmdId), (unroutedMessage.serial), (message));
					goto IL_00e9;
				default:
					if (self._msgSize > self._msgIndex)
					{
						goto IL_00e9;
					}
					return;
				case 2:
					unroutedMessage = self._messages[self._msgIndex];
					self._msgIndex += 1;
					message = unroutedMessage.message;
					unroutedMessage.message = null;
					if (self._msgRouter != null)
					{
						num = 4;
						break;
					}
					goto IL_00e9;
				case 1:
					{
						num = ((self._msgSize > self._msgIndex) ? 2 : 3);
						break;
					}
					IL_00e9:
					num = 1;
					break;
				}
			}
		}
	}
}
