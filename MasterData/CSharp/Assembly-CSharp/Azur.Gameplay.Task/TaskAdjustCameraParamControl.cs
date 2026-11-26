using Lens.Framework.Managers;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Gameplay.Task;

public class TaskAdjustCameraParamControl : TaskKeepCommonControl
{
	private float m_originalFov;

	private float m_originalDis;

	private float m_originalMinDis;

	private float m_originalMaxDis;

	private TaskAdjustCameraParamController taskData => TryGetControllerData<TaskAdjustCameraParamController>();

	private NewBigWorldCameraTacticsManager GetWorldCamera()
	{
		return CameraManager.GetTactics(ECameraType.NewWorld) as NewBigWorldCameraTacticsManager;
	}

	protected override void DoControlStart()
	{
		if (m_applied || taskData == null)
		{
			return;
		}
		NewBigWorldCameraTacticsManager worldCamera = GetWorldCamera();
		if (worldCamera != null && !(worldCamera.GetTransposer() == null))
		{
			m_applied = true;
			m_originalFov = worldCamera.GetCameraFov();
			m_originalDis = worldCamera.GetCameraDis();
			m_originalMinDis = worldCamera.GetTransposer().m_MinimumDistance;
			m_originalMaxDis = worldCamera.GetTransposer().m_MaximumDistance;
			if (taskData.overrideFov)
			{
				worldCamera.SetCameraFov(taskData.fov);
			}
			if (taskData.overrideDistance)
			{
				worldCamera.SetCameraDis(taskData.distance);
			}
			if (taskData.overrideMinDistance)
			{
				worldCamera.SetCameraMinDis(taskData.minDistance);
			}
			if (taskData.overrideMaxDistance)
			{
				worldCamera.SetCameraMaxDis(taskData.maxDistance);
			}
		}
	}

	protected override void DoControlEnd()
	{
		if (!m_applied)
		{
			return;
		}
		m_applied = false;
		NewBigWorldCameraTacticsManager worldCamera = GetWorldCamera();
		if (worldCamera != null && !(worldCamera.GetTransposer() == null) && taskData != null)
		{
			if (taskData.overrideFov)
			{
				worldCamera.SetCameraFov(m_originalFov);
			}
			if (taskData.overrideDistance)
			{
				worldCamera.SetCameraDis(m_originalDis);
			}
			if (taskData.overrideMinDistance)
			{
				worldCamera.SetCameraMinDis(m_originalMinDis);
			}
			if (taskData.overrideMaxDistance)
			{
				worldCamera.SetCameraMaxDis(m_originalMaxDis);
			}
		}
	}
}
