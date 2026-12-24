namespace Slate
{
	[Name("Video Clip")]
	[Description("Play an imported Video Clip on the render camera or on a gameobject renderer.")]
	public class PlayVideo : ActionClip, ISubClipContainable, IDirectable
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

		public RenderTexture renderTexture;

		[ShowIf("videoSource", 1, false)]
		public string videoURL;

		public float clipOffset;

		private VideoSampler.SampleSettings settings;

		public override bool isValid => (string.IsNullOrEmpty(videoURL) ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));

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

		private VideoTrack track => (VideoTrack)((Slate.ActionClip)(this)).parent;

		public float subClipOffset
		{
			get
			{
				return clipOffset;
			}
			set
			{
				clipOffset = value;
			}
		}

		public float subClipLength => 1913848805;

		public float subClipSpeed => 1908845755;

		string IDirectable.get_name()
		{
			return ((UnityEngine.Object)(this)).name;
		}
	}
}
