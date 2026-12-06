using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class FDJMKKJAIGE : OHHIHILEOGG
{
	private LuaBindingNew BBMNEBPFMPL;

	protected override void IBFLLHDMMKE()
	{
		Object.Destroy(OCJJGAOBAFC.gameObject);
		base.IBFLLHDMMKE();
	}

	public void FBDPGDOINDK(bool EFJJIEMOAIB)
	{
		if (EFJJIEMOAIB)
		{
			OCJJGAOBAFC.anchoredPosition = Vector2.zero;
		}
		else
		{
			OCJJGAOBAFC.anchoredPosition = Vector2.one * 1000000f;
		}
	}

	public void PKBKGFGNFBL(string CKDEHPPKOEB, uint DPDMPJHJGAD, uint MIJDCFAKDDI)
	{
		BBMNEBPFMPL.JOKJKBCBJAG("mText_Desc").GetComponent<Text>().text = CKDEHPPKOEB;
		BBMNEBPFMPL.JOKJKBCBJAG("mText_Num").GetComponent<Text>().text = ((MIJDCFAKDDI != 0) ? $"{DPDMPJHJGAD}/{MIJDCFAKDDI}" : "");
		if (DPDMPJHJGAD == 0 && MIJDCFAKDDI != 0)
		{
			BBMNEBPFMPL.JOKJKBCBJAG("mImg_ImgBg").GetComponent<Image>().color = (ColorUtility.TryParseHtmlString("#7A7A7A", out var color) ? color : Color.white);
		}
		OCJJGAOBAFC.gameObject.SetActive(value: true);
	}

	public FDJMKKJAIGE(RectTransform IIHMKDNGOAA)
		: base(IIHMKDNGOAA)
	{
		BBMNEBPFMPL = IIHMKDNGOAA.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		IIHMKDNGOAA.localPosition = Vector3.zero;
	}
}
