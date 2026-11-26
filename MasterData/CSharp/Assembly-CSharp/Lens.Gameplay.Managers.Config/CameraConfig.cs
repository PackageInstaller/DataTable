using System;
using Cinemachine;
using Lens.Framework.Managers;
using UnityEngine;

namespace Lens.Gameplay.Managers.Config;

[Serializable]
public class CameraConfig
{
	public int id;

	public ECameraType type;

	public GameObject obj;

	public int priority;

	public CinemachineVirtualCameraBase.BlendHint blendType;

	public CameraBlendData enterBlendData;

	public CameraBlendData exitBlendData;
}
