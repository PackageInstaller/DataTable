using System.Collections.Generic;
using Azur.Gameplay.WorldPlayable.Charmdoor;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint.Charmdoor;

[Color("007979")]
[Name("惊魂矿洞 符咒魂火机关门 主模块", 0)]
[Category("世界/玩法")]
[Description("惊魂矿洞 符咒魂火机关门 主模块")]
[HasRefreshButton]
public class CharmdoorMainNode : BasePlayableFlowNode
{
	private CharmdoorModule m_Module;

	private ValueInput<InteractData> m_PickupCharmInteract;

	private ValueInput<InteractData> m_DeliverCharmInteract;

	[Name("符咒漂浮位置列表", 0)]
	public List<BBParameter<Vector3>> m_CharmOffsets;

	private FlowOutput m_Out;

	private FlowOutput m_OnPickupCharm;

	private FlowOutput m_OnDeliverCharm;

	private FlowOutput m_OnDoorOpen;

	private int m_OperaEntityId;

	private int m_CharmId;

	private int m_DoorId;

	private int m_DeliveredCount;

	private int m_TotalCount;

	protected override void OnStart()
	{
		base.OnStart();
		m_Module = GetOrAddModule<CharmdoorModule>();
		if (m_Module != null)
		{
			m_Module.OnPickupCharm += OnPickupCharm;
			m_Module.OnDeliverCharm += OnDeliverCharm;
			m_Module.OnDoorOpen += OnDoorOpen;
		}
	}

	protected override void RegisterPorts()
	{
		base.RegisterPorts();
		m_PickupCharmInteract = AddValueInput<InteractData>("拾取符咒交互");
		m_DeliverCharmInteract = AddValueInput<InteractData>("交付符咒交互");
		AddFlowInput("初始化", InitModule);
		AddValueOutput("操作EntityID", () => m_OperaEntityId);
		AddValueOutput("符咒ID", () => m_CharmId);
		AddValueOutput("大门ID", () => m_DoorId);
		AddValueOutput("已交付数量", () => m_DeliveredCount);
		AddValueOutput("总符咒数量", () => m_TotalCount);
		m_Out = AddFlowOutput("Out");
		m_OnPickupCharm = AddFlowOutput("拾取符咒时");
		m_OnDeliverCharm = AddFlowOutput("交付符咒时");
		m_OnDoorOpen = AddFlowOutput("大门打开时");
	}

	private void InitModule(Flow f)
	{
		if (m_Module != null)
		{
			List<Vector3> list = null;
			if (m_CharmOffsets != null && m_CharmOffsets.Count > 0)
			{
				list = new List<Vector3>(m_CharmOffsets.Count);
				foreach (BBParameter<Vector3> charmOffset in m_CharmOffsets)
				{
					list.Add(charmOffset.value);
				}
			}
			m_Module.Init(list);
			m_Module.InitInteractData(m_PickupCharmInteract.value, m_DeliverCharmInteract.value);
		}
		m_Out?.Call(f);
	}

	private void OnPickupCharm(CharmdoorOpResult result)
	{
		ApplyResult(result);
		m_OnPickupCharm?.Call(default);
	}

	private void OnDeliverCharm(CharmdoorOpResult result)
	{
		ApplyResult(result);
		m_OnDeliverCharm?.Call(default);
	}

	private void OnDoorOpen(CharmdoorOpResult result)
	{
		ApplyResult(result);
		m_OnDoorOpen?.Call(default);
	}

	private void ApplyResult(CharmdoorOpResult result)
	{
		m_OperaEntityId = result.entityId;
		m_CharmId = result.charmId;
		m_DoorId = result.doorId;
		m_DeliveredCount = result.deliveredCount;
		m_TotalCount = result.totalCount;
	}

	protected override void OnPlayableStop(PlayableUnit playable)
	{
		base.OnPlayableStop(playable);
		if (m_Module != null)
		{
			m_Module.OnPickupCharm -= OnPickupCharm;
			m_Module.OnDeliverCharm -= OnDeliverCharm;
			m_Module.OnDoorOpen -= OnDoorOpen;
		}
	}
}
