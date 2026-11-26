using Azur.Gameplay.World.Service.Map;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("玩法结束", 0)]
[Category("世界/玩法")]
[Description("解密或机关玩法结束后，提交成功或者失败结果，RewardResult就是不仅会提交结果 还会下发奖励 \n SuccessResult 会自动添加完成状态")]
public class ResultProcessingUpload : WorldFlowNode
{
	private FlowInput m_failedResult;

	private FlowInput m_successResult;

	private FlowInput m_rewardResult;

	private FlowOutput m_failedOver;

	private EntityInput<EntityHandle> m_inputEntity;

	private ValueInput<uint> m_ResultData;

	protected override void RegisterPorts()
	{
		m_successResult = AddFlowInput("SuccessResult", OnInputSuccessResult);
		m_failedResult = AddFlowInput("FailedResult", OnInputFailedResult);
		m_rewardResult = AddFlowInput("RewardResult", OnInputRewardResult);
		m_failedOver = AddFlowOutput("Failed Event");
		m_inputEntity = AddEntityInput<EntityHandle>("Drop Entity");
		m_ResultData = AddValueInput<uint>("结算数据(如果有)");
	}

	private void OnInputSuccessResult(Flow f)
	{
		if (graphTarget != null && graphTarget is ICommonStateBinder commonStateBinder)
		{
			commonStateBinder.SetStateComplete(complete: true);
		}
	}

	private void OnInputFailedResult(Flow f)
	{
		m_failedOver.Call(f);
	}

	private void OnInputRewardResult(Flow f)
	{
		if (graphTarget != null)
		{
			int worldObjectId = 0;
			EntityHandle value = m_inputEntity.value;
			if (graphTarget != null)
			{
				PlayableUnit playableUnit = PlayableGraphHelper.GetPlayableUnit(graphTarget, out var _);
				if (playableUnit != null)
				{
					int entityId = 0;
					if (value?.entity.data != null)
					{
						entityId = value.entity.data.entityId;
					}
					PlayableUnitHelper.SetPlayableUnitFinish(playableUnit, entityId, null, m_ResultData.value);
					return;
				}
			}
			if (value == null)
			{
				AzurWorld.service.map.TryInteractObject(worldObjectId);
			}
			else
			{
				AzurWorld.service.map.TryInteractObject(worldObjectId, value.entity.data.entityId);
			}
		}
		else if (m_inputEntity.value != null)
		{
			EntityHandle value2 = m_inputEntity.value;
			int worldObjectId2 = 0;
			if (value2.entity is WorldEntity worldEntity)
			{
				worldObjectId2 = worldEntity.worldData.worldMapId;
			}
			AzurWorld.service.map.TryInteractObject(worldObjectId2, value2.entity.data.entityId);
		}
		else
		{
			OnInputSuccessResult(f);
		}
	}
}
