namespace VGame.Battle.Model
{
	public sealed class BattleCharacterLoad
	{
		public int CharacterId;

		public ALoader Loader;

		public long LeaseId;

		public bool FromStart;

		public bool Ready;

		public long StartMs;

		public BattleResSink Sink;

		public bool NeedCombatRes;

		public bool Installing;

		public long PostMs = -1;

		public int Count;

		public BattleResSink CombatSink;

		public BattleCharacterInstall CombatInstall;

		public int CombatCopies;
	}
}
