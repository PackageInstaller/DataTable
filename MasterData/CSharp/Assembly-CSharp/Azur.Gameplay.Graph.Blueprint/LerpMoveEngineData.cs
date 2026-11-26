using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("【物体寻路】 插值移动引擎", 0)]
[Category("世界/通用/entity")]
[Description("【物体寻路】 插值移动引擎")]
public class LerpMoveEngineData : WorldFlowNode
{
	[Name("移动时间", 0)]
	private ValueInput<float> m_Duration;

	[Name("插值方式", 0)]
	public BBParameter<EEaseInOutType> m_LerpStyle = EEaseInOutType.EaseInOut;

	protected override void RegisterPorts()
	{
		m_Duration = AddValueInput<float>("移动时间");
		m_Duration.SetDefaultAndSerializedValue(3f);
		AddValueOutput("out", GetData);
	}

	private ItemMoveNode.MoveEngineInputData GetData()
	{
		return new ItemMoveNode.MoveEngineInputData
		{
			type = ItemMoveConst.EItemMoveEngineType.MoveByTime,
			data = new LerpMoveEngineInitData
			{
				LerpTime = m_Duration.value,
				LerpStyle = m_LerpStyle.value
			}
		};
	}
}
