using Lens.Gameplay.BehaviorTree;

namespace Lens.Gameplay.Modules.BigWorld;

[Task(ETaskType.Leaf, "Action/Wait")]
[TaskIcon("{SkinColor}WaitIcon.png")]
[TaskDescription("等待数秒。等待期间返回Running，否则返回成功。")]
public class Wait : Havior
{
	[TaskProperty("时间(秒)")]
	private MyFloat m_time;

	private MyFloat m_curTime;

	public override void OnEnter()
	{
		base.OnEnter();
		m_curTime = TimeManager.globalTime.ToFloat();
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
		if (data.ContainsKey("m_time"))
		{
			m_time = data["m_time"];
		}
	}
}
