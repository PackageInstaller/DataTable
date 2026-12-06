using UnityEngine;

public class ProgressBar_ItemActive : MonoBehaviour
{
	public GameObject[] Items;

	public float[] Range;

	public void EFNODPDPDBH(int JFDBEBMJNEE)
	{
		for (int i = 0; i < Items.Length; i++)
		{
			Items[i].SetActive(i == JFDBEBMJNEE);
		}
	}

	public ProgressBar_ItemActive()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (short)/*Error near IL_0003: Stack underflow*/;
		if (/*Error near IL_0005: Stack underflow*/ < /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public void EFNODPDPDBH(float DEFOAMHMDLH)
	{
		int num = 0;
		for (int i = 0; i < Range.Length; i++)
		{
			float num2 = -0.1f;
			if (i != 0)
			{
				num2 = Range[i - 1];
			}
			float num3 = Range[i];
			if (DEFOAMHMDLH > num2 && DEFOAMHMDLH <= num3)
			{
				num = i;
				break;
			}
		}
		for (int j = 0; j < Items.Length; j++)
		{
			Items[j].SetActive(j == num);
		}
	}
}
