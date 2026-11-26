using Azur.Gameplay.World.Service.Map;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("强制结算", 0)]
[Category("世界/世界物体")]
[Description("强制将物件调整到结束状态，直接将物件的结束消息发给服务器，TriggerOver")]
public class ForceCompleteUpload : WorldFlowNode
{
	private FlowInput m_rewardResult;

	private EntityInput<EntityHandle> m_inputEntity;

	private ValueInput<uint> m_ResultData;

	protected override void RegisterPorts()
	{
		m_rewardResult = AddFlowInput("Result", OnInputRewardResult);
		m_inputEntity = AddEntityInput<EntityHandle>("Target Entity");
		m_ResultData = AddValueInput<uint>("结算数据(如果有)");
	}

	private void OnInputRewardResult(Flow f)
	{
		if (graphTarget != null && graphTarget is IDynamicContent dynamicContent)
		{
			int num = 0;
			EntityHandle value = m_inputEntity.value;
			num = dynamicContent.ContainerObjId;
			ObjectServerData serverData = AzurWorld.service.map.GetServerData(num);
			if (serverData == null || !serverData.complete)
			{
				if (value == null)
				{
					AzurWorld.service.map.TryInteractObject(num);
				}
				else
				{
					AzurWorld.service.map.TryInteractObject(num, value.entity.data.entityId);
				}
			}
			return;
		}
		if (graphTarget != null)
		{
			PlayableUnit playableUnit = PlayableGraphHelper.GetPlayableUnit(graphTarget, out var _);
			if (playableUnit != null)
			{
				int entityId = 0;
				if (m_inputEntity.value?.entity?.data != null)
				{
					entityId = m_inputEntity.value.entity.data.entityId;
				}
				PlayableUnitHelper.SetPlayableUnitFinish(playableUnit, entityId, PlayableCallback, m_ResultData.value);
				return;
			}
		}
		if (m_inputEntity.value != null)
		{
			EntityHandle value2 = m_inputEntity.value;
			int num2 = 0;
			if (value2.entity is WorldEntity worldEntity)
			{
				num2 = worldEntity.worldData.worldMapId;
			}
			ObjectServerData serverData2 = AzurWorld.service.map.GetServerData(num2);
			if (serverData2 == null || !serverData2.complete)
			{
				AzurWorld.service.map.TryInteractObject(num2, value2.entity.data.entityId);
			}
		}
	}

	private void PlayableCallback(PlayableUnit u, WorldConst.EPlayableState s)
	{
	}
}
