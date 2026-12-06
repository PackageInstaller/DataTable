using UnityEngine;

public static class GMBKLJBHHCF
{
	public static BCMOLLNFFII AJMONHPIMIK(Camera NBKOHMKKJII, Vector2 ACCPPFCJFKG)
	{
		Vector3 vector = MCAOGBGOKHJ(NBKOHMKKJII, ACCPPFCJFKG);
		if (ACCPPFCJFKG.sqrMagnitude < 0.001f)
		{
			return BCMOLLNFFII.Dir_Invalid;
		}
		if (Mathf.Abs(vector.x) > Mathf.Abs(vector.z))
		{
			if (vector.x > 0f)
			{
				return BCMOLLNFFII.Dir_Right;
			}
			return BCMOLLNFFII.Dir_Left;
		}
		if (vector.z > 0f)
		{
			return BCMOLLNFFII.Dir_Forward;
		}
		return BCMOLLNFFII.Dir_Back;
	}

	public static BCMOLLNFFII CGOFIEGEMJP(Camera NBKOHMKKJII, Vector2 ACCPPFCJFKG)
	{
		Vector3 vector = MCAOGBGOKHJ(NBKOHMKKJII, ACCPPFCJFKG);
		if (ACCPPFCJFKG.sqrMagnitude < 0.001f)
		{
			return BCMOLLNFFII.Dir_Invalid;
		}
		float num = Mathf.Atan2(vector.z, vector.x) * 57.29578f;
		if (num < 0f)
		{
			num += 360f;
		}
		if (num >= 330f || num < 30f)
		{
			return BCMOLLNFFII.Dir_Right;
		}
		if (num >= 30f && num < 60f)
		{
			return BCMOLLNFFII.Dir_Right_Forward;
		}
		if (num >= 60f && num < 120f)
		{
			return BCMOLLNFFII.Dir_Forward;
		}
		if (num >= 120f && num < 150f)
		{
			return BCMOLLNFFII.Dir_Left_Forward;
		}
		if (num >= 150f && num < 210f)
		{
			return BCMOLLNFFII.Dir_Left;
		}
		if (num >= 210f && num < 240f)
		{
			return BCMOLLNFFII.Dir_Left_Back;
		}
		if (num >= 240f && num < 300f)
		{
			return BCMOLLNFFII.Dir_Back;
		}
		if (num >= 300f && num < 330f)
		{
			return BCMOLLNFFII.Dir_Right_Back;
		}
		return BCMOLLNFFII.Dir_Invalid;
	}

	public static Vector3 MCAOGBGOKHJ(Camera NBKOHMKKJII, Vector2 BGAIJFMBHHM)
	{
		Vector3 forward = NBKOHMKKJII.transform.forward;
		Vector3 right = NBKOHMKKJII.transform.right;
		forward.y = 0f;
		right.y = 0f;
		forward.Normalize();
		right.Normalize();
		return (right * BGAIJFMBHHM.x + forward * BGAIJFMBHHM.y).normalized;
	}
}
