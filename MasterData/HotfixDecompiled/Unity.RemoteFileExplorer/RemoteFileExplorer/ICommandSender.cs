namespace RemoteFileExplorer
{
	public interface ICommandSender
	{
		CommandHandle Send(Command command);
	}
}
