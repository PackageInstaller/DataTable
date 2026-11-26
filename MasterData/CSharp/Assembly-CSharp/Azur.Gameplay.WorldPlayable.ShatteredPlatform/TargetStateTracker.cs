using System.Collections.Generic;

namespace Azur.Gameplay.WorldPlayable.ShatteredPlatform;

public class TargetStateTracker
{
	public struct ShotResult
	{
		public bool isSuccess;

		public int restoredFail;
	}

	private readonly List<int> m_SuccessTargets = new List<int>();

	private readonly List<int> m_TriggeredTargets = new List<int>();

	public int SuccessCount => m_SuccessTargets.Count;

	private int TriggeredCount => m_TriggeredTargets.Count;

	public ShotResult OnTargetShot(int targetId, List<int> targetSequence, int maxTargetCount)
	{
		ShotResult result = new ShotResult
		{
			isSuccess = targetSequence.Contains(targetId),
			restoredFail = -1
		};
		if (result.isSuccess && !m_SuccessTargets.Contains(targetId))
		{
			m_SuccessTargets.Add(targetId);
		}
		m_TriggeredTargets.Add(targetId);
		result.restoredFail = TryRestoreOldestFailTarget(maxTargetCount);
		return result;
	}

	public bool IsTargetSelectable(int targetId)
	{
		return !m_TriggeredTargets.Contains(targetId);
	}

	public void Reset()
	{
		m_SuccessTargets.Clear();
		m_TriggeredTargets.Clear();
	}

	private int TryRestoreOldestFailTarget(int maxTargetCount)
	{
		if (TriggeredCount <= maxTargetCount)
		{
			return -1;
		}
		int num = m_TriggeredTargets.get_Item(0);
		m_SuccessTargets.Remove(num);
		m_TriggeredTargets.RemoveAt(0);
		return num;
	}
}
