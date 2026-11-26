using Azur.Gameplay.WorldPlayable;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("操作玩法阶段", 0)]
[Category("世界/玩法流程")]
[Description("操作玩法阶段,包括切入、退出等")]
public class HandlePlayableStageNode : BasePlayableStageNode
{
	public enum EHandleType
	{
		[InspectorName("切入")]
		ChangeInto,
		[InspectorName("退出")]
		Exit
	}

	[Name("操作模式", 0)]
	[GatherPortsCallback]
	public EHandleType handleType;

	private int m_DynamicStageId;

	private FlowOutput m_Out;

	private FlowOutput m_OnChangeIntoFail;

	public override string name
	{
		get
		{
			if (handleType == EHandleType.ChangeInto)
			{
				if (selectMode == EStageSelectMode.StageType)
				{
					return "切入指定类型玩法阶段";
				}
				if (selectMode == EStageSelectMode.StageId)
				{
					return "切入指定id玩法阶段";
				}
			}
			if (handleType == EHandleType.Exit)
			{
				return "退出当前玩法阶段";
			}
			return "操作玩法阶段";
		}
	}

	protected override void RegisterPorts()
	{
		AddFlowInput("In", OnFlowInput);
		m_Out = AddFlowOutput("out");
		if (handleType == EHandleType.ChangeInto)
		{
			m_OnChangeIntoFail = AddFlowOutput("切入失败时");
		}
	}

	protected override void OnStop()
	{
		m_DynamicStageId = 0;
	}

	private void OnFlowInput(Flow f)
	{
		switch (handleType)
		{
		case EHandleType.ChangeInto:
			ChangeIntoTargetStage(f);
			break;
		case EHandleType.Exit:
			ExitCurStage();
			break;
		}
		m_Out.Call(f);
	}

	private void ChangeIntoTargetStage(Flow f)
	{
		PlayableUnit playable = Playable;
		if (playable == null)
		{
			return;
		}
		bool flag = false;
		PlayableStageController component = playable.GetComponent<PlayableStageController>();
		if (component != null)
		{
			int num = targetId?.value ?? 0;
			PlayableStage runningStage = component.runningStage;
			if (runningStage != null && !runningStage.isRunning)
			{
				m_OnChangeIntoFail.Call(f);
				return;
			}
			if (SelectMode == EStageSelectMode.StageType)
			{
				if (!component.TryGetTypeDefaultStage(num, out var _))
				{
					if (m_DynamicStageId == 0)
					{
						m_DynamicStageId = component.GetOrAddDynamicStage(num);
					}
					if (m_DynamicStageId != 0)
					{
						component.SetStageTypeDefaultStageId(num, m_DynamicStageId);
					}
				}
				flag = component.ChangeIntoStageByType(num, out var _);
			}
			else if (SelectMode == EStageSelectMode.StageId)
			{
				flag = component.ChangeIntoStage(num);
			}
		}
		if (!flag)
		{
			m_OnChangeIntoFail.Call(f);
		}
	}

	private void ExitCurStage()
	{
		PlayableUnit playable = Playable;
		if (playable == null)
		{
			return;
		}
		PlayableStageController component = playable.GetComponent<PlayableStageController>();
		if (component == null)
		{
			return;
		}
		if (targetId == null || targetId.value == 0)
		{
			component.ExitStage();
		}
		else if (targetId.value != 0)
		{
			if (SelectMode == EStageSelectMode.StageType)
			{
				component.ExitStageByType(targetId.value);
			}
			else if (SelectMode == EStageSelectMode.StageId)
			{
				component.ExitStage(targetId.value);
			}
		}
	}
}
