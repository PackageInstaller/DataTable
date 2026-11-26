using Azur.Gameplay.Units.World;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using Protocal.Cs;
using Protocal.ProtoID;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("打开修复消耗ui", 0)]
[Category("世界/通用/UI")]
[Description("打开通用消耗UI")]
public class OpenRepairUI : WorldFlowNode
{
	[Name("道具收集表id", 0)]
	public BBParameter<int> repairId;

	[Name("物件id", 0)]
	public BBParameter<int> repairMapId;

	[Name("弹窗Title", 0)]
	public BBParameter<string> repairTitle;

	[Name("弹窗Content", 0)]
	public BBParameter<string> repairContent;

	[Name("不发消耗道具协议", 0)]
	public BBParameter<bool> isNotConsumeItem;

	private Flow m_Flow;

	private FlowOutput m_SuccessOutput;

	private FlowOutput m_FailOutput;

	public ValueInput<EntityHandle> m_RewardDropPosEntity;

	protected override void RegisterPorts()
	{
		m_SuccessOutput = AddFlowOutput("Success");
		m_FailOutput = AddFlowOutput("Fail");
		m_RewardDropPosEntity = AddValueInput<EntityHandle>("奖励掉落位置entity");
		AddFlowInput("In", OnFlowInput);
	}

	private void OnFlowInput(Flow flow)
	{
		if (repairId.value == 0)
		{
			m_FailOutput.Call(flow);
		}
		else
		{
			WorldAdapter.ShowItemRepairUI(repairId.value, repairTitle?.value, repairContent?.value, SuccessCallback, CancelCallback);
		}
	}

	private void SuccessCallback()
	{
		if (isNotConsumeItem != null && isNotConsumeItem.value)
		{
			m_SuccessOutput.Call(m_Flow);
			return;
		}
		CSWorldMapCommonRepair cSWorldMapCommonRepair = ProtoFactory.Get<CSWorldMapCommonRepair>();
		cSWorldMapCommonRepair.repairId = (uint)repairId.value;
		cSWorldMapCommonRepair.objId = (uint)repairMapId.value;
		AzurWorld.WorldMapMgr.GetWorldMapUnit(repairMapId.value)?.GetComponent<RepairItemStateComponent>()?.MarkRepairTriggered();
		AzurWorld.service.net.SendMessage(CSProtoIDType.CSProtoWorldCommonRepair, cSWorldMapCommonRepair, (int c, object o) =>
		{
			if (c != 0)
			{
				m_FailOutput.Call(m_Flow);
			}
			else
			{
				if (o is SCWorldMapCommonRepair { rewards: not null } sCWorldMapCommonRepair)
				{
					EntityHandle entityHandle = m_RewardDropPosEntity?.value ?? entity;
					if (entityHandle == null)
					{
						return;
					}
					AzurWorld.DropItemMgr.DropReward(entityHandle.entity.transform.position, sCWorldMapCommonRepair.rewards);
				}
				m_SuccessOutput.Call(m_Flow);
			}
		});
	}

	private void CancelCallback()
	{
		m_FailOutput.Call(m_Flow);
	}
}
