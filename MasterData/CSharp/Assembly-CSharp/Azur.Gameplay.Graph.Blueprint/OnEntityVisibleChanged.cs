using System;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Azur.Gameplay.Graph.Blueprint;

[Serializable]
[Name("Entity显隐状态变化时", 0)]
[Category("世界/通用/entity")]
[Description("当目标Entity的显隐状态变化时触发")]
public class OnEntityVisibleChanged : WorldEventNode
{
	public bool manualRegister;

	private FlowOutput m_OnLogicVisible;

	private FlowOutput m_OnLogicInvisible;

	private FlowOutput m_OnViewVisible;

	private FlowOutput m_OnViewInvisible;

	private EntityInput<EntityHandle> m_TargetEntity;

	private bool m_HasRegistered;

	protected override void RegisterPorts()
	{
		m_TargetEntity = AddEntityInput<EntityHandle>("Entity");
		m_OnLogicVisible = AddFlowOutput("逻辑显示时");
		m_OnLogicInvisible = AddFlowOutput("逻辑隐藏时");
		m_OnViewVisible = AddFlowOutput("表现显示时");
		m_OnViewInvisible = AddFlowOutput("表现隐藏时");
		AddFlowInput("注册", OnRegisterFlowIn);
		AddFlowInput("解注册", OnRegisterFlowIn);
	}

	protected override void OnStart()
	{
		if (!manualRegister)
		{
			RegisterVisibleCallback();
		}
	}

	protected override void OnStop()
	{
		UnregisterVisibleCallback();
	}

	private void OnRegisterFlowIn(Flow f)
	{
		RegisterVisibleCallback();
	}

	private void RegisterVisibleCallback()
	{
		if (!m_HasRegistered)
		{
			AliveEntity aliveEntity = m_TargetEntity?.value?.GetEntity<AliveEntity>();
			if (aliveEntity != null)
			{
				m_HasRegistered = true;
				aliveEntity.handler.AddOnLogicActiveChangeHandler(OnLogicVisibleChanged);
				aliveEntity.handler.AddOnShowActiveChangeHandler(OnViewVisibleChanged);
			}
		}
	}

	private void OnUnregisterFlowIn(Flow f)
	{
		UnregisterVisibleCallback();
	}

	private void UnregisterVisibleCallback()
	{
		if (m_HasRegistered)
		{
			AliveEntity aliveEntity = m_TargetEntity?.value?.GetEntity<AliveEntity>();
			if (aliveEntity != null)
			{
				aliveEntity.handler.RemoveOnLogicActiveChangeHandler(OnLogicVisibleChanged);
				aliveEntity.handler.RemoveOnShowActiveChangeHandler(OnViewVisibleChanged);
			}
		}
	}

	private void OnLogicVisibleChanged(bool active)
	{
		if (active)
		{
			m_OnLogicVisible?.Call(default);
		}
		else
		{
			m_OnLogicInvisible?.Call(default);
		}
	}

	private void OnViewVisibleChanged(bool active, int entityId)
	{
		if (active)
		{
			m_OnViewVisible?.Call(default);
		}
		else
		{
			m_OnViewInvisible?.Call(default);
		}
	}
}
