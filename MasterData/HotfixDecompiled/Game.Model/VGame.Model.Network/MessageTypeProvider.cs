namespace VGame.Model.Network
{
	public class MessageTypeProvider : Dictionary<uint, Type>
	{
		public void RegisterCmdType(uint cmdId, Type type)
		{
			base[cmdId] = type;
		}

		public Type GetTypeFromCmd(uint cmdId)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (ContainsKey(cmdId))
					{
						break;
					}
					return null;
				case 0:
					return base[cmdId];
				}
				num = 0;
			}
		}

		public void RemoveCmdType(uint cmdId)
		{
			Remove(cmdId);
		}
	}
}
