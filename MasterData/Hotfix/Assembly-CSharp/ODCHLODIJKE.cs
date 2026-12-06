using System;
using Google.Protobuf.Collections;
using UnityEngine;

public class ODCHLODIJKE
{
	public const float ANGEMBHBBLI = 0.2f;

	public const float PAFGEHBBBFK = 64f;

	public static readonly Vector3 MIPKBECLAJG = Vector3.zero;

	public const float IAADCBMNHJD = 35f;

	public const float MOPIFMACJMO = 18f;

	public static float LICCNNJKIAB(Camera NBKOHMKKJII = null)
	{
		if (NBKOHMKKJII == null)
		{
			if (LKPKEOCIFAI.FNDKCHDODEH == null)
			{
				LKPKEOCIFAI.LBMFBKMKOMM(FFHMEDHDOCG.DDEILPGDLMM());
			}
			float num = LKPKEOCIFAI.FNDKCHDODEH.BHAONMIJKIP;
			RepeatedField<uint> repeatedField = LKPKEOCIFAI.FNDKCHDODEH.DMMMHAIDHKA;
			float x = repeatedField[0];
			float y = repeatedField[1];
			float fieldOfView = repeatedField[3];
			NBKOHMKKJII = new GameObject("RuntimeCamera", typeof(Camera)).GetComponent<Camera>();
			NBKOHMKKJII.enabled = false;
			NBKOHMKKJII.fieldOfView = fieldOfView;
			NBKOHMKKJII.transform.eulerAngles = new Vector3(x, y);
			NBKOHMKKJII.transform.position = -NBKOHMKKJII.transform.forward * num;
		}
		Vector3[] array = new Vector3[4];
		NBKOHMKKJII.CalculateFrustumCorners(new Rect(0f, 0f, 1f, 1f), NBKOHMKKJII.farClipPlane, Camera.MonoOrStereoscopicEye.Mono, array);
		float num2 = float.MaxValue;
		float num3 = float.MinValue;
		float num4 = float.MaxValue;
		float num5 = float.MinValue;
		for (int i = 0; i < 4; i++)
		{
			Vector3 normalized = NBKOHMKKJII.transform.TransformVector(array[i]).normalized;
			if (EGOMMBBEFBL(NBKOHMKKJII.transform.position, normalized, 0f, out var HCAMKFEPJJI))
			{
				num2 = Mathf.Min(num2, HCAMKFEPJJI.x);
				num3 = Mathf.Max(num3, HCAMKFEPJJI.x);
				num4 = Mathf.Min(num4, HCAMKFEPJJI.z);
				num5 = Mathf.Max(num5, HCAMKFEPJJI.z);
			}
			else
			{
				Debug.LogError("相机与地平面没有交点");
			}
		}
		return Mathf.Max(num3 - num2, num5 - num4);
	}

	public static bool EGOMMBBEFBL(Vector3 FPCBBCBABEO, Vector3 MAFGBGEHLBJ, float PELGAIMHMEL, out Vector3 HCAMKFEPJJI)
	{
		if (Mathf.Sign(PELGAIMHMEL - FPCBBCBABEO.y) * Mathf.Sign(MAFGBGEHLBJ.y) >= 0f && Mathf.Abs(MAFGBGEHLBJ.y) > 0f)
		{
			float num = (PELGAIMHMEL - FPCBBCBABEO.y) / MAFGBGEHLBJ.y;
			HCAMKFEPJJI = FPCBBCBABEO + MAFGBGEHLBJ * num;
			return true;
		}
		HCAMKFEPJJI = Vector3.zero;
		return false;
	}

	public static float DGDAICPKAEP(Vector3 MICLJJNHJEA, float LNCKHOIOCCK = 40f, float PGJKIKKCAPJ = 1.1f)
	{
		return PGJKIKKCAPJ * Mathf.Max(MICLJJNHJEA.x, MICLJJNHJEA.y, MICLJJNHJEA.z) / (0.4f * Mathf.Tan(LNCKHOIOCCK * ((float)Math.PI / 180f) / 2f));
	}

	public ODCHLODIJKE()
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
