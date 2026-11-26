using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld.World.PerformAction;

namespace Lens.Gameplay.Modules.BigWorld.World;

public class PerformProperty : IClass
{
	private BasePerformAction m_PerformAction;

	private int m_PerformRandomID;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public BasePerformAction CurrentPerformAction => m_PerformAction;

	public void OnReset()
	{
		Clear();
	}

	public int SetPerformAction(BasePerformAction action)
	{
		if (m_PerformAction != null)
		{
			BasePerformAction performAction = m_PerformAction;
			m_PerformAction = null;
			ClassManager.Free(performAction);
		}
		m_PerformAction = action;
		m_PerformRandomID++;
		m_PerformAction.ID = m_PerformRandomID;
		m_PerformAction.EntityId = action.EntityId;
		return m_PerformAction.ID;
	}

	public void StopPerformAction(int id)
	{
		if (m_PerformAction != null && m_PerformAction.ID == id)
		{
			BasePerformAction performAction = m_PerformAction;
			m_PerformAction = null;
			ClassManager.Free(performAction);
		}
	}

	public void Clear()
	{
		if (m_PerformAction != null)
		{
			BasePerformAction performAction = m_PerformAction;
			m_PerformAction = null;
			ClassManager.Free(performAction);
		}
	}
}
