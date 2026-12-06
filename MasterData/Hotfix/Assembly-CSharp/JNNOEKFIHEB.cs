using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class JNNOEKFIHEB
{
	private BMPCFFFHKGM FCCAIMEGIKH;

	private List<MFILNOHONMA> GNDDBFCGKMN = new List<MFILNOHONMA>();

	private INLPKIPKCJI NCJHNBGJJLP;

	private OBLJMBNHDHM NCAPKHLKGLO;

	private OBLJMBNHDHM IOEPMHEOAJB;

	private OBLJMBNHDHM ADOJILGFHAF;

	private OBLJMBNHDHM ADALDHPOAAG;

	private DHDNIEDOBIO DIFNFLKDBLB;

	private IPEKOPMDOLM IIDCEBOFIKF = new IPEKOPMDOLM();

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private ScrollListChild PLDMFPDMAHN;

	private Text BKLFOGGFGHI;

	private Text KEPHFHDLNDA;

	private ScrollListChild FCLALFBJHKO;

	private ScrollListChild FOLDIKPFFDM;

	private ScrollListChild NEPKOFKGBMC;

	private ScrollListChild PDKGDMNMNOC;

	private LuaBindingNew DEOKMJCOBHA;

	private LuaBindingNew FIEPGCBHBLP;

	private ScrollRect ODDKEKFADEO;

	private Button HNKCBFJHELO;

	private Button ANNJKOODAFN;

	private ScrollListChild PPPEFPFJAGO;

	private GFButton ONLMEOIANAL;

	private Image AHEELECDBEJ;

	private Button HLKMGIMCGGN;

	private RectTransform FCNKGHHEAPF;

	private RectTransform NHPBMENEDIK;

	private RectTransform AKADCBOMIOM;

	private ScrollRect MKBAALKNEEH;

	private Text DOEJNPDHLBN;

	private RectTransform PGFLPCNADIH;

	private ScrollListChild ACFMFOBCFFI;

	private ScrollListChild GLEOEHNDEOG;

	private Image HEAEMDLBCBL;

	private Image IPNNJMJKKAF;

	private RectTransform GMLNODBJODB;

	private GFButton MIJKNMOOOLA;

	private Animator CMIMGNKKHMF;

	private GFButton JMBLAGOCDFF;

	private Animator GEEBJNFMCFA;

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
	private void NLFAFJFFACH(GameObject PJIBLJBPEAO)
	{
		DIFNFLKDBLB.AGHHMENBCAK(!DIFNFLKDBLB.IIOABMACGMK.gameObject.activeSelf);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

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

	public void MHEEICBDOEE()
	{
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

	public void LKOLLIOIEBI()
	{
		KNMLDILJFHI();
		IIDCEBOFIKF.FONGNAIAEPN();
		foreach (MFILNOHONMA item in GNDDBFCGKMN)
		{
			item.LKOLLIOIEBI();
		}
		if (BMPCFFFHKGM.AENCNGNBDID == HJIDLMLOJGF.Bag)
		{
			RectTransform content = MKBAALKNEEH.content;
			RectTransform viewport = MKBAALKNEEH.viewport;
			if (content != null && viewport != null)
			{
				Transform transform = ADOJILGFHAF.ANOPDDEAJEP.BBEDBALGEFD(BMPCFFFHKGM.DJJGJLEOABH);
				if (transform != null)
				{
					float y = content.InverseTransformPoint(transform.position).y;
					float num = content.rect.height * (1f - content.pivot.y) - y;
					float num2 = Mathf.Max(content.rect.height - viewport.rect.height, 1f);
					float num3 = Mathf.Clamp(num - viewport.rect.height / 2f, 0f, num2);
					MKBAALKNEEH.verticalNormalizedPosition = 1f - num3 / num2;
				}
			}
		}
		if (BMPCFFFHKGM.AENCNGNBDID == HJIDLMLOJGF.Equip || BMPCFFFHKGM.AENCNGNBDID == HJIDLMLOJGF.Weapon || BMPCFFFHKGM.AENCNGNBDID == HJIDLMLOJGF.WeaponBullet || BMPCFFFHKGM.AENCNGNBDID == HJIDLMLOJGF.WeaponMod)
		{
			MKBAALKNEEH.verticalNormalizedPosition = 1f;
		}
		if (BMPCFFFHKGM.AENCNGNBDID == HJIDLMLOJGF.ExclusiveWeapon)
		{
			CBLCCEDDMLN(INLPKIPKCJI.ATTACHMENT);
		}
		if (BMPCFFFHKGM.AENCNGNBDID == HJIDLMLOJGF.Weapon || BMPCFFFHKGM.AENCNGNBDID == HJIDLMLOJGF.WeaponBullet || BMPCFFFHKGM.AENCNGNBDID == HJIDLMLOJGF.WeaponMod)
		{
			CBLCCEDDMLN(INLPKIPKCJI.MODS);
		}
		BMPCFFFHKGM.AENCNGNBDID = HJIDLMLOJGF.None;
	}

	[CompilerGenerated]
	private void MDMNKNAICOF(GameObject PJIBLJBPEAO)
	{
		BMPCFFFHKGM.MFIMCODOLFO = !BMPCFFFHKGM.MFIMCODOLFO;
		CMIMGNKKHMF.SetBool("Bool", BMPCFFFHKGM.MFIMCODOLFO);
		Singleton<MessageSystemEx>.Instance.SendMessage(43001u, null);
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

	[CompilerGenerated]
	private void NLNAJAICMGD(GameObject PJIBLJBPEAO)
	{
		CBLCCEDDMLN((NCJHNBGJJLP == INLPKIPKCJI.MODS) ? INLPKIPKCJI.ATTACHMENT : INLPKIPKCJI.MODS);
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
		PDKGDMNMNOC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mContent_MainBagZoneType");
		DEOKMJCOBHA = EBPOFLJGDIC.GMBACJEEACH<LuaBindingNew>("mBind_EquipBox");
		FIEPGCBHBLP = EBPOFLJGDIC.GMBACJEEACH<LuaBindingNew>("mBind_Bag");
		ODDKEKFADEO = EBPOFLJGDIC.GMBACJEEACH<ScrollRect>("mScrollRect_GrpList");
		HNKCBFJHELO = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Sort");
		ANNJKOODAFN = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_All");
		PPPEFPFJAGO = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_LoadTip");
		ONLMEOIANAL = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Weight");
		AHEELECDBEJ = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_WeightImgIcon");
		HLKMGIMCGGN = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_SelTip");
		FCNKGHHEAPF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mMainBagScrollBar_Top");
		NHPBMENEDIK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mMainBagScrollBar_Bottom");
		AKADCBOMIOM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_OpenTempBagLock");
		MKBAALKNEEH = EBPOFLJGDIC.GMBACJEEACH<ScrollRect>("mScrollRect_Main");
		DOEJNPDHLBN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_BagTitle");
		PGFLPCNADIH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgGlass");
		ACFMFOBCFFI = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpTopTab");
		GLEOEHNDEOG = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpspecialWeapon");
		HEAEMDLBCBL = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_EquipTitle");
		IPNNJMJKKAF = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_BagTitle");
		GMLNODBJODB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgGlass2");
		MIJKNMOOOLA = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_LoadNum");
		CMIMGNKKHMF = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_LoadNum");
		JMBLAGOCDFF = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_PartExchange");
		GEEBJNFMCFA = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_PartExchange");
	}

	public JNNOEKFIHEB(Transform IIHMKDNGOAA, BMPCFFFHKGM EHABFNNFGBO)
	{
		FCCAIMEGIKH = EHABFNNFGBO;
		CABFAEFNFJI(IIHMKDNGOAA);
		PGFLPCNADIH.KJKHOEOBEPE(JLDANEKNAAH: false);
		GMLNODBJODB.KJKHOEOBEPE(JLDANEKNAAH: false);
		for (int i = 0; i < Singleton<LOFJLNJOJHC>.Instance.AKHAIKLNADO.GBDOJHNLANF; i++)
		{
			GNDDBFCGKMN.Add(new MFILNOHONMA(FCLALFBJHKO.GHHMGPGKEBD()));
		}
		MHCKECCEIAH.DCCGIKDBLPO(JMBLAGOCDFF).onClick = (GameObject PJIBLJBPEAO) =>
		{
			CBLCCEDDMLN((NCJHNBGJJLP == INLPKIPKCJI.MODS) ? INLPKIPKCJI.ATTACHMENT : INLPKIPKCJI.MODS);
		};
		NCAPKHLKGLO = new OBLJMBNHDHM(DEOKMJCOBHA.transform);
		IOEPMHEOAJB = new OBLJMBNHDHM(NEPKOFKGBMC.GHHMGPGKEBD());
		ADOJILGFHAF = new OBLJMBNHDHM(FIEPGCBHBLP.transform);
		FCCAIMEGIKH.ILAPEGLENKM(NCAPKHLKGLO.ANOPDDEAJEP, HJIDLMLOJGF.Equip);
		FCCAIMEGIKH.ILAPEGLENKM(IOEPMHEOAJB.ANOPDDEAJEP, HJIDLMLOJGF.Safe);
		FCCAIMEGIKH.ILAPEGLENKM(ADOJILGFHAF.ANOPDDEAJEP, HJIDLMLOJGF.Bag);
		RectTransform component = ODDKEKFADEO.GetComponent<RectTransform>();
		NCAPKHLKGLO.ANOPDDEAJEP.MBFNLIOGMBA(component);
		ADOJILGFHAF.ANOPDDEAJEP.MBFNLIOGMBA(component);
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
		IIDCEBOFIKF.LOKOOMCIEGI(ODDKEKFADEO);
		IIDCEBOFIKF.GBAHFMJDMEJ(FCNKGHHEAPF.gameObject, NHPBMENEDIK.gameObject);
		CMIMGNKKHMF.SetBool("Bool", value: false);
		MHCKECCEIAH.DCCGIKDBLPO(MIJKNMOOOLA).onClick = (GameObject PJIBLJBPEAO) =>
		{
			BMPCFFFHKGM.MFIMCODOLFO = !BMPCFFFHKGM.MFIMCODOLFO;
			CMIMGNKKHMF.SetBool("Bool", BMPCFFFHKGM.MFIMCODOLFO);
			Singleton<MessageSystemEx>.Instance.SendMessage(43001u, null);
		};
	}
}
