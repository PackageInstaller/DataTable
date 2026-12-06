using System;
using UnityEngine;

[Serializable]
[KLHOELNDKEP]
public class EditorGizmosSetting
{
	public Vector3 offsetPosition = Vector3.zero;

	public enGizmosDrawStyle drawStyle = enGizmosDrawStyle.Surface;

	public Color OutBoundColor = Color.grey;

	public Color FloorColor = new Color(Color.white.r, Color.white.g, Color.white.b, 0f);

	public Color WalkableColor = Color.green;

	public Color UnWalkableColor = Color.red;

	public Color SightColor = new Color(Color.yellow.r, Color.yellow.g, Color.yellow.b, 0f);

	public Color UnSightColor = new Color(Color.black.r, Color.black.g, Color.black.b, 0f);

	public Color ladderColor = Color.blue;

	[Range(0.1f, 1f)]
	public float ladderSizeScale = 0.9f;

	[Range(0.9f, 1f)]
	public float highlandSizeScale = 0.95f;

	public Color JNAOEIEMMII(OIIACMBPOFM DPHKIJKNJMH)
	{
		Color result = Color.white;
		switch (DPHKIJKNJMH)
		{
		case OIIACMBPOFM.OutBound:
			result = OutBoundColor;
			break;
		case OIIACMBPOFM.Walkable:
			result = WalkableColor;
			break;
		case OIIACMBPOFM.UnWalkable:
			result = UnWalkableColor;
			break;
		case OIIACMBPOFM.Sight:
			result = SightColor;
			break;
		case OIIACMBPOFM.UnSight:
			result = UnSightColor;
			break;
		case OIIACMBPOFM.Floor:
			result = FloorColor;
			break;
		case OIIACMBPOFM.Ladder:
			result = ladderColor;
			break;
		}
		return result;
	}
}
