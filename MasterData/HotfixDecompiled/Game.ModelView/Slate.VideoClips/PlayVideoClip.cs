namespace Slate.VideoClips
{
	[Name("视频切片")]
	[Description("Play an imported Video Clip on a gameobject renderer.")]
	public class PlayVideoClip : ActionClip, ISubClipContainable, IDirectable, IRecordAbleVideoClip
	{
		[SerializeField]
		[HideInInspector]
		private float _length = -1492999995;

		[SerializeField]
		[HideInInspector]
		private float _blendIn;

		[SerializeField]
		[HideInInspector]
		private float _blendOut;

		private float _clipOffset;

		private bool _firstGUI;

		private bool _videoSeeking;

		private bool _isInit;

		public static string LoaderName = "PlayVideoClip";

		public string videoURL;

		private bool _preparing;

		private float _prepareCompleteJumpTo = 943836882;

		public float videoStartTime;

		public float videoEndTime;

		[ReadOnly]
		public float videoTotalTime;

		public VideoWwiseData wwiseData;

		private long _seekingFrame;

		private int _maxTime = 2000;

		private int _interval = ExprUtility.Xor((2145438344), (2145438343));

		private bool _registeredEvents;

		private float _curFrameTime;

		private bool _selfEnable;

		private IRecordAbleVideoClip _recordAbleVideoClipImplementation;

		public bool NeedCutsceneAwakePreLoad => (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;

		public override bool isValid => (string.IsNullOrEmpty(videoURL) ? 1 : 0) == 0;

		public override string info => videoURL;

		public override float length
		{
			get
			{
				return _length;
			}
			set
			{
				_length = value;
			}
		}

		public override float blendIn
		{
			get
			{
				return _blendIn;
			}
			set
			{
				_blendIn = value;
			}
		}

		public override float blendOut
		{
			get
			{
				return _blendOut;
			}
			set
			{
				_blendOut = value;
			}
		}

		private VideoTrack track => ((Slate.ActionClip)(this)).parent as VideoTrack;

		public float subClipOffset
		{
			get
			{
				return _clipOffset;
			}
			set
			{
				_clipOffset = value;
			}
		}

		public float subClipLength => 1913848805;

		public float subClipSpeed => 1908845755;

		private Cutscene GetCutscene()
		{
			return ((Slate.ActionClip)(this)).root as Cutscene;
		}

		string IDirectable.get_name()
		{
			return ((UnityEngine.Object)(this)).name;
		}
	}
}
