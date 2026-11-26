using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;

namespace Azur.Gameplay.Graph.BevTree;

[Name("动画状态设置bool值", 0)]
[Description("设置动画状态机的参数，切换动作")]
public class AnimationSetBool : CommonUpdateBaseAction
{
	private enum EAnimStatus
	{
		ENone,
		EStart,
		ERunning,
		EEnd
	}

	[Name("需要设置动画状态参数的名字", 0)]
	public BBParameter<string> triggerName;

	[Name("需要设置动画bool值", 0)]
	public BBParameter<bool> value;

	[Name("等待时间", 0)]
	public BBParameter<float> defaultWaitTime = 10f;

	private bool m_IsAddState;

	private EAnimStatus m_AnimStatus;

	private string m_AnimName;

	private float m_CurrentTime;

	private bool m_IsLoop;

	private float m_WaitTime;

	protected override string info => $"设置动画状态机参数[{triggerName}]为[{value}]";

	protected override EStartStatus OnStart()
	{
		if (triggerName == null || string.IsNullOrEmpty(triggerName.value))
		{
			return EStartStatus.Failure;
		}
		if (entity == null)
		{
			return EStartStatus.Failure;
		}
		if (entity.GetEntity<AliveEntity>().data.animator == null)
		{
			return EStartStatus.Failure;
		}
		if (defaultWaitTime.value > 0f)
		{
			m_WaitTime = defaultWaitTime.value;
		}
		return EStartStatus.Running;
	}

	private void OnStateChange(int layer, StateNotifyType type, string name)
	{
		if (layer != 0)
		{
			return;
		}
		switch (type)
		{
		case StateNotifyType.PrepEnter:
			if (m_AnimStatus == EAnimStatus.ERunning && !m_IsLoop && name.Contains("_loop"))
			{
				m_IsLoop = true;
				m_CurrentTime = 0f;
			}
			if (m_AnimStatus == EAnimStatus.ERunning && name != "Idle")
			{
				m_AnimName = name;
			}
			break;
		case StateNotifyType.Exit:
			if (m_AnimStatus == EAnimStatus.ERunning && name == m_AnimName)
			{
				m_AnimStatus = EAnimStatus.EEnd;
				EndAction();
			}
			break;
		}
	}

	protected override bool OnPlay()
	{
		if (entity == null || entity.GetEntity<AliveEntity>().data == null)
		{
			return false;
		}
		if (m_AnimStatus == EAnimStatus.ENone && entity.GetEntity<AliveEntity>().data.animator.GetCurrentAnimatorStateInfo(0).name == "Idle")
		{
			m_AnimStatus = EAnimStatus.EStart;
		}
		if (m_AnimStatus == EAnimStatus.EStart)
		{
			entity.GetEntity<AliveEntity>().SetAnimatorBool(AnimParamHash.ToHash(triggerName.value), value: false);
			entity.GetEntity<AliveEntity>().SetAnimatorBool(AnimParamHash.ToHash(triggerName.value), value.value);
			if (!value.value)
			{
				EndAction();
				return false;
			}
			if (!m_IsAddState)
			{
				entity.GetEntity<AliveEntity>().handler.animatorStateChangeHandler.Add(OnStateChange);
				m_IsAddState = true;
			}
			m_AnimStatus = EAnimStatus.ERunning;
		}
		if (m_AnimStatus == EAnimStatus.ERunning)
		{
			if (m_WaitTime == 0f)
			{
				return true;
			}
			if (m_CurrentTime >= m_WaitTime)
			{
				entity.GetEntity<AliveEntity>().SetAnimatorBool(AnimParamHash.ToHash(triggerName.value), value: false);
			}
			m_CurrentTime += entity.GetEntity<AliveEntity>().deltaTimeFrame;
		}
		return true;
	}

	protected override void OnEnd(bool interrupted)
	{
		m_AnimStatus = EAnimStatus.ENone;
		m_AnimName = string.Empty;
		m_CurrentTime = 0f;
		m_WaitTime = 0f;
		m_IsLoop = false;
		entity.GetEntity<AliveEntity>().SetAnimatorBool(AnimParamHash.ToHash(triggerName.value), value: false);
		if (m_IsAddState)
		{
			entity.GetEntity<AliveEntity>().handler.animatorStateChangeHandler.Remove(OnStateChange);
			m_IsAddState = false;
		}
	}
}
