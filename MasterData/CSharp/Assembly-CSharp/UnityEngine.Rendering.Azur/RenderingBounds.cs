namespace UnityEngine.Rendering.Azur;

public static class RenderingBounds
{
	public static bool CloseEnughToRenderFullScreen(Camera camera, Vector3 center, float maxDistance, float minDistance)
	{
		Vector3 vector = camera.WorldToViewportPoint(center);
		if (vector.z < maxDistance && vector.z > minDistance)
		{
			return true;
		}
		return false;
	}

	public static Vector4 CalculateBounds(Camera camera, Vector3 extents, Vector3 center, Vector4 renderingBounds, float sizeIncrease)
	{
		Vector3 vector = extents + Vector3.one * sizeIncrease;
		Vector3 vector2 = center;
		Vector3[] array = new Vector3[8]
		{
			new Vector3(vector2.x + vector.x, vector2.y + vector.y, vector2.z + vector.z),
			new Vector3(vector2.x + vector.x, vector2.y + vector.y, vector2.z - vector.z),
			new Vector3(vector2.x + vector.x, vector2.y - vector.y, vector2.z + vector.z),
			new Vector3(vector2.x + vector.x, vector2.y - vector.y, vector2.z - vector.z),
			new Vector3(vector2.x - vector.x, vector2.y + vector.y, vector2.z + vector.z),
			new Vector3(vector2.x - vector.x, vector2.y + vector.y, vector2.z - vector.z),
			new Vector3(vector2.x - vector.x, vector2.y - vector.y, vector2.z + vector.z),
			new Vector3(vector2.x - vector.x, vector2.y - vector.y, vector2.z - vector.z)
		};
		for (int i = 0; i < 8; i++)
		{
			Vector3 vector3 = camera.WorldToViewportPoint(array[i]);
			if (!(vector3.z < 0f))
			{
				renderingBounds.x = Mathf.Min(vector3.x, renderingBounds.x);
				renderingBounds.y = Mathf.Min(vector3.y, renderingBounds.y);
				renderingBounds.z = Mathf.Max(vector3.x, renderingBounds.z);
				renderingBounds.w = Mathf.Max(vector3.y, renderingBounds.w);
			}
		}
		return renderingBounds;
	}
}
