using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.UI;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class JEJLAHDOFNP
{
	[CompilerGenerated]
	private sealed class CBHIKPBCLBE
	{
		public int count;

		public JEJLAHDOFNP _003C_003E4__this;

		public CBHIKPBCLBE()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}

		internal void IONALCKIEOG(object obj)
		{
			_003C_003E4__this.AECIIKEIJNH.FHFAPLPACHG(count);
			_003C_003E4__this.AECIIKEIJNH.OOBMAFNFHCM();
			_003C_003E4__this.INAFIINNHDI = null;
		}
	}

	private NJJIFINPNME FPOFINPHCPF;

	private List<IJHEDAONNFJ> KLAFBIODJCO = new List<IJHEDAONNFJ>();

	private Action OONPCFFJLGJ;

	private ELFHGMIKNKC INAFIINNHDI;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text APDLHHJLIGB;

	private Image CFDFHJOAGFF;

	private GFButton NBNDFNLLGDL;

	private ScrollListChild MIFCJIMDADL;

	private Text IAAKICPICAH;

	private Text IGALKHHMKNF;

	private RectTransform ABDALNLHEPI;

	private SuperChatScrollerController AECIIKEIJNH;

	private RectTransform KIOEJFBGLFF;

	private Text EGDNNFKMJPC;

	public void PKBKGFGNFBL(NJJIFINPNME FPOFINPHCPF)
	{
		this.FPOFINPHCPF = FPOFINPHCPF;
		GBGABBAFHEK dataById = LKPKEOCIFAI.JHLCGPCAAIH.GetDataById(FPOFINPHCPF.PPJLBADPBMB);
		APDLHHJLIGB.text = dataById.LOFOELMBDBM.EFBNCCHMFCE;
		uint jJDBINEHHEK = dataById.JJDBINEHHEK;
		CFDFHJOAGFF.sprite = BJMENJHCOMK.EGKEHPLHNNH(jJDBINEHHEK);
		KLAFBIODJCO.Clear();
		AAMDONBFPEO aAMDONBFPEO = FPOFINPHCPF.PBHFMDPNICM<AAMDONBFPEO>();
		if (aAMDONBFPEO != null)
		{
			CBHIKPBCLBE CS_0024_003C_003E8__locals8 = new CBHIKPBCLBE();
			CS_0024_003C_003E8__locals8._003C_003E4__this = this;
			KLAFBIODJCO.AddRange(aAMDONBFPEO.HIPKFCPCKGB);
			KLAFBIODJCO.Sort(MHGLCECCLDC);
			CS_0024_003C_003E8__locals8.count = KLAFBIODJCO.Count;
			ABDALNLHEPI.KJKHOEOBEPE(CS_0024_003C_003E8__locals8.count <= 0);
			KIOEJFBGLFF.KJKHOEOBEPE(CS_0024_003C_003E8__locals8.count > 0);
			INAFIINNHDI = Singleton<GIFAMAJJIJH>.Instance.EAAAMKGNDAB(1, (object obj) =>
			{
				CS_0024_003C_003E8__locals8._003C_003E4__this.AECIIKEIJNH.FHFAPLPACHG(CS_0024_003C_003E8__locals8.count);
				CS_0024_003C_003E8__locals8._003C_003E4__this.AECIIKEIJNH.OOBMAFNFHCM();
				CS_0024_003C_003E8__locals8._003C_003E4__this.INAFIINNHDI = null;
			});
			IGALKHHMKNF.text = aAMDONBFPEO.BHIIBCPEPKG.ToString();
			EGDNNFKMJPC.text = HOMJKCMHFCE.OEFJKLGKDEC((aAMDONBFPEO.CFNLAHGLEHP() > 0) ? 399232 : 399442);
			IAAKICPICAH.text = BJMENJHCOMK.LAOGMANHGIN(aAMDONBFPEO.NAHPMBLFKCH);
		}
		else
		{
			ABDALNLHEPI.KJKHOEOBEPE(JLDANEKNAAH: true);
			KIOEJFBGLFF.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
	}

	public JEJLAHDOFNP(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		MHCKECCEIAH.DCCGIKDBLPO(NBNDFNLLGDL).onClick = KOAJFKEJKDN;
		AECIIKEIJNH.FNDPOPNPFMI = GMEFNBIMCGK;
		AECIIKEIJNH.PLPAJEHLGFB = LHHHPBKIBJF;
	}

	public void MHEEICBDOEE()
	{
		if (INAFIINNHDI != null)
		{
			INAFIINNHDI.OFCHJEBIIKP();
			INAFIINNHDI = null;
		}
		MHCKECCEIAH.DCCGIKDBLPO(NBNDFNLLGDL).onClick = null;
		AECIIKEIJNH.FNDPOPNPFMI = null;
		AECIIKEIJNH.PLPAJEHLGFB = null;
		OONPCFFJLGJ = null;
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		APDLHHJLIGB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_PointName");
		CFDFHJOAGFF = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_PointLevel");
		NBNDFNLLGDL = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Collection");
		MIFCJIMDADL = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollChild_Progress");
		IAAKICPICAH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Effecial");
		IGALKHHMKNF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_InvestigationPoint");
		ABDALNLHEPI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Empty");
		AECIIKEIJNH = EBPOFLJGDIC.GMBACJEEACH<SuperChatScrollerController>("mScroll_PointRecord");
		KIOEJFBGLFF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RecordRoot");
		EGDNNFKMJPC = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_ButtonText");
	}

	private void LHHHPBKIBJF(int JFDBEBMJNEE, LoopListViewItem2ForChat OIAPNLFMIFI)
	{
		if (!(OIAPNLFMIFI.DMLAAAJAFLL is AJJCACCFGIC aJJCACCFGIC))
		{
			return;
		}
		IJHEDAONNFJ iJHEDAONNFJ = KLAFBIODJCO.get_Item(JFDBEBMJNEE);
		aJJCACCFGIC.PKBKGFGNFBL(KLAFBIODJCO.get_Item(JFDBEBMJNEE));
		switch (JFDBEBMJNEE)
		{
		case 0:
			if (iJHEDAONNFJ.EBIKBKEKOHI == 0)
			{
				aJJCACCFGIC.JNLOOAGGHEB(HOMJKCMHFCE.OEFJKLGKDEC(399441, KLAFBIODJCO.Count));
			}
			break;
		case 1:
			if (KLAFBIODJCO.get_Item(JFDBEBMJNEE - 1).EBIKBKEKOHI != 0)
			{
				aJJCACCFGIC.JNLOOAGGHEB(HOMJKCMHFCE.OEFJKLGKDEC(399441, KLAFBIODJCO.Count - 1));
			}
			break;
		}
		aJJCACCFGIC.IJKIFCJBLJM(JFDBEBMJNEE == KLAFBIODJCO.Count - 1);
	}

	private void KOAJFKEJKDN(GameObject ILBHDFODPJI)
	{
		if (KLAFBIODJCO.Count <= 0)
		{
			Singleton<EJNANJKMKOA>.Instance.ILNDKNOIABG(FPOFINPHCPF.DBDHBLGKOII.EEKPIJAHOFK, FPOFINPHCPF.OMLLHNECHED);
		}
		else
		{
			OONPCFFJLGJ?.Invoke();
		}
	}

	public void IIAIEHDOEGN(Action JJKNCOLEFOO)
	{
		OONPCFFJLGJ = JJKNCOLEFOO;
	}

	private int MHGLCECCLDC(IJHEDAONNFJ EPKAPFGDHLC, IJHEDAONNFJ JEOBKKJDPFE)
	{
		int num = -EPKAPFGDHLC.EBIKBKEKOHI.CompareTo(JEOBKKJDPFE.EBIKBKEKOHI);
		if (num != 0)
		{
			return num;
		}
		if (EPKAPFGDHLC.EBIKBKEKOHI != 0 && JEOBKKJDPFE.EBIKBKEKOHI != 0)
		{
			return 0;
		}
		return EFBEMALADAI.IKIJIJMJLMG(EPKAPFGDHLC.DFDGINAKJLM, JEOBKKJDPFE.DFDGINAKJLM);
	}

	private void GMEFNBIMCGK(LoopListViewItem2ForChat OIAPNLFMIFI)
	{
		AJJCACCFGIC iMBDBDFDNLH = new AJJCACCFGIC(OIAPNLFMIFI.HEBBAPGFALO);
		OIAPNLFMIFI.DMLAAAJAFLL = iMBDBDFDNLH;
	}
}
