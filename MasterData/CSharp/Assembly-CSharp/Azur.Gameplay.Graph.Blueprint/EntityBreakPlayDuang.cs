using Lens.Framework.Extension;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.Tools.ModelComponents;
using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("播放摇一摇动画", 0)]
[Category("世界/世界物体")]
[Description("播放摇一摇动画")]
public class EntityBreakPlayDuang : WorldFlowNode
{
	[Name("攻击点", 0)]
	private ValueInput<Vector3> m_attackPoint;

	private EntityInput<EntityHandle> m_targetEntity;

	protected override void RegisterPorts()
	{
		AddFlowInput("播放", OnInput);
		m_attackPoint = AddValueInput<Vector3>("攻击点");
		m_targetEntity = AddEntityInput<EntityHandle>("目标Entity");
	}

	private void OnInput(Flow f)
	{
		if (m_targetEntity.value != null)
		{
			DuangManualComponent orAddComponent = m_targetEntity.value.entity.transform.gameObject.GetOrAddComponent<DuangManualComponent>();
			orAddComponent.autoDestroy = true;
			orAddComponent.PlayAnim(m_targetEntity.value.entity.transform.position - m_attackPoint.value);
		}
	}
}
