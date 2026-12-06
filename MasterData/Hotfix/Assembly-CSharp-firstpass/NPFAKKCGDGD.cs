using UnityEngine;

public static class NPFAKKCGDGD
{
	public static float NPKIDPDDOOD(Vector2 DMBAEAFEIIJ, Vector2 DOEKIAEMJJE)
	{
		float current = Mathf.Atan2(DMBAEAFEIIJ.x, DMBAEAFEIIJ.y) * 57.29578f;
		float target = Mathf.Atan2(DOEKIAEMJJE.x, DOEKIAEMJJE.y) * 57.29578f;
		return Mathf.DeltaAngle(current, target);
	}

	public static bool NNJEFCPOACN(Vector2 DHJCDCCAMOA, Vector2 MMDAOCFNNBE, Vector2 EPCMFJADIGC, float JEOBKKJDPFE)
	{
		Vector2 vector = MMDAOCFNNBE - DHJCDCCAMOA;
		Vector2 vector2 = EPCMFJADIGC - DHJCDCCAMOA;
		float num = Vector2.Dot(vector, vector);
		float num2 = 2f * Vector2.Dot(vector2, vector);
		float num3 = Vector2.Dot(vector2, vector2) - JEOBKKJDPFE * JEOBKKJDPFE;
		float num4 = num2 * num2 - 4f * num * num3;
		if (num4 < 0f)
		{
			return false;
		}
		num4 = Mathf.Sqrt(num4);
		float num5 = 2f * num;
		float num6 = (num2 - num4) / num5;
		float num7 = (num2 + num4) / num5;
		if (num6 >= 0f && num6 <= 1f)
		{
			return true;
		}
		if (num7 >= 0f && num7 <= 1f)
		{
			return true;
		}
		return false;
	}

	public static Vector2 OHGJKNADPJK(Vector3 NECKPKCEBJM)
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xF9*/;
	}

	public static bool FLBMPCJKLHB(Vector2 DHJCDCCAMOA, Vector2 ACCPPFCJFKG, Vector2 EPCMFJADIGC, float JEOBKKJDPFE)
	{
		Vector2 vector = DHJCDCCAMOA + ACCPPFCJFKG;
		DHJCDCCAMOA -= EPCMFJADIGC;
		vector -= EPCMFJADIGC;
		float f = vector.x - DHJCDCCAMOA.x;
		float f2 = vector.y - DHJCDCCAMOA.y;
		float f3 = Mathf.Sqrt(Mathf.Pow(f, 2f) + Mathf.Pow(f2, 2f));
		float f4 = DHJCDCCAMOA.x * vector.y - vector.x * DHJCDCCAMOA.y;
		return Mathf.Pow(JEOBKKJDPFE, 2f) * Mathf.Pow(f3, 2f) - Mathf.Pow(f4, 2f) >= 0f;
	}

	public static float DONIAMKGAEB(Vector3 DMBAEAFEIIJ, Vector3 DOEKIAEMJJE)
	{
		float current = Mathf.Atan2(DMBAEAFEIIJ.x, DMBAEAFEIIJ.z) * 57.29578f;
		float target = Mathf.Atan2(DOEKIAEMJJE.x, DOEKIAEMJJE.z) * 57.29578f;
		return Mathf.DeltaAngle(current, target);
	}
}
