using Azur.Gameplay.Log;
using Azur.Gameplay.Units.World;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("修改物件的VirtualState", 100)]
[Category("世界/通用/表现")]
[Description("修改物件的VirtualState")]
public class PlayEntityVirtualStates : WorldFlowNode
{
	private new EntityInput<EntityHandle> entity;

	private FlowOutput m_out;

	private FlowOutput m_finish;

	private FlowOutput m_canceled;

	private ValueInput<bool> m_forcePlay;

	private ValueInput<bool> m_pausePlay;

	private ValueInput<string> m_virtualStateObject;

	private WorldUnitVirtualStateComponent m_RegisteredComp;

	private int m_RegisteredCallbackKey;

	private string m_PendingStateName;

	protected override void RegisterPorts()
	{
		AddFlowInput("in", OnFlowInput);
		entity = AddEntityInput<EntityHandle>("目标Entity");
		m_out = AddFlowOutput("Out");
		m_finish = AddFlowOutput("Finish");
		m_canceled = AddFlowOutput("Canceled");
		m_forcePlay = AddValueInput<bool>("是否强制播放");
		m_pausePlay = AddValueInput<bool>("是否暂停播放");
		m_virtualStateObject = AddValueInput<string>("VirtualState Name");
	}

	protected override void OnStop()
	{
		UnregisterCallbacks();
		m_PendingStateName = null;
	}

	private void OnFlowInput(Flow flow)
	{
		if (entity.value == null || entity.value.entity.transform == null)
		{
			MJLog.LogError("蓝图 修改物件的VirtualState 传入entity为空");
			m_out.Call(flow);
			return;
		}
		WorldItemEntity worldItemEntity = entity.value.GetEntity<WorldItemEntity>();
		if (worldItemEntity == null)
		{
			m_out.Call(flow);
			return;
		}
		WorldUnit worldUnit = AzurWorld.worldUnitMgr.GetWorldUnit(worldItemEntity.worldData.worldUnitId);
		if (worldUnit == null)
		{
			m_out.Call(flow);
			return;
		}
		WorldUnitVirtualStateComponent component = worldUnit.GetComponent<WorldUnitVirtualStateComponent>();
		if (component == null)
		{
			MJLog.LogError("蓝图 修改物件的VirtualState entity上为挂载WorldUnitVirtualStateComponent 请检查");
			m_out.Call(flow);
			return;
		}
		EnsureCallbacksRegistered(component);
		m_PendingStateName = m_virtualStateObject.value;
		component.SetVirtualState(m_virtualStateObject.value, m_forcePlay.value);
		if (m_pausePlay.value && !component.CurrenPerformancesPaused)
		{
			component.PausePerformances();
		}
		else if (!m_pausePlay.value && component.CurrenPerformancesPaused)
		{
			component.ResumePerformances();
		}
		m_out.Call(flow);
	}

	private void EnsureCallbacksRegistered(WorldUnitVirtualStateComponent comp)
	{
		if (m_RegisteredComp == comp)
		{
			return;
		}
		UnregisterCallbacks();
		if (comp != null)
		{
			m_RegisteredCallbackKey = comp.RegisterCallbacks(OnPerformancesComplete, OnPerformancesCanceled);
			if (m_RegisteredCallbackKey != 0)
			{
				m_RegisteredComp = comp;
			}
		}
	}

	private void UnregisterCallbacks()
	{
		m_PendingStateName = null;
		if (m_RegisteredComp == null)
		{
			m_RegisteredCallbackKey = 0;
			return;
		}
		m_RegisteredComp.DeregisterCallbacks(m_RegisteredCallbackKey);
		m_RegisteredComp = null;
		m_RegisteredCallbackKey = 0;
	}

	private void OnPerformancesComplete(string controllerName, string stateName)
	{
		if (!string.IsNullOrEmpty(m_PendingStateName) && !(m_PendingStateName != stateName))
		{
			m_PendingStateName = null;
			m_finish.Call(default);
		}
	}

	private void OnPerformancesCanceled(string controllerName, string stateName)
	{
		if (!string.IsNullOrEmpty(m_PendingStateName) && !(m_PendingStateName != stateName))
		{
			m_PendingStateName = null;
			m_canceled.Call(default);
		}
	}
}
