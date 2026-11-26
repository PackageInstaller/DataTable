using System.Collections.Generic;
using Azur.Core.MMap;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("添加元素", 0)]
[Category("世界/通用/战斗")]
[Description("给实体添加元素")]
public class EntityExecuteElements : WorldFlowNode
{
	private EntityInput<EntityHandle> m_entityInput;

	private ValueInput<List<int>> m_injectToTargetElements;

	protected override void RegisterPorts()
	{
		AddFlowInput("Input", OnInput);
		m_entityInput = AddEntityInput<EntityHandle>("目标Entity");
		m_injectToTargetElements = AddValueInput<List<int>>("元素id列表");
	}

	private void OnInput(Flow f)
	{
		EntityHandle value = m_entityInput.value;
		if (value == null || m_injectToTargetElements.value == null)
		{
			return;
		}
		foreach (int item in m_injectToTargetElements.value)
		{
			ConfigObject element = SkillConfigManager.GetElement(item);
			IElement element2 = ElementRuntimeTypeMap.ParseToElement(element);
			element2.SetExecutor(entity, value, entity);
			element2.Parse(element, SkillSourceStruct.s_default, CustomBattleVerifyInfo.s_null);
			value.entity.Execute(element2);
		}
	}
}
