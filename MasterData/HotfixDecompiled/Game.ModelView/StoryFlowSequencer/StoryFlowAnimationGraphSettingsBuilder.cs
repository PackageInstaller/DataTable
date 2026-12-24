namespace StoryFlowSequencer
{
	public sealed class StoryFlowAnimationGraphSettingsBuilder
	{
		private static readonly HashSet<StoryFlowAnimationLayerType> ValidLayerTypes = new HashSet<StoryFlowAnimationLayerType>((StoryFlowAnimationLayerType[])Enum.GetValues(typeof(StoryFlowAnimationLayerType)));

		private readonly Dictionary<StoryFlowAnimationLayerType, StoryFlowAnimationLayerSettings> _layers = new Dictionary<StoryFlowAnimationLayerType, StoryFlowAnimationLayerSettings>();

		private StoryFlowAnimationPlayableGraphSettings _lastSnapshot;

		public StoryFlowAnimationGraphGlobalSettings globalSettings;

		public void Begin(StoryFlowAnimationGraphGlobalSettings global = default(StoryFlowAnimationGraphGlobalSettings))
		{
			_layers.Clear();
			globalSettings = global;
		}

		public void SetLayerSettings(StoryFlowAnimationLayerSettings settings)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((!((HashSet<StoryFlowAnimationLayerType>)(ValidLayerTypes)).Contains((StoryFlowAnimationLayerType)((int)settings.layerType))) ? 1 : 0);
					break;
				case 1:
					StoryFlowSequencerDebug.LogError((string)(StoryFlowSequencer.StoryFlowStringUtility.Concat((string)("StoryFlow 动画层设置的 layerType 不是已定义枚举值，已丢弃该层设置："), ((int)settings.layerType))), (UnityEngine.Object)(null));
					return;
				case 0:
					_layers[settings.layerType] = settings;
					return;
				}
			}
		}

		public Dictionary<StoryFlowAnimationLayerType, StoryFlowAnimationLayerSettings>.ValueCollection GetConfiguredLayerSettings()
		{
			return _layers.Values;
		}

		public unsafe StoryFlowAnimationPlayableGraphSettings Build()
		{
						goto __obf_state_199_default;
			__obf_state_199_1:
				_lastSnapshot = new StoryFlowAnimationPlayableGraphSettings(globalSettings, _layers);
				goto IL_005b;
			__obf_state_199_default:
				if (!((StoryFlowAnimationPlayableGraphSettings*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _lastSnapshot)))->Matches((globalSettings), (Dictionary<StoryFlowAnimationLayerType, StoryFlowAnimationLayerSettings>)(_layers)))
				{
					goto __obf_state_199_1;
				}
				goto IL_005b;
			__obf_state_199_2:
				{
					return _lastSnapshot;
				}
			IL_005b:
				goto __obf_state_199_2;


		}

		public void Clear()
		{
			((StoryFlowAnimationGraphSettingsBuilder)(this)).Begin((default));
			_lastSnapshot = default;
		}
	}
}
