using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.UI;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class FNJGPOAGMAJ
{
	public enum OJFBPPLDLBL
	{
		Main,
		Side
	}

	[CompilerGenerated]
	private sealed class DEPDBLHLLFF
	{
		public AFPAFNDDPKD data;

		internal bool FCJMEPBDHHK(AFPAFNDDPKD d)
		{
			return d.DDEBGGPJONC == data.DDEBGGPJONC;
		}

		public DEPDBLHLLFF()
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
	}

	private OJFBPPLDLBL IPDGEPOKFJM;

	private List<uint> KBLPMNLPMKL = new List<uint>();

	private int LONFCGLHKOC;

	private List<ABPJKLLDNCJ> KKLMNNDJDGI = new List<ABPJKLLDNCJ>();

	private NKGGOFPEMDB PPHAAGKJIKL;

	private List<GDFEHAAFFIP> DJBAANLIDJO = new List<GDFEHAAFFIP>();

	private int DCIPNAJOCCL;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text LDIMAGLOLCN;

	private Text GMKMFJMJLDD;

	private Text BJNFMPMMGFN;

	private Text ALECGJNLLNK;

	private GFButton FFMKONOGMHJ;

	private GFButton AGELHEBFLLD;

	private RectTransform MPJBMEEPGLD;

	private RectTransform HCCCMKBBEIF;

	private RectTransform HLCPHHNFPDO;

	private ScrollListChild FAALMOIFKAC;

	private SuperGridScrollerController CMKMNMPAKDE;

	private RectTransform ACMCHBPIFLH;

	private Animator KCMBLFIIFKJ;

	private RectTransform EPMPLPGCNAN;

	private Animator KNLOEPNJDIK;

	private RectTransform NDKDJMEBOGA;

	private ScrollListChild PIMFMHFMFGK;

	private ScrollListChild BGEJFAEDBDK;

	private Image CPMOMGJGKJC;

	private RectTransform OIDGPGLCOAP;

	private RectTransform FNCAMOHECCH;

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		LDIMAGLOLCN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Text");
		GMKMFJMJLDD = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Text_1");
		BJNFMPMMGFN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Text_2");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		FFMKONOGMHJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Root");
		AGELHEBFLLD = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Root_1");
		MPJBMEEPGLD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_GrpViewSwitch");
		HCCCMKBBEIF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_RedPoint");
		HLCPHHNFPDO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_RedPoint_1");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		CMKMNMPAKDE = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mSuperGridScrollerController_GrpList");
		ACMCHBPIFLH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Main");
		KCMBLFIIFKJ = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Side");
		EPMPLPGCNAN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpNone");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		NDKDJMEBOGA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_New");
		PIMFMHFMFGK = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Main1");
		BGEJFAEDBDK = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Main2");
		CPMOMGJGKJC = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Map");
		OIDGPGLCOAP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_MainRedPoint");
		FNCAMOHECCH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_SideRedPoint");
	}

	private void IPGGEJHMHMH(GameObject PJIBLJBPEAO)
	{
		IPDGEPOKFJM = OJFBPPLDLBL.Main;
		Singleton<FOPPEEBGHKL>.Instance.LBIDHCKCPPB();
		DLPFBDCKIEF(IPDGEPOKFJM);
	}

	private void HFGOMCBNPIP()
	{
		PPHAAGKJIKL.DHMMAECJJPA.KJKHOEOBEPE(LONFCGLHKOC > 0);
		PPHAAGKJIKL.KHOEHFIDBCE.KJKHOEOBEPE(LONFCGLHKOC < KBLPMNLPMKL.Count - 1);
		bool eCACABAAFDJ = false;
		for (int i = 0; i < LONFCGLHKOC; i++)
		{
			string jOKMLKMJMFD = string.Format("{0}/map_{1}", "ESHandbookInternalRedRoot/ESHandbook_Quest_Root/MainQuest", KBLPMNLPMKL.get_Item(i));
			if (Singleton<EDKIFPKEJCF>.Instance.HIIEBPJCGFN(jOKMLKMJMFD))
			{
				eCACABAAFDJ = true;
			}
		}
		bool eCACABAAFDJ2 = false;
		for (int j = LONFCGLHKOC + 1; j < KBLPMNLPMKL.Count; j++)
		{
			string jOKMLKMJMFD2 = string.Format("{0}/map_{1}", "ESHandbookInternalRedRoot/ESHandbook_Quest_Root/MainQuest", KBLPMNLPMKL.get_Item(j));
			if (Singleton<EDKIFPKEJCF>.Instance.HIIEBPJCGFN(jOKMLKMJMFD2))
			{
				eCACABAAFDJ2 = true;
			}
		}
		PPHAAGKJIKL.KHKDFHCDADJ(eCACABAAFDJ);
		PPHAAGKJIKL.OCFEDDOAMEM(eCACABAAFDJ2);
	}

	private void CJBCLMIKIAA(ABPJKLLDNCJ NAEGNACOBDJ)
	{
		if (!NAEGNACOBDJ.MLAEJJNBIAI)
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(2007042));
			return;
		}
		List<uint> list = new List<uint>(LKPKEOCIFAI.NFLCCMAJPIC.GetDataById(NAEGNACOBDJ.OEDJAIAEONJ.PGBOJOIBNEE).BJHIGAPDGBP).OrderBy((uint d) => d).ToList();
		List<AFPAFNDDPKD> list2 = new List<AFPAFNDDPKD>();
		foreach (uint item in list)
		{
			AFPAFNDDPKD dataById = LKPKEOCIFAI.OEMBCBFOLNP.GetDataById(item);
			if (dataById.DDEBGGPJONC == NAEGNACOBDJ.OEDJAIAEONJ.DDEBGGPJONC)
			{
				list2.Add(dataById);
			}
		}
		OLLLIMCLPDL.HLLFOHAKCKC lCHDHKPOFMB = new OLLLIMCLPDL.HLLFOHAKCKC(list2);
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIESOutsideAtlasMainPanel, lCHDHKPOFMB);
	}

	private void PKEPIGKMPJP(OKHBGLGLGBG OIAPNLFMIFI)
	{
		BBENPJIKEGD.AODEPEFIOFE lCHDHKPOFMB = new BBENPJIKEGD.AODEPEFIOFE(DJBAANLIDJO, OIAPNLFMIFI.HHJBEPNMICG.BJHIGAPDGBP);
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIESOutsideAtlasSidePanel, lCHDHKPOFMB);
	}

	public void HEIOIBOCHLK()
	{
		DLPFBDCKIEF(IPDGEPOKFJM);
		HFGOMCBNPIP();
	}

	private void MNAHINJNOCM()
	{
		LONFCGLHKOC = Mathf.Max(LONFCGLHKOC - 1, 0);
		HFGOMCBNPIP();
		KPBGJKAIBHM();
		KNLOEPNJDIK.SetTrigger("Switch");
	}

	public FNJGPOAGMAJ(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		PPHAAGKJIKL = new NKGGOFPEMDB(MPJBMEEPGLD, MPJBMEEPGLD);
		DLOFEACKEEJ();
		MPCNKJNKGOL();
		IPDGEPOKFJM = OJFBPPLDLBL.Main;
	}

	public void MHEEICBDOEE()
	{
		if (IIOABMACGMK.gameObject.activeSelf)
		{
			HPEHBNMGJBG();
		}
	}

	private void NMNEPKJHMBE()
	{
		LONFCGLHKOC = Mathf.Min(LONFCGLHKOC + 1, KBLPMNLPMKL.Count - 1);
		HFGOMCBNPIP();
		KPBGJKAIBHM();
		KNLOEPNJDIK.SetTrigger("Switch");
	}

	private void DLOFEACKEEJ()
	{
		MHCKECCEIAH.DCCGIKDBLPO(FFMKONOGMHJ).onClick = IPGGEJHMHMH;
		MHCKECCEIAH.DCCGIKDBLPO(AGELHEBFLLD).onClick = JOPBPJIKHOL;
		PPHAAGKJIKL.FEJIFPHPEGM(MNAHINJNOCM);
		PPHAAGKJIKL.COLOPNEGPOD(NMNEPKJHMBE);
		CMKMNMPAKDE.FNDPOPNPFMI = DJDNOADGIMG;
		CMKMNMPAKDE.PLPAJEHLGFB = MPJACPNBGLN;
		UIRedPointWatcher.FNHOIPPPNIL(OIDGPGLCOAP, "ESHandbookInternalRedRoot/ESHandbook_Quest_Root/MainQuest");
		UIRedPointWatcher.FNHOIPPPNIL(FNCAMOHECCH, "ESHandbookInternalRedRoot/ESHandbook_Quest_Root/SideQuest");
	}

	private void DLPFBDCKIEF(OJFBPPLDLBL LCHEENAAGGA)
	{
		KNLOEPNJDIK.SetTrigger("Switch");
		switch (LCHEENAAGGA)
		{
		case OJFBPPLDLBL.Main:
			FFMKONOGMHJ.interactable = false;
			AGELHEBFLLD.interactable = true;
			KPBGJKAIBHM();
			break;
		case OJFBPPLDLBL.Side:
			FFMKONOGMHJ.interactable = true;
			AGELHEBFLLD.interactable = false;
			FAOLAKPGKHA();
			break;
		}
	}

	private void OIBFJGIMFNI()
	{
		foreach (ABPJKLLDNCJ item in KKLMNNDJDGI)
		{
			item.MHEEICBDOEE();
		}
		KKLMNNDJDGI.Clear();
	}

	private void JOPBPJIKHOL(GameObject PJIBLJBPEAO)
	{
		IPDGEPOKFJM = OJFBPPLDLBL.Side;
		Singleton<FOPPEEBGHKL>.Instance.KKJPBBOMBKO();
		DLPFBDCKIEF(IPDGEPOKFJM);
	}

	private void KPBGJKAIBHM()
	{
		ACMCHBPIFLH.KJKHOEOBEPE(JLDANEKNAAH: true);
		KCMBLFIIFKJ.KJKHOEOBEPE(JLDANEKNAAH: false);
		uint num = KBLPMNLPMKL.get_Item(LONFCGLHKOC);
		List<uint> source = new List<uint>(LKPKEOCIFAI.NFLCCMAJPIC.GetDataById(num).BJHIGAPDGBP);
		DONAABFPGAM dataById = LKPKEOCIFAI.PDCMCHABAIA.GetDataById(num);
		List<uint> list = source.OrderBy((uint d) => d).ToList();
		LDIMAGLOLCN.text = dataById.KMDMFCHLHAN.EFBNCCHMFCE;
		CPMOMGJGKJC.sprite = APCFNMEIDEM.NCNMIHMKHJB(dataById.OFPJDENEGGC);
		List<AFPAFNDDPKD> list2 = new List<AFPAFNDDPKD>();
		foreach (uint item in list)
		{
			DEPDBLHLLFF CS_0024_003C_003E8__locals3 = new DEPDBLHLLFF();
			CS_0024_003C_003E8__locals3.data = LKPKEOCIFAI.OEMBCBFOLNP.GetDataById(item);
			if (!list2.Exists((AFPAFNDDPKD d) => d.DDEBGGPJONC == CS_0024_003C_003E8__locals3.data.DDEBGGPJONC))
			{
				list2.Add(CS_0024_003C_003E8__locals3.data);
			}
		}
		list2 = list2.OrderBy((AFPAFNDDPKD d) => d.DDEBGGPJONC).ToList();
		OIBFJGIMFNI();
		foreach (AFPAFNDDPKD item2 in list2)
		{
			GJGMEGAKADF gJGMEGAKADF = Singleton<FOPPEEBGHKL>.Instance.EEPOKEANKCB(item2.PGBOJOIBNEE, item2.DDEBGGPJONC);
			if (gJGMEGAKADF != null)
			{
				Transform transform = ((gJGMEGAKADF.CBJCGNFCNFC != 0) ? BGEJFAEDBDK.GHHMGPGKEBD(NDKDJMEBOGA.transform) : PIMFMHFMFGK.GHHMGPGKEBD(NDKDJMEBOGA.transform));
				if (gJGMEGAKADF.CIFGCLAPDHI.Count == 3)
				{
					transform.localPosition = new Vector3((float)gJGMEGAKADF.CIFGCLAPDHI[0], (float)gJGMEGAKADF.CIFGCLAPDHI[1], (float)gJGMEGAKADF.CIFGCLAPDHI[2]);
				}
				ABPJKLLDNCJ aBPJKLLDNCJ = new ABPJKLLDNCJ(transform);
				KKLMNNDJDGI.Add(aBPJKLLDNCJ);
				aBPJKLLDNCJ.PKBKGFGNFBL(item2, CJBCLMIKIAA);
			}
		}
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void FAOLAKPGKHA()
	{
		ACMCHBPIFLH.KJKHOEOBEPE(JLDANEKNAAH: false);
		KCMBLFIIFKJ.KJKHOEOBEPE(JLDANEKNAAH: true);
		if (DJBAANLIDJO.Count > 0)
		{
			CMKMNMPAKDE.KJKHOEOBEPE(JLDANEKNAAH: true);
			EPMPLPGCNAN.KJKHOEOBEPE(JLDANEKNAAH: false);
			CMKMNMPAKDE.FHFAPLPACHG(DJBAANLIDJO.Count);
			CMKMNMPAKDE.OOBMAFNFHCM();
		}
		else
		{
			CMKMNMPAKDE.KJKHOEOBEPE(JLDANEKNAAH: false);
			EPMPLPGCNAN.KJKHOEOBEPE(JLDANEKNAAH: true);
		}
		ALECGJNLLNK.text = HOMJKCMHFCE.OEFJKLGKDEC(2007038, DJBAANLIDJO.Count, DCIPNAJOCCL);
	}

	private void DJDNOADGIMG(LoopGridViewItem BPNAMLNEDMJ)
	{
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xBC*/;
	}

	private void MPCNKJNKGOL()
	{
		KBLPMNLPMKL.Clear();
		foreach (DONAABFPGAM item in Singleton<FOPPEEBGHKL>.Instance.FDPDMNHLJDO())
		{
			KBLPMNLPMKL.Add(item.PGBOJOIBNEE);
		}
		KBLPMNLPMKL = KBLPMNLPMKL.OrderBy((uint id) => id).ToList();
		DJBAANLIDJO.Clear();
		DJBAANLIDJO = Singleton<FOPPEEBGHKL>.Instance.BABKHLKLPIA();
		DCIPNAJOCCL = 0;
		LKPKEOCIFAI.KFBBFBOLJJE.ForcePreLoadAll();
		DCIPNAJOCCL = LKPKEOCIFAI.KFBBFBOLJJE.GetList().Count;
	}

	private void MPJACPNBGLN(int JFDBEBMJNEE, LoopGridViewItem BPNAMLNEDMJ)
	{
		(BPNAMLNEDMJ.DMLAAAJAFLL as OKHBGLGLGBG).PKBKGFGNFBL(DJBAANLIDJO.get_Item(JFDBEBMJNEE), JFDBEBMJNEE, PKEPIGKMPJP);
	}

	public void HPEHBNMGJBG()
	{
		Singleton<FOPPEEBGHKL>.Instance.KKJPBBOMBKO();
		Singleton<FOPPEEBGHKL>.Instance.LBIDHCKCPPB();
	}
}
