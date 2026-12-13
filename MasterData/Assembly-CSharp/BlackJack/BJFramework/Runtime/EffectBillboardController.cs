using BlackJack.BJFramework.Runtime.Scene;
using UnityEngine;

namespace BlackJack.BJFramework.Runtime;

[ExecuteInEditMode]
public class EffectBillboardController : MonoBehaviour
{
	public enum FaceMode
	{
		ReverseCameraRotation,
		FaceToCamera
	}

	[Header("编辑状态下朝向的Camera")]
	public Camera FaceToCameraInEditor;

	[Header("运行状态下朝向的Camera")]
	public Camera FaceToCameraInRuntime;

	[Header("特效对象Camera朝向模式")]
	public FaceMode RotationFaceMode;

	public bool IsKeepSize;

	public float Width;

	public Renderer Render;

	public void Start()
	{
		if (Application.isPlaying)
		{
			FaceToCameraInRuntime = GetLayerCameraFromParent();
		}
	}

	protected Camera GetLayerCameraFromParent()
	{
		Transform parent = transform.parent;
		while (parent != null)
		{
			ThreeDSceneLayer component = parent.gameObject.GetComponent<ThreeDSceneLayer>();
			if (component != null)
			{
				return component.LayerCamera;
			}
			parent = parent.parent;
		}
		return null;
	}

	public void Update()
	{
		if (FaceToCameraInRuntime != null && Application.isPlaying)
		{
			if (RotationFaceMode == FaceMode.ReverseCameraRotation)
			{
				Quaternion rotation = FaceToCameraInRuntime.transform.rotation;
				transform.rotation = rotation * Quaternion.Euler(0f, 180f, 0f);
			}
			else
			{
				transform.LookAt(FaceToCameraInRuntime.transform);
			}
		}
		if (IsKeepSize)
		{
			KeepSize();
		}
	}

	public void OnRenderObject()
	{
		if (FaceToCameraInEditor != null && !Application.isPlaying)
		{
			if (RotationFaceMode == FaceMode.ReverseCameraRotation)
			{
				Quaternion rotation = FaceToCameraInEditor.transform.rotation;
				transform.rotation = rotation * Quaternion.Euler(0f, 180f, 0f);
			}
			else
			{
				transform.LookAt(FaceToCameraInEditor.transform);
			}
		}
	}

	protected void KeepSize()
	{
		if (!(Render == null) && !(FaceToCameraInRuntime == null))
		{
			float num = Width / (float)Screen.currentResolution.width;
			float screenPortion = GetScreenPortion();
			Vector3 localScale = transform.localScale;
			float num2 = num / screenPortion;
			transform.localScale = localScale * num2;
		}
	}

	private float GetScreenPortion()
	{
		float magnitude = Render.bounds.size.magnitude;
		Vector3 a = FaceToCameraInRuntime.ScreenToWorldPoint(new Vector3(((float)Screen.width - 100f) / 2f, 0f, 1f));
		Vector3 b = FaceToCameraInRuntime.ScreenToWorldPoint(new Vector3(((float)Screen.width + 100f) / 2f, 0f, 1f));
		float num = 1f / (Vector3.Distance(a, b) / 100f);
		float num2 = Vector3.Distance(FaceToCameraInRuntime.transform.position, transform.position);
		return magnitude * num / num2 / (float)Screen.width;
	}
}
