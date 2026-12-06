using GameLogic.Helper;
using UnityEngine;

public class AwakenPicture : MonoBehaviour
{
	public static readonly int MAX_AWAKEN_LV = 7;

	public GameObject[] uiArrObj_lvNode = new GameObject[MAX_AWAKEN_LV];

	public void SetLv(int in_awakenLv)
	{
		int num = Mathf.Min(MAX_AWAKEN_LV - 1, Mathf.Max(in_awakenLv, 0));
		for (int i = 0; i < uiArrObj_lvNode.Length; i++)
		{
			GLMisc.SetActive(uiArrObj_lvNode[i], in_enable: false);
		}
		GLMisc.SetActive(uiArrObj_lvNode[num], in_enable: true);
	}

	public string GetAwakenText(int in_awakenLv)
	{
		int num = 0;
		GameObject gameObject = null;
		for (int i = 0; i < uiArrObj_lvNode.Length; i++)
		{
			GameObject gameObject2 = uiArrObj_lvNode[i];
			if (gameObject != gameObject2)
			{
				num++;
			}
			if (i == in_awakenLv)
			{
				break;
			}
			gameObject = gameObject2;
		}
		return num switch
		{
			1 => "A", 
			2 => "S", 
			3 => "SS", 
			4 => "SSS", 
			5 => "SSS+", 
			_ => string.Empty, 
		};
	}

	public VecInt2 GetAwakenStar(int in_awakenLv)
	{
		VecInt2 result = VecInt2.zero;
		int num = -1;
		int num2 = 1;
		GameObject gameObject = null;
		for (int i = 0; i < uiArrObj_lvNode.Length; i++)
		{
			GameObject gameObject2 = uiArrObj_lvNode[i];
			if (gameObject == gameObject2)
			{
				num2++;
			}
			else
			{
				if (num >= 0)
				{
					break;
				}
				num2 = 1;
			}
			if (in_awakenLv == i)
			{
				num = num2 - 1;
			}
			gameObject = gameObject2;
		}
		if (num >= 0)
		{
			result = new VecInt2(num, num2);
		}
		return result;
	}
}
