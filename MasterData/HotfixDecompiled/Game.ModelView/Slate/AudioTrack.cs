namespace Slate
{
	[Name("Audio Track")]
	[Description("All audio clips played by this track will be send to the selected AudioMixer if any.")]
	[Icon(typeof(AudioClip))]
	public abstract class AudioTrack : CutsceneTrack
	{
		[SerializeField]
		protected AudioMixerGroup _outputMixer;

		[SerializeField]
		[Range(0f, 1f)]
		protected float _masterVolume = 1908845755;

		[SerializeField]
		[Range(-3f, 3f)]
		protected float _masterPitch = 1908845755;

		[SerializeField]
		[Range(-1f, 1f)]
		protected float _masterStereoPan;

		[SerializeField]
		[Range(0f, 1f)]
		protected float _masterSpatialBlend;

		[SerializeField]
		protected bool _ignoreTimeScale;

		[SerializeField]
		protected bool _bypassReverb;

		public override string info
		{
			get
			{
				int num = 3;
				object obj2 = default;
				object format = default;
				object arg = default;
				while (true)
				{
					object obj;
					string text;
					switch (num)
					{
					case 0:
						obj = obj2;
						text = ((UnityEngine.Object)(((AudioTrack)(this)).mixer)).name;
						goto IL_0077;
					case 1:
						obj = obj2;
						text = "NONE";
						goto IL_0077;
					case 2:
						{
							return string.Format((string)format, arg, _masterVolume.ToString("0.0"));
						}
						IL_0077:
						arg = text;
						format = obj;
						num = 2;
						continue;
					}
					if (!(UnityEngine.Object)(((AudioTrack)(this)).mixer) != (UnityEngine.Object)(null))
					{
						obj2 = "Mixer: {0} | Volume: {1}";
						num = 1;
					}
					else
					{
						obj2 = "Mixer: {0} | Volume: {1}";
						num = 0;
					}
				}
			}
		}

		public AudioSource source { get; private set; }

		public AudioSampler.SampleSettings sampleSettings { get; private set; }

		public AudioMixerGroup mixer => _outputMixer;

		public virtual bool useAudioSourceOnActor => (byte)(0) != 0;

		protected override void OnEnter()
		{
			((AudioTrack)(this)).Enable();
		}

		protected override void OnReverseEnter()
		{
			((AudioTrack)(this)).Enable();
		}

		protected override void OnUpdate(float time, float previousTime)
		{
						goto __obf_state_314_default;
			__obf_state_314_0:
				if ((UnityEngine.Object)(((AudioTrack)(this)).source) != (UnityEngine.Object)(null))
				{
					goto __obf_state_314_3;
				}
				return;
			__obf_state_314_2:
				((Transform)(((UnityEngine.Component)(((AudioTrack)(this)).source)).transform)).position = (((Transform)(((GameObject)(((CutsceneTrack)(this)).actor)).transform)).position);
				return;
			__obf_state_314_default:
				if (!((AudioTrack)(this)).useAudioSourceOnActor)
				{
					goto __obf_state_314_0;
				}
				return;
			__obf_state_314_3:
				if (!(((CutsceneTrack)(this)).parent is DirectorGroup))
				{
					goto __obf_state_314_2;
				}
				return;


		}

		protected override void OnExit()
		{
			((AudioTrack)(this)).Disable();
		}

		protected override void OnReverse()
		{
			((AudioTrack)(this)).Disable();
		}

		private void Enable()
		{
						goto __obf_state_315_default;
			__obf_state_315_4:
				((AudioTrack)(this)).source = (AudioSource)(AudioSampler.GetSourceForID((this)));
				goto IL_00a8;
			__obf_state_315_1:
				((AudioTrack)(this)).source = (AudioSource)(((GameObject)(((CutsceneTrack)(this)).actor)).GetComponent<AudioSource>());
				goto IL_008e;
			__obf_state_315_3:
				if ((UnityEngine.Object)(((AudioTrack)(this)).source) == (UnityEngine.Object)(null))
				{
					goto __obf_state_315_4;
				}
				goto IL_00a8;
			__obf_state_315_default:
				if (((AudioTrack)(this)).useAudioSourceOnActor)
				{
					goto __obf_state_315_1;
				}
				goto IL_008e;
			__obf_state_315_0:
				{
					((AudioTrack)(this)).SetAndApplySettings();
					return;
				}
			IL_00a8:
				goto __obf_state_315_0;
			IL_008e:
				goto __obf_state_315_3;


		}

		private void Disable()
		{
						goto __obf_state_316_default;
			__obf_state_316_default:
				if (!((AudioTrack)(this)).useAudioSourceOnActor)
				{
					goto __obf_state_316_2;
				}
				goto IL_0029;
			__obf_state_316_2:
				AudioSampler.ReleaseSourceForID((this));
				goto IL_0029;
			__obf_state_316_1:
				{
					((AudioTrack)(this)).source = (AudioSource)(null);
					return;
				}
			IL_0029:
				goto __obf_state_316_1;


		}

		private void SetAndApplySettings()
		{
						goto __obf_state_317_default;
			__obf_state_317_0:
				{
					((AudioSource)(((AudioTrack)(this)).source)).outputAudioMixerGroup = (AudioMixerGroup)(((AudioTrack)(this)).mixer);
					AudioSampler.SampleSettings sampleSettings = ((AudioTrack)(this)).sampleSettings;
					sampleSettings.volume = _masterVolume;
					sampleSettings.pitch = _masterPitch;
					sampleSettings.pan = _masterStereoPan;
					sampleSettings.spatialBlend = _masterSpatialBlend;
					sampleSettings.ignoreTimescale = _ignoreTimeScale;
					sampleSettings.bypassReverb = _bypassReverb;
					((AudioTrack)(this)).sampleSettings = (sampleSettings);
					return;
				}
			__obf_state_317_default:
				if ((UnityEngine.Object)(((AudioTrack)(this)).source) != (UnityEngine.Object)(null))
				{
					goto __obf_state_317_0;
				}
				return;


		}

		public void SetVolume(float volume)
		{
			_masterVolume = volume;
			((AudioTrack)(this)).SetAndApplySettings();
		}
	}
}
