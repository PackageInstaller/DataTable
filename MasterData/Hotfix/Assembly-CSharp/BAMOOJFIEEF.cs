using System;
using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class BAMOOJFIEEF
{
	public class HMAFIOMEOKP
	{
		private Transform OFEPJABGGOF;

		private Transform ABDALNLHEPI;

		private Image OLAOPNMKFJM;

		private Image EIFODNMBELL;

		private Image JHAABHALCFA;

		private Image GCLAMIDCKEG;

		private uint PNCAMOFBHJJ;

		private Transform DLKGNKNFGEA;

		public HMAFIOMEOKP(Transform PPJGFEAOAKE)
		{
			LuaBindingNew component = PPJGFEAOAKE.GetComponent<LuaBindingNew>();
			OFEPJABGGOF = component.GMBACJEEACH<RectTransform>("mTrans_Chip");
			DLKGNKNFGEA = component.GMBACJEEACH<Transform>("mTrans_Lock");
			EIFODNMBELL = component.GMBACJEEACH<Image>("mImg_QualityLine2");
			JHAABHALCFA = component.GMBACJEEACH<Image>("mImg_QualityLine1");
			GCLAMIDCKEG = component.GMBACJEEACH<Image>("mImg_Icon");
			ABDALNLHEPI = component.GMBACJEEACH<RectTransform>("mTrans_Empty");
		}

		public void PKBKGFGNFBL(uint GNJBJFIDANB, bool NICMJKNHLGO)
		{
			DLKGNKNFGEA.KJKHOEOBEPE(!NICMJKNHLGO);
			PNCAMOFBHJJ = GNJBJFIDANB;
			OFEPJABGGOF.KJKHOEOBEPE((PNCAMOFBHJJ != 0) & NICMJKNHLGO);
			ABDALNLHEPI.KJKHOEOBEPE((PNCAMOFBHJJ == 0) & NICMJKNHLGO);
			if (NICMJKNHLGO && PNCAMOFBHJJ != 0)
			{
				GFPDJEOLCMC gFPDJEOLCMC = Singleton<CDKEAIBCBLG>.Instance.HOELKAKAAKO(PNCAMOFBHJJ);
				if (gFPDJEOLCMC != null)
				{
					EGAJENCNBJL dataById = LKPKEOCIFAI.MEAKKLIIPJE.GetDataById(gFPDJEOLCMC.MCGAGLHLLPG);
					Color color = APCFNMEIDEM.ONJGAEDNGAH(gFPDJEOLCMC.DKIABEEOKOP().IILPPJKCLIO);
					Color color2 = APCFNMEIDEM.ONJGAEDNGAH(gFPDJEOLCMC.DKIABEEOKOP().IILPPJKCLIO);
					color.a = JHAABHALCFA.color.a;
					color2.a = EIFODNMBELL.color.a;
					JHAABHALCFA.color = color;
					EIFODNMBELL.color = color2;
					GCLAMIDCKEG.sprite = APCFNMEIDEM.CBCCOEEJCOB(dataById.AIFNMLOLAGL);
				}
			}
		}
	}

	private NDHMMAOAIGH PHHHHDICGJC;

	private Action<uint> EBFAKJHFCCM;

	private List<AFDECMCCEAE> PFAIGLKJCFI;

	private List<HMAFIOMEOKP> HLEGIEPEHBP;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text ALECGJNLLNK;

	private Text DCLHIBHKHKB;

	private ScrollListChild KMIIMMCFMEK;

	private GFButton NILJJOGEGOD;

	private RectTransform LKACGGPBPOI;

	private Image MGMGEIAHNJP;

	private Text MCBJGKHJLDI;

	private ScrollListChild FKIMDDDBKCJ;

	public void MHEEICBDOEE()
	{
	}

	public void DAPEEPDMGKK(NDHMMAOAIGH AOOMDAPOHIG, Action<uint> IEBKIFCDAKL)
	{
		PHHHHDICGJC = AOOMDAPOHIG;
		EBFAKJHFCCM = IEBKIFCDAKL;
		ALECGJNLLNK.text = AOOMDAPOHIG.BJHIGAPDGBP.ToString();
		DCLHIBHKHKB.text = AOOMDAPOHIG.NHPNKOLHADO();
		for (int i = 0; i < AOOMDAPOHIG.HKBCLHLLPBK(); i++)
		{
			JABKANNGELA hPAIIEKCBNN = AOOMDAPOHIG.POAEDOKBCBL(i);
			AFDECMCCEAE aFDECMCCEAE = null;
			if (PFAIGLKJCFI.Count <= i)
			{
				for (int j = 0; j <= i - PFAIGLKJCFI.Count; j++)
				{
					aFDECMCCEAE = new AFDECMCCEAE(KMIIMMCFMEK.GHHMGPGKEBD());
					PFAIGLKJCFI.Add(aFDECMCCEAE);
				}
			}
			else
			{
				aFDECMCCEAE = PFAIGLKJCFI.get_Item(i);
			}
			aFDECMCCEAE.PKBKGFGNFBL(hPAIIEKCBNN);
		}
		uint gKFKBKOLDIF = AOOMDAPOHIG.GKFKBKOLDIF;
		bool flag = Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.Supportteam);
		bool flag2 = (gKFKBKOLDIF != 0) & flag;
		LKACGGPBPOI.KJKHOEOBEPE(flag2);
		if (!flag2 || Singleton<GNFEOOODKEA>.Instance.HOABIFCHGBK == null)
		{
			return;
		}
		foreach (KLFLJLFKEHA item in Singleton<GNFEOOODKEA>.Instance.HOABIFCHGBK)
		{
			if (item.IMPMINEBNEM != gKFKBKOLDIF || item.FNIIHBAGMKJ == null)
			{
				continue;
			}
			ALFOOBAFOFO aLFOOBAFOFO = item.FNIIHBAGMKJ;
			MCBJGKHJLDI.text = aLFOOBAFOFO.NFOHNMBCPAM(item.IMPMINEBNEM);
			uint num = CHBCOICEBKF.JBCNKNKJOKK(Singleton<CHBCOICEBKF>.Instance.HKCFDGJBEHK);
			for (int k = 0; k < 3; k++)
			{
				PGGOGJLNCOD dataById = LKPKEOCIFAI.BBMLAIOMPGN.GetDataById(k + 1);
				if (dataById == null || dataById.KJBIJECCEMK == 0)
				{
					continue;
				}
				bool nICMJKNHLGO = k < num;
				HMAFIOMEOKP hMAFIOMEOKP = null;
				if (HLEGIEPEHBP.Count <= k)
				{
					Transform transform = FKIMDDDBKCJ.GHHMGPGKEBD(FKIMDDDBKCJ.transform);
					if (transform != null)
					{
						hMAFIOMEOKP = new HMAFIOMEOKP(transform);
						HLEGIEPEHBP.Add(hMAFIOMEOKP);
					}
				}
				else
				{
					hMAFIOMEOKP = HLEGIEPEHBP.get_Item(k);
				}
				if (k < aLFOOBAFOFO.FIIBMIKDFLK.Count)
				{
					hMAFIOMEOKP?.PKBKGFGNFBL(aLFOOBAFOFO.FIIBMIKDFLK[k], nICMJKNHLGO);
				}
				else
				{
					hMAFIOMEOKP?.PKBKGFGNFBL(0u, nICMJKNHLGO);
				}
			}
		}
	}

	private void CFHIPHDPNFF(GameObject PJIBLJBPEAO)
	{
		EBFAKJHFCCM?.Invoke(PHHHHDICGJC.BJHIGAPDGBP);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		KMIIMMCFMEK = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mSLC_ContentChr");
		NILJJOGEGOD = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Item");
		LKACGGPBPOI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mGrpSupport");
		MGMGEIAHNJP = EBPOFLJGDIC.GMBACJEEACH<Image>("mImageSupport");
		MCBJGKHJLDI = EBPOFLJGDIC.GMBACJEEACH<Text>("mTextSupport");
		FKIMDDDBKCJ = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mGrplistSupport");
	}

	public BAMOOJFIEEF(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		PFAIGLKJCFI = new List<AFDECMCCEAE>();
		HLEGIEPEHBP = new List<HMAFIOMEOKP>();
		MHCKECCEIAH.DCCGIKDBLPO(NILJJOGEGOD).onClick = CFHIPHDPNFF;
	}

	public void GHFBIPNAGJM(bool NECKPKCEBJM)
	{
		NILJJOGEGOD.interactable = NECKPKCEBJM;
	}

	public void PKBKGFGNFBL(NDHMMAOAIGH AOOMDAPOHIG, Action<uint> IEBKIFCDAKL)
	{
		PHHHHDICGJC = AOOMDAPOHIG;
		EBFAKJHFCCM = IEBKIFCDAKL;
		ALECGJNLLNK.text = AOOMDAPOHIG.BJHIGAPDGBP.ToString();
		DCLHIBHKHKB.text = AOOMDAPOHIG.NHPNKOLHADO();
		for (int i = 0; i < AOOMDAPOHIG.HKBCLHLLPBK(); i++)
		{
			JABKANNGELA hPAIIEKCBNN = AOOMDAPOHIG.POAEDOKBCBL(i);
			AFDECMCCEAE aFDECMCCEAE = null;
			if (PFAIGLKJCFI.Count <= i)
			{
				for (int j = 0; j <= i - PFAIGLKJCFI.Count; j++)
				{
					aFDECMCCEAE = new AFDECMCCEAE(KMIIMMCFMEK.GHHMGPGKEBD());
					PFAIGLKJCFI.Add(aFDECMCCEAE);
				}
			}
			else
			{
				aFDECMCCEAE = PFAIGLKJCFI.get_Item(i);
			}
			aFDECMCCEAE.PKBKGFGNFBL(hPAIIEKCBNN);
		}
		uint gKFKBKOLDIF = AOOMDAPOHIG.GKFKBKOLDIF;
		bool flag = Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.Supportteam);
		bool flag2 = (gKFKBKOLDIF != 0) & flag;
		LKACGGPBPOI.KJKHOEOBEPE(flag2);
		if (!flag2)
		{
			return;
		}
		ALFOOBAFOFO aLFOOBAFOFO = Singleton<CHBCOICEBKF>.Instance.DMGLCPKIPOI((int)gKFKBKOLDIF);
		MCBJGKHJLDI.text = aLFOOBAFOFO.NFOHNMBCPAM();
		uint num = CHBCOICEBKF.JBCNKNKJOKK(Singleton<CHBCOICEBKF>.Instance.HKCFDGJBEHK);
		for (int k = 0; k < 3; k++)
		{
			PGGOGJLNCOD dataById = LKPKEOCIFAI.BBMLAIOMPGN.GetDataById(k + 1);
			if (dataById == null || dataById.KJBIJECCEMK == 0)
			{
				continue;
			}
			bool nICMJKNHLGO = k < num;
			HMAFIOMEOKP hMAFIOMEOKP = null;
			if (HLEGIEPEHBP.Count <= k)
			{
				Transform transform = FKIMDDDBKCJ.GHHMGPGKEBD(FKIMDDDBKCJ.transform);
				if (transform != null)
				{
					hMAFIOMEOKP = new HMAFIOMEOKP(transform);
					HLEGIEPEHBP.Add(hMAFIOMEOKP);
				}
			}
			else
			{
				hMAFIOMEOKP = HLEGIEPEHBP.get_Item(k);
			}
			if (k < aLFOOBAFOFO.FIIBMIKDFLK.Count)
			{
				hMAFIOMEOKP?.PKBKGFGNFBL(aLFOOBAFOFO.FIIBMIKDFLK[k], nICMJKNHLGO);
			}
			else
			{
				hMAFIOMEOKP?.PKBKGFGNFBL(0u, nICMJKNHLGO);
			}
		}
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}
}
