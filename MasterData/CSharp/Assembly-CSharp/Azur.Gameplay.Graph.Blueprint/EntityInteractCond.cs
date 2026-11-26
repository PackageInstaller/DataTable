using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("Entity交互条件", 0)]
[Category("WorldNodes/Functions/Entity")]
[Description("条件判断，循环使用交互")]
public class EntityInteractCond : WorldFlowNode
{
	[Name("交互数量", 0)]
	[SerializeField]
	[ExposeField]
	[GatherPortsCallback]
	[MinValue(0)]
	private int m_InteractCount = 1;

	private EntityInput<EntityHandle> m_Entity;

	private List<ValueOutput<bool>> m_HideValueList = new List<ValueOutput<bool>>();

	private FlowOutput m_OnBtnClickOutput;

	private int m_ClickBtnIndex;

	protected override void RegisterPorts()
	{
		AddFlowInput("按钮点击", OnBtnClickInput);
		m_Entity = AddEntityInput<EntityHandle>("InputEntity", "input");
		for (int i = 0; i < m_InteractCount; i++)
		{
			int index = i;
			m_HideValueList.Add(AddValueOutput($"控制按钮 {i} 显隐", () => GetBtnVisibleState(index)));
		}
		m_OnBtnClickOutput = AddFlowOutput("刷新按钮显示");
	}

	protected virtual bool GetBtnVisibleState(int i)
	{
		return true;
	}

	private EntityHandle GetEntity()
	{
		if (m_Entity != null && m_Entity.value != null)
		{
			return m_Entity.value;
		}
		return entity;
	}

	private void OnBtnClickInput(Flow f)
	{
		EntityHandle entityHandle = GetEntity();
	}
}
