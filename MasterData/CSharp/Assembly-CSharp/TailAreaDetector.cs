using System;
using System.Collections.Generic;
using Lens.Framework.Managers;
using UnityEngine;
using UnityEngine.InputSystem.LowLevel;

public class TailAreaDetector : MonoBehaviour
{
	[Header("尾巴路径")]
	public string tailPath;

	[Header("尾巴骨骼")]
	public List<Transform> tailBones = new List<Transform>();

	[Header("尾巴半径")]
	public float defaultRadius = 0.15f;

	public float[] segmentRadii;

	[Header("检测设置")]
	[SerializeField]
	private Camera targetCamera;

	[SerializeField]
	private bool detectMouseEveryFrame = true;

	public Action<float> onStrokeStart;

	public Action<float> onStrokeing;

	public Action<float> onStrokeEnd;

	private float _previousTailPosition;

	private float _currentTailPosition;

	private bool _trackingCurrentPress;

	private bool _blockCurrentPress;

	private float[] _referenceSegmentLengths;

	private float[] _referenceSegmentStarts;

	private float _referenceTotalLength;

	private Ray _lastRay;

	private bool _hasLastRay;

	private bool _prevGamepadButton;

	public bool IsTouching { get; private set; }

	private void LateUpdate()
	{
		Vector3 pos;
		bool flag;
		bool flag2;
		bool flag3;
		if (InputManager.IsEnableGamePad && InputManager.IsEnableVirtualMouse)
		{
			pos = InputManager.GetVirtualMousePosition();
			bool virtualMouseButton = InputManager.GetVirtualMouseButton(MouseButton.Left);
			flag = virtualMouseButton && !_prevGamepadButton;
			flag2 = !virtualMouseButton && _prevGamepadButton;
			flag3 = virtualMouseButton;
			_prevGamepadButton = virtualMouseButton;
		}
		else
		{
			pos = Input.mousePosition;
			flag = Input.GetMouseButtonDown(0);
			flag2 = Input.GetMouseButtonUp(0);
			flag3 = Input.GetMouseButton(0);
		}
		if (flag)
		{
			_trackingCurrentPress = false;
			_blockCurrentPress = false;
			Camera camera = ((targetCamera != null) ? targetCamera : Camera.main);
			if (camera == null)
			{
				_blockCurrentPress = true;
				return;
			}
			Ray ray = camera.ScreenPointToRay(pos);
			if (TryGetTailPosition(ray, out var tailPosition))
			{
				_trackingCurrentPress = true;
				UpdateStrokeState(touching: true, tailPosition);
			}
			else
			{
				_blockCurrentPress = true;
			}
		}
		else if (flag2)
		{
			if (_trackingCurrentPress)
			{
				EndCurrentStroke();
			}
			_trackingCurrentPress = false;
			_blockCurrentPress = false;
		}
		else
		{
			if (!flag3 || _blockCurrentPress || !_trackingCurrentPress)
			{
				return;
			}
			Camera camera2 = ((targetCamera != null) ? targetCamera : Camera.main);
			if (camera2 == null)
			{
				EndCurrentPress();
				return;
			}
			Ray ray2 = camera2.ScreenPointToRay(pos);
			if (TryGetTailPosition(ray2, out var tailPosition2))
			{
				UpdateStrokeState(touching: true, tailPosition2);
			}
			else
			{
				EndCurrentPress();
			}
		}
	}

	private void EndCurrentPress()
	{
		if (_trackingCurrentPress)
		{
			EndCurrentStroke();
		}
		_trackingCurrentPress = false;
		_blockCurrentPress = true;
	}

	private void OnApplicationFocus(bool hasFocus)
	{
		if (!hasFocus)
		{
			EndCurrentPress();
		}
	}

	private void OnApplicationPause(bool pauseStatus)
	{
		if (pauseStatus)
		{
			EndCurrentPress();
		}
	}

	public void SetActor(GameObject actor)
	{
		EndCurrentStroke();
		tailBones.Clear();
		if (!(actor == null))
		{
			Transform transform = FindTransformByPath(actor.transform, tailPath);
			if (transform == null)
			{
				Debug.LogWarning("[TailAreaDetector] 未找到尾巴节点：" + tailPath, actor);
				return;
			}
			CollectBones(transform, tailBones);
			RebuildTailLengthCache();
		}
	}

	private void RebuildTailLengthCache()
	{
		int num = ((tailBones != null) ? Mathf.Max(0, tailBones.Count - 1) : 0);
		_referenceSegmentLengths = new float[num];
		_referenceSegmentStarts = new float[num];
		_referenceTotalLength = 0f;
		for (int i = 0; i < num; i++)
		{
			_referenceSegmentStarts[i] = _referenceTotalLength;
			Transform transform = tailBones.get_Item(i);
			Transform transform2 = tailBones.get_Item(i + 1);
			if (!(transform == null) && !(transform2 == null))
			{
				float num2 = Vector3.Distance(transform.position, transform2.position);
				_referenceSegmentLengths[i] = num2;
				_referenceTotalLength += num2;
			}
		}
	}

	public bool IsRayTouchingTail(Ray ray)
	{
		float tailPosition;
		return TryGetTailPosition(ray, out tailPosition);
	}

	public bool TryGetTailPosition(Ray ray, out float tailPosition)
	{
		tailPosition = 0f;
		_lastRay = ray;
		_hasLastRay = true;
		if (tailBones == null || tailBones.Count < 2)
		{
			return false;
		}
		float num = 0f;
		for (int i = 0; i < tailBones.Count - 1; i++)
		{
			Transform transform = tailBones.get_Item(i);
			Transform transform2 = tailBones.get_Item(i + 1);
			if (!(transform == null) && !(transform2 == null))
			{
				num += Vector3.Distance(transform.position, transform2.position);
			}
		}
		if (num <= Mathf.Epsilon)
		{
			return false;
		}
		bool result = false;
		float num2 = float.MaxValue;
		float num3 = 0f;
		for (int j = 0; j < tailBones.Count - 1; j++)
		{
			Transform transform3 = tailBones.get_Item(j);
			Transform transform4 = tailBones.get_Item(j + 1);
			if (transform3 == null || transform4 == null)
			{
				continue;
			}
			Vector3 position = transform3.position;
			Vector3 position2 = transform4.position;
			float num4 = Vector3.Distance(position, position2);
			if (!(num4 <= Mathf.Epsilon))
			{
				ClosestPointsRaySegment(ray, position, position2, out var rayT, out var segmentT, out var rayPoint, out var segmentPoint);
				float boneRadius = GetBoneRadius(j);
				float boneRadius2 = GetBoneRadius(j + 1);
				float num5 = Mathf.Lerp(boneRadius, boneRadius2, segmentT);
				if ((rayPoint - segmentPoint).sqrMagnitude <= num5 * num5 && rayT < num2)
				{
					result = true;
					num2 = rayT;
					tailPosition = GetStableTailPosition(j, segmentT);
				}
				num3 += num4;
			}
		}
		return result;
	}

	private float GetStableTailPosition(int segmentIndex, float segmentT)
	{
		if (_referenceSegmentLengths != null && _referenceSegmentStarts != null && segmentIndex >= 0 && segmentIndex < _referenceSegmentLengths.Length && _referenceTotalLength > 1E-06f)
		{
			return Mathf.Clamp01((_referenceSegmentStarts[segmentIndex] + _referenceSegmentLengths[segmentIndex] * Mathf.Clamp01(segmentT)) / _referenceTotalLength);
		}
		int num = tailBones.Count - 1;
		if (num <= 0)
		{
			return 0f;
		}
		return Mathf.Clamp01(((float)segmentIndex + segmentT) / (float)num);
	}

	public void ProcessRay(Ray ray)
	{
		bool touching = TryGetTailPosition(ray, out var tailPosition);
		UpdateStrokeState(touching, tailPosition);
	}

	public void EndCurrentStroke()
	{
		if (IsTouching)
		{
			IsTouching = false;
			onStrokeEnd?.Invoke(_currentTailPosition);
		}
	}

	private void UpdateStrokeState(bool touching, float tailPosition)
	{
		if (!touching)
		{
			EndCurrentStroke();
			return;
		}
		_currentTailPosition = tailPosition;
		if (!IsTouching)
		{
			IsTouching = true;
			onStrokeStart?.Invoke(tailPosition);
		}
		else
		{
			onStrokeing?.Invoke(tailPosition);
		}
	}

	private float GetBoneRadius(int boneIndex)
	{
		if (segmentRadii == null || boneIndex < 0 || boneIndex >= segmentRadii.Length)
		{
			return defaultRadius;
		}
		return Mathf.Max(0f, segmentRadii[boneIndex]);
	}

	private static void ClosestPointsRaySegment(Ray ray, Vector3 segmentStart, Vector3 segmentEnd, out float rayT, out float segmentT, out Vector3 rayPoint, out Vector3 segmentPoint)
	{
		Vector3 normalized = ray.direction.normalized;
		Vector3 vector = segmentEnd - segmentStart;
		Vector3 rhs = ray.origin - segmentStart;
		float sqrMagnitude = vector.sqrMagnitude;
		if (sqrMagnitude <= Mathf.Epsilon)
		{
			segmentT = 0f;
			segmentPoint = segmentStart;
			rayT = Mathf.Max(0f, Vector3.Dot(segmentPoint - ray.origin, normalized));
			rayPoint = ray.origin + normalized * rayT;
			return;
		}
		float num = Vector3.Dot(normalized, vector);
		float num2 = Vector3.Dot(normalized, rhs);
		float num3 = Vector3.Dot(vector, rhs);
		float num4 = sqrMagnitude - num * num;
		if (Mathf.Abs(num4) > 1E-06f)
		{
			segmentT = (num3 - num * num2) / num4;
		}
		else
		{
			segmentT = num3 / sqrMagnitude;
		}
		segmentT = Mathf.Clamp01(segmentT);
		segmentPoint = segmentStart + vector * segmentT;
		rayT = Vector3.Dot(segmentPoint - ray.origin, normalized);
		rayT = Mathf.Max(0f, rayT);
		rayPoint = ray.origin + normalized * rayT;
		segmentT = Vector3.Dot(rayPoint - segmentStart, vector) / sqrMagnitude;
		segmentT = Mathf.Clamp01(segmentT);
		segmentPoint = segmentStart + vector * segmentT;
		rayT = Vector3.Dot(segmentPoint - ray.origin, normalized);
		rayT = Mathf.Max(0f, rayT);
		rayPoint = ray.origin + normalized * rayT;
	}

	private static Transform FindTransformByPath(Transform actorRoot, string path)
	{
		if (actorRoot == null)
		{
			return null;
		}
		if (string.IsNullOrWhiteSpace(path))
		{
			return actorRoot;
		}
		Transform transform = actorRoot.Find(path);
		if (transform != null)
		{
			return transform;
		}
		string nodeName = path;
		int num = path.LastIndexOf('/');
		if (num >= 0 && num < path.Length - 1)
		{
			nodeName = path.Substring(num + 1);
		}
		return FindChildRecursive(actorRoot, nodeName);
	}

	private static Transform FindChildRecursive(Transform parent, string nodeName)
	{
		if (parent.name == nodeName)
		{
			return parent;
		}
		for (int i = 0; i < parent.childCount; i++)
		{
			Transform transform = FindChildRecursive(parent.GetChild(i), nodeName);
			if (transform != null)
			{
				return transform;
			}
		}
		return null;
	}

	private static void CollectBones(Transform root, List<Transform> results)
	{
		Transform transform = root;
		while (transform != null)
		{
			results.Add(transform);
			if (transform.childCount != 0)
			{
				transform = transform.GetChild(0);
				continue;
			}
			break;
		}
	}
}
