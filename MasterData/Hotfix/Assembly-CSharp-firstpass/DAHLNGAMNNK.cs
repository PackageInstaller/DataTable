using UnityEngine;

public static class DAHLNGAMNNK
{
	public static void FNKEFJCPPBO(AnimationCurve PGOKBCDFBNF)
	{
	}

	public static void BPHLIBFGNND(AnimationCurve PGOKBCDFBNF, float IENKNKINHHF)
	{
		if (!(IENKNKINHHF <= 0f))
		{
			PGOKBCDFBNF.keys = CEEOPJADJGC(PGOKBCDFBNF, IENKNKINHHF);
		}
	}

	public static Keyframe[] CEEOPJADJGC(AnimationCurve PGOKBCDFBNF, float IENKNKINHHF)
	{
		Keyframe[] array = PGOKBCDFBNF.keys;
		int num = 1;
		while (num < array.Length - 1 && array.Length > 2)
		{
			Keyframe[] array2 = new Keyframe[array.Length - 1];
			int num2 = 0;
			for (int i = 0; i < array.Length; i++)
			{
				if (num != i)
				{
					array2[num2] = new Keyframe(array[i].time, array[i].value, array[i].inTangent, array[i].outTangent);
					num2++;
				}
			}
			AnimationCurve animationCurve = new AnimationCurve
			{
				keys = array2
			};
			float num3 = Mathf.Abs(animationCurve.Evaluate(array[num].time) - array[num].value);
			float time = array[num].time + (array[num - 1].time - array[num].time) * 0.5f;
			float time2 = array[num].time + (array[num + 1].time - array[num].time) * 0.5f;
			float num4 = Mathf.Abs(animationCurve.Evaluate(time) - PGOKBCDFBNF.Evaluate(time));
			float num5 = Mathf.Abs(animationCurve.Evaluate(time2) - PGOKBCDFBNF.Evaluate(time2));
			if (num3 < IENKNKINHHF && num4 < IENKNKINHHF && num5 < IENKNKINHHF)
			{
				array = array2;
			}
			else
			{
				num++;
			}
		}
		return array;
	}

	public static Quaternion KCLNODEGNPH(Quaternion AKGDDNJGIFJ, Quaternion HFPNIAIPPMH)
	{
		Quaternion result = new Quaternion(0f - HFPNIAIPPMH.x, 0f - HFPNIAIPPMH.y, 0f - HFPNIAIPPMH.z, 0f - HFPNIAIPPMH.w);
		Quaternion b = new Quaternion(Mathf.Lerp(AKGDDNJGIFJ.x, HFPNIAIPPMH.x, 0.5f), Mathf.Lerp(AKGDDNJGIFJ.y, HFPNIAIPPMH.y, 0.5f), Mathf.Lerp(AKGDDNJGIFJ.z, HFPNIAIPPMH.z, 0.5f), Mathf.Lerp(AKGDDNJGIFJ.w, HFPNIAIPPMH.w, 0.5f));
		Quaternion b2 = new Quaternion(Mathf.Lerp(AKGDDNJGIFJ.x, result.x, 0.5f), Mathf.Lerp(AKGDDNJGIFJ.y, result.y, 0.5f), Mathf.Lerp(AKGDDNJGIFJ.z, result.z, 0.5f), Mathf.Lerp(AKGDDNJGIFJ.w, result.w, 0.5f));
		float num = Quaternion.Angle(AKGDDNJGIFJ, b);
		if (!(Quaternion.Angle(AKGDDNJGIFJ, b2) < num))
		{
			return HFPNIAIPPMH;
		}
		return result;
	}

	public static void NHGNJOCJHBF(float LMPKNNDBFFF, AnimationCurve PGOKBCDFBNF)
	{
		Keyframe[] keys = PGOKBCDFBNF.keys;
		keys[keys.Length - 1].value = keys[0].value;
		float inTangent = Mathf.Lerp(keys[0].inTangent, keys[keys.Length - 1].inTangent, 0.5f);
		keys[0].inTangent = inTangent;
		keys[keys.Length - 1].inTangent = inTangent;
		float outTangent = Mathf.Lerp(keys[0].outTangent, keys[keys.Length - 1].outTangent, 0.5f);
		keys[0].outTangent = outTangent;
		keys[keys.Length - 1].outTangent = outTangent;
		keys[keys.Length - 1].time = LMPKNNDBFFF;
		PGOKBCDFBNF.keys = keys;
	}
}
