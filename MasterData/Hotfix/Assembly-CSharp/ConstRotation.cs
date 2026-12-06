using System;
using UnityEngine;

public class ConstRotation : MonoBehaviour
{
	public static bool fixedUpdate;

	private Transform _cachedTransform;

	private Quaternion _destRot;

	private float _time;

	private bool _dirty;

	public static void Enable(Transform self, bool value)
	{
		Find(self).enabled = value;
	}

	public static void Rotate(Transform self, Quaternion rot, float time)
	{
		if (self.rotation != rot)
		{
			ConstRotation constRotation = Find(self);
			if (time == 0f)
			{
				constRotation._dirty = false;
				self.rotation = rot;
			}
			else
			{
				constRotation._dirty = true;
				constRotation._destRot = rot;
				constRotation._time = time;
			}
		}
	}

	public static void Tick(Transform self, float deltaTime)
	{
		Find(self).Tick(deltaTime);
	}

	private void Awake()
	{
		_cachedTransform = transform;
	}

	private void LateUpdate()
	{
		if (!fixedUpdate)
		{
			Tick(Time.deltaTime);
		}
	}

	private void FixedUpdate()
	{
		if (fixedUpdate)
		{
			Tick(Time.deltaTime);
		}
	}

	private static ConstRotation Find(Transform target)
	{
		ConstRotation constRotation = target.GetComponent<ConstRotation>();
		if (constRotation == null)
		{
			constRotation = target.gameObject.AddComponent<ConstRotation>();
		}
		return constRotation;
	}

	private void Tick(float deltaTime)
	{
		if (_dirty)
		{
			if ((double)Quaternion.Angle(_destRot, _cachedTransform.rotation) < 0.001)
			{
				_dirty = false;
				_cachedTransform.rotation = _destRot;
			}
			else
			{
				float maxDegreesDelta = deltaTime / _time * 180f / MathF.PI;
				_cachedTransform.rotation = Quaternion.RotateTowards(_cachedTransform.rotation, _destRot, maxDegreesDelta);
			}
		}
	}
}
