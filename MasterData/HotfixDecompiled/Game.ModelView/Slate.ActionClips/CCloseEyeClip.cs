namespace Slate.ActionClips
{
	[Name("闭眼配置")]
	[Attachable(new System.Type[] { typeof(CCloseTrack) })]
	[Category("C类编辑器")]
	public class CCloseEyeClip : BaseDialogueActorActionClip<CCloseEyeClipParams>, ICutscenePreloadBlendShape
	{
		private GameObject performer;

		private EyeBlinkManager blinkManager;

		[SerializeField]
		[HideInInspector]
		private float _length = 1908845755;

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

		public override string info => 0 switch
		{
			_ => ((BaseDialogueActorActionClip<CCloseEyeClipParams>)(this)).GetCfg().closeEyeType switch
			{
				EyeOverwriteType.None => "无闭眼", 
				EyeOverwriteType.HalfClose => "半闭眼", 
				EyeOverwriteType.Custom => "自定义闭眼", 
				EyeOverwriteType.CompletelyClose => "全闭眼", 
				_ => "无闭眼", 
			}, 
		};

		protected override void OnCreate()
		{
			((Slate.ActionClip)(this)).OnCreate();
		}

		private void SetEnter()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
				{
					CCloseEyeClipParams cCloseEyeClipParams = ((BaseDialogueActorActionClip<CCloseEyeClipParams>)(this)).GetCfg();
					((EyeBlinkManager)(blinkManager)).BeginKeepCloseEyes((EyeOverwriteType)((int)cCloseEyeClipParams.closeEyeType), (cCloseEyeClipParams.eyesCloseBlendInTime), (cCloseEyeClipParams.eyesCloseBlendOutTime), (AnimationClip)(cCloseEyeClipParams.customCloseEyeAnim), (cCloseEyeClipParams.customCloseEyeAnimFrameTime), (this));
					return;
				}
				}
				performer = ((Slate.ActionClip)(this)).GetActor();
				blinkManager = ((GameObject)(performer)).GetComponent<EyeBlinkManager>();
				FaceClipPreloadUtil.EnsureFaceShapesLoadedSync((ICutscenePreloadBlendShape)(this));
				if ((UnityEngine.Object)(blinkManager) != (UnityEngine.Object)(null))
				{
					num = 0;
					continue;
				}
				return;
			}
		}

		private void ReleaseKeepCloseEyes()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					((EyeBlinkManager)(blinkManager)).EndKeepCloseEyes((this));
					return;
				}
				if ((UnityEngine.Object)(blinkManager) != (UnityEngine.Object)(null))
				{
					num = 0;
					continue;
				}
				return;
			}
		}

		protected override void OnEnter()
		{
			((Slate.ActionClip)(this)).OnEnter();
			((CCloseEyeClip)(this)).SetEnter();
		}

		protected override void OnReverseEnter()
		{
			((Slate.ActionClip)(this)).OnReverseEnter();
			((CCloseEyeClip)(this)).SetEnter();
		}

		protected override void OnExit()
		{
			((CCloseEyeClip)(this)).ReleaseKeepCloseEyes();
		}

		protected override void OnReverse()
		{
			((CCloseEyeClip)(this)).ReleaseKeepCloseEyes();
		}

		protected override void OnRootDisabled()
		{
			((CCloseEyeClip)(this)).ReleaseKeepCloseEyes();
		}

		protected override void OnRootDestroyed()
		{
			((CCloseEyeClip)(this)).ReleaseKeepCloseEyes();
		}

		public override void OnCutsceneStopped()
		{
			((CCloseEyeClip)(this)).ReleaseKeepCloseEyes();
		}

		public void GetBlendShapeDependencies(out ActorGroup outGroup, List<string> outNames)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					outGroup = FaceClipPreloadUtil.ResolveOwningActorGroup((Transform)(((UnityEngine.Component)(this)).transform));
					if (((BaseDialogueActorActionClip<CCloseEyeClipParams>)(this)).GetCfg().closeEyeType == (EyeOverwriteType)2)
					{
						break;
					}
					return;
				case 0:
					FaceClipPreloadUtil.AppendBlendShapesFromClip((AnimationClip)(((BaseDialogueActorActionClip<CCloseEyeClipParams>)(this)).GetCfg().customCloseEyeAnim), (List<string>)(outNames));
					return;
				}
				num = 0;
			}
		}
	}
}
