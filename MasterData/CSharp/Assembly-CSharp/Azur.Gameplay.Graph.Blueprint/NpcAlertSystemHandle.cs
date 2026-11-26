using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("操作NpcEntity警戒系统", 0)]
[Category("世界/通用")]
[Description("按照一定参数操作entity警戒系统")]
public class NpcAlertSystemHandle : WorldFlowNode
{
	private FlowOutput m_Output;

	private ValueInput<bool> m_IsActivate;

	private ValueInput<EntityHandle> m_Entity;

	private bool m_HandleSuccess;

	private ValueOutput<bool> m_Success;

	[Name("绝对区域半径", 0)]
	public BBParameter<float> strongAlertRadius;

	[Name("视线距离", 0)]
	public BBParameter<float> weakAlertRadius;

	[Name("视线角度", 0)]
	public BBParameter<float> weakAlertAngle;

	[Name("警戒范围高度", 0)]
	public BBParameter<float> alertHeight;

	[Name("警戒保留时间", 0)]
	public BBParameter<float> alertValueKeepTime;

	[Name("警戒范围内警戒值增幅", 0)]
	public BBParameter<float> weakAlertValueAdd;

	[Name("绝对区域内警戒值增幅", 0)]
	public BBParameter<float> strongAlertValueAdd;

	[Name("一般情况下警戒值降幅", 0)]
	public BBParameter<float> commonAlertValueDel;

	[Name("强警戒临界值", 0)]
	public BBParameter<float> strongAlertValueEdge;

	[Name("警戒Hud模式", 0)]
	public BBParameter<EAlertHudShowMode> hudShowMode;

	protected override void RegisterPorts()
	{
		AddFlowInput("In", OnFlowInput);
		m_Output = AddFlowOutput("Out");
		m_IsActivate = AddValueInput<bool>("是否开启");
		m_Entity = AddValueInput<EntityHandle>("NpcEntity");
		m_Success = AddValueOutput("Success", () => m_HandleSuccess);
	}

	private void OnFlowInput(Flow flow)
	{
		m_HandleSuccess = false;
		NpcEntity npcEntity = m_Entity.value.entity as NpcEntity;
		if (npcEntity == null)
		{
			npcEntity = graph.entity.entity as NpcEntity;
		}
		if (npcEntity == null)
		{
			m_Output.Call(flow);
			return;
		}
		NpcAlertSystemHandleArgs npcAlertSystemHandleArgs = ClassManager.Get<NpcAlertSystemHandleArgs>();
		npcAlertSystemHandleArgs.isActivate = m_IsActivate.value;
		if (npcAlertSystemHandleArgs.isActivate)
		{
			npcAlertSystemHandleArgs.strongAlertRadius = strongAlertRadius.value;
			npcAlertSystemHandleArgs.weakAlertRadius = weakAlertRadius.value;
			npcAlertSystemHandleArgs.weakAlertAngle = weakAlertAngle.value;
			npcAlertSystemHandleArgs.alertHeight = alertHeight.value;
			npcAlertSystemHandleArgs.alertValueKeepTime = alertValueKeepTime.value;
			npcAlertSystemHandleArgs.weakAlertValueAdd = weakAlertValueAdd.value;
			npcAlertSystemHandleArgs.strongAlertValueAdd = strongAlertValueAdd.value;
			npcAlertSystemHandleArgs.commonAlertValueDel = commonAlertValueDel.value;
			npcAlertSystemHandleArgs.strongAlertValueEdge = strongAlertValueEdge.value;
			npcAlertSystemHandleArgs.showMode = hudShowMode.value;
		}
		npcEntity.Transmit(ETransmitType.HandleNpcAlertSystem, npcAlertSystemHandleArgs);
		ClassManager.Free(npcAlertSystemHandleArgs);
		m_HandleSuccess = true;
		m_Output.Call(flow);
	}
}
