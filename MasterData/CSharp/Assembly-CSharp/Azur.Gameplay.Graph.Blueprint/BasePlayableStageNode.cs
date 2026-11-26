using System;
using Azur.Gameplay.WorldPlayable;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint;

[Serializable]
[Color("32A691")]
public abstract class BasePlayableStageNode : BasePlayableFlowNode
{
	public enum EStageSelectMode
	{
		[InspectorName("玩法阶段类型")]
		StageType,
		[InspectorName("具体玩法阶段id")]
		StageId
	}

	[ShowIf("showSelectModeEditor", 1, false)]
	[Name("玩法阶段选择模式", 0)]
	[SerializeField]
	[GatherPortsCallback]
	public EStageSelectMode selectMode;

	[ShowIf("showTargetIdEditor", 1, false)]
	[Name("目标id", 0)]
	[SerializeField]
	public BBParameter<int> targetId;

	public virtual EStageSelectMode SelectMode => selectMode;

	public PlayableStage GetPlayableStage()
	{
		PlayableStageController playableStageController = Playable?.GetComponent<PlayableStageController>();
		if (playableStageController == null || targetId == null)
		{
			return null;
		}
		PlayableStage stage2;
		if (SelectMode == EStageSelectMode.StageType)
		{
			if (playableStageController.TryGetTypeDefaultStage(targetId.value, out var stage))
			{
				return stage;
			}
		}
		else if (SelectMode == EStageSelectMode.StageId && playableStageController.TryGetStage(targetId.value, out stage2))
		{
			return stage2;
		}
		return null;
	}
}
