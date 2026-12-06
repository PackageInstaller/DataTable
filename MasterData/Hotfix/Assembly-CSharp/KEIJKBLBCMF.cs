using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class KEIJKBLBCMF
{
	private DOJMNCEFIOO JPCDKDEOKMG;

	private float IMBDBDFDNLH;

	private int PIDGPBPHBBE;

	private bool JGLEKOCCPPE;

	private int PDGIFLEMEBE;

	private AJKNCHEJGEA IGGJIGCDGHA;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private RectTransform AFAIDMHFAOA;

	private Text GCOAFIOCDJL;

	private Text NDFELDJKECK;

	private Text DCLHIBHKHKB;

	private RectTransform IJFLMHJAEGG;

	private Image CKGMOEGALKN;

	private Text ALECGJNLLNK;

	private LayoutElement NCMMMOCODFC;

	private RectTransform NLJNFDMGINA;

	private RectTransform KEHGLNKGCKO;

	public void MHEEICBDOEE()
	{
		if (IIOABMACGMK != null)
		{
			Object.Destroy(IIOABMACGMK.gameObject);
		}
	}

	public void EMCBEMEKKNG(Color DEMILDDLMBN)
	{
		DCLHIBHKHKB.color = DEMILDDLMBN;
	}

	public KEIJKBLBCMF(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		AFAIDMHFAOA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpNumRight");
		GCOAFIOCDJL = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_NumNow");
		NDFELDJKECK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_NumAfter");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		IJFLMHJAEGG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_IconRoot");
		CKGMOEGALKN = EBPOFLJGDIC.GMBACJEEACH<Image>("mImage_Icon");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		NCMMMOCODFC = EBPOFLJGDIC.GMBACJEEACH<LayoutElement>("mLayoutElement_GrpList");
		NLJNFDMGINA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_FxRoot");
		KEHGLNKGCKO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Bg");
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void IJGKBADJLCJ(int MICLJJNHJEA)
	{
		if (MICLJJNHJEA > 0)
		{
			DCLHIBHKHKB.fontSize = MICLJJNHJEA;
			ALECGJNLLNK.fontSize = MICLJJNHJEA;
		}
	}

	public void PKBKGFGNFBL(DOJMNCEFIOO DMLAAAJAFLL, float IMBDBDFDNLH, bool KKAIIHANIMI, Color DEMILDDLMBN, bool? JGLEKOCCPPE)
	{
		JGLEKOCCPPE = JGLEKOCCPPE ?? true;
		string text = "";
		if (DMLAAAJAFLL != null)
		{
			JPCDKDEOKMG = DMLAAAJAFLL;
			this.IMBDBDFDNLH = IMBDBDFDNLH;
			DCLHIBHKHKB.text = DMLAAAJAFLL.JNBNDPLPCHO.EFBNCCHMFCE;
			if (JPCDKDEOKMG.PEHPKKFOKGN == 2)
			{
				IMBDBDFDNLH = Mathf.Ceil(IMBDBDFDNLH / 10f);
				text = IMBDBDFDNLH + "%";
			}
			else
			{
				text = IMBDBDFDNLH.ToString();
			}
			if (JGLEKOCCPPE.Value)
			{
				ALECGJNLLNK.text = "+" + text;
			}
			else
			{
				ALECGJNLLNK.text = text.ToString();
			}
			DCLHIBHKHKB.color = DEMILDDLMBN;
			ALECGJNLLNK.color = DEMILDDLMBN;
			if (KKAIIHANIMI)
			{
				KEHGLNKGCKO.gameObject.SetActive(KKAIIHANIMI);
			}
			else
			{
				KEHGLNKGCKO.gameObject.SetActive(value: false);
			}
			IIOABMACGMK.gameObject.SetActive(value: true);
		}
		else
		{
			IIOABMACGMK.gameObject.SetActive(value: false);
		}
	}
}
