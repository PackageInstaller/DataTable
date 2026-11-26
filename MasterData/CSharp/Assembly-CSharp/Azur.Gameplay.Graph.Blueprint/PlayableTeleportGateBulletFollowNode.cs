using Azur.Gameplay.WorldPlayable;
using Azur.Gameplay.WorldPlayable.TeleportGate;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint;

[Color("007979")]
[Name("传送石门 光球跟随", 0)]
[Category("世界/玩法")]
[Description("将光球Entity挂载为玩家子节点，解决While循环与RailMoveSystem更新时序不一致导致的抖动")]
public class PlayableTeleportGateBulletFollowNode : BasePlayableFlowNode
{
	private ValueInput<EntityHandle> m_BulletEntity;

	private ValueInput<Vector3> m_FollowOffset;

	private PlayableTeleportGate m_Module;

	protected override void RegisterPorts()
	{
		AddFlowInput("挂载", OnAttach);
		AddFlowInput("卸载", OnDetach);
		m_BulletEntity = AddValueInput<EntityHandle>("光球Entity");
		m_FollowOffset = AddValueInput<Vector3>("跟随偏移").SetDefaultAndSerializedValue(new Vector3(0f, 2f, 0f));
	}

	protected override void OnStop()
	{
		base.OnStop();
		m_Module?.DetachEntityFromPlayer();
		m_Module = null;
	}

	private bool TryGetModule()
	{
		if (m_Module != null)
		{
			return true;
		}
		PlayableGraphHelper.TryGetPlayableUnit(graphTarget, out var playableUnit, out var _);
		if (playableUnit == null)
		{
			return false;
		}
		PlayableModuleComponent component = playableUnit.GetComponent<PlayableModuleComponent>();
		if (component == null)
		{
			return false;
		}
		component.TryGetPlayableModule<PlayableTeleportGate>(out m_Module);
		return m_Module != null;
	}

	private void OnAttach(Flow f)
	{
		if (TryGetModule())
		{
			Vector3 localOffset = m_FollowOffset?.value ?? new Vector3(0f, 2f, 0f);
			m_Module.AttachEntityToPlayer(m_BulletEntity.value, localOffset);
		}
	}

	private void OnDetach(Flow f)
	{
		if (TryGetModule())
		{
			m_Module.DetachEntityFromPlayer();
		}
	}
}
