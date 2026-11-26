using System;
using Azur.Gameplay.Log;
using Azur.Gameplay.Units.World;
using Azur.Gameplay.WorldPlayable;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint;

[Serializable]
[Name("石柱解谜特效表现", 0)]
[Category("世界/玩法")]
[Description("将指定Tag的表现对象移动到目标附近")]
public class PlayablePillarPlayStateAtStoneNode : BasePlayableFlowNode
{
	public enum EPlayMode
	{
		[Name("按状态名播放", 0)]
		VirtualState,
		[Name("按Timeline名播放", 0)]
		TimelineName
	}

	[Name("表现对象Tag", 0)]
	public BBParameter<string> targetTag;

	[Name("播放模式", 0)]
	[Description("状态名/Timeline播放")]
	public EPlayMode playMode;

	[ShowIf("playMode", 0, false)]
	[Name("状态名", 0)]
	public BBParameter<string> stateName;

	[ShowIf("playMode", 1, false)]
	[Name("Timeline名", 0)]
	public BBParameter<string> timelineName;

	[Name("当前尝试石柱序号", 0)]
	[Description("从1开始，对应stone1/stone2/stone3/stone4")]
	public BBParameter<int> tryIdx = new BBParameter<int>(1);

	[Name("位置偏移", 0)]
	public BBParameter<Vector3> positionOffset = new BBParameter<Vector3>(Vector3.zero);

	[Name("使用目标朝向", 0)]
	public BBParameter<bool> useStoneRotation = new BBParameter<bool>(value: false);

	private FlowOutput m_Out;

	protected override void RegisterPorts()
	{
		base.RegisterPorts();
		AddFlowInput("播放", OnPlayInput);
		m_Out = AddFlowOutput("完成");
	}

	private void OnPlayInput(Flow flow)
	{
		PlayStateAtStone();
		m_Out?.Call(flow);
	}

	private void PlayStateAtStone()
	{
		PlayableUnit playableUnit = PlayableGraphHelper.GetPlayableUnit(graphTarget, out var _);
		if (playableUnit == null)
		{
			MJLog.LogError("[石柱顺序解谜] 播放状态表现失败，PlayableUnit为空", ELogModule.Playable);
			return;
		}
		int num = tryIdx?.value ?? 0;
		if (num <= 0 || !playableUnit.TryGetFirstPlayableObject($"stone{num}", out var target) || target == null)
		{
			return;
		}
		string value = targetTag?.value;
		if (!string.IsNullOrEmpty(value) && playableUnit.TryGetFirstPlayableObject(value, out var target2) && target2 != null)
		{
			Vector3 vector = target.GetWorldPosition() + (positionOffset?.value ?? Vector3.zero);
			BBParameter<bool> bBParameter = useStoneRotation;
			Quaternion rotation = ((bBParameter == null || bBParameter.value) ? target.GetWorldRotation() : target2.GetWorldRotation());
			MovePlayableObject(target2, vector, rotation);
			switch (playMode)
			{
			case EPlayMode.VirtualState:
				PlayVirtualState(target2, stateName?.value);
				break;
			case EPlayMode.TimelineName:
				PlayTimeline(target2, timelineName?.value);
				break;
			}
		}
	}

	private static void MovePlayableObject(PlayableObjectBase targetObj, Vector3 position, Quaternion rotation)
	{
		if (targetObj is PlayableObjectSpawner { sealedUnit: WorldUnit sealedUnit })
		{
			sealedUnit.SetCurrentPos(position);
			sealedUnit.SetCurrentRot(rotation);
		}
		EntityHandle entityHandle;
		if (targetObj.TryGetWorldInstance(out var worldInstance) && worldInstance != null)
		{
			worldInstance.transform.SetPositionAndRotation(position, rotation);
		}
		else if (targetObj.TryGetWorldEntity(out entityHandle) && entityHandle?.entity != null)
		{
			entityHandle.entity.transform.GetRawTransform().SetPositionAndRotation(position, rotation);
		}
	}

	private static void PlayVirtualState(PlayableObjectBase targetObj, string targetStateName)
	{
		if (!string.IsNullOrEmpty(targetStateName))
		{
			((targetObj as PlayableObjectSpawner)?.sealedUnit?.GetComponent<WorldUnitVirtualStateComponent>())?.SetVirtualState(targetStateName, forcePlay: true);
		}
	}

	private static void PlayTimeline(PlayableObjectBase targetObj, string targetTimelineName)
	{
		if (!string.IsNullOrEmpty(targetTimelineName) && targetObj != null)
		{
			TryPlayTimelineByPerformComponent(targetObj, targetTimelineName);
		}
	}

	private static bool TryPlayTimelineByPerformComponent(PlayableObjectBase targetObj, string targetTimelineName)
	{
		PlayableObjectPerformComponent playableObjectPerformComponent = targetObj.GetComponent<PlayableObjectPerformComponent>();
		if (playableObjectPerformComponent == null)
		{
			playableObjectPerformComponent = targetObj.AddComponent<PlayableObjectPerformComponent>();
		}
		EntityHandle entityHandle = null;
		targetObj.TryGetWorldEntity(out entityHandle);
		if (entityHandle == null || !entityHandle.IsValid())
		{
			return false;
		}
		playableObjectPerformComponent.SetData(targetTimelineName, entityHandle);
		playableObjectPerformComponent.OnStartInput(0f);
		return true;
	}
}
