namespace VGame.ModelView
{
	public class BattleVoiceControlComponent : Entity, IAwake, IDestroy, IUpdate
	{
		public Dictionary<int, Dictionary<int, List<VVoiceBattleData>>> CharacterVVoiceBattleDataDic;

		public LinkedList<VVoiceBattleData> VoiceQueue = new LinkedList<VVoiceBattleData>();

		public long LastPlayTime;

		public int GlobalCooldown = 1000;

		public int CurrentVoiceCooldown;

		public int MaxQueueSize = 10;

		public long QueueLockTime;
	}
}
