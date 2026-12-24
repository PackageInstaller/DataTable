namespace VGame.Battle.Model
{
	public class LockStepComponent : Entity, IAwake<IBattleLockstepConnection>, IDestroy
	{
		public BattleStateComponent battleStateComp;

		public IBattleLockstepConnection Connection;

		public bool DriverBound;

		internal int LastMainFixedFrame;

		public bool _isOver;

		public int _battleEndFrame;

		public ulong _lashSyncErrHash;

		public ulong _battleEndErrHash;

		public ulong _serVkeyHash;

		public int m_ping_frames;

		public long m_lastPingTicks;

		public int m_check_num;

		public bool m_netTipsShow;

		public int m_framewait;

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

		public int[] m_statisticsarr = new int[4];

		public int[] m_playerScores = new int[4];

		public int[] m_arrPingDelay = new int[4];

		public int Randomparam;

		public SingleFrameFactory framefactory = new SingleFrameFactory();

		public List<(short vkey, int[] args)> pendingLocalVKeys = new List<(short, int[])>();

		public bool m_workerEndSent;

		public Scene BattleScene => (Scene)((Entity)(this)).Parent;

		public bool Running { get; set; }

		public bool IsOver => _isOver;

		public bool netTipsShow
		{
			get
			{
				return m_netTipsShow;
			}
			set
			{
				int num = 4;
				EventSystem eventSystem2 = default;
				Scene scene3 = default;
				ref Evt_LockstepNetworkTips reference2 = default;
				Scene scene = default;
				Evt_LockstepNetworkTips evt_LockstepNetworkTips = default;
				EventSystem eventSystem4 = default;
				Scene scene5 = default;
				ref Evt_LockstepNetworkTips reference3 = default;
				int show = default;
				while (true)
				{
					EventSystem eventSystem;
					Scene scene2;
					ref Evt_LockstepNetworkTips reference;
					int num2;
					switch (num)
					{
					case 2:
						eventSystem = eventSystem2;
						scene2 = scene3;
						reference = ref reference2;
						num2 = (((LockStepComponent)(this)).Running ? 1 : 0);
						goto IL_00f3;
					case 0:
					{
						EventSystem eventSystem5 = Singleton<EventSystem>.Instance;
						Scene scene6 = scene;
						evt_LockstepNetworkTips = default;
						if (m_netTipsShow)
						{
							reference2 = ref evt_LockstepNetworkTips;
							scene3 = scene6;
							eventSystem2 = eventSystem5;
							num = 2;
						}
						else
						{
							reference2 = ref evt_LockstepNetworkTips;
							scene3 = scene6;
							eventSystem2 = eventSystem5;
							num = 3;
						}
						break;
					}
					default:
						if (m_netTipsShow != value)
						{
							num = 1;
							break;
						}
						return;
					case 3:
						eventSystem = eventSystem2;
						scene2 = scene3;
						reference = ref reference2;
						num2 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_00f3;
					case 5:
					{
						EventSystem eventSystem3 = eventSystem4;
						Scene scene4 = scene5;
						reference3.Show = (byte)show != 0;
						((EventSystem)(eventSystem3)).Publish((Scene)(scene4), (evt_LockstepNetworkTips));
						return;
					}
					case 1:
						{
							m_netTipsShow = value;
							scene = ((Entity)(this)).Domain as Scene;
							if (scene != null)
							{
								num = 0;
								break;
							}
							return;
						}
						IL_00f3:
						show = num2;
						reference3 = ref reference;
						scene5 = scene2;
						eventSystem4 = eventSystem;
						num = 5;
						break;
					}
				}
			}
		}

		internal BattleWorkerSession WorkerSession { get; set; }

		internal PvpWorkerState WorkerState { get; set; }
	}
}
