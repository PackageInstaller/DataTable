namespace Slate
{
	public static class AudioSampler
	{
		[Serializable]
		public struct SampleSettings
		{
			public float volume;

			public float pitch;

			public float pan;

			public float spatialBlend;

			public bool ignoreTimescale;

			public bool bypassReverb;

			public static SampleSettings Default()
			{
				return new SampleSettings
				{
					volume = 1908845755,
					pitch = 1908845755,
					pan = 1913848805,
					spatialBlend = 1913848805,
					ignoreTimescale = ((byte)(0) != 0),
					bypassReverb = ((byte)(0) != 0)
				};
			}
		}

		private const string ROOT_NAME = "_AudioSources";

		private static GameObject root;

		private static Dictionary<object, AudioSource> sources = new Dictionary<object, AudioSource>();

		public static AudioSource GetSourceForID(object keyID)
		{
			AudioSource value = default;
						goto __obf_state_361_default;
			__obf_state_361_2:
				if ((UnityEngine.Object)(value) != (UnityEngine.Object)(null))
				{
					return value;
				}
				goto IL_003e;
			__obf_state_361_3:
				root = new GameObject("_AudioSources");
				goto IL_004e;
			__obf_state_361_default:
				value = null;
				if (sources.TryGetValue(keyID, out value))
				{
					goto __obf_state_361_2;
				}
				goto IL_003e;
			__obf_state_361_5:
				if ((UnityEngine.Object)(root) == (UnityEngine.Object)(null))
				{
					goto __obf_state_361_4;
				}
				goto IL_004e;
			__obf_state_361_4:
				root = GameObject.Find((string)("_AudioSources"));
				if ((UnityEngine.Object)(root) == (UnityEngine.Object)(null))
				{
					goto __obf_state_361_3;
				}
				goto IL_004e;
			__obf_state_361_1:
				{
					AudioSource audioSource = ((GameObject)(new GameObject("_AudioSource"))).AddComponent<AudioSource>();
					((Transform)(((UnityEngine.Component)(audioSource)).transform)).SetParent((Transform)(((GameObject)(root)).transform));
					((AudioSource)(audioSource)).playOnAwake = (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0;
					return sources[keyID] = audioSource;
				}
			IL_004e:
				goto __obf_state_361_1;
			IL_003e:
				goto __obf_state_361_5;


		}

		public static void ReleaseSourceForID(object keyID)
		{
			int num = 0;
			AudioSource value = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (sources.Count == 0)
					{
						num = 4;
						continue;
					}
					return;
				case 3:
					sources.Remove(keyID);
					break;
				default:
					value = null;
					if (sources.TryGetValue(keyID, out value))
					{
						num = 1;
						continue;
					}
					break;
				case 1:
					if ((UnityEngine.Object)(value) != (UnityEngine.Object)(null))
					{
						num = 5;
						continue;
					}
					goto IL_0026;
				case 4:
					UnityEngine.Object.DestroyImmediate((UnityEngine.Object)(root));
					return;
				case 5:
					{
						UnityEngine.Object.DestroyImmediate((UnityEngine.Object)(((UnityEngine.Component)(value)).gameObject));
						goto IL_0026;
					}
					IL_0026:
					num = 3;
					continue;
				}
				num = 2;
			}
		}

		public static void SampleForID(object keyID, AudioClip clip, float time, float previousTime, float volume)
		{
			SampleSettings sampleSettings = AudioSampler.SampleSettings.Default();
			sampleSettings.volume = volume;
			AudioSampler.SampleForID((keyID), (AudioClip)(clip), (time), (previousTime), (sampleSettings));
		}

		public static void SampleForID(object keyID, AudioClip clip, float time, float previousTime, SampleSettings settings)
		{
			AudioSampler.Sample((AudioSource)(AudioSampler.GetSourceForID((keyID))), (AudioClip)(clip), (time), (previousTime), (settings));
		}

		public static void Sample(AudioSource source, AudioClip clip, float time, float previousTime, float volume)
		{
			SampleSettings sampleSettings = AudioSampler.SampleSettings.Default();
			sampleSettings.volume = volume;
			AudioSampler.Sample((AudioSource)(source), (AudioClip)(clip), (time), (previousTime), (sampleSettings));
		}

		public static void Sample(AudioSource source, AudioClip clip, float time, float previousTime, SampleSettings settings)
		{
			int num = 6;
			AudioSource audioSource2 = default;
			AudioSource audioSource3 = default;
			float num3 = default;
			while (true)
			{
				AudioSource audioSource;
				float num2;
				switch (num)
				{
				case 0:
					((AudioSource)(source)).clip = (AudioClip)(clip);
					((AudioSource)(source)).volume = (Mathf.Clamp((settings.volume), (1913848805), (1908845755)));
					if (!settings.ignoreTimescale)
					{
						audioSource2 = source;
						num = 10;
					}
					else
					{
						audioSource2 = source;
						num = 1;
					}
					break;
				case 3:
					((AudioSource)(source)).time = (time);
					return;
				case 8:
					if (!settings.ignoreTimescale)
					{
						num = 4;
						break;
					}
					return;
				case 7:
					((AudioSource)(audioSource3)).pitch = (Mathf.Clamp((num3), (-867741354), (-875652431)));
					((AudioSource)(source)).panStereo = (Mathf.Clamp((settings.pan), (943836882), (1908845755)));
					((AudioSource)(source)).bypassReverbZones = ((settings.bypassReverb ? ((byte)1) : ((byte)0))) != 0;
					time = Mathf.Repeat((time), (ExprUtility.Subtract((((AudioClip)(clip)).length), (269102542))));
					if (!((AudioSource)(source)).isPlaying)
					{
						num = 9;
						break;
					}
					goto IL_01d6;
				default:
					if ((UnityEngine.Object)(source) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 2;
					break;
				case 10:
					audioSource = audioSource2;
					num2 = settings.pitch * Time.timeScale;
					goto IL_0245;
				case 4:
					if (Mathf.Abs((((AudioSource)(source)).time - time)) > ExprUtility.Multiply((1657413863), (Time.timeScale)))
					{
						num = 3;
						break;
					}
					return;
				case 9:
					((AudioSource)(source)).time = (time);
					((AudioSource)(source)).Play();
					goto IL_01d6;
				case 5:
					((AudioSource)(source)).Stop();
					return;
				case 2:
					num = ((previousTime == time) ? 5 : 0);
					break;
				case 1:
					{
						audioSource = audioSource2;
						num2 = settings.pitch;
						goto IL_0245;
					}
					IL_01d6:
					num = 8;
					break;
					IL_0245:
					num3 = num2;
					audioSource3 = audioSource;
					num = 7;
					break;
				}
			}
		}
	}
}
