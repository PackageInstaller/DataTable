using Live2D.Cubism.Framework.Json;
using UnityEngine;

namespace Live2D.Cubism.Framework.MotionFade;

public class CubismFadeMotionData : ScriptableObject
{
	[SerializeField]
	public string MotionName;

	[SerializeField]
	public float FadeInTime;

	[SerializeField]
	public float FadeOutTime;

	[SerializeField]
	public string[] ParameterIds;

	[SerializeField]
	public AnimationCurve[] ParameterCurves;

	[SerializeField]
	public float[] ParameterFadeInTimes;

	[SerializeField]
	public float[] ParameterFadeOutTimes;

	[SerializeField]
	public float MotionLength;

	public static CubismFadeMotionData DEHOBEDIHMI(CubismFadeMotionData EHOLDICLGHJ, CubismMotion3Json MEBIKNGFKKN, string LLJFIHGHKJK, float DLPDAJIEHCB, bool DCCLNOKMGOE = false, bool IFLOJECPFCD = false)
	{
		EHOLDICLGHJ.MotionName = LLJFIHGHKJK;
		EHOLDICLGHJ.MotionLength = DLPDAJIEHCB;
		EHOLDICLGHJ.FadeInTime = ((MEBIKNGFKKN.Meta.FadeInTime < 0f) ? 1f : MEBIKNGFKKN.Meta.FadeInTime);
		EHOLDICLGHJ.FadeOutTime = ((MEBIKNGFKKN.Meta.FadeOutTime < 0f) ? 1f : MEBIKNGFKKN.Meta.FadeOutTime);
		for (int i = 0; i < MEBIKNGFKKN.Curves.Length; i++)
		{
			CubismMotion3Json.SerializableCurve serializableCurve = MEBIKNGFKKN.Curves[i];
			if (!((serializableCurve.Target == "PartOpacity") & DCCLNOKMGOE) || IFLOJECPFCD)
			{
				EHOLDICLGHJ.ParameterIds[i] = serializableCurve.Id;
				EHOLDICLGHJ.ParameterFadeInTimes[i] = ((serializableCurve.FadeInTime < 0f) ? (-1f) : serializableCurve.FadeInTime);
				EHOLDICLGHJ.ParameterFadeOutTimes[i] = ((serializableCurve.FadeOutTime < 0f) ? (-1f) : serializableCurve.FadeOutTime);
				EHOLDICLGHJ.ParameterCurves[i] = new AnimationCurve(CubismMotion3Json.MKFFCLOOFAL(serializableCurve.Segments));
			}
		}
		return EHOLDICLGHJ;
	}

	public CubismFadeMotionData()
	{
		//IL_0003: Invalid comparison between Unknown and I8
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((long)/*Error near IL_0005: Stack underflow*/ <= checked((long)/*Error near IL_0003: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public static CubismFadeMotionData DEHOBEDIHMI(CubismMotion3Json MEBIKNGFKKN, string LLJFIHGHKJK, float DLPDAJIEHCB, bool DCCLNOKMGOE = false, bool PHPEMEAPLGJ = false)
	{
		CubismFadeMotionData cubismFadeMotionData = ScriptableObject.CreateInstance<CubismFadeMotionData>();
		int num = MEBIKNGFKKN.Curves.Length;
		cubismFadeMotionData.ParameterIds = new string[num];
		cubismFadeMotionData.ParameterFadeInTimes = new float[num];
		cubismFadeMotionData.ParameterFadeOutTimes = new float[num];
		cubismFadeMotionData.ParameterCurves = new AnimationCurve[num];
		return DEHOBEDIHMI(cubismFadeMotionData, MEBIKNGFKKN, LLJFIHGHKJK, DLPDAJIEHCB, DCCLNOKMGOE, PHPEMEAPLGJ);
	}
}
