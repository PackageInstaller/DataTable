using UnityEngine;

public static class HEIGOPHOAMJ
{
	public static float LEOLGOBPGLC(Vector2 FEJNILNCPEL, Vector2 BHPNAHLMIHE)
	{
		/*Error: stloc 48 (out-of-bounds)*/;
		if (/*Error near IL_0004: Stack underflow*/ != /*Error near IL_0004: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public static float MCPLAJONOMJ(Vector3 FEJNILNCPEL, Vector3 BHPNAHLMIHE)
	{
		return Mathf.Atan2(BHPNAHLMIHE.z - FEJNILNCPEL.z, BHPNAHLMIHE.x - FEJNILNCPEL.x) * 57.29578f;
	}

	public static GameObject EJJBJKNHPED<T>(T EIPOGFFOLCB, string LOFOELMBDBM) where T : Component
	{
		Transform[] componentsInChildren = EIPOGFFOLCB.GetComponentsInChildren<Transform>();
		foreach (Transform transform in componentsInChildren)
		{
			if (transform.name == LOFOELMBDBM)
			{
				return transform.gameObject;
			}
		}
		Debug.LogError(LOFOELMBDBM + "子物体不存在！");
		return null;
	}

	public static Quaternion CCFDLODIKPD(this Vector3 MAFGBGEHLBJ)
	{
		if (!Mathf.Approximately(MAFGBGEHLBJ.sqrMagnitude, 1f))
		{
			MAFGBGEHLBJ.Normalize();
		}
		return Quaternion.LookRotation(MAFGBGEHLBJ);
	}
}
