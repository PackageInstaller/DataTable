using cfg.common;

namespace CSnap.Client;

public class StandaloneModifyAttrData
{
	public uint EntityId;

	public EPropertyEnum Attr;

	public float TargetValue;

	public float TotalTime;

	public float LastTime;

	private float CrossTime;

	public void SetTime(float startTime)
	{
		LastTime = startTime;
	}

	public bool CheckNeedModify()
	{
		return CrossTime < TotalTime;
	}

	public float GetModifyValue(float currentTime)
	{
		float num = currentTime - LastTime;
		float num2 = 0f;
		float num3 = 0f;
		if (TotalTime - CrossTime >= 1f)
		{
			if (num < 1f)
			{
				return 0f;
			}
			num2 = (int)num;
			num3 = num - num2;
		}
		else
		{
			num2 = num;
		}
		CrossTime += num2;
		LastTime = currentTime - num3;
		return num2 * TargetValue / TotalTime;
	}
}
