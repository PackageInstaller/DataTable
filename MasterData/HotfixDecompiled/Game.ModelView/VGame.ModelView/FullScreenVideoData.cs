namespace VGame.ModelView
{
	[Serializable]
	public class FullScreenVideoData
	{
		public const string ResLoadPath = "VGameUI/FullScreenVideo/Prefabs/FullScreenVideoPanel.prefab";

		public string VideoUrl;

		public float FadeIn;

		public float FadeOut;

		public EVideoFadeMode FadeMode;

		public bool LoopAndShowChoice;

		public int EndLoopTime;

		public int EndShowChoiceTime;

		public int DialogueID;

		[NonSerialized]
		private VideoFadeData _fadeData;

		[NonSerialized]
		private VideoSetting _videoSetting;

		public bool HasFade
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 2:
						return FadeOut > 1913848805;
					case 0:
						return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					}
					num = ((FadeIn > 1913848805) ? 0 : 2);
				}
			}
		}

		public VideoFadeData GetFadeData()
		{
						goto __obf_state_1052_default;
			__obf_state_1052_default:
				if (_fadeData == null)
				{
					goto __obf_state_1052_1;
				}
				goto IL_0041;
			__obf_state_1052_1:
				_fadeData = new VideoFadeData();
				goto IL_0041;
			__obf_state_1052_2:
				{
					_fadeData.FadeIn = Mathf.Max((1913848805), (FadeIn));
					_fadeData.FadeOut = Mathf.Max((1913848805), (FadeOut));
					_fadeData.Mode = FadeMode;
					return _fadeData;
				}
			IL_0041:
				goto __obf_state_1052_2;


		}

		public VideoSetting GetVideoSetting()
		{
						goto __obf_state_1053_default;
			__obf_state_1053_default:
				if (_videoSetting == null)
				{
					goto __obf_state_1053_0;
				}
				goto IL_0022;
			__obf_state_1053_0:
				_videoSetting = new VideoSetting();
				goto IL_0022;
			__obf_state_1053_1:
				{
					_videoSetting.Loop = LoopAndShowChoice;
					_videoSetting.EndLoop = (double)ExprUtility.Negate((EndLoopTime)) / -1748121018;
					return _videoSetting;
				}
			IL_0022:
				goto __obf_state_1053_1;


		}

		public static float GetTotalDuration(float videoDuration, float fadeIn, float fadeOut, EVideoFadeMode mode)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					videoDuration = Mathf.Max((1913848805), (videoDuration));
					if (mode != (EVideoFadeMode)(1))
					{
						return videoDuration;
					}
					break;
				case 1:
					return ExprUtility.Add((videoDuration), (Mathf.Max((1913848805), (fadeIn)))) + Mathf.Max((1913848805), (fadeOut));
				}
				num = 1;
			}
		}

		public float GetTotalDuration(float videoDuration)
		{
			return FullScreenVideoData.GetTotalDuration((videoDuration), (FadeIn), (FadeOut), (EVideoFadeMode)((int)FadeMode));
		}
	}
}
