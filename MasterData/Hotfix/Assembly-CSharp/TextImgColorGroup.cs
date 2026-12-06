using UnityEngine;

public class TextImgColorGroup : MonoBehaviour
{
	private TextImgColorList[] NJCPAAGCFIA;

	public void JPMGGLICMPB(int JFDBEBMJNEE)
	{
		if (AOGEBEECDLB())
		{
			TextImgColorList[] nJCPAAGCFIA = NJCPAAGCFIA;
			for (int i = 0; i < nJCPAAGCFIA.Length; i++)
			{
				nJCPAAGCFIA[i].JPMGGLICMPB(JFDBEBMJNEE);
			}
		}
	}

	public TextImgColorGroup()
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

	public void PNEEPLALPDA(int JFDBEBMJNEE)
	{
		if (AOGEBEECDLB())
		{
			TextImgColorList[] nJCPAAGCFIA = NJCPAAGCFIA;
			for (int i = 0; i < nJCPAAGCFIA.Length; i++)
			{
				nJCPAAGCFIA[i].PNEEPLALPDA(JFDBEBMJNEE);
			}
		}
	}

	private bool AOGEBEECDLB()
	{
		if (NJCPAAGCFIA == null)
		{
			NJCPAAGCFIA = GetComponentsInChildren<TextImgColorList>();
			if (NJCPAAGCFIA == null)
			{
				return false;
			}
		}
		return true;
	}
}
