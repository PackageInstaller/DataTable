using UnityEngine;
using UnityEngine.UI;

public class ProgressBar_ItemColor : MonoBehaviour
{
	public Graphic[] Items;

	public Color[] Colors;

	public void EFNODPDPDBH(int CCFNJIAIHMB)
	{
		int fBLOLLOFEGM = Colors.Length * CCFNJIAIHMB / Items.Length - 1;
		EFNODPDPDBH(fBLOLLOFEGM, CCFNJIAIHMB - 1);
	}

	public void GCLMOCACKOK()
	{
		Items = GetComponentsInChildren<Graphic>();
	}

	public ProgressBar_ItemColor()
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

	public void GMNOFAJHLEO()
	{
		if (Items == null || Items.Length == 0)
		{
			GCLMOCACKOK();
		}
		if (Items == null || Items.Length == 0)
		{
			return;
		}
		TextImgColorList component = Items[0].GetComponent<TextImgColorList>();
		if (!(component == null))
		{
			Colors = new Color[component.ImageColor.Count];
			for (int i = 0; i < Colors.Length; i++)
			{
				Colors[i] = component.ImageColor.get_Item(i);
			}
		}
	}

	public void EFNODPDPDBH(float DEFOAMHMDLH)
	{
		int nDMNMGOMDAJ = (int)(DEFOAMHMDLH * (float)Colors.Length) - 1;
		int fBLOLLOFEGM = (int)(DEFOAMHMDLH * (float)Items.Length) - 1;
		EFNODPDPDBH(fBLOLLOFEGM, nDMNMGOMDAJ);
	}

	private void EFNODPDPDBH(int FBLOLLOFEGM, int NDMNMGOMDAJ)
	{
		FBLOLLOFEGM = Mathf.Clamp(FBLOLLOFEGM, 0, Items.Length - 1);
		NDMNMGOMDAJ = Mathf.Clamp(NDMNMGOMDAJ, 0, Colors.Length - 1);
		for (int i = 0; i < Items.Length; i++)
		{
			if (!(Items[i] == null))
			{
				Items[i].gameObject.SetActive(i <= FBLOLLOFEGM);
				Items[i].color = Colors[NDMNMGOMDAJ];
			}
		}
	}
}
