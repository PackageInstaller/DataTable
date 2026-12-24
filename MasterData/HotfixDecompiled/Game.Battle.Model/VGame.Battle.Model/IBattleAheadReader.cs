namespace VGame.Battle.Model
{
	public interface IBattleAheadReader
	{
		void ReadBatch(long tick);

		void Read(in PresentationCommand command, long tick);

		long FirstUnreadyTick(long presentTick);

		int UnreadyPathCount();

		string UnreadyPathAt(int index);

		void Replayed(long tick);
	}
}
