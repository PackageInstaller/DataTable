using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using UnityEngine;

namespace Lens.Framework.Extension;

public static class RelativeExtension
{
	public static void SetRelativeEulerAngles(this Transform transform, Vector3 eulerAngles)
	{
		transform.eulerAngles = eulerAngles;
	}

	public static Vector3 GetRelativeEulerAngles(this Transform transform)
	{
		return transform.localEulerAngles;
	}

	public static Vector3 RelativeTransformPoint(this Transform transform, Vector3 offset)
	{
		offset = transform.rotation * offset;
		return transform.position + offset;
	}

	public static void GetRelativeTransformPoint(this Transform transform, float x1, float y1, float z1, out float x, out float y, out float z)
	{
		Vector3 vector = new Vector3(x1, y1, z1);
		vector = transform.rotation * vector;
		Vector3 vector2 = transform.position + vector;
		x = vector2.x;
		y = vector2.y;
		z = vector2.z;
	}

	public static Tweener DORelativeShakePosition(this Transform target, float duration, float strength = 1f, int vibrato = 10, float randomness = 90f, bool snapping = false, bool fadeOut = true)
	{
		return target.DOShakePosition(duration, strength, vibrato, randomness, snapping, fadeOut);
	}

	public static TweenerCore<Vector3, Vector3, VectorOptions> DORelativeMove(this Transform target, Vector3 endValue, float duration, bool snapping = false)
	{
		return target.DOLocalMove(endValue, duration, snapping);
	}
}
