using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class PGGFHNHAMHO
{
	private Action<PGGFHNHAMHO> BIFACKGDONA;

	private uint DONIJOKCEHD;

	private uint BEOLENLGNNJ;

	private int DPKBANMOBAH;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text LDIMAGLOLCN;

	private Text ALECGJNLLNK;

	private Text DCLHIBHKHKB;

	private GFButton AEBEEBLPHBL;

	private RectTransform HCCCMKBBEIF;

	private RectTransform DLKGNKNFGEA;

	private RectTransform NEDNBCOPLJG;

	private Animator EOBHELMIIEL;

	private RectTransform GBBCIDLKMOH;

	private RectTransform NELEPFKFLIC;

	private void PLDEKPHBOJM()
	{
		uint num = Singleton<HNKJJLDNLFI>.Instance.OCOIMFNOPNJ(DONIJOKCEHD, (uint)DPKBANMOBAH);
		NELEPFKFLIC.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
		switch (num)
		{
		case 0u:
			DLKGNKNFGEA.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
			GBBCIDLKMOH.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
			break;
		case 3u:
			DLKGNKNFGEA.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
			GBBCIDLKMOH.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
			break;
		default:
			DLKGNKNFGEA.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
			GBBCIDLKMOH.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
			break;
		}
	}

	public void PKBKGFGNFBL(uint FPFGDLHHJLN, uint PKPKNFBFKDJ, int GLFMPLKHPLO)
	{
		OCJHPGDFPFE(NECKPKCEBJM: false);
		DONIJOKCEHD = FPFGDLHHJLN;
		BEOLENLGNNJ = PKPKNFBFKDJ;
		DPKBANMOBAH = GLFMPLKHPLO;
		HFIMOAAKHJO dataById = LKPKEOCIFAI.CPLALEFHEIF.GetDataById(BEOLENLGNNJ);
		DCLHIBHKHKB.text = JPKBLHJDOAI.MEKONCAOKFG(dataById.KFJCBOOLFIP);
		ALECGJNLLNK.text = $"{GLFMPLKHPLO:D2}";
		PLDEKPHBOJM();
	}

	public void FKMOPLFDHKC(Action<PGGFHNHAMHO> HNKHJMHBHPB)
	{
		BIFACKGDONA = HNKHJMHBHPB;
	}

	public void OCJHPGDFPFE(bool NECKPKCEBJM)
	{
		AEBEEBLPHBL.interactable = !NECKPKCEBJM;
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		LDIMAGLOLCN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Text");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		AEBEEBLPHBL = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_SimCombatMythicLeftTabItem");
		HCCCMKBBEIF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_RedPoint");
		DLKGNKNFGEA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Lock");
		NEDNBCOPLJG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Slc");
		EOBHELMIIEL = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator");
		GBBCIDLKMOH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTran_Complete1");
		NELEPFKFLIC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTans_ImgBg");
	}

	public PGGFHNHAMHO(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		MHCKECCEIAH.DCCGIKDBLPO(AEBEEBLPHBL).onClick = (GameObject BPNAMLNEDMJ) =>
		{
			CFHIPHDPNFF();
		};
	}

	public void MHEEICBDOEE()
	{
		UnityEngine.Object.Destroy(IIOABMACGMK.gameObject);
	}

	[CompilerGenerated]
	private void BHDBNGBKDLM(GameObject BPNAMLNEDMJ)
	{
		CFHIPHDPNFF();
	}

	public uint HJAFIBKLGHB()
	{
		return (uint)DPKBANMOBAH;
	}

	private void CFHIPHDPNFF()
	{
		BIFACKGDONA?.Invoke(this);
	}

	public uint IBMACPLMEMD()
	{
		return BEOLENLGNNJ;
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}
}
