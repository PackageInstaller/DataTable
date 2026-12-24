namespace VGame.Model.Network
{
	public class Reconnector : Entity, IAwake
	{
		public GCloudConnection _conn;

		public Action<int> _callBack;

		public int _retrytimes;

		public int _maxretrytimes = 3;

		public bool _isWaiting;

		public float _waitingtime;

		public bool _showTip = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;

		public int _endReconnCode;

		public float _reconnStartTime;

		public bool _IgMSDKLogin;

		public string _connName = "";

		public const float RESUME_RECONNECT_DELAY = 0.8f;

		public bool _isAppPaused;

		public bool _pausedWhileReconnecting;

		public float _resumeDelayUntil;

		public IReconnectorFeedback Feedback { get; set; }

		public bool IgMSDKLogin
		{
			get
			{
				return _IgMSDKLogin;
			}
			set
			{
				_IgMSDKLogin = value;
			}
		}

		public int MaxRetryTimes
		{
			get
			{
				return _maxretrytimes;
			}
			set
			{
				_maxretrytimes = value;
			}
		}
	}
}
