namespace VGame.Battle.Model
{
	public interface IVKeyHandler
	{
		void Handle(VKeyProcessorContext ctx, SyncFrame frame, SyncCmd cmd, TeamEntity team);
	}
}
