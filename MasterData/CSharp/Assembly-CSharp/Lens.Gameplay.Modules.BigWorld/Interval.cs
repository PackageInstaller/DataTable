using Lens.Gameplay.BehaviorTree;

namespace Lens.Gameplay.Modules.BigWorld;

[Task(ETaskType.Leaf, "Condition/Interval")]
[TaskIcon("{SkinColor}WaitIcon.png")]
[TaskDescription("当距离上一次执行大于X秒时，返回成功。否则返回失败。")]
public class Interval : LeafCondition
{
	[TaskProperty("时间(秒)")]
	private MyFloat m_time;

	private MyFloat m_curTime;

	public override ETaskResult Execute(ETaskResult result)
	{
		if (m_curTime == 0)
		{
			m_curTime = tree.time;
		}
		if (tree.time - m_curTime >= m_time)
		{
			m_curTime = 0;
			return ETaskResult.Successed;
		}
		return ETaskResult.Failed;
	}

	public override void Parse(MyDictionary<string, MyFloat> data)
	{
		if (data.ContainsKey("m_time"))
		{
			m_time = data["m_time"];
		}
		m_curTime = 0;
	}
}
