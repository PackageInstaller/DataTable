namespace uLipSync
{
	[BurstCompile]
	[CreateAssetMenu(menuName = "uLipSync/Baked Data")]
	public class BakedData : ScriptableObject
	{
		public Profile profile;

		public AudioClip audioClip;

		[HideInInspector]
		public Profile bakedProfile;

		[HideInInspector]
		public AudioClip bakedAudioClip;

		public float duration;

		public List<BakedFrame> frames = new List<BakedFrame>();

		public static Color[] phonemeColors = new Color[7]
		{
			Color.red,
			Color.cyan,
			Color.yellow,
			Color.magenta,
			Color.green,
			Color.blue,
			Color.gray
		};

		public bool isValid
		{
			get
			{
				if (duration > 0f)
				{
					return frames.Count > 0;
				}
				return false;
			}
		}

		public bool isDataChanged
		{
			get
			{
				if (!(profile != bakedProfile))
				{
					return audioClip != bakedAudioClip;
				}
				return true;
			}
		}

		public BakedFrame GetFrame(float t)
		{
			if (frames == null || frames.Count == 0)
			{
				return BakedFrame.zero;
			}
			int count = frames[0].phonemes.Count;
			BakedFrame result = new BakedFrame
			{
				phonemes = new List<BakedPhonemeRatio>()
			};
			int num = (int)Mathf.Floor(t * 60f);
			int value = num + 1;
			num = Mathf.Clamp(num, 0, frames.Count - 1);
			value = Mathf.Clamp(value, 0, frames.Count - 1);
			BakedFrame bakedFrame = frames[num];
			BakedFrame bakedFrame2 = frames[value];
			bool flag = num == value;
			float t2 = t * 60f - (float)num;
			for (int i = 0; i < count; i++)
			{
				result.volume = (flag ? 0f : Mathf.Lerp(bakedFrame.volume, bakedFrame2.volume, t2));
				result.phonemes.Add(new BakedPhonemeRatio
				{
					phoneme = bakedFrame.phonemes[i].phoneme,
					ratio = Mathf.Lerp(bakedFrame.phonemes[i].ratio, bakedFrame2.phonemes[i].ratio, t2)
				});
			}
			return result;
		}

		public LipSyncInfo GetLipSyncInfo(float t)
		{
			return GetLipSyncInfo(GetFrame(t));
		}

		public static LipSyncInfo GetLipSyncInfo(BakedFrame frame)
		{
			LipSyncInfo result = new LipSyncInfo
			{
				phonemeRatios = new Dictionary<string, float>()
			};
			float num = 0f;
			foreach (BakedPhonemeRatio phoneme in frame.phonemes)
			{
				if (phoneme.ratio > num)
				{
					result.phoneme = phoneme.phoneme;
					num = phoneme.ratio;
				}
				if (result.phonemeRatios.ContainsKey(phoneme.phoneme))
				{
					result.phonemeRatios[phoneme.phoneme] += phoneme.ratio;
				}
				else
				{
					result.phonemeRatios.Add(phoneme.phoneme, phoneme.ratio);
				}
			}
			float num2 = -2.5f;
			float num3 = -1.5f;
			float num4 = Mathf.Log10(frame.volume);
			num4 = (num4 - num2) / (num3 - num2);
			num4 = Mathf.Clamp(num4, 0f, 1f);
			result.volume = num4;
			result.rawVolume = frame.volume;
			return result;
		}
	}
}
