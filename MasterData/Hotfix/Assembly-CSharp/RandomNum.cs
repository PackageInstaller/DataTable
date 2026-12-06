using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Text))]
public class RandomNum : MonoBehaviour
{
	public bool useThreeNum = true;

	public string useChrFirst;

	public string useChrEnd;

	public bool MyNumRandom;

	public Vector2Int MyNumRandomRange;

	public int numLenth;

	public void Awake()
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0004: Stack underflow*// checked((nint)/*Error near IL_0003: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	public void IEANLECGIFA()
	{
		Text component = GetComponent<Text>();
		if (!component)
		{
			return;
		}
		string text = (useThreeNum ? CPCHHGOFGPK.IKGGLHFGFJJ() : CPCHHGOFGPK.CHDCCPOANHL());
		if (MyNumRandom)
		{
			if (MyNumRandomRange.x > MyNumRandomRange.y)
			{
				MyNumRandomRange = new Vector2Int(MyNumRandomRange.y, MyNumRandomRange.x);
			}
			int num = Random.Range(MyNumRandomRange.x, MyNumRandomRange.y);
			int length = num.ToString().Length;
			length = Mathf.Max(numLenth, length);
			text = num.ToString().PadLeft(length, '0');
		}
		component.text = useChrFirst + text + useChrEnd;
	}

	public void KGMBJJKEPHM()
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0004: Stack underflow*// checked((nint)/*Error near IL_0003: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}
}
