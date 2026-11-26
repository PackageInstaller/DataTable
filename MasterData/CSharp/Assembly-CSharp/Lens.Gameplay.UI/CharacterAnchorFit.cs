using System;
using Azur.Gameplay.UI;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class CharacterAnchorFit : MonoBehaviour
{
	public enum AxisXFitType
	{
		None,
		Left,
		Middle,
		Right
	}

	public enum AxisYFitType
	{
		None,
		Top,
		Middle,
		Bottom
	}

	public enum FollowPivotType
	{
		Center,
		LeftBottom,
		LeftCenter,
		LeftTop,
		CenterTop,
		RightTop,
		RightCenter,
		RightBottom,
		CenterBottom
	}

	[Header("x轴适配模式")]
	public AxisXFitType xFitType;

	[Header("y轴适配模式")]
	public AxisYFitType yFitType;

	[Header("x轴适配模式偏移")]
	public float deltaX;

	[Header("x轴适配模式偏移百分比")]
	public float deltaXPercent;

	[Header("y轴适配模式偏移")]
	public float deltaY;

	[Header("y轴适配模式偏移百分比")]
	public float deltaYPercent;

	[Header("相交屏幕距离相机z轴得距离")]
	public float deltaZ = 2f;

	[Header("跟随的2D对象, 需要运行时代码设置")]
	public RectTransform followTrans;

	[Header("3D模型Height完全占满跟随的2D对象Rect")]
	public bool fillFollowTrans;

	[Header("跟随2D对象的几何位置,上下左右中")]
	public FollowPivotType followPivotType;

	[Header("跟随的2D对象的x轴偏移, followTrans不为空有效")]
	public float deltaFollowX;

	[Header("跟随的2D对象的x轴偏移百分比, followTrans不为空有效")]
	public float deltaFollowXPercent;

	[Header("跟随的2D对象的y轴偏移, followTrans不为空有效")]
	public float deltaFollowY;

	[Header("跟随的2D对象的y轴偏移百分比, followTrans不为空有效")]
	public float deltaFollowYPercent;

	private Vector3 initPos;

	private Vector3 _worldPos = Vector3.zero;

	[Header("模型是否始终适配")]
	public bool isAdjustUpdate = true;

	[Header("用模型头部去适配，通常用脚")]
	public bool fixedTop;

	public float _modelHeight;

	private float _modelAnchorToBody;

	private float _modelDeltaZ;

	private float _modelDeltaX;

	private void OnEnable()
	{
		initPos = transform.position;
		AdjustPos();
	}

	public void SetModelHeight(float height)
	{
		_modelHeight = height;
		AdjustPos();
	}

	public void SetBindObject(RectTransform obj, float height = 0f, float anchorToBody = 0f, float deltaZ = 0f, float deltaX = 0f)
	{
		followTrans = obj;
		_modelHeight = height;
		_modelAnchorToBody = anchorToBody;
		_modelDeltaZ = deltaZ;
		_modelDeltaX = deltaX;
	}

	public void SetCharacterBounds()
	{
		SkinnedMeshRenderer[] componentsInChildren = transform.GetComponentsInChildren<SkinnedMeshRenderer>();
		foreach (SkinnedMeshRenderer obj in componentsInChildren)
		{
			Bounds bounds = obj.bounds;
			bounds.extents = new Vector3(5f, 5f, 5f);
			obj.bounds = bounds;
		}
	}

	private void AdjustPos()
	{
		float num = deltaZ;
		float num2 = CameraFitForNarrowScreen.GetEffectiveVerticalFov(Camera.main) * (MathF.PI / 180f);
		float num3 = 2f * deltaZ * Mathf.Tan(num2 / 2f);
		float num4 = num3 * Camera.main.aspect;
		if (followTrans != null)
		{
			Rect rect = followTrans.rect;
			Vector2 vector = rect.center;
			switch (followPivotType)
			{
			case FollowPivotType.Center:
				vector = rect.center;
				break;
			case FollowPivotType.LeftBottom:
				vector = new Vector2(rect.xMin, rect.yMin);
				break;
			case FollowPivotType.LeftTop:
				vector = new Vector2(rect.xMin, rect.yMax);
				break;
			case FollowPivotType.RightBottom:
				vector = new Vector2(rect.xMax, rect.yMin);
				break;
			case FollowPivotType.RightTop:
				vector = new Vector2(rect.xMax, rect.yMax);
				break;
			case FollowPivotType.CenterTop:
				vector = new Vector2(rect.center.x, rect.yMax);
				break;
			case FollowPivotType.RightCenter:
				vector = new Vector2(rect.xMax, rect.center.y);
				break;
			case FollowPivotType.LeftCenter:
				vector = new Vector2(rect.xMin, rect.center.y);
				break;
			case FollowPivotType.CenterBottom:
				vector = new Vector2(rect.center.x, rect.yMin);
				break;
			}
			RectTransform component = UIManager.root.GetComponent<RectTransform>();
			float value;
			float value2;
			if (component != null)
			{
				Vector2 vector2 = component.InverseTransformPoint(followTrans.TransformPoint(vector));
				Rect rect2 = component.rect;
				value = (vector2.x - rect2.xMin) / rect2.width;
				value2 = (vector2.y - rect2.yMin) / rect2.height;
				value = Mathf.Clamp01(value);
				value2 = Mathf.Clamp01(value2);
				if (fillFollowTrans)
				{
					num = _modelHeight / (followTrans.rect.height / rect2.height) / (2f * Mathf.Tan(num2 / 2f));
					num3 = 2f * num * Mathf.Tan(num2 / 2f);
					num4 = num3 * Camera.main.aspect;
				}
			}
			else
			{
				Vector3 vector3 = Camera.main.WorldToScreenPoint(followTrans.TransformPoint(vector));
				value = vector3.x / (float)Screen.width;
				value2 = vector3.y / (float)Screen.height;
				Debug.LogError("rootRectTransform is null");
			}
			Vector3 position = new Vector3((value - 0.5f + deltaFollowXPercent) * num4 + deltaFollowX, (value2 - 0.5f + deltaFollowYPercent) * num3 + deltaFollowY, num);
			_worldPos = Camera.main.transform.TransformPoint(position);
			_worldPos.y -= _modelAnchorToBody;
			_worldPos.z -= _modelDeltaZ;
			_worldPos.x -= _modelDeltaX;
			if (fixedTop)
			{
				_worldPos.y -= _modelHeight;
			}
			transform.position = _worldPos;
		}
		else if (xFitType == AxisXFitType.None && yFitType == AxisYFitType.None)
		{
			transform.position = initPos;
		}
		else
		{
			float x = 0f;
			if (xFitType == AxisXFitType.Left)
			{
				x = (-0.5f + deltaXPercent) * num4 + deltaX;
			}
			else if (xFitType == AxisXFitType.Right)
			{
				x = (0.5f + deltaXPercent) * num4 + deltaX;
			}
			else if (xFitType == AxisXFitType.Middle)
			{
				x = deltaXPercent * num4 + deltaX;
			}
			float y = 0f;
			if (yFitType == AxisYFitType.Top)
			{
				y = (0.5f + deltaYPercent) * num3 + deltaY;
			}
			else if (yFitType == AxisYFitType.Bottom)
			{
				y = (-0.5f + deltaYPercent) * num3 + deltaY;
			}
			else if (yFitType == AxisYFitType.Middle)
			{
				y = deltaYPercent * num3 + deltaY;
			}
			Vector3 position2 = new Vector3(x, y, num);
			_worldPos = Camera.main.transform.TransformPoint(position2);
			if (xFitType == AxisXFitType.None)
			{
				_worldPos.x = initPos.x;
			}
			if (yFitType == AxisYFitType.None)
			{
				_worldPos.y = initPos.y;
			}
			if (fixedTop)
			{
				_worldPos.y -= _modelHeight;
			}
			transform.position = _worldPos;
		}
	}

	private void LateUpdate()
	{
		if (isAdjustUpdate)
		{
			AdjustPos();
		}
	}
}
