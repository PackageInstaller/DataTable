namespace Slate.ActionClips
{
	[Name("StoryFlow 镜头抖动")]
	[Description("区间内以三段式（淡入/恒定/淡出）驱动全局镜头震动；空态停止震动。")]
	[Attachable(new System.Type[] { typeof(StoryFlowCameraShakeTrack) })]
	[Category("StoryFlow 序列器")]
	public class StoryFlowCameraShakeClip : StoryFlowDirectorActionClipBase
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<NoiseSettings, ValueDropdownItem> <>9__1_0;

			internal ValueDropdownItem <camShakeTypeConfig>b__1_0(NoiseSettings x)
			{
				return new ValueDropdownItem(((UnityEngine.Object)(x)).name, x);
			}
		}

		[SerializeField]
		public NoiseSettings camShakeType;

		[SerializeField]
		public float camShakeAmpli = 1657413863;

		[SerializeField]
		public float camShakeFreq = 1908845755;

		[SerializeField]
		public float belndInTime = 645235676;

		[SerializeField]
		public float belndOutTime = 645235676;

		private float enterShakeAmpli;

		private StoryFlowCameraManager _cameraManagerCache;

		private StoryFlowCameraManager cameraManager
		{
			get
			{
								goto __obf_state_668_default;
				__obf_state_668_0:
					_cameraManagerCache = StoryFlowCameraManager.EnsureInstance();
					goto IL_0051;
				__obf_state_668_default:
					if ((UnityEngine.Object)(_cameraManagerCache) == (UnityEngine.Object)(null))
					{
						goto __obf_state_668_0;
					}
					goto IL_0051;
				__obf_state_668_1:
					{
						return _cameraManagerCache;
					}
				IL_0051:
					goto __obf_state_668_1;


			}
		}

		public override string info => "开启镜头抖动";

		private IEnumerable camShakeTypeConfig()
		{
			int num = 0;
			List<NoiseSettings> list = default;
			Func<NoiseSettings, ValueDropdownItem> func = default;
			while (true)
			{
				List<NoiseSettings> list2;
				Func<NoiseSettings, ValueDropdownItem> func2;
				switch (num)
				{
				case 2:
					list2 = list;
					func2 = (<>c.<>9__1_0 = (NoiseSettings x) => new ValueDropdownItem(((UnityEngine.Object)(x)).name, x));
					goto IL_0056;
				default:
					list2 = new List<NoiseSettings>();
					func2 = <>c.<>9__1_0;
					if (func2 == null)
					{
						func = func2;
						list = list2;
						num = 2;
						break;
					}
					goto IL_0056;
				case 1:
					{
						return ((IEnumerable<NoiseSettings>)(list)).Select((Func<NoiseSettings, ValueDropdownItem>)(func));
					}
					IL_0056:
					func = func2;
					list = list2;
					num = 1;
					break;
				}
			}
		}

		protected override void OnEnter()
		{
			enterShakeAmpli = ((StoryFlowCameraManager)(((StoryFlowCameraShakeClip)(this)).cameraManager)).CamShakeAmpli;
		}

		protected override void OnUpdate(float time, float previousTime)
		{
			int num = 3;
			while (true)
			{
				switch (num)
				{
				case 1:
					((StoryFlowCameraManager)(((StoryFlowCameraShakeClip)(this)).cameraManager)).SetGlobalCameraShake((NoiseSettings)(camShakeType), (camShakeAmpli * (((Slate.ActionClip)(this)).length - time) / belndOutTime), (camShakeFreq), (1));
					return;
				case 2:
					num = ((!(time < belndInTime)) ? 0 : 4);
					break;
				case 4:
					((StoryFlowCameraManager)(((StoryFlowCameraShakeClip)(this)).cameraManager)).SetGlobalCameraShake((NoiseSettings)(camShakeType), (Mathf.Lerp((enterShakeAmpli), (camShakeAmpli), (time / belndInTime))), (camShakeFreq), (1));
					return;
				default:
					num = ((ExprUtility.Subtract((((Slate.ActionClip)(this)).length), (time)) < belndOutTime) ? 1 : 2);
					break;
				case 0:
					((StoryFlowCameraManager)(((StoryFlowCameraShakeClip)(this)).cameraManager)).SetGlobalCameraShake((NoiseSettings)(camShakeType), (camShakeAmpli), (camShakeFreq), (1));
					return;
				}
			}
		}

		protected override void OnExit()
		{
			((StoryFlowCameraManager)(((StoryFlowCameraShakeClip)(this)).cameraManager)).SetGlobalCameraShake((NoiseSettings)(null), (1913848805), (1913848805), (1));
		}

		protected override void OnReverseEnter()
		{
		}

		protected override void OnReverse()
		{
		}

		protected override void OnRootDisabled()
		{
			((StoryFlowCameraManager)(((StoryFlowCameraShakeClip)(this)).cameraManager)).SetGlobalCameraShake((NoiseSettings)(null), (1913848805), (1913848805), (1));
		}
	}
}
