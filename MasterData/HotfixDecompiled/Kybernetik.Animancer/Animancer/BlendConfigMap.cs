namespace Animancer
{
	[Serializable]
	public class BlendConfigMap
	{
		private Dictionary<int, Dictionary<int, BlendConfig>> Map = new Dictionary<int, Dictionary<int, BlendConfig>>();

		public BlendConfig poseDefault { get; private set; }

		private void Add(int fromID, int toID, AnimationCurve blendCurve, float blendTime, int priority)
		{
			if (!Map.TryGetValue(fromID, out var value))
			{
				value = new Dictionary<int, BlendConfig>();
				Map[fromID] = value;
			}
			if (!value.ContainsKey(toID))
			{
				value[toID] = new BlendConfig(fromID, toID, blendCurve, blendTime, priority);
			}
		}

		public BlendConfigMap(BlendConfigList configList)
		{
			poseDefault = configList.poseBlend;
			foreach (BlendConfig poseConfig in configList.poseConfigs)
			{
				Add(poseConfig.fromID, poseConfig.toID, poseConfig.blendCurve, poseConfig.blendTime, poseConfig.priority);
			}
			foreach (BlendConfig tagConfig in configList.tagConfigs)
			{
				Add(tagConfig.fromID, tagConfig.toID, tagConfig.blendCurve, tagConfig.blendTime, tagConfig.priority);
			}
			foreach (BlendConfig stateConfig in configList.stateConfigs)
			{
				Add(stateConfig.fromID, stateConfig.toID, stateConfig.blendCurve, stateConfig.blendTime, stateConfig.priority);
			}
			foreach (BlendConfig config in configList.configs)
			{
				Add(config.fromID, config.toID, config.blendCurve, config.blendTime, config.priority);
			}
			foreach (BlendGroupConfig groupConfig in configList.groupConfigs)
			{
				foreach (int fromID in groupConfig.fromIDs)
				{
					foreach (int toID in groupConfig.toIDs)
					{
						Add(fromID, toID, groupConfig.blendCurve, groupConfig.blendTime, -1);
					}
				}
			}
		}

		public BlendConfig GetConfig(int from, int to)
		{
			if (Map == null)
			{
				return null;
			}
			if (Map.TryGetValue(from, out var value) && value.TryGetValue(to, out var value2))
			{
				return value2;
			}
			return null;
		}

		public BlendConfig GetConfig(object from, object to)
		{
			if (Map == null || !(from is int key) || !(to is int key2))
			{
				return null;
			}
			if (Map.TryGetValue(key, out var value) && value.TryGetValue(key2, out var value2))
			{
				return value2;
			}
			return null;
		}
	}
}
