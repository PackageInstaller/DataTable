using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class FAKLFNODMFK
{
	private BMPCFFFHKGM FCCAIMEGIKH;

	private List<MFILNOHONMA> GNDDBFCGKMN = new List<MFILNOHONMA>();

	private List<JMKMFDHICKE> FPMAMMPFBMA = new List<JMKMFDHICKE>();

	private INLPKIPKCJI NCJHNBGJJLP;

	private OBLJMBNHDHM NCAPKHLKGLO;

	private OBLJMBNHDHM IOEPMHEOAJB;

	private OBLJMBNHDHM ADOJILGFHAF;

	private OBLJMBNHDHM ADALDHPOAAG;

	private Animator ADGHEPDEFFJ;

	private DHDNIEDOBIO DIFNFLKDBLB;

	private IPEKOPMDOLM IIDCEBOFIKF = new IPEKOPMDOLM();

	private List<HJIDLMLOJGF> MMMPMNBJAFJ = new List<HJIDLMLOJGF>
	{
		HJIDLMLOJGF.Weapon,
		HJIDLMLOJGF.Equip,
		HJIDLMLOJGF.Safe,
		HJIDLMLOJGF.Fast,
		HJIDLMLOJGF.Bag
	};

	private List<float> HHIOKIGGGML = new List<float>();

	private bool GEPKJIKNBOI;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private ScrollListChild PLDMFPDMAHN;

	private Text BKLFOGGFGHI;

	private Text KEPHFHDLNDA;

	private ScrollListChild FCLALFBJHKO;

	private ScrollListChild FOLDIKPFFDM;

	private ScrollListChild NEPKOFKGBMC;

	private ScrollListChild NCLAMCMBLJJ;

	private ScrollListChild KJNGMJGILHH;

	private ScrollRect ODDKEKFADEO;

	private RectTransform OGBIOFMIEFE;

	private GFButton ONLMEOIANAL;

	private ScrollListChild PPPEFPFJAGO;

	private Image AHEELECDBEJ;

	private Button ANNJKOODAFN;

	private RectTransform CFAHIOIGPGL;

	private RectTransform BBCBHIGABKK;

	private RectTransform KCIMILPGFHK;

	private RectTransform LFPBFLCDEOO;

	private RectTransform JPHHCOGNKBE;

	private RectTransform FCNKGHHEAPF;

	private RectTransform NHPBMENEDIK;

	private RectTransform AKADCBOMIOM;

	private RectTransform PGFLPCNADIH;

	private ScrollListChild ACFMFOBCFFI;

	private ScrollListChild GLEOEHNDEOG;

	private GFButton MIJKNMOOOLA;

	private Animator CMIMGNKKHMF;

	private Button HNKCBFJHELO;

	private GFButton JMBLAGOCDFF;

	private Animator GEEBJNFMCFA;

	public void CBLCCEDDMLN(INLPKIPKCJI IEILGMKCPBD)
	{
		if (NCJHNBGJJLP != IEILGMKCPBD)
		{
			NCJHNBGJJLP = IEILGMKCPBD;
			if (GEEBJNFMCFA != null)
			{
				GEEBJNFMCFA.SetBool("Bool", IEILGMKCPBD == INLPKIPKCJI.ATTACHMENT);
			}
			HCAOOEPIDEB();
		}
	}

	public FAKLFNODMFK(Transform IIHMKDNGOAA, BMPCFFFHKGM EHABFNNFGBO)
	{
		FCCAIMEGIKH = EHABFNNFGBO;
		CABFAEFNFJI(IIHMKDNGOAA);
		PGFLPCNADIH.KJKHOEOBEPE(JLDANEKNAAH: false);
		for (int i = 0; i < Singleton<LOFJLNJOJHC>.Instance.HKBCLHLLPBK(); i++)
		{
			GNDDBFCGKMN.Add(new MFILNOHONMA(FCLALFBJHKO.GHHMGPGKEBD()));
		}
		NCAPKHLKGLO = new OBLJMBNHDHM(FOLDIKPFFDM.GHHMGPGKEBD());
		IOEPMHEOAJB = new OBLJMBNHDHM(FOLDIKPFFDM.GHHMGPGKEBD());
		ADALDHPOAAG = new OBLJMBNHDHM(FOLDIKPFFDM.GHHMGPGKEBD());
		ADOJILGFHAF = new OBLJMBNHDHM(FOLDIKPFFDM.GHHMGPGKEBD());
		FCCAIMEGIKH.ILAPEGLENKM(NCAPKHLKGLO.ANOPDDEAJEP, HJIDLMLOJGF.Equip);
		FCCAIMEGIKH.ILAPEGLENKM(IOEPMHEOAJB.ANOPDDEAJEP, HJIDLMLOJGF.Safe);
		FCCAIMEGIKH.ILAPEGLENKM(ADOJILGFHAF.ANOPDDEAJEP, HJIDLMLOJGF.Bag);
		FCCAIMEGIKH.ILAPEGLENKM(ADALDHPOAAG.ANOPDDEAJEP, HJIDLMLOJGF.Fast);
		RectTransform component = ODDKEKFADEO.GetComponent<RectTransform>();
		NCAPKHLKGLO.ANOPDDEAJEP.MBFNLIOGMBA(component);
		IOEPMHEOAJB.ANOPDDEAJEP.MBFNLIOGMBA(component);
		ADOJILGFHAF.ANOPDDEAJEP.MBFNLIOGMBA(component);
		ADALDHPOAAG.ANOPDDEAJEP.MBFNLIOGMBA(component);
		GFButton gFButton = ADOJILGFHAF.BLCKKNMJNIA;
		if (gFButton != null)
		{
			gFButton.gameObject.KJKHOEOBEPE(JLDANEKNAAH: true);
			MHCKECCEIAH.DCCGIKDBLPO(gFButton).onClick = (GameObject PJIBLJBPEAO) =>
			{
				FCCAIMEGIKH.PFOEHPGCBIO();
			};
			ADGHEPDEFFJ = gFButton.GetComponent<Animator>();
		}
		IIDCEBOFIKF.LOKOOMCIEGI(ODDKEKFADEO);
		IIDCEBOFIKF.GBAHFMJDMEJ(CFAHIOIGPGL.gameObject, BBCBHIGABKK.gameObject);
		COEDOFKFFCO();
		MHCKECCEIAH.DCCGIKDBLPO(JMBLAGOCDFF).onClick = (GameObject PJIBLJBPEAO) =>
		{
			CBLCCEDDMLN((NCJHNBGJJLP == INLPKIPKCJI.MODS) ? INLPKIPKCJI.ATTACHMENT : INLPKIPKCJI.MODS);
		};
		MHCKECCEIAH.DCCGIKDBLPO(HNKCBFJHELO).onClick = (GameObject go) =>
		{
			_ = 4;
			/*Error near IL_0001: Unknown opcode: 0xE8*/;
		};
		MHCKECCEIAH.DCCGIKDBLPO(ANNJKOODAFN).onClick = (GameObject go) =>
		{
			_ = 8;
			/*Error near IL_0001: Unknown opcode: 0xE8*/;
		};
		DIFNFLKDBLB = new DHDNIEDOBIO(PPPEFPFJAGO.GHHMGPGKEBD());
		DIFNFLKDBLB.AGHHMENBCAK(IDJOLHPECMD: false);
		MHCKECCEIAH.DCCGIKDBLPO(ONLMEOIANAL).onClick = (GameObject PJIBLJBPEAO) =>
		{
			DIFNFLKDBLB.AGHHMENBCAK(!DIFNFLKDBLB.IIOABMACGMK.gameObject.activeSelf);
		};
		CMIMGNKKHMF.SetBool("Bool", value: false);
		MHCKECCEIAH.DCCGIKDBLPO(MIJKNMOOOLA).onClick = (GameObject PJIBLJBPEAO) =>
		{
			BMPCFFFHKGM.MFIMCODOLFO = !BMPCFFFHKGM.MFIMCODOLFO;
			CMIMGNKKHMF.SetBool("Bool", BMPCFFFHKGM.MFIMCODOLFO);
			Singleton<MessageSystemEx>.Instance.SendMessage(43001u, null);
		};
	}

	[CompilerGenerated]
	private void DHKNOPGBDLH(GameObject PJIBLJBPEAO)
	{
		BMPCFFFHKGM.MFIMCODOLFO = !BMPCFFFHKGM.MFIMCODOLFO;
		CMIMGNKKHMF.SetBool("Bool", BMPCFFFHKGM.MFIMCODOLFO);
		Singleton<MessageSystemEx>.Instance.SendMessage(43001u, null);
	}

	private void HCAOOEPIDEB()
	{
		GLEOEHNDEOG.KJKHOEOBEPE(JLDANEKNAAH: false);
		bool bGPBKDPBEKF = NCJHNBGJJLP == INLPKIPKCJI.ATTACHMENT;
		for (int i = 0; i < GNDDBFCGKMN.Count; i++)
		{
			GNDDBFCGKMN.get_Item(i).PKBKGFGNFBL(i, bGPBKDPBEKF);
		}
	}

	public void FIPBOLJNDOL()
	{
		if (ADGHEPDEFFJ != null)
		{
			ADGHEPDEFFJ.SetBool("Bool", OMNKJEGBDFA.IKMKPKJLMMA);
		}
		HNKCBFJHELO.KJKHOEOBEPE(!OMNKJEGBDFA.IKMKPKJLMMA);
		ANNJKOODAFN.KJKHOEOBEPE(!OMNKJEGBDFA.IKMKPKJLMMA);
	}

	public void IPPHGLHMOEI()
	{
		HCAOOEPIDEB();
		NCAPKHLKGLO.PKBKGFGNFBL(HJIDLMLOJGF.Equip);
		IOEPMHEOAJB.PKBKGFGNFBL(HJIDLMLOJGF.Safe);
		ADOJILGFHAF.PKBKGFGNFBL(HJIDLMLOJGF.Bag);
		ADALDHPOAAG?.PKBKGFGNFBL(HJIDLMLOJGF.Fast);
		BKLFOGGFGHI.text = Singleton<MHJIIPMGNOD>.Instance.DIDNONGJHMA().ToString();
		float num = Singleton<MHJIIPMGNOD>.Instance.OENEAACKELA();
		float num2 = Singleton<MHJIIPMGNOD>.Instance.IJIJINFCJOK();
		KDGEDELEBBG kDGEDELEBBG = HOJPBNKMMHA.HEOEBJJNEKH(num / num2);
		KEPHFHDLNDA.text = $"<color=#{kDGEDELEBBG.DEEOIDMIMBD}>{num:F1}</color>/{num2:F1}";
		Color color = BJELBPNBMGF.JPDCCPKBBJJ(kDGEDELEBBG.DEEOIDMIMBD);
		AHEELECDBEJ.color = color;
		DIFNFLKDBLB.IPPHGLHMOEI();
		FIPBOLJNDOL();
	}

	[CompilerGenerated]
	private void JLKLLFHHFAM(uint KFGMKBJHBGB)
	{
		JANJCJEIHJC((HJIDLMLOJGF)KFGMKBJHBGB);
	}

	public void LKOLLIOIEBI()
	{
		KNMLDILJFHI();
		if (Input.GetMouseButtonDown(0))
		{
			GEPKJIKNBOI = true;
		}
		if (Input.GetMouseButtonUp(0))
		{
			GEPKJIKNBOI = false;
			if (KCIMILPGFHK.gameObject.activeSelf)
			{
				ANKHKMGHHOB.ONCMPCMKHKE();
				Singleton<MHJIIPMGNOD>.Instance.JFEJEFFOKKG();
			}
		}
		ODDKEKFADEO.enabled = OMNKJEGBDFA.MCNIPAJHLGL == null;
		foreach (MFILNOHONMA item in GNDDBFCGKMN)
		{
			item.LKOLLIOIEBI();
		}
		foreach (JMKMFDHICKE item2 in FPMAMMPFBMA)
		{
			item2.LKOLLIOIEBI();
		}
		IIDCEBOFIKF.FONGNAIAEPN();
		KCIMILPGFHK.KJKHOEOBEPE(GEPKJIKNBOI && ODDKEKFADEO.content.GetComponent<RectTransform>().anchoredPosition.y < -40f);
		float y = OGBIOFMIEFE.anchoredPosition.y;
		float y2 = OGBIOFMIEFE.sizeDelta.y;
		float num = y / y2;
		float height = OGBIOFMIEFE.rect.height;
		HHIOKIGGGML.Clear();
		HHIOKIGGGML.Add(FCLALFBJHKO.GetComponent<RectTransform>().rect.height / height);
		HHIOKIGGGML.Add(NCAPKHLKGLO.IIOABMACGMK.GetComponent<RectTransform>().rect.height / height);
		HHIOKIGGGML.Add(IOEPMHEOAJB.IIOABMACGMK.GetComponent<RectTransform>().rect.height / height);
		HHIOKIGGGML.Add(ADOJILGFHAF.IIOABMACGMK.GetComponent<RectTransform>().rect.height / height);
		HHIOKIGGGML.Add(ADALDHPOAAG.IIOABMACGMK.GetComponent<RectTransform>().rect.height / height);
		for (int i = 0; i < 5; i++)
		{
			if (num <= HHIOKIGGGML.get_Item(i) || i == 4)
			{
				for (int j = 0; j < FPMAMMPFBMA.Count; j++)
				{
					FPMAMMPFBMA.get_Item(j).OCJHPGDFPFE(i == j);
				}
				break;
			}
			num -= HHIOKIGGGML.get_Item(i);
		}
		if (MMMPMNBJAFJ.Contains(BMPCFFFHKGM.AENCNGNBDID))
		{
			JANJCJEIHJC(BMPCFFFHKGM.AENCNGNBDID);
		}
		if (BMPCFFFHKGM.AENCNGNBDID == HJIDLMLOJGF.Bag)
		{
			RectTransform content = ODDKEKFADEO.content;
			RectTransform viewport = ODDKEKFADEO.viewport;
			if (content != null && viewport != null)
			{
				Transform transform = ADOJILGFHAF.ANOPDDEAJEP.BBEDBALGEFD(BMPCFFFHKGM.DJJGJLEOABH);
				if (transform != null)
				{
					float y3 = content.InverseTransformPoint(transform.position).y;
					float num2 = content.rect.height * (1f - content.pivot.y) - y3;
					float num3 = Mathf.Max(content.rect.height - viewport.rect.height, 1f);
					float num4 = Mathf.Clamp(num2 - viewport.rect.height / 2f, 0f, num3);
					ODDKEKFADEO.verticalNormalizedPosition = 1f - num4 / num3;
				}
			}
		}
		if (BMPCFFFHKGM.AENCNGNBDID == HJIDLMLOJGF.ExclusiveWeapon)
		{
			CBLCCEDDMLN(INLPKIPKCJI.ATTACHMENT);
		}
		BMPCFFFHKGM.AENCNGNBDID = HJIDLMLOJGF.None;
	}

	[CompilerGenerated]
	private void OPCJNEFLCNP(GameObject PJIBLJBPEAO)
	{
		DIFNFLKDBLB.AGHHMENBCAK(!DIFNFLKDBLB.IIOABMACGMK.gameObject.activeSelf);
	}

	private void COEDOFKFFCO()
	{
		for (int i = 0; i < MMMPMNBJAFJ.Count; i++)
		{
			HJIDLMLOJGF aOPPPKPGCDB = MMMPMNBJAFJ.get_Item(i);
			JMKMFDHICKE jMKMFDHICKE = new JMKMFDHICKE(NCLAMCMBLJJ.GHHMGPGKEBD());
			jMKMFDHICKE.AGBIEHDPONB(aOPPPKPGCDB, (uint KFGMKBJHBGB) =>
			{
				JANJCJEIHJC((HJIDLMLOJGF)KFGMKBJHBGB);
			});
			FPMAMMPFBMA.Add(jMKMFDHICKE);
		}
	}

	public void POHPJCMBLBN()
	{
		foreach (MFILNOHONMA item in GNDDBFCGKMN)
		{
			item.POHPJCMBLBN();
		}
		bool flag = false;
		bool flag2 = false;
		foreach (CKCFMAAMCKC.KGMDDFGJPPG item2 in CKCFMAAMCKC.CNPOILEOFHF)
		{
			if (item2.KMGKMBGJOCK == HJIDLMLOJGF.WeaponMod)
			{
				flag = true;
			}
			else if (item2.KMGKMBGJOCK == HJIDLMLOJGF.ExclusiveWeapon)
			{
				flag2 = true;
			}
		}
		if (flag != flag2)
		{
			CBLCCEDDMLN((!flag) ? INLPKIPKCJI.ATTACHMENT : INLPKIPKCJI.MODS);
		}
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		PLDMFPDMAHN = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mContent_Backpack");
		BKLFOGGFGHI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_ValueNum");
		KEPHFHDLNDA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Weight");
		FCLALFBJHKO = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mContent_Weapon");
		FOLDIKPFFDM = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mContent_Equipment");
		NEPKOFKGBMC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mContent_SafeBox");
		NCLAMCMBLJJ = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mContent_BagZoneType");
		KJNGMJGILHH = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mContent_QuickSlot");
		ODDKEKFADEO = EBPOFLJGDIC.GMBACJEEACH<ScrollRect>("mScrollRect_GrpList");
		OGBIOFMIEFE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_MainContent");
		ONLMEOIANAL = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Weight");
		PPPEFPFJAGO = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_LoadTip");
		AHEELECDBEJ = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_WeightImgIcon");
		ANNJKOODAFN = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_All");
		CFAHIOIGPGL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_ScrollbarTip1");
		BBCBHIGABKK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_ScrollbarTip2");
		KCIMILPGFHK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpRefreshTip");
		LFPBFLCDEOO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mQuickZoneScrollBar_Top");
		JPHHCOGNKBE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mQuickZoneScrollBar_Bottom");
		FCNKGHHEAPF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mMainBagScrollBar_Top");
		NHPBMENEDIK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mMainBagScrollBar_Bottom");
		AKADCBOMIOM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_OpenTempBagLock");
		PGFLPCNADIH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgGlass");
		ACFMFOBCFFI = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpTopTab");
		GLEOEHNDEOG = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpspecialWeapon");
		MIJKNMOOOLA = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_LoadNum");
		CMIMGNKKHMF = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_LoadNum");
		HNKCBFJHELO = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Sort");
		JMBLAGOCDFF = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_PartExchange");
		GEEBJNFMCFA = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_PartExchange");
	}

	public void MHEEICBDOEE()
	{
	}

	private void KNMLDILJFHI()
	{
		if (OMNKJEGBDFA.MCNIPAJHLGL == null)
		{
			return;
		}
		NJEDNGHNLKB fEGHKMHMHPE = OMNKJEGBDFA.MCNIPAJHLGL.FEGHKMHMHPE;
		if (fEGHKMHMHPE != null)
		{
			INLPKIPKCJI iNLPKIPKCJI = fEGHKMHMHPE.DGCLFFFHGPI().PAPJDGEPNMB switch
			{
				306 => INLPKIPKCJI.MODS, 
				318 => INLPKIPKCJI.ATTACHMENT, 
				_ => (INLPKIPKCJI)(-1), 
			};
			if (iNLPKIPKCJI >= INLPKIPKCJI.MODS)
			{
				CBLCCEDDMLN(iNLPKIPKCJI);
			}
		}
	}

	[CompilerGenerated]
	private void IFABJFJLMBB(GameObject PJIBLJBPEAO)
	{
		FCCAIMEGIKH.PFOEHPGCBIO();
	}

	private void JANJCJEIHJC(HJIDLMLOJGF GIANBBJADPH)
	{
		if (GIANBBJADPH == HJIDLMLOJGF.WeaponBullet || GIANBBJADPH == HJIDLMLOJGF.WeaponMod)
		{
			GIANBBJADPH = HJIDLMLOJGF.Weapon;
		}
		float num = 0f;
		for (int i = 0; i < 5; i++)
		{
			if (GIANBBJADPH == MMMPMNBJAFJ.get_Item(i))
			{
				num = i switch
				{
					0 => 0f, 
					4 => 1f, 
					_ => num + HHIOKIGGGML.get_Item(i) / 2f, 
				};
				ODDKEKFADEO.verticalNormalizedPosition = 1f - num;
				break;
			}
			num += HHIOKIGGGML.get_Item(i);
		}
	}

	[CompilerGenerated]
	private void DGKFPFKFLED(GameObject PJIBLJBPEAO)
	{
		CBLCCEDDMLN((NCJHNBGJJLP == INLPKIPKCJI.MODS) ? INLPKIPKCJI.ATTACHMENT : INLPKIPKCJI.MODS);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}
}
