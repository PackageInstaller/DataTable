using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class LEADEDPDEGB
{
	public IBBDIFOJNDG ADMMGKDJEEN;

	public LJPHMKHDDBJ JPAHKPKANOG;

	public int COACHGFPJNP;

	public uint CABDNKENCMD;

	private Action<LEADEDPDEGB> BBOLIGLOAOC;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private RectTransform GECOEHONMFC;

	private GFButton AONKEBJOKMA;

	private ScrollListChild PELCAFHCBBM;

	private RectTransform GNIGPAMKIAO;

	private RectTransform NFCAEGECMNG;

	private RectTransform POFHMEEPLIK;

	private RectTransform LKCDKLIHMMK;

	public void FCBJKFNLFFN(int JFDBEBMJNEE, uint MAPBNAFHLBB, LJPHMKHDDBJ JPEAMCBKFNF, Action<LEADEDPDEGB> JJKNCOLEFOO)
	{
		COACHGFPJNP = JFDBEBMJNEE;
		CABDNKENCMD = MAPBNAFHLBB;
		JPAHKPKANOG = JPEAMCBKFNF;
		BBOLIGLOAOC = JJKNCOLEFOO;
		GECOEHONMFC.KJKHOEOBEPE(JPEAMCBKFNF.EJPJFEAICKE);
		GNIGPAMKIAO.KJKHOEOBEPE(!JPEAMCBKFNF.EJPJFEAICKE);
		if (!JPEAMCBKFNF.EJPJFEAICKE)
		{
			if (ADMMGKDJEEN == null)
			{
				ADMMGKDJEEN = new IBBDIFOJNDG(PELCAFHCBBM.GHHMGPGKEBD());
			}
			ADMMGKDJEEN.DPIGKLLNHHC(HAGLNLAFGNA: false);
			ADMMGKDJEEN.HGPHAOJIIHC(null, JPAHKPKANOG.CCLIEPEBJPB, GIHMMLNNCLB, GIPKNPHAONB: false, AECNFHNBKEM: false);
			ADMMGKDJEEN.DINIBOOBFFP(HAGLNLAFGNA: false);
			ADMMGKDJEEN.AKCEPPFHPDC(HAGLNLAFGNA: true);
			ADMMGKDJEEN.LLODGMLHPIE(JPAHKPKANOG.IHAEACFHEEJ && !JPAHKPKANOG.BFLCCLKBBIK);
		}
		LIGMLMJIHPL(JPAHKPKANOG.BFLCCLKBBIK);
		NKKEJDKGIKJ(GFDABLKFBKG: false);
	}

	public void NKKEJDKGIKJ(bool GFDABLKFBKG)
	{
		if (JPAHKPKANOG.EJPJFEAICKE)
		{
			AONKEBJOKMA.interactable = !GFDABLKFBKG;
			NFCAEGECMNG.KJKHOEOBEPE(GFDABLKFBKG);
		}
		else if (ADMMGKDJEEN != null)
		{
			ADMMGKDJEEN.DPIGKLLNHHC(GFDABLKFBKG);
		}
	}

	public LEADEDPDEGB(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		AONKEBJOKMA.HNHNMLLJGOI((GameObject PJIBLJBPEAO) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xEE*/;
		});
	}

	public void LIGMLMJIHPL(bool EMBMPACLNEE)
	{
		if (JPAHKPKANOG.EJPJFEAICKE)
		{
			POFHMEEPLIK.KJKHOEOBEPE(EMBMPACLNEE);
		}
		else if (ADMMGKDJEEN != null)
		{
			ADMMGKDJEEN.MOCACBMMNKC(EMBMPACLNEE);
		}
	}

	[CompilerGenerated]
	private void GANEDFLGDCF(GameObject PJIBLJBPEAO)
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xEE*/;
	}

	public void DALBAEIBJGM(bool EMBMPACLNEE)
	{
		JPAHKPKANOG.BFLCCLKBBIK = EMBMPACLNEE;
		JPAHKPKANOG.IHAEACFHEEJ = EMBMPACLNEE;
		LIGMLMJIHPL(EMBMPACLNEE);
		ADMMGKDJEEN?.LLODGMLHPIE(JPAHKPKANOG.IHAEACFHEEJ && !JPAHKPKANOG.BFLCCLKBBIK);
	}

	private void GIHMMLNNCLB(IBBDIFOJNDG OIAPNLFMIFI)
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xEE*/;
	}

	public void MHEEICBDOEE()
	{
		if (ADMMGKDJEEN != null)
		{
			ADMMGKDJEEN.MHEEICBDOEE();
			ADMMGKDJEEN = null;
		}
		UnityEngine.Object.Destroy(IIOABMACGMK.gameObject);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		GECOEHONMFC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BtnEmpty");
		AONKEBJOKMA = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_BtnEmpty");
		PELCAFHCBBM = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_WeaponItem");
		GNIGPAMKIAO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_WeaponItem");
		NFCAEGECMNG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpSelNow");
		POFHMEEPLIK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ChooseIcon");
		LKCDKLIHMMK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ChoosenLine");
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}
}
