using Azur.Gameplay.Log;
using Azur.Gameplay.WorldPlayable;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Protocal.Cs;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("设置玩法完成额外数据", 0)]
[Category("世界/玩法")]
[Description("设置玩法完成时的额外数据，供后端逻辑使用")]
public class SetPlayableFinishExtraContext : WorldFlowNode
{
	[Name("结算额外数据类型", 0)]
	[GatherPortsCallback]
	public EFinishExtraContextType finishExtraContextType;

	private FlowOutput m_Out;

	[Name("解谜奇波entity", 0)]
	private ValueInput<EntityHandle> m_PuzzleKiboEntity;

	[Name("解谜属性", 0)]
	private ValueInput<int> m_PuzzleAttr;

	protected override void RegisterPorts()
	{
		AddFlowInput("In", OnFlowInput);
		m_Out = AddFlowOutput("Out");
		if (finishExtraContextType == EFinishExtraContextType.KiboPuzzle)
		{
			m_PuzzleKiboEntity = AddValueInput<EntityHandle>("解谜奇波Entity");
			m_PuzzleAttr = AddValueInput<int>("解谜属性");
		}
	}

	private void OnFlowInput(Flow flow)
	{
		PlayableUnit playableUnit = PlayableGraphHelper.GetPlayableUnit(graphTarget, out var _);
		if (playableUnit == null || finishExtraContextType == EFinishExtraContextType.None)
		{
			m_Out.Call(flow);
			return;
		}
		ExtraSyncContext extraSyncContext = ClassManager.Get<ExtraSyncContext>();
		if (finishExtraContextType == EFinishExtraContextType.KiboPuzzle)
		{
			extraSyncContext.contextType = ExtContextType.EctQiboPuzzle;
			extraSyncContext.extraInt = m_PuzzleAttr.value;
			PetData petData = m_PuzzleKiboEntity.value?.GetEntity<PetEntity>()?.data;
			if (petData != null)
			{
				extraSyncContext.extraLong = petData.UUID;
			}
			else
			{
				MJLog.LogError("设置玩法额外结算信息时获取奇波解谜攻击者entity失败!玩法id:{0}", playableUnit.id, ELogModule.Playable);
			}
			playableUnit.SetFinishExtraContext(extraSyncContext);
		}
		m_Out.Call(flow);
	}
}
