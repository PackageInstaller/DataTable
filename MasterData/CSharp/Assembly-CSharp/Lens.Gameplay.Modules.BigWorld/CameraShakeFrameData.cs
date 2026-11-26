using Lens.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class CameraShakeFrameData : IClass
{
	public float time;

	public Vector3 rotEuler;

	public float screenXOffset;

	public float screenYOffset;

	public float cameraDistance;

	public float fov;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void OnReset()
	{
		fov = 0f;
		screenXOffset = 0f;
		screenYOffset = 0f;
		cameraDistance = 0f;
		rotEuler = Vector3.zero;
		time = 0f;
	}
}
