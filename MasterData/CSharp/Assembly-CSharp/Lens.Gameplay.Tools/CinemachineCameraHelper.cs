using System.Collections.Generic;
using Cinemachine;
using Lens.Framework.Extension;
using Lens.Framework.Managers;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Rendering.Azur;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Tools;

public class CinemachineCameraHelper : MonoBehaviour
{
	private List<PlayableDirector> m_directors = new List<PlayableDirector>();

	public Camera camera;

	private void Start()
	{
		SetCinemachineCamera();
	}

	public void SetCamera(Camera targetCamera)
	{
		camera = targetCamera;
		SetCinemachineCamera();
	}

	public void SetCinemachineCamera()
	{
		gameObject.GetComponentsInChildren(includeInactive: true, m_directors);
		if (m_directors.Count <= 0)
		{
			return;
		}
		CinemachineBrain cinemachineCamera = GetCinemachineCamera();
		foreach (PlayableDirector director in m_directors)
		{
			TimelineAsset timelineAsset = director.playableAsset as TimelineAsset;
			if (!timelineAsset)
			{
				continue;
			}
			foreach (TrackAsset outputTrack in timelineAsset.GetOutputTracks())
			{
				if (outputTrack is CinemachineTrack)
				{
					director.SetGenericBinding(outputTrack, cinemachineCamera);
				}
			}
		}
	}

	private CinemachineBrain GetCinemachineCamera()
	{
		if (Application.isPlaying)
		{
			Camera mainCamera = CameraManager.mainCamera;
			if (this.camera != null)
			{
				mainCamera = this.camera;
			}
			if ((bool)mainCamera)
			{
				return mainCamera.gameObject.GetOrAddComponent<CinemachineBrain>();
			}
		}
		CinemachineBrain[] array = Object.FindObjectsOfType<CinemachineBrain>();
		if (array != null && array.Length != 0)
		{
			CinemachineBrain[] array2 = array;
			foreach (CinemachineBrain cinemachineBrain in array2)
			{
				if (cinemachineBrain.GetComponent<Camera>() != null)
				{
					return cinemachineBrain;
				}
			}
		}
		Camera[] array3 = Object.FindObjectsOfType<Camera>();
		if (array3 != null && array3.Length != 0)
		{
			SetupCamera(array3[0]);
			return array3[0].gameObject.AddComponent<CinemachineBrain>();
		}
		GameObject gameObject = new GameObject("[Camera]");
		Camera camera = gameObject.AddComponent<Camera>();
		SetupCamera(camera);
		return gameObject.AddComponent<CinemachineBrain>();
	}

	private void SetupCamera(Camera camera)
	{
		UniversalAdditionalCameraData universalAdditionalCameraData = camera.gameObject.GetComponent<UniversalAdditionalCameraData>();
		if (universalAdditionalCameraData == null)
		{
			universalAdditionalCameraData = camera.gameObject.AddComponent<UniversalAdditionalCameraData>();
		}
		if (universalAdditionalCameraData != null)
		{
			universalAdditionalCameraData.CameraSourceType = CameraSourceType.UseSceneSettings;
		}
	}
}
