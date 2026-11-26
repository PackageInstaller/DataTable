using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.Graph.Blueprint;

[Color("87CEEB")]
[Name("【挑战目标】 刷新数量挑战目标", 0)]
[Category("WorldNodes/Functions/挑战目标")]
[Description("【挑战目标】 刷新数量挑战目标")]
public class UpdateChallengeTarget : ChallengeTargetFlowNode
{
	[Name("挑战目标序号", 0)]
	public BBParameter<int> ItemIdx;

	private ValueInput<int> m_DeltaNum;

	private ValueInput<bool> m_UseNewNum;

	private ValueInput<int> m_NewNum;

	protected override void RegisterPorts()
	{
		AddFlowInput("In", OnInput);
		m_DeltaNum = AddValueInput<int>("增加数量");
		m_DeltaNum.SetDefaultAndSerializedValue(1);
		m_UseNewNum = AddValueInput<bool>("使用覆盖值").SetDefaultAndSerializedValue(v: false);
		m_NewNum = AddValueInput<int>("覆盖值").SetDefaultAndSerializedValue(0);
		AddValueOutput("new value", () =>
		{
			int idByIndex = ChallengeHandle.GetIdByIndex(ItemIdx.value);
			return ChallengeHandle.FindItem<ChallengeItemCounter>(idByIndex)?.CurrentNum ?? 0;
		});
	}

	private void OnInput(Flow f)
	{
		int idByIndex = ChallengeHandle.GetIdByIndex(ItemIdx.value);
		ChallengeHandle.UpdateItemData(new ChallengeItemCounterUpdateData
		{
			Id = idByIndex,
			DeltaNum = m_DeltaNum.value,
			UseNewNum = m_UseNewNum.value,
			NewNum = ((m_NewNum != null) ? m_NewNum.value : 0)
		});
	}
}
