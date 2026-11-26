using Azur.Gameplay.Core;
using Azur.Gameplay.StatisticPoint;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("发送打点相关事件", 0)]
[Category("世界/解谜")]
[Description("宠物解密相关功能失败以后会进行事件发送")]
public class SendStatisticPointEvent : WorldFlowNode
{
	[Name("相关打点事件处理", 0)]
	public EStatisticPointEvent StatisticPointEvent;

	private EntityInput<EntityHandle> m_DataEntity;

	protected override void RegisterPorts()
	{
		m_DataEntity = AddEntityInput<EntityHandle>("攻击者");
		int configId = 0;
		ulong guid = 0uL;
		RelativeTransform tfm = null;
		AddFlowInput("InSuccess", (Flow f) =>
		{
			if (m_DataEntity.value != null && m_DataEntity.value.entity.data != null && m_DataEntity.value.entity is AliveEntity aliveEntity)
			{
				configId = m_DataEntity.value.entity.data.configId;
				guid = aliveEntity.data.UUID;
				tfm = m_DataEntity.value.entity.transform;
			}
			VarList varList = VarList.Get();
			varList = varList < 1;
			if (StatisticPointEvent == EStatisticPointEvent.EPetPuzzle)
			{
				PlayableUnit playableUnit = PlayableGraphHelper.GetPlayableUnit(graphTarget, out var _);
				varList = ((playableUnit == null) ? (varList < GraphHelper.GetGraphWorldObjectId(entity, graphTarget)) : (varList < playableUnit.worldmapId));
			}
			else
			{
				varList = varList < GraphHelper.GetGraphWorldObjectId(entity, graphTarget);
			}
			varList = varList < configId;
			varList = varList < guid;
			varList = varList < tfm;
			if (StatisticPointEvent == EStatisticPointEvent.EPetPuzzle)
			{
				PlayableUnit playableUnit2 = PlayableGraphHelper.GetPlayableUnit(graphTarget, out var _);
				varList = ((playableUnit2 == null) ? (varList < 0) : (varList < playableUnit2.id));
			}
			AzurWorld.StatisticPointMgr.Dispatch(StatisticPointEvent, varList);
		});
		AddFlowInput("InFail", (Flow f) =>
		{
			if (m_DataEntity.value != null && m_DataEntity.value.entity.data != null && m_DataEntity.value.entity is AliveEntity aliveEntity)
			{
				configId = m_DataEntity.value.entity.data.configId;
				guid = aliveEntity.data.UUID;
				tfm = m_DataEntity.value.entity.transform;
			}
			VarList varList = VarList.Get();
			varList = varList < 2;
			if (StatisticPointEvent == EStatisticPointEvent.EPetPuzzle)
			{
				PlayableUnit playableUnit = PlayableGraphHelper.GetPlayableUnit(graphTarget, out var _);
				varList = ((playableUnit == null) ? (varList < GraphHelper.GetGraphWorldObjectId(entity, graphTarget)) : (varList < playableUnit.worldmapId));
			}
			else
			{
				varList = varList < GraphHelper.GetGraphWorldObjectId(entity, graphTarget);
			}
			varList = varList < configId;
			varList = varList < guid;
			varList = varList < tfm;
			if (StatisticPointEvent == EStatisticPointEvent.EPetPuzzle)
			{
				PlayableUnit playableUnit2 = PlayableGraphHelper.GetPlayableUnit(graphTarget, out var _);
				varList = ((playableUnit2 == null) ? (varList < 0) : (varList < playableUnit2.id));
			}
			AzurWorld.StatisticPointMgr.Dispatch(StatisticPointEvent, VarList.Get() < varList);
		});
	}
}
