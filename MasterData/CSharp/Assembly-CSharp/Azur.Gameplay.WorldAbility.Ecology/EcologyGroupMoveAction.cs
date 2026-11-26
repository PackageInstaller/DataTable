using System.Collections.Generic;
using Lens.Framework;

namespace Azur.Gameplay.WorldAbility.Ecology;

public class EcologyGroupMoveAction : IEcologyAction
{
	private Dictionary<int, IGroupMoveData> m_groupMoveDataDict = new Dictionary<int, IGroupMoveData>();

	private Dictionary<int, IGroupMoveStrategy> m_moveStrategyDict = new Dictionary<int, IGroupMoveStrategy>();

	private IEcologyGroupMoveFactory m_groupMoveFactory = new EcologyGroupMoveFactory();

	public bool Init()
	{
		m_groupMoveFactory.Create();
		return true;
	}

	public bool StopGroupAction(int ecologyId)
	{
		if (!m_moveStrategyDict.TryGetValue(ecologyId, out var value))
		{
			return false;
		}
		m_groupMoveFactory.FreeGroupMove(value);
		m_moveStrategyDict.Remove(ecologyId);
		m_groupMoveDataDict.Remove(ecologyId);
		return true;
	}

	public bool StartGroupAction(IEcologyData data)
	{
		if (data is IEcologyMoveData data2 && !CreateGroupMoveStrategy(data2))
		{
			return false;
		}
		return true;
	}

	public bool Dispose()
	{
		foreach (KeyValuePair<int, IGroupMoveData> item in m_groupMoveDataDict)
		{
			if (item.Value is IClass obj)
			{
				ClassManager.Free(obj);
			}
		}
		m_groupMoveDataDict.Clear();
		foreach (KeyValuePair<int, IGroupMoveStrategy> item2 in m_moveStrategyDict)
		{
			m_groupMoveFactory.FreeGroupMove(item2.Value);
		}
		m_moveStrategyDict.Clear();
		m_groupMoveFactory.Dispose();
		return true;
	}

	private bool CreateGroupMoveStrategy(IEcologyMoveData data)
	{
		IGroupMoveStrategy groupMoveStrategy = m_groupMoveFactory.GetGroupMoveStrategy(data);
		m_moveStrategyDict.Add(data.GetEcologyId(), groupMoveStrategy);
		return true;
	}

	public bool Update(float deltaTime)
	{
		return true;
	}
}
