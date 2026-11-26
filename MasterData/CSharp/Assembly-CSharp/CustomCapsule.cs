using UnityEngine;

[ExecuteAlways]
public class CustomCapsule : MonoBehaviour
{
	public enum Dir
	{
		XPositive,
		XNegative
	}

	[Range(0f, 10f)]
	public float radius = 0.05f;

	[Range(0f, 10f)]
	public float height = 0.2f;

	public Dir Direction;

	[HideInInspector]
	public Vector3 start;

	[HideInInspector]
	public Vector3 end;

	private void Update()
	{
		Vector3 direction = GetDirection(Direction);
		start = transform.position;
		end = start + direction * height;
	}

	public Vector3 GetStart()
	{
		return start;
	}

	public Vector3 GetEnd()
	{
		return end;
	}

	public float GetRadius()
	{
		return radius;
	}

	private Vector3 GetDirection(Dir dir)
	{
		return dir switch
		{
			Dir.XPositive => transform.right, 
			Dir.XNegative => -transform.right, 
			_ => Vector3.zero, 
		};
	}
}
