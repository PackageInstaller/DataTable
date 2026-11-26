using System.Collections.Generic;
using Azur.Gameplay.WorldPlayable;
using UnityEngine.Serialization;

namespace Lens.Gameplay.Modules.Azur;

public class PlayableConfig : GameplayElementsData
{
	public bool isNewFramework;

	public bool forceNoDistributedAoi;

	public bool exportObjectData;

	[FormerlySerializedAs("puzzleDesc")]
	public string desc;

	public int cityId;

	public bool resetOnReconnect;

	public int blueprintId;

	public int aiId;

	public string blueprintStrParam;

	public string blueprintFloatParam;

	public string blueprintIntParam;

	public string blueprintBoolParam;

	public string aiStringParam;

	public string aiFloatParam;

	public string aiIntParam;

	public string aiBoolParam;

	public string blueprintParamComments;

	public string aiParamComments;

	public int fsmId;

	public string fsmStrParam;

	public string fsmFloatParam;

	public string fsmIntParam;

	public string fsmBoolParam;

	public string fsmParamComments;

	public List<PlayableObjectConfig> objects;

	public PlayableStageControlConfig stageControlConfig;

	public List<PlayableArchiveConfig> playableArchiveConfigs;

	public PlayableAoiDisableConfig aoiDisableConfig;
}
