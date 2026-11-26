using Cinemachine;
using Lens.Framework.Managers;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class TimelineOverCameraTacticsManager : NewCameraTacticsBase
{
	public override void Initialize(GameObject cameraPrefab, GameObject parent, ECameraType type, bool isAutoDispose, bool isSetParent = true)
	{
		CinemachineVirtualCamera cinemachineVirtualCamera = CloneCinemachineVirtualCamera(cameraPrefab, parent.transform);
		base.Initialize(cinemachineVirtualCamera.gameObject, parent, type, isAutoDispose, isSetParent: false);
	}

	private CinemachineVirtualCamera CloneCinemachineVirtualCamera(GameObject sourceObj, Transform parent)
	{
		CinemachineVirtualCamera component = sourceObj.GetComponent<CinemachineVirtualCamera>();
		GameObject gameObject = new GameObject("TimelineOverCamera");
		gameObject.transform.SetParent(parent);
		gameObject.transform.position = sourceObj.transform.position;
		gameObject.transform.rotation = sourceObj.transform.rotation;
		CinemachineVirtualCamera cinemachineVirtualCamera = gameObject.AddComponent<CinemachineVirtualCamera>();
		cinemachineVirtualCamera.enabled = false;
		cinemachineVirtualCamera.m_Priority = component.m_Priority + 1;
		cinemachineVirtualCamera.m_Lens = component.m_Lens;
		cinemachineVirtualCamera.Follow = component.Follow;
		cinemachineVirtualCamera.LookAt = component.LookAt;
		CinemachineTransposer cinemachineComponent = component.GetCinemachineComponent<CinemachineTransposer>();
		if (cinemachineComponent != null)
		{
			CinemachineTransposer cinemachineTransposer = cinemachineVirtualCamera.AddCinemachineComponent<CinemachineTransposer>();
			cinemachineTransposer.m_FollowOffset = cinemachineComponent.m_FollowOffset;
			cinemachineTransposer.m_XDamping = cinemachineComponent.m_XDamping;
			cinemachineTransposer.m_YDamping = cinemachineComponent.m_YDamping;
			cinemachineTransposer.m_ZDamping = cinemachineComponent.m_ZDamping;
		}
		CinemachineComposer cinemachineComponent2 = component.GetCinemachineComponent<CinemachineComposer>();
		if (cinemachineComponent2 != null)
		{
			CinemachineComposer cinemachineComposer = cinemachineVirtualCamera.AddCinemachineComponent<CinemachineComposer>();
			cinemachineComposer.m_ScreenX = cinemachineComponent2.m_ScreenX;
			cinemachineComposer.m_ScreenY = cinemachineComponent2.m_ScreenY;
		}
		return cinemachineVirtualCamera;
	}

	public override void Update()
	{
		base.LateUpdate();
		if (CameraManager.GetTactics() == this)
		{
			SetEnabled(isEnable: false);
		}
	}

	public override void OnSwitchExitFinish()
	{
		base.OnSwitchExitFinish();
		CameraManager.RemoveTactics(this);
	}
}
