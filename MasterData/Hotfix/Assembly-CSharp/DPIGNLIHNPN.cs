using System;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class DPIGNLIHNPN
{
	private bool BDBOKMPFGAN;

	private Action<bool> BIFACKGDONA;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private GFButton FFMKONOGMHJ;

	private RectTransform PNAICAMEKOF;

	private RectTransform HMLDEHHIKGO;

	private Text DCLHIBHKHKB;

	private RectTransform CEJBDEADMKN;

	private Text MMNNAFEFGKL;

	private Text OLAMDDJEFJF;

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void DAIPNOIIEED()
	{
		HEIFJLBEKKH(null);
	}

	public void ODGIHIMLGOH(uint IHCHOJFOAAJ)
	{
		HMLDEHHIKGO.gameObject.JMHGAPHAOEO(IHCHOJFOAAJ == 0);
		PNAICAMEKOF.gameObject.JMHGAPHAOEO(IHCHOJFOAAJ != 0);
		MMNNAFEFGKL.text = IHCHOJFOAAJ.ToString();
		if (IHCHOJFOAAJ == 0)
		{
			DCLHIBHKHKB.text = HOMJKCMHFCE.OEFJKLGKDEC(620005);
		}
		else
		{
			NDHMMAOAIGH nDHMMAOAIGH = DMAIBPDOCDD.PLFEPCEOJHB.PJEMOHLCDFJ.BFDCKDFPLCC((int)(IHCHOJFOAAJ - 1));
			DCLHIBHKHKB.text = nDHMMAOAIGH.NHPNKOLHADO();
		}
		BDBOKMPFGAN = false;
		HLKBFNKBIAO();
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		FFMKONOGMHJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Root");
		PNAICAMEKOF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Formation");
		HMLDEHHIKGO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Character");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		CEJBDEADMKN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgArrow");
		MMNNAFEFGKL = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Formation");
		OLAMDDJEFJF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Character");
	}

	public DPIGNLIHNPN(Transform IIHMKDNGOAA, Action<bool> OBCBPFPFOEO)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		BIFACKGDONA = OBCBPFPFOEO;
		MHCKECCEIAH.DCCGIKDBLPO(FFMKONOGMHJ).onClick = HEIFJLBEKKH;
		BDBOKMPFGAN = false;
		BECGLGNGOJH();
	}

	public void MHEEICBDOEE()
	{
		UnityEngine.Object.Destroy(IIOABMACGMK.gameObject);
	}

	private void HEIFJLBEKKH(GameObject PJIBLJBPEAO)
	{
		BDBOKMPFGAN = !BDBOKMPFGAN;
		HLKBFNKBIAO();
		BIFACKGDONA?.Invoke(BDBOKMPFGAN);
	}

	private void HLKBFNKBIAO()
	{
		CEJBDEADMKN.transform.localScale = new Vector3((!BDBOKMPFGAN) ? 1 : (-1), 1f, 1f);
	}

	private void BECGLGNGOJH()
	{
		OLAMDDJEFJF.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
		HLKBFNKBIAO();
	}
}
