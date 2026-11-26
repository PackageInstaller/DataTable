using Lens.Gameplay.BehaviorTree;

namespace Lens.Gameplay.Modules.BigWorld;

[Task(ETaskType.Leaf, "Action/RandomWait")]
[TaskIcon("{SkinColor}WaitIcon.png")]
[TaskDescription("随机等待数秒。等待期间返回Running，否则返回成功。")]
public class RandomWait : Havior
{
	[TaskProperty("最小时间(秒)")]
	private MyFloat m_timeMin;

	[TaskProperty("最大时间(秒)")]
	private MyFloat m_timeMax;

	private MyFloat m_curTime;

	private MyFloat m_time;

	public override void OnEnter()
	{
		base.OnEnter();
		m_curTime = TimeManager.globalTime.ToFloat();
		m_time = RandomUtility.Range(m_timeMin, m_timeMax);
	}

	public override ETaskResult Execute(ETaskResult result)
	{
		if (TimeManager.globalTime - m_curTime >= m_time)
		{
			return ETaskResult.Successed;
		}
		return ETaskResult.Running;
	}

	public override void Parse(MyDictionary<string, MyFloat> data)
	{
		m_timeMin = data["m_timeMin"];
		m_timeMax = data["m_timeMax"];
	}
}
