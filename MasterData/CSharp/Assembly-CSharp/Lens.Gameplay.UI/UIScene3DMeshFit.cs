using System;
using Azur.Gameplay.UI;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class UIScene3DMeshFit : MonoBehaviour
{
	[Header("相交屏幕距离相机z轴得距离")]
	public float deltaZ = 2f;

	[Header("跟随的2D对象, 需要运行时代码设置")]
	public RectTransform followTrans;

	[Header("3D模型Height完全占满跟随的2D对象Rect")]
	public bool fillFollowTrans = true;

	private Vector3 _worldPos = Vector3.zero;

	[Header("模型是否始终适配")]
	public bool isAdjustUpdate = true;

	public float _modelHeight;

	public float _modelWidth;

	private void OnEnable()
	{
		AdjustPos();
	}

	public void SetBindObject(RectTransform obj)
	{
		followTrans = obj;
	}

	private void AdjustPos()
	{
		if (followTrans == null)
		{
			return;
		}
		float num = deltaZ;
		float num2 = CameraFitForNarrowScreen.GetEffectiveVerticalFov(Camera.main) * (MathF.PI / 180f);
		float num3 = 2f * deltaZ * Mathf.Tan(num2 / 2f);
		float num4 = num3 * Camera.main.aspect;
		Vector2 center = followTrans.rect.center;
		RectTransform component = UIManager.root.GetComponent<RectTransform>();
		float num5 = 0f;
		float num6 = 0f;
		if (component != null)
		{
			Vector2 vector = component.InverseTransformPoint(followTrans.TransformPoint(center));
			Rect rect = component.rect;
			num5 = (vector.x - rect.xMin) / rect.width;
			num6 = (vector.y - rect.yMin) / rect.height;
			num5 = Mathf.Clamp01(num5);
			num6 = Mathf.Clamp01(num6);
			if (fillFollowTrans)
			{
				_modelHeight = num * 2f * Mathf.Tan(num2 / 2f) * (followTrans.rect.height / rect.height);
				_modelWidth = _modelHeight * (followTrans.rect.width / followTrans.rect.height);
				transform.localScale = new Vector3(_modelWidth, _modelHeight, 1f);
			}
		}
		Vector3 position = new Vector3((num5 - 0.5f) * num4, (num6 - 0.5f) * num3, num);
		_worldPos = Camera.main.transform.TransformPoint(position);
		transform.position = _worldPos;
	}

	private void LateUpdate()
	{
		if (isAdjustUpdate)
		{
			AdjustPos();
		}
	}
}
