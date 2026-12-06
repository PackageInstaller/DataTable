using System;
using UnityEngine;

public class BPIOLHJIJDD
{
	public static Vector3 MCELKAFCMCF(Vector3 ACCGGGPIHAM, Vector3 FMDHHEJLPML, float GIANBBJADPH)
	{
		if (ACCGGGPIHAM == Vector3.zero && FMDHHEJLPML == Vector3.zero)
		{
			return Vector3.zero;
		}
		float magnitude = ACCGGGPIHAM.magnitude;
		float magnitude2 = FMDHHEJLPML.magnitude;
		Vector3 normalized = ACCGGGPIHAM.normalized;
		Vector3 normalized2 = FMDHHEJLPML.normalized;
		Quaternion a = Quaternion.LookRotation(normalized);
		Quaternion b = Quaternion.LookRotation(normalized2);
		Quaternion quaternion = Quaternion.Slerp(a, b, GIANBBJADPH);
		float num = Mathf.Lerp(magnitude, magnitude2, GIANBBJADPH);
		return quaternion * Vector3.forward * num;
	}

	public static Vector2 MCELKAFCMCF(Vector2 ACCGGGPIHAM, Vector2 FMDHHEJLPML, float GIANBBJADPH)
	{
		float a = Mathf.Atan2(ACCGGGPIHAM.y, ACCGGGPIHAM.x) * 57.29578f;
		float b = Mathf.Atan2(FMDHHEJLPML.y, FMDHHEJLPML.x) * 57.29578f;
		float num = Mathf.LerpAngle(a, b, GIANBBJADPH);
		float num2 = Mathf.Lerp(ACCGGGPIHAM.magnitude, FMDHHEJLPML.magnitude, GIANBBJADPH);
		return new Vector2(Mathf.Cos(num * ((float)Math.PI / 180f)), Mathf.Sin(num * ((float)Math.PI / 180f))) * num2;
	}

	public BPIOLHJIJDD()
	{
		//IL_0003: Invalid comparison between Unknown and I
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}
}
