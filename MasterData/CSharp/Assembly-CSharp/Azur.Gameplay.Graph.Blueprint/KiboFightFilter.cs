using System.Collections.Generic;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("奇波打架 筛选", 0)]
[Category("世界/随机事件")]
[Description("过滤非大世界常态状态的奇波")]
public class KiboFightFilter : WorldFlowNode
{
	[Name("目标EntityId列表", 0)]
	public ValueInput<List<int>> m_entityIdList;

	private FlowOutput m_flowOutputTrue;

	private FlowOutput m_flowOutputFalse;

	protected override void RegisterPorts()
	{
		AddFlowInput("Input", OnInput);
		m_flowOutputTrue = AddFlowOutput("True");
		m_flowOutputFalse = AddFlowOutput("False");
		m_entityIdList = AddValueInput<List<int>>("EntityID列表");
	}

	private void OnInput(Flow f)
	{
		if (m_entityIdList == null || m_entityIdList.value == null)
		{
			return;
		}
		foreach (int item in m_entityIdList.value)
		{
			EntityHandle entityHandle = EntityManager.GetEntity(item);
			if (entityHandle == null || !entityHandle.IsValid() || !(entityHandle.entity is MonsterEntity monsterEntity))
			{
				m_flowOutputFalse.Call(f);
				MonsterEntity monsterEntity2 = null;
				return;
			}
			if (monsterEntity.GetMonsterScene() != EEntityScene.World || monsterEntity.data.BelongGroup == null || monsterEntity.data.BelongGroup.CurrentEnemyState != EWorldEnemyState.World)
			{
				m_flowOutputFalse.Call(f);
				MonsterEntity monsterEntity2 = null;
				return;
			}
		}
		m_flowOutputTrue.Call(f);
	}
}
