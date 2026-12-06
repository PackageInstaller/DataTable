using GameLogic.Helper;
using UnityEngine;

public class UIComponent_AttrChange : MonoBehaviour
{
	private static readonly int SIZE_SMALL = 32;

	private static readonly int SIZE_BIG = 40;

	public UILabel label_attrName;

	public UILabel label_before;

	public UILabel lable_after;

	public DEffect_Letter letter_attrAfter;

	public Transform trans_point;

	public GameObject uiObj_arrow;

	public GameObject uiObj_new;

	public void RefreshData(bool isBig, string name, int attrKey, int before, int after)
	{
		if (isBig)
		{
			GLMisc.SetActive(trans_point, in_enable: true);
			label_attrName.fontSize = SIZE_BIG;
			label_before.fontSize = SIZE_BIG;
			lable_after.fontSize = SIZE_BIG;
		}
		else
		{
			GLMisc.SetActive(trans_point, in_enable: false);
			label_attrName.fontSize = SIZE_SMALL;
			label_before.fontSize = SIZE_SMALL;
			lable_after.fontSize = SIZE_SMALL;
		}
		GLMisc.SetText(label_attrName, name);
		if (before == 0)
		{
			GLMisc.SetText(label_before, string.Empty);
			GLMisc.SetActive(uiObj_arrow, in_enable: false);
			GLMisc.SetActive(uiObj_new, in_enable: true);
		}
		else
		{
			GLMisc.SetText(label_before, GLMisc.GetAttributeValueText(attrKey, before));
			GLMisc.SetActive(uiObj_arrow, in_enable: true);
			GLMisc.SetActive(uiObj_new, in_enable: false);
		}
		letter_attrAfter.Begin(before, after, 0.7f, 0.04f, (float to) =>
		{
			GLMisc.SetText(lable_after, GLMisc.GetAttributeValueText(attrKey, (int)to));
		});
	}
}
