using System;
using CustomGamePlay;
using UnityEngine;

namespace CSnap.Client;

[Serializable]
public class ClientCameraSpawnParam
{
	public KeyCode triggerKeyCode;

	public KeyCode destroyKeyCode;

	public Transform attachedTransform;

	[Header("如果没指定挂点就是世界坐标，如果指定了挂点就是本地坐标")]
	public Vector3 position;

	[Header("如果没指定挂点就是世界旋转，如果指定了挂点就是本地旋转")]
	public Vector3 rotationEuler;

	public int defaultPriority = 20;

	public uint specificId;

	public string CameraPrefabName = "CameraCfg_FollowAnimCamera";

	public Transform TargetCameraTransform;

	public CameraFollow TargetCameraFollow;

	public CameraSpawnParam GetCameraSpawnParam()
	{
		return new CameraSpawnParam
		{
			cameraPrefabName = CameraPrefabName,
			priority = defaultPriority,
			specificId = specificId
		};
	}

	public BaseCameraAnimSpawnParam GetCameraAnimSpawnParam()
	{
		return new BaseCameraAnimSpawnParam
		{
			attachedTransform = attachedTransform,
			animationClipName = "",
			position = position,
			rotationEuler = rotationEuler
		};
	}
}
