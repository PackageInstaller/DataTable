namespace Slate.ActionClips
{
	[Category("Control")]
	[Description("Will transit the given audio mixer to the given snapshot")]
	public class TransitAudioMixerSnapshot : DirectorActionClip
	{
		[SerializeField]
		[HideInInspector]
		private float _length = 1908845755;

		public AudioMixer audioMixer;

		public string snapshotName;

		private AudioMixerSnapshot snapshot;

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

		public override float blendIn => ((Slate.ActionClip)(this)).length;

		public override bool isValid => (UnityEngine.Object)(audioMixer) != (UnityEngine.Object)(null);

		protected override void OnReverseEnter()
		{
			((TransitAudioMixerSnapshot)(this)).Do();
		}

		protected override void OnEnter()
		{
			((TransitAudioMixerSnapshot)(this)).Do();
		}

		private void Do()
		{
			int num = 0;
			AudioMixerSnapshot audioMixerSnapshot = default;
			while (true)
			{
				switch (num)
				{
				default:
					audioMixerSnapshot = ((AudioMixer)(audioMixer)).FindSnapshot((string)(snapshotName));
					if ((UnityEngine.Object)(audioMixerSnapshot) != (UnityEngine.Object)(null))
					{
						break;
					}
					return;
				case 1:
					((AudioMixerSnapshot)(audioMixerSnapshot)).TransitionTo((((Slate.ActionClip)(this)).length));
					return;
				}
				num = 1;
			}
		}
	}
}
