using UnityEngine;

public static class BPAJMFIAKAN
{
	public static Vector3 LPIDMICMOHP(Vector2 BJJDHHDBIEE, float INHCJODJGIC, float KKLLNAOJDIL, float INCAPKNEDAH, float OKHLPHNKJNN, float NBABLMOLAEL, float JBHNHOAFPLP)
	{
		float magnitude = BJJDHHDBIEE.magnitude;
		float num = ((KKLLNAOJDIL > 0f) ? Mathf.Clamp01(1f - magnitude / KKLLNAOJDIL) : 1f);
		float num2 = Mathf.Max(0f, OKHLPHNKJNN * num * INCAPKNEDAH);
		float num3 = INHCJODJGIC * num * INCAPKNEDAH;
		float num4 = ((NBABLMOLAEL > 0f && num2 > 0f) ? Mathf.Sqrt(2f * NBABLMOLAEL * num2) : 0f);
		float f = Mathf.Max(1f, JBHNHOAFPLP);
		float num5 = ((num4 > 0f) ? (num4 / NBABLMOLAEL + num4 / (NBABLMOLAEL * Mathf.Sqrt(f))) : 0f);
		float num6 = ((num5 > 1E-05f) ? (num3 / num5) : 0f);
		Vector2 vector = ((magnitude > 0.0001f) ? (BJJDHHDBIEE / magnitude) : Vector2.zero);
		return new Vector3(vector.x * num6, num4, vector.y * num6);
	}
}
