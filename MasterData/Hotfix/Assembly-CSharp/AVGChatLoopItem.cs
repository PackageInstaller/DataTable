using CommonFrameWork;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Utage;

public class AVGChatLoopItem : AdvUguiBacklogTMP
{
	public int Index;

	public HorizontalOrVerticalLayoutGroup[] layouts;

	private RectTransform HFDIDHOHCOL;

	public void ANIMGFNGEAE()
	{
		textMeshProLogText.TextMeshPro.text = "";
		textMeshProCharacterName.TextMeshPro.text = "";
	}

	public void FEFCMDCNIAL(Rect ODKMBEEDKME)
	{
		if (HFDIDHOHCOL == null)
		{
			HFDIDHOHCOL = GetComponent<RectTransform>();
		}
		HFDIDHOHCOL.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, ODKMBEEDKME.width);
		HFDIDHOHCOL.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, ODKMBEEDKME.height);
		HFDIDHOHCOL.anchoredPosition = ODKMBEEDKME.position;
	}

	public Vector2 KLEJAIANGKL(string LOFOELMBDBM, string FCMKJABEDAA, float NEOOPPGEANC)
	{
		_ = textMeshProLogText.transform;
		Vector2 vector = default;
		float num = NEOOPPGEANC;
		for (int i = 0; i < layouts.Length; i++)
		{
			num -= (float)(layouts[i].padding.left + layouts[i].padding.right);
			vector.x += layouts[i].padding.left + layouts[i].padding.right;
			vector.y += layouts[i].padding.top + layouts[i].padding.bottom;
			RectTransform component = layouts[i].GetComponent<RectTransform>();
			num -= component.anchoredPosition.x;
			vector.x += component.anchoredPosition.x;
			vector.y += Mathf.Abs(component.anchoredPosition.y);
		}
		TMP_Text textMeshPro = textMeshProLogText.TextMeshPro;
		FCMKJABEDAA = ((!Singleton<AccountNetCmdHandler>.Instance.IsLogin()) ? FCMKJABEDAA.Replace(AdvEngine.NameStrForReplace, LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(AdvEngineController.CommanderHintID).EIMFKKINHMG.EFBNCCHMFCE) : FCMKJABEDAA.Replace(AdvEngine.NameStrForReplace, Singleton<AccountNetCmdHandler>.Instance.GetName()));
		Vector2 vector2 = TMP_Utility.CalculateTextSize(FCMKJABEDAA, textMeshPro.fontSize, textMeshPro.lineSpacing, textMeshPro.font, num);
		float x = vector.x + vector2.x;
		float num2 = vector.y + vector2.y;
		if (!string.IsNullOrEmpty(LOFOELMBDBM))
		{
			TMP_Text textMeshPro2 = textMeshProCharacterName.TextMeshPro;
			num2 += TMP_Utility.CalculateTextSize("name", textMeshPro2.fontSize, textMeshPro2.lineSpacing, textMeshPro2.font, num).y;
		}
		num2 += layouts[0].spacing;
		return new Vector2(x, num2);
	}
}
