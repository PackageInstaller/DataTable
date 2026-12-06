using System;
using System.Runtime.CompilerServices;
using AVG3DSystem;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class HDBBHMDLJCK : HNKNNPGHGEH
{
	private Action NLLCAOINJIC;

	private JLAOALIBKFD CJALJGNKLDE;

	private Action<GDLAKOLCFKA> OGPCGFBOFCC;

	public CAANIMCHMAK FEAEJGFCJAD;

	private AVG3DUguiMessageWindow ODHJPLOAAIC;

	private int EJMIPLGHINE;

	public Animator JODIKCJCEIP;

	public bool AACOAIMFPIK = true;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text DCLHIBHKHKB;

	private GFButton IDOACKAACNL;

	private Image GCLAMIDCKEG;

	private PCKeyComponent ANMELCDJGFE;

	private Animator IIELBLPBLKC;

	private RectTransform AJICGEMDODC;

	private RectTransform PFFBJCGBJHG;

	private RectTransform GHEMFKAMGKB;

	private Text ACNFJDGHLEH;

	private Text MJMOLEIOIEM;

	private Image LMOJAIEHJMC;

	public GameObject LLJMDMEOLKJ => IIOABMACGMK.gameObject;

	public void FCJOIHGEJFL(int JFDBEBMJNEE, GameObject NMMILDIJDLE, GDLAKOLCFKA IHIINJMLHMP, Action<GDLAKOLCFKA> FAPMMFAGJFE, bool JIKFBDKPHJA)
	{
		AACOAIMFPIK = true;
		EJMIPLGHINE = JFDBEBMJNEE + 1;
		FEAEJGFCJAD = IHIINJMLHMP as CAANIMCHMAK;
		OGPCGFBOFCC = FAPMMFAGJFE;
		if (!JIKFBDKPHJA)
		{
			DCLHIBHKHKB.KJKHOEOBEPE(JLDANEKNAAH: true);
			DCLHIBHKHKB.text = FEAEJGFCJAD.ODABMLGKIBL;
			GHEMFKAMGKB.KJKHOEOBEPE(JLDANEKNAAH: false);
			AJICGEMDODC.KJKHOEOBEPE(JLDANEKNAAH: true);
			PFFBJCGBJHG.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		else if (FEAEJGFCJAD.HBCOOJOOJCF != null)
		{
			DCLHIBHKHKB.KJKHOEOBEPE(JLDANEKNAAH: true);
			DCLHIBHKHKB.text = FEAEJGFCJAD.ODABMLGKIBL;
			GHEMFKAMGKB.KJKHOEOBEPE(JLDANEKNAAH: false);
			AJICGEMDODC.KJKHOEOBEPE(JLDANEKNAAH: true);
			GCLAMIDCKEG.sprite = FEAEJGFCJAD.HBCOOJOOJCF;
			PFFBJCGBJHG.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		else if (FEAEJGFCJAD.HFECNFHCGGM != 0)
		{
			DCLHIBHKHKB.KJKHOEOBEPE(JLDANEKNAAH: false);
			GHEMFKAMGKB.KJKHOEOBEPE(JLDANEKNAAH: true);
			ACNFJDGHLEH.KJKHOEOBEPE(JLDANEKNAAH: true);
			ACNFJDGHLEH.text = FEAEJGFCJAD.ODABMLGKIBL;
			MJMOLEIOIEM.KJKHOEOBEPE(JLDANEKNAAH: true);
			MJMOLEIOIEM.text = FEAEJGFCJAD.NPFEMDDIPOB.ToString();
			LMOJAIEHJMC.KJKHOEOBEPE(JLDANEKNAAH: true);
			LMOJAIEHJMC.sprite = APCFNMEIDEM.JDOODAFMHIC(FEAEJGFCJAD.HFECNFHCGGM);
			AJICGEMDODC.KJKHOEOBEPE(JLDANEKNAAH: true);
			PFFBJCGBJHG.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		else
		{
			DCLHIBHKHKB.KJKHOEOBEPE(JLDANEKNAAH: true);
			DCLHIBHKHKB.text = FEAEJGFCJAD.ODABMLGKIBL;
			GHEMFKAMGKB.KJKHOEOBEPE(JLDANEKNAAH: false);
			AJICGEMDODC.KJKHOEOBEPE(JLDANEKNAAH: false);
			PFFBJCGBJHG.KJKHOEOBEPE(JLDANEKNAAH: true);
		}
		IDOACKAACNL.ABKMCKCGHPF(() =>
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xBD*/;
		});
		CJALJGNKLDE = new JLAOALIBKFD(ANMELCDJGFE.GPJCOMGOKNB().transform);
		CJALJGNKLDE.MHCBHMHCEJC(EJMIPLGHINE.ToString());
		MHCKECCEIAH.DCCGIKDBLPO(CJALJGNKLDE.NJLJPBDMGMN).onClick = (GameObject PJIBLJBPEAO) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xBD*/;
		};
		ODHJPLOAAIC = NMMILDIJDLE.GetComponent<AVG3DUguiMessageWindow>();
		if (ODHJPLOAAIC != null)
		{
			ODHJPLOAAIC.FLNCHNHOKFO((KeyCode)(48 + EJMIPLGHINE), IDOACKAACNL);
			ODHJPLOAAIC.FLNCHNHOKFO((KeyCode)(256 + EJMIPLGHINE), IDOACKAACNL);
		}
	}

	public HDBBHMDLJCK(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		JODIKCJCEIP = IIELBLPBLKC;
	}

	public void LPIBHPBABCB()
	{
		if (AACOAIMFPIK)
		{
			if (OGPCGFBOFCC != null)
			{
				OGPCGFBOFCC?.Invoke(FEAEJGFCJAD);
			}
			if (FEAEJGFCJAD.FFLNAHPLBCJ)
			{
				OGPCGFBOFCC = null;
			}
		}
	}

	public void MHEEICBDOEE()
	{
		if (ODHJPLOAAIC != null)
		{
			ODHJPLOAAIC.BJEJFHPLBJF((KeyCode)(48 + EJMIPLGHINE));
			ODHJPLOAAIC.BJEJFHPLBJF((KeyCode)(256 + EJMIPLGHINE));
		}
		if (!(IIOABMACGMK == null) && !(IIOABMACGMK.gameObject == null))
		{
			UnityEngine.Object.Destroy(IIOABMACGMK.gameObject);
		}
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		IDOACKAACNL = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Interactive");
		GCLAMIDCKEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon");
		ANMELCDJGFE = EBPOFLJGDIC.GMBACJEEACH<PCKeyComponent>("mPCKey");
		IIELBLPBLKC = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAni_Root");
		AJICGEMDODC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Chat");
		PFFBJCGBJHG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_End");
		GHEMFKAMGKB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpCost");
		ACNFJDGHLEH = EBPOFLJGDIC.GMBACJEEACH<Text>("mTextMeshProUGUI_Text");
		MJMOLEIOIEM = EBPOFLJGDIC.GMBACJEEACH<Text>("mTextMeshProUGUI_Text_CostNewNum");
		LMOJAIEHJMC = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ImgIcon");
	}

	public void AKPGFBCHOBE()
	{
		if (IIELBLPBLKC != null)
		{
			IIELBLPBLKC.SetTrigger("FadeOut");
		}
	}

	[CompilerGenerated]
	private void EGPNMNHCFJK()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xBD*/;
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	[CompilerGenerated]
	private void DAJPMOCINKF(GameObject PJIBLJBPEAO)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xBD*/;
	}
}
