using UnityEngine;
using UnityEngine.AI;

public static class MLJGOCMEKNM
{
	private const float MMMKPBPEEIN = 0.01f;

	public static bool NKDEPGFLBOL(Vector3 IDKHCOFMHOL, float FLFFOBIOCPG, int OHMOPGFMDLD, out float KLCPEBDGJAM)
	{
		KLCPEBDGJAM = IDKHCOFMHOL.y;
		if (!NavMesh.SamplePosition(IDKHCOFMHOL, out var hit, FLFFOBIOCPG, OHMOPGFMDLD))
		{
			return false;
		}
		float num = hit.position.x - IDKHCOFMHOL.x;
		float num2 = hit.position.z - IDKHCOFMHOL.z;
		if (num * num + num2 * num2 > 0.0001f)
		{
			return false;
		}
		KLCPEBDGJAM = hit.position.y;
		return true;
	}
}
