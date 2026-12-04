using System;

namespace BulletGraphInfo;

[Serializable]
public class JsonSerializedVector2
{
	public float valueX;

	public float valueY;

	public JsonSerializedVector2(float x, float y)
	{
		valueX = x;
		valueY = y;
	}
}
