using System;

namespace Lens.Gameplay.Modules.BigWorld;

public class SkillSyncEventHandler : SkillEventHandler
{
	private EventListHandler<SkillStartInfo> m_skillStartHandler = new EventListHandler<SkillStartInfo>();

	private EventListHandler<SkillStopInfo> m_skillStopHandler = new EventListHandler<SkillStopInfo>();

	public new void BroadCastSkillStartEvent(SkillStartInfo skillStartInfo)
	{
		m_skillStartHandler.Invoke(skillStartInfo);
	}

	public new void BroadCastSkillStopEvent(SkillStopInfo skillStopInfo)
	{
		m_skillStopHandler.Invoke(skillStopInfo);
	}

	public new void RegisterSkillStartHandler(Action<SkillStartInfo> action)
	{
		m_skillStartHandler.Add(action);
	}

	public new void RemoveSkillStartHandle(Action<SkillStartInfo> action)
	{
		m_skillStartHandler.Remove(action);
	}

	public new void RegisterSkillStopHandler(Action<SkillStopInfo> action)
	{
		m_skillStopHandler.Add(action);
	}

	public new void RemoveSkillStopHandler(Action<SkillStopInfo> action)
	{
		m_skillStopHandler.Remove(action);
	}

	public void OnReset()
	{
		m_skillStartHandler?.Clear();
		m_skillStopHandler?.Clear();
	}

	public override void Clear()
	{
		base.Clear();
		m_skillStartHandler?.Clear();
		m_skillStopHandler?.Clear();
	}
}
