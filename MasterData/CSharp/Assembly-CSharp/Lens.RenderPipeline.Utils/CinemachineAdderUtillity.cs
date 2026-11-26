using Cinemachine;
using Lens.Framework.Managers;
using UnityEngine;

namespace Lens.RenderPipeline.Utils;

[ExecuteInEditMode]
[AddComponentMenu("引擎工具/给主相机添加一个cinemachine")]
public class CinemachineAdderUtillity : MonoBehaviour
{
	public Camera mainCamera;

	private void OnEnable()
	{
		if (mainCamera == null && CameraManager.mainCamera != null)
		{
			mainCamera = CameraManager.mainCamera;
		}
		if (mainCamera == null)
		{
			mainCamera = Object.FindObjectOfType<Camera>();
		}
		if (mainCamera != null)
		{
			if (mainCamera.TryGetComponent<CinemachineBrain>(out var component))
			{
				component.m_BlendUpdateMethod = CinemachineBrain.BrainUpdateMethod.LateUpdate;
				component.m_UpdateMethod = CinemachineBrain.UpdateMethod.FixedUpdate;
			}
			else
			{
				CinemachineBrain cinemachineBrain = mainCamera.gameObject.AddComponent<CinemachineBrain>();
				cinemachineBrain.m_BlendUpdateMethod = CinemachineBrain.BrainUpdateMethod.LateUpdate;
				cinemachineBrain.m_UpdateMethod = CinemachineBrain.UpdateMethod.FixedUpdate;
			}
		}
	}

	private void Start()
	{
		if (mainCamera != null)
		{
			if (mainCamera.TryGetComponent<CinemachineBrain>(out var component))
			{
				component.m_UpdateMethod = CinemachineBrain.UpdateMethod.FixedUpdate;
			}
			else
			{
				mainCamera.gameObject.AddComponent<CinemachineBrain>().m_UpdateMethod = CinemachineBrain.UpdateMethod.FixedUpdate;
			}
		}
	}
}
