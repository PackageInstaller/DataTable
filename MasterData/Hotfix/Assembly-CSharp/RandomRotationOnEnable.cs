using System;
using UnityEngine;

[ExecuteAlways]
public class RandomRotationOnEnable : MonoBehaviour
{
	[Serializable]
	public struct AxisRandomSetting
	{
		public bool enabled;

		public Vector2 angleRange;
	}

	public AxisRandomSetting xAxis = new AxisRandomSetting
	{
		enabled = true,
		angleRange = new Vector2(-180f, 180f)
	};

	public AxisRandomSetting yAxis = new AxisRandomSetting
	{
		enabled = true,
		angleRange = new Vector2(-180f, 180f)
	};

	public AxisRandomSetting zAxis = new AxisRandomSetting
	{
		enabled = true,
		angleRange = new Vector2(-180f, 180f)
	};

	private void OnEnable()
	{
		Vector3 zero = Vector3.zero;
		if (xAxis.enabled)
		{
			zero.x = UnityEngine.Random.Range(Mathf.Min(xAxis.angleRange.x, xAxis.angleRange.y), Mathf.Max(xAxis.angleRange.x, xAxis.angleRange.y));
		}
		if (yAxis.enabled)
		{
			zero.y = UnityEngine.Random.Range(Mathf.Min(yAxis.angleRange.x, yAxis.angleRange.y), Mathf.Max(yAxis.angleRange.x, yAxis.angleRange.y));
		}
		if (zAxis.enabled)
		{
			zero.z = UnityEngine.Random.Range(Mathf.Min(zAxis.angleRange.x, zAxis.angleRange.y), Mathf.Max(zAxis.angleRange.x, zAxis.angleRange.y));
		}
		transform.rotation = Quaternion.Euler(zero);
	}
}
