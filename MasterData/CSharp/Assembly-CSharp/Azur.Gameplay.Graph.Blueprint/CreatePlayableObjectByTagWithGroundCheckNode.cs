using Azur.Gameplay.Log;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.Azur.Playable;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("根据Tag设置贴地并创建", 0)]
[Color("93FB7A")]
[Category("世界/玩法流程")]
[Description("仅支持旧框架PlayableObject。创建实例前设置贴地检测参数，实体创建时生效；已存在的实例不会重新创建或修改贴地状态。")]
public class CreatePlayableObjectByTagWithGroundCheckNode : BasePlayableFlowNode
{
	[SerializeField]
	private string m_Tag;

	private ValueInput<bool> m_EnableGroundCheck;

	private ValueInput<bool> m_AddDistributeAoiWhenCreate;

	private FlowOutput m_FlowOutput;

	protected override void RegisterPorts()
	{
		base.RegisterPorts();
		AddFlowInput("创建", OnFlowCreate);
		m_FlowOutput = AddFlowOutput("Out");
		m_EnableGroundCheck = AddValueInput<bool>("启用贴地检测").SetDefaultAndSerializedValue(v: true);
		m_AddDistributeAoiWhenCreate = AddValueInput<bool>("玩法停止后仍存在");
	}

	private void OnFlowCreate(Flow flow)
	{
		PlayableUnit playable = Playable;
		if (playable == null)
		{
			return;
		}
		if (playable.useNewPlayableFramework)
		{
			MJLog.LogError("蓝图节点【{0}】仅支持旧框架PlayableObject，玩法id:{1}", GetType().Name, playable.id, ELogModule.Playable);
			return;
		}
		bool value = m_EnableGroundCheck.value;
		bool value2 = m_AddDistributeAoiWhenCreate.value;
		foreach (PlayableObject item in playable.FindAllPlayableObject())
		{
			if (item.tag != m_Tag)
			{
				continue;
			}
			AliveStateComponent component = item.GetComponent<AliveStateComponent>();
			if (component != null)
			{
				item.EnableGroundCheck = value;
				component.Create();
				if (value2)
				{
					playable.AddDistributedAoiItem(item);
				}
			}
		}
		m_FlowOutput.Call(flow);
	}
}
