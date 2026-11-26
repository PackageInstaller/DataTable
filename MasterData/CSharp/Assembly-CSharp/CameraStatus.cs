using System;
using UnityEngine;

[Serializable]
public class CameraStatus
{
	public enum ProjectionCtrl
	{
		Orthographic,
		Perspective
	}

	public ProjectionCtrl pct;

	[SerializeField]
	[Range(0.01f, 180f)]
	public float FOV = 10f;

	public float size = 960f;

	public float nearClipPlane = 0.01f;

	public float farClipPlane = 1000f;

	public CameraStatus(Camera camera)
	{
		SetValue(camera);
	}

	public CameraStatus(ProjectionCtrl pct = ProjectionCtrl.Perspective, float FOV = 10f, float size = 960f, float nearClipPlane = 0.01f, float farClipPlane = 1000f)
	{
		this.pct = pct;
		this.FOV = FOV;
		this.size = size;
		this.nearClipPlane = nearClipPlane;
		this.farClipPlane = farClipPlane;
	}

	public void SetValue(Camera camera)
	{
		pct = ((!camera.orthographic) ? ProjectionCtrl.Perspective : ProjectionCtrl.Orthographic);
		FOV = camera.fieldOfView;
		size = camera.orthographicSize;
		nearClipPlane = camera.nearClipPlane;
		farClipPlane = camera.farClipPlane;
	}

	public void SetCamera(Camera camera)
	{
		camera.orthographic = pct == ProjectionCtrl.Orthographic;
		camera.fieldOfView = FOV;
		camera.orthographicSize = size;
		camera.nearClipPlane = nearClipPlane;
		camera.farClipPlane = farClipPlane;
	}
}
