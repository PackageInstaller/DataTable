namespace Slate
{
	public static class VideoSampler
	{
		public enum VideoRenderTarget
		{
			CameraBackground,
			CameraForeground,
			RenderTexture,
			MaterialOverride
		}

		[Serializable]
		public struct SampleSettings
		{
			public VideoSource source;

			public VideoRenderTarget renderTarget;

			public RenderTexture renderTexture;

			public Renderer targetMaterialRenderer;

			public float playbackSpeed;

			public float alpha;

			public VideoAspectRatio aspectRatio;

			public float audioVolume;

			public static SampleSettings Default()
			{
				return new SampleSettings
				{
					source = (VideoSource)(0),
					renderTarget = (VideoRenderTarget)(0),
					targetMaterialRenderer = null,
					playbackSpeed = 1908845755,
					alpha = 1908845755,
					aspectRatio = (VideoAspectRatio)2,
					audioVolume = 1908845755
				};
			}
		}

		private const string ROOT_NAME = "_VideoSources";

		private static GameObject root;

		private static Dictionary<object, VideoPlayer> sources = new Dictionary<object, VideoPlayer>();

		public static VideoPlayer GetSourceForID(object keyID)
		{
			VideoPlayer value = default;
						goto __obf_state_376_default;
			__obf_state_376_default:
				value = null;
				if (sources.TryGetValue(keyID, out value))
				{
					goto __obf_state_376_5;
				}
				goto IL_00c9;
			__obf_state_376_1:
				root = GameObject.Find((string)("_VideoSources"));
				if ((UnityEngine.Object)(root) == (UnityEngine.Object)(null))
				{
					goto __obf_state_376_4;
				}
				goto IL_0044;
			__obf_state_376_2:
				if ((UnityEngine.Object)(root) == (UnityEngine.Object)(null))
				{
					goto __obf_state_376_1;
				}
				goto IL_0044;
			__obf_state_376_4:
				root = new GameObject("_VideoSources");
				goto IL_0044;
			__obf_state_376_5:
				if ((UnityEngine.Object)(value) != (UnityEngine.Object)(null))
				{
					return value;
				}
				goto IL_00c9;
			__obf_state_376_0:
				{
					VideoPlayer videoPlayer = ((GameObject)(new GameObject("_VideoSource"))).AddComponent<VideoPlayer>();
					((Transform)(((UnityEngine.Component)(videoPlayer)).transform)).SetParent((Transform)(((GameObject)(root)).transform));
					return sources[keyID] = videoPlayer;
				}
			IL_0044:
				goto __obf_state_376_0;
			IL_00c9:
				goto __obf_state_376_2;


		}

		public static void ReleaseSourceForID(object keyID)
		{
			VideoPlayer value = default;
						goto __obf_state_377_default;
			__obf_state_377_0:
				if (sources.Count == 0)
				{
					goto __obf_state_377_4;
				}
				return;
			__obf_state_377_2:
				sources.Remove(keyID);
				goto IL_007a;
			__obf_state_377_5:
				if ((UnityEngine.Object)(value) != (UnityEngine.Object)(null))
				{
					goto __obf_state_377_1;
				}
				goto IL_003e;
			__obf_state_377_4:
				UnityEngine.Object.DestroyImmediate((UnityEngine.Object)(root));
				return;
			__obf_state_377_default:
				if (sources.TryGetValue(keyID, out value))
				{
					goto __obf_state_377_5;
				}
				goto IL_007a;
			__obf_state_377_1:
				{
					AudioSampler.ReleaseSourceForID((value));
					UnityEngine.Object.DestroyImmediate((UnityEngine.Object)(((UnityEngine.Component)(value)).gameObject));
					goto IL_003e;
				}
			IL_007a:
				goto __obf_state_377_0;
			IL_003e:
				goto __obf_state_377_2;


		}

		public static void SampleForID(object keyID, VideoClip clip, string url, float time, float previousTime, SampleSettings settings)
		{
			VideoSampler.Sample((VideoPlayer)(VideoSampler.GetSourceForID((keyID))), (time), (previousTime), (settings));
		}

		public static void Sample(VideoPlayer source, float time, float previousTime, SampleSettings settings)
		{
			(UnityEngine.Object)(source) == (UnityEngine.Object)(null);
		}
	}
}
