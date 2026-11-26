using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Gameplay.Task;

public class TaskLockPlayerGaitControl : TaskKeepCommonControl
{
	private PlayerData m_appliedPlayerData;

	private int m_overrideHandle;

	private TaskLockPlayerGaitController taskData => TryGetControllerData<TaskLockPlayerGaitController>();

	protected override void DoControlStart()
	{
		if (taskData == null)
		{
			return;
		}
		PlayerData playerData = GetMainPlayer()?.data;
		if (!m_applied || playerData != m_appliedPlayerData || !playerData.HasWalkModeOverride(m_overrideHandle))
		{
			ReleaseOverride();
			if (playerData != null)
			{
				m_appliedPlayerData = playerData;
				m_overrideHandle = m_appliedPlayerData.AddWalkModeOverride(taskData.lockWalk);
				m_applied = m_overrideHandle > 0;
			}
		}
	}

	protected override void DoControlEnd()
	{
		ReleaseOverride();
	}

	private void ReleaseOverride()
	{
		if (m_applied)
		{
			m_appliedPlayerData?.RemoveWalkModeOverride(m_overrideHandle);
		}
		m_overrideHandle = 0;
		m_appliedPlayerData = null;
		m_applied = false;
	}

	private static PlayerEntity GetMainPlayer()
	{
		EntityHandle mainPlayer = EntityManager.MainPlayer;
		if (mainPlayer == null || !mainPlayer.IsValid())
		{
			return null;
		}
		return mainPlayer.entity as PlayerEntity;
	}
}
