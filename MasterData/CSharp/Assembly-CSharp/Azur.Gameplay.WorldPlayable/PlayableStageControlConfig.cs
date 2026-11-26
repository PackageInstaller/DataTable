using System;
using System.Collections.Generic;

namespace Azur.Gameplay.WorldPlayable;

[Serializable]
public class PlayableStageControlConfig
{
	[Serializable]
	public class CustomStageTypeConfig
	{
		public int stageType;

		public string name;

		public string comment;

		public int defaultStageId;

		public bool isDefaultSkip;
	}

	[Serializable]
	public class BuiltinStageTypeConfig
	{
		public EBuiltinStageType stageType;

		public int defaultStageId;

		public bool isDefaultSkip;

		public string name => stageType.ToString();
	}

	public List<CustomStageTypeConfig> customStageTypeConfigs;

	public List<BuiltinStageTypeConfig> builtinStageTypeConfigs;

	public List<PlayableStageConfig> stageConfigs;
}
