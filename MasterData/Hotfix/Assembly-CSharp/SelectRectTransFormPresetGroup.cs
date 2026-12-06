using UnityEngine;

[DisallowMultipleComponent]
public class SelectRectTransFormPresetGroup : MonoBehaviour
{
	public int CurrentUseIndex;

	public SelectRectTransFormPreset[] selectRectTransFormPresets;

	public SelectRectTransFormPresetGroup()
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

	public void GGKJCGLJEKO(int JFDBEBMJNEE)
	{
		CurrentUseIndex = JFDBEBMJNEE;
		GGKJCGLJEKO();
	}

	public void GGKJCGLJEKO()
	{
		SelectRectTransFormPreset[] array = selectRectTransFormPresets;
		foreach (SelectRectTransFormPreset selectRectTransFormPreset in array)
		{
			if (!(null == selectRectTransFormPreset))
			{
				selectRectTransFormPreset.GGKJCGLJEKO(selectRectTransFormPreset.CurrentIndex == CurrentUseIndex);
			}
		}
	}

	private void Reset()
	{
		selectRectTransFormPresets = GetComponents<SelectRectTransFormPreset>();
	}
}
