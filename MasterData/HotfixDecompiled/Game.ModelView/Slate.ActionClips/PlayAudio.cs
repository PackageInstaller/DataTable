namespace Slate.ActionClips
{
	[Name("Audio Clip")]
	[Description("The audio clip will be send to the AudioMixer selected in it's track if any. You can trim or loop the audio by scaling the clip and you can optionaly show subtitles as well.")]
	[Attachable(new System.Type[]
	{
		typeof(ActorAudioTrack),
		typeof(DirectorAudioTrack)
	})]
	public class PlayAudio : ActionClip, ISubClipContainable, IDirectable
	{
		[SerializeField]
		[HideInInspector]
		private float _length = 1908845755;

		[SerializeField]
		[HideInInspector]
		private float _blendIn = 645235676;

		[SerializeField]
		[HideInInspector]
		private float _blendOut = 645235676;

		[Required]
		public AudioClip audioClip;

		public float clipOffset;

		[AnimatableParameter(0f, 1f)]
		public float volume = 1908845755;

		[AnimatableParameter(-3f, 3f)]
		public float pitch = 1908845755;

		[AnimatableParameter(-1f, 1f)]
		public float stereoPan;

		[Multiline(5)]
		public string subtitlesText;

		public Color subtitlesColor = Color.white;

		float ISubClipContainable.subClipOffset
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

		float ISubClipContainable.subClipLength
		{
			get
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					default:
						if (!(UnityEngine.Object)(audioClip) != (UnityEngine.Object)(null))
						{
							return 1913848805;
						}
						break;
					case 1:
						return ((AudioClip)(audioClip)).length;
					}
					num = 1;
				}
			}
		}

		float ISubClipContainable.subClipSpeed => 1908845755;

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

		public override bool isValid => (UnityEngine.Object)(audioClip) != (UnityEngine.Object)(null);

		public override string info
		{
			get
			{
				int num = 2;
				while (true)
				{
					switch (num)
					{
					case 0:
						return ((Slate.ActionClip)(this)).info;
					default:
						num = (((Slate.ActionClip)(this)).isValid ? 4 : 0);
						break;
					case 3:
						return $"<i>'{subtitlesText}'</i>";
					case 4:
						num = (string.IsNullOrEmpty(subtitlesText) ? 1 : 3);
						break;
					case 1:
						return ((UnityEngine.Object)(audioClip)).name;
					}
				}
			}
		}

		private AudioTrack track => (AudioTrack)((Slate.ActionClip)(this)).parent;

		private AudioSource source => ((AudioTrack)(((PlayAudio)(this)).track)).source;

		protected override void OnEnter()
		{
			((PlayAudio)(this)).Do();
		}

		protected override void OnReverseEnter()
		{
			((PlayAudio)(this)).Do();
		}

		protected override void OnExit()
		{
			((PlayAudio)(this)).Undo();
		}

		protected override void OnReverse()
		{
			((PlayAudio)(this)).Undo();
		}

		private void Do()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(((PlayAudio)(this)).source) != (UnityEngine.Object)(null))
					{
						break;
					}
					return;
				case 1:
					((AudioSource)(((PlayAudio)(this)).source)).clip = (AudioClip)(audioClip);
					return;
				}
				num = 1;
			}
		}

		protected override void OnUpdate(float time, float previousTime)
		{
			int num = 2;
			object obj = default;
			float num2 = default;
			object format = default;
			object arg = default;
			Color color = default;
			while (true)
			{
				object obj2;
				string text;
				switch (num)
				{
				case 1:
					obj2 = obj;
					text = ((UnityEngine.Object)(((Slate.ActionClip)(this)).actor)).name.Replace("(Clone)", "") + ": ";
					goto IL_01e0;
				case 0:
				{
					num2 = Slate.Easing.Ease((Slate.EaseType)(3), (1913848805), (1908845755), (((Slate.ActionClip)(this)).GetClipWeight((time))));
					AudioSampler.SampleSettings sampleSettings = ((AudioTrack)(((PlayAudio)(this)).track)).sampleSettings;
					ref float reference = ref sampleSettings.volume;
					reference = ExprUtility.Multiply((reference), (num2 * volume));
					ref float reference2 = ref sampleSettings.pitch;
					reference2 = ExprUtility.Multiply((reference2), (ExprUtility.Multiply((pitch), (((Slate.IDirector)(((Slate.ActionClip)(this)).root)).playbackSpeed))));
					sampleSettings.pan += stereoPan;
					AudioSampler.Sample((AudioSource)(((PlayAudio)(this)).source), (AudioClip)(audioClip), (time - clipOffset), (previousTime - clipOffset), (sampleSettings));
					if (!string.IsNullOrEmpty(subtitlesText))
					{
						num = 3;
						break;
					}
					return;
				}
				case 5:
					DirectorGUI.UpdateSubtitles((string)(string.Format((string)format, arg, subtitlesText)), (color));
					return;
				case 4:
					obj2 = obj;
					text = "";
					goto IL_01e0;
				case 3:
					color = subtitlesColor;
					color.a = num2;
					if (!(((Slate.ActionClip)(this)).parent is ActorAudioTrack))
					{
						obj = "{0}{1}";
						num = 4;
					}
					else
					{
						obj = "{0}{1}";
						num = 1;
					}
					break;
				default:
					{
						if ((UnityEngine.Object)(((PlayAudio)(this)).source) != (UnityEngine.Object)(null))
						{
							num = 0;
							break;
						}
						return;
					}
					IL_01e0:
					arg = text;
					format = obj2;
					num = 5;
					break;
				}
			}
		}

		private void Undo()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					((AudioSource)(((PlayAudio)(this)).source)).clip = (AudioClip)(null);
					return;
				}
				if ((UnityEngine.Object)(((PlayAudio)(this)).source) != (UnityEngine.Object)(null))
				{
					num = 0;
					continue;
				}
				return;
			}
		}

		string IDirectable.get_name()
		{
			return ((UnityEngine.Object)(this)).name;
		}
	}
}
