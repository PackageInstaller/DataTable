using System.Collections.Generic;
using Azur.Gameplay.Units.World;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint;

public class WorldUnitInteractData : WorldFlowNode
{
	[Name("表格id交互数量", 0)]
	[SerializeField]
	[ExposeField]
	[GatherPortsCallback]
	[MinValue(0)]
	private int m_InteractCount = 1;

	[Name("自定义交互数量", 0)]
	[SerializeField]
	[ExposeField]
	[GatherPortsCallback]
	[MinValue(0)]
	private int m_CustomInteractCount = 1;

	private List<ValueInput<int>> m_InteractIds = new List<ValueInput<int>>();

	private List<ValueInput<List<List<string>>>> m_InteractValues = new List<ValueInput<List<List<string>>>>();

	private List<ValueInput<InteractData>> m_CustomInteractDatas = new List<ValueInput<InteractData>>();

	private List<ValueInput<bool>> m_HideValueList = new List<ValueInput<bool>>();

	private ValueInput<List<string>> m_BtnNameInput;

	private List<FlowOutput> m_Success = new List<FlowOutput>();

	private FlowOutput m_ClickOutput;

	private List<int> m_RegInteractIdList = new List<int>();

	private ValueInput<ulong> m_CreateId;

	private int m_CustomId;

	protected override void RegisterPorts()
	{
		AddFlowInput("添加交互", OnInput);
		m_ClickOutput = AddFlowOutput("任意按钮点击");
		m_CreateId = AddValueInput<ulong>("CreateId", "inputId");
		m_BtnNameInput = AddValueInput<List<string>>("InputBtnName", "BtnNames");
		for (int i = 0; i < m_InteractCount; i++)
		{
			m_InteractIds.Add(AddValueInput<int>($"交互Id{i}"));
			m_InteractValues.Add(AddValueInput<List<List<string>>>($"交互参数{i}"));
		}
		for (int j = 0; j < m_CustomInteractCount; j++)
		{
			m_CustomInteractDatas.Add(AddValueInput<InteractData>($"自定义交互数据 {j}"));
		}
		for (int k = 0; k < m_InteractCount + m_CustomInteractCount; k++)
		{
			m_HideValueList.Add(AddValueInput<bool>($"点击之后隐藏按钮 {k}"));
			m_Success.Add(AddFlowOutput($"交互{k}触发"));
		}
	}

	private void OnInput(Flow f)
	{
		if (m_CreateId == null || m_CreateId.value == 0L)
		{
			return;
		}
		WorldUnit worldUnit = AzurWorld.worldUnitMgr.GetWorldUnit(m_CreateId.value);
		if (worldUnit == null)
		{
			return;
		}
		if (worldUnit.GetComponent<InteractionComponent>() == null)
		{
			worldUnit.AddComponent<InteractionComponent>();
		}
		UnRegiste();
		for (int i = 0; i < m_InteractIds.Count; i++)
		{
			int value = m_InteractIds.get_Item(i).value;
			if (value > 0)
			{
				WorldInteractCustomData worldInteractCustomData = ClassManager.Get<WorldInteractCustomData>();
				worldInteractCustomData.OnReset();
				worldInteractCustomData.interactId = value;
				ClassManager.Free(worldInteractCustomData);
			}
		}
	}

	protected override void OnStop()
	{
		UnRegiste();
	}

	private void UnRegiste()
	{
		if (m_CreateId == null || m_CreateId.value == 0L || m_CustomId == 0)
		{
			return;
		}
		WorldUnit worldUnit = AzurWorld.worldUnitMgr.GetWorldUnit(m_CreateId.value);
		if (worldUnit != null)
		{
			InteractionComponent component = worldUnit.GetComponent<InteractionComponent>();
			if (component != null)
			{
				component.RemoveInteractData(m_CustomId);
				m_CustomId = 0;
			}
		}
	}
}
