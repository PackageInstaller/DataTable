using System;

namespace Lens.Gameplay.Modules.BigWorld;

public class SkillEventHandler
{
	private EventListHandler<SkillStartInfo> m_skillStartHandler = new EventListHandler<SkillStartInfo>();

	private EventListHandler<SkillStopInfo> m_skillStopHandler = new EventListHandler<SkillStopInfo>();

	private EventListHandler<int, int> m_skillBulletBoardCastHandler = new EventListHandler<int, int>();

	public void BroadBulletBoardCastEvent(int skillId, int bulletCastType)
	{
		m_skillBulletBoardCastHandler.Invoke(skillId, bulletCastType);
	}

	public void RegisterBulletBoardCastHandler(Action<int, int> action)
	{
		m_skillBulletBoardCastHandler.Add(action);
	}

	public void RemoveBulletBoardCastHandle(Action<int, int> action)
	{
		m_skillBulletBoardCastHandler.Remove(action);
	}

	public void BroadCastSkillStartEvent(SkillStartInfo skillStartInfo)
	{
		m_skillStartHandler.Invoke(skillStartInfo);
	}

	public void BroadCastSkillStopEvent(SkillStopInfo skillStopInfo)
	{
		m_skillStopHandler.Invoke(skillStopInfo);
	}

	public void RegisterSkillStartHandler(Action<SkillStartInfo> action)
	{
		m_skillStartHandler.Add(action);
	}

	public void RemoveSkillStartHandle(Action<SkillStartInfo> action)
	{
		m_skillStartHandler.Remove(action);
	}

	public void RegisterSkillStopHandler(Action<SkillStopInfo> action)
	{
		m_skillStopHandler.Add(action);
	}

	public void RemoveSkillStopHandler(Action<SkillStopInfo> action)
	{
		m_skillStopHandler.Remove(action);
	}

	public virtual void Clear()
	{
		m_skillStartHandler?.Clear();
		m_skillStopHandler?.Clear();
		if (Macro.SKILL_OPT_VALUE)
		{
			m_skillBulletBoardCastHandler?.Clear();
		}
	}
}
