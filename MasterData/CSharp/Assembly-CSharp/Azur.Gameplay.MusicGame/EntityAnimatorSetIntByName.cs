using Azur.Gameplay.Graph.Blueprint;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;

namespace Azur.Gameplay.MusicGame;

[Name("音乐节奏游戏 Entity动画状态机设置Int值", 0)]
[Category("世界/玩法")]
[Description("动画状态机设置Int值, 逻辑类似于MonsterAnimationSetIntByName, 但是这里不是Monster或者WorldEntity")]
public class EntityAnimatorSetIntByName : WorldFlowNode
{
	private ValueInput<EntityHandle> m_Entity;

	private ValueInput<string> m_TriggerName;

	[GatherPortsCallback]
	[Name("是否覆盖动画速度", 0)]
	public bool overrideAnimSpeed;

	private ValueInput<float> m_AnimSpeed;

	private float m_OriginalSpeed;

	private string m_OriginalStateName;

	private int m_WorldActId;

	protected override void RegisterPorts()
	{
		AddFlowInput("StartAnim", StartAnim);
		AddFlowInput("StopAnim", StopAnim);
		m_Entity = AddValueInput<EntityHandle>("Entity");
		m_TriggerName = AddValueInput<string>("动画状态参数名");
		if (overrideAnimSpeed)
		{
			m_AnimSpeed = AddValueInput<float>("动画速度");
		}
	}

	protected override void OnStart()
	{
		m_OriginalSpeed = 0f;
	}

	private void StartAnim(Flow f)
	{
		m_OriginalSpeed = 0f;
		AliveEntity aliveEntity = GetAliveEntity();
		if (aliveEntity != null)
		{
			string value = m_TriggerName.value;
			if (!string.IsNullOrEmpty(value))
			{
				m_WorldActId = TDWorldMonsterActionMapTable.GetActionActId(aliveEntity.data.unitConfig.id, value);
				aliveEntity.data.animator.SetInteger(AnimParamHash.WorldAct, m_WorldActId);
				SetOverrideSpeed();
			}
		}
	}

	private void StopAnim(Flow f)
	{
		AliveEntity aliveEntity = GetAliveEntity();
		if (aliveEntity != null)
		{
			aliveEntity.data.animator.SetInteger(AnimParamHash.WorldAct, 0);
			ResumeOriginalSpeed();
		}
	}

	private void SetOverrideSpeed()
	{
		if (!overrideAnimSpeed)
		{
			return;
		}
		AliveEntity aliveEntity = GetAliveEntity();
		if (aliveEntity != null)
		{
			PlayableAnimator animator = aliveEntity.data.animator;
			if (!(animator == null))
			{
				m_OriginalSpeed = aliveEntity.data.animator.speed;
				animator.speed = m_AnimSpeed.value;
			}
		}
	}

	private void ResumeOriginalSpeed()
	{
		if (!overrideAnimSpeed || m_OriginalSpeed == 0f)
		{
			return;
		}
		AliveEntity aliveEntity = GetAliveEntity();
		if (aliveEntity != null)
		{
			PlayableAnimator animator = aliveEntity.data.animator;
			if (!(animator == null))
			{
				animator.speed = m_OriginalSpeed;
				m_OriginalSpeed = 0f;
			}
		}
	}

	private AliveEntity GetAliveEntity()
	{
		EntityHandle value = m_Entity.value;
		if (value == null || !value.IsValid())
		{
			return null;
		}
		return value.GetEntity<AliveEntity>();
	}
}
