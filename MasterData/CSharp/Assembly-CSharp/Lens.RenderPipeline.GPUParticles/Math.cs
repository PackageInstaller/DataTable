using UnityEngine;

namespace Lens.RenderPipeline.GPUParticles;

public static class Math
{
	public static Vector3 GetPointInBounds(Bounds bounds)
	{
		Vector3 size = bounds.size;
		Vector3 center = bounds.center;
		Vector3 vector = new Vector3(Random.Range(-0.5f, 0.5f) * size.x, Random.Range(-0.5f, 0.5f) * size.y, Random.Range(-0.5f, 0.5f) * size.z);
		float num = 10f;
		vector.x = Mathf.FloorToInt(vector.x * num);
		vector.y = Mathf.FloorToInt(vector.y * num);
		vector.z = Mathf.FloorToInt(vector.z * num);
		vector /= num;
		return vector + center;
	}
}
