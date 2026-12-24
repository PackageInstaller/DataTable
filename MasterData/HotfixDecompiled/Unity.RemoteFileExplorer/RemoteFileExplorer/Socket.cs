namespace RemoteFileExplorer
{
	public abstract class Socket : Session, ICommandSender
	{
		protected const int defaultBufferSize = 4194304;

		private Dictionary<uint, CommandHandle> m_HandleDict = new Dictionary<uint, CommandHandle>();

		public Action<Command> OnReceiveCommand;

		public CommandHandle Send(Command command)
		{
			Package package = Serializer.Serialize(command);
			base.Send(package);
			if (!m_HandleDict.ContainsKey(command.Seq))
			{
				m_HandleDict.Add(command.Seq, new CommandHandle());
			}
			m_HandleDict[command.Seq].Finished = false;
			return m_HandleDict[command.Seq];
		}

		public void OnReceive(Package package)
		{
			Command command = Serializer.Deserialize(package);
			if (OnReceiveCommand != null)
			{
				OnReceiveCommand(command);
			}
			uint ack = command.Ack;
			if (m_HandleDict.ContainsKey(ack))
			{
				m_HandleDict[ack].Finished = true;
				m_HandleDict[ack].Command = command;
				if (command.IsFinished)
				{
					m_HandleDict.Remove(ack);
				}
			}
		}

		public void Update()
		{
			if (m_ReceiveQueue != null && m_ReceiveQueue.Count > 0 && m_ReceiveQueue.TryDequeue(out var result))
			{
				OnReceive(result);
			}
		}
	}
}
