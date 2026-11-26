using System.Collections.Generic;
using Azur.Gameplay.Core.Table;
using Azur.Gameplay.UI;
using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Azur.Gameplay.Graph.Blueprint;

[Color("03fcfc")]
[Name("开启拖动修复小游戏界面", 0)]
[Category("世界/玩法")]
[Description("开启拖动修复小游戏界面")]
public class PlayableOpenDragRepairPage : WorldEventNode
{
	private ValueInput<string> m_FloatConfig;

	private ValueInput<string> m_StringConfig;

	private ValueInput<EntityHandle> m_Entity;

	private FlowOutput o_success;

	private FlowOutput o_close;

	private Flow m_Flow;

	protected override void RegisterPorts()
	{
		AddFlowInput("开始", OpenPage);
		o_success = AddFlowOutput("success");
		o_close = AddFlowOutput("close");
		m_FloatConfig = AddValueInput<string>("float param");
		m_StringConfig = AddValueInput<string>("string param");
		m_Entity = AddValueInput<EntityHandle>("entity");
	}

	private void OpenPage(Flow flow)
	{
		m_Flow = flow;
		if (UIManager.GetPage("pageDragRepair") != null)
		{
			return;
		}
		List<KeyValuePair<string, string>> listKT = new List<KeyValuePair<string, string>>();
		m_StringConfig.value.ToKeyValueList(ref listKT);
		List<KeyValuePair<string, float>> listKT2 = new List<KeyValuePair<string, float>>();
		m_FloatConfig.value.ToKeyValueList(ref listKT2);
		PageDragRepairData pageDragRepairData = ClassManager.Get<PageDragRepairData>();
		pageDragRepairData.mainEntity = m_Entity.value;
		foreach (KeyValuePair<string, string> item in listKT)
		{
			if (item.Key.Contains("Part"))
			{
				pageDragRepairData.partNames.Add(item.Value);
			}
			if (item.Key.Contains("Main"))
			{
				pageDragRepairData.mainName = item.Value;
			}
		}
		foreach (KeyValuePair<string, float> item2 in listKT2)
		{
			if (item2.Key.Contains("ShowDistance"))
			{
				pageDragRepairData.cameraDistance = item2.Value;
			}
			if (item2.Key.Contains("DragSens"))
			{
				pageDragRepairData.dragSensitivity = item2.Value;
			}
			if (item2.Key.Contains("MagnetDistance"))
			{
				pageDragRepairData.magnetDistance = item2.Value;
			}
		}
		pageDragRepairData.onSuccess = OnSuccess;
		pageDragRepairData.onClose = OnFail;
		UIManager.Open<PageDragRepair>(pageDragRepairData);
	}

	private void OnSuccess()
	{
		o_success?.Call(m_Flow);
	}

	private void OnFail()
	{
		o_close?.Call(m_Flow);
	}
}
