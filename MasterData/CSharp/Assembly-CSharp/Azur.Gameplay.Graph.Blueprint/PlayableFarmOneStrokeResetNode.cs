using System;
using Azur.Gameplay.Log;
using Azur.Gameplay.WorldPlayable;
using Azur.Gameplay.WorldPlayable.FarmOneStroke;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint;

[Serializable]
[Name("种田一笔画 重置", 0)]
[Category("世界/玩法")]
[Description("重置玩法，并把玩家传送到tag=resetPos对象位置")]
public class PlayableFarmOneStrokeResetNode : BasePlayableFlowNode
{
	private const string ResetPosTag = "resetPos";

	private FlowOutput m_OnComplete;

	protected override void RegisterPorts()
	{
		base.RegisterPorts();
		AddFlowInput("重置", OnResetInput);
		m_OnComplete = AddFlowOutput("完成");
	}

	private void OnResetInput(Flow flow)
	{
		ResetFarmOneStroke();
		TransferPlayerToResetPos();
		m_OnComplete?.Call(flow);
	}

	private void ResetFarmOneStroke()
	{
		PlayableModuleComponent playableModuleComponent = Playable?.GetComponent<PlayableModuleComponent>();
		FarmOneStroke module;
		if (playableModuleComponent == null)
		{
			MJLog.LogError("[播种一笔画] 重置失败：PlayableModuleComponent为空", ELogModule.Playable);
		}
		else if (!playableModuleComponent.TryGetPlayableModule<FarmOneStroke>(out module) || module == null)
		{
			MJLog.LogError("[播种一笔画] 重置失败：FarmOneStroke模块不存在，请确认主模块已初始化", ELogModule.Playable);
		}
		else
		{
			module.ResetGame();
		}
	}

	private void TransferPlayerToResetPos()
	{
		if (Playable == null)
		{
			MJLog.LogError("[播种一笔画] 重置传送失败：Playable为空", ELogModule.Playable);
			return;
		}
		if (!Playable.TryGetFirstPlayableObject("resetPos", out var target) || target == null)
		{
			MJLog.LogError("[播种一笔画] 重置传送失败：未找到tag={0}的Spawner对象", "resetPos", ELogModule.Playable);
			return;
		}
		AliveEntity aliveEntity = EntityManager.ControllingEntity?.GetEntity<AliveEntity>();
		if (aliveEntity == null || !aliveEntity.IsValid())
		{
			MJLog.LogError("[播种一笔画] 重置传送失败：找不到玩家", ELogModule.Playable);
			return;
		}
		Vector3 worldPosition = target.GetWorldPosition();
		Vector3 eulerAngles = target.GetWorldRotation().eulerAngles;
		aliveEntity.SafeSetPosition(worldPosition, forceMovement: true);
		aliveEntity.SetAngles(eulerAngles);
	}
}
