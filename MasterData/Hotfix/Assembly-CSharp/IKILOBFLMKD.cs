using BehaviorDesigner.Runtime;
using UnityEngine;

public static class IKILOBFLMKD
{
	public static FLLFKOEHIMD MHCCBMAIGMF(BehaviorSource FMGBCAOKFJB)
	{
		if (FMGBCAOKFJB == null)
		{
			Debug.LogError("BehaviorTreeAdapterFactory: behaviorSource is null");
			return null;
		}
		return new NJEHPOHOMPI(FMGBCAOKFJB);
	}

	public static FLLFKOEHIMD OJALHBNNBNP(ODIIHJFHOJD OBAAKJGKDAE, out DNGICGIPFCF CDDGKLNPDEP)
	{
		if (OBAAKJGKDAE == null)
		{
			Debug.LogError("BehaviorTreeAdapterFactory: aiSys is null");
			CDDGKLNPDEP = null;
			return null;
		}
		return new GIPJDDMBGLJ(OBAAKJGKDAE, CDDGKLNPDEP = new DNGICGIPFCF());
	}
}
