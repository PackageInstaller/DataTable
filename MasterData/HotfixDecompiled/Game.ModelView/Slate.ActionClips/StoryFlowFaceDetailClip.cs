namespace Slate.ActionClips
{
	[Name("StoryFlow 面部细节Clip")]
	[Description("配置角色面部细节表情包（贴花 / 面部材质 / 眼高光 / 面部特效）及其淡入淡出。")]
	[Category("StoryFlow 序列器")]
	[Attachable(new System.Type[] { typeof(StoryFlowFaceDetailTrack) })]
	public class StoryFlowFaceDetailClip : StoryFlowActorActionClipBase, IStoryFlowPolymorphicActorActionClip<StoryFlowFaceDetailClipParams>, ICutscenePreload
	{
		public StoryFlowActorPolymorphicConfig<StoryFlowFaceDetailClipParams> config = new StoryFlowActorPolymorphicConfig<StoryFlowFaceDetailClipParams>();

		public StoryFlowActorPolymorphicConfig<StoryFlowFaceDetailClipParams> polymorphicConfig
		{
			get
			{
				return config;
			}
			set
			{
				config = value;
			}
		}

		protected override bool supportsExplicitFadeRegion => (byte)(1) != 0;

		public override string info
		{
			get
			{
				int faceDetailId = default;
								goto __obf_state_675_default;
				__obf_state_675_0:
					{
						string text = StoryFlowSequencerConfigManager.GetFaceDetailDisplayName((faceDetailId));
						if (string.IsNullOrEmpty(text))
						{
							goto __obf_state_675_1;
						}
						return text;
					}
				__obf_state_675_default:
					faceDetailId = ((IStoryFlowPolymorphicActorActionClip<StoryFlowFaceDetailClipParams>)(this)).GetCfg().faceDetailId;
					if (faceDetailId <= 0)
					{
						return "未配置面部细节";
					}
					goto __obf_state_675_0;
				__obf_state_675_1:
					return StoryFlowSequencer.StoryFlowStringUtility.Format((string)("面部细节 {0}"), (faceDetailId));


			}
		}

		public override bool isValid
		{
			get
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 1:
						return ((IStoryFlowPolymorphicActorActionClip<StoryFlowFaceDetailClipParams>)(this)).GetCfg().faceDetailId > 0;
					case 2:
						return (byte)(0) != 0;
					}
					num = ((UnityEngine.Object)(((Slate.ActionClip)(this)).actor) != (UnityEngine.Object)(null) ? 1 : 2);
				}
			}
		}

		internal void SubmitFaceDetailState(StoryFlowCharacterRuntimeComponent runtime, object owner, StoryFlowFrameSourceId sourceId, float rootTime, float previousTime, float localTime)
		{
			int num = 5;
			ref StoryFlowFaceDetailSubmission reference3 = default;
			StoryFlowFrameSourceId storyFlowFrameSourceId2 = default;
			float num3 = default;
			float num5 = default;
			int faceDetailId = default;
			float weight = default;
			string assetKey = default;
			StoryFlowClipIdentity clipKey = default;
			StoryFlowFaceDetailSubmission storyFlowFaceDetailSubmission = default;
			ref StoryFlowFaceDetailSubmission reference = default;
			StoryFlowFrameSourceId sourceId2 = default;
			float rootTime2 = default;
			float previousRootTime = default;
			object displayName = default;
			while (true)
			{
				ref StoryFlowFaceDetailSubmission reference2;
				StoryFlowFrameSourceId storyFlowFrameSourceId;
				float num2;
				float num4;
				string text;
				switch (num)
				{
				case 3:
					if (!((Slate.ActionClip)(this)).isValid)
					{
						return;
					}
					num = 4;
					break;
				case 1:
					reference2 = ref reference3;
					storyFlowFrameSourceId = storyFlowFrameSourceId2;
					num2 = num3;
					num4 = num5;
					text = ((Slate.IDirectable)(((Slate.ActionClip)(this)).parent)).name;
					goto IL_012b;
				case 2:
					reference2 = ref reference3;
					storyFlowFrameSourceId = storyFlowFrameSourceId2;
					num2 = num3;
					num4 = num5;
					text = "FaceDetail";
					goto IL_012b;
				case 4:
					faceDetailId = ((IStoryFlowPolymorphicActorActionClip<StoryFlowFaceDetailClipParams>)(this)).GetCfg().faceDetailId;
					weight = ((StoryFlowActorActionClipBase)(this)).EvaluateFadeWeight((localTime));
					assetKey = StoryFlowSequencerConfigManager.GetFaceDetailAssetKey((faceDetailId));
					clipKey = StoryFlowSlateIdentityUtility.CreateClipIdentity((Slate.IDirector)(((Slate.ActionClip)(this)).root), (Slate.IDirectable)(((Slate.ActionClip)(this)).parent), (Slate.IDirectable)(this));
					if (((Slate.ActionClip)(this)).parent == null)
					{
						num5 = previousTime;
						num3 = rootTime;
						storyFlowFrameSourceId2 = sourceId;
						reference3 = ref storyFlowFaceDetailSubmission;
						num = 2;
					}
					else
					{
						num5 = previousTime;
						num3 = rootTime;
						storyFlowFrameSourceId2 = sourceId;
						reference3 = ref storyFlowFaceDetailSubmission;
						num = 1;
					}
					break;
				default:
					if (!(UnityEngine.Object)(runtime) == (UnityEngine.Object)(null))
					{
						num = 3;
						break;
					}
					return;
				case 0:
					{
						reference = new StoryFlowFaceDetailSubmission(sourceId2, rootTime2, previousRootTime, (string)displayName, clipKey, faceDetailId, assetKey, new StoryFlowFaceDetailParams(weight), (byte)(0) != 0);
						((StoryFlowCharacterRuntimeComponent)(runtime)).SubmitFaceDetail((storyFlowFaceDetailSubmission), (owner));
						return;
					}
					IL_012b:
					displayName = text;
					previousRootTime = num4;
					rootTime2 = num2;
					sourceId2 = storyFlowFrameSourceId;
					reference = ref reference2;
					num = 0;
					break;
				}
			}
		}

		public void GetDependencies(List<string> lstRes)
		{
			((StoryFlowActorPolymorphicConfig<StoryFlowFaceDetailClipParams>)(config)).CollectPreloadDependencies((Transform)(((UnityEngine.Component)(this)).transform), (List<string>)(lstRes), (Action<bool, StoryFlowFaceDetailClipParams>)((Action<bool, StoryFlowFaceDetailClipParams>)((bool isOwningActorLayer, StoryFlowFaceDetailClipParams parameters) =>
			{
				StoryFlowFaceDetailClip.AppendFaceDetailDependency((StoryFlowFaceDetailClipParams)(parameters), (List<string>)(lstRes));
			})));
		}

		private static void AppendFaceDetailDependency(StoryFlowFaceDetailClipParams parameters, List<string> lstRes)
		{
			int num = 0;
			string text = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (!lstRes.Contains(text))
					{
						num = 1;
						continue;
					}
					return;
				case 1:
					lstRes.Add(text);
					return;
				}
				text = StoryFlowSequencerConfigManager.GetFaceDetailAssetKey((parameters.faceDetailId));
				if (!string.IsNullOrEmpty(text))
				{
					num = 2;
					continue;
				}
				return;
			}
		}

		Transform IStoryFlowPolymorphicActorActionClip<StoryFlowFaceDetailClipParams>.get_transform()
		{
			return ((UnityEngine.Component)(this)).transform;
		}
	}
}
