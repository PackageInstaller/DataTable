namespace VGame.Battle.Model
{
	public class LocalBattleComponent : Entity, IAwake, IDestroy
	{
		internal BattlePlayerComponent battlePlayerComp;

		public bool _isOver;

		public ulong _lashSyncErrHash;

		public ulong _lastSyncHash;

		public ulong _battleEndErrHash;

		public ulong _paramHash;

		public ulong _serVkeyHash;

		public int m_ping_frames;

		public long m_lastPingTicks;

		public int m_story_started;

		public int m_check_num;

		public bool m_netTipsShow;

		public int m_framewait;

		public short m_client_buffered;

		public bool m_RoundEnd;

		public bool m_BattleEnd;

		public bool m_stopRecv;

		public bool m_blankFrameTick;

		public bool m_safeStop;

		public bool m_enableLocalPerform;

		public bool m_useMNA;

		public long m_battleEndTicks;

		public ulong m_reportHash;

		public OverNtfType m_waitOverNtfFlag;

		public bool m_showBattleEndTips;

		public int m_lastStatReportFrame;

		public int[] m_statisticsarr = new int[ExprUtility.Add((2018297415), (-2018297411))];

		public int[] m_playerScores = new int[4];

		public int[] m_arrPingDelay = new int[4];

		public SingleFrameFactory m_framefactory = new SingleFrameFactory();

		public List<SyncFrame> _cachedFrames = new List<SyncFrame>();

		public List<SyncFrame> _tempFrames = new List<SyncFrame>();

		public int Randomparam;

		public ETTask _tcs;

		internal bool LogicStarted;

		public bool PreBattleInitialized;

		internal int LastRecordSaveFrame;

		internal bool RecordClosed;

		internal bool RecordSavePending;

		public bool ExternalPauseNotified;

		public bool HoldLiveAfterCatchUp;

		public bool simulating;

		public long CatchUpStartStamp;

		public int CatchUpStartFrame;

		public long CatchUpLogicStamp;

		public int CatchUpRounds;

		internal BattleRecordFrameSource CatchUpInputs { get; set; }

		internal BattlePlayerComponent BattlePlayerComp => battlePlayerComp;

		public BattleStateComponent BattleStateComp => ((BattlePlayerComponent)(battlePlayerComp)).BattleStateComp;

		public bool Running { get; set; }

		public bool IsOver => _isOver;

		internal BattleWorkerSession WorkerSession { get; set; }

		internal LocalBattleWorkerState WorkerState { get; set; }

		public bool netTipsShow
		{
			get
			{
				return m_netTipsShow;
			}
			set
			{
				int num = 3;
				EventSystem eventSystem4 = default;
				Scene scene5 = default;
				ref Evt_LockstepNetworkTips reference3 = default;
				int show = default;
				Evt_LockstepNetworkTips evt_LockstepNetworkTips = default;
				EventSystem eventSystem2 = default;
				Scene scene3 = default;
				ref Evt_LockstepNetworkTips reference = default;
				Scene scene2 = default;
				while (true)
				{
					EventSystem eventSystem3;
					Scene scene4;
					ref Evt_LockstepNetworkTips reference2;
					int num2;
					switch (num)
					{
					case 5:
					{
						EventSystem eventSystem5 = eventSystem4;
						Scene scene6 = scene5;
						reference3.Show = (byte)show != 0;
						((EventSystem)(eventSystem5)).Publish((Scene)(scene6), (evt_LockstepNetworkTips));
						return;
					}
					case 1:
						eventSystem3 = eventSystem2;
						scene4 = scene3;
						reference2 = ref reference;
						num2 = 0;
						goto IL_00f3;
					case 0:
						eventSystem3 = eventSystem2;
						scene4 = scene3;
						reference2 = ref reference;
						num2 = (((LocalBattleComponent)(this)).Running ? 1 : 0);
						goto IL_00f3;
					default:
						if (m_netTipsShow == value)
						{
							return;
						}
						num = 4;
						break;
					case 4:
						m_netTipsShow = value;
						scene2 = ((Entity)(this)).Domain as Scene;
						if (scene2 != null)
						{
							num = 2;
							break;
						}
						return;
					case 2:
						{
							EventSystem eventSystem = Singleton<EventSystem>.Instance;
							Scene scene = scene2;
							evt_LockstepNetworkTips = default;
							if (m_netTipsShow)
							{
								reference = ref evt_LockstepNetworkTips;
								scene3 = scene;
								eventSystem2 = eventSystem;
								num = 0;
							}
							else
							{
								reference = ref evt_LockstepNetworkTips;
								scene3 = scene;
								eventSystem2 = eventSystem;
								num = 1;
							}
							break;
						}
						IL_00f3:
						show = num2;
						reference3 = ref reference2;
						scene5 = scene4;
						eventSystem4 = eventSystem3;
						num = 5;
						break;
					}
				}
			}
		}

		public bool ExternalPaused => BattleWorldView.IsExternallyPaused((BattleExecutionContext)(((BattlePlayerComponent)(battlePlayerComp)).Context));

		public bool Simulating => simulating;

		public bool SimulateFinish { get; set; }

		public int ReceiveFSP(out List<SyncFrame> listFrames)
		{
			_tempFrames.Clear();
			_tempFrames.AddRange(_cachedFrames);
			_cachedFrames.Clear();
			listFrames = _tempFrames;
			return listFrames.Count;
		}
	}
}
