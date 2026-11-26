using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("设置奇波表情", 0)]
[Category("世界/通用/表现")]
[Description("设置奇波表情")]
public class SetKiBoExpression : WorldUpdatableFlowNode
{
	public EmoteIndexType emoteIndexType;

	private EntityInput<EntityHandle> m_TargetEntity;

	private ValueInput<float> m_DurationInput;

	private FlowInput m_In;

	private FlowOutput m_Out;

	private FlowOutput m_OnComplete;

	private float m_Timer;

	private float m_Duration;

	protected override void RegisterPorts()
	{
		m_In = AddFlowInput("In", OnInput);
		m_Out = AddFlowOutput("Out");
		m_OnComplete = AddFlowOutput("OnComplete");
		m_TargetEntity = AddEntityInput<EntityHandle>("目标entity", "TargetEntity");
		m_DurationInput = AddValueInput<float>("持续时间", "Duration").SetDefaultAndSerializedValue(0f);
	}

	protected override void OnUpdate(float deltaTime)
	{
		if (m_Duration != 0f)
		{
			m_Timer += deltaTime;
			if (m_Timer >= m_Duration)
			{
				ResumeExpression();
				m_OnComplete.Call(default);
			}
		}
	}

	private void OnInput(Flow f)
	{
		m_Timer = 0f;
		m_Duration = m_DurationInput.value;
		SetExpression();
		m_Out.Call(default);
	}

	private void SetExpression()
	{
		if (m_TargetEntity.value == null || !m_TargetEntity.value.IsValid())
		{
			return;
		}
		AliveEntity aliveEntity = m_TargetEntity.value.GetEntity<AliveEntity>();
		if (aliveEntity != null)
		{
			KiboExpression kiboExpression = aliveEntity.model.Get<KiboExpression>();
			if ((bool)kiboExpression)
			{
				kiboExpression.SetEyeAndMouth((int)emoteIndexType, KiboExpression.EEmoteLayer.High);
			}
		}
	}

	private void ResumeExpression()
	{
		if (m_TargetEntity.value == null || !m_TargetEntity.value.IsValid())
		{
			return;
		}
		AliveEntity aliveEntity = m_TargetEntity.value.GetEntity<AliveEntity>();
		if (aliveEntity != null)
		{
			KiboExpression kiboExpression = aliveEntity.model.Get<KiboExpression>();
			if ((bool)kiboExpression)
			{
				kiboExpression.RemoveEyeAndMouthLayer(KiboExpression.EEmoteLayer.High);
			}
		}
	}
}
