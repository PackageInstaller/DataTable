using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class BLLLPGMDOMP
{
	private GameObject PGLNIOHBLLE;

	private LuaBindingNew BBMNEBPFMPL;

	private MNBCNOONEKO NMNGDDIJFGN;

	private Color CMGMDBODPNM;

	private Color GOLGPANOAKF;

	public void PKBKGFGNFBL(int INOOHKKLAAB = 0, uint CCFNJIAIHMB = 0u, bool DLKPJEOGEAJ = false)
	{
		if (INOOHKKLAAB == 0)
		{
			PGLNIOHBLLE.SetActive(value: false);
			return;
		}
		PGLNIOHBLLE.SetActive(value: true);
		NMNGDDIJFGN = LKPKEOCIFAI.NIGAIOEHJCM.GetDataById(INOOHKKLAAB);
		(BBMNEBPFMPL.JOKJKBCBJAG("mImg_Icon") as Image).sprite = APCFNMEIDEM.FBMOGCADFJD(NMNGDDIJFGN.HOLIGFLIEDK, LEMLBJJJKHP: false);
		(BBMNEBPFMPL.JOKJKBCBJAG("mText_SkillName") as Text).text = NMNGDDIJFGN.LOFOELMBDBM.EFBNCCHMFCE;
		GDEMKDLAKPH(NMNGDDIJFGN, CCFNJIAIHMB, DLKPJEOGEAJ);
	}

	public void BIPHEMFGAFD(Transform NMMILDIJDLE, Transform LLGCHNFOAKA = null)
	{
		if (null != LLGCHNFOAKA)
		{
			PGLNIOHBLLE = LLGCHNFOAKA.gameObject;
		}
		else
		{
			PGLNIOHBLLE = Object.Instantiate(NMMILDIJDLE.GetComponent<ScrollListChild>().childItem, NMMILDIJDLE.transform).gameObject;
		}
		BBMNEBPFMPL = PGLNIOHBLLE.GetComponent<LuaBindingNew>();
	}

	public BLLLPGMDOMP()
	{
		NMNGDDIJFGN = null;
		CMGMDBODPNM = BJELBPNBMGF.JPDCCPKBBJJ("5889CD");
		GOLGPANOAKF = BJELBPNBMGF.JPDCCPKBBJJ("1A2C33");
	}

	public void GDEMKDLAKPH(MNBCNOONEKO BANJPIKAJNF = null, uint LCLEKFKEBPD = 0u, bool DLKPJEOGEAJ = false)
	{
		NMNGDDIJFGN = BANJPIKAJNF;
		if (NMNGDDIJFGN == null)
		{
			PGLNIOHBLLE.SetActive(value: false);
			return;
		}
		PGLNIOHBLLE.SetActive(value: true);
		Text text = BBMNEBPFMPL.JOKJKBCBJAG("mText_Describe2") as Text;
		Text text2 = BBMNEBPFMPL.JOKJKBCBJAG("mText_Describe4") as Text;
		BBMNEBPFMPL.JOKJKBCBJAG("mTrans_Suit2").gameObject.SetActive(NMNGDDIJFGN.HGDDJAGKGOF.Count > 0);
		BBMNEBPFMPL.JOKJKBCBJAG("mTrans_Suit4").gameObject.SetActive(NMNGDDIJFGN.APBCANINJON.Count > 0);
		foreach (uint key in NMNGDDIJFGN.HGDDJAGKGOF.Keys)
		{
			uint iHCHOJFOAAJ = NMNGDDIJFGN.HGDDJAGKGOF[key];
			string text3 = DHCBOKOAOOE.LOIBFBBNMEA(iHCHOJFOAAJ);
			int num = DHCBOKOAOOE.ILBMMLIJCGI(iHCHOJFOAAJ, text3);
			DOJMNCEFIOO dOJMNCEFIOO = HOMJKCMHFCE.JPIJOIMLAHE(text3);
			(BBMNEBPFMPL.JOKJKBCBJAG("mText_Num2") as Text).text = key.ToString();
			if (dOJMNCEFIOO.PEHPKKFOKGN == 2)
			{
				text.text = dOJMNCEFIOO.JNBNDPLPCHO.EFBNCCHMFCE + "+" + Mathf.Ceil((float)num / 10f) + "%";
			}
			else
			{
				text.text = dOJMNCEFIOO.JNBNDPLPCHO.EFBNCCHMFCE + "+" + num;
			}
			if (DLKPJEOGEAJ)
			{
				BBMNEBPFMPL.JOKJKBCBJAG("mTrans_Suit2").gameObject.SetActive(LCLEKFKEBPD >= key);
				continue;
			}
			Image image = BBMNEBPFMPL.JOKJKBCBJAG("mImage_Bg2") as Image;
			TextImgColor component = image.GetComponent<TextImgColor>();
			if (null != component)
			{
				image.color = ((LCLEKFKEBPD >= key) ? component.AfterSelected : component.BeforeSelected);
			}
			else
			{
				image.color = ((LCLEKFKEBPD >= key) ? CMGMDBODPNM : GOLGPANOAKF);
				MHCKECCEIAH.DGGKOILCEBJ(image, (LCLEKFKEBPD >= key) ? 1f : 0.4f);
			}
			TextImgColor component2 = text.GetComponent<TextImgColor>();
			if (null != component2)
			{
				text.color = ((LCLEKFKEBPD >= key) ? component2.AfterSelected : component2.BeforeSelected);
				continue;
			}
			text.color = ((LCLEKFKEBPD >= key) ? CMGMDBODPNM : GOLGPANOAKF);
			MHCKECCEIAH.JPONKFKBDAO(text, (LCLEKFKEBPD >= key) ? 1f : 0.4f);
		}
		foreach (uint key2 in NMNGDDIJFGN.APBCANINJON.Keys)
		{
			HOOKCBGHHLC hOOKCBGHHLC = LKPKEOCIFAI.FHDAGNCLMFK(NMNGDDIJFGN.APBCANINJON[key2]);
			(BBMNEBPFMPL.JOKJKBCBJAG("mText_Num4") as Text).text = key2.ToString();
			text2.text = hOOKCBGHHLC.JNKJGPLPKNN.EFBNCCHMFCE;
			if (DLKPJEOGEAJ)
			{
				(BBMNEBPFMPL.JOKJKBCBJAG("mTrans_Suit4") as RectTransform).gameObject.SetActive(LCLEKFKEBPD >= key2);
				continue;
			}
			Image image2 = BBMNEBPFMPL.JOKJKBCBJAG("mImage_Bg4") as Image;
			TextImgColor component3 = image2.GetComponent<TextImgColor>();
			if (null != component3)
			{
				image2.color = ((LCLEKFKEBPD >= key2) ? component3.AfterSelected : component3.BeforeSelected);
			}
			else
			{
				image2.color = ((LCLEKFKEBPD >= key2) ? CMGMDBODPNM : GOLGPANOAKF);
				MHCKECCEIAH.DGGKOILCEBJ(image2, (LCLEKFKEBPD >= key2) ? 1f : 0.4f);
			}
			TextImgColor component4 = text2.GetComponent<TextImgColor>();
			if (null != component4)
			{
				text2.color = ((LCLEKFKEBPD >= key2) ? component4.AfterSelected : component4.BeforeSelected);
				continue;
			}
			text2.color = ((LCLEKFKEBPD >= key2) ? CMGMDBODPNM : GOLGPANOAKF);
			MHCKECCEIAH.JPONKFKBDAO(text2, (LCLEKFKEBPD >= key2) ? 1f : 0.4f);
		}
	}
}
