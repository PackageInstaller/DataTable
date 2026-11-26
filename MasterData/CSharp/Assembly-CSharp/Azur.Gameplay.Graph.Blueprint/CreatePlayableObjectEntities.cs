using System.Collections.Generic;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Azur.Gameplay.Graph.Blueprint;

[Color("FBFF88")]
[Name("创建玩法组内多个对象", 0)]
[Category("世界/玩法")]
[Description("只能处理自身玩法组内的Entity对象的显示或者隐藏，不能设置其他的玩法组或者子玩法组的玩法模块显示或者隐藏")]
public class CreatePlayableObjectEntities : WorldFlowNode
{
	private FlowInput m_setCreat;

	private FlowOutput m_out;

	private FlowOutput m_success;

	private FlowOutput m_failure;

	private ValueInput<List<int>> m_puzzleObjectIds;

	private List<int> m_entityIds;

	private ValueInput<bool> m_AddDistributeAoiWhenCreate;

	public override string name => "创建玩法组内多个对象[根据Index进行创建]";

	protected override void RegisterPorts()
	{
		m_setCreat = AddFlowInput("Creat", OnCreatVisible);
		m_success = AddFlowOutput("Success");
		m_failure = AddFlowOutput("Failure");
		m_puzzleObjectIds = AddValueInput<List<int>>("Index List");
		m_AddDistributeAoiWhenCreate = AddValueInput<bool>("玩法停止后仍存在");
		AddValueOutput("Creat Entitys", () => m_entityIds);
	}

	private void OnCreatVisible(Flow f)
	{
		OnInput(f);
	}

	private void OnInput(Flow f)
	{
		if (m_puzzleObjectIds.value == null)
		{
			m_failure.Call(f);
			return;
		}
		PlayableUnit playableUnit = PlayableGraphHelper.GetPlayableUnit(graphTarget, out var _);
		if (playableUnit == null)
		{
			m_failure.Call(f);
			return;
		}
		List<int> value = m_puzzleObjectIds.value;
		if (m_entityIds == null)
		{
			m_entityIds = new List<int>();
		}
		m_entityIds.Clear();
		int i = 0;
		for (int count = value.Count; i < count; i++)
		{
			PlayableObject playableObject2 = playableUnit.FindPlayableObject(value.get_Item(i));
			if (playableObject2 != null)
			{
				playableObject2.PreloadHide = false;
				int item = playableObject2.CreateEntity();
				ValueInput<bool> addDistributeAoiWhenCreate = m_AddDistributeAoiWhenCreate;
				if (addDistributeAoiWhenCreate != null && addDistributeAoiWhenCreate.value)
				{
					playableUnit.AddDistributedAoiItem(playableObject2);
				}
				m_entityIds.Add(item);
			}
		}
		m_success.Call(f);
	}
}
