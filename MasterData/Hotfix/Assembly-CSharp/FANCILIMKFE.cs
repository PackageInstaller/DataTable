using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class FANCILIMKFE
{
	private AJKNCHEJGEA FGBAIAFHDOK;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Animator EOBHELMIIEL;

	private RectTransform CMKLGAFEKJI;

	private Image GCLAMIDCKEG;

	private Text PNDCIAEAIHM;

	private RectTransform OPMCAAFEACI;

	private RectTransform IMMJFLDAPLO;

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		EOBHELMIIEL = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator");
		CMKLGAFEKJI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpIcon");
		GCLAMIDCKEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon");
		PNDCIAEAIHM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Tip");
		OPMCAAFEACI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Up");
		IMMJFLDAPLO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Down");
	}

	public void MHEEICBDOEE()
	{
	}

	public FANCILIMKFE(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		EOBHELMIIEL.keepAnimatorControllerStateOnDisable = false;
	}

	[CompilerGenerated]
	private void KEGAPBLJHPN(object BPHHALPPCME)
	{
		IIOABMACGMK.KJKHOEOBEPE(JLDANEKNAAH: false);
		FGBAIAFHDOK = null;
	}

	public void NDKIIECELIC(BMPCFFFHKGM.KKECCGJAMHI AAIHONDHEGA)
	{
		IIOABMACGMK.KJKHOEOBEPE(JLDANEKNAAH: true);
		EOBHELMIIEL.ResetTrigger("FadeIn");
		if (FGBAIAFHDOK != null)
		{
			FGBAIAFHDOK.OFCHJEBIIKP();
			FGBAIAFHDOK = null;
		}
		FGBAIAFHDOK = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(1.5f, (object BPHHALPPCME) =>
		{
			IIOABMACGMK.KJKHOEOBEPE(JLDANEKNAAH: false);
			FGBAIAFHDOK = null;
		});
		IIOABMACGMK.SetAsFirstSibling();
		CMKLGAFEKJI.KJKHOEOBEPE(AAIHONDHEGA.FPOPELPHALP == BMPCFFFHKGM.GPEFLADAKEG.Weight);
		IMMJFLDAPLO.KJKHOEOBEPE(JLDANEKNAAH: false);
		OPMCAAFEACI.KJKHOEOBEPE(JLDANEKNAAH: false);
		switch (AAIHONDHEGA.FPOPELPHALP)
		{
		case BMPCFFFHKGM.GPEFLADAKEG.Weight:
		{
			float num = Singleton<MHJIIPMGNOD>.Instance.OENEAACKELA();
			float num2 = Singleton<MHJIIPMGNOD>.Instance.IJIJINFCJOK();
			OIFHFMNFNNJ oIFHFMNFNNJ = LCKNHGKOIEM(num / num2 * 100f);
			if (oIFHFMNFNNJ != null)
			{
				GCLAMIDCKEG.color = BJELBPNBMGF.JPDCCPKBBJJ(oIFHFMNFNNJ.GPMGIGHBOID);
				PNDCIAEAIHM.text = "<color=#" + oIFHFMNFNNJ.DEEOIDMIMBD + ">" + oIFHFMNFNNJ.EFAOABPGIJN.EFBNCCHMFCE + "</color>";
			}
			break;
		}
		case BMPCFFFHKGM.GPEFLADAKEG.NormalText:
			PNDCIAEAIHM.text = AAIHONDHEGA.EFBNCCHMFCE;
			break;
		case BMPCFFFHKGM.GPEFLADAKEG.Prop:
			PNDCIAEAIHM.text = AAIHONDHEGA.EFBNCCHMFCE;
			IMMJFLDAPLO.KJKHOEOBEPE(!AAIHONDHEGA.JJGCJDLBELD);
			OPMCAAFEACI.KJKHOEOBEPE(AAIHONDHEGA.JJGCJDLBELD);
			break;
		}
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private static OIFHFMNFNNJ LCKNHGKOIEM(float CJKIMHCCNEJ)
	{
		OIFHFMNFNNJ oIFHFMNFNNJ = null;
		OIFHFMNFNNJ oIFHFMNFNNJ2 = null;
		for (uint num = 5u; num <= 8; num++)
		{
			OIFHFMNFNNJ dataById = LKPKEOCIFAI.PAIPFDPLGBM.GetDataById(num, ignoreEmpty: true);
			if (dataById != null)
			{
				if (dataById.HIFGDGIJEIG == 0)
				{
					oIFHFMNFNNJ2 = dataById;
				}
				else if ((float)dataById.HIFGDGIJEIG < CJKIMHCCNEJ && (oIFHFMNFNNJ == null || oIFHFMNFNNJ.HIFGDGIJEIG < dataById.HIFGDGIJEIG))
				{
					oIFHFMNFNNJ = dataById;
				}
			}
		}
		return oIFHFMNFNNJ ?? oIFHFMNFNNJ2;
	}
}
