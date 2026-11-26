using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using Lens.Gameplay.Story.OnLookTimeline;
using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("播放OnLook Timeline", 0)]
[Category("世界/通用")]
[Description("播放OnLook Timeline 暂时只支持主控")]
public class PlayOnLookTimelineNode : BasePlayableFlowNode
{
	[Name("注视时间轴ID", 0)]
	public BBParameter<int> onLookTimelineId;

	[Name("注视位置子对象tag", 0)]
	public BBParameter<string> onLookPosTag;

	private FlowOutput m_OnModuleEnd;

	protected override void RegisterPorts()
	{
		base.RegisterPorts();
		AddFlowInput("开始", OnStartInput);
		m_OnModuleEnd = AddFlowOutput("Timeline播放结束时");
	}

	private void OnStartInput(Flow flow)
	{
		InputManager.ForbidInput(fobid: true, InputManager.EForbidInputReason.Playable);
		Playable.TryGetFirstPlayableObject(onLookPosTag.value, out var target);
		if (target != null)
		{
			PlayerNavToOnLookPosition(EntityManager.ControllingHeroEntity, target.Pos);
		}
		else
		{
			InputManager.ForbidInput(fobid: false, InputManager.EForbidInputReason.Playable);
		}
	}

	private void PlayerNavToOnLookPosition(EntityHandle entity, Vector3 targetPos)
	{
		AliveData obj = entity.entity.data as AliveData;
		if (obj.characterControlProperty.navmeshAgent.InPathing)
		{
			entity.entity.Transmit(ETransmitType.CastInput, null);
		}
		obj.controlProperty.SetMovementDirectionType(EMovementDirectionType.NavAgent);
		using SetAIDestinationArgs setAIDestinationArgs = ClassManager.Get<SetAIDestinationArgs>();
		setAIDestinationArgs.destination = targetPos;
		setAIDestinationArgs.arriveCallback = OnOnLookPositionArrival;
		setAIDestinationArgs.failCallback = OnOnLookPositionFailed;
		entity.entity.Transmit(ETransmitType.SetAIDestination, setAIDestinationArgs);
	}

	private void OnOnLookPositionArrival()
	{
		if (onLookTimelineId.value > 0)
		{
			if ((EntityManager.ControllingHeroEntity.entity.data as AliveData).characterControlProperty.navmeshAgent.InPathing)
			{
				EntityManager.ControllingHeroEntity.entity.Transmit(ETransmitType.CastInput, null);
			}
			AzurWorld.OnLookTimelineMgr.Play(onLookTimelineId.value, OnOnLookTimeLineComplete);
		}
	}

	private void OnOnLookTimeLineComplete(OnLookTimelineHandle obj)
	{
		InputManager.ForbidInput(fobid: false, InputManager.EForbidInputReason.Playable);
		m_OnModuleEnd.Call(default);
	}

	private void OnOnLookPositionFailed()
	{
		InputManager.ForbidInput(fobid: false, InputManager.EForbidInputReason.Playable);
	}
}
