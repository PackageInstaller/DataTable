using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using Lens.Gameplay.Modules.BigWorld.World.PerformAction;

namespace Azur.Gameplay.Graph.BevTree;

[Name("播放Entity动画Variable", 0)]
[Description("使用PlayableAnimator控制entity播放指定动画，通过属性模板读取动画名字")]
public class PlayAnimationToPropertyVariable : CommonUpdateBaseAction
{
	public BBParameter<string> animName;

	[Name("开启动画过渡", 0)]
	public bool crossfade = true;

	[Name("过度时间", 0)]
	public float crossfadeTime = 0.25f;

	[Name("等待动画结束", 0)]
	public bool waitAnimationEnd = true;

	[Name("等待时间", 0)]
	public BBParameter<float> waitTime = 0f;

	private float m_endTime;

	private float m_passTime;

	private string m_curAnimName;

	private int m_PerformID;

	private bool m_UsePerformAction;

	protected override EStartStatus OnStart()
	{
		if (animName == null || string.IsNullOrEmpty(animName.value))
		{
			return EStartStatus.Failure;
		}
		if (entity == null)
		{
			return EStartStatus.Failure;
		}
		if (entity.GetEntity<AliveEntity>().data == null)
		{
			return EStartStatus.Failure;
		}
		if (!(entity.entity is WorldEntity worldEntity))
		{
			return EStartStatus.Failure;
		}
		if (!worldEntity.worldData.PropertyVariable.GetRuntimeValue<string>(animName.value, out var value))
		{
			return EStartStatus.Failure;
		}
		if (string.IsNullOrEmpty(value))
		{
			return EStartStatus.Failure;
		}
		if (entity.GetEntity<AliveEntity>().data.animator != null)
		{
			if (string.Equals(value, m_curAnimName))
			{
				return EStartStatus.Failure;
			}
			if (entity.entity is MonsterEntity monsterEntity && worldEntity.worldData.PerformProperty != null && !worldEntity.state.Paused)
			{
				PlayAnimationAction playAnimationAction = ClassManager.Get<PlayAnimationAction>();
				playAnimationAction.SetEndCall(OnPerformEnd);
				playAnimationAction.SetParam(value, crossfadeTime, waitTime.GetValue());
				m_UsePerformAction = true;
				m_PerformID = monsterEntity.worldData.PerformProperty.SetPerformAction(playAnimationAction);
				entity.GetEntity<AliveEntity>().state.SetTrigger(entity.GetEntity<AliveEntity>().state.globalData.Perform);
				return EStartStatus.Running;
			}
			m_curAnimName = value;
			if (crossfade)
			{
				entity.GetEntity<AliveEntity>().CrossFade(value, crossfadeTime);
			}
			else
			{
				entity.GetEntity<AliveEntity>().Play(value);
			}
			if (waitTime != null)
			{
				m_endTime = waitTime.GetValue();
			}
			if (waitAnimationEnd || m_endTime < 0.01f)
			{
				float? stateLength = entity.GetEntity<AliveEntity>().data.animator.GetStateLength(value);
				if (stateLength.HasValue)
				{
					m_endTime = stateLength.Value;
				}
			}
			return EStartStatus.Running;
		}
		return EStartStatus.Failure;
	}

	protected override bool OnPlay()
	{
		if (m_UsePerformAction)
		{
			return true;
		}
		m_passTime += entity.GetEntity<AliveEntity>().deltaTimeFrame;
		if (m_passTime >= m_endTime)
		{
			m_curAnimName = string.Empty;
			OnEndPlay();
		}
		return true;
	}

	protected override void OnEnd(bool interrupted)
	{
		if (m_UsePerformAction)
		{
			if (entity.entity is WorldEntity worldEntity && worldEntity.worldData.PerformProperty != null)
			{
				worldEntity.worldData.PerformProperty.StopPerformAction(m_PerformID);
			}
			m_PerformID = 0;
			m_UsePerformAction = false;
		}
		m_passTime = 0f;
		m_curAnimName = string.Empty;
	}

	private void OnPerformEnd(int entityId, bool success)
	{
		m_PerformID = 0;
		OnEndPlay(success);
	}
}
