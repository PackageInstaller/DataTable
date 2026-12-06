using UnityEngine;

public class OJKPAILCEDA
{
	public int IMPNIAODJDG;

	public float PJNMNDJMMCP;

	public float KLHGNEOMGLN;

	public float JNODBMMODFG;

	public float[] OJLMHPMIEND;

	public OJKPAILCEDA()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Invalid field token*/;
	}

	public bool ANMNMAIBHPE()
	{
		if (IMPNIAODJDG <= 0)
		{
			Debug.LogError("mColumnOrRowCount shoud be > 0");
			return false;
		}
		if (PJNMNDJMMCP <= 0f)
		{
			Debug.LogError("mItemWidthOrHeight shoud be > 0");
			return false;
		}
		if (OJLMHPMIEND != null && OJLMHPMIEND.Length != IMPNIAODJDG)
		{
			Debug.LogError("mGroupOffsetArray.Length != mColumnOrRowCount");
			return false;
		}
		return true;
	}
}
