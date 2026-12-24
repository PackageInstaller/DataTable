namespace VGame.Battle.Model
{
	public class BattleRecordComponent : Entity, IAwake, IDestroy, IFixedUpdate
	{
		internal BattlePlayerComponent battlePlayerComp;

		public bool _isOver;

		public HashSet<int> playerSet = new HashSet<int>();

		public int _battleEndFrame;

		public int _battleLimitFrame;

		public bool m_RoundEnd;

		public bool m_BattleEnd;

		public bool m_blankFrameTick;

		public bool m_useMNA;

		public long m_battleEndTicks;

		public ulong m_reportHash;

		public OverNtfType m_waitOverNtfFlag;

		public bool m_showBattleEndTips;

		public int m_lastStatReportFrame;

		public int[] m_statisticsarr = new int[4];

		public int[] m_playerScores = new int[4];

		public int[] m_arrPingDelay = new int[4];

		public DungeonRecord dungeonRecord;

		internal BattleRecordFrameSource FrameSource;

		public bool ExternalPauseNotified;

		internal BattlePlayerComponent BattlePlayerComp => battlePlayerComp;

		public bool Running { get; set; }

		internal int LastRecordedFrame => dungeonRecord.currentFrame;

		public bool IsOver => _isOver;

		public HashSet<int> PlayerSet => playerSet;

		internal bool StartsAtFormalBattle { get; set; }

		internal BattleWorkerSession WorkerSession { get; set; }

		internal BattleRecordWorkerState WorkerState { get; set; }

		public bool IsReplaySessionAttached
		{
			get
			{
				int num = 0;
				BattleWorkerSession battleWorkerSession = default;
				while (true)
				{
					switch (num)
					{
					case 1:
						return (byte)(0) != 0;
					case 2:
						return ((BattleWorkerSession)(battleWorkerSession)).Attached;
					}
					BattleWorkerSession battleWorkerSession2 = ((BattleRecordComponent)(this)).WorkerSession;
					if (battleWorkerSession2 == null)
					{
						battleWorkerSession = battleWorkerSession2;
						num = 1;
					}
					else
					{
						battleWorkerSession = battleWorkerSession2;
						num = 2;
					}
				}
			}
		}

		public bool ExternalPaused => BattleWorldView.IsExternallyPaused((BattleExecutionContext)(((BattlePlayerComponent)(battlePlayerComp)).Context));

		internal bool ExternalPauseCamera { get; set; }
	}
}
