using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Log;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("切换表现状态", 0)]
[Category("世界/通用/表现")]
[Description("切换物件表现状态")]
public class SwitchPerformStateNode : WorldFlowNode
{
	private FlowInput m_FlowInput;

	private FlowOutput m_FlowOutput;

	private FlowOutput m_FinishOutput;

	private List<FlowOutput> m_EventOutputs = new List<FlowOutput>();

	private FlowOutput m_AnyEventTriggerOutput;

	private ValueInput<string> m_PlayerName;

	private ValueInput<string> m_StateName;

	private ValueInput<bool> m_IsImmediately;

	[GatherPortsCallback]
	[Name("事件名称", 0)]
	public List<string> m_EventNameList = new List<string>();

	private Flow m_Flow;

	private IItemPlayer m_CurrentItemPlayer;

	private string m_CurrentItemPlayerStateName;

	private bool m_IsSwitchingState;

	protected override void RegisterPorts()
	{
		m_PlayerName = AddValueInput<string>("播放器名称");
		m_StateName = AddValueInput<string>("状态名称").SetDefaultAndSerializedValue("[Init]");
		m_IsImmediately = AddValueInput<bool>("是否立即切换").SetDefaultAndSerializedValue(v: false);
		m_FlowInput = AddFlowInput("In", OnFlowInput);
		m_FlowOutput = AddFlowOutput("Out");
		m_FinishOutput = AddFlowOutput("切换结束");
		m_AnyEventTriggerOutput = AddFlowOutput("任意事件触发");
		for (int i = 0; i < m_EventNameList.Count; i++)
		{
			m_EventOutputs.Add(AddFlowOutput($"Event {m_EventNameList.get_Item(i)}"));
		}
	}

	private void OnFlowInput(Flow f)
	{
		m_Flow = f;
		if (!InitItemPlayer())
		{
			return;
		}
		m_IsSwitchingState = false;
		if (m_IsImmediately.value)
		{
			PlayItemState(m_StateName.value);
		}
		else
		{
			string currentState = m_CurrentItemPlayer.GetCurrentState();
			if (!PlayItemState(currentState + m_StateName.value))
			{
				PlayItemState(m_StateName.value);
			}
			else
			{
				m_IsSwitchingState = true;
			}
		}
		m_FlowOutput.Call(m_Flow);
	}

	private bool InitItemPlayer()
	{
		if (!(aliveEntity is WorldEntity worldEntity))
		{
			return false;
		}
		if (!worldEntity.worldData.WorldItemContrl)
		{
			return false;
		}
		IItemPlayer itemPlayer = worldEntity.worldData.WorldItemContrl.GetItemPlayer(m_PlayerName.value);
		if (m_CurrentItemPlayer != itemPlayer)
		{
			RecycleItemPlayer();
		}
		m_CurrentItemPlayer = itemPlayer;
		return true;
	}

	private bool PlayItemState(string stateName)
	{
		if (m_CurrentItemPlayer == null)
		{
			return false;
		}
		if (m_CurrentItemPlayerStateName == stateName)
		{
			return true;
		}
		if (!m_CurrentItemPlayer.HasState(stateName))
		{
			MJLog.LogError("{0}未找到{1}的状态", entity, m_StateName.value);
			return false;
		}
		m_CurrentItemPlayer.ClearItemPlayerEvent(m_CurrentItemPlayerStateName);
		m_CurrentItemPlayerStateName = stateName;
		m_CurrentItemPlayer.RegisterItemPlayerEvent(stateName, EWorldItemPlayerEventType.PlayEnd, OnItemPlayerStateFinish);
		m_CurrentItemPlayer.RegisterItemPlayerEvent(stateName, EWorldItemPlayerEventType.EventStart, OnItemPlayerEventCall);
		m_CurrentItemPlayer.StopAll();
		m_CurrentItemPlayer.Play(stateName);
		return true;
	}

	private void RecycleItemPlayer()
	{
		if (m_CurrentItemPlayer != null)
		{
			m_CurrentItemPlayer.ClearItemPlayerEvent(m_CurrentItemPlayerStateName);
			m_CurrentItemPlayer = null;
			m_CurrentItemPlayerStateName = null;
		}
	}

	private void OnItemPlayerEventCall(EWorldItemPlayerEventType eventType, VarList varList)
	{
		string item = varList.GetString(0);
		m_AnyEventTriggerOutput.Call(m_Flow);
		int num = m_EventNameList.IndexOf(item);
		if (num >= 0)
		{
			m_EventOutputs.get_Item(num).Call(m_Flow);
		}
	}

	private void OnItemPlayerStateFinish(EWorldItemPlayerEventType eventType, VarList varList)
	{
		if (m_IsSwitchingState)
		{
			m_IsSwitchingState = false;
			PlayItemState(m_StateName.value);
		}
		else
		{
			RecycleItemPlayer();
		}
		m_FinishOutput.Call(m_Flow);
	}
}
