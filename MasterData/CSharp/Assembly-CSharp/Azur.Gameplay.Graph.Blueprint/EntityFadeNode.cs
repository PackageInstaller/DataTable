using Lens.Framework.Avatar;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("Entity渐隐渐显", 0)]
[Category("世界/通用/表现")]
[Description("Entity渐隐/渐显，使用WorldHelper.FadeOutEntity和FadeInEntity")]
public class EntityFadeNode : WorldUpdatableFlowNode
{
	[Name("是否销毁(仅FadeOut)", 0)]
	public BBParameter<bool> isDestroy;

	[Name("隐藏原因(仅FadeOut)", 0)]
	public BBParameter<EEntityHideSource> hideReason;

	private ValueInput<EntityHandle> m_Entity;

	private ValueInput<float> m_Duration;

	private FlowOutput m_Out;

	private RenderBevAgent m_RenderBev;

	private Flow m_PendingFlow;

	private float m_FadeDuration;

	private float m_FadeElapsed;

	private bool m_IsFading;

	private ERenderLayer m_RenderLayer = ERenderLayer.Timeline;

	protected override void RegisterPorts()
	{
		m_Entity = AddValueInput<EntityHandle>("Entity");
		m_Duration = AddValueInput<float>("Fade时间").SetDefaultAndSerializedValue(2f);
		AddFlowInput("FadeIn", OnFadeIn);
		AddFlowInput("FadeOut", OnFadeOut);
		m_Out = AddFlowOutput("Out");
	}

	private void OnFadeIn(Flow f)
	{
		EntityHandle value = m_Entity.value;
		if (value == null || !value.IsValid())
		{
			m_Out.Call(f);
			return;
		}
		float value2 = m_Duration.value;
		WorldHelper.FadeInEntity(value, value2, () =>
		{
			m_Out.Call(f);
		});
	}

	private void OnFadeOut(Flow f)
	{
		EntityHandle value = m_Entity.value;
		if (value == null || !value.IsValid())
		{
			m_Out.Call(f);
			return;
		}
		if (!(value.entity is AliveEntity aliveEntity))
		{
			m_Out.Call(f);
			return;
		}
		m_RenderBev = aliveEntity.avatarBehaviour.renderBev;
		m_PendingFlow = f;
		m_FadeDuration = m_Duration.value;
		m_FadeElapsed = 0f;
		m_IsFading = true;
		m_RenderBev.ApplyFade(1f, m_RenderLayer);
		StartUpdateRunning();
	}

	protected override void OnUpdate(float deltaTime)
	{
		m_FadeElapsed += deltaTime;
		float num = m_FadeElapsed / m_FadeDuration;
		if (num >= 1f)
		{
			m_RenderBev.ApplyFade(0f, m_RenderLayer);
			StopUpdateRunning();
			m_RenderBev = null;
			m_IsFading = false;
			Flow pendingFlow = m_PendingFlow;
			m_PendingFlow = default;
			m_Out.Call(pendingFlow);
		}
		else
		{
			m_RenderBev.ApplyFade(1f - num, m_RenderLayer);
		}
	}

	protected override void OnStop()
	{
		base.OnStop();
		m_RenderBev = null;
		m_PendingFlow = default;
		m_IsFading = false;
	}
}
