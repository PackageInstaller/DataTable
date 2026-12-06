using UnityEngine;

namespace CustomLive2d;

public class CustomLive2dMotionDataList : ScriptableObject
{
	[SerializeField]
	public CustomLive2dMotionData[] ListMotion;

	public void AJCOJCMIPFJ(int FDEEDGCLEIF, string LLJFIHGHKJK, int EKBHLHACOJD, string BLDBPLGAPEH, CustomLive2dDrawableData IKJAJAGAAOA)
	{
		if (ListMotion != null && FDEEDGCLEIF < ListMotion.Length && !(ListMotion[FDEEDGCLEIF] == null))
		{
			ListMotion[FDEEDGCLEIF].AJCOJCMIPFJ(EKBHLHACOJD, BLDBPLGAPEH, IKJAJAGAAOA);
		}
	}

	public CustomLive2dMotionDataList()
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

	public void JCLPIIBBDOM(int FDEEDGCLEIF, string LLJFIHGHKJK, string[] ADFNDAOIILE)
	{
		if (ListMotion[FDEEDGCLEIF] == null)
		{
			CustomLive2dMotionData customLive2dMotionData = ScriptableObject.CreateInstance<CustomLive2dMotionData>();
			customLive2dMotionData.name = LLJFIHGHKJK;
			customLive2dMotionData.LPGHBBNLIFA(LLJFIHGHKJK, ADFNDAOIILE);
			ListMotion[FDEEDGCLEIF] = customLive2dMotionData;
		}
	}

	public void KBDNGGENPOG(int FDEEDGCLEIF, int[] GHMPFINIHGE)
	{
		if (ListMotion != null && FDEEDGCLEIF < ListMotion.Length && !(ListMotion[FDEEDGCLEIF] == null))
		{
			ListMotion[FDEEDGCLEIF].FOCMFAINHCC(GHMPFINIHGE);
		}
	}

	public void LPGHBBNLIFA(int DHJENKJPPDC)
	{
		ListMotion = new CustomLive2dMotionData[DHJENKJPPDC];
	}
}
