using System.Collections.Generic;
using Azur.Gameplay.Log;
using Azur.Gameplay.WorldPlayable.RotateRing;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Azur.Gameplay.Graph.Blueprint.RotateRing;

[Color("007979")]
[Name("旋转石环机关 主控", 0)]
[Category("世界/玩法")]
[Description("旋转石环机关 主控")]
public class RotateRingMainNode : BasePlayableFlowNode
{
	private RotateRingModule m_PlayableModule;

	private Flow m_RotateFlow;

	private FlowOutput m_StartRotateOut;

	private FlowOutput m_RotateCompleteOut;

	private FlowOutput m_RotateCorrectOut;

	private FlowOutput m_RotateAllCorrectOut;

	private ValueInput<int> m_AddInteractObjId;

	private ValueInput<EntityHandle> m_AddInteractEntity;

	private ValueInput<int> m_RotateEntityId;

	private ValueInput<int> m_OtherRotateRingId;

	private ValueInput<int> m_OtherRotateCtrlId;

	private int m_RingId;

	private int m_CtrlId;

	private bool m_StateChanged;

	private Dictionary<int, int> m_EntityObjIds;

	private RotateRingItem m_RotateItem;

	protected void Init()
	{
		m_PlayableModule = GetOrAddModule<RotateRingModule>();
		m_RotateItem = null;
		m_EntityObjIds = new Dictionary<int, int>();
	}

	protected override void RegisterPorts()
	{
		base.RegisterPorts();
		AddFlowInput("添加交互完成", OnAddInteract);
		AddFlowInput("开始旋转", StartRotate);
		AddFlowInput("外部控制旋转", OtherStartRotate);
		m_AddInteractObjId = AddValueInput<int>("添加交互的玩法对象ID");
		m_AddInteractEntity = AddValueInput<EntityHandle>("添加交互的Entity");
		m_RotateEntityId = AddValueInput<int>("触发交互的EntityId");
		m_OtherRotateCtrlId = AddValueInput<int>("外部触发旋转的机关ID/Index");
		m_OtherRotateRingId = AddValueInput<int>("外部触发旋转的石环ID/Index");
		m_StartRotateOut = AddFlowOutput("旋转开始");
		m_RotateCompleteOut = AddFlowOutput("旋转完成");
		m_RotateCorrectOut = AddFlowOutput("旋转正确");
		m_RotateAllCorrectOut = AddFlowOutput("旋转全部正确");
		AddValueOutput("旋转石环Id/Index", () => m_RingId);
		AddValueOutput("控制机关Id/Index", () => m_CtrlId);
		AddValueOutput("旋转石环状态改变", () => m_StateChanged);
	}

	private void OnAddInteract(Flow f)
	{
		Init();
		m_EntityObjIds.set_Item(m_AddInteractEntity.value.entity.data.entityId, m_AddInteractObjId.value);
	}

	private void StartRotate(Flow f)
	{
		if (m_PlayableModule == null || m_RotateItem != null)
		{
			return;
		}
		if (!m_EntityObjIds.TryGetValue(m_RotateEntityId.value, out var value))
		{
			MJLog.LogError("旋转石环机关玩法：未找到对应的机关ID：{0}", m_RotateEntityId.value, ELogModule.Playable);
			return;
		}
		RotateRingItem ringByCtrl = m_PlayableModule.GetRingByCtrl(value);
		if (ringByCtrl == null)
		{
			MJLog.LogError("旋转石环机关玩法：未找到机关对应的石环数据，机关ID：{0}。", value, ELogModule.Playable);
			return;
		}
		ExecRotate(f, ringByCtrl, value);
		m_StartRotateOut?.Call(m_RotateFlow);
	}

	private void OtherStartRotate(Flow f)
	{
		if (m_PlayableModule == null || m_RotateItem != null)
		{
			return;
		}
		int value = m_OtherRotateCtrlId.value;
		if (value >= 0)
		{
			RotateRingItem ringByCtrl = m_PlayableModule.GetRingByCtrl(value);
			if (ringByCtrl != null)
			{
				ExecRotate(f, ringByCtrl, value);
			}
		}
		else
		{
			RotateRingItem ringItem = m_PlayableModule.GetRingItem(m_OtherRotateRingId.value);
			if (ringItem != null)
			{
				ExecRotate(f, ringItem, value);
			}
		}
		m_StartRotateOut?.Call(m_RotateFlow);
	}

	private void ExecRotate(Flow f, RotateRingItem ringItem, int ctrlId)
	{
		m_CtrlId = ctrlId;
		m_RotateFlow = f;
		m_StateChanged = ringItem.GetCorrectIndex() > -1;
		ringItem.InitRotateRT(Playable);
		ringItem.StartRotate(ctrlId);
		m_RotateItem = ringItem;
		if (m_RotateItem != null)
		{
			flowGraph.StartRunning(this);
		}
		m_RingId = ringItem.Id;
	}

	protected override void OnUpdate(float deltaTime)
	{
		base.OnUpdate(deltaTime);
		if (m_RotateItem != null && m_RotateItem.TickRotate(deltaTime, out var correctIndex))
		{
			OnRotateComplete(m_RotateItem.Id, correctIndex);
		}
	}

	private void OnRotateComplete(int ringId, int correctIndex)
	{
		m_RingId = ringId;
		m_CtrlId = m_RotateItem.ctrlId;
		m_RotateCompleteOut?.Call(m_RotateFlow);
		m_RotateItem = null;
		flowGraph.StopRunning(this);
		if (correctIndex > -1)
		{
			m_RotateCorrectOut?.Call(m_RotateFlow);
			if (m_PlayableModule.AllCorrect())
			{
				m_RotateAllCorrectOut?.Call(m_RotateFlow);
			}
		}
	}
}
